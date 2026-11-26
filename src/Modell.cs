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
        /// <summary>Systemet det konverteres til (fra 1.57): <see cref="SystemVB"/> (Visma Business, SQL Server) eller <see cref="SystemNXT"/> (Visma Business NXT, GraphQL-API).</summary>
        public string TilSystem { get; set; }
        /// <summary>Systemet det konverteres fra (fra 1.57): <see cref="SystemM3"/> (SQL eller fil per steg) eller,
        /// fra 1.77, <see cref="SystemM3Fil"/> (bare filimport, ingen SQL mot M3).</summary>
        public string FraSystem { get; set; }
        public const string SystemVB = "VB", SystemNXT = "NXT", SystemM3 = "M3", SystemM3Fil = "M3FIL";
        /// <summary>Fra 1.85: malprosjektet (MAL) har ikke noe Fra system. Stegene kan ikke kjøres der.</summary>
        public const string SystemIngen = "INGEN";
        /// <summary>Fra 1.85: navnet på et eget Fra system (fra FraSystemer\&lt;Id&gt;\system.json), satt når prosjektet lages. Tomt for M3.</summary>
        public string FraSystemNavn { get; set; }
        /// <summary>Fra 1.85: typen til et eget Fra system: <see cref="FraSystemDef.TypeSql"/> (SQL eller fil per steg) eller <see cref="FraSystemDef.TypeFil"/> (bare fil).</summary>
        public string FraSystemType { get; set; }
        /// <summary>true når Fra system er M3 eller M3 (fil).</summary>
        [ScriptIgnore]
        public bool ErM3 { get { return string.Equals(FraSystem, SystemM3, StringComparison.OrdinalIgnoreCase) || string.Equals(FraSystem, SystemM3Fil, StringComparison.OrdinalIgnoreCase); } }
        /// <summary>true i malprosjektet (Fra system = INGEN).</summary>
        [ScriptIgnore]
        public bool ErMal { get { return string.Equals(FraSystem, SystemIngen, StringComparison.OrdinalIgnoreCase); } }
        /// <summary>true når alle steg leses fra fil og det aldri kobles til Fra system med SQL: «M3 (fil)» (fra 1.77), malprosjektet,
        /// og et eget Fra system av typen fil (fra 1.85).</summary>
        [ScriptIgnore]
        public bool KunFil
        {
            get
            {
                return string.Equals(FraSystem, SystemM3Fil, StringComparison.OrdinalIgnoreCase) || ErMal
                    || (!ErM3 && string.Equals(FraSystemType, FraSystemDef.TypeFil, StringComparison.OrdinalIgnoreCase));
            }
        }
        /// <summary>Navnet på Fra system slik det vises (M3, M3 (fil), navnet på et eget system, eller «Ingen (mal)»).</summary>
        [ScriptIgnore]
        public string FraSystemVisning
        {
            get
            {
                if (ErMal) return Konverteringsfabrikken.Sprak.T("Ingen (mal)");
                if (string.Equals(FraSystem, SystemM3Fil, StringComparison.OrdinalIgnoreCase)) return Konverteringsfabrikken.Sprak.T("M3 (fil)");
                if (ErM3) return "M3";
                return string.IsNullOrWhiteSpace(FraSystemNavn) ? FraSystem : FraSystemNavn;
            }
        }
        /// <summary>true når Til system er Visma Business NXT.</summary>
        [ScriptIgnore]
        public bool TilNxt { get { return string.Equals(TilSystem, SystemNXT, StringComparison.OrdinalIgnoreCase); } }

        /// <summary>SQL Server-instansen der Visma Business-databasen ligger, for eksempel SERVER eller SERVER\INSTANS.
        /// Før 1.57 gjaldt den også M3; nå har M3 sin egen (<see cref="M3SqlInstans"/>).</summary>
        public string SqlInstans { get; set; }
        /// <summary>SQL Server-instansen der M3-databasen ligger (fra 1.57, Fra system).</summary>
        public string M3SqlInstans { get; set; }
        /// <summary>SQL-login mot M3 (fra 1.57).</summary>
        public string M3SqlLogin { get; set; }
        /// <summary>M3-passordet kryptert med DPAPI (base64), som <see cref="SqlPassordKryptert"/>.</summary>
        public string M3SqlPassordKryptert { get; set; }
        /// <summary>M3-passordet i klartekst. Bare i minnet.</summary>
        [ScriptIgnore]
        public string M3SqlPassord { get; set; }
        /// <summary>true hvis det lagrede M3-passordet ikke kunne dekrypteres.</summary>
        [ScriptIgnore]
        public bool M3PassordUlesbart { get; set; }

        /// <summary>Firma-ID i Visma Business NXT (Visma.net company ID, brukes i useCompany(no: …)). Fra 1.57.</summary>
        public string NxtFirmaId { get; set; }
        /// <summary>Klient-ID til tjenesteappen i Visma Developer Portal (client credentials).</summary>
        public string NxtKlientId { get; set; }
        /// <summary>Klienthemmeligheten kryptert med DPAPI (base64).</summary>
        public string NxtKlientHemmelighetKryptert { get; set; }
        /// <summary>Klienthemmeligheten i klartekst. Bare i minnet, logges aldri.</summary>
        [ScriptIgnore]
        public string NxtKlientHemmelighet { get; set; }
        /// <summary>true hvis den lagrede klienthemmeligheten ikke kunne dekrypteres.</summary>
        [ScriptIgnore]
        public bool NxtHemmelighetUlesbar { get; set; }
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
            TilSystem = SystemVB; FraSystem = SystemM3;
            SqlInstans = ""; M3Database = ""; VbDatabase = ""; SqlLogin = "sa"; SqlPassord = "";
            M3SqlInstans = ""; M3SqlLogin = "sa"; M3SqlPassord = "";
            NxtFirmaId = ""; NxtKlientId = ""; NxtKlientHemmelighet = "";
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
            var raa = js.Deserialize<Dictionary<string, object>>(tekst);
            inn.HentGamleTilkoblinger(raa);
            inn.SqlPassord = "";
            if (!string.IsNullOrEmpty(inn.SqlPassordKryptert))
            {
                try { inn.SqlPassord = Dekrypter(inn.SqlPassordKryptert); }
                catch (Exception) { inn.PassordUlesbart = true; }
            }
            // Før 1.57 delte M3 og Visma Business instans, login og passord. Mangler M3-oppsettet i filen, hentes det fra det felles.
            bool harM3 = raa != null && raa.ContainsKey("M3SqlInstans");
            inn.M3SqlPassord = "";
            if (!harM3)
            {
                inn.M3SqlInstans = inn.SqlInstans; inn.M3SqlLogin = inn.SqlLogin;
                inn.M3SqlPassord = inn.SqlPassord; inn.M3PassordUlesbart = inn.PassordUlesbart;
            }
            else if (!string.IsNullOrEmpty(inn.M3SqlPassordKryptert))
            {
                try { inn.M3SqlPassord = Dekrypter(inn.M3SqlPassordKryptert); }
                catch (Exception) { inn.M3PassordUlesbart = true; }
            }
            inn.NxtKlientHemmelighet = "";
            if (!string.IsNullOrEmpty(inn.NxtKlientHemmelighetKryptert))
            {
                try { inn.NxtKlientHemmelighet = Dekrypter(inn.NxtKlientHemmelighetKryptert); }
                catch (Exception) { inn.NxtHemmelighetUlesbar = true; }
            }
            if (string.IsNullOrWhiteSpace(inn.TilSystem)) inn.TilSystem = SystemVB;
            if (string.IsNullOrWhiteSpace(inn.FraSystem)) inn.FraSystem = SystemM3;
            if (string.IsNullOrWhiteSpace(inn.M3SqlLogin)) inn.M3SqlLogin = "sa";
            if (inn.M3SqlInstans == null) inn.M3SqlInstans = "";
            if (inn.NxtFirmaId == null) inn.NxtFirmaId = "";
            if (inn.NxtKlientId == null) inn.NxtKlientId = "";
            return inn;
        }

        public void Lagre(string fil)
        {
            SqlPassordKryptert = string.IsNullOrEmpty(SqlPassord) ? "" : Krypter(SqlPassord);
            M3SqlPassordKryptert = string.IsNullOrEmpty(M3SqlPassord) ? "" : Krypter(M3SqlPassord);
            NxtKlientHemmelighetKryptert = string.IsNullOrEmpty(NxtKlientHemmelighet) ? "" : Krypter(NxtKlientHemmelighet);
            var js = new JavaScriptSerializer();
            File.WriteAllText(fil, Json.Pen(js.Serialize(this)), Encoding.UTF8);
        }

        /// <summary>Tilkoblingsstreng til M3 med SQL-pålogging.</summary>
        public string M3Tilkobling() { return Tilkobling(M3SqlInstans, M3SqlLogin, M3SqlPassord, M3Database, "M3"); }

        /// <summary>Tilkoblingsstreng til Visma Business med SQL-pålogging.</summary>
        public string VbTilkobling() { return Tilkobling(VbDatabase, "Visma Business"); }

        /// <summary>Tilkobling til master på samme instans. Brukes ved gjenoppretting, der Visma Business-databasen ikke kan være i bruk.</summary>
        public string MasterTilkobling() { return Tilkobling("master", "master"); }

        /// <summary>Tilkobling til en valgfri database på samme instans, med samme pålogging. Brukes av Data import (fra 1.51).</summary>
        public string DatabaseTilkobling(string database) { return Tilkobling(database, database); }

        private string Tilkobling(string database, string hva) { return Tilkobling(SqlInstans, SqlLogin, SqlPassord, database, hva); }

        private static string Tilkobling(string instans, string login, string passord, string database, string hva)
        {
            if (string.IsNullOrWhiteSpace(instans)) throw new InvalidOperationException(Konverteringsfabrikken.Sprak.T("SQL-instans for {0} er ikke fylt inn.", hva));
            if (string.IsNullOrWhiteSpace(database)) throw new InvalidOperationException(Konverteringsfabrikken.Sprak.T("Database for {0} er ikke fylt inn.", hva));
            if (string.IsNullOrWhiteSpace(login)) throw new InvalidOperationException(Konverteringsfabrikken.Sprak.T("SQL-login for {0} er ikke fylt inn.", hva));
            var b = new SqlConnectionStringBuilder();
            b.DataSource = instans.Trim();
            b.InitialCatalog = database.Trim();
            b.IntegratedSecurity = false;
            b.UserID = login.Trim();
            b.Password = passord ?? "";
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

        /// <summary>Om steget skal leses fra fil i stedet for fra M3. Alltid true når Fra system er «M3 (fil)» (<see cref="KunFil"/>).</summary>
        public bool FraFil(string stegId) { return KunFil || !Kilde(stegId).BrukSql; }

        /// <summary>Setter kilden for et steg. Filen huskes også når SQL velges, så den foreslås neste gang.</summary>
        public void SettKilde(string stegId, bool brukSql, string fil)
        {
            if (StegKilder == null) StegKilder = new List<StegKilde>();
            var k = StegKilder.FirstOrDefault(x => string.Equals(x.Steg, stegId, StringComparison.OrdinalIgnoreCase));
            if (k == null) { k = new StegKilde { Steg = stegId, Fil = "" }; StegKilder.Add(k); }
            k.BrukSql = brukSql;
            if (fil != null) k.Fil = fil;
        }

        /// <summary>Fra 1.96: setter hovedfilen, nøkkelen og tilleggsfilene for et steg (fra fil). Uten tilleggsfiler er det som én fil.</summary>
        public void SettFiler(string stegId, string fil, string nokkel, List<TilleggsFil> tillegg)
        {
            SettKilde(stegId, false, fil);
            var k = Kilde(stegId);
            bool flere = tillegg != null && tillegg.Count > 0;
            k.Nokkel = flere ? nokkel : null;
            k.Tillegg = flere ? tillegg : null;
        }

        /// <summary>Lagrer bare StegKilder i innstillingsfilen. Resten av filen beholdes som den er, også felt som er endret
        /// i vinduet uten at «Lagre innstillinger» er trykket. Finnes ikke filen, lagres alle innstillingene.</summary>
        public void LagreStegKilder(string fil)
        {
            LagreDel(fil, "StegKilder", (StegKilder ?? new List<StegKilde>()).Select(StegKildeVerdier).ToList());
        }

        /// <summary>Én oppføring i StegKilder. Nokkel og Tillegg skrives bare når steget har tilleggsfiler (fra 1.96).</summary>
        private static Dictionary<string, object> StegKildeVerdier(StegKilde k)
        {
            var d = new Dictionary<string, object> { { "Steg", k.Steg }, { "BrukSql", k.BrukSql }, { "Fil", k.Fil ?? "" } };
            if (k.HarTillegg)
            {
                d["Nokkel"] = k.Nokkel ?? "";
                d["Tillegg"] = k.Tillegg.Select(t => new Dictionary<string, object> { { "Fil", t.Fil ?? "" }, { "Nokkel", t.Nokkel ?? "" }, { "Filter", t.Filter ?? "" } }).ToList();
            }
            return d;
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

        /// <summary>Lagrer bare Fra system (M3) i innstillingsfilen (fra 1.58, knappen Lagre innstillinger i rammen Fra system).
        /// Resten av filen, også Til system, beholdes som den er.</summary>
        public void LagreFraSystem(string fil) { LagreDeler(fil, FraSystemVerdier()); }

        /// <summary>Lagrer bare Til system (Visma Business eller Visma NXT) i innstillingsfilen (fra 1.58). Er filen fra før 1.57
        /// (uten M3SqlInstans), skrives også M3-oppsettet, så M3 ikke arver den nye Visma Business-instansen ved neste oppstart.</summary>
        public void LagreTilSystem(string fil)
        {
            var d = TilSystemVerdier();
            if (File.Exists(fil))
            {
                var raa = new JavaScriptSerializer().Deserialize<Dictionary<string, object>>(File.ReadAllText(fil, Encoding.UTF8));
                if (raa == null || !raa.ContainsKey("M3SqlInstans"))
                    foreach (var kv in FraSystemVerdier()) d[kv.Key] = kv.Value;
            }
            LagreDeler(fil, d, "NxtTenantId");   // Tenant-ID er fjernet fra 1.60 (brukes ikke av tjenesteapper)
        }

        private Dictionary<string, object> FraSystemVerdier()
        {
            return new Dictionary<string, object> {
                { "FraSystem", FraSystem ?? SystemM3 }, { "FraSystemNavn", FraSystemNavn ?? "" }, { "FraSystemType", FraSystemType ?? "" }, { "M3SqlInstans", M3SqlInstans ?? "" }, { "M3SqlLogin", M3SqlLogin ?? "" },
                { "M3SqlPassordKryptert", string.IsNullOrEmpty(M3SqlPassord) ? "" : Krypter(M3SqlPassord) },
                { "M3Database", M3Database ?? "" }, { "M3Skjema", M3Skjema ?? "" }, { "Firma", Firma }, { "Divisjon", Divisjon ?? "" }, { "FraAar", FraAar } };
        }

        private Dictionary<string, object> TilSystemVerdier()
        {
            return new Dictionary<string, object> {
                { "TilSystem", TilSystem ?? SystemVB }, { "SqlInstans", SqlInstans ?? "" }, { "SqlLogin", SqlLogin ?? "" },
                { "SqlPassordKryptert", string.IsNullOrEmpty(SqlPassord) ? "" : Krypter(SqlPassord) }, { "VbDatabase", VbDatabase ?? "" },
                { "KjorTriggere", KjorTriggere },
                { "NxtFirmaId", NxtFirmaId ?? "" }, { "NxtKlientId", NxtKlientId ?? "" },
                { "NxtKlientHemmelighetKryptert", string.IsNullOrEmpty(NxtKlientHemmelighet) ? "" : Krypter(NxtKlientHemmelighet) } };
        }

        /// <summary>Skriver bare nøklene i verdier (resten av filen urørt), og fjerner nøklene i fjern (utgåtte innstillinger).</summary>
        private void LagreDeler(string fil, Dictionary<string, object> verdier, params string[] fjern)
        {
            if (!File.Exists(fil)) { Lagre(fil); return; }
            var js = new JavaScriptSerializer();
            var raa = js.Deserialize<Dictionary<string, object>>(File.ReadAllText(fil, Encoding.UTF8)) ?? new Dictionary<string, object>();
            foreach (var kv in verdier) raa[kv.Key] = kv.Value;
            foreach (var k in fjern) raa.Remove(k);
            File.WriteAllText(fil, Json.Pen(js.Serialize(raa)), Encoding.UTF8);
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
        /// <summary>Hovedfilen. Hver rad i den gir én rad til Visma Business.</summary>
        public string Fil { get; set; }
        /// <summary>Fra 1.96: nøkkelkolonnen i hovedfilen (f.eks. MMITNO) når steget har tilleggsfiler.</summary>
        public string Nokkel { get; set; }
        /// <summary>Fra 1.96: tilleggsfiler som kobles til hovedfilen på nøkkelen (f.eks. MITAUN med MUITNO).</summary>
        public List<TilleggsFil> Tillegg { get; set; }
        public StegKilde() { BrukSql = true; Fil = ""; }

        /// <summary>Alle filene: hovedfilen først, så tilleggsfilene.</summary>
        public List<string> AlleFiler()
        {
            var l = new List<string> { Fil ?? "" };
            if (Tillegg != null) l.AddRange(Tillegg.Select(t => t.Fil ?? ""));
            return l;
        }

        public bool HarTillegg { get { return Tillegg != null && Tillegg.Count > 0; } }
    }

    /// <summary>Fra 1.96: en fil som kobles til hovedfilen i et steg. For hver rad i hovedfilen brukes første rad i tilleggsfilen
    /// med samme nøkkel (og som passer filteret). Uten treff blir feltene fra tilleggsfilen tomme, og raden importeres likevel.</summary>
    public class TilleggsFil
    {
        public string Fil { get; set; }
        /// <summary>Nøkkelkolonnen i tilleggsfilen (f.eks. MUITNO), som sammenlignes med nøkkelen i hovedfilen.</summary>
        public string Nokkel { get; set; }
        /// <summary>Valgfritt filter: KOLONNE=verdi, flere skilt med ; (alle må passe), f.eks. MUAUTY=1.</summary>
        public string Filter { get; set; }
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
        /// <summary>true = alle M3-nøkler som er rene tall (som passer i et heltall), beholdes – også over startverdien. Bare nøkler med bokstaver
        /// får nytt nummer fra Start. Standard er true for serien «kunde» (Tom 05.11.2026: kundenummeret fra M3 skal beholdes) og false for de andre.</summary>
        public bool? BeholdAlleTall { get; set; }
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
        /// <summary>"insert", "hoppOverEksisterende" eller (fra 1.89) "erstatt" = alle rader i måltabellen slettes før importen
        /// (i samme transaksjon, så prøvekjøring og feil ruller slettingen tilbake). Bare Visma Business.</summary>
        public string Modus { get; set; }
        /// <summary>Modus "erstatt" (fra 1.89).</summary>
        [ScriptIgnore]
        public bool Erstatt { get { return string.Equals(Modus, "erstatt", StringComparison.OrdinalIgnoreCase); } }
        public bool StoppVedFeil { get; set; }
        /// <summary>Nekter å kjøre hvis måltabellen allerede har rader (vern mot dobbel import av historikk).</summary>
        public bool KunHvisTom { get; set; }
        /// <summary>Fra 1.89: ved import fra fil hoppes mappede kolonner over (med advarsel) når kildekolonnen ikke står i overskriftsraden
        /// (rad 1) i filen, i stedet for at steget stopper. Nøkkelkolonner hoppes aldri over. Feltet får da 0/tom tekst som et felt uten mapping.</summary>
        public bool HoppOverManglendeKolonner { get; set; }
        /// <summary>Kolonnene som skal importeres (bare de som er mappet, fra 1.83). Hele listen i filen står i AlleKolonner.</summary>
        public List<KolonneDef> Kolonner { get; set; }
        /// <summary>Fra 1.83: alle linjene i "Kolonner" i mapping-filen, også felt som ikke er mappet, i filens rekkefølge (Se/Endre mapping).
        /// Null når steget ikke er lest fra fil; da gjelder Kolonner.</summary>
        [ScriptIgnore]
        public List<KolonneDef> AlleKolonner { get; set; }

        /// <summary>Setter hele listen fra mapping-filen: AlleKolonner = alle linjene, Kolonner = bare de som er mappet.</summary>
        public void SettKolonner(List<KolonneDef> alle)
        {
            AlleKolonner = alle ?? new List<KolonneDef>();
            Kolonner = AlleKolonner.Where(KolonneDef.ErMappet).ToList();
        }

        /// <summary>Tabellen i Visma NXT (identifier i datamodellen, f.eks. Associate). Bare steg med NxtTabell vises når Til system er Visma NXT (fra 1.63).</summary>
        public string NxtTabell { get; set; }
        /// <summary>Valgfritt: feltnavn i NXT per Visma Business-kolonne (Maal → identifier), når det ikke kan finnes fra sqlName i NXT-modellen.</summary>
        public Dictionary<string, string> NxtFelter { get; set; }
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
        /// <summary>Fast verdi. Går foran Kilde, og fra 1.94 brukes den som den er, uten Transform.</summary>
        public string Konstant { get; set; }
        public string Transform { get; set; }
        /// <summary>"max" = fortsett fra høyeste verdi i måltabellen, eller et tall.</summary>
        public string Sekvens { get; set; }
        public string Merknad { get; set; }
        /// <summary>Fra 1.96: hvilken importfil Kilde hentes fra når steget har flere filer (1 = hovedfilen, 2 = første tilleggsfil …).
        /// Brukes av Se/Endre mapping til å vise feltet i riktig Importfil-kolonne. Motoren finner kolonnen på navnet.</summary>
        public int? FilNr { get; set; }

        /// <summary>Fra 1.95: skilletegnet mellom flere kildefelt i Kilde, f.eks. "OKCUA1#OKCUA2".</summary>
        public const char FeltSkille = '#';

        private string kilderFor;
        private List<string> kilderListe;

        /// <summary>Fra 1.95: kildefeltene linjen leser, Kilde delt på #. Tom liste når linjen ikke leser fra kilden
        /// (fast verdi, sekvens eller ikke mappet).</summary>
        public static List<string> Kilder(KolonneDef k)
        {
            if (k == null || k.Konstant != null || !string.IsNullOrEmpty(k.Sekvens) || string.IsNullOrEmpty(k.Kilde)) return new List<string>();
            if (!ReferenceEquals(k.kilderFor, k.Kilde))
            {
                k.kilderListe = k.Kilde.Split(FeltSkille).Select(d => d.Trim()).Where(d => d.Length > 0).ToList();
                k.kilderFor = k.Kilde;
            }
            return k.kilderListe;
        }

        /// <summary>Fra 1.95: verdien fra kilden før transformasjonene. Ett felt gir verdien som den er. Flere felt (A#B) slås sammen
        /// til tekst med mellomrom mellom; tomme felt hoppes over, så det ikke blir doble mellomrom.</summary>
        public static object LesKilde(KolonneDef k, Func<string, object> hent)
        {
            var kilder = Kilder(k);
            if (kilder.Count == 0) return null;
            if (kilder.Count == 1) return hent(kilder[0]);
            var deler = new List<string>(kilder.Count);
            foreach (var n in kilder)
            {
                object v = hent(n);
                if (v == null || v == DBNull.Value) continue;
                string t = Transformasjoner.Tekst(v).Trim();
                if (t.Length > 0) deler.Add(t);
            }
            return string.Join(" ", deler);
        }

        /// <summary>Fra 1.83: en linje med bare Maal (ingen Kilde, Konstant eller Sekvens) er et felt i Visma Business som ikke er mappet.
        /// Den står i mapping-filen og i Se/Endre mapping, så alle feltene i tabellen kan ses og fylles ut, men motoren hopper over den.</summary>
        public static bool ErMappet(KolonneDef k)
        {
            return k != null && (k.Konstant != null || !string.IsNullOrEmpty(k.Sekvens) || !string.IsNullOrEmpty(k.Kilde));
        }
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
                    s.SettKolonner(s.Kolonner);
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
                // Fra 1.94 kan Konstant (Fast verdi) og Kilde stå sammen: Konstant brukes, og Kilde beholdes til Fast verdi tømmes
                if (k.Konstant != null) d["Konstant"] = k.Konstant;
                if (k.Konstant == null && !string.IsNullOrEmpty(k.Sekvens)) d["Sekvens"] = k.Sekvens;
                else if (!string.IsNullOrEmpty(k.Kilde)) d["Kilde"] = k.Kilde;
                if (!string.IsNullOrEmpty(k.Kilde) && k.FilNr.HasValue && k.FilNr.Value > 1) d["FilNr"] = k.FilNr.Value;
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
