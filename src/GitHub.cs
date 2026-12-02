using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;

namespace Konverteringsfabrikken
{
    public class GitResultat
    {
        public int Kode;
        public string Ut, Feil;
        public bool Ok { get { return Kode == 0; } }
        public string Alt { get { return (Ut + "\n" + Feil).Trim(); } }
    }

    public enum PushTilstand { Ukjent, IkkePushet, Pushet, EndretEtterPush }

    /// <summary>Det dialogen trenger å vite før push: om repoet finnes, adressen, siste versjon og om Git-brukeren er satt opp.</summary>
    public class GitStatus
    {
        public string Git;            // full sti til git.exe, null hvis Git ikke er installert
        public bool ErRepo;
        public string RepoUrl;
        public string SisteVersjon;
        public string Gren;
        public bool HarBruker;
        public int Endringer;
    }

    /// <summary>Arkiverer programmet i et Git-repo på GitHub: commit, versjonsmerke (tag) og push.
    /// Bruker git.exe fra Git for Windows. Innloggingen mot GitHub skjer med Git Credential Manager,
    /// så programmet ser aldri passord eller token.</summary>
    public class GitArkiv
    {
        public const string StandardRepo = "https://github.com/ExsitecWithFlisekompaniet/konverteringsfabrikken2.git";
        public const string NedlastingGit = "https://git-scm.com/download/win";

        /// <summary>Filer som aldri skal til GitHub, selv om .gitignore skulle være endret eller slettet.
        /// Logg og feilfiler kan inneholde kundedata, innstillingene har servernavn og kryptert passord.</summary>
        private static readonly Regex Forbudt = new Regex(
            @"^(logg/|Prosjekter/|konfig/innstillinger\.json$|konfig/sist_prosjekt\.txt$|kodemapping/nummerkart_.*\.csv$|CLAUDE\.local\.md$)|\.(exe|bak|mdf|ldf)$",
            RegexOptions.IgnoreCase);

        private readonly string mappe;
        private readonly string git;
        private readonly Action<string> logg;

        public GitArkiv(string mappe, string git, Action<string> logg)
        {
            this.mappe = mappe;
            this.git = git;
            this.logg = logg ?? (s => { });
        }

        // ------------------------------------------------------------------ hjelpere (testes uten Git)

        /// <summary>Finner git.exe i PATH eller på standardstedene for Git for Windows. Null hvis den ikke finnes.</summary>
        public static string FinnGit()
        {
            var kandidater = new List<string>();
            foreach (var d in (Environment.GetEnvironmentVariable("PATH") ?? "").Split(Path.PathSeparator))
            {
                if (string.IsNullOrWhiteSpace(d)) continue;
                try
                {
                    kandidater.Add(Path.Combine(d.Trim('"'), "git.exe"));
                    kandidater.Add(Path.Combine(d.Trim('"'), "git"));
                }
                catch (ArgumentException) { }
            }
            foreach (var v in new[] { "ProgramW6432", "ProgramFiles", "ProgramFiles(x86)" })
            {
                string pf = Environment.GetEnvironmentVariable(v);
                if (!string.IsNullOrEmpty(pf)) kandidater.Add(Path.Combine(pf, "Git", "cmd", "git.exe"));
            }
            string lokal = Environment.GetEnvironmentVariable("LOCALAPPDATA");
            if (!string.IsNullOrEmpty(lokal)) kandidater.Add(Path.Combine(lokal, "Programs", "Git", "cmd", "git.exe"));
            return kandidater.FirstOrDefault(k => File.Exists(k) && !Directory.Exists(k));
        }

        public static bool GyldigVersjon(string v)
        {
            return v != null && Regex.IsMatch(v.Trim(), @"^v\d+\.\d+(\.\d+)?$");
        }

        /// <summary>Foreslår neste versjon: v1.0 → v1.1, v1.2.3 → v1.2.4. Uten tidligere versjon: v1.0.</summary>
        public static string NesteVersjon(string siste)
        {
            if (!GyldigVersjon(siste)) return "v1.0";
            var deler = siste.Trim().Substring(1).Split('.');
            deler[deler.Length - 1] = (int.Parse(deler[deler.Length - 1]) + 1).ToString();
            return "v" + string.Join(".", deler);
        }

        /// <summary>Godtar https://github.com/eier/repo(.git). Adresser med brukernavn, passord eller token godtas ikke.</summary>
        public static string SjekkRepoUrl(string url)
        {
            if (string.IsNullOrWhiteSpace(url)) return Sprak.T("Adressen til GitHub-repoet er tom.");
            url = url.Trim();
            if (url.Contains("@")) return Sprak.T("Adressen skal ikke inneholde brukernavn, passord eller token. Innloggingen skjer i nettleseren første gang.");
            if (!Regex.IsMatch(url, @"^https://github\.com/[A-Za-z0-9-]+/[A-Za-z0-9._-]+?(\.git)?/?$"))
                return "Adressen må ha formen https://github.com/eier/repo";
            return null;
        }

        public static bool ErForbudt(string sti)
        {
            return Forbudt.IsMatch((sti ?? "").Replace('\\', '/'));
        }

        /// <summary>Setter anførselstegn rundt et argument etter Windows-reglene, så tekst med mellomrom og " kommer riktig frem.</summary>
        public static string Siter(string a)
        {
            if (a == null) a = "";
            if (a.Length > 0 && a.IndexOfAny(new[] { ' ', '\t', '"' }) < 0) return a;
            var sb = new StringBuilder("\"");
            int skraa = 0;
            foreach (char c in a)
            {
                if (c == '\\') { skraa++; continue; }
                if (c == '"') { sb.Append('\\', skraa * 2 + 1); sb.Append('"'); }
                else { sb.Append('\\', skraa); sb.Append(c); }
                skraa = 0;
            }
            sb.Append('\\', skraa * 2);
            sb.Append('"');
            return sb.ToString();
        }

        // ------------------------------------------------------------------ git-kommandoer

        public GitResultat Kjor(params string[] args)
        {
            var psi = new ProcessStartInfo(git, string.Join(" ", args.Select(Siter)));
            psi.WorkingDirectory = mappe;
            psi.UseShellExecute = false;
            psi.CreateNoWindow = true;
            psi.RedirectStandardInput = true;
            psi.RedirectStandardOutput = true;
            psi.RedirectStandardError = true;
            psi.StandardOutputEncoding = new UTF8Encoding(false);
            psi.StandardErrorEncoding = new UTF8Encoding(false);
            using (var p = Process.Start(psi))
            {
                p.StandardInput.Close();   // git skal aldri vente på svar i et skjult vindu
                var ut = p.StandardOutput.ReadToEndAsync();
                var feil = p.StandardError.ReadToEndAsync();
                p.WaitForExit();
                return new GitResultat { Kode = p.ExitCode, Ut = ut.Result.Trim(), Feil = feil.Result.Trim() };
            }
        }

        private GitResultat Maa(string hva, params string[] args)
        {
            logg("  git " + string.Join(" ", args));
            var r = Kjor(args);
            if (!r.Ok) throw new InvalidOperationException(Sprak.T("{0} feilet: {1}", hva, r.Alt));
            return r;
        }

        public GitStatus LesStatus()
        {
            var s = new GitStatus { Git = git };
            var topp = Kjor("rev-parse", "--show-toplevel");
            if (!topp.Ok && topp.Alt.Contains("dubious ownership"))
            {
                // Mappen eies av en annen Windows-bruker (f.eks. administrator). Godkjenn akkurat denne mappen.
                string sti = mappe.TrimEnd('\\', '/').Replace('\\', '/');
                logg("  " + Sprak.T("Godkjenner mappen for Git (safe.directory): {0}", sti));
                Kjor("config", "--global", "--add", "safe.directory", sti);
                topp = Kjor("rev-parse", "--show-toplevel");
            }
            s.ErRepo = topp.Ok && SammeMappe(topp.Ut, mappe);
            if (s.ErRepo)
            {
                var url = Kjor("config", "--get", "remote.origin.url");
                s.RepoUrl = url.Ok ? url.Ut : null;
                var tag = Kjor("describe", "--tags", "--abbrev=0", "--match", "v*");
                s.SisteVersjon = tag.Ok ? tag.Ut : null;
                var gren = Kjor("rev-parse", "--abbrev-ref", "HEAD");
                s.Gren = gren.Ok ? gren.Ut : "main";
                var st = Kjor("status", "--porcelain");
                s.Endringer = st.Ok ? st.Ut.Split(new[] { '\n' }, StringSplitOptions.RemoveEmptyEntries).Length : 0;
            }
            s.HarBruker = !string.IsNullOrEmpty(Kjor("config", "user.name").Ut) && !string.IsNullOrEmpty(Kjor("config", "user.email").Ut);
            return s;
        }

        /// <summary>Om versjonen er sendt til GitHub, og koden er den samme som ble sendt. Bruker bare lokal Git, ikke nettverk.</summary>
        public PushTilstand LesPushTilstand(string versjon)
        {
            var topp = Kjor("rev-parse", "--show-toplevel");
            if (!topp.Ok || !SammeMappe(topp.Ut, mappe)) return PushTilstand.IkkePushet;
            if (Kjor("config", "kf.pushet").Ut != versjon) return PushTilstand.IkkePushet;
            var tag = Kjor("rev-parse", "-q", "--verify", versjon + "^{commit}");
            if (!tag.Ok) return PushTilstand.IkkePushet;
            bool endret = Kjor("rev-parse", "HEAD").Ut != tag.Ut || Kjor("status", "--porcelain").Ut.Length > 0;
            return endret ? PushTilstand.EndretEtterPush : PushTilstand.Pushet;
        }

        private static bool SammeMappe(string a, string b)
        {
            Func<string, string> n = x => Path.GetFullPath(x.Replace('/', Path.DirectorySeparatorChar)).TrimEnd(Path.DirectorySeparatorChar).ToUpperInvariant();
            try { return n(a) == n(b); } catch (Exception) { return false; }
        }

        /// <summary>Lagrer alle endringer som én commit, merker den med versjonen og sender begge til GitHub.
        /// Første gang opprettes repoet og koblingen til GitHub. Navn og e-post brukes bare hvis Git-brukeren ikke er satt opp.</summary>
        /// <summary>Teksten i commit og versjonsmerke: «v1.99 (Kari): beskrivelse». Navnet viser hvem som gjorde endringene,
        /// fordi alle pusher med samme Git-bruker og GitHub-konto (felles Windows-bruker på serveren, fra 1.99).</summary>
        public static string Melding(string versjon, string utfortAv, string beskrivelse)
        {
            string navn = (utfortAv ?? "").Trim();
            return (versjon ?? "").Trim() + (navn.Length > 0 ? " (" + navn + ")" : "") + ": " + (beskrivelse ?? "").Trim();
        }

        public void Publiser(string versjon, string beskrivelse, string repoUrl, string navn, string epost, string utfortAv)
        {
            if (string.IsNullOrWhiteSpace(utfortAv)) throw new ArgumentException(Sprak.T("Skriv hvem som har gjort endringene."));
            versjon = (versjon ?? "").Trim();
            if (!GyldigVersjon(versjon)) throw new ArgumentException(Sprak.T("Versjonen må ha formen v1.0 eller v1.0.1."));
            string urlFeil = SjekkRepoUrl(repoUrl);
            if (urlFeil != null) throw new ArgumentException(urlFeil);
            repoUrl = repoUrl.Trim();
            if (string.IsNullOrWhiteSpace(beskrivelse)) throw new ArgumentException(Sprak.T("Skriv en kort beskrivelse av hva som er endret og testet."));

            logg(Sprak.T("Arkiverer {0} på GitHub ({1}) …", versjon, repoUrl));
            var status = LesStatus();

            if (!status.ErRepo)
            {
                logg("  " + Sprak.T("Oppretter Git-repo i programmappen"));
                Maa(Sprak.T("Opprette repo"), "init");
                Maa(Sprak.T("Sette hovedgren"), "symbolic-ref", "HEAD", "refs/heads/main");
                status = LesStatus();
            }
            if (!File.Exists(Path.Combine(mappe, ".gitignore")))
                throw new InvalidOperationException(Sprak.T(".gitignore mangler i programmappen. Den holder logg, innstillinger og nummerkart utenfor GitHub. Legg den tilbake før du pusher."));

            if (!status.HarBruker)
            {
                if (string.IsNullOrWhiteSpace(navn) || string.IsNullOrWhiteSpace(epost))
                    throw new ArgumentException(Sprak.T("Fyll inn navn og e-post. De står som forfatter av versjonen på GitHub."));
                Maa(Sprak.T("Sette navn"), "config", "user.name", navn.Trim());
                Maa(Sprak.T("Sette e-post"), "config", "user.email", epost.Trim());
            }

            if (status.RepoUrl == null) Maa(Sprak.T("Koble til GitHub"), "remote", "add", "origin", repoUrl);
            else if (!string.Equals(status.RepoUrl.TrimEnd('/'), repoUrl.TrimEnd('/'), StringComparison.OrdinalIgnoreCase))
            {
                logg("  " + Sprak.T("Bytter GitHub-adresse fra {0}", status.RepoUrl));
                Maa(Sprak.T("Bytte GitHub-adresse"), "remote", "set-url", "origin", repoUrl);
            }

            string gren = string.IsNullOrEmpty(status.Gren) || status.Gren == "HEAD" ? "main" : status.Gren;
            bool tagFinnes = Kjor("rev-parse", "-q", "--verify", "refs/tags/" + versjon).Ok;

            if (tagFinnes)
            {
                string tagCommit = Kjor("rev-parse", versjon + "^{commit}").Ut;
                string head = Kjor("rev-parse", "HEAD").Ut;
                if (tagCommit == head && status.Endringer == 0)
                {
                    // Nytt forsøk: forrige push feilet etter at versjonen ble merket lokalt
                    logg("  " + Sprak.T("{0} er allerede merket lokalt. Prøver å sende den på nytt.", versjon));
                }
                else
                {
                    // Versjonen er merket lokalt, men koden er endret etterpå. Er versjonen aldri kommet til GitHub,
                    // flyttes merket til den nye koden. Finnes den på GitHub, må versjonsnummeret økes.
                    logg("  git ls-remote --tags origin refs/tags/" + versjon);
                    var fjern = Kjor("ls-remote", "--tags", "origin", "refs/tags/" + versjon);
                    if (fjern.Ok && fjern.Ut.Length > 0)
                        throw new InvalidOperationException(Sprak.T("Versjonen {0} finnes allerede på GitHub. Øk versjonsnummeret i src\\Versjon.cs og bygg programmet på nytt.", versjon));
                    logg("  " + Sprak.T("{0} er aldri sendt til GitHub. Flytter versjonsmerket til den nye koden.", versjon));
                    Maa(Sprak.T("Fjerne lokalt versjonsmerke"), "tag", "-d", versjon);
                    tagFinnes = false;
                }
            }
            if (!tagFinnes)
            {
                Maa(Sprak.T("Legge til filer"), "add", "-A");
                var filer = Kjor("diff", "--cached", "--name-only").Ut
                    .Split(new[] { '\n' }, StringSplitOptions.RemoveEmptyEntries).Select(f => f.Trim()).ToList();
                var forbudte = filer.Where(ErForbudt).ToList();
                if (forbudte.Count > 0)
                {
                    Kjor("reset", "-q");
                    throw new InvalidOperationException(Sprak.T("Stoppet: disse filene skal ikke til GitHub (kan inneholde kundedata eller servernavn): {0}. Sjekk .gitignore.",
                        string.Join(", ", forbudte.Take(10)) + (forbudte.Count > 10 ? " …" : "")));
                }

                string melding = Melding(versjon, utfortAv, beskrivelse);
                string fil = Path.Combine(Path.GetTempPath(), "kf_git_" + Guid.NewGuid().ToString("N") + ".txt");
                try
                {
                    File.WriteAllText(fil, melding + "\n", new UTF8Encoding(false));
                    bool harCommit = Kjor("rev-parse", "-q", "--verify", "HEAD").Ok;
                    if (filer.Count > 0 || !harCommit)
                    {
                        logg("  " + Sprak.T("{0} filer endret", filer.Count));
                        Maa("Commit", "commit", "-q", "-F", fil);
                    }
                    else logg("  " + Sprak.T("Ingen filer er endret siden forrige versjon. Merker den samme koden med ny versjon."));
                    Maa("Versjonsmerke", "tag", "-a", versjon, "-F", fil);
                }
                finally { try { File.Delete(fil); } catch (Exception) { } }
            }

            logg("  " + Sprak.T("Sender til GitHub. Første gang åpnes et påloggingsvindu fra GitHub – logg inn der."));
            var push = Kjor("push", "-u", "origin", gren);
            if (!push.Ok) throw new InvalidOperationException(ForklarPushFeil(push.Alt));
            var pushTag = Kjor("push", "origin", "refs/tags/" + versjon);
            if (!pushTag.Ok) throw new InvalidOperationException(ForklarPushFeil(pushTag.Alt));
            Kjor("config", "kf.pushet", versjon);   // husker at denne versjonen er kommet til GitHub (vises i vinduet)
            logg("  " + Sprak.T("Grenen {0} og versjonen {1} er sendt", gren, versjon));
        }

        public static string ForklarPushFeil(string git)
        {
            string g = git ?? "";
            if (g.Contains("fetch first") || g.Contains("non-fast-forward") || g.Contains("rejected"))
                return Sprak.T("GitHub har endringer som ikke finnes her (for eksempel en README laget på GitHub). Repoet på GitHub må være tomt første gang, eller endringene må hentes ned først. Git sa: {0}", g);
            if (g.Contains("Repository not found") || g.Contains("not found"))
                return Sprak.T("Fant ikke repoet på GitHub. Sjekk adressen, at repoet er opprettet, og at du er logget inn med en bruker som har tilgang. Git sa: {0}", g);
            if (g.Contains("Authentication failed") || g.Contains("could not read Username") || g.Contains("403"))
                return Sprak.T("Innloggingen mot GitHub feilet eller ble avbrutt. Trykk knappen på nytt og logg inn i vinduet som åpnes. Git sa: {0}", g);
            return Sprak.T("Push til GitHub feilet: {0}", g);
        }
    }
}
