using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Web.Script.Serialization;

namespace Konverteringsfabrikken
{
    /// <summary>Et Fra system i biblioteket (fra 1.85). M3 og M3 (fil) er innebygde: kilden deres er malen i programmappen
    /// (mapping\, kodemapping\). Egne systemer ligger i FraSystemer\&lt;Id&gt;\ med system.json, mapping\ (kildedelen per steg),
    /// avstemming i mapping\avstemming.json og kodemapping\.</summary>
    public class FraSystemDef
    {
        public const string TypeSql = "SQL", TypeFil = "FIL";
        public string Id { get; set; }
        public string Navn { get; set; }
        /// <summary><see cref="TypeSql"/> = SQL eller fil per steg (som M3), <see cref="TypeFil"/> = bare filimport.</summary>
        public string Type { get; set; }
        [ScriptIgnore]
        public bool Innebygd { get; set; }
        /// <summary>Mappen som har mapping\ og kodemapping\ for systemet (programmappen for M3).</summary>
        [ScriptIgnore]
        public string Mappe { get; set; }
        [ScriptIgnore]
        public bool KunFil { get { return string.Equals(Type, TypeFil, StringComparison.OrdinalIgnoreCase); } }
        /// <summary>Teksten i nedtrekkslistene: navnet, og for egne systemer om det er SQL eller bare fil.</summary>
        [ScriptIgnore]
        public string Visning
        {
            get { return Innebygd ? Navn : Navn + " (" + (KunFil ? Sprak.T("bare fil") : Sprak.T("SQL eller fil")) + ")"; }
        }
    }

    /// <summary>
    /// Biblioteket med Fra system (fra 1.85, Tom 10.11.2026). Malprosjektet MAL har bare Visma Business-siden av mappingen
    /// (alle feltene, faste verdier og sekvenser). Når et prosjekt lages fra MAL, velges et Fra system, og kildedelen flettes inn
    /// (<see cref="Flett"/>): linjene som er mappet i systemet erstatter linjene med samme Visma Business-felt, og KildeSql,
    /// Sortering, avstemmingen og kodemappingen fylles inn. Et eget system kan lagres tilbake fra et prosjekt (<see cref="LagreFraProsjekt"/>).
    /// </summary>
    public static class FraSystemer
    {
        public const string MappeNavn = "FraSystemer";
        public const string DefFil = "system.json";
        public const string AvstemmingFil = "avstemming.json";
        public const int MaksLengde = 60;

        private static string T(string tekst, params object[] a) { return Sprak.T(tekst, a); }

        public static string Mappe(string rot) { return Path.Combine(rot, MappeNavn); }

        /// <summary>M3, M3 (fil) og de egne systemene i FraSystemer\, sortert på navn.</summary>
        public static List<FraSystemDef> Liste(string rot)
        {
            var liste = new List<FraSystemDef>
            {
                new FraSystemDef { Id = Innstillinger.SystemM3, Navn = "M3", Type = FraSystemDef.TypeSql, Innebygd = true, Mappe = rot },
                new FraSystemDef { Id = Innstillinger.SystemM3Fil, Navn = T("M3 (fil)"), Type = FraSystemDef.TypeFil, Innebygd = true, Mappe = rot }
            };
            string m = Mappe(rot);
            if (!Directory.Exists(m)) return liste;
            var egne = new List<FraSystemDef>();
            foreach (var d in Directory.GetDirectories(m))
            {
                string fil = Path.Combine(d, DefFil);
                if (!File.Exists(fil) || Path.GetFileName(d).StartsWith(".")) continue;
                try
                {
                    var s = new JavaScriptSerializer().Deserialize<FraSystemDef>(File.ReadAllText(fil, Encoding.UTF8));
                    if (s == null) continue;
                    s.Id = Path.GetFileName(d);
                    if (string.IsNullOrWhiteSpace(s.Navn)) s.Navn = s.Id;
                    if (!string.Equals(s.Type, FraSystemDef.TypeFil, StringComparison.OrdinalIgnoreCase)) s.Type = FraSystemDef.TypeSql;
                    else s.Type = FraSystemDef.TypeFil;
                    s.Mappe = d;
                    egne.Add(s);
                }
                catch (Exception) { }
            }
            liste.AddRange(egne.OrderBy(s => s.Navn, StringComparer.CurrentCultureIgnoreCase));
            return liste;
        }

        public static FraSystemDef Finn(string rot, string id)
        {
            return Liste(rot).FirstOrDefault(s => string.Equals(s.Id, (id ?? "").Trim(), StringComparison.OrdinalIgnoreCase));
        }

        /// <summary>Feilmelding for et ugyldig navn på et nytt Fra system, eller null. Navnet blir navnet på mappen i FraSystemer\.</summary>
        public static string SjekkNavn(string rot, string navn)
        {
            navn = (navn ?? "").Trim();
            if (navn.Length == 0) return T("Skriv inn et navn på Fra system.");
            if (navn.Length > MaksLengde) return T("Navnet kan ha høyst {0} tegn.", MaksLengde);
            if (navn.IndexOfAny(Path.GetInvalidFileNameChars()) >= 0 || navn.StartsWith(".") || navn.EndsWith("."))
                return T("Navnet «{0}» kan ikke brukes som mappenavn. Unngå tegnene \\ / : * ? \" < > | og punktum først eller sist.", navn);
            var reservert = new[] { "CON", "PRN", "AUX", "NUL", "COM1", "COM2", "COM3", "COM4", "COM5", "COM6", "COM7", "COM8", "COM9",
                "LPT1", "LPT2", "LPT3", "LPT4", "LPT5", "LPT6", "LPT7", "LPT8", "LPT9", Innstillinger.SystemIngen, Innstillinger.SystemM3, Innstillinger.SystemM3Fil };
            if (reservert.Any(r => string.Equals(r, navn, StringComparison.OrdinalIgnoreCase)))
                return T("Navnet «{0}» er reservert. Velg et annet navn.", navn);
            if (Liste(rot).Any(s => string.Equals(s.Id, navn, StringComparison.OrdinalIgnoreCase) || string.Equals(s.Navn, navn, StringComparison.OrdinalIgnoreCase)))
                return T("Fra system «{0}» finnes allerede.", navn);
            return null;
        }

        /// <summary>Lager et nytt, tomt Fra system i FraSystemer\&lt;navn&gt;\ (system.json, mapping\ og kodemapping\).</summary>
        public static FraSystemDef Opprett(string rot, string navn, string type)
        {
            navn = (navn ?? "").Trim();
            string feil = SjekkNavn(rot, navn);
            if (feil != null) throw new InvalidOperationException(feil);
            string d = Path.Combine(Mappe(rot), navn);
            Directory.CreateDirectory(Path.Combine(d, "mapping"));
            Directory.CreateDirectory(Path.Combine(d, "kodemapping"));
            string t = string.Equals(type, FraSystemDef.TypeFil, StringComparison.OrdinalIgnoreCase) ? FraSystemDef.TypeFil : FraSystemDef.TypeSql;
            var def = new Dictionary<string, object> { { "Id", navn }, { "Navn", navn }, { "Type", t } };
            File.WriteAllText(Path.Combine(d, DefFil), Json.Skriv(def, "\n") + "\n", new UTF8Encoding(false));
            return new FraSystemDef { Id = navn, Navn = navn, Type = t, Mappe = d };
        }

        // ------------------------------------------------------------------ fletting inn i et prosjekt

        /// <summary>Fletter kildedelen av <paramref name="sys"/> inn i prosjektet i <paramref name="prosjekt"/> (mappen med mapping\,
        /// kodemapping\ og konfig\), og setter Fra system i prosjektets innstillinger. Gir antall linjer som ble mappet.</summary>
        public static int Flett(FraSystemDef sys, string prosjekt, Action<string> logg)
        {
            if (sys == null) throw new ArgumentNullException("sys");
            if (logg == null) logg = s => { };
            int linjer = 0;
            string pm = Path.Combine(prosjekt, "mapping"), sm = Path.Combine(sys.Mappe, "mapping");
            if (Directory.Exists(pm))
            {
                foreach (var fil in Directory.GetFiles(pm, "*.json"))
                {
                    string kilde = Path.Combine(sm, Path.GetFileName(fil));
                    if (!File.Exists(kilde)) continue;
                    if (string.Equals(Path.GetFileName(fil), AvstemmingFil, StringComparison.OrdinalIgnoreCase)) { FlettAvstemming(fil, kilde); continue; }
                    linjer += FlettSteg(fil, kilde);
                }
            }
            // Kodemappingen i systemet erstatter prosjektets (koden i kildesystemet → nummeret i Visma Business)
            string sk = Path.Combine(sys.Mappe, "kodemapping"), pk = Path.Combine(prosjekt, "kodemapping");
            if (Directory.Exists(sk))
            {
                Directory.CreateDirectory(pk);
                foreach (var f in Directory.GetFiles(sk, "*.csv").Where(f => !Prosjekter.ErNummerkart(f)))
                    File.Copy(f, Path.Combine(pk, Path.GetFileName(f)), true);
            }
            string innFil = Path.Combine(prosjekt, "konfig", "innstillinger.json");
            Directory.CreateDirectory(Path.GetDirectoryName(innFil));
            var inn = Innstillinger.Les(innFil);
            inn.FraSystem = sys.Id;
            inn.FraSystemNavn = sys.Innebygd ? "" : sys.Navn;
            inn.FraSystemType = sys.Innebygd ? "" : sys.Type;
            inn.LagreFraSystem(innFil);
            logg(T("Fra system «{0}» er lagt inn i prosjektet ({1} mappede linjer).", sys.Navn, linjer));
            return linjer;
        }

        /// <summary>Linjene som er mappet i kilden, erstatter linjene med samme Maal i prosjektet og kommer først; resten av prosjektets
        /// linjer følger i samme rekkefølge. KildeSql og Sortering hentes fra kilden, og Beskrivelse, Merknad og Oversettelser når kilden har dem.</summary>
        public static int FlettSteg(string prosjektFil, string kildeFil)
        {
            string linjeskift; bool bom; bool slutt;
            var p = LesJson(prosjektFil, out bom, out linjeskift, out slutt);
            string ls2; bool b2, s2;
            var k = LesJson(kildeFil, out b2, out ls2, out s2);
            var kildeLinjer = Liste(k, "Kolonner").OfType<Dictionary<string, object>>().Where(ErMappet).ToList();
            var brukt = new HashSet<string>(kildeLinjer.Select(Maal), StringComparer.OrdinalIgnoreCase);
            var ny = new List<object>();
            ny.AddRange(kildeLinjer.Cast<object>());
            ny.AddRange(Liste(p, "Kolonner").Where(o => !(o is Dictionary<string, object>) || !brukt.Contains(Maal((Dictionary<string, object>)o))));
            p["Kolonner"] = ny;
            foreach (var n in new[] { "KildeSql", "Sortering" }) if (k.ContainsKey(n)) p[n] = k[n];
            if (k.ContainsKey("Beskrivelse"))
                foreach (var n in new[] { "Beskrivelse", "Merknad", "Oversettelser" }) if (k.ContainsKey(n)) p[n] = k[n];
            SkrivJson(prosjektFil, p, bom, linjeskift, slutt);
            return kildeLinjer.Count;
        }

        /// <summary>Kontrollene med samme navn får KildeSql, FilVerdi og FilNokkel fra kilden. Kontroller som bare finnes i kilden, legges til.</summary>
        public static void FlettAvstemming(string prosjektFil, string kildeFil)
        {
            string linjeskift; bool bom; bool slutt;
            var p = LesJson(prosjektFil, out bom, out linjeskift, out slutt);
            string ls2; bool b2, s2;
            var k = LesJson(kildeFil, out b2, out ls2, out s2);
            var pk = Liste(p, "Kontroller").OfType<Dictionary<string, object>>().ToList();
            var alle = Liste(p, "Kontroller");
            foreach (var kk in Liste(k, "Kontroller").OfType<Dictionary<string, object>>())
            {
                string navn = Tekst(kk, "Navn");
                var m = pk.FirstOrDefault(x => string.Equals(Tekst(x, "Navn"), navn, StringComparison.OrdinalIgnoreCase));
                if (m == null) { alle.Add(kk); continue; }
                foreach (var n in new[] { "KildeSql", "FilVerdi", "FilNokkel" }) if (kk.ContainsKey(n)) m[n] = kk[n];
            }
            p["Kontroller"] = alle;
            SkrivJson(prosjektFil, p, bom, linjeskift, slutt);
        }

        // ------------------------------------------------------------------ lagre tilbake fra et prosjekt

        /// <summary>Lagrer kildedelen av prosjektets mapping i et eget Fra system: per steg Id, KildeSql, Sortering og linjene som er mappet;
        /// avstemmingen (Navn, KildeSql, FilVerdi, FilNokkel) og kodemappingen (uten nummerkart og .bak). Gir antall mappede linjer.
        /// M3 og M3 (fil) kan ikke endres her: kilden deres er malen i programmappen.</summary>
        public static int LagreFraProsjekt(FraSystemDef sys, string prosjekt, Action<string> logg)
        {
            if (sys == null) throw new ArgumentNullException("sys");
            if (sys.Innebygd) throw new InvalidOperationException(T("{0} er innebygd og lagres ikke herfra. Endringer i M3-mappingen gjøres i malen i programmappen.", sys.Navn));
            if (logg == null) logg = s => { };
            string pm = Path.Combine(prosjekt, "mapping"), sm = Path.Combine(sys.Mappe, "mapping");
            Directory.CreateDirectory(sm);
            int linjer = 0, steg = 0;
            foreach (var fil in Directory.GetFiles(pm, "*.json"))
            {
                string linjeskift; bool bom; bool slutt;
                var p = LesJson(fil, out bom, out linjeskift, out slutt);
                var ut = new Dictionary<string, object>();
                string maalFil = Path.Combine(sm, Path.GetFileName(fil));
                if (p.ContainsKey("Kontroller"))
                {
                    var kontroller = new List<object>();
                    foreach (var kk in Liste(p, "Kontroller").OfType<Dictionary<string, object>>())
                    {
                        var d = new Dictionary<string, object>();
                        foreach (var n in new[] { "Navn", "KildeSql", "FilVerdi", "FilNokkel" }) if (kk.ContainsKey(n) && kk[n] != null) d[n] = kk[n];
                        kontroller.Add(d);
                    }
                    ut["Kontroller"] = kontroller;
                }
                else
                {
                    foreach (var n in new[] { "Id", "KildeSql", "Sortering" }) if (p.ContainsKey(n)) ut[n] = p[n];
                    var mappet = Liste(p, "Kolonner").OfType<Dictionary<string, object>>().Where(ErMappet).ToList();
                    ut["Kolonner"] = mappet.Cast<object>().ToList();
                    linjer += mappet.Count; steg++;
                }
                SkrivJson(maalFil, ut, false, linjeskift, true);
            }
            string pk = Path.Combine(prosjekt, "kodemapping"), sk = Path.Combine(sys.Mappe, "kodemapping");
            if (Directory.Exists(pk))
            {
                Directory.CreateDirectory(sk);
                foreach (var f in Directory.GetFiles(pk, "*.csv").Where(f => !Prosjekter.ErNummerkart(f)))
                    File.Copy(f, Path.Combine(sk, Path.GetFileName(f)), true);
            }
            logg(T("Fra system «{0}» er lagret i {1}: {2} steg og {3} mappede linjer, avstemmingen og kodemappingen.", sys.Navn, sys.Mappe, steg, linjer));
            return linjer;
        }

        // ------------------------------------------------------------------ hjelpere

        private static bool ErMappet(Dictionary<string, object> d)
        {
            return (d.ContainsKey("Konstant") && d["Konstant"] != null) || Tekst(d, "Sekvens").Length > 0 || Tekst(d, "Kilde").Length > 0;
        }

        private static string Maal(Dictionary<string, object> d) { return Tekst(d, "Maal"); }

        private static string Tekst(Dictionary<string, object> d, string n)
        {
            object v;
            return d != null && d.TryGetValue(n, out v) && v != null ? v.ToString().Trim() : "";
        }

        private static List<object> Liste(Dictionary<string, object> d, string n)
        {
            object v;
            if (d.TryGetValue(n, out v) && v is System.Collections.IEnumerable && !(v is string))
                return ((System.Collections.IEnumerable)v).Cast<object>().ToList();
            return new List<object>();
        }

        private static Dictionary<string, object> LesJson(string fil, out bool bom, out string linjeskift, out bool slutt)
        {
            byte[] raa = File.ReadAllBytes(fil);
            bom = raa.Length >= 3 && raa[0] == 0xEF && raa[1] == 0xBB && raa[2] == 0xBF;
            string tekst = new UTF8Encoding(false).GetString(raa, bom ? 3 : 0, raa.Length - (bom ? 3 : 0));
            linjeskift = tekst.Contains("\r\n") ? "\r\n" : "\n";
            slutt = tekst.TrimEnd(' ', '\t').EndsWith("\n");
            var js = new JavaScriptSerializer();
            js.MaxJsonLength = int.MaxValue;
            var rot = js.DeserializeObject(tekst) as Dictionary<string, object>;
            if (rot == null) throw new InvalidOperationException(T("{0} er ikke en gyldig mapping-fil.", Path.GetFileName(fil)));
            return rot;
        }

        private static void SkrivJson(string fil, Dictionary<string, object> verdi, bool bom, string linjeskift, bool slutt)
        {
            File.WriteAllText(fil, Json.Skriv(verdi, linjeskift) + (slutt ? linjeskift : ""), new UTF8Encoding(bom));
        }
    }
}
