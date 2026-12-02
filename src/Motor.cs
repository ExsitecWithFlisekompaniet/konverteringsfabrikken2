using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;

namespace Konverteringsfabrikken
{
    public class StegResultat
    {
        public int Lest, Skrevet, Hoppet, Feil;
        public TimeSpan Tid;
        public bool Provekjoring;
        /// <summary>Kjørt mot Visma NXT (fra 1.63). Prøvekjøring sender da ingenting, og Skrevet er radene som ville blitt sendt.</summary>
        public bool Nxt;
        public string FeilFil;
        public override string ToString()
        {
            return Sprak.T("lest {0:N0}, skrevet {1:N0}, hoppet over {2:N0}, feil {3:N0} ({4:mm\\:ss})", Lest, Skrevet, Hoppet, Feil, Tid)
                + (Provekjoring ? " – " + (Nxt ? Sprak.T("PRØVEKJØRING, ingenting sendt til Visma NXT") : Sprak.T("PRØVEKJØRING, rullet tilbake")) : "");
        }
    }

    public class BackupInfo
    {
        public string Fil, Database, Server;
        public DateTime? Tatt;
        public int Type, Antall;      // Type 1 = full databasebackup
        public bool HarKontrollsum;
    }

    public class MaalKolonne
    {
        public string Navn, Type;
        public int Lengde;          // tegn, -1 = max
        public bool Nullbar, HarStandard, Identitet, Beregnet;
        public Type NetType
        {
            get
            {
                switch (Type)
                {
                    case "int": return typeof(int);
                    case "smallint": return typeof(short);
                    case "tinyint": return typeof(byte);
                    case "bigint": return typeof(long);
                    case "bit": return typeof(bool);
                    case "decimal": case "numeric": case "money": case "smallmoney": return typeof(decimal);
                    case "float": return typeof(double);
                    case "real": return typeof(float);
                    case "date": case "datetime": case "datetime2": case "smalldatetime": return typeof(DateTime);
                    case "uniqueidentifier": return typeof(Guid);
                    case "binary": case "varbinary": case "image": return typeof(byte[]);
                    default: return typeof(string);
                }
            }
        }
        public bool Skrivbar { get { return !Identitet && !Beregnet && Type != "timestamp" && Type != "rowversion"; } }

        /// <summary>Fra 1.95: tekstfelt (char, varchar, nchar, nvarchar, text, ntext). Bare de kan ha flere kildefelt (A#B).</summary>
        public bool ErTekst
        {
            get
            {
                switch (Type)
                {
                    case "char": case "varchar": case "nchar": case "nvarchar": case "text": case "ntext": return true;
                    default: return false;
                }
            }
        }
    }

    /// <summary>Resultatet av Test tilkoblinger for én database.</summary>
    public class Tilkoblingstest
    {
        public bool Ok;
        public string Tekst;
    }

    public partial class Motor
    {
        private static string T(string tekst, params object[] a) { return Sprak.T(tekst, a); }

        private readonly Innstillinger inn;
        private readonly Transformasjoner tf;

        public Motor(Innstillinger inn, Transformasjoner tf)
        {
            this.inn = inn;
            this.tf = tf;
            if (tf != null) tf.VbOppslag = LesVbOppslag;
        }

        /// <summary>Fra 1.90: leser oppslagstabellen for transformasjonen vboppslag (f.eks. Cur: ISO → CurNo) fra Visma Business.
        /// Egen tilkobling, bare lesing. Tom oppslagsverdi tas ikke med; ved like verdier gjelder første.</summary>
        public Dictionary<string, object> LesVbOppslag(string tabell, string kolonne, string verdi)
        {
            var r = new Dictionary<string, object>(StringComparer.OrdinalIgnoreCase);
            using (var vb = Vb())
            using (var cmd = new SqlCommand(string.Format("SELECT [{0}], [{1}] FROM {2}", kolonne, verdi, Sitér(tabell)), vb))
            {
                cmd.CommandTimeout = inn.KommandoTimeoutSek;
                using (var rd = cmd.ExecuteReader())
                    while (rd.Read())
                    {
                        string n = Transformasjoner.Tekst(rd.GetValue(0)).Trim();
                        if (n.Length > 0 && !r.ContainsKey(n)) r[n] = rd.GetValue(1);
                    }
            }
            Logg.Info("  " + T("Oppslag i Visma Business: {0} verdier fra {1} ({2} → {3})", r.Count, tabell, kolonne, verdi));
            return r;
        }

        /// <summary>Backup-mappen i prosjektet som er åpent (fra 1.75), f.eks. Prosjekter\Flisekompaniet\Backup. Når den er satt og
        /// SQL-instansen kjører på denne maskinen, tar Ta backup og Gjenopprett backupen der. Ellers (ekstern SQL Server, eller i testene)
        /// gjelder BackupMappe i innstillingene, eller SQL Servers standard backupmappe.</summary>
        public string ProsjektBackupMappe { get; set; }

        /// <summary>Om prosjektets backup-mappe brukes: den er satt, og SQL Server kan skrive til den (instansen er på denne maskinen).</summary>
        public static bool BrukProsjektBackup(string prosjektMappe, string instans)
        {
            return !string.IsNullOrEmpty(prosjektMappe) && ErLokalInstans(instans);
        }

        /// <summary>Lager prosjektets backup-mappe og gir SQL Server-tjenesten skrivetilgang til den (fra 1.75). BACKUP og RESTORE kjøres av
        /// tjenesten (f.eks. NT SERVICE\MSSQLSERVER), ikke av den som er logget på, og den har vanligvis ikke tilgang til programmappen.
        /// Kontoen leses fra sys.dm_server_services. Feiler det, logges en advarsel, og BACKUP gir eventuelt feilmeldingen om tilgang.</summary>
        private void SikreProsjektBackup(SqlConnection c, string mappe)
        {
            Directory.CreateDirectory(mappe);
            string konto = null;
            try
            {
                using (var cmd = new SqlCommand("SELECT TOP 1 service_account FROM sys.dm_server_services WHERE servicename LIKE 'SQL Server (%'", c))
                    konto = cmd.ExecuteScalar() as string;
            }
            catch (SqlException ex) { Logg.Advarsel("  " + T("Fant ikke kontoen SQL Server-tjenesten kjører som: {0}", ex.Message)); return; }
            if (string.IsNullOrWhiteSpace(konto) || konto.Equals("LocalSystem", StringComparison.OrdinalIgnoreCase) || konto.EndsWith("\\SYSTEM", StringComparison.OrdinalIgnoreCase)) return;
            try
            {
                var di = new DirectoryInfo(mappe);
                var acl = di.GetAccessControl();
                acl.AddAccessRule(new System.Security.AccessControl.FileSystemAccessRule(konto,
                    System.Security.AccessControl.FileSystemRights.Modify,
                    System.Security.AccessControl.InheritanceFlags.ContainerInherit | System.Security.AccessControl.InheritanceFlags.ObjectInherit,
                    System.Security.AccessControl.PropagationFlags.None, System.Security.AccessControl.AccessControlType.Allow));
                di.SetAccessControl(acl);
            }
            catch (Exception ex) { Logg.Advarsel("  " + T("Kunne ikke gi SQL Server-tjenesten ({0}) skrivetilgang til {1}: {2}", konto, mappe, ex.Message)); }
        }

        // ------------------------------------------------------------------ tilkoblinger

        public SqlConnection M3()
        {
            // Fra 1.77: med Fra system «M3 (fil)» kobles det aldri til M3 med SQL
            if (inn.KunFil) throw new InvalidOperationException(T("Fra system er M3 (fil): det hentes bare fra filer, ikke fra M3 med SQL."));
            var c = new SqlConnection(inn.M3Tilkobling()); c.Open(); return c;
        }
        public SqlConnection Vb() { var c = new SqlConnection(inn.VbTilkobling()); c.Open(); return c; }

        public string ByttTokens(string sql)
        {
            string skjema = string.IsNullOrWhiteSpace(inn.M3Skjema) ? "" : "[" + inn.M3Skjema.Trim() + "].";
            return (sql ?? "").Replace("{M3}", skjema);
        }

        public SqlCommand M3Kommando(SqlConnection c, string sql)
        {
            var cmd = new SqlCommand(ByttTokens(sql), c);
            cmd.CommandTimeout = inn.KommandoTimeoutSek;
            LeggTilParametre(cmd);
            return cmd;
        }

        private void LeggTilParametre(SqlCommand cmd)
        {
            string t = cmd.CommandText.ToUpperInvariant();
            if (t.Contains("@CONO")) cmd.Parameters.Add("@CONO", SqlDbType.Int).Value = inn.Firma;
            if (t.Contains("@DIVI")) cmd.Parameters.Add("@DIVI", SqlDbType.NVarChar, 3).Value = inn.Divisjon ?? "";
            if (t.Contains("@FROMYEAR")) cmd.Parameters.Add("@FROMYEAR", SqlDbType.Int).Value = inn.FraAar;
        }

        // ------------------------------------------------------------------ kilde: M3 eller fil

        /// <summary>Radene et steg leser, enten fra M3 med SQL eller fra en CSV- eller Excel-fil (valget Fil/SQL per steg).</summary>
        public class Kildedata : IDisposable
        {
            public IDataReader Leser;
            public bool FraFil;
            /// <summary>For loggen: «M3» eller filnavnet.</summary>
            public string Navn;
            internal SqlConnection Tilkobling;
            internal SqlCommand Kommando;

            public void Dispose()
            {
                if (Leser != null) Leser.Dispose();
                if (Kommando != null) Kommando.Dispose();
                if (Tilkobling != null) Tilkobling.Dispose();
            }
        }

        public bool FraFil(StegDef s) { return inn.FraFil(s.Id); }

        /// <summary>Åpner kilden for steget. topp &gt; 0 leser bare de første radene (forhåndsvisning), og topp = -1 bare overskriftene (validering).
        /// Fra M3 brukes KildeSql med sortering. Fra fil leses alle kolonnene i filen i filens rekkefølge; filteret og sorteringen i KildeSql gjelder ikke.</summary>
        /// <summary>Fra 1.87: advarsel i aktivitetsvinduet første gang en kolonne uten overskrift i en Excel-fil har en verdi.</summary>
        public static void MeldUtenOverskrift(FilLeser fl, string filnavn)
        {
            fl.UtenOverskrift = (kolonne, rad) => Logg.Advarsel("  " + T("{0}: kolonne {1} har verdier (første i rad {2}), men ingen overskrift. Kolonnen leses ikke.", filnavn, kolonne, rad));
        }

        /// <summary>Fra 1.96: kobler tilleggsfilene til hovedfilen på nøkkelen (<see cref="KoblingLeser"/>). Tilleggsfilene leses helt,
        /// også ved forhåndsvisning, men bare de mappede kolonnene og første treff per nøkkel holdes i minnet.</summary>
        private KoblingLeser ApneTillegg(StegDef s, StegKilde sk, FilLeser hoved, int topp, Kildedata k)
        {
            var tillegg = new List<KeyValuePair<FilLeser, TilleggsFil>>();
            try
            {
                foreach (var t in sk.Tillegg)
                {
                    var tl = FilKilde.Apne(t.Fil, topp < 0 ? -1 : 0);
                    tillegg.Add(new KeyValuePair<FilLeser, TilleggsFil>(tl, t));
                    string tn = System.IO.Path.GetFileName(t.Fil);
                    if (tl.HoppetOver > 0) Logg.Info("  " + T("{0}: overskriftene står i rad {1}. Radene over er informasjon og importeres ikke.", tn, tl.OverskriftRad));
                    MeldUtenOverskrift(tl, tn);
                }
                var kl = new KoblingLeser(hoved, k.Navn, sk.Nokkel, tillegg);
                kl.Behov = new HashSet<string>(s.Kolonner.SelectMany(KolonneDef.Kilder), StringComparer.OrdinalIgnoreCase);
                k.Navn = string.Join(" + ", sk.AlleFiler().Select(f => System.IO.Path.GetFileName(f)));
                if (topp >= 0) Logg.Info("  " + T("Kobler {0} på nøkkelen {1}", k.Navn, sk.Nokkel + " = " + string.Join(", ", sk.Tillegg.Select(t => t.Nokkel + (string.IsNullOrWhiteSpace(t.Filter) ? "" : " (" + t.Filter + ")")))));
                if (kl.Dubletter.Count > 0) Logg.Advarsel("  " + T("Disse kolonnene finnes i flere filer, og verdien fra den første filen brukes: {0}", Kort(kl.Dubletter)));
                return kl;
            }
            catch
            {
                foreach (var t in tillegg) t.Key.Dispose();
                hoved.Dispose();
                k.Leser = null;
                throw;
            }
        }

        public Kildedata ApneKilde(StegDef s, int topp)
        {
            // Fra 1.85: malprosjektet har ikke noe Fra system, og mappingen har ingen kilder
            if (inn.ErMal) throw new InvalidOperationException(MalMelding);
            var k = new Kildedata();
            try
            {
                if (FraFil(s))
                {
                    string fil = inn.Kilde(s.Id).Fil;
                    k.FraFil = true;
                    if (string.IsNullOrWhiteSpace(fil))
                        throw new InvalidOperationException(inn.KunFil ? T("Ingen fil er valgt for «{0}». Trykk «Velg fil» i stegraden.", s.KnappTekst)
                            : T("Ingen fil er valgt for «{0}». Fjern og sett krysset Fil/SQL for å velge fil.", s.KnappTekst));
                    k.Navn = System.IO.Path.GetFileName(fil);
                    var fl = FilKilde.Apne(fil, topp);   // leses rad for rad, ikke inn i minnet
                    k.Leser = fl;
                    if (fl.HoppetOver > 0) Logg.Info("  " + T("{0}: overskriftene står i rad {1}. Radene over er informasjon og importeres ikke.", k.Navn, fl.OverskriftRad));
                    MeldUtenOverskrift(fl, k.Navn);
                    var sk = inn.Kilde(s.Id);
                    if (sk.HarTillegg) k.Leser = ApneTillegg(s, sk, fl, topp, k);
                }
                else
                {
                    k.Navn = Sprak.KildeNavn;   // M3, eller navnet på et eget Fra system (1.102)
                    string sql;
                    if (topp < 0) sql = "SELECT TOP 0 * FROM (" + s.KildeSql + ") q";
                    else if (topp > 0) sql = string.Format("SELECT TOP ({0}) * FROM ({1}) q", topp, s.KildeSql);
                    else sql = s.KildeSql + (string.IsNullOrWhiteSpace(s.Sortering) ? "" : " ORDER BY " + s.Sortering);
                    k.Tilkobling = M3();
                    k.Kommando = M3Kommando(k.Tilkobling, sql);
                    k.Leser = k.Kommando.ExecuteReader();
                }
                return k;
            }
            catch
            {
                k.Dispose();
                throw;
            }
        }

        /// <summary>Kildekolonner i mappingen som ikke finnes i kilden. Navnene sammenlignes uten hensyn til store og små bokstaver.</summary>
        public static List<string> ManglendeKolonner(StegDef s, IDataRecord rd)
        {
            var kol = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            for (int i = 0; i < rd.FieldCount; i++) kol.Add(rd.GetName(i));
            // Fra 1.95 kan en linje lese flere felt (A#B); hvert av dem må finnes
            return s.Kolonner.SelectMany(KolonneDef.Kilder).Where(n => !kol.Contains(n))
                .Distinct(StringComparer.OrdinalIgnoreCase).ToList();
        }

        /// <summary>Fra 1.95: linjer med flere kildefelt (A#B) til et felt i Visma Business som ikke er tekst, som «OKCUA1#OKCUA2 → CustNo (int)».
        /// Flere felt kan bare slås sammen til et tekstfelt.</summary>
        public static List<string> SammensattIkkeTekst(StegDef s, Dictionary<string, MaalKolonne> skjema)
        {
            return SammensattIkkeTekst(s.Kolonner, skjema);
        }

        public static List<string> SammensattIkkeTekst(IEnumerable<KolonneDef> kolonner, Dictionary<string, MaalKolonne> skjema)
        {
            return kolonner.Where(k => KolonneDef.Kilder(k).Count > 1 && skjema.ContainsKey(k.Maal) && !skjema[k.Maal].ErTekst)
                .Select(k => k.Kilde + " → " + k.Maal + " (" + skjema[k.Maal].Type + ")").ToList();
        }

        /// <summary>Stopper steget hvis flere kildefelt (A#B) er mappet til et felt som ikke er tekst (fra 1.95).</summary>
        private static void SjekkSammensatt(StegDef s, Dictionary<string, MaalKolonne> skjema)
        {
            var ikkeTekst = SammensattIkkeTekst(s, skjema);
            if (ikkeTekst.Count > 0)
                throw new InvalidOperationException(T("Flere felt med # kan bare mappes til tekstfelt i Visma Business: {0}", string.Join(", ", ikkeTekst)));
        }

        /// <summary>Kildekolonnene som gir et nøkkelfelt. De hoppes aldri over (fra 1.89).</summary>
        private static HashSet<string> NokkelKilder(StegDef s)
        {
            return new HashSet<string>(s.Kolonner.Where(k => s.Nokkel.Contains(k.Maal, StringComparer.OrdinalIgnoreCase))
                .SelectMany(KolonneDef.Kilder), StringComparer.OrdinalIgnoreCase);
        }

        /// <summary>Fra 1.89: kildekolonnene som mangler i filen og kan hoppes over (steget har HoppOverManglendeKolonner, kilden er en fil,
        /// og kolonnen gir ikke et nøkkelfelt). De som ikke kan hoppes over, blir stående i <paramref name="mangler"/>.</summary>
        public static HashSet<string> HoppOver(StegDef s, bool fraFil, List<string> mangler)
        {
            var hopp = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            if (!fraFil || !s.HoppOverManglendeKolonner) return hopp;
            var nokkel = NokkelKilder(s);
            foreach (var m in mangler.ToList())
                if (!nokkel.Contains(m)) { hopp.Add(m); mangler.Remove(m); }
            return hopp;
        }

        /// <summary>Om kolonnelinjen skal hoppes over fordi kildekolonnen mangler i overskriftsraden i filen (fra 1.89).</summary>
        public static bool Hoppes(KolonneDef k, HashSet<string> hopp)
        {
            // Med flere felt (A#B) hoppes linjen over når ett av dem mangler
            return hopp.Count > 0 && KolonneDef.Kilder(k).Any(hopp.Contains);
        }

        private static string FeltListe(StegDef s, HashSet<string> kolonner)
        {
            return string.Join(", ", s.Kolonner.Where(k => Hoppes(k, kolonner)).Select(k => k.Kilde + " → " + k.Maal));
        }

        /// <summary>Advarsel i aktivitetsvinduet for kolonnene som mangler i filen og hoppes over (fra 1.89).</summary>
        public static void MeldHoppOver(StegDef s, string filNavn, HashSet<string> hopp)
        {
            if (hopp.Count == 0) return;
            Logg.Advarsel("  " + T("Filen {0} mangler kolonnene {1}. De hoppes over, og feltene får 0 eller tom tekst.", filNavn, FeltListe(s, hopp)));
        }

        public static string Sitér(string tabell)
        {
            return string.Join(".", tabell.Split('.').Select(d => "[" + d.Trim().Trim('[', ']') + "]"));
        }

        /// <summary>Tester både Fra system og Til system.</summary>
        public List<Tilkoblingstest> TestTilkoblinger()
        {
            var r = TestFraSystem();
            r.AddRange(TestTilSystem());
            return r;
        }

        /// <summary>Fra 1.85: meldingen når noe skal kjøres i malprosjektet.</summary>
        public static string MalMelding
        {
            get { return T("Dette er et malprosjekt uten Fra system, så stegene kan ikke kjøres her. Lag et nytt prosjekt med «Kopier fra eksisterende» og dette prosjektet, og velg Fra system."); }
        }

        /// <summary>Tester Fra system: M3 med SQL (fra 1.58 egen knapp i rammen Fra system).</summary>
        public List<Tilkoblingstest> TestFraSystem()
        {
            var r = new List<Tilkoblingstest>();
            if (inn.ErMal) { r.Add(new Tilkoblingstest { Ok = true, Tekst = T("Malprosjektet har ikke noe Fra system. Ingen tilkobling å teste.") }); return r; }
            if (inn.KunFil && inn.ErM3) { r.Add(new Tilkoblingstest { Ok = true, Tekst = T("M3 (fil): alle steg hentes fra filer. Ingen SQL-tilkobling å teste.") }); return r; }
            if (inn.KunFil) { r.Add(new Tilkoblingstest { Ok = true, Tekst = T("{0}: alle steg hentes fra filer. Ingen SQL-tilkobling å teste.", inn.FraSystemVisning) }); return r; }
            if (!inn.ErM3)
            {
                // Fra 1.85: et eget Fra system med SQL. Det finnes ingen kjent tabell å telle, så bare databasen sjekkes.
                try
                {
                    using (var c = M3())
                    using (var cmd = M3Kommando(c, "SELECT DB_NAME()"))
                        r.Add(new Tilkoblingstest { Ok = true, Tekst = T("{0}: database {1}", inn.FraSystemVisning, cmd.ExecuteScalar()) });
                }
                catch (Exception ex) { r.Add(new Tilkoblingstest { Tekst = inn.FraSystemVisning + ": " + ex.Message }); }
                return r;
            }
            try
            {
                using (var c = M3())
                using (var cmd = M3Kommando(c, "SELECT DB_NAME(), (SELECT COUNT(*) FROM {M3}OCUSMA WHERE OKCONO = @CONO)"))
                using (var rd = cmd.ExecuteReader())
                {
                    rd.Read();
                    r.Add(new Tilkoblingstest { Ok = true, Tekst = T("M3: database {0}, {1:N0} kunder i firma {2}", rd.GetString(0), rd.GetInt32(1), inn.Firma) });
                }
            }
            catch (Exception ex) { r.Add(new Tilkoblingstest { Tekst = "M3: " + ex.Message }); }
            return r;
        }

        /// <summary>Tester Til system: Visma Business med SQL, eller Visma NXT med API-et (fra 1.58 egen knapp i rammen Til system).</summary>
        public List<Tilkoblingstest> TestTilSystem()
        {
            var r = new List<Tilkoblingstest>();
            // Til system Visma NXT (fra 1.57): token fra Visma Connect og en liten GraphQL-spørring mot firmaet
            if (inn.TilNxt) { r.Add(new NxtKlient(inn).Test()); return r; }
            try
            {
                using (var c = Vb())
                using (var cmd = new SqlCommand("SELECT DB_NAME(), @@VERSION", c))
                using (var rd = cmd.ExecuteReader())
                {
                    rd.Read();
                    r.Add(new Tilkoblingstest { Ok = true, Tekst = T("Visma Business: database {0}", rd.GetString(0)) });
                }
            }
            catch (Exception ex) { r.Add(new Tilkoblingstest { Tekst = "Visma Business: " + ex.Message }); }
            return r;
        }

        // ------------------------------------------------------------------ skjema

        public static Dictionary<string, MaalKolonne> LesSkjema(SqlConnection c, SqlTransaction tx, string tabell)
        {
            const string sql = @"SELECT c.name, t.name, c.max_length, c.is_nullable, c.is_identity, c.is_computed,
                                   CASE WHEN c.default_object_id <> 0 THEN 1 ELSE 0 END
                                 FROM sys.columns c JOIN sys.types t ON c.user_type_id = t.user_type_id
                                 WHERE c.object_id = OBJECT_ID(@t) ORDER BY c.column_id";
            var d = new Dictionary<string, MaalKolonne>(StringComparer.OrdinalIgnoreCase);
            using (var cmd = new SqlCommand(sql, c, tx))
            {
                cmd.Parameters.AddWithValue("@t", Sitér(tabell));
                using (var rd = cmd.ExecuteReader())
                {
                    while (rd.Read())
                    {
                        var k = new MaalKolonne
                        {
                            Navn = rd.GetString(0),
                            Type = rd.GetString(1).ToLowerInvariant(),
                            Lengde = rd.GetInt16(2),
                            Nullbar = rd.GetBoolean(3),
                            Identitet = rd.GetBoolean(4),
                            Beregnet = rd.GetBoolean(5),
                            HarStandard = rd.GetInt32(6) == 1
                        };
                        if (k.Lengde > 0 && (k.Type == "nvarchar" || k.Type == "nchar")) k.Lengde /= 2;
                        d[k.Navn] = k;
                    }
                }
            }
            return d;
        }

        // ------------------------------------------------------------------ verdikonvertering

        public static object TilMaal(object v, MaalKolonne k, out bool kuttet)
        {
            kuttet = false;
            if (v == null || v == DBNull.Value)
                return k.Nullbar ? (object)DBNull.Value : Standard(k);

            var t = k.NetType;
            if (t == typeof(string))
            {
                string s = v is string ? (string)v : Transformasjoner.Tekst(v);
                if (k.Lengde > 0 && s.Length > k.Lengde) { s = s.Substring(0, k.Lengde); kuttet = true; }
                return s;
            }
            if (t == typeof(int) || t == typeof(long) || t == typeof(short) || t == typeof(byte))
            {
                decimal d = Transformasjoner.Desimal(v);
                if (d != decimal.Truncate(d)) throw new FormatException(Sprak.T("{0}: {1} er ikke et heltall", k.Navn, d));
                return Convert.ChangeType(d, t, CultureInfo.InvariantCulture);
            }
            if (t == typeof(decimal)) return Transformasjoner.Desimal(v);
            if (t == typeof(double)) return Convert.ToDouble(Transformasjoner.Desimal(v));
            if (t == typeof(float)) return Convert.ToSingle(Transformasjoner.Desimal(v));
            if (t == typeof(bool))
            {
                string s = Transformasjoner.Tekst(v).Trim().ToUpperInvariant();
                return s == "1" || s == "TRUE" || s == "J" || s == "Y";
            }
            if (t == typeof(DateTime))
            {
                if (v is DateTime) return v;
                int dato = Transformasjoner.Dato(v);
                if (dato == 0) return k.Nullbar ? (object)DBNull.Value : Standard(k);
                return new DateTime(dato / 10000, dato / 100 % 100, dato % 100);
            }
            return v;
        }

        public static object Standard(MaalKolonne k)
        {
            var t = k.NetType;
            if (t == typeof(string)) return "";
            if (t == typeof(bool)) return false;
            if (t == typeof(DateTime)) return new DateTime(1900, 1, 1);
            if (t == typeof(Guid)) return Guid.Empty;
            if (t == typeof(byte[])) return new byte[0];
            return Convert.ChangeType(0, t, CultureInfo.InvariantCulture);
        }

        // ------------------------------------------------------------------ kjøring

        public StegResultat KjorSteg(StegDef s, bool provekjoring, CancellationToken ct, Action<int> fremdrift)
        {
            var res = new StegResultat { Provekjoring = provekjoring };
            var klokke = Stopwatch.StartNew();
            Logg.Info(T("Starter «{0}» → {1}", s.KnappTekst, s.MaalTabell) + (provekjoring ? " (" + T("prøvekjøring") + ")" : "")
                + (FraFil(s) ? " " + T("fra fil {0}", inn.Kilde(s.Id).Fil) : ""));

            using (var vb = Vb())
            using (var feilfil = new FeilFil(s.Id))
            {
                var tx = vb.BeginTransaction();
                bool fullfort = false;
                try
                {
                    var skjema = LesSkjema(vb, tx, s.MaalTabell);
                    if (skjema.Count == 0) throw new InvalidOperationException(T("Måltabellen finnes ikke i Visma Business: {0}", s.MaalTabell));
                    foreach (var k in s.Kolonner)
                        if (!skjema.ContainsKey(k.Maal)) throw new InvalidOperationException(T("Kolonnen {0} finnes ikke i {1}", k.Maal, s.MaalTabell));
                    SjekkSammensatt(s, skjema);

                    // Fra 1.89: Modus "erstatt" sletter alle rader i måltabellen først. Slettingen er i transaksjonen,
                    // så prøvekjøring og feil ruller den tilbake sammen med importen.
                    if (s.Erstatt)
                    {
                        using (var cmd = new SqlCommand("DELETE FROM " + Sitér(s.MaalTabell), vb, tx))
                        {
                            cmd.CommandTimeout = inn.KommandoTimeoutSek;
                            int slettet = cmd.ExecuteNonQuery();
                            Logg.Advarsel("  " + T("Erstatt hele tabellen: {0:N0} rader i {1} er slettet før importen", slettet, s.MaalTabell)
                                + (provekjoring ? " (" + T("prøvekjøring") + ")" : ""));
                        }
                    }

                    if (s.KunHvisTom)
                    {
                        using (var cmd = new SqlCommand("SELECT COUNT_BIG(*) FROM " + Sitér(s.MaalTabell), vb, tx))
                        {
                            cmd.CommandTimeout = inn.KommandoTimeoutSek;
                            long antall = Convert.ToInt64(cmd.ExecuteScalar());
                            if (antall > 0)
                                throw new InvalidOperationException(T("{0} har allerede {1:N0} rader. Steget kjøres bare mot en tom tabell, for å hindre dobbel import. Gjenopprett backup for å kjøre på nytt.", s.MaalTabell, antall));
                        }
                    }

                    // Kolonner som skrives: de som er mappet + påkrevde uten standardverdi
                    var mappet = new HashSet<string>(s.Kolonner.Select(k => k.Maal), StringComparer.OrdinalIgnoreCase);
                    var skriv = skjema.Values.Where(k => k.Skrivbar && (mappet.Contains(k.Navn) || (!k.Nullbar && !k.HarStandard))).ToList();

                    var batch = new DataTable();
                    foreach (var k in skriv) batch.Columns.Add(k.Navn, k.NetType);

                    // Eksisterende nøkler
                    var eksisterende = new HashSet<string>();
                    // Med "erstatt" er tabellen tom nå, men nøkkelsjekken fanger like nøkler i filen (ellers feiler hele bulk-skrivingen).
                    bool sjekkNokkel = s.Nokkel.Count > 0 && (s.Erstatt || string.Equals(s.Modus, "hoppOverEksisterende", StringComparison.OrdinalIgnoreCase));
                    if (s.Nokkel.Count > 0)
                    {
                        using (var cmd = new SqlCommand(string.Format("SELECT {0} FROM {1}",
                            string.Join(",", s.Nokkel.Select(n => "[" + n + "]")), Sitér(s.MaalTabell)), vb, tx))
                        {
                            cmd.CommandTimeout = inn.KommandoTimeoutSek;
                            using (var rd = cmd.ExecuteReader())
                                while (rd.Read()) eksisterende.Add(Nokkel(rd, s.Nokkel.Count));
                        }
                        if (eksisterende.Count > 0)
                            Logg.Info("  " + T("{0:N0} rader finnes fra før i {1}", eksisterende.Count, s.MaalTabell));
                    }

                    // Sekvenser
                    var sekvens = new Dictionary<string, long>(StringComparer.OrdinalIgnoreCase);
                    foreach (var k in s.Kolonner.Where(k => !string.IsNullOrEmpty(k.Sekvens)))
                    {
                        long start;
                        if (k.Sekvens.Equals("max", StringComparison.OrdinalIgnoreCase))
                        {
                            using (var cmd = new SqlCommand(string.Format("SELECT ISNULL(MAX([{0}]),0)+1 FROM {1}", k.Maal, Sitér(s.MaalTabell)), vb, tx))
                                start = Convert.ToInt64(cmd.ExecuteScalar());
                        }
                        else start = long.Parse(k.Sekvens, CultureInfo.InvariantCulture);
                        sekvens[k.Maal] = start;
                    }

                    var opsjoner = SqlBulkCopyOptions.CheckConstraints | (inn.KjorTriggere ? SqlBulkCopyOptions.FireTriggers : SqlBulkCopyOptions.Default);
                    using (var bulk = new SqlBulkCopy(vb, opsjoner, tx))
                    {
                        bulk.DestinationTableName = Sitér(s.MaalTabell);
                        bulk.BulkCopyTimeout = inn.KommandoTimeoutSek;
                        foreach (DataColumn dc in batch.Columns) bulk.ColumnMappings.Add(dc.ColumnName, dc.ColumnName);

                        using (var kilde = ApneKilde(s, 0))
                        {
                            var rd = kilde.Leser;
                            if (kilde.FraFil) Logg.Info("  " + T("Leser fra filen {0} rad for rad", kilde.Navn));
                            var ordinal = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
                            for (int i = 0; i < rd.FieldCount; i++) ordinal[rd.GetName(i)] = i;
                            var mangler = ManglendeKolonner(s, rd);
                            var hopp = HoppOver(s, kilde.FraFil, mangler);
                            MeldHoppOver(s, kilde.Navn, hopp);
                            if (mangler.Count > 0)
                                throw new InvalidOperationException(kilde.FraFil
                                    ? T("Filen {0} mangler kolonnene {1}. Overskriftene i filen må hete som M3-kolonnene i mapping\\{2}.", kilde.Navn, string.Join(", ", mangler), s.Fil)
                                    : T("Kildekolonnen {0} finnes ikke i M3-spørringen", string.Join(", ", mangler)));

                            var kuttetKolonner = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
                            var verdier = new Dictionary<string, object>(StringComparer.OrdinalIgnoreCase);
                            Func<string, object> hent = n => rd.GetValue(ordinal[n]);
                            while (rd.Read())
                            {
                                ct.ThrowIfCancellationRequested();
                                res.Lest++;                                verdier.Clear();
                                string nokkelTekst = "";
                                string feltTekst = "";
                                try
                                {
                                    foreach (var k in s.Kolonner.Where(k => string.IsNullOrEmpty(k.Sekvens) && !Hoppes(k, hopp)))
                                    {
                                        feltTekst = (k.Konstant != null ? "=" + k.Konstant : k.Kilde) + " → " + k.Maal;
                                        // Fast verdi (Konstant) går foran kilden og brukes som den er, uten transformasjon (fra 1.94)
                                        // Fra 1.95 kan kilden være flere felt (A#B), slått sammen med mellomrom før transformasjonene
                                        object v = k.Konstant != null ? (object)k.Konstant : tf.Bruk(KolonneDef.LesKilde(k, hent), k.Transform);
                                        bool kuttet;
                                        verdier[k.Maal] = TilMaal(v, skjema[k.Maal], out kuttet);
                                        if (kuttet && kuttetKolonner.Add(k.Maal))
                                            Logg.Advarsel("  " + T("Tekst kuttet til {0} tegn i {1} (første gang: rad {2})", skjema[k.Maal].Lengde, k.Maal, res.Lest));
                                    }
                                    feltTekst = "";
                                    if (s.Nokkel.Count > 0)
                                    {
                                        nokkelTekst = string.Join("\u001f", s.Nokkel.Select(n => verdier.ContainsKey(n) ? Normaliser(verdier[n]) : ""));
                                        if (sjekkNokkel && eksisterende.Contains(nokkelTekst)) { res.Hoppet++; continue; }
                                    }
                                    foreach (var k in s.Kolonner.Where(k => !string.IsNullOrEmpty(k.Sekvens)))
                                    {
                                        long n = sekvens[k.Maal]++;
                                        bool kuttet;
                                        verdier[k.Maal] = TilMaal(n, skjema[k.Maal], out kuttet);
                                    }
                                    var rad = batch.NewRow();
                                    foreach (var k in skriv)
                                    {
                                        object v;
                                        rad[k.Navn] = verdier.TryGetValue(k.Navn, out v) ? v : Standard(k);
                                    }
                                    batch.Rows.Add(rad);
                                    if (s.Nokkel.Count > 0) eksisterende.Add(nokkelTekst);
                                }
                                catch (Exception ex)
                                {
                                    res.Feil++;
                                    feilfil.Skriv(res.Lest, nokkelTekst.Length > 0 ? nokkelTekst.Replace("\u001f", "/") : KildeNokkel(s, rd, ordinal), ex.Message, feltTekst, rd);
                                    if (s.StoppVedFeil) throw new InvalidOperationException(T("Stoppet ved første feil: {0}", ex.Message), ex);
                                    continue;
                                }

                                if (batch.Rows.Count >= Math.Max(100, inn.Batchstorrelse))
                                {
                                    bulk.WriteToServer(batch);
                                    res.Skrevet += batch.Rows.Count;
                                    batch.Clear();
                                    if (fremdrift != null) fremdrift(res.Lest);
                                }
                            }
                        }
                        if (batch.Rows.Count > 0)
                        {
                            bulk.WriteToServer(batch);
                            res.Skrevet += batch.Rows.Count;
                        }
                    }

                    if (provekjoring) { tx.Rollback(); tf.ForkastNummerkart(); }
                    else { tx.Commit(); tf.LagreNummerkart(); }
                    fullfort = true;
                }
                finally
                {
                    if (!fullfort)
                    {
                        try { tx.Rollback(); } catch { }
                        tf.ForkastNummerkart();
                        Logg.Feil("  " + T("«{0}» ble rullet tilbake. Ingenting er lagret.", s.KnappTekst));
                    }
                }
                res.Tid = klokke.Elapsed;
                tf.MeldIngenTreff();
                if (feilfil.Antall > 0) { res.FeilFil = feilfil.Sti; Logg.Advarsel("  " + T("Rader med feil: {0}", feilfil.Sti)); }
            }
            if (fremdrift != null) fremdrift(res.Lest);
            (res.Feil > 0 ? (Action<string>)Logg.Advarsel : Logg.Ok)(string.Format("«{0}»: {1}", s.KnappTekst, res));
            return res;
        }

        private static string Normaliser(object v)
        {
            if (v == null || v == DBNull.Value) return "";
            return Transformasjoner.Tekst(v).Trim().ToUpperInvariant();
        }

        private static string Nokkel(IDataRecord rd, int antall)
        {
            var deler = new string[antall];
            for (int i = 0; i < antall; i++) deler[i] = Normaliser(rd.GetValue(i));
            return string.Join("\u001f", deler);
        }

        /// <summary>Nøkkelen til en rad som feilet før VB-nøkkelen var beregnet: kildeverdien til første nøkkelfelt som hentes fra kilden,
        /// ellers første kolonne i mappingen som hentes fra kilden, for eksempel «OKCUNO=10023».</summary>
        public static string KildeNokkel(StegDef s, IDataRecord rd, Dictionary<string, int> ordinal)
        {
            Func<KolonneDef, bool> lesbar = x => { var n = KolonneDef.Kilder(x); return n.Count > 0 && n.All(ordinal.ContainsKey); };
            var k = s.Kolonner.FirstOrDefault(x => lesbar(x) && s.Nokkel.Contains(x.Maal, StringComparer.OrdinalIgnoreCase))
                ?? s.Kolonner.FirstOrDefault(lesbar);
            if (k == null) return "";
            return k.Kilde + "=" + Transformasjoner.Tekst(KolonneDef.LesKilde(k, n => rd.GetValue(ordinal[n]))).Trim();
        }

        private static string RadTekst(IDataRecord rd)
        {
            var sb = new StringBuilder();
            for (int i = 0; i < rd.FieldCount; i++)
            {
                if (i > 0) sb.Append(" | ");
                sb.Append(rd.GetName(i)).Append('=').Append(Transformasjoner.Tekst(rd.GetValue(i)).Trim());
            }
            return sb.ToString();
        }

        // ------------------------------------------------------------------ forhåndsvisning

        public DataTable Forhandsvis(StegDef s, int antall)
        {
            var dt = new DataTable();
            foreach (var k in s.Kolonner) if (!dt.Columns.Contains(k.Maal)) dt.Columns.Add(k.Maal, typeof(string));
            dt.Columns.Add("_Feil", typeof(string)).Caption = T("_Feil");
            dt.Columns["_Feil"].ExtendedProperties["Status"] = true;
            dt.Columns.Add("_Kilde", typeof(string)).Caption = T("_Kilde");

            Dictionary<string, MaalKolonne> skjema;
            using (var vb = Vb()) skjema = LesSkjema(vb, null, s.MaalTabell);
            SjekkSammensatt(s, skjema);

            using (var kilde = ApneKilde(s, antall))
            {
                var rd = kilde.Leser;
                var hopp = HoppOver(s, kilde.FraFil, ManglendeKolonner(s, rd));
                MeldHoppOver(s, kilde.Navn, hopp);
                long rad = 0;
                while (rd.Read())
                {                    var r = dt.NewRow();
                    var feil = new List<string>();
                    foreach (var k in s.Kolonner)
                    {
                        if (Hoppes(k, hopp)) continue;
                        try
                        {
                            object v;
                            if (!string.IsNullOrEmpty(k.Sekvens)) v = T("(sekvens)");
                            else
                            {
                                v = k.Konstant != null ? (object)k.Konstant : tf.Bruk(KolonneDef.LesKilde(k, n => rd[n]), k.Transform);
                                MaalKolonne mk;
                                if (skjema.TryGetValue(k.Maal, out mk)) { bool kuttet; v = TilMaal(v, mk, out kuttet); if (kuttet) feil.Add(T("{0} kuttet", k.Maal)); }
                                else feil.Add(T("{0} finnes ikke i VB", k.Maal));
                            }
                            r[k.Maal] = Transformasjoner.Tekst(v);
                        }
                        catch (Exception ex) { feil.Add(k.Maal + ": " + ex.Message); }
                    }
                    r["_Feil"] = string.Join("; ", feil);
                    r["_Kilde"] = RadTekst(rd);
                    dt.Rows.Add(r);
                    rad++;
                }
            }
            tf.ForkastNummerkart();
            tf.MeldIngenTreff();
            return dt;
        }

        // ------------------------------------------------------------------ validering

        public int Valider(List<StegDef> steg) { return Valider(steg, null); }

        /// <summary>Validerer stegene, og avstemmingskontroller som skal avstemmes mot fil (FilVerdi/FilNokkel finnes i filen).</summary>
        public int Valider(List<StegDef> steg, AvstemmingFil avstemming)
        {
            int feil = 0;
            using (var vb = Vb())
            {
                foreach (var s in steg.Where(x => x.ErAktiv))
                {
                    var meld = new List<string>();
                    var skjema = LesSkjema(vb, null, s.MaalTabell ?? "");
                    if (skjema.Count == 0) meld.Add(T("måltabellen {0} finnes ikke", s.MaalTabell));
                    else
                    {
                        foreach (var k in s.Kolonner.Where(k => !skjema.ContainsKey(k.Maal))) meld.Add(T("VB-kolonne mangler: {0}", k.Maal));
                        foreach (var x in SammensattIkkeTekst(s, skjema)) meld.Add(T("flere felt med # er bare lov til tekstfelt: {0}", x));
                        foreach (var n in s.Nokkel.Where(n => !skjema.ContainsKey(n))) meld.Add(T("nøkkelkolonne mangler: {0}", n));
                        var mappet = new HashSet<string>(s.Kolonner.Select(k => k.Maal), StringComparer.OrdinalIgnoreCase);
                        var pakrevd = skjema.Values.Where(k => k.Skrivbar && !k.Nullbar && !k.HarStandard && !mappet.Contains(k.Navn)).Select(k => k.Navn).ToList();
                        if (pakrevd.Count > 0)
                            Logg.Info("  " + T("{0}: {1} påkrevde kolonner uten mapping får 0/tom tekst ({2})", s.KnappTekst, pakrevd.Count, string.Join(", ", pakrevd.Take(12)) + (pakrevd.Count > 12 ? " …" : "")));
                    }
                    bool fil = FraFil(s);
                    try
                    {
                        // Bare overskriftene leses. M3-tilkoblingen åpnes bare for steg som leser fra M3.
                        using (var kilde = ApneKilde(s, -1))
                        {
                            if (fil) Logg.Info("  " + T("{0}: leser fra filen {1}", s.KnappTekst, inn.Kilde(s.Id).Fil));
                            var mangler = ManglendeKolonner(s, kilde.Leser);
                            MeldHoppOver(s, kilde.Navn, HoppOver(s, kilde.FraFil, mangler));
                            foreach (var m in mangler)
                                meld.Add(fil ? T("kolonne mangler i filen {0}: {1}", kilde.Navn, m) : T("M3-kolonne mangler i spørringen: {0}", m));
                        }
                    }
                    catch (Exception ex) { meld.Add(fil ? T("filen kan ikke leses: {0}", ex.Message) : T("M3-spørringen feiler: {0}", ex.Message)); }

                    foreach (var k in s.Kolonner.Where(k => !string.IsNullOrEmpty(k.Transform)))
                    {
                        foreach (var del in k.Transform.Split('|'))
                        {
                            string d = del.Trim();
                            if (d.StartsWith("vboppslag:", StringComparison.OrdinalIgnoreCase))
                            {
                                // Fra 1.90: tabellen og begge kolonnene må finnes i Visma Business
                                try
                                {
                                    var del3 = Transformasjoner.VbOppslagDeler(d.Substring(d.IndexOf(':') + 1));
                                    var ts = LesSkjema(vb, null, del3[0]);
                                    if (ts.Count == 0) meld.Add(T("måltabellen {0} finnes ikke", del3[0]));
                                    else foreach (var kol in new[] { del3[1], del3[2] }.Where(x => !ts.ContainsKey(x)))
                                        meld.Add(T("Kolonnen {0} finnes ikke i {1}", kol, del3[0]));
                                }
                                catch (Exception ex) { meld.Add(ex.Message); }
                            }
                            else if (d.StartsWith("lookup", StringComparison.OrdinalIgnoreCase))
                            {
                                string navn = d.Substring(d.IndexOf(':') + 1);
                                try { Transformasjoner.LesKodefil(System.IO.Path.Combine(Program.KodeMappe, navn + ".csv")); }
                                catch (Exception ex) { meld.Add(ex.Message); }
                            }
                        }
                    }

                    if (meld.Count == 0) Logg.Ok(T("{0} ({1}): mapping OK", s.KnappTekst, s.Fil));
                    else
                    {
                        feil += meld.Count;
                        foreach (var m in meld) Logg.Feil(string.Format("{0} ({1}): {2}", s.KnappTekst, s.Fil, m));
                    }
                }
            }
            if (avstemming != null) feil += ValiderAvstemmingMotFil(avstemming);
            return feil;
        }

        private int ValiderAvstemmingMotFil(AvstemmingFil avstemming)
        {
            int feil = 0;
            foreach (var k in avstemming.Kontroller.Where(x => !string.IsNullOrWhiteSpace(x.Steg) && inn.FraFil(x.Steg.Trim())))
            {
                var meld = new List<string>();
                if (string.IsNullOrWhiteSpace(k.FilVerdi)) meld.Add(T("steget «{0}» importeres fra fil, men kontrollen mangler FilVerdi i avstemming.json", k.Steg));
                else
                {
                    try
                    {
                        using (var l = FilKilde.Apne(inn.Kilde(k.Steg.Trim()).Fil, -1))
                        {
                            foreach (var uttrykk in new[] { k.FilVerdi, k.FilNokkel })
                            {
                                if (string.IsNullOrWhiteSpace(uttrykk) || string.Equals(uttrykk.Trim(), "antall", StringComparison.OrdinalIgnoreCase)) continue;
                                string kol, kjede;
                                DelFilUttrykk(uttrykk, out kol, out kjede);
                                bool finnes = false;
                                for (int i = 0; i < l.FieldCount; i++) if (string.Equals(l.GetName(i), kol, StringComparison.OrdinalIgnoreCase)) finnes = true;
                                if (!finnes) meld.Add(T("kolonnen {0} mangler i filen", kol));
                            }
                        }
                    }
                    catch (Exception ex) { meld.Add(T("filen kan ikke leses: {0}", ex.Message)); }
                }
                if (meld.Count == 0) Logg.Ok(T("Avstemming «{0}»: avstemmes mot fil, OK", k.NavnTekst));
                foreach (var m in meld) { feil++; Logg.Feil(T("Avstemming «{0}»: {1}", k.NavnTekst, m)); }
            }
            return feil;
        }

        // ------------------------------------------------------------------ avstemming

        /// <summary>Avstemmer hver kontroll. Kilden er M3 (KildeSql), eller filen hvis kontrollens steg er importert fra fil (FilVerdi/FilNokkel).
        /// Differanse = Visma Business − kilden.</summary>
        public DataTable Avstem(AvstemmingFil def)
        {
            if (inn.ErMal) throw new InvalidOperationException(MalMelding);
            var dt = new DataTable();
            dt.Columns.Add("Kontroll").Caption = T("Kontroll");
            dt.Columns.Add("Kilde").Caption = T("Kilde");
            dt.Columns.Add("Nøkkel").Caption = T("Nøkkel");
            dt.Columns.Add("M3 / fil", typeof(decimal)).Caption = T("M3 / fil");
            dt.Columns.Add("Visma Business", typeof(decimal)).Caption = "Visma Business";
            dt.Columns.Add("Differanse", typeof(decimal)).Caption = T("Differanse");
            dt.Columns.Add("Status").Caption = T("Status");
            dt.Columns["Status"].ExtendedProperties["Status"] = true;

            SqlConnection m3 = null;
            try
            {
                using (var vb = Vb())
                {
                    foreach (var k in def.Kontroller)
                    {
                        bool fil = !string.IsNullOrWhiteSpace(k.Steg) && inn.FraFil(k.Steg.Trim());
                        string kildeNavn = inn.ErM3 ? "M3" : inn.FraSystemVisning;
                        if (!fil && string.IsNullOrWhiteSpace(k.KildeSql) && !inn.KunFil)
                        {
                            // Fra 1.85: et eget Fra system har ikke alltid kildespørring i avstemmingen
                            dt.Rows.Add(k.NavnTekst, kildeNavn, "", DBNull.Value, DBNull.Value, DBNull.Value,
                                T("IKKE KONTROLLERT: kontrollen har ingen KildeSql i avstemming.json for {0}", kildeNavn));
                            continue;
                        }
                        if (inn.KunFil && !fil)
                        {
                            // Fra 1.77: uten steg kan kontrollen ikke avstemmes mot fil, og M3 brukes ikke
                            dt.Rows.Add(k.NavnTekst, T("fil"), "", DBNull.Value, DBNull.Value, DBNull.Value,
                                T("IKKE KONTROLLERT: Fra system er M3 (fil), og kontrollen har ikke noe steg i avstemming.json"));
                            continue;
                        }
                        try
                        {
                            Dictionary<string, decimal> kilde, maal;
                            if (fil)
                            {
                                string sti = inn.Kilde(k.Steg.Trim()).Fil;
                                kildeNavn = T("fil: {0}", System.IO.Path.GetFileName(sti));
                                if (string.IsNullOrWhiteSpace(k.FilVerdi))
                                {
                                    dt.Rows.Add(k.NavnTekst, kildeNavn, "", DBNull.Value, DBNull.Value, DBNull.Value,
                                        T("IKKE KONTROLLERT: steget «{0}» er importert fra fil, men kontrollen mangler FilVerdi i avstemming.json", k.Steg));
                                    continue;
                                }
                                Logg.Info("  " + T("{0}: avstemmes mot filen {1}", k.NavnTekst, sti));
                                kilde = AvstemFil(k, sti, tf);
                            }
                            else
                            {
                                if (m3 == null) m3 = M3();
                                using (var cmd = M3Kommando(m3, k.KildeSql)) kilde = LesNokkelVerdi(cmd);
                            }
                            using (var cmd = new SqlCommand(k.MaalSql, vb)) { cmd.CommandTimeout = inn.KommandoTimeoutSek; LeggTilParametre(cmd); maal = LesNokkelVerdi(cmd); }
                            foreach (var n in kilde.Keys.Union(maal.Keys).OrderBy(x => x))
                            {
                                decimal a = kilde.ContainsKey(n) ? kilde[n] : 0m, b = maal.ContainsKey(n) ? maal[n] : 0m;
                                decimal diff = b - a;
                                dt.Rows.Add(k.NavnTekst, kildeNavn, n == "(total)" ? T("(total)") : n, a, b, diff, Math.Abs(diff) <= k.Toleranse ? "OK" : T("AVVIK"));
                            }
                        }
                        catch (Exception ex) { dt.Rows.Add(k.NavnTekst, kildeNavn, "", DBNull.Value, DBNull.Value, DBNull.Value, T("FEIL: {0}", ex.Message)); }
                    }
                }
            }
            finally
            {
                if (m3 != null) m3.Dispose();
                tf.ForkastNummerkart();   // nummer:-transformasjoner i FilNokkel skal ikke lagre noe
                tf.MeldIngenTreff();
            }
            int avvik = dt.AsEnumerable().Count(r => (string)r["Status"] != "OK");
            string sqlKilde = inn.ErM3 ? "M3" : inn.FraSystemVisning;   // som kildeNavn over (fra 1.102 også for egne Fra system)
            int filer = dt.AsEnumerable().Select(r => (string)r["Kilde"]).Distinct().Count(x => x != sqlKilde);
            if (avvik == 0) Logg.Ok(T("Avstemming: alle {0} kontrollpunkter stemmer", dt.Rows.Count));
            else Logg.Advarsel(T("Avstemming: {0} av {1} kontrollpunkter har avvik", avvik, dt.Rows.Count));
            if (filer > 0) Logg.Info("  " + T("{0} kontroller er avstemt mot fil i stedet for M3 (se kolonnen Kilde)", dt.AsEnumerable().Count(r => (string)r["Kilde"] != sqlKilde)));
            return dt;
        }

        /// <summary>Deler "KOLONNE|transform|transform" i kolonnen og transformasjonskjeden.</summary>
        public static void DelFilUttrykk(string uttrykk, out string kolonne, out string kjede)
        {
            string u = (uttrykk ?? "").Trim();
            int i = u.IndexOf('|');
            kolonne = (i < 0 ? u : u.Substring(0, i)).Trim();
            kjede = i < 0 ? "" : u.Substring(i + 1);
        }

        /// <summary>Summerer filen slik KildeSql gjør i M3: FilVerdi ("antall" eller kolonne med transformasjoner) per FilNokkel, eller én total.
        /// Filen leses rad for rad. Nøkler sammenlignes som tekst, slik Visma Business-spørringen gir dem.</summary>
        public static Dictionary<string, decimal> AvstemFil(AvstemDef k, string fil, Transformasjoner tf)
        {
            var d = new Dictionary<string, decimal>();
            bool antall = string.Equals((k.FilVerdi ?? "").Trim(), "antall", StringComparison.OrdinalIgnoreCase);
            string vKol = null, vKjede = null, nKol = null, nKjede = null;
            if (!antall) DelFilUttrykk(k.FilVerdi, out vKol, out vKjede);
            bool medNokkel = !string.IsNullOrWhiteSpace(k.FilNokkel);
            if (medNokkel) DelFilUttrykk(k.FilNokkel, out nKol, out nKjede);
            using (var l = FilKilde.Apne(fil, 0))
            {
                int vi = antall ? -1 : l.GetOrdinal(vKol);
                int ni = medNokkel ? l.GetOrdinal(nKol) : -1;
                while (l.Read())
                {
                    try
                    {
                        string n = medNokkel ? Transformasjoner.Tekst(tf.Bruk(l.GetValue(ni), nKjede)).Trim() : "(total)";
                        decimal v = antall ? 1m : Transformasjoner.Desimal(tf.Bruk(l.GetValue(vi), vKjede));
                        decimal f;
                        d[n] = (d.TryGetValue(n, out f) ? f : 0m) + v;
                    }
                    catch (Exception ex)
                    {
                        throw new InvalidDataException(T("rad {0} i {1}: {2}", l.RadNr, System.IO.Path.GetFileName(fil), ex.Message), ex);
                    }
                }
            }
            if (!medNokkel && !d.ContainsKey("(total)")) d["(total)"] = 0m;
            return d;
        }

        /// <summary>Spørringen returnerer enten én verdi, eller to kolonner: nøkkel og verdi.</summary>
        private static Dictionary<string, decimal> LesNokkelVerdi(SqlCommand cmd)
        {
            var d = new Dictionary<string, decimal>();
            using (var rd = cmd.ExecuteReader())
            {
                while (rd.Read())
                {
                    if (rd.FieldCount == 1) d["(total)"] = Transformasjoner.Desimal(rd.GetValue(0));
                    else
                    {
                        string n = Transformasjoner.Tekst(rd.GetValue(0)).Trim();
                        decimal v = Transformasjoner.Desimal(rd.GetValue(1));
                        d[n] = (d.ContainsKey(n) ? d[n] : 0m) + v;
                    }
                }
            }
            return d;
        }

        // ------------------------------------------------------------------ backup

        /// <summary>Tar backup av Visma Business-databasen. Backupen skrives av SQL Server selv, så mappen ligger på SQL-serveren
        /// og må være skrivbar for SQL Server-tjenesten. Mappen opprettes av SQL Server hvis den mangler.
        /// Uten BackupMappe brukes SQL Servers standard backupmappe.</summary>
        public string TaBackup()
        {
            using (var vb = Vb())
            {
                string db = vb.Database;
                string mappe = (inn.BackupMappe ?? "").Trim();
                bool iProsjekt = BrukProsjektBackup(ProsjektBackupMappe, inn.SqlInstans);
                if (iProsjekt)
                {
                    mappe = ProsjektBackupMappe;
                    SikreProsjektBackup(vb, mappe);
                    Logg.Info("  " + T("Backupen lagres i prosjektets backup-mappe: {0}", mappe));
                }
                else if (!string.IsNullOrEmpty(ProsjektBackupMappe))
                {
                    Logg.Advarsel("  " + T("SQL-instansen {0} er på en annen maskin, så SQL Server kan ikke skrive til prosjektets backup-mappe. Backupen lagres i BackupMappe på SQL-serveren i stedet.", inn.SqlInstans));
                }
                if (iProsjekt) { }
                else if (mappe.Length == 0)
                {
                    mappe = StandardBackupMappe(vb);
                    if (string.IsNullOrEmpty(mappe)) throw new InvalidOperationException(T("BackupMappe er ikke satt i innstillinger.json, og SQL Servers standard backupmappe ble ikke funnet."));
                    Logg.Info("  " + T("Bruker SQL Servers standard backupmappe: {0}", mappe));
                }
                else
                {
                    // Opprettes av SQL Server-tjenesten selv, som da også får skrivetilgang. Krever sysadmin (f.eks. sa).
                    try
                    {
                        using (var cmd = new SqlCommand("EXEC master.sys.xp_create_subdir @mappe", vb))
                        {
                            cmd.Parameters.Add("@mappe", SqlDbType.NVarChar, 4000).Value = mappe;
                            cmd.ExecuteNonQuery();
                        }
                    }
                    catch (SqlException ex)
                    {
                        Logg.Advarsel("  " + T("Kunne ikke opprette backupmappen {0} på SQL-serveren: {1}", mappe, ex.Message));
                    }
                }

                string fil = System.IO.Path.Combine(mappe, string.Format("{0}_{1:yyyyMMdd}___{1:HHmmss}.bak", db, DateTime.Now));
                try
                {
                    using (var cmd = new SqlCommand(string.Format("BACKUP DATABASE [{0}] TO DISK = @fil WITH COPY_ONLY, INIT, CHECKSUM", db.Replace("]", "]]")), vb))
                    {
                        cmd.CommandTimeout = 0;
                        cmd.Parameters.AddWithValue("@fil", fil);
                        cmd.ExecuteNonQuery();
                    }
                }
                catch (SqlException ex)
                {
                    if (iProsjekt && (ex.Number == 3201 || ex.Message.Contains("Operating system error")))
                        throw new InvalidOperationException(T(
                            "Backupen kunne ikke skrives til prosjektets backup-mappe {0}. SQL Server-tjenesten må ha skrivetilgang til mappen (se advarselen over hvis tilgangen ikke kunne gis automatisk). SQL Server sa: {1}",
                            mappe, ex.Message), ex);
                    if (ex.Number == 3201 || ex.Message.Contains("Operating system error"))
                        throw new InvalidOperationException(T(
                            "Backupen kunne ikke skrives til {0}. Mappen ligger på SQL-serveren ({1}), ikke nødvendigvis på denne maskinen, og SQL Server-tjenesten må ha skrivetilgang til den. Velg en annen BackupMappe i innstillinger.json, eller la den stå tom for å bruke SQL Servers standard backupmappe. SQL Server sa: {2}",
                            mappe, inn.SqlInstans, ex.Message), ex);
                    throw;
                }
                return fil;
            }
        }

        // ------------------------------------------------------------------ gjenoppretting

        /// <summary>Mappen backupene ligger i: BackupMappe fra innstillingene, ellers SQL Servers standard backupmappe.</summary>
        public string FinnBackupMappe()
        {
            if (BrukProsjektBackup(ProsjektBackupMappe, inn.SqlInstans)) return ProsjektBackupMappe;
            string mappe = (inn.BackupMappe ?? "").Trim();
            if (mappe.Length > 0) return mappe;
            using (var c = new SqlConnection(inn.MasterTilkobling()))
            {
                c.Open();
                return StandardBackupMappe(c);
            }
        }

        /// <summary>Om SQL-instansen kjører på denne maskinen. Da er stiene i filvelgeren de samme som SQL Server ser.</summary>
        public static bool ErLokalInstans(string instans)
        {
            string vert = (instans ?? "").Trim();
            if (vert.StartsWith("tcp:", StringComparison.OrdinalIgnoreCase)) vert = vert.Substring(4);
            int i = vert.IndexOfAny(new[] { '\\', ',' });
            if (i >= 0) vert = vert.Substring(0, i);
            vert = vert.Trim().ToLowerInvariant();
            return vert == "" || vert == "." || vert == "(local)" || vert == "localhost" || vert == "127.0.0.1" || vert == "(localdb)"
                || vert == Environment.MachineName.ToLowerInvariant();
        }

        /// <summary>Leser hodet i backupfilen (RESTORE HEADERONLY): hvilken database den er tatt av, når, og om den har kontrollsum.</summary>
        public BackupInfo LesBackupInfo(string fil)
        {
            using (var c = new SqlConnection(inn.MasterTilkobling()))
            {
                c.Open();
                using (var cmd = new SqlCommand("RESTORE HEADERONLY FROM DISK = @fil", c))
                {
                    cmd.CommandTimeout = inn.KommandoTimeoutSek;
                    cmd.Parameters.AddWithValue("@fil", fil);
                    using (var rd = cmd.ExecuteReader())
                    {
                        if (!rd.Read()) throw new InvalidOperationException(T("Fant ingen backup i filen {0}", fil));
                        var b = new BackupInfo { Fil = fil };
                        b.Database = Convert.ToString(rd["DatabaseName"]);
                        b.Server = Convert.ToString(rd["ServerName"]);
                        b.Tatt = rd["BackupFinishDate"] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(rd["BackupFinishDate"]);
                        b.Type = Convert.ToInt32(rd["BackupType"]);
                        b.HarKontrollsum = Convert.ToInt32(rd["HasBackupChecksums"]) == 1;
                        b.Antall = 1;
                        while (rd.Read()) b.Antall++;
                        return b;
                    }
                }
            }
        }

        /// <summary>Gjenoppretter Visma Business-databasen fra en backupfil og overskriver den som finnes.
        /// Alle andre tilkoblinger mot databasen kobles fra (SINGLE_USER WITH ROLLBACK IMMEDIATE), og åpne transaksjoner rulles tilbake.
        /// Kjøres fra master, så programmet selv ikke holder databasen.</summary>
        public void Gjenopprett(BackupInfo b)
        {
            string db = (inn.VbDatabase ?? "").Trim();
            if (db.Length == 0) throw new InvalidOperationException(T("VB-database er ikke fylt inn."));
            if (b == null || string.IsNullOrEmpty(b.Fil)) throw new ArgumentException(T("Ingen backupfil er valgt."));
            if (b.Type != 1) throw new InvalidOperationException(T("Filen inneholder ikke en full databasebackup, og kan ikke gjenopprettes alene."));
            string q = "[" + db.Replace("]", "]]") + "]";

            SqlConnection.ClearAllPools();   // programmets egne tilkoblinger i bassenget slippes
            using (var c = new SqlConnection(inn.MasterTilkobling()))
            {
                c.Open();
                bool finnes;
                using (var cmd = new SqlCommand("SELECT COUNT(*) FROM sys.databases WHERE name = @db", c))
                {
                    cmd.Parameters.AddWithValue("@db", db);
                    finnes = Convert.ToInt32(cmd.ExecuteScalar()) > 0;
                }
                bool enkeltbruker = false;
                try
                {
                    if (finnes)
                    {
                        int aktive;
                        using (var cmd = new SqlCommand("SELECT COUNT(*) FROM sys.dm_exec_sessions WHERE database_id = DB_ID(@db) AND session_id <> @@SPID", c))
                        {
                            cmd.Parameters.AddWithValue("@db", db);
                            aktive = Convert.ToInt32(cmd.ExecuteScalar());
                        }
                        Logg.Info("  " + T("Kobler fra {0} aktive tilkoblinger mot {1}", aktive, db));
                        using (var cmd = new SqlCommand("ALTER DATABASE " + q + " SET SINGLE_USER WITH ROLLBACK IMMEDIATE", c))
                        {
                            cmd.CommandTimeout = inn.KommandoTimeoutSek;
                            cmd.ExecuteNonQuery();
                        }
                        enkeltbruker = true;
                    }
                    Logg.Info("  " + T("Gjenoppretter {0} fra {1} …", db, b.Fil));
                    using (var cmd = new SqlCommand("RESTORE DATABASE " + q + " FROM DISK = @fil WITH REPLACE, RECOVERY" + (b.HarKontrollsum ? ", CHECKSUM" : ""), c))
                    {
                        cmd.CommandTimeout = 0;
                        cmd.Parameters.AddWithValue("@fil", b.Fil);
                        cmd.ExecuteNonQuery();
                    }
                }
                catch (SqlException ex)
                {
                    if (ex.Message.Contains("MOVE"))
                        throw new InvalidOperationException(T("Backupen er tatt av en database med andre datafiler, og kan ikke legges over {0} uten å flytte filene (WITH MOVE). Gjenopprett den med SQL Server Management Studio. SQL Server sa: {1}", db, ex.Message), ex);
                    throw;
                }
                finally
                {
                    // Databasen åpnes for alle igjen, også om gjenopprettingen feilet
                    if (enkeltbruker)
                    {
                        try
                        {
                            using (var cmd = new SqlCommand("IF DB_ID(@db) IS NOT NULL ALTER DATABASE " + q + " SET MULTI_USER", c))
                            {
                                cmd.Parameters.AddWithValue("@db", db);
                                cmd.ExecuteNonQuery();
                            }
                        }
                        catch (SqlException ex) { Logg.Advarsel("  " + T("Kunne ikke sette databasen tilbake til flerbruker: {0}", ex.Message)); }
                    }
                }
            }
            SqlConnection.ClearAllPools();
        }

        /// <summary>SQL Servers standard backupmappe (som i Management Studio).</summary>
        private static string StandardBackupMappe(SqlConnection c)
        {
            try
            {
                using (var cmd = new SqlCommand("SELECT CAST(SERVERPROPERTY('InstanceDefaultBackupPath') AS nvarchar(4000))", c))
                {
                    object v = cmd.ExecuteScalar();
                    if (v != null && v != DBNull.Value && ((string)v).Trim().Length > 0) return ((string)v).Trim();
                }
            }
            catch (SqlException) { }
            try
            {
                using (var cmd = new SqlCommand("DECLARE @d nvarchar(4000); EXEC master.dbo.xp_instance_regread N'HKEY_LOCAL_MACHINE', N'Software\\Microsoft\\MSSQLServer\\MSSQLServer', N'BackupDirectory', @d OUTPUT; SELECT @d", c))
                {
                    object v = cmd.ExecuteScalar();
                    if (v != null && v != DBNull.Value) return ((string)v).Trim();
                }
            }
            catch (SqlException) { }
            return null;
        }
    }
}
