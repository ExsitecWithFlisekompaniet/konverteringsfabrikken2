using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;

namespace Konverteringsfabrikken
{
    /// <summary>
    /// Prosjektene (fra 1.73). Hvert prosjekt har sin egen mappe under <c>Prosjekter\&lt;navn&gt;\</c> i programmappen, med
    /// <c>konfig\innstillinger.json</c>, <c>mapping\</c>, <c>kodemapping\</c> (også nummerkartene), <c>logg\</c> og <c>Kundefiler\</c>.
    /// Alt programmet lagrer, havner i prosjektmappen (via <see cref="Program.ProsjektMappe"/>), så et prosjekt påvirker aldri et annet.
    /// Mappene <c>mapping\</c>, <c>kodemapping\</c> og <c>konfig\innstillinger.eksempel.json</c> i programmappen er malen for nye prosjekter.
    /// Ingen grensesnittkode her, så alt kan testes.
    /// </summary>
    public static class Prosjekter
    {
        public const string MappeNavn = "Prosjekter";
        public const string KundefilerNavn = "Kundefiler";
        /// <summary>Backup av Visma Business-databasen for prosjektet (fra 1.75). Brukes av Ta backup og Gjenopprett når SQL-instansen er på denne maskinen.</summary>
        public const string BackupNavn = "Backup";
        /// <summary>Husker prosjektet som ble åpnet sist (i programmappen, ikke i Git).</summary>
        public const string SistFilNavn = "sist_prosjekt.txt";
        public const int MaksLengde = 60;
        /// <summary>Navnet på prosjektet som oppsettet fra før 1.73 flyttes inn i ved første oppstart (Tom 06.11.2026).</summary>
        public const string ForsteProsjekt = "Flisekompaniet";

        private static readonly string[] Reservert = { "CON", "PRN", "AUX", "NUL", "COM1", "COM2", "COM3", "COM4", "COM5", "COM6", "COM7", "COM8", "COM9",
            "LPT1", "LPT2", "LPT3", "LPT4", "LPT5", "LPT6", "LPT7", "LPT8", "LPT9" };

        /// <summary>Fra 1.84: prosjektet som nye prosjekter kopieres fra som standard (Tom 10.11.2026). Mappingen der har alle feltene i måltabellene.</summary>
        public const string MalProsjekt = "MAL";

        /// <summary>Prosjektet som «Kopier fra eksisterende» velger på forhånd: MAL hvis det finnes (uansett store/små bokstaver), ellers null.</summary>
        public static string StandardKopi(IList<string> prosjekter)
        {
            return (prosjekter ?? new List<string>()).FirstOrDefault(n => string.Equals(n, MalProsjekt, StringComparison.OrdinalIgnoreCase));
        }

        /// <summary>Fra 1.85: om prosjektet er et malprosjekt (Fra system = INGEN i innstillingene). Da velges Fra system når det kopieres.</summary>
        public static bool ErMal(string rot, string navn)
        {
            if (!Finnes(rot, navn)) return false;
            string fil = Path.Combine(ProsjektMappe(rot, Liste(rot).First(n => string.Equals(n, navn.Trim(), StringComparison.OrdinalIgnoreCase))), "konfig", "innstillinger.json");
            if (!File.Exists(fil)) return false;
            try
            {
                var raa = new System.Web.Script.Serialization.JavaScriptSerializer().Deserialize<Dictionary<string, object>>(File.ReadAllText(fil, Encoding.UTF8));
                object v;
                return raa != null && raa.TryGetValue("FraSystem", out v) && v is string && string.Equals((string)v, Innstillinger.SystemIngen, StringComparison.OrdinalIgnoreCase);
            }
            catch (Exception) { return false; }
        }

        public static string Mappe(string rot) { return Path.Combine(rot, MappeNavn); }
        public static string ProsjektMappe(string rot, string navn) { return Path.Combine(Mappe(rot), navn); }

        /// <summary>Navnene på prosjektene, sortert. Mapper som begynner med punktum (halvferdige kopier) tas ikke med.</summary>
        public static List<string> Liste(string rot)
        {
            string m = Mappe(rot);
            if (!Directory.Exists(m)) return new List<string>();
            return Directory.GetDirectories(m).Select(Path.GetFileName)
                .Where(n => !string.IsNullOrEmpty(n) && !n.StartsWith("."))
                .OrderBy(n => n, StringComparer.CurrentCultureIgnoreCase).ToList();
        }

        public static bool Finnes(string rot, string navn)
        {
            return Liste(rot).Any(n => string.Equals(n, (navn ?? "").Trim(), StringComparison.OrdinalIgnoreCase));
        }

        /// <summary>Oppsettet fra før 1.73 ligger i programmappen (konfig\innstillinger.json), og ingen prosjekter finnes ennå.
        /// Da flyttes det inn i det første prosjektet som lages.</summary>
        public static bool HarGammeltOppsett(string rot)
        {
            if (!File.Exists(Path.Combine(rot, "konfig", "innstillinger.json"))) return false;
            var liste = Liste(rot);
            if (liste.Count == 0) return true;
            // Fra 1.74: Prosjekter\Flisekompaniet kan være forberedt med mapping og kodemapping (fordi malen i programmappen er satt tilbake
            // til standard), men uten innstillinger. Da flyttes resten av det gamle oppsettet inn dit.
            return liste.Count == 1 && string.Equals(liste[0], ForsteProsjekt, StringComparison.OrdinalIgnoreCase)
                && !File.Exists(Path.Combine(ProsjektMappe(rot, liste[0]), "konfig", "innstillinger.json"));
        }

        /// <summary>Flytter oppsettet fra før 1.73 inn i prosjektet <paramref name="navn"/> (fra 1.74). Finnes ikke prosjektet, lages det med
        /// <see cref="Opprett"/>. Finnes det (forberedt med mapping og kodemapping), beholdes filene som ligger der, og det som mangler,
        /// kopieres fra programmappen: innstillingene, mapping- og kodemappingfiler som ikke finnes, nummerkartene, .bak-filene og loggen.
        /// Deretter fjernes innstillingene og nummerkartene fra programmappen, som ved <see cref="Opprett"/>.</summary>
        public static string FlyttGammeltOppsett(string rot, string navn, Action<string> logg)
        {
            if (logg == null) logg = s => { };
            if (!Finnes(rot, navn)) return Opprett(rot, navn, null, logg);
            string maal = ProsjektMappe(rot, Liste(rot).First(n => string.Equals(n, navn, StringComparison.OrdinalIgnoreCase)));
            foreach (var d in new[] { "konfig", "mapping", "kodemapping", "logg", KundefilerNavn, BackupNavn })
                Directory.CreateDirectory(Path.Combine(maal, d));
            KopierNye(Path.Combine(rot, "mapping"), Path.Combine(maal, "mapping"), f => f.EndsWith(".json", StringComparison.OrdinalIgnoreCase));
            KopierNye(Path.Combine(rot, "kodemapping"), Path.Combine(maal, "kodemapping"), f => true);
            KopierNye(Path.Combine(rot, "logg"), Path.Combine(maal, "logg"), f => !string.Equals(Path.GetFileName(f), "sist_sitat.txt", StringComparison.OrdinalIgnoreCase));
            string innTil = Path.Combine(maal, "konfig", "innstillinger.json");
            File.Copy(Path.Combine(rot, "konfig", "innstillinger.json"), innTil, false);
            TryggSlett(Path.Combine(rot, "konfig", "innstillinger.json"), logg);
            string km = Path.Combine(rot, "kodemapping");
            if (Directory.Exists(km)) foreach (var f in Directory.GetFiles(km).Where(ErNummerkart)) TryggSlett(f, logg);
            logg(Sprak.T("Oppsettet fra programmappen (innstillinger, mapping, kodemapping, nummerkart og logg) er flyttet inn i prosjektet «{0}».", Path.GetFileName(maal)));
            return maal;
        }

        /// <summary>Sjekker et nytt prosjektnavn. Gir feilteksten, eller null når navnet kan brukes.
        /// Navnet blir et mappenavn, så tegn som Windows ikke tillater i mappenavn, avvises.</summary>
        public static string SjekkNavn(string rot, string navn)
        {
            navn = (navn ?? "").Trim();
            if (navn.Length == 0) return Sprak.T("Skriv inn et navn på prosjektet.");
            if (navn.Length > MaksLengde) return Sprak.T("Prosjektnavnet kan ha høyst {0} tegn.", MaksLengde);
            char[] ugyldige = Path.GetInvalidFileNameChars().Concat(new[] { '<', '>', ':', '"', '/', '\\', '|', '?', '*' }).ToArray();
            if (navn.IndexOfAny(ugyldige) >= 0 || navn.Any(c => c < 32))
                return Sprak.T("Prosjektnavnet kan ikke inneholde disse tegnene: {0}", "\\ / : * ? \" < > |");
            if (navn.StartsWith(".") || navn.EndsWith("."))
                return Sprak.T("Prosjektnavnet kan ikke begynne eller slutte med punktum.");
            string grunn = navn.Split('.')[0].Trim().ToUpperInvariant();
            if (Reservert.Contains(grunn)) return Sprak.T("«{0}» er et reservert navn i Windows og kan ikke brukes.", navn);
            if (Finnes(rot, navn)) return Sprak.T("Prosjektet «{0}» finnes allerede.", navn);
            return null;
        }

        /// <summary>
        /// Lager et nytt prosjekt og gir mappen. Uten <paramref name="kopierFra"/> brukes malen i programmappen; finnes oppsettet fra før 1.73
        /// (<see cref="HarGammeltOppsett"/>), flyttes det inn (innstillinger, nummerkart og logg). Med <paramref name="kopierFra"/> kopieres
        /// innstillingene, mappingen og kodemappingen fra det prosjektet, men ikke nummerkart, logg eller kundefiler, og stegene som hentet fra fil,
        /// settes tilbake til SQL (filene ligger i det andre prosjektets Kundefiler).
        /// Prosjektet bygges i en midlertidig mappe og får navnet først når alt er kopiert, så en feil aldri gir et halvferdig prosjekt.
        /// </summary>
        public static string Opprett(string rot, string navn, string kopierFra, Action<string> logg)
        {
            return Opprett(rot, navn, kopierFra, null, logg);
        }

        /// <summary>Fra 1.85: som over, og er <paramref name="fraSystem"/> satt (prosjekt fra MAL), flettes kildedelen av det systemet inn
        /// i det nye prosjektet før det får navnet sitt (<see cref="FraSystemer.Flett"/>).</summary>
        public static string Opprett(string rot, string navn, string kopierFra, FraSystemDef fraSystem, Action<string> logg)
        {
            navn = (navn ?? "").Trim();
            string feil = SjekkNavn(rot, navn);
            if (feil != null) throw new InvalidOperationException(feil);
            if (logg == null) logg = s => { };
            string fra = null;
            if (!string.IsNullOrEmpty(kopierFra))
            {
                if (!Finnes(rot, kopierFra)) throw new InvalidOperationException(Sprak.T("Prosjektet «{0}» finnes ikke.", kopierFra));
                fra = ProsjektMappe(rot, Liste(rot).First(n => string.Equals(n, kopierFra.Trim(), StringComparison.OrdinalIgnoreCase)));
            }
            bool gammelt = fra == null && File.Exists(Path.Combine(rot, "konfig", "innstillinger.json")) && Liste(rot).Count == 0;

            Directory.CreateDirectory(Mappe(rot));
            string tmp = Path.Combine(Mappe(rot), ".ny_" + Guid.NewGuid().ToString("N"));
            string maal = ProsjektMappe(rot, navn);
            try
            {
                foreach (var d in new[] { "konfig", "mapping", "kodemapping", "logg", KundefilerNavn, BackupNavn })
                    Directory.CreateDirectory(Path.Combine(tmp, d));
                string kilde = fra ?? rot;
                // Mapping: alle .json-filene
                KopierFiler(Path.Combine(kilde, "mapping"), Path.Combine(tmp, "mapping"), f => f.EndsWith(".json", StringComparison.OrdinalIgnoreCase));
                // Kodemapping: CSV-filene. Nummerkartene hører til databasen de er kjørt mot og følger bare med når det gamle oppsettet flyttes inn.
                KopierFiler(Path.Combine(kilde, "kodemapping"), Path.Combine(tmp, "kodemapping"),
                    f => gammelt || (!ErNummerkart(f) && !f.EndsWith(".bak", StringComparison.OrdinalIgnoreCase)));
                string innTil = Path.Combine(tmp, "konfig", "innstillinger.json");
                if (fra != null)
                {
                    string innFra = Path.Combine(fra, "konfig", "innstillinger.json");
                    if (File.Exists(innFra)) File.Copy(innFra, innTil);
                    else KopierEksempel(rot, innTil);
                    NullstillFilvalg(innTil);
                }
                else if (gammelt) File.Copy(Path.Combine(rot, "konfig", "innstillinger.json"), innTil);
                else KopierEksempel(rot, innTil);
                if (gammelt)
                    KopierFiler(Path.Combine(rot, "logg"), Path.Combine(tmp, "logg"), f => !string.Equals(Path.GetFileName(f), "sist_sitat.txt", StringComparison.OrdinalIgnoreCase));
                if (fraSystem != null) FraSystemer.Flett(fraSystem, tmp, logg);

                Directory.Move(tmp, maal);
            }
            catch
            {
                try { if (Directory.Exists(tmp)) SlettMappe(tmp); } catch (Exception) { }
                throw;
            }

            if (gammelt)
            {
                // Det gamle oppsettet er nå i prosjektet. Innstillingene og nummerkartene i programmappen fjernes (de gjelder kundens base),
                // så de ikke flyttes en gang til og ikke brukes som mal. Mapping og kodemapping blir stående som mal for nye prosjekter.
                TryggSlett(Path.Combine(rot, "konfig", "innstillinger.json"), logg);
                string km = Path.Combine(rot, "kodemapping");
                if (Directory.Exists(km)) foreach (var f in Directory.GetFiles(km).Where(ErNummerkart)) TryggSlett(f, logg);
                logg(Sprak.T("Oppsettet fra programmappen (innstillinger, mapping, kodemapping, nummerkart og logg) er flyttet inn i prosjektet «{0}».", navn));
            }
            else if (fra != null) logg(Sprak.T("Prosjektet «{0}» er laget som kopi av «{1}» (innstillinger, mapping og kodemapping; ikke nummerkart, logg eller kundefiler).", navn, Path.GetFileName(fra)));
            else logg(Sprak.T("Prosjektet «{0}» er laget fra malen i programmappen.", navn));
            return maal;
        }

        /// <summary>Sletter et prosjekt med alt innhold: innstillinger, mapping, kodemapping, nummerkart, logg og kundefiler.
        /// Stien sjekkes, så bare en mappe rett under Prosjekter\ kan slettes.</summary>
        public static void Slett(string rot, string navn)
        {
            navn = (navn ?? "").Trim();
            if (!Finnes(rot, navn)) throw new InvalidOperationException(Sprak.T("Prosjektet «{0}» finnes ikke.", navn));
            string m = Path.GetFullPath(ProsjektMappe(rot, navn)).TrimEnd(Path.DirectorySeparatorChar);
            string forelder = Path.GetFullPath(Mappe(rot)).TrimEnd(Path.DirectorySeparatorChar);
            if (!string.Equals(Path.GetDirectoryName(m), forelder, StringComparison.OrdinalIgnoreCase) || navn.Contains("..") || navn.IndexOfAny(new[] { '/', '\\' }) >= 0)
                throw new InvalidOperationException(Sprak.T("Prosjektet «{0}» finnes ikke.", navn));
            SlettMappe(m);
            if (string.Equals(LesSist(rot), navn, StringComparison.OrdinalIgnoreCase)) TryggSlett(Path.Combine(rot, "konfig", SistFilNavn), null);
        }

        public static string LesSist(string rot)
        {
            try
            {
                string f = Path.Combine(rot, "konfig", SistFilNavn);
                return File.Exists(f) ? File.ReadAllText(f, Encoding.UTF8).Trim() : null;
            }
            catch (Exception) { return null; }
        }

        public static void LagreSist(string rot, string navn)
        {
            try
            {
                Directory.CreateDirectory(Path.Combine(rot, "konfig"));
                File.WriteAllText(Path.Combine(rot, "konfig", SistFilNavn), navn ?? "", new UTF8Encoding(false));
            }
            catch (Exception) { }
        }

        /// <summary>Språket dialogen vises på: fra prosjektet som ble åpnet sist, ellers fra det gamle oppsettet, ellers norsk.</summary>
        public static string DialogSprak(string rot)
        {
            string sist = LesSist(rot);
            var kandidater = new List<string>();
            if (!string.IsNullOrEmpty(sist)) kandidater.Add(Path.Combine(ProsjektMappe(rot, sist), "konfig", "innstillinger.json"));
            kandidater.Add(Path.Combine(rot, "konfig", "innstillinger.json"));
            foreach (var f in kandidater)
            {
                try
                {
                    if (!File.Exists(f)) continue;
                    var raa = new System.Web.Script.Serialization.JavaScriptSerializer().Deserialize<Dictionary<string, object>>(File.ReadAllText(f, Encoding.UTF8));
                    object s;
                    if (raa != null && raa.TryGetValue("Sprak", out s) && s is string && ((string)s).Length > 0) return (string)s;
                }
                catch (Exception) { }
            }
            return "no";
        }

        public static bool ErNummerkart(string fil)
        {
            string n = Path.GetFileName(fil) ?? "";
            return n.StartsWith("nummerkart_", StringComparison.OrdinalIgnoreCase) && n.EndsWith(".csv", StringComparison.OrdinalIgnoreCase);
        }

        // ------------------------------------------------------------------ hjelpere

        private static void KopierFiler(string fra, string til, Func<string, bool> ta)
        {
            if (!Directory.Exists(fra)) return;
            foreach (var f in Directory.GetFiles(fra))
                if (ta(f)) File.Copy(f, Path.Combine(til, Path.GetFileName(f)), true);
        }

        /// <summary>Kopierer filene som ikke finnes i målmappen fra før.</summary>
        private static void KopierNye(string fra, string til, Func<string, bool> ta)
        {
            if (!Directory.Exists(fra)) return;
            foreach (var f in Directory.GetFiles(fra))
            {
                string m = Path.Combine(til, Path.GetFileName(f));
                if (ta(f) && !File.Exists(m)) File.Copy(f, m);
            }
        }

        private static void KopierEksempel(string rot, string innTil)
        {
            string eks = Path.Combine(rot, "konfig", "innstillinger.eksempel.json");
            if (File.Exists(eks)) File.Copy(eks, innTil);
        }

        /// <summary>Kopien skal ikke peke på filer i det andre prosjektet: alle steg settes til SQL, og filen i Fri Data Import tømmes.</summary>
        private static void NullstillFilvalg(string fil)
        {
            if (!File.Exists(fil)) return;
            var js = new System.Web.Script.Serialization.JavaScriptSerializer();
            var raa = js.Deserialize<Dictionary<string, object>>(File.ReadAllText(fil, Encoding.UTF8)) ?? new Dictionary<string, object>();
            bool endret = false;
            if (raa.ContainsKey("StegKilder")) { raa["StegKilder"] = new List<object>(); endret = true; }
            object di;
            if (raa.TryGetValue("DataImport", out di) && di is Dictionary<string, object>)
            {
                var d = (Dictionary<string, object>)di;
                if (d.ContainsKey("Fil")) { d["Fil"] = ""; d["FraFil"] = false; endret = true; }
            }
            if (endret) File.WriteAllText(fil, Json.Pen(js.Serialize(raa)), Encoding.UTF8);
        }

        private static void SlettMappe(string m)
        {
            // Skrivebeskyttede filer (f.eks. kopiert fra en CD eller med Excel åpen tidligere) hindrer ellers Directory.Delete
            foreach (var f in Directory.GetFiles(m, "*", SearchOption.AllDirectories))
                try { File.SetAttributes(f, FileAttributes.Normal); } catch (Exception) { }
            Directory.Delete(m, true);
        }

        private static void TryggSlett(string f, Action<string> logg)
        {
            try { if (File.Exists(f)) File.Delete(f); }
            catch (Exception ex) { if (logg != null) logg(Sprak.T("Kunne ikke fjerne {0}: {1}", f, ex.Message)); }
        }
    }
}
