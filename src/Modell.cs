using System;
using System.Collections.Generic;
using System.IO;
using System.Data.SqlClient;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Web.Script.Serialization;

namespace Konverteringsfabrikken
{
    /// <summary>Innstillinger fra konfig\innstillinger.json.</summary>
    public class Innstillinger
    {
        /// <summary>SQL Server-instansen der både M3- og Visma Business-databasen ligger, for eksempel SERVER eller SERVER\INSTANS.</summary>
        public string SqlInstans { get; set; }
        public string M3Database { get; set; }
        public string M3Skjema { get; set; }
        public int Firma { get; set; }
        public string Divisjon { get; set; }
        public string VbDatabase { get; set; }
        /// <summary>SQL-login som brukes mot både M3 og Visma Business. Standard er sa.</summary>
        public string SqlLogin { get; set; }
        /// <summary>Passordet kryptert med Windows DPAPI for innlogget Windows-bruker (base64). Aldri i klartekst på disk.</summary>
        public string SqlPassordKryptert { get; set; }

        /// <summary>Passordet i klartekst. Bare i minnet, lagres aldri som det er.</summary>
        [ScriptIgnore]
        public string SqlPassord { get; set; }
        /// <summary>true hvis det lagrede passordet ikke kunne dekrypteres (annen Windows-bruker eller maskin).</summary>
        [ScriptIgnore]
        public bool PassordUlesbart { get; set; }
        /// <summary>Språket programmet sist ble brukt med: no, sv, da eller en.</summary>
        public string Sprak { get; set; }
        public int FraAar { get; set; }
        public int Batchstorrelse { get; set; }
        public int KommandoTimeoutSek { get; set; }
        /// <summary>Om databasetriggere i Visma Business skal kjøres ved import. Standard av (som ved masseinnlasting).</summary>
        public bool KjorTriggere { get; set; }
        public string BackupMappe { get; set; }
        public List<NummerSerie> Nummerserier { get; set; }
        /// <summary>Kilde per importsteg: SQL mot M3 (standard) eller fil, og sist valgte fil. Settes med avkrysningsboksen Fil/SQL.</summary>
        public List<StegKilde> StegKilder { get; set; }
        /// <summary>Størrelse og plassering på hovedvinduet sist programmet ble lukket. null før første lukking.</summary>
        public VinduPlass Vindu { get; set; }
        /// <summary>Siste valg i vinduet Data import (fra 1.51): tabell, skript og datakilde. null før første bruk.</summary>
        public DataImportValg DataImport { get; set; }

        public Innstillinger()
        {
            StegKilder = new List<StegKilde>();
            Sprak = "no";
            SqlInstans = ""; M3Database = ""; VbDatabase = ""; SqlLogin = "sa"; SqlPassord = "";
            M3Skjema = "MVXJDTA";
            Divisjon = "";
            FraAar = 2015;
            Batchstorrelse = 5000;
            KommandoTimeoutSek = 3600;
            KjorTriggere = false;
            Nummerserier = new List<NummerSerie>();
        }

        public static Innstillinger Les(string fil)
        {
            if (!File.Exists(fil))
            {
                // Første start etter nedlasting fra Git: bruk eksempelfilen som mal
                string eksempel = Path.Combine(Path.GetDirectoryName(fil) ?? "", "innstillinger.eksempel.json");
                if (!File.Exists(eksempel)) return new Innstillinger();
                fil = eksempel;
            }
            var js = new JavaScriptSerializer();
            string tekst = File.ReadAllText(fil, Encoding.UTF8);
            var inn = js.Deserialize<Innstillinger>(tekst);
            inn.HentGamleTilkoblinger(js.Deserialize<Dictionary<string, object>>(tekst));
            inn.SqlPassord = "";
            if (!string.IsNullOrEmpty(inn.SqlPassordKryptert))
            {
                try { inn.SqlPassord = Dekrypter(inn.SqlPassordKryptert); }
                catch (Exception) { inn.PassordUlesbart = true; }
            }
            return inn;
        }

        public void Lagre(string fil)
        {
            SqlPassordKryptert = string.IsNullOrEmpty(SqlPassord) ? "" : Krypter(SqlPassord);
            var js = new JavaScriptSerializer();
            File.WriteAllText(fil, Json.Pen(js.Serialize(this)), Encoding.UTF8);
        }

        /// <summary>Tilkoblingsstreng til M3 med SQL-pålogging.</summary>
        public string M3Tilkobling() { return Tilkobling(M3Database, "M3"); }

        /// <summary>Tilkoblingsstreng til Visma Business med SQL-pålogging.</summary>
        public string VbTilkobling() { return Tilkobling(VbDatabase, "Visma Business"); }

        /// <summary>Tilkobling til master på samme instans. Brukes ved gjenoppretting, der Visma Business-databasen ikke kan være i bruk.</summary>
        public string MasterTilkobling() { return Tilkobling("master", "master"); }

        /// <summary>Tilkobling til en valgfri database på samme instans, med samme pålogging. Brukes av Data import (fra 1.51).</summary>
        public string DatabaseTilkobling(string database) { return Tilkobling(database, database); }

        private string Tilkobling(string database, string hva)
        {
            if (string.IsNullOrWhiteSpace(SqlInstans)) throw new InvalidOperationException(Konverteringsfabrikken.Sprak.T("SQL-instans er ikke fylt inn."));
            if (string.IsNullOrWhiteSpace(database)) throw new InvalidOperationException(Konverteringsfabrikken.Sprak.T("Database for {0} er ikke fylt inn.", hva));
            if (string.IsNullOrWhiteSpace(SqlLogin)) throw new InvalidOperationException(Konverteringsfabrikken.Sprak.T("SQL-login er ikke fylt inn."));
            var b = new SqlConnectionStringBuilder();
            b.DataSource = SqlInstans.Trim();
            b.InitialCatalog = database.Trim();
            b.IntegratedSecurity = false;
            b.UserID = SqlLogin.Trim();
            b.Password = SqlPassord ?? "";
            b.ConnectTimeout = 30;
            b.PersistSecurityInfo = false;
            b.ApplicationName = "Konverteringsfabrikken";
            return b.ConnectionString;
        }

        /// <summary>Eldre innstillingsfiler hadde hele tilkoblingsstrenger (M3Tilkobling, VbTilkobling) eller egne instanser (M3Instans, VbInstans).
        /// Plukk ut instans og database derfra. Visma Business-instansen vinner hvis de er ulike.</summary>
        private void HentGamleTilkoblinger(Dictionary<string, object> raa)
        {
            if (raa == null) return;
            object v;
            if (string.IsNullOrEmpty(M3Database) && raa.TryGetValue("M3Tilkobling", out v) && v != null) HentFra(v.ToString(), true);
            if (string.IsNullOrEmpty(VbDatabase) && raa.TryGetValue("VbTilkobling", out v) && v != null) HentFra(v.ToString(), false);
            if (string.IsNullOrEmpty(SqlInstans) && raa.TryGetValue("VbInstans", out v) && v != null) SqlInstans = v.ToString();
            if (string.IsNullOrEmpty(SqlInstans) && raa.TryGetValue("M3Instans", out v) && v != null) SqlInstans = v.ToString();
            if (string.IsNullOrWhiteSpace(SqlLogin)) SqlLogin = "sa";
        }

        private void HentFra(string tilkobling, bool m3)
        {
            SqlConnectionStringBuilder b;
            try { b = new SqlConnectionStringBuilder(tilkobling); }
            catch (Exception) { return; }
            if (m3) M3Database = b.InitialCatalog; else VbDatabase = b.InitialCatalog;
            if (!string.IsNullOrEmpty(b.DataSource) && (string.IsNullOrEmpty(SqlInstans) || !m3)) SqlInstans = b.DataSource;
            if (!string.IsNullOrEmpty(b.UserID)) SqlLogin = b.UserID;
        }

        private static readonly byte[] Entropi = Encoding.UTF8.GetBytes("Konverteringsfabrikken/Exsitec");

        public static string Krypter(string klartekst)
        {
            byte[] data = ProtectedData.Protect(Encoding.UTF8.GetBytes(klartekst), Entropi, DataProtectionScope.CurrentUser);
            return Convert.ToBase64String(data);
        }

        public static string Dekrypter(string kryptert)
        {
            byte[] data = ProtectedData.Unprotect(Convert.FromBase64String(kryptert), Entropi, DataProtectionScope.CurrentUser);
            return Encoding.UTF8.GetString(data);
        }

        public NummerSerie Serie(string serie)
        {
            var s = Nummerserier.FirstOrDefault(n => string.Equals(n.Navn, serie, StringComparison.OrdinalIgnoreCase));
            return s ?? new NummerSerie { Navn = serie, Start = 900000 };
        }

        /// <summary>Kilden for et steg. Steg uten oppføring leses fra M3 med SQL.</summary>
        public StegKilde Kilde(string stegId)
        {
            if (StegKilder == null) StegKilder = new List<StegKilde>();
            var k = StegKilder.FirstOrDefault(x => string.Equals(x.Steg, stegId, StringComparison.OrdinalIgnoreCase));
            return k ?? new StegKilde { Steg = stegId, BrukSql = true, Fil = "" };
        }

        /// <summary>Om steget skal leses fra fil i stedet for fra M3.</summary>
        public bool FraFil(string stegId) { return !Kilde(stegId).BrukSql; }

        /// <summary>Setter kilden for et steg. Filen huskes også når SQL velges, så den foreslås neste gang.</summary>
        public void SettKilde(string stegId, bool brukSql, string fil)
        {
            if (StegKilder == null) StegKilder = new List<StegKilde>();
            var k = StegKilder.FirstOrDefault(x => string.Equals(x.Steg, stegId, StringComparison.OrdinalIgnoreCase));
            if (k == null) { k = new StegKilde { Steg = stegId, Fil = "" }; StegKilder.Add(k); }
            k.BrukSql = brukSql;
            if (fil != null) k.Fil = fil;
        }

        /// <summary>Lagrer bare StegKilder i innstillingsfilen. Resten av filen beholdes som den er, også felt som er endret
        /// i vinduet uten at «Lagre innstillinger» er trykket. Finnes ikke filen, lagres alle innstillingene.</summary>
        public void LagreStegKilder(string fil)
        {
            LagreDel(fil, "StegKilder", (StegKilder ?? new List<StegKilde>())
                .Select(k => new Dictionary<string, object> { { "Steg", k.Steg }, { "BrukSql", k.BrukSql }, { "Fil", k.Fil ?? "" } }).ToList());
        }

        /// <summary>Lagrer bare språkvalget i innstillingsfilen, på samme måte som <see cref="LagreStegKilder"/>.</summary>
        public void LagreSprak(string fil) { LagreDel(fil, "Sprak", Sprak ?? "no"); }

        /// <summary>Lagrer bare vindusstørrelsen i innstillingsfilen, på samme måte som <see cref="LagreStegKilder"/>.</summary>
        public void LagreVindu(string fil)
        {
            if (Vindu == null) return;
            LagreDel(fil, "Vindu", new Dictionary<string, object> {
                { "X", Vindu.X }, { "Y", Vindu.Y }, { "Bredde", Vindu.Bredde }, { "Hoyde", Vindu.Hoyde }, { "Maksimert", Vindu.Maksimert } });
        }

        /// <summary>Lagrer bare valgene i Data import i innstillingsfilen, på samme måte som <see cref="LagreStegKilder"/>.</summary>
        public void LagreDataImport(string fil)
        {
            if (DataImport == null) return;
            LagreDel(fil, "DataImport", new Dictionary<string, object> {
                { "Tabell", DataImport.Tabell ?? "" }, { "Skript", DataImport.Skript ?? "" }, { "FraFil", DataImport.FraFil },
                { "Fil", DataImport.Fil ?? "" }, { "Database", DataImport.Database ?? "" },
                { "KildeTabell", DataImport.KildeTabell ?? "" }, { "Utlesing", DataImport.Utlesing ?? "" } });
        }

        private void LagreDel(string fil, string nokkel, object verdi)
        {
            if (!File.Exists(fil)) { Lagre(fil); return; }
            var js = new JavaScriptSerializer();
            var raa = js.Deserialize<Dictionary<string, object>>(File.ReadAllText(fil, Encoding.UTF8)) ?? new Dictionary<string, object>();
            raa[nokkel] = verdi;
            File.WriteAllText(fil, Json.Pen(js.Serialize(raa)), Encoding.UTF8);
        }
    }

    /// <summary>Hvor et importsteg henter data fra. BrukSql = true: M3 med KildeSql. false: filen i Fil (CSV eller Excel).</summary>
    public class StegKilde
    {
        public string Steg { get; set; }
        public bool BrukSql { get; set; }
        public string Fil { get; set; }
        public StegKilde() { BrukSql = true; Fil = ""; }
    }

    /// <summary>Hovedvinduets plassering og størrelse (normal tilstand) og om det var maksimert.</summary>
    public class VinduPlass
    {
        public int X { get; set; }
        public int Y { get; set; }
        public int Bredde { get; set; }
        public int Hoyde { get; set; }
        public bool Maksimert { get; set; }
    }

    public class NummerSerie
    {
        public string Navn { get; set; }
        public int Start { get; set; }
        /// <summary>true = rene tall fra M3 under startverdien beholdes. false = alle får nytt nummer fra Start.</summary>
        public bool? BeholdTall { get; set; }
    }

    /// <summary>Ett konverteringssteg = én knapp i fabrikken. Lastes fra mapping\*.json.</summary>
    public class StegDef
    {
        public string Id { get; set; }
        public int Rekkefolge { get; set; }
        public string Gruppe { get; set; }
        public string Knapp { get; set; }
        public string Beskrivelse { get; set; }
        public bool? Aktiv { get; set; }
        public string KildeSql { get; set; }
        public string Sortering { get; set; }
        public string MaalTabell { get; set; }
        public List<string> Nokkel { get; set; }
        /// <summary>"insert" eller "hoppOverEksisterende".</summary>
        public string Modus { get; set; }
        public bool StoppVedFeil { get; set; }
        /// <summary>Nekter å kjøre hvis måltabellen allerede har rader (vern mot dobbel import av historikk).</summary>
        public bool KunHvisTom { get; set; }
        public List<KolonneDef> Kolonner { get; set; }
        public string Merknad { get; set; }
        public string Fil { get; set; }
        /// <summary>Oversettelser per språkkode (sv, da, en) av Knapp, Gruppe, Beskrivelse og Merknad. Mangler en, vises den norske teksten.</summary>
        public Dictionary<string, Dictionary<string, string>> Oversettelser { get; set; }

        public string KnappTekst { get { return Konverteringsfabrikken.Sprak.Velg(Knapp, Oversettelser, "Knapp"); } }
        public string GruppeTekst { get { return Konverteringsfabrikken.Sprak.Velg(Gruppe, Oversettelser, "Gruppe"); } }
        public string BeskrivelseTekst { get { return Konverteringsfabrikken.Sprak.Velg(Beskrivelse, Oversettelser, "Beskrivelse"); } }
        public string MerknadTekst { get { return Konverteringsfabrikken.Sprak.Velg(Merknad, Oversettelser, "Merknad"); } }

        public StegDef()
        {
            Nokkel = new List<string>();
            Kolonner = new List<KolonneDef>();
            Modus = "hoppOverEksisterende";
        }

        public bool ErAktiv { get { return Aktiv != false; } }
    }

    public class KolonneDef
    {
        public string Maal { get; set; }
        public string Kilde { get; set; }
        public string Konstant { get; set; }
        public string Transform { get; set; }
        /// <summary>"max" = fortsett fra høyeste verdi i måltabellen, eller et tall.</summary>
        public string Sekvens { get; set; }
        public string Merknad { get; set; }
    }

    public class AvstemmingFil
    {
        public List<AvstemDef> Kontroller { get; set; }
        public AvstemmingFil() { Kontroller = new List<AvstemDef>(); }
    }

    public class AvstemDef
    {
        public string Navn { get; set; }
        public string KildeSql { get; set; }
        public string MaalSql { get; set; }
        public decimal Toleranse { get; set; }

        /// <summary>Id-en til importsteget kontrollen gjelder (for eksempel "hovedbok"). Er steget importert fra fil,
        /// avstemmes Visma Business mot filen i stedet for mot M3.</summary>
        public string Steg { get; set; }
        /// <summary>Hva som summeres fra filen: "antall" (antall rader) eller en kolonne med valgfrie transformasjoner, for eksempel "EGACAM|decimal".</summary>
        public string FilVerdi { get; set; }
        /// <summary>Valgfri nøkkel fra filen, som andre kolonne i KildeSql: en kolonne med transformasjoner, for eksempel "EGACDT|year". Tom = én total.</summary>
        public string FilNokkel { get; set; }
        /// <summary>Oversettelser per språkkode (sv, da, en) av Navn.</summary>
        public Dictionary<string, Dictionary<string, string>> Oversettelser { get; set; }
        public string NavnTekst { get { return Konverteringsfabrikken.Sprak.Velg(Navn, Oversettelser, "Navn"); } }
    }

    public static class MappingLaster
    {
        public static List<StegDef> LesSteg(string mappe, List<string> feil)
        {
            var liste = new List<StegDef>();
            if (!Directory.Exists(mappe)) { feil.Add(Konverteringsfabrikken.Sprak.T("Finner ikke mappen {0}", mappe)); return liste; }
            var js = new JavaScriptSerializer();
            js.MaxJsonLength = int.MaxValue;
            foreach (var fil in Directory.GetFiles(mappe, "*.json").OrderBy(f => f, StringComparer.OrdinalIgnoreCase))
            {
                string tekst = File.ReadAllText(fil, Encoding.UTF8);
                if (tekst.Contains("\"Kontroller\"")) continue;
                try
                {
                    var s = js.Deserialize<StegDef>(tekst);
                    s.Fil = Path.GetFileName(fil);
                    if (string.IsNullOrEmpty(s.Id)) s.Id = Path.GetFileNameWithoutExtension(fil);
                    if (string.IsNullOrEmpty(s.Knapp)) s.Knapp = s.Id;
                    liste.Add(s);
                }
                catch (Exception ex)
                {
                    feil.Add(Konverteringsfabrikken.Sprak.T("{0}: ugyldig JSON ({1})", Path.GetFileName(fil), ex.Message));
                }
            }
            return liste.OrderBy(s => s.Rekkefolge).ThenBy(s => s.Fil).ToList();
        }

        /// <summary>Slår et steg av eller på ved å endre "Aktiv" i mapping-filen. Resten av filen beholdes som den er.</summary>
        public static void SettAktiv(string fil, bool aktiv)
        {
            byte[] raa = File.ReadAllBytes(fil);
            bool bom = raa.Length >= 3 && raa[0] == 0xEF && raa[1] == 0xBB && raa[2] == 0xBF;
            string tekst = new UTF8Encoding(false).GetString(raa, bom ? 3 : 0, raa.Length - (bom ? 3 : 0));
            string verdi = aktiv ? "true" : "false";
            var rx = new System.Text.RegularExpressions.Regex("\"Aktiv\"\\s*:\\s*(true|false|null)");
            string ny;
            if (rx.IsMatch(tekst)) ny = rx.Replace(tekst, "\"Aktiv\": " + verdi, 1);
            else
            {
                int i = tekst.IndexOf('{');
                if (i < 0) throw new InvalidOperationException(Konverteringsfabrikken.Sprak.T("{0} er ikke en gyldig mapping-fil.", Path.GetFileName(fil)));
                string linjeskift = tekst.Contains("\r\n") ? "\r\n" : "\n";
                ny = tekst.Substring(0, i + 1) + linjeskift + "  \"Aktiv\": " + verdi + "," + tekst.Substring(i + 1);
            }
            File.WriteAllText(fil, ny, new UTF8Encoding(bom));
        }

        /// <summary>Lagrer mappingen for ett steg fra vinduet Se/Endre mapping: erstatter "Kolonner" og "KildeSql" i mapping-filen.
        /// Resten av filen (oversettelser, merknader, nøkkel osv.) beholdes i samme rekkefølge. Filen skrives med innrykk på to
        /// mellomrom og uten \u-koder for æøå og &lt;, slik at den fortsatt er lett å lese og redigere for hånd.</summary>
        public static void LagreKolonner(string fil, List<KolonneDef> kolonner, string kildeSql)
        {
            byte[] raa = File.ReadAllBytes(fil);
            bool bom = raa.Length >= 3 && raa[0] == 0xEF && raa[1] == 0xBB && raa[2] == 0xBF;
            string tekst = new UTF8Encoding(false).GetString(raa, bom ? 3 : 0, raa.Length - (bom ? 3 : 0));
            var js = new JavaScriptSerializer();
            js.MaxJsonLength = int.MaxValue;
            var rot = js.DeserializeObject(tekst) as Dictionary<string, object>;
            if (rot == null) throw new InvalidOperationException(Konverteringsfabrikken.Sprak.T("{0} er ikke en gyldig mapping-fil.", Path.GetFileName(fil)));
            var liste = new List<object>();
            foreach (var k in kolonner)
            {
                var d = new Dictionary<string, object>();
                d["Maal"] = k.Maal;
                if (k.Konstant != null) d["Konstant"] = k.Konstant;
                else if (!string.IsNullOrEmpty(k.Sekvens)) d["Sekvens"] = k.Sekvens;
                else if (!string.IsNullOrEmpty(k.Kilde)) d["Kilde"] = k.Kilde;
                if (!string.IsNullOrEmpty(k.Transform)) d["Transform"] = k.Transform;
                if (!string.IsNullOrEmpty(k.Merknad)) d["Merknad"] = k.Merknad;
                liste.Add(d);
            }
            if (kildeSql != null) rot["KildeSql"] = kildeSql;
            rot["Kolonner"] = liste;
            string linjeskift = tekst.Contains("\r\n") ? "\r\n" : "\n";
            string ny = Json.Skriv(rot, linjeskift) + (tekst.TrimEnd(' ', '\t').EndsWith("\n") ? linjeskift : "");
            File.WriteAllText(fil, ny, new UTF8Encoding(bom));
        }

        public static AvstemmingFil LesAvstemming(string mappe, List<string> feil)
        {
            var resultat = new AvstemmingFil();
            if (!Directory.Exists(mappe)) return resultat;
            var js = new JavaScriptSerializer();
            foreach (var fil in Directory.GetFiles(mappe, "*.json").OrderBy(f => f, StringComparer.OrdinalIgnoreCase))
            {
                string tekst = File.ReadAllText(fil, Encoding.UTF8);
                if (!tekst.Contains("\"Kontroller\"")) continue;
                try { resultat.Kontroller.AddRange(js.Deserialize<AvstemmingFil>(tekst).Kontroller); }
                catch (Exception ex) { feil.Add(Konverteringsfabrikken.Sprak.T("{0}: ugyldig JSON ({1})", Path.GetFileName(fil), ex.Message)); }
            }
            return resultat;
        }
    }

    public static class Json
    {
        /// <summary>Skriver JSON med innrykk på to mellomrom, som Pythons json.dump(indent=2, ensure_ascii=False):
        /// bare " \\ og kontrolltegn kodes. Tar Dictionary, lister, tekst, tall, bool og null.</summary>
        public static string Skriv(object verdi, string linjeskift)
        {
            var sb = new StringBuilder();
            Skriv(sb, verdi, 0, linjeskift ?? "\n");
            return sb.ToString();
        }

        private static void Skriv(StringBuilder sb, object v, int nivaa, string nl)
        {
            if (v == null) { sb.Append("null"); return; }
            var tekst = v as string;
            if (tekst != null) { Tekst(sb, tekst); return; }
            if (v is bool) { sb.Append((bool)v ? "true" : "false"); return; }
            var ordbok = v as System.Collections.IDictionary;
            if (ordbok != null)
            {
                if (ordbok.Count == 0) { sb.Append("{}"); return; }
                sb.Append('{');
                bool forste = true;
                foreach (System.Collections.DictionaryEntry e in ordbok)
                {
                    if (!forste) sb.Append(',');
                    forste = false;
                    sb.Append(nl).Append(' ', (nivaa + 1) * 2);
                    Tekst(sb, Convert.ToString(e.Key, System.Globalization.CultureInfo.InvariantCulture));
                    sb.Append(": ");
                    Skriv(sb, e.Value, nivaa + 1, nl);
                }
                sb.Append(nl).Append(' ', nivaa * 2).Append('}');
                return;
            }
            var liste = v as System.Collections.IEnumerable;
            if (liste != null)
            {
                var elementer = liste.Cast<object>().ToList();
                if (elementer.Count == 0) { sb.Append("[]"); return; }
                sb.Append('[');
                for (int i = 0; i < elementer.Count; i++)
                {
                    if (i > 0) sb.Append(',');
                    sb.Append(nl).Append(' ', (nivaa + 1) * 2);
                    Skriv(sb, elementer[i], nivaa + 1, nl);
                }
                sb.Append(nl).Append(' ', nivaa * 2).Append(']');
                return;
            }
            var f = v as IFormattable;
            sb.Append(f != null ? f.ToString(null, System.Globalization.CultureInfo.InvariantCulture) : v.ToString());
        }

        private static void Tekst(StringBuilder sb, string s)
        {
            sb.Append('"');
            foreach (char c in s)
            {
                switch (c)
                {
                    case '"': sb.Append("\\\""); break;
                    case '\\': sb.Append("\\\\"); break;
                    case '\n': sb.Append("\\n"); break;
                    case '\r': sb.Append("\\r"); break;
                    case '\t': sb.Append("\\t"); break;
                    case '\b': sb.Append("\\b"); break;
                    case '\f': sb.Append("\\f"); break;
                    default:
                        if (c < ' ') sb.Append("\\u").Append(((int)c).ToString("x4"));
                        else sb.Append(c);
                        break;
                }
            }
            sb.Append('"');
        }

        /// <summary>Enkel innrykk av JSON fra JavaScriptSerializer.</summary>
        public static string Pen(string json)
        {
            var sb = new StringBuilder();
            int nivaa = 0; bool iStreng = false;
            for (int i = 0; i < json.Length; i++)
            {
                char c = json[i];
                if (c == '"' && (i == 0 || json[i - 1] != '\\')) iStreng = !iStreng;
                if (iStreng) { sb.Append(c); continue; }
                switch (c)
                {
                    case '{': case '[':
                        sb.Append(c); sb.AppendLine(); nivaa++; sb.Append(new string(' ', nivaa * 2)); break;
                    case '}': case ']':
                        sb.AppendLine(); nivaa--; sb.Append(new string(' ', nivaa * 2)); sb.Append(c); break;
                    case ',':
                        sb.Append(c); sb.AppendLine(); sb.Append(new string(' ', nivaa * 2)); break;
                    case ':':
                        sb.Append(": "); break;
                    default:
                        sb.Append(c); break;
                }
            }
            return sb.ToString();
        }
    }
}
