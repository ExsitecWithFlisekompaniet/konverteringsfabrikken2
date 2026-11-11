using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Konverteringsfabrikken
{
    // ========================================================================================= Fri Data Import (fra 1.51)
    //
    // Fri import til en valgfri tabell i Visma Business, utenom mapping-filene. Flyten er den samme for begge datakildene:
    //
    //   datakilde ──► #Kilde ──► importskriptet ──► tabellen i Visma Business
    //
    //  - Datakilden er en fil (CSV/Excel; alle kolonner tekst) eller en utlesing fra en database på samme SQL Server: et SELECT-skript
    //    i den databasen, eller hele den valgte kildetabellen når utlesingsskriptet er tomt (kolonnetypene beholdes).
    //    Radene legges i den midlertidige tabellen #Kilde på Visma Business-tilkoblingen.
    //  - Importskriptet: starter det med SELECT eller WITH, skrives resultatet til tabellen. Kolonnenavnene må hete som feltene.
    //    Verdiene konverteres og kontrolleres som i importstegene (TilMaal), påkrevde felt som mangler får standardverdi, og rader
    //    med feil går til en feilfil. Tomt importskript: #Kilde skrives rett inn. Andre skript (INSERT, UPDATE, MERGE …) kjøres som de
    //    er i Visma Business-databasen, i samme transaksjon som skrivingen.
    //
    // Alt skrives i én transaksjon i Visma Business; prøvekjøring ruller tilbake. {KILDE} byttes med [kildedatabasen], {VB} med
    // [Visma Business-databasen] og {M3} med M3-skjemaet. @CONO, @DIVI og @FROMYEAR fylles inn som i importstegene.

    /// <summary>Valgene i vinduet Fri Data Import. Lagres i innstillingene (DataImport), så de står der neste gang.</summary>
    public class DataImportValg
    {
        /// <summary>Tabellen i Visma Business som dataene skrives til.</summary>
        public string Tabell { get; set; }
        /// <summary>Importskriptet. Leser fra #Kilde.</summary>
        public string Skript { get; set; }
        /// <summary>true = datakilden er en fil (CSV/Excel), false = en database på samme server.</summary>
        public bool FraFil { get; set; }
        public string Fil { get; set; }
        public string Database { get; set; }
        /// <summary>Tabellen i kildedatabasen. Brukes når utlesingsskriptet er tomt.</summary>
        public string KildeTabell { get; set; }
        /// <summary>Utlesingsskriptet (SELECT) som kjøres i kildedatabasen.</summary>
        public string Utlesing { get; set; }

        public DataImportValg() { Tabell = ""; Skript = ""; FraFil = false; Fil = ""; Database = ""; KildeTabell = ""; Utlesing = ""; }

        public DataImportValg Kopi()
        {
            return new DataImportValg { Tabell = Tabell, Skript = Skript, FraFil = FraFil, Fil = Fil, Database = Database, KildeTabell = KildeTabell, Utlesing = Utlesing };
        }
    }

    /// <summary>Tolking av skriptene i Fri Data Import, uten database (testes).</summary>
    public static class DataImportSkript
    {
        /// <summary>Navnet datakilden har i importskriptet: den midlertidige tabellen #Kilde.</summary>
        public const string FilTabell = "#Kilde";

        /// <summary>true hvis skriptet er en spørring (første ord SELECT eller WITH etter kommentarer, blanke og parenteser).
        /// Da skrives resultatet til tabellen. Ellers kjøres skriptet som det er.</summary>
        public static bool ErUtvalg(string sql)
        {
            string ord = ForsteOrd(sql);
            return ord == "SELECT" || ord == "WITH";
        }

        /// <summary>Første ord i skriptet med store bokstaver, etter blanke, kommentarer (-- og /* */), parenteser og semikolon.</summary>
        public static string ForsteOrd(string sql)
        {
            if (sql == null) return "";
            int i = 0, n = sql.Length;
            while (i < n)
            {
                char c = sql[i];
                if (char.IsWhiteSpace(c) || c == '(' || c == ';') { i++; continue; }
                if (c == '-' && i + 1 < n && sql[i + 1] == '-') { while (i < n && sql[i] != '\n') i++; continue; }
                if (c == '/' && i + 1 < n && sql[i + 1] == '*')
                {
                    int slutt = sql.IndexOf("*/", i + 2, StringComparison.Ordinal);
                    i = slutt < 0 ? n : slutt + 2;
                    continue;
                }
                break;
            }
            int start = i;
            while (i < n && (char.IsLetter(sql[i]) || sql[i] == '_')) i++;
            return sql.Substring(start, i - start).ToUpperInvariant();
        }

        /// <summary>true hvis skriptet bare består av blanke og kommentarer.</summary>
        public static bool ErTomt(string sql) { return ForsteOrd(sql).Length == 0 && !HarKode(sql); }

        private static bool HarKode(string sql)
        {
            if (sql == null) return false;
            // ForsteOrd gir tom tekst også for skript som starter med et tegn som ikke er en bokstav, f.eks. #Kilde eller @x
            int i = 0, n = sql.Length;
            while (i < n)
            {
                char c = sql[i];
                if (char.IsWhiteSpace(c) || c == ';') { i++; continue; }
                if (c == '-' && i + 1 < n && sql[i + 1] == '-') { while (i < n && sql[i] != '\n') i++; continue; }
                if (c == '/' && i + 1 < n && sql[i + 1] == '*') { int s = sql.IndexOf("*/", i + 2, StringComparison.Ordinal); i = s < 0 ? n : s + 2; continue; }
                return true;
            }
            return false;
        }

        /// <summary>Bytter {KILDE} med [kildedatabasen] og {VB} med [Visma Business-databasen].</summary>
        public static string ByttTokens(string sql, string kildeDb, string vbDb)
        {
            sql = sql ?? "";
            if (sql.Contains("{KILDE}"))
            {
                if (string.IsNullOrWhiteSpace(kildeDb)) throw new InvalidOperationException(Sprak.T("Skriptet bruker {0}, men ingen database er valgt som datakilde.", "{KILDE}"));
                sql = sql.Replace("{KILDE}", Sitér(kildeDb));
            }
            if (sql.Contains("{VB}")) sql = sql.Replace("{VB}", Sitér(vbDb ?? ""));
            return sql;
        }

        /// <summary>Navn i hakeparenteser. schema.tabell blir [schema].[tabell].</summary>
        public static string Sitér(string navn)
        {
            return string.Join(".", (navn ?? "").Split('.').Select(d => "[" + d.Trim().Trim('[', ']').Replace("]", "]]") + "]"));
        }

        /// <summary>Utlesingen fra kildedatabasen: skriptet, eller SELECT * FROM kildetabellen når skriptet er tomt.</summary>
        public static string Utlesing(DataImportValg v)
        {
            if (!ErTomt(v.Utlesing)) return v.Utlesing;
            if (string.IsNullOrWhiteSpace(v.KildeTabell)) return "";
            return "SELECT * FROM " + Sitér(v.KildeTabell);
        }

        /// <summary>SQL-typen en kolonne i #Kilde får, ut fra typen i utlesingen. Tekst og ukjente typer blir NVARCHAR(MAX).</summary>
        public static string SqlType(Type t, int presisjon, int skala)
        {
            if (t == typeof(int)) return "INT";
            if (t == typeof(long)) return "BIGINT";
            if (t == typeof(short)) return "SMALLINT";
            if (t == typeof(byte)) return "TINYINT";
            if (t == typeof(bool)) return "BIT";
            if (t == typeof(decimal))
            {
                int p = presisjon > 0 && presisjon <= 38 ? presisjon : 38, s = skala >= 0 && skala <= p ? skala : Math.Min(10, p);
                return string.Format(CultureInfo.InvariantCulture, "DECIMAL({0},{1})", p, s);
            }
            if (t == typeof(double)) return "FLOAT";
            if (t == typeof(float)) return "REAL";
            if (t == typeof(DateTime)) return "DATETIME2";
            if (t == typeof(DateTimeOffset)) return "DATETIMEOFFSET";
            if (t == typeof(TimeSpan)) return "TIME";
            if (t == typeof(Guid)) return "UNIQUEIDENTIFIER";
            if (t == typeof(byte[])) return "VARBINARY(MAX)";
            return "NVARCHAR(MAX)";
        }

        /// <summary>En SELECT-mal fra #Kilde med de skrivbare feltene i tabellen: påkrevde felt (NOT NULL uten standardverdi) først,
        /// hvert felt med type og navnet i Visma Business som kommentar.</summary>
        public static string Mal(string tabell, IEnumerable<MaalKolonne> kolonner)
        {
            var skrivbare = kolonner.Where(k => k.Skrivbar).ToList();
            var paakrevd = skrivbare.Where(k => !k.Nullbar && !k.HarStandard).ToList();
            var resten = skrivbare.Where(k => k.Nullbar || k.HarStandard).ToList();
            var sb = new StringBuilder();
            sb.AppendLine("-- " + Sprak.T("Fri Data Import til {0}. Slett feltene du ikke trenger, og bytt NULL med kolonnen eller uttrykket fra kilden.", tabell));
            if (paakrevd.Count < skrivbare.Count && paakrevd.Count > 0)
                sb.AppendLine("-- " + Sprak.T("Påkrevde felt står først. De får 0, tom tekst eller 1900-01-01 hvis de ikke er med."));
            sb.AppendLine("SELECT");
            var alle = paakrevd.Concat(resten).ToList();
            VbFeltnavn feltnavn = null;
            try { feltnavn = VbFeltnavn.Les(VbFeltnavn.Fil); } catch (Exception) { }
            for (int i = 0; i < alle.Count; i++)
            {
                var k = alle[i];
                string type = k.Type + (k.Lengde > 0 && k.NetType == typeof(string) ? "(" + k.Lengde + ")" : k.Lengde == -1 ? "(max)" : "");
                string navn = feltnavn == null ? "" : feltnavn.Navn(tabell, k.Navn);
                string kommentar = type + (paakrevd.Contains(k) ? ", " + Sprak.T("påkrevd") : "") + (string.IsNullOrEmpty(navn) ? "" : " – " + navn);
                sb.AppendLine(string.Format("    NULL AS [{0}]{1}   -- {2}", k.Navn, i < alle.Count - 1 ? "," : " ", kommentar));
            }
            sb.Append("FROM " + FilTabell);
            return sb.ToString();
        }

        /// <summary>Utlesing fra en kildetabell med alle kolonnene listet, så det er lett å fjerne eller gi dem nye navn.</summary>
        public static string UtlesingMal(string kildeTabell, IEnumerable<string> kolonner)
        {
            var k = kolonner.ToList();
            if (k.Count == 0) return "SELECT * FROM " + Sitér(kildeTabell);
            var sb = new StringBuilder("SELECT\n");
            for (int i = 0; i < k.Count; i++) sb.Append("    ").Append(Sitér(k[i])).Append(i < k.Count - 1 ? ",\n" : "\n");
            sb.Append("FROM ").Append(Sitér(kildeTabell));
            return sb.ToString();
        }
    }

    public partial class Motor
    {
        // ------------------------------------------------------------------ Fri Data Import: oppslag til vinduet

        /// <summary>Alle brukertabeller i Visma Business-databasen, eller i en annen database på samme server, sortert.
        /// Skjema dbo vises uten skjemanavn.</summary>
        public List<string> ListTabeller(string database = null)
        {
            var liste = new List<string>();
            using (var c = string.IsNullOrEmpty(database) ? Vb() : ApneDatabase(database))
            using (var cmd = new SqlCommand("SELECT CASE WHEN SCHEMA_NAME(schema_id) = 'dbo' THEN name ELSE SCHEMA_NAME(schema_id) + '.' + name END AS n FROM sys.tables WHERE is_ms_shipped = 0 " +
                                            "UNION SELECT CASE WHEN SCHEMA_NAME(schema_id) = 'dbo' THEN name ELSE SCHEMA_NAME(schema_id) + '.' + name END FROM sys.views WHERE is_ms_shipped = 0 AND @visninger = 1 ORDER BY n", c))
            {
                cmd.Parameters.AddWithValue("@visninger", string.IsNullOrEmpty(database) ? 0 : 1);
                using (var rd = cmd.ExecuteReader())
                    while (rd.Read()) liste.Add(rd.GetString(0));
            }
            return liste;
        }

        /// <summary>Databasene på samme SQL Server som innloggingen har tilgang til, utenom systemdatabasene.</summary>
        public List<string> ListDatabaser()
        {
            var liste = new List<string>();
            using (var c = Vb())
            using (var cmd = new SqlCommand("SELECT name FROM sys.databases WHERE database_id > 4 AND state = 0 AND HAS_DBACCESS(name) = 1 ORDER BY name", c))
            using (var rd = cmd.ExecuteReader())
                while (rd.Read()) liste.Add(rd.GetString(0));
            return liste;
        }

        /// <summary>Kolonnene i en tabell eller visning i en database på samme server, i rekkefølge.</summary>
        public List<string> KildeKolonner(string database, string tabell)
        {
            var liste = new List<string>();
            using (var c = ApneDatabase(database))
            using (var cmd = new SqlCommand("SELECT name FROM sys.columns WHERE object_id = OBJECT_ID(@t) ORDER BY column_id", c))
            {
                cmd.Parameters.AddWithValue("@t", DataImportSkript.Sitér(tabell));
                using (var rd = cmd.ExecuteReader())
                    while (rd.Read()) liste.Add(rd.GetString(0));
            }
            return liste;
        }

        /// <summary>Feltene i en tabell i Visma Business og omtrentlig antall rader (fra sys.partitions, går fort også for store tabeller).</summary>
        public List<MaalKolonne> TabellKolonner(string tabell, out long rader)
        {
            using (var c = Vb())
            {
                var skjema = LesSkjema(c, null, tabell);
                using (var cmd = new SqlCommand("SELECT ISNULL(SUM(rows), 0) FROM sys.partitions WHERE object_id = OBJECT_ID(@t) AND index_id IN (0, 1)", c))
                {
                    cmd.Parameters.AddWithValue("@t", Sitér(tabell));
                    rader = Convert.ToInt64(cmd.ExecuteScalar());
                }
                return skjema.Values.ToList();
            }
        }

        private SqlConnection ApneDatabase(string database)
        {
            var c = new SqlConnection(inn.DatabaseTilkobling(database));
            c.Open();
            return c;
        }

        // ------------------------------------------------------------------ Fri Data Import: kjøring

        private void SjekkValg(DataImportValg v)
        {
            if (v == null || string.IsNullOrWhiteSpace(v.Tabell)) throw new InvalidOperationException(Sprak.T("Velg tabellen i Visma Business som dataene skal importeres til."));
            // Fra 1.80: med Fra system «M3 (fil)» kan datakilden bare være en fil
            if (inn.KunFil && !v.FraFil) throw new InvalidOperationException(Sprak.T("Fra system er M3 (fil): datakilden i Fri Data Import må være en fil."));
            if (v.FraFil && string.IsNullOrWhiteSpace(v.Fil)) throw new InvalidOperationException(Sprak.T("Velg filen som er datakilde."));
            if (!v.FraFil && string.IsNullOrWhiteSpace(v.Database)) throw new InvalidOperationException(Sprak.T("Velg databasen som er datakilde."));
            if (!v.FraFil && DataImportSkript.Utlesing(v).Length == 0) throw new InvalidOperationException(Sprak.T("Velg en tabell i kildedatabasen, eller skriv utlesingsskriptet."));
        }

        private string ByttDataImport(string sql, DataImportValg v)
        {
            return ByttTokens(DataImportSkript.ByttTokens(sql, v.FraFil ? null : v.Database, inn.VbDatabase));
        }

        private string KildeTekst(DataImportValg v)
        {
            return v.FraFil ? T("filen {0}", Path.GetFileName(v.Fil)) : T("databasen {0}", v.Database);
        }

        /// <summary>Åpner datakilden: filen, eller utlesingen i kildedatabasen. Kildedata holder tilkoblingen til kildedatabasen.</summary>
        private Kildedata ApneDatakilde(DataImportValg v, int topp)
        {
            var k = new Kildedata { FraFil = v.FraFil, Navn = KildeTekst(v) };
            try
            {
                if (v.FraFil)
                {
                    var fl = FilKilde.Apne(v.Fil, topp);
                    k.Leser = fl;
                    if (fl.HoppetOver > 0) Logg.Info("  " + T("{0}: overskriftene står i rad {1}. Radene over er informasjon og importeres ikke.", Path.GetFileName(v.Fil), fl.OverskriftRad));
                    MeldUtenOverskrift(fl, Path.GetFileName(v.Fil));
                    return k;
                }
                k.Tilkobling = ApneDatabase(v.Database);
                k.Kommando = new SqlCommand(ByttDataImport(DataImportSkript.Utlesing(v), v), k.Tilkobling) { CommandTimeout = inn.KommandoTimeoutSek };
                LeggTilParametre(k.Kommando);
                k.Leser = k.Kommando.ExecuteReader();
                return k;
            }
            catch
            {
                k.Dispose();
                throw;
            }
        }

        /// <summary>Legger datakilden i den midlertidige tabellen #Kilde på tilkoblingen. Fra fil blir alle kolonner NVARCHAR(MAX);
        /// fra en database beholdes typene fra utlesingen. Gir antall rader.</summary>
        private long LastTilKilde(SqlConnection c, SqlTransaction tx, DataImportValg v, CancellationToken ct)
        {
            using (var kilde = ApneDatakilde(v, 0))
            {
                var rd = kilde.Leser;
                var skjema = v.FraFil ? null : rd.GetSchemaTable();
                var sb = new StringBuilder("CREATE TABLE " + DataImportSkript.FilTabell + " (");
                var navn = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
                for (int i = 0; i < rd.FieldCount; i++)
                {
                    string n = rd.GetName(i);
                    if (string.IsNullOrEmpty(n)) throw new InvalidOperationException(T("Kolonne {0} i utlesingen har ikke navn. Gi den et navn med AS.", i + 1));
                    if (!navn.Add(n)) throw new InvalidOperationException(T("Disse kolonnene står mer enn én gang i resultatet: {0}", n));
                    string type = "NVARCHAR(MAX)";
                    if (skjema != null)
                    {
                        var r = skjema.Rows[i];
                        int p = r.Table.Columns.Contains("NumericPrecision") && r["NumericPrecision"] != DBNull.Value ? Convert.ToInt32(r["NumericPrecision"]) : 0;
                        int s = r.Table.Columns.Contains("NumericScale") && r["NumericScale"] != DBNull.Value ? Convert.ToInt32(r["NumericScale"]) : -1;
                        type = DataImportSkript.SqlType(rd.GetFieldType(i), p, s);
                    }
                    sb.Append(i > 0 ? ", " : "").Append(DataImportSkript.Sitér(n)).Append(' ').Append(type).Append(" NULL");
                }
                sb.Append(")");
                using (var cmd = new SqlCommand(sb.ToString(), c, tx)) cmd.ExecuteNonQuery();
                long antall = 0;
                using (var b = new SqlBulkCopy(c, SqlBulkCopyOptions.TableLock, tx))
                {
                    b.DestinationTableName = DataImportSkript.FilTabell;
                    b.BulkCopyTimeout = inn.KommandoTimeoutSek;
                    b.BatchSize = 10000;
                    b.NotifyAfter = 10000;
                    b.SqlRowsCopied += (s, e) => { antall = e.RowsCopied; if (ct.IsCancellationRequested) e.Abort = true; };
                    for (int i = 0; i < rd.FieldCount; i++) b.ColumnMappings.Add(i, i);
                    try { b.WriteToServer(rd); }
                    catch (OperationAbortedException) { throw new OperationCanceledException(ct); }
                }
                var fl = rd as FilLeser;
                if (fl != null) antall = fl.Antall;
                else using (var cmd = new SqlCommand("SELECT COUNT_BIG(*) FROM " + DataImportSkript.FilTabell, c, tx)) antall = Convert.ToInt64(cmd.ExecuteScalar());
                Logg.Info("  " + T("{0:N0} rader fra {1} er lagt i {2}", antall, KildeTekst(v), DataImportSkript.FilTabell));
                return antall;
            }
        }

        /// <summary>Åpner radene som skal skrives: datakilden direkte når importskriptet er tomt, ellers resultatet av importskriptet
        /// over #Kilde på en egen tilkobling til Visma Business. Den tilkoblingen leser med READ UNCOMMITTED, så spørringen ikke venter
        /// på radene importen selv skriver.</summary>
        private Kildedata ApneDataImportRader(DataImportValg v, int topp, CancellationToken ct)
        {
            if (DataImportSkript.ErTomt(v.Skript)) return ApneDatakilde(v, topp);
            var k = new Kildedata { FraFil = v.FraFil, Navn = KildeTekst(v) };
            try
            {
                k.Tilkobling = Vb();
                using (var c = new SqlCommand("SET TRANSACTION ISOLATION LEVEL READ UNCOMMITTED", k.Tilkobling)) c.ExecuteNonQuery();
                LastTilKilde(k.Tilkobling, null, v, ct);
                k.Kommando = new SqlCommand(ByttDataImport(v.Skript, v), k.Tilkobling) { CommandTimeout = inn.KommandoTimeoutSek };
                LeggTilParametre(k.Kommando);
                k.Leser = k.Kommando.ExecuteReader();
                return k;
            }
            catch
            {
                k.Dispose();
                throw;
            }
        }

        /// <summary>Navnelister i meldinger: de første 10, og «og N til» for resten (fra 1.56; før stod alle, opptil flere hundre).</summary>
        public static string Kort(List<string> navn)
        {
            if (navn.Count <= 10) return string.Join(", ", navn);
            return string.Join(", ", navn.Take(10)) + " " + T("og {0} til", navn.Count - 10);
        }

        /// <summary>Tabellen i Visma Business som har flest av kolonnene (navn, antall treff), eller null. Brukes i feilmeldingen
        /// når kolonnene ikke passer til tabellen som er valgt (fra 1.56).</summary>
        public Tuple<string, int> BesteTabell(List<string> kolonner)
        {
            var navn = kolonner.Where(k => !string.IsNullOrEmpty(k)).Distinct(StringComparer.OrdinalIgnoreCase).Take(2000).ToList();
            if (navn.Count == 0) return null;
            try
            {
                using (var c = Vb())
                using (var cmd = new SqlCommand("", c))
                {
                    var p = new List<string>();
                    for (int i = 0; i < navn.Count; i++) { p.Add("@k" + i); cmd.Parameters.AddWithValue("@k" + i, navn[i]); }
                    cmd.CommandText = "SELECT TOP 1 CASE WHEN SCHEMA_NAME(t.schema_id) = 'dbo' THEN t.name ELSE SCHEMA_NAME(t.schema_id) + '.' + t.name END, COUNT(*) " +
                                      "FROM sys.columns c JOIN sys.tables t ON t.object_id = c.object_id WHERE t.is_ms_shipped = 0 AND c.name IN (" + string.Join(",", p) + ") " +
                                      "GROUP BY t.schema_id, t.name ORDER BY COUNT(*) DESC, t.name";
                    using (var rd = cmd.ExecuteReader())
                        if (rd.Read()) return Tuple.Create(rd.GetString(0), rd.GetInt32(1));
                }
            }
            catch (Exception) { }
            return null;
        }

        /// <summary>Kolonnene i resultatet koblet til feltene i tabellen. kol[i] er null for kolonner som hoppes over.
        /// Med hoppOver (tomt importskript, fra 1.56) hoppes kolonner som ikke finnes eller ikke kan skrives, over, og de står i hoppetOver.
        /// Ellers gir de feil. Passer kolonnene bedre til en annen tabell, sier meldingen hvilken.</summary>
        private MaalKolonne[] KobleKolonner(IDataRecord rd, Dictionary<string, MaalKolonne> skjema, string tabell, bool hoppOver, out List<string> hoppetOver)
        {
            var kol = new MaalKolonne[rd.FieldCount];
            var ukjente = new List<string>();
            var lese = new List<string>();
            var sett = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            var doble = new List<string>();
            var alle = new List<string>();
            for (int i = 0; i < rd.FieldCount; i++)
            {
                string navn = rd.GetName(i);
                alle.Add(navn);
                MaalKolonne mk;
                if (string.IsNullOrEmpty(navn) || !skjema.TryGetValue(navn, out mk)) { ukjente.Add(string.IsNullOrEmpty(navn) ? T("(uten navn, kolonne {0})", i + 1) : navn); continue; }
                if (!mk.Skrivbar) { lese.Add(navn); continue; }
                if (!sett.Add(navn)) { doble.Add(navn); continue; }
                kol[i] = mk;
            }
            hoppetOver = new List<string>();
            int treff = kol.Count(k => k != null);
            Func<string> forslag = () =>
            {
                var beste = BesteTabell(alle);
                if (beste == null || string.Equals(beste.Item1, tabell, StringComparison.OrdinalIgnoreCase) || beste.Item2 <= treff) return "";
                return " " + T("Kolonnene passer best til tabellen {0} ({1} av {2} kolonner). Er det riktig tabell?", beste.Item1, beste.Item2, alle.Count);
            };
            if (doble.Count > 0)
                throw new InvalidOperationException(T("Disse kolonnene står mer enn én gang i resultatet: {0}", Kort(doble)));
            if (hoppOver)
            {
                if (treff == 0)
                    throw new InvalidOperationException(T("Ingen av kolonnene i datakilden finnes i {0}.", tabell) + forslag());
                hoppetOver.AddRange(ukjente);
                hoppetOver.AddRange(lese);
                return kol;
            }
            if (ukjente.Count > 0)
                throw new InvalidOperationException(T("Disse kolonnene finnes ikke i {0}: {1}. Kolonnenavnene i resultatet må hete som feltene i tabellen (bruk AS).", tabell, Kort(ukjente)) + forslag());
            if (lese.Count > 0)
                throw new InvalidOperationException(T("Disse feltene i {0} kan ikke skrives (identitet, beregnet eller tidsstempel): {1}", tabell, Kort(lese)));
            return kol;
        }

        /// <summary>Kjører Fri Data Import i én transaksjon i Visma Business. Prøvekjøring ruller tilbake til slutt.</summary>
        public StegResultat KjorDataImport(DataImportValg v, bool provekjoring, CancellationToken ct, Action<int> fremdrift)
        {
            SjekkValg(v);
            var res = new StegResultat { Provekjoring = provekjoring };
            var klokke = Stopwatch.StartNew();
            bool utvalg = DataImportSkript.ErTomt(v.Skript) || DataImportSkript.ErUtvalg(v.Skript);
            string navn = T("Fri Data Import til {0}", v.Tabell);
            Logg.Info(T("Starter «{0}» fra {1}", navn, KildeTekst(v)) + (provekjoring ? " (" + T("prøvekjøring") + ")" : ""));

            using (var vb = Vb())
            using (var feilfil = new FeilFil("dataimport_" + new string(v.Tabell.Where(char.IsLetterOrDigit).ToArray())))
            {
                var tx = vb.BeginTransaction();
                bool fullfort = false;
                try
                {
                    var skjema = LesSkjema(vb, tx, v.Tabell);
                    if (skjema.Count == 0) throw new InvalidOperationException(T("Tabellen {0} finnes ikke i Visma Business-databasen.", v.Tabell));

                    if (!utvalg)
                    {
                        // INSERT, UPDATE, MERGE …: kjøres som det er i Visma Business-databasen, i transaksjonen, med datakilden i #Kilde
                        LastTilKilde(vb, tx, v, ct);
                        using (var cmd = new SqlCommand(ByttDataImport(v.Skript, v), vb, tx) { CommandTimeout = inn.KommandoTimeoutSek })
                        {
                            LeggTilParametre(cmd);
                            int endret;
                            using (ct.Register(() => { try { cmd.Cancel(); } catch { } }))
                            {
                                try { endret = cmd.ExecuteNonQuery(); }
                                catch (SqlException) { ct.ThrowIfCancellationRequested(); throw; }
                            }
                            ct.ThrowIfCancellationRequested();
                            res.Lest = res.Skrevet = Math.Max(0, endret);
                            Logg.Info("  " + T("Skriptet er kjørt i Visma Business-databasen: {0:N0} rader endret", Math.Max(0, endret)));
                        }
                    }
                    else
                    {
                        var opsjoner = SqlBulkCopyOptions.CheckConstraints | (inn.KjorTriggere ? SqlBulkCopyOptions.FireTriggers : SqlBulkCopyOptions.Default);
                        using (var kilde = ApneDataImportRader(v, 0, ct))
                        using (var bulk = new SqlBulkCopy(vb, opsjoner, tx))
                        {
                            var rd = kilde.Leser;
                            List<string> hoppetOver;
                            var kol = KobleKolonner(rd, skjema, v.Tabell, DataImportSkript.ErTomt(v.Skript), out hoppetOver);
                            if (hoppetOver.Count > 0)
                                Logg.Advarsel("  " + T("{0} kolonner i datakilden finnes ikke i {1} (eller kan ikke skrives) og er hoppet over: {2}", hoppetOver.Count, v.Tabell, Kort(hoppetOver)));
                            var mappet = new HashSet<string>(kol.Where(k => k != null).Select(k => k.Navn), StringComparer.OrdinalIgnoreCase);
                            var skriv = skjema.Values.Where(k => k.Skrivbar && (mappet.Contains(k.Navn) || (!k.Nullbar && !k.HarStandard))).ToList();
                            var standard = skriv.Where(k => !mappet.Contains(k.Navn)).Select(k => k.Navn).ToList();
                            if (standard.Count > 0)
                                Logg.Info("  " + T("Påkrevde felt som ikke er med, får 0, tom tekst eller 1900-01-01: {0}", Kort(standard)));

                            var batch = new DataTable();
                            foreach (var k in skriv) batch.Columns.Add(k.Navn, k.NetType);
                            bulk.DestinationTableName = Sitér(v.Tabell);
                            bulk.BulkCopyTimeout = inn.KommandoTimeoutSek;
                            foreach (DataColumn dc in batch.Columns) bulk.ColumnMappings.Add(dc.ColumnName, dc.ColumnName);

                            var kuttetKolonner = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
                            var verdier = new Dictionary<string, object>(StringComparer.OrdinalIgnoreCase);
                            while (rd.Read())
                            {
                                ct.ThrowIfCancellationRequested();
                                res.Lest++;
                                verdier.Clear();
                                string felt = "";
                                try
                                {
                                    for (int i = 0; i < kol.Length; i++)
                                    {
                                        if (kol[i] == null) continue;
                                        felt = kol[i].Navn;
                                        bool kuttet;
                                        verdier[kol[i].Navn] = TilMaal(rd.GetValue(i), kol[i], out kuttet);
                                        if (kuttet && kuttetKolonner.Add(kol[i].Navn))
                                            Logg.Advarsel("  " + T("Tekst kuttet til {0} tegn i {1} (første gang: rad {2})", kol[i].Lengde, kol[i].Navn, res.Lest));
                                    }
                                    felt = "";
                                    var rad = batch.NewRow();
                                    foreach (var k in skriv)
                                    {
                                        object o;
                                        rad[k.Navn] = verdier.TryGetValue(k.Navn, out o) ? o : Standard(k);
                                    }
                                    batch.Rows.Add(rad);
                                }
                                catch (Exception ex)
                                {
                                    res.Feil++;
                                    string nokkel = rd.FieldCount > 0 ? rd.GetName(0) + "=" + Convert.ToString(rd.GetValue(0), CultureInfo.InvariantCulture) : "";
                                    feilfil.Skriv(res.Lest, nokkel, ex.Message, felt, rd);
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
                            if (batch.Rows.Count > 0)
                            {
                                bulk.WriteToServer(batch);
                                res.Skrevet += batch.Rows.Count;
                            }
                            if (kilde.Kommando != null) kilde.Kommando.Cancel();
                        }
                    }

                    if (provekjoring) tx.Rollback(); else tx.Commit();
                    fullfort = true;
                }
                finally
                {
                    if (!fullfort)
                    {
                        try { tx.Rollback(); } catch { }
                        Logg.Feil("  " + T("«{0}» ble rullet tilbake. Ingenting er lagret.", navn));
                    }
                }
                res.Tid = klokke.Elapsed;
                if (feilfil.Antall > 0) { res.FeilFil = feilfil.Sti; Logg.Advarsel("  " + T("Rader med feil: {0}", feilfil.Sti)); }
            }
            if (fremdrift != null) fremdrift(res.Lest);
            (res.Feil > 0 ? (Action<string>)Logg.Advarsel : Logg.Ok)(string.Format("«{0}»: {1}", navn, res));
            return res;
        }

        /// <summary>De første radene importskriptet gir, med kolonnen _Feil for verdier som ikke passer i tabellen. Ingenting skrives.
        /// merknad forteller hvilke påkrevde felt som får standardverdi.</summary>
        public DataTable ForhandsvisDataImport(DataImportValg v, int antall, CancellationToken ct, out string merknad)
        {
            SjekkValg(v);
            merknad = "";
            if (!DataImportSkript.ErTomt(v.Skript) && !DataImportSkript.ErUtvalg(v.Skript))
                throw new InvalidOperationException(T("Forhåndsvisning virker bare for skript som starter med SELECT eller WITH. Bruk prøvekjøring for andre skript."));
            Dictionary<string, MaalKolonne> skjema;
            using (var c = Vb()) skjema = LesSkjema(c, null, v.Tabell);
            if (skjema.Count == 0) throw new InvalidOperationException(T("Tabellen {0} finnes ikke i Visma Business-databasen.", v.Tabell));

            var dt = new DataTable();
            using (var kilde = ApneDataImportRader(v, antall, ct))
            {
                var rd = kilde.Leser;
                List<string> hoppetOver;
                var kol = KobleKolonner(rd, skjema, v.Tabell, DataImportSkript.ErTomt(v.Skript), out hoppetOver);
                var mappet = new HashSet<string>(kol.Where(k => k != null).Select(k => k.Navn), StringComparer.OrdinalIgnoreCase);
                var standard = skjema.Values.Where(k => k.Skrivbar && !mappet.Contains(k.Navn) && !k.Nullbar && !k.HarStandard).Select(k => k.Navn).ToList();
                if (standard.Count > 0) merknad = T("Påkrevde felt som ikke er med, får 0, tom tekst eller 1900-01-01: {0}", Kort(standard));
                if (hoppetOver.Count > 0) merknad = (merknad + " " + T("{0} kolonner i datakilden finnes ikke i {1} (eller kan ikke skrives) og er hoppet over: {2}", hoppetOver.Count, v.Tabell, Kort(hoppetOver))).Trim();
                foreach (var k in kol) if (k != null) dt.Columns.Add(k.Navn, typeof(string));
                dt.Columns.Add("_Feil", typeof(string));
                while (dt.Rows.Count < antall && rd.Read())
                {
                    ct.ThrowIfCancellationRequested();
                    var rad = dt.NewRow();
                    var feil = new List<string>();
                    for (int i = 0; i < kol.Length; i++)
                    {
                        if (kol[i] == null) continue;
                        try
                        {
                            bool kuttet;
                            object o = TilMaal(rd.GetValue(i), kol[i], out kuttet);
                            rad[kol[i].Navn] = o == null || o == DBNull.Value ? "" : Transformasjoner.Tekst(o);
                            if (kuttet) feil.Add(T("{0}: kuttet til {1} tegn", kol[i].Navn, kol[i].Lengde));
                        }
                        catch (Exception ex) { rad[kol[i].Navn] = Convert.ToString(rd.GetValue(i), CultureInfo.InvariantCulture); feil.Add(kol[i].Navn + ": " + ex.Message); }
                    }
                    rad["_Feil"] = string.Join("; ", feil);
                    dt.Rows.Add(rad);
                }
                if (kilde.Kommando != null) kilde.Kommando.Cancel();
            }
            return dt;
        }
    }

    // ========================================================================================= vinduet

    /// <summary>
    /// Vinduet Fri Data Import: tabellen i Visma Business øverst (nedtrekksliste med alle tabellene, lest hver gang vinduet åpnes),
    /// importskriptet i midten og datakilden nederst: en fil, eller en database på samme server. Med database vises også en
    /// nedtrekksliste med tabellene i kildedatabasen og et eget skriptfelt for utlesingen. Kjøringen skjer i hovedvinduet
    /// (aktivitetsvinduet og Stopp), via <see cref="Kjor"/> og <see cref="Forhandsvis"/>. Vinduet er ikke modalt.
    /// </summary>
    public class DataImportVindu : Form
    {
        private static string T(string tekst, params object[] a) { return Sprak.T(tekst, a); }

        private readonly ToolTip tips = new ToolTip { AutoPopDelay = 30000, ShowAlways = true };
        private readonly TableLayoutPanel rot;
        private readonly ComboBox cbTabell, cbDatabase, cbKildeTabell;
        private readonly TextBox tbSkript, tbFil, tbUtlesing;
        private readonly RadioButton rbFil, rbDatabase;
        /// <summary>Fra 1.80: Fra system er «M3 (fil)». Da finnes bare fil som datakilde; valget Database (SQL) er skjult.</summary>
        private readonly bool kunFil;
        private readonly NxtAvkrysning cbProve;
        private readonly Label lblInfo, lblKildeTabell;
        private readonly NxtPanel skriptPanel, utlesingPanel;
        private readonly Button btnMal, btnVelgFil, btnForhandsvis, btnKjor, btnLukk;
        private readonly List<string> tabeller;
        private string lastetDatabase;

        /// <summary>Kjører importen (valg, prøvekjøring). Settes av hovedvinduet.</summary>
        public Func<DataImportValg, bool, Task> Kjor;
        /// <summary>Forhåndsviser de første radene. Settes av hovedvinduet.</summary>
        public Func<DataImportValg, Task> Forhandsvis;
        /// <summary>Feltene og antall rader i en tabell i Visma Business (informasjonslinjen og malen). null = ikke tilgjengelig.</summary>
        public Func<string, Tuple<List<MaalKolonne>, long>> HentTabell;
        /// <summary>Tabellene (og visningene) i en kildedatabase. null = ikke tilgjengelig.</summary>
        public Func<string, List<string>> HentKildeTabeller;
        /// <summary>Kolonnene i en tabell i kildedatabasen (database, tabell). null = ikke tilgjengelig.</summary>
        public Func<string, string, List<string>> HentKildeKolonner;

        private readonly DataImportValg start;

        /// <summary>
        /// Oppsettet (fra 1.52): to kolonner. Venstre er Visma Business-siden: tabellen øverst og importskriptet under.
        /// Høyre er kildesiden: datakilden øverst og utlesingsskriptet under (bare med database). Med fil går importskriptet over hele bredden.
        /// Nedtrekkslistene står uten NxtFelt-ramme (som språkvalget i hovedvinduet): rammen er lavere enn en ComboBox kan bli,
        /// og den flyttet fokus ved klikk, så listen lukket seg med en gang.
        /// </summary>
        public DataImportVindu(DataImportValg valg, List<string> tabeller, List<string> databaser, bool prove, bool kunFil = false)
        {
            this.kunFil = kunFil;
            this.tabeller = tabeller ?? new List<string>();
            start = (valg ?? new DataImportValg()).Kopi();
            Text = T("Fri Data Import");
            Font = Tema.Skrift(9f);
            BackColor = Tema.DialogBakgrunn;
            Size = new Size(1200, 780);
            MinimumSize = new Size(900, 600);
            StartPosition = FormStartPosition.CenterParent;
            ShowInTaskbar = false;
            try { Icon = Icon.ExtractAssociatedIcon(Application.ExecutablePath); } catch (Exception) { }

            rot = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 3, Padding = new Padding(12, 10, 12, 8), BackColor = Tema.DialogBakgrunn };
            rot.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50f));
            rot.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50f));
            rot.RowStyles.Add(new RowStyle(SizeType.Absolute, 182f));
            rot.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));
            rot.RowStyles.Add(new RowStyle(SizeType.Absolute, 48f));

            // ---- Øverst til venstre: tabellen i Visma Business
            var tabellPanel = new NxtPanel { Name = "tabellPanel", Tittel = T("Tabell i Visma Business"), Dock = DockStyle.Fill, Padding = new Padding(12, 36, 12, 6), Margin = new Padding(0, 0, 6, 8) };
            var tt = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 3, BackColor = Color.Transparent, Margin = new Padding(0) };
            tt.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f));
            tt.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            tt.RowStyles.Add(new RowStyle(SizeType.Absolute, 34f));
            tt.RowStyles.Add(new RowStyle(SizeType.Absolute, 26f));
            tt.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));
            cbTabell = NyTabellListe("cbTabell", this.tabeller);
            cbTabell.Anchor = AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Top;
            cbTabell.Margin = new Padding(0, 4, 10, 0);
            btnMal = new NxtKnapp(KnappStil.Vanlig) { Name = "btnMal", Text = T("Lag SELECT-mal"), AutoSize = true, Height = 28, Margin = new Padding(0, 2, 0, 0) };
            btnMal.Click += (s, e) => LagMal();
            lblInfo = new Label { Name = "lblInfo", AutoSize = false, AutoEllipsis = true, Dock = DockStyle.Fill, ForeColor = Tema.Dempet, TextAlign = ContentAlignment.MiddleLeft, Margin = new Padding(0) };
            var tabellHjelp = new Label { Dock = DockStyle.Fill, AutoEllipsis = true, ForeColor = Tema.Dempet, Margin = new Padding(0, 2, 0, 0), Text = T("{0} tabeller lest fra Visma Business-databasen nå. Skriv for å søke.", this.tabeller.Count) };
            tt.Controls.Add(cbTabell, 0, 0); tt.Controls.Add(btnMal, 1, 0);
            tt.Controls.Add(lblInfo, 0, 1); tt.SetColumnSpan(lblInfo, 2);
            tt.Controls.Add(tabellHjelp, 0, 2); tt.SetColumnSpan(tabellHjelp, 2);
            tabellPanel.Controls.Add(tt);
            cbTabell.SelectedIndexChanged += (s, e) => VisTabellInfo();
            cbTabell.Leave += (s, e) => VisTabellInfo();
            Tema.SettTips(tips, cbTabell, T("Tabellen i Visma Business som dataene skal skrives til. Listen leses fra databasen hver gang vinduet åpnes. Skriv for å søke, f.eks. Actor eller Prod."));
            tips.SetToolTip(btnMal, T("Lager en SELECT fra #Kilde med alle feltene i tabellen (påkrevde felt først, med type og navn i Visma Business). Erstatter teksten i importskriptet etter at du har bekreftet."));

            // ---- Øverst til høyre: datakilden
            var kildePanel = new NxtPanel { Name = "kildePanel", Tittel = T("Datakilde"), Dock = DockStyle.Fill, Padding = new Padding(12, 34, 12, 6), Margin = new Padding(6, 0, 0, 8) };
            var kt = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 3, RowCount = 3, BackColor = Color.Transparent, Margin = new Padding(0) };
            kt.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            kt.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f));
            kt.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            for (int r = 0; r < 3; r++) kt.RowStyles.Add(new RowStyle(SizeType.Absolute, 38f));
            rbFil = new RadioButton { Name = "rbFil", Text = T("Fil (CSV eller Excel)"), AutoSize = true, Margin = new Padding(0, 9, 10, 0), BackColor = Color.Transparent };
            rbDatabase = new RadioButton { Name = "rbDatabase", Text = T("Database på samme server (SQL)"), AutoSize = true, Margin = new Padding(0, 9, 10, 0), BackColor = Color.Transparent };
            tbFil = new TextBox { Name = "tbFil", Dock = DockStyle.Fill, Text = start.Fil ?? "" };
            var filFelt = new NxtFelt(tbFil) { Dock = DockStyle.Fill, Margin = new Padding(0, 4, 8, 4) };
            btnVelgFil = new NxtKnapp(KnappStil.Vanlig) { Name = "btnVelgFil", Text = T("Velg fil …"), AutoSize = true, Height = 28, Margin = new Padding(0, 4, 0, 0) };
            btnVelgFil.Click += (s, e) => VelgFil();
            cbDatabase = new ComboBox { Name = "cbDatabase", DropDownStyle = ComboBoxStyle.DropDownList, MaxDropDownItems = 20, Font = Tema.Skrift(9.5f), Anchor = AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Top, Margin = new Padding(0, 5, 0, 0) };
            foreach (var d in databaser ?? new List<string>()) cbDatabase.Items.Add(d);
            lblKildeTabell = new Label { Text = T("Tabell i kildedatabasen"), AutoSize = true, Margin = new Padding(18, 10, 10, 0) };
            cbKildeTabell = NyTabellListe("cbKildeTabell", new List<string>());
            cbKildeTabell.Anchor = AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Top;
            cbKildeTabell.Margin = new Padding(0, 5, 0, 0);
            kt.Controls.Add(rbFil, 0, 0); kt.Controls.Add(filFelt, 1, 0); kt.Controls.Add(btnVelgFil, 2, 0);
            kt.Controls.Add(rbDatabase, 0, 1); kt.Controls.Add(cbDatabase, 1, 1); kt.SetColumnSpan(cbDatabase, 2);
            kt.Controls.Add(lblKildeTabell, 0, 2); kt.Controls.Add(cbKildeTabell, 1, 2); kt.SetColumnSpan(cbKildeTabell, 2);
            kildePanel.Controls.Add(kt);
            rbFil.CheckedChanged += (s, e) => VisKilde();
            cbDatabase.SelectedIndexChanged += (s, e) => LastKildeTabeller();
            cbKildeTabell.SelectedIndexChanged += (s, e) => VelgKildeTabell();
            tips.SetToolTip(rbFil, T("Dataene hentes fra en CSV- eller Excel-fil (.csv, .txt, .xlsx, .xlsb). I importskriptet heter filen #Kilde, med overskriftene som kolonnenavn."));
            tips.SetToolTip(rbDatabase, T("Dataene leses ut fra en annen database på samme SQL Server, med samme pålogging: velg tabellen, eller skriv et eget utlesingsskript. Resultatet heter #Kilde i importskriptet."));
            Tema.SettTips(tips, tbFil, T("Filen som er datakilde. Første rad er overskrifter."));
            tips.SetToolTip(btnVelgFil, T("Velg filen som er datakilde."));
            Tema.SettTips(tips, cbDatabase, T("Databasen på samme SQL Server som dataene leses ut fra. Listen viser databasene innloggingen har tilgang til."));
            Tema.SettTips(tips, cbKildeTabell, T("Tabellene og visningene i kildedatabasen, lest når databasen velges. Velger du en tabell, fylles utlesingsskriptet ut med kolonnene."));

            // ---- Nederst til venstre: importskriptet
            skriptPanel = new NxtPanel { Name = "skriptPanel", Tittel = T("SQL-skript for importen"), Undertittel = T("Kan du ikke SQL-skript, spør Claude"), Dock = DockStyle.Fill, Padding = new Padding(12, 36, 12, 8), Margin = new Padding(0, 0, 6, 0) };
            tbSkript = NyttSkriptfelt("tbSkript", start.Skript);
            var skriptHjelp = new Label
            {
                Dock = DockStyle.Bottom, Height = 52, ForeColor = Tema.Dempet, Padding = new Padding(0, 6, 0, 0),
                Text = T("Datakilden (filen eller utlesingen fra databasen) heter #Kilde i skriptet. SELECT eller WITH: radene skrives til tabellen, og kolonnenavnene må hete som feltene (bruk AS). Tomt skript: #Kilde skrives rett inn. Andre skript (INSERT, UPDATE …) kjøres som de er i Visma Business-databasen.")
            };
            skriptPanel.Controls.Add(new NxtFelt(tbSkript) { Dock = DockStyle.Fill });
            skriptPanel.Controls.Add(skriptHjelp);
            Tema.SettTips(tips, tbSkript, T("Importskriptet leser fra #Kilde og skriver til tabellen. Alt kjøres i én transaksjon i Visma Business, og prøvekjøring ruller tilbake.\n@CONO, @DIVI og @FROMYEAR fylles inn fra Tilkobling og utvalg. {0} = Visma Business-databasen, {1} = kildedatabasen.", "{VB}", "{KILDE}"));

            // ---- Nederst til høyre: utlesingen fra kildedatabasen (bare med database)
            utlesingPanel = new NxtPanel { Name = "utlesingPanel", Tittel = T("Utlesing fra kildedatabasen (SELECT)"), Undertittel = T("Kan du ikke SQL-skript, spør Claude"), Dock = DockStyle.Fill, Padding = new Padding(12, 36, 12, 8), Margin = new Padding(6, 0, 0, 0) };
            tbUtlesing = NyttSkriptfelt("tbUtlesing", start.Utlesing);
            var utlesingHjelp = new Label { Dock = DockStyle.Bottom, Height = 52, ForeColor = Tema.Dempet, Padding = new Padding(0, 6, 0, 0), Text = T("Kjøres i kildedatabasen. Resultatet heter #Kilde i importskriptet. Tomt skript leser hele tabellen som er valgt under Datakilde.") };
            utlesingPanel.Controls.Add(new NxtFelt(tbUtlesing) { Dock = DockStyle.Fill });
            utlesingPanel.Controls.Add(utlesingHjelp);
            Tema.SettTips(tips, tbUtlesing, T("SELECT-skriptet som leser dataene ut av kildedatabasen. Det kjøres i den databasen, og resultatet heter #Kilde i importskriptet. Tomt = hele tabellen som er valgt over."));

            // ---- Knapper
            var bunn = new FlowLayoutPanel { Name = "dataBunn", Dock = DockStyle.Fill, FlowDirection = FlowDirection.LeftToRight, WrapContents = false, Padding = new Padding(0, 8, 0, 0), BackColor = Tema.DialogBakgrunn };
            cbProve = new NxtAvkrysning { Name = "cbProveData", Checked = prove, AutoSize = true, Margin = new Padding(0, 7, 20, 0), Font = Tema.Halvfet(9f) };
            cbProve.CheckedChanged += (s, e) => VisProve();
            btnForhandsvis = new NxtKnapp(KnappStil.Vanlig) { Name = "btnForhandsvisData", Text = T("Forhåndsvis"), Width = 120, Height = 32, Margin = new Padding(0, 0, 8, 0) };
            btnKjor = new NxtKnapp(KnappStil.Hoved) { Name = "btnKjorData", Text = T("Kjør import"), Width = 140, Height = 32, Font = Tema.Halvfet(9.5f), Margin = new Padding(0, 0, 8, 0) };
            btnLukk = new NxtKnapp(KnappStil.Vanlig) { Name = "btnLukkData", Text = T("Lukk"), Width = 90, Height = 32, Margin = new Padding(0) };
            btnForhandsvis.Click += async (s, e) => { if (Forhandsvis != null) await Utfor(() => Forhandsvis(Valg)); };
            btnKjor.Click += async (s, e) => { if (Kjor != null) await Utfor(() => Kjor(Valg, cbProve.Checked)); };
            btnLukk.Click += (s, e) => Close();
            bunn.Controls.Add(cbProve); bunn.Controls.Add(btnForhandsvis); bunn.Controls.Add(btnKjor); bunn.Controls.Add(btnLukk);
            tips.SetToolTip(cbProve, T("Avkrysset: importen kjøres helt, men alt rulles tilbake til slutt, så ingenting lagres. Uten kryss lagres dataene i Visma Business (ta backup først)."));
            tips.SetToolTip(btnForhandsvis, T("Viser de første 200 radene importskriptet gir, med feil merket. Ingenting skrives. Virker når importskriptet er tomt eller starter med SELECT eller WITH."));
            tips.SetToolTip(btnKjor, T("Kjører importen til den valgte tabellen. Følg med i aktivitetsvinduet i hovedvinduet; Stopp der avbryter og ruller tilbake. Valgene huskes til neste gang."));
            tips.SetToolTip(btnLukk, T("Lukker vinduet. Valgene er lagret fra siste kjøring eller forhåndsvisning."));

            rot.Controls.Add(tabellPanel, 0, 0);
            rot.Controls.Add(kildePanel, 1, 0);
            rot.Controls.Add(skriptPanel, 0, 1);
            rot.Controls.Add(utlesingPanel, 1, 1);
            rot.Controls.Add(bunn, 0, 2); rot.SetColumnSpan(bunn, 2);
            Controls.Add(rot);
            CancelButton = btnLukk;

            // Forrige valg
            if (!string.IsNullOrEmpty(start.Tabell))
            {
                int i = this.tabeller.FindIndex(t => string.Equals(t, start.Tabell, StringComparison.OrdinalIgnoreCase));
                if (i >= 0) cbTabell.SelectedIndex = i; else cbTabell.Text = start.Tabell;
            }
            // Vinduet åpnes alltid med database (SQL) som datakilde (fra 1.53). Filen fra forrige gang står fortsatt i filfeltet.
            // Med Fra system «M3 (fil)» (fra 1.80) er fil eneste valg, og databasevalget skjules.
            if (kunFil)
            {
                rbFil.Checked = true;
                rbDatabase.Visible = cbDatabase.Visible = false;
                tips.SetToolTip(rbFil, T("Fra system er M3 (fil), så datakilden er alltid en fil (CSV eller Excel). I importskriptet heter filen #Kilde, med overskriftene som kolonnenavn."));
            }
            else rbDatabase.Checked = true;
            VisKilde();
            VisProve();
            Tema.TipsForDeaktiverte(this, tips);
        }

        protected override void OnShown(EventArgs e)
        {
            base.OnShown(e);
            VisTabellInfo();
            // Kildedatabasen fra forrige gang velges først når vinduet vises, så tabellene leses med HentKildeTabeller (satt etter konstruktøren)
            int di = cbDatabase.Items.Cast<string>().ToList().FindIndex(d => string.Equals(d, start.Database, StringComparison.OrdinalIgnoreCase));
            if (di >= 0) cbDatabase.SelectedIndex = di;
            if (!string.IsNullOrEmpty(start.KildeTabell))
            {
                int ti = cbKildeTabell.Items.Cast<string>().ToList().FindIndex(t => string.Equals(t, start.KildeTabell, StringComparison.OrdinalIgnoreCase));
                bool forrige = fyllerUt; fyllerUt = true;
                if (ti >= 0) cbKildeTabell.SelectedIndex = ti; else cbKildeTabell.Text = start.KildeTabell;
                fyllerUt = forrige;
            }
        }

        private static ComboBox NyTabellListe(string navn, List<string> liste)
        {
            var cb = new ComboBox { Name = navn, DropDownStyle = ComboBoxStyle.DropDown, AutoCompleteMode = AutoCompleteMode.SuggestAppend, AutoCompleteSource = AutoCompleteSource.ListItems, MaxDropDownItems = 20, Font = Tema.Skrift(9.5f) };
            cb.Items.AddRange(liste.Cast<object>().ToArray());
            return cb;
        }

        private static TextBox NyttSkriptfelt(string navn, string tekst)
        {
            return new TextBox
            {
                Name = navn, Multiline = true, ScrollBars = ScrollBars.Both, WordWrap = false, AcceptsTab = true, AcceptsReturn = true,
                Font = new Font("Consolas", 10f), Dock = DockStyle.Fill, BorderStyle = BorderStyle.None,
                Text = (tekst ?? "").Replace("\r\n", "\n").Replace("\n", "\r\n")
            };
        }

        /// <summary>Valgene slik de står i vinduet nå.</summary>
        public DataImportValg Valg
        {
            get
            {
                return new DataImportValg
                {
                    Tabell = (cbTabell.Text ?? "").Trim(),
                    Skript = tbSkript.Text ?? "",
                    FraFil = rbFil.Checked,
                    Fil = (tbFil.Text ?? "").Trim(),
                    Database = cbDatabase.SelectedItem as string ?? "",
                    KildeTabell = (cbKildeTabell.Text ?? "").Trim(),
                    Utlesing = tbUtlesing.Text ?? ""
                };
            }
        }

        /// <summary>Fil: filfeltet, og importskriptet over hele bredden. Database: databasen, tabellen i kildedatabasen og utlesingsskriptet til høyre.</summary>
        private void VisKilde()
        {
            bool db = rbDatabase.Checked;
            tbFil.Enabled = btnVelgFil.Enabled = !db;
            cbDatabase.Enabled = db;
            lblKildeTabell.Visible = cbKildeTabell.Visible = db;
            utlesingPanel.Visible = db;
            rot.SetColumnSpan(skriptPanel, db ? 1 : 2);
            skriptPanel.Margin = new Padding(0, 0, db ? 6 : 0, 0);
        }

        private void VisProve()
        {
            cbProve.ForeColor = cbProve.Checked ? Tema.Tekst : Tema.Feil;
            cbProve.Text = cbProve.Checked ? T("Prøvekjøring – alt rulles tilbake etter kjøring") : T("SKARP KJØRING – data lagres i Visma Business");
        }

        /// <summary>Leser tabellene i den valgte kildedatabasen (hver gang databasen byttes).</summary>
        private void LastKildeTabeller()
        {
            string db = cbDatabase.SelectedItem as string ?? "";
            if (db == lastetDatabase) return;
            lastetDatabase = db;
            string valgt = (cbKildeTabell.Text ?? "").Trim();
            cbKildeTabell.Items.Clear();
            if (db.Length == 0 || HentKildeTabeller == null) return;
            try
            {
                Cursor = Cursors.WaitCursor;
                cbKildeTabell.Items.AddRange(HentKildeTabeller(db).Cast<object>().ToArray());
                int i = cbKildeTabell.Items.Cast<string>().ToList().FindIndex(t => string.Equals(t, valgt, StringComparison.OrdinalIgnoreCase));
                bool forrige = fyllerUt; fyllerUt = true;
                if (i >= 0) cbKildeTabell.SelectedIndex = i; else cbKildeTabell.Text = "";
                fyllerUt = forrige;
            }
            catch (Exception ex) { MessageBox.Show(this, ex.Message, Text, MessageBoxButtons.OK, MessageBoxIcon.Error); }
            finally { Cursor = Cursors.Default; }
        }

        private bool fyllerUt;

        /// <summary>Når en kildetabell velges: utlesingsskriptet fylles ut med kolonnene (spør først hvis det står noe der).</summary>
        private void VelgKildeTabell()
        {
            if (fyllerUt) return;
            string db = cbDatabase.SelectedItem as string ?? "", t = cbKildeTabell.SelectedItem as string ?? "";
            if (db.Length == 0 || t.Length == 0) return;
            if (tbUtlesing.Text.Trim().Length > 0 && MessageBox.Show(this, T("Erstatte utlesingsskriptet med en SELECT fra {0}?", t), Text, MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
            List<string> kolonner = new List<string>();
            try { if (HentKildeKolonner != null) kolonner = HentKildeKolonner(db, t); }
            catch (Exception ex) { MessageBox.Show(this, ex.Message, Text, MessageBoxButtons.OK, MessageBoxIcon.Error); }
            tbUtlesing.Text = DataImportSkript.UtlesingMal(t, kolonner).Replace("\n", "\r\n");
        }

        private string infoFor;
        private void VisTabellInfo()
        {
            string t = (cbTabell.Text ?? "").Trim();
            if (t == infoFor || HentTabell == null) return;
            infoFor = t;
            lblInfo.Text = "";
            if (t.Length == 0) return;
            if (!tabeller.Any(x => string.Equals(x, t, StringComparison.OrdinalIgnoreCase))) { lblInfo.Text = T("Finnes ikke i Visma Business-databasen"); lblInfo.ForeColor = Tema.Feil; return; }
            try
            {
                var info = HentTabell(t);
                int skrivbare = info.Item1.Count(k => k.Skrivbar), paakrevd = info.Item1.Count(k => k.Skrivbar && !k.Nullbar && !k.HarStandard);
                lblInfo.Text = T("{0:N0} felt, {1:N0} påkrevde · {2:N0} rader i tabellen nå", skrivbare, paakrevd, info.Item2);
                lblInfo.ForeColor = info.Item2 > 0 ? Tema.Advarsel : Tema.Dempet;
            }
            catch (Exception ex) { lblInfo.Text = ex.Message; lblInfo.ForeColor = Tema.Feil; }
        }

        private void LagMal()
        {
            string t = (cbTabell.Text ?? "").Trim();
            if (t.Length == 0 || HentTabell == null) { MessageBox.Show(this, T("Velg tabellen i Visma Business som dataene skal importeres til."), Text); return; }
            List<MaalKolonne> kolonner;
            try { kolonner = HentTabell(t).Item1; }
            catch (Exception ex) { MessageBox.Show(this, ex.Message, Text, MessageBoxButtons.OK, MessageBoxIcon.Error); return; }
            if (kolonner.Count == 0) { MessageBox.Show(this, T("Tabellen {0} finnes ikke i Visma Business-databasen.", t), Text); return; }
            if (tbSkript.Text.Trim().Length > 0 && MessageBox.Show(this, T("Erstatte skriptet med en mal for {0}?", t), Text, MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
            tbSkript.Text = DataImportSkript.Mal(t, kolonner).Replace("\r\n", "\n").Replace("\n", "\r\n");
        }

        private void VelgFil()
        {
            using (var d = new OpenFileDialog { Title = T("Velg fil for Fri Data Import"), Filter = FilKilde.Filter(), CheckFileExists = true })
            {
                // Fra 1.73 starter filvelgeren alltid i Kundefiler i prosjektet. Forrige fil foreslås når den ligger der.
                try
                {
                    string kundefiler = Program.KundefilMappe;
                    Directory.CreateDirectory(kundefiler);
                    d.InitialDirectory = kundefiler;
                    string forrige = (tbFil.Text ?? "").Trim();
                    if (forrige.Length > 0 && string.Equals(Path.GetFullPath(Path.GetDirectoryName(forrige) ?? "").TrimEnd('\\', '/'), Path.GetFullPath(kundefiler).TrimEnd('\\', '/'), StringComparison.OrdinalIgnoreCase))
                        d.FileName = Path.GetFileName(forrige);
                }
                catch (Exception) { }
                if (d.ShowDialog(this) == DialogResult.OK) { tbFil.Text = d.FileName; rbFil.Checked = true; }
            }
        }

        /// <summary>Feltene og knappene er av mens hovedvinduet kjører.</summary>
        private async Task Utfor(Func<Task> arbeid)
        {
            var alle = new Control[] { btnForhandsvis, btnKjor, btnMal, btnVelgFil, cbTabell, tbSkript, rbFil, rbDatabase, cbDatabase, cbKildeTabell, tbUtlesing, tbFil, cbProve };
            foreach (var b in alle) b.Enabled = false;
            Cursor = Cursors.AppStarting;
            try { await arbeid(); }
            finally
            {
                if (!IsDisposed)
                {
                    foreach (var b in alle) b.Enabled = true;
                    VisKilde();
                    Cursor = Cursors.Default;
                    infoFor = null;
                    VisTabellInfo();
                }
            }
        }
    }
}
