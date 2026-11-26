using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Text;
using System.Xml;

namespace Konverteringsfabrikken
{
    /// <summary>
    /// Leser kildedata fra fil i stedet for fra M3 med SQL. Støtter CSV (semikolon, komma eller tabulator, oppdages automatisk)
    /// og Excel (.xlsx/.xlsm og binær .xlsb, første ark). Første rad er overskrifter, og de må hete som M3-kolonnene i mappingen (OKCUNO, OKCUNM …).
    /// Alle verdier leses som tekst. Transformasjonene i mappingen gjør dem om til tall og datoer som ved SQL.
    ///
    /// Filen leses rad for rad (<see cref="Apne"/> gir en IDataReader), så minnebruken er den samme uansett filstørrelse.
    /// Excel leses direkte fra filen (zip + XML eller binære poster), uten Office, OLE DB eller NuGet. Bare de delte tekstene i Excel-filen holdes i minnet.
    /// Formatet avgjøres av innholdet, ikke bare filendelsen: en zip-fil leses som Excel (.xlsb hvis den har xl/workbook.bin), aldri som CSV.
    /// </summary>
    public static class FilKilde
    {
        /// <summary>Filteret i filvelgeren, på valgt språk.</summary>
        public static string Filter() { return Sprak.T("CSV eller Excel (*.csv;*.txt;*.xlsx;*.xlsb)|*.csv;*.txt;*.xlsx;*.xlsm;*.xlsb|CSV (*.csv;*.txt)|*.csv;*.txt|Excel (*.xlsx;*.xlsb)|*.xlsx;*.xlsm;*.xlsb|Alle filer (*.*)|*.*"); }

        /// <summary>Filtyper <see cref="Apne"/> skiller mellom.</summary>
        public enum Format { Csv, Xlsx, Xlsb, GammelExcel }

        /// <summary>Finner formatet fra de første bytene: zip (PK) er Excel, der xl/workbook.bin gir .xlsb; OLE-signaturen er gammel .xls
        /// eller en passordbeskyttet Excel-fil; alt annet er CSV.</summary>
        public static Format FinnFormat(string fil)
        {
            var hode = new byte[8];
            int n;
            using (var s = new FileStream(fil, FileMode.Open, FileAccess.Read, FileShare.ReadWrite)) n = s.Read(hode, 0, 8);
            if (n >= 8 && hode[0] == 0xD0 && hode[1] == 0xCF && hode[2] == 0x11 && hode[3] == 0xE0 && hode[4] == 0xA1 && hode[5] == 0xB1 && hode[6] == 0x1A && hode[7] == 0xE1)
                return Format.GammelExcel;
            if (n >= 4 && hode[0] == 'P' && hode[1] == 'K' && hode[2] == 3 && hode[3] == 4)
            {
                try
                {
                    using (var s = new FileStream(fil, FileMode.Open, FileAccess.Read, FileShare.ReadWrite))
                    using (var z = new ZipArchive(s, ZipArchiveMode.Read))
                        if (z.GetEntry("xl/workbook.bin") != null) return Format.Xlsb;
                }
                catch (InvalidDataException) { }
                return Format.Xlsx;
            }
            string ending = Path.GetExtension(fil).ToLowerInvariant();
            if (ending == ".xlsx" || ending == ".xlsm") return Format.Xlsx;
            if (ending == ".xlsb") return Format.Xlsb;
            if (ending == ".xls") return Format.GammelExcel;
            return Format.Csv;
        }

        /// <summary>Åpner filen for lesing rad for rad. maksRader = 0 leser alt, &gt; 0 bare så mange datarader, og -1 bare overskriftene.</summary>
        public static FilLeser Apne(string fil, int maksRader)
        {
            if (string.IsNullOrWhiteSpace(fil)) throw new InvalidOperationException(Sprak.T("Ingen fil er valgt."));
            if (!File.Exists(fil)) throw new FileNotFoundException(Sprak.T("Finner ikke filen {0}. Kryss av for SQL og fjern krysset igjen for å velge filen på nytt.", fil), fil);
            try
            {
                Format format = FinnFormat(fil);
                if (format == Format.GammelExcel)
                    throw new NotSupportedException(Sprak.T("{0} er en Excel-fil i det gamle formatet .xls, eller den er passordbeskyttet. Lagre den som .xlsx, .xlsb eller CSV uten passord.", Path.GetFileName(fil)));
                FilLeser l = format == Format.Xlsx ? (FilLeser)new ExcelLeser(fil)
                           : format == Format.Xlsb ? (FilLeser)new XlsbLeser(fil)
                           : new CsvLeser(fil);
                l.MaksRader = maksRader;
                return l;
            }
            catch (IOException ex)
            {
                if (ex is FileNotFoundException) throw;
                throw new IOException(Sprak.T("Kunne ikke lese {0}. Er den åpen i Excel? {1}", Path.GetFileName(fil), ex.Message), ex);
            }
        }

        /// <summary>Leser filen til en tabell med tekstkolonner. Brukes av testene; motoren bruker <see cref="Apne"/>.</summary>
        public static DataTable Les(string fil, int maksRader)
        {
            using (var l = Apne(fil, maksRader))
            {
                var dt = new DataTable(Path.GetFileNameWithoutExtension(fil));
                dt.Locale = CultureInfo.InvariantCulture;
                for (int i = 0; i < l.FieldCount; i++) dt.Columns.Add(l.GetName(i), typeof(string));
                var v = new object[l.FieldCount];
                while (l.Read()) { l.GetValues(v); dt.Rows.Add(v); }
                return dt;
            }
        }

        /// <summary>Skilletegnet er det av semikolon, tabulator og komma som forekommer flest ganger i overskriftsraden (utenfor anførselstegn).</summary>
        public static char FinnSkilletegn(string tekst)
        {
            int slutt = 0;
            bool iSitat = false;
            for (; slutt < tekst.Length; slutt++)
            {
                char c = tekst[slutt];
                if (c == '"') iSitat = !iSitat;
                else if (!iSitat && (c == '\n' || c == '\r')) break;
            }
            string linje = tekst.Substring(0, slutt);
            char[] kandidater = { ';', '\t', ',' };
            char best = ';';
            int flest = 0;
            foreach (char k in kandidater)
            {
                int n = 0; iSitat = false;
                foreach (char c in linje) { if (c == '"') iSitat = !iSitat; else if (!iSitat && c == k) n++; }
                if (n > flest) { flest = n; best = k; }
            }
            return best;
        }

        /// <summary>Kolonnebokstavene i en cellereferanse (B12 → 1).</summary>
        public static int KolonneIndeks(string referanse)
        {
            int n = 0;
            foreach (char c in referanse)
            {
                if (c >= 'A' && c <= 'Z') n = n * 26 + (c - 'A' + 1);
                else if (c >= 'a' && c <= 'z') n = n * 26 + (c - 'a' + 1);
                else break;
            }
            return n - 1;
        }

        /// <summary>Kolonnebokstavene for en kolonneindeks (0 → A, 19 → T, 27 → AB).</summary>
        public static string KolonneBokstav(int indeks)
        {
            string s = "";
            for (int n = indeks + 1; n > 0; n = (n - 1) / 26) s = (char)('A' + (n - 1) % 26) + s;
            return s;
        }

        /// <summary>Excel lagrer tall som binære flyttall (0,1 + 0,2 = 0.30000000000000004). Heltall beholdes som de er, andre rundes til 15 sifre.</summary>
        public static string Tall(string v)
        {
            if (string.IsNullOrEmpty(v)) return "";
            v = v.Trim();
            if (v.All(c => char.IsDigit(c) || c == '-')) return v;
            double d;
            if (!double.TryParse(v, NumberStyles.Float, CultureInfo.InvariantCulture, out d)) return v;
            decimal m;
            try { m = decimal.Parse(d.ToString("G15", CultureInfo.InvariantCulture), NumberStyles.Float, CultureInfo.InvariantCulture); }
            catch (OverflowException) { return d.ToString("R", CultureInfo.InvariantCulture); }
            string s = m.ToString(CultureInfo.InvariantCulture);
            if (s.IndexOf('.') >= 0) s = s.TrimEnd('0').TrimEnd('.');
            return s;
        }
    }

    // ==================================================================== felles leser

    /// <summary>
    /// IDataReader over en fil, én rad om gangen. Alle kolonner er tekst. Tomme rader hoppes over, korte rader fylles ut med tom tekst,
    /// og en rad med flere verdier enn overskriftsraden gir feil med radnummer.
    /// </summary>
    public abstract class FilLeser : IDataReader
    {
        protected readonly string Fil;
        /// <summary>Filnavnet uten mappe (for meldinger).</summary>
        public string FilNavn { get { return Path.GetFileName(Fil ?? ""); } }
        private string[] navn = new string[0];
        private Dictionary<string, int> indeks = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
        private string[] verdier;
        private readonly List<string> rad = new List<string>();
        private bool lukket;

        /// <summary>0 = alle rader, &gt; 0 = bare så mange datarader, -1 = bare overskriftene.</summary>
        public int MaksRader;
        /// <summary>Antall datarader lest så langt.</summary>
        public long Antall { get; private set; }
        /// <summary>Radnummeret i filen for raden som sist ble lest (for feilmeldinger).</summary>
        public long RadNr { get; protected set; }

        protected FilLeser(string fil) { Fil = fil; }

        /// <summary>Fra 1.87: true for Excel (.xlsx, .xlsb): verdier i kolonner uten overskrift leses ikke, i stedet for å gi feil. CSV gir fortsatt feil.</summary>
        protected virtual bool HoppOverUtenOverskrift { get { return false; } }
        private readonly SortedSet<int> utenOverskrift = new SortedSet<int>();
        /// <summary>Kolonnebokstavene (T, AB …) der en rad hadde verdi, men overskriftsraden er tom. Lest så langt.</summary>
        public List<string> KolonnerUtenOverskrift { get { return utenOverskrift.Select(FilKilde.KolonneBokstav).ToList(); } }
        /// <summary>Kalles første gang en kolonne uten overskrift har en verdi (kolonnebokstav, radnummer).</summary>
        public Action<string, long> UtenOverskrift;

        /// <summary>Leser neste rå rad i filen. false ved slutten av filen.</summary>
        protected abstract bool LesRad(List<string> rad);

        /// <summary>Rader som ble lest før overskriftene ble valgt, og som er data (radnummer og verdier).</summary>
        private readonly Queue<KeyValuePair<long, List<string>>> ventende = new Queue<KeyValuePair<long, List<string>>>();
        /// <summary>Antall rader over overskriftsraden som er hoppet over som informasjon (fra 1.71).</summary>
        public int HoppetOver { get; private set; }
        /// <summary>Radnummeret i filen for overskriftsraden.</summary>
        public long OverskriftRad { get; private set; }

        private static readonly System.Text.RegularExpressions.Regex M3Navn = new System.Text.RegularExpressions.Regex("^[A-Z][A-Z0-9_]{3,9}$");

        private static int AntallM3Navn(IList<string> rad) { return rad.Count(v => v != null && M3Navn.IsMatch(v.Trim().Trim('\uFEFF'))); }

        /// <summary>Ser raden ut som M3-kolonnenavn (OKCUNO, OKCUNM …)? Minst to celler, og over halvparten av de utfylte.</summary>
        public static bool ErM3Overskrift(IList<string> rad)
        {
            var fylt = rad.Where(v => !string.IsNullOrWhiteSpace(v)).Select(v => v.Trim().Trim('\uFEFF')).ToList();
            int treff = fylt.Count(v => M3Navn.IsMatch(v));
            return treff >= 2 && treff * 2 > fylt.Count;
        }

        /// <summary>Kalles av underklassen når filen er åpnet: leser overskriftene.
        /// Fra 1.71: første rad kan være informasjon (f.eks. en tittel eller norske feltnavn). Står det flere M3-kolonnenavn i en av de
        /// neste fem radene enn i første rad, brukes den raden som overskrifter, og radene over hoppes over. Ellers er første rad som ikke er tom, overskriftene.</summary>
        protected void LesOverskrifter()
        {
            var rader = new List<KeyValuePair<long, List<string>>>();
            while (rader.Count < 6)
            {
                var r = new List<string>();
                if (!LesRad(r)) break;
                if (r.Any(v => !string.IsNullOrWhiteSpace(v))) rader.Add(new KeyValuePair<long, List<string>>(RadNr, r));
            }
            if (rader.Count == 0) throw new InvalidDataException(Sprak.T("{0} er tom. Første rad skal være overskrifter med M3-kolonnenavnene.", Path.GetFileName(Fil)));
            // Overskriftsraden er raden med flest M3-kolonnenavn (fra 1.72). Første rad brukes, med mindre en senere rad har flere
            // M3-navn og selv er en overskriftsrad. Toms CRS610-fil har norske feltnavn i rad 1 (FELTNAVN, Kundenr …) og M3-navnene i rad 2.
            int valgt = 0, best = AntallM3Navn(rader[0].Value);
            for (int i = 1; i < rader.Count; i++)
            {
                int n = AntallM3Navn(rader[i].Value);
                if (n > best && ErM3Overskrift(rader[i].Value)) { valgt = i; best = n; }
            }
            HoppetOver = valgt;
            OverskriftRad = rader[valgt].Key;
            for (int i = valgt + 1; i < rader.Count; i++) ventende.Enqueue(rader[i]);
            rad.Clear(); rad.AddRange(rader[valgt].Value);
            while (rad.Count > 0 && string.IsNullOrWhiteSpace(rad[rad.Count - 1])) rad.RemoveAt(rad.Count - 1);
            navn = new string[rad.Count];
            indeks = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
            for (int i = 0; i < rad.Count; i++)
            {
                string n = (rad[i] ?? "").Trim().Trim('\uFEFF');
                if (n.Length == 0) n = "Kolonne" + (i + 1);
                if (indeks.ContainsKey(n))
                    throw new InvalidDataException(Sprak.T("Kolonnen «{0}» finnes to ganger i overskriftsraden i {1}.", n, Path.GetFileName(Fil)));
                navn[i] = n;
                indeks[n] = i;
            }
        }

        /// <summary>Neste rå rad: først radene som ble lest mens overskriftene ble valgt, så resten av filen.</summary>
        private bool NesteRad(List<string> r)
        {
            if (ventende.Count > 0) { var v = ventende.Dequeue(); r.AddRange(v.Value); RadNr = v.Key; return true; }
            return LesRad(r);
        }

        public bool Read()
        {
            if (lukket || MaksRader < 0 || (MaksRader > 0 && Antall >= MaksRader)) return false;
            while (true)
            {
                rad.Clear();
                if (!NesteRad(rad)) { verdier = null; return false; }
                if (rad.All(t => string.IsNullOrWhiteSpace(t))) continue;   // tomme rader hoppes over
                for (int i = navn.Length; i < rad.Count; i++)
                    if (!string.IsNullOrWhiteSpace(rad[i]))
                    {
                        // Fra 1.87: i Excel er en verdi utenfor overskriftene en celle i en kolonne uten overskrift (f.eks. 0 i kolonne T i
                        // Toms Avdelinger.xlsx). Den leses ikke, og kolonnen meldes én gang. I CSV betyr det at raden er tolket feil, så der stopper det.
                        if (!HoppOverUtenOverskrift)
                            throw new InvalidDataException(Sprak.T("Rad {0} i {1} har flere kolonner ({2}) enn overskriftsraden ({3}).", RadNr, Path.GetFileName(Fil), rad.Count, navn.Length));
                        if (utenOverskrift.Add(i) && UtenOverskrift != null) UtenOverskrift(FilKilde.KolonneBokstav(i), RadNr);
                    }
                var v = new string[navn.Length];
                for (int i = 0; i < v.Length; i++) v[i] = i < rad.Count ? (rad[i] ?? "") : "";
                verdier = v;
                Antall++;
                return true;
            }
        }

        protected abstract void LukkFil();

        public void Close() { if (!lukket) { lukket = true; LukkFil(); } }
        public void Dispose() { Close(); }
        public bool IsClosed { get { return lukket; } }
        public int Depth { get { return 0; } }
        public int RecordsAffected { get { return -1; } }
        public bool NextResult() { return false; }

        public DataTable GetSchemaTable()
        {
            var t = new DataTable("Schema");
            t.Columns.Add("ColumnName", typeof(string));
            t.Columns.Add("ColumnOrdinal", typeof(int));
            t.Columns.Add("DataType", typeof(Type));
            for (int i = 0; i < navn.Length; i++) t.Rows.Add(navn[i], i, typeof(string));
            return t;
        }

        public int FieldCount { get { return navn.Length; } }
        public string GetName(int i) { return navn[i]; }
        public int GetOrdinal(string name)
        {
            int i;
            if (indeks.TryGetValue(name, out i)) return i;
            throw new IndexOutOfRangeException(Sprak.T("Kolonnen {0} finnes ikke i {1}.", name, Path.GetFileName(Fil)));
        }
        public string GetDataTypeName(int i) { return "nvarchar"; }
        public Type GetFieldType(int i) { return typeof(string); }

        private string Verdi(int i)
        {
            if (verdier == null) throw new InvalidOperationException(Sprak.T("Ingen rad er lest."));
            return verdier[i];
        }
        public object GetValue(int i) { return Verdi(i); }
        public string GetString(int i) { return Verdi(i); }
        public object this[int i] { get { return Verdi(i); } }
        public object this[string name] { get { return Verdi(GetOrdinal(name)); } }
        public bool IsDBNull(int i) { return false; }
        public int GetValues(object[] values)
        {
            int n = Math.Min(values.Length, navn.Length);
            for (int i = 0; i < n; i++) values[i] = Verdi(i);
            return n;
        }

        public bool GetBoolean(int i) { return Convert.ToBoolean(Verdi(i), CultureInfo.InvariantCulture); }
        public byte GetByte(int i) { return Convert.ToByte(Verdi(i), CultureInfo.InvariantCulture); }
        public char GetChar(int i) { return Verdi(i)[0]; }
        public DateTime GetDateTime(int i) { return Convert.ToDateTime(Verdi(i), CultureInfo.InvariantCulture); }
        public decimal GetDecimal(int i) { return Transformasjoner.Desimal(Verdi(i)); }
        public double GetDouble(int i) { return Convert.ToDouble(Transformasjoner.Desimal(Verdi(i))); }
        public float GetFloat(int i) { return Convert.ToSingle(Transformasjoner.Desimal(Verdi(i))); }
        public Guid GetGuid(int i) { return new Guid(Verdi(i)); }
        public short GetInt16(int i) { return Convert.ToInt16(Transformasjoner.Desimal(Verdi(i))); }
        public int GetInt32(int i) { return Convert.ToInt32(Transformasjoner.Desimal(Verdi(i))); }
        public long GetInt64(int i) { return Convert.ToInt64(Transformasjoner.Desimal(Verdi(i))); }
        public long GetBytes(int i, long fieldOffset, byte[] buffer, int bufferoffset, int length) { throw new NotSupportedException(); }
        public long GetChars(int i, long fieldoffset, char[] buffer, int bufferoffset, int length) { throw new NotSupportedException(); }
        public IDataReader GetData(int i) { throw new NotSupportedException(); }
    }

    // ==================================================================== CSV

    /// <summary>CSV lest rad for rad. Tegnsett og skilletegn finnes før lesingen starter.</summary>
    public class CsvLeser : FilLeser
    {
        private readonly TextReader r;
        private readonly char skille;
        private long linje = 1;
        private readonly StringBuilder sb = new StringBuilder();
        private List<string> hode;

        public CsvLeser(string fil) : base(fil)
        {
            var enc = FinnTegnsett(fil);
            r = new StreamReader(new FileStream(fil, FileMode.Open, FileAccess.Read, FileShare.ReadWrite, 1 << 16), enc, true, 1 << 16);
            try
            {
                // Skilletegnet finnes fra overskriftsraden, som så tolkes fra samme tekst
                long start = linje;
                string tekst = LesForsteLogiskeLinje(out start);
                skille = FilKilde.FinnSkilletegn(tekst);
                hode = new List<string>();
                long l = start;
                using (var t = new StringReader(tekst)) TolkRad(t, hode, ref l);
                RadNr = start;
                LesOverskrifter();
            }
            catch { r.Dispose(); throw; }
        }

        protected override bool LesRad(List<string> rad)
        {
            if (hode != null) { rad.AddRange(hode); hode = null; return true; }   // overskriftsraden er allerede tolket
            long start = linje;
            bool ok = TolkRad(r, rad, ref linje);
            if (ok) RadNr = start;
            return ok;
        }

        /// <summary>Leser første rad som ikke er tom (også med linjeskift inne i anførselstegn), og står etter den.</summary>
        private string LesForsteLogiskeLinje(out long start)
        {
            var tekst = new StringBuilder();
            bool iSitat = false;
            start = linje;
            while (true)
            {
                int c = r.Read();
                if (c < 0) break;
                char ch = (char)c;
                if (ch == '"') iSitat = !iSitat;
                if (!iSitat && (ch == '\r' || ch == '\n'))
                {
                    if (ch == '\r' && r.Peek() == '\n') r.Read();
                    linje++;
                    if (tekst.ToString().Trim().Length == 0) { tekst.Clear(); start = linje; continue; }   // tomme linjer før overskriften
                    break;
                }
                if (ch == '\n') linje++;
                tekst.Append(ch);
            }
            return tekst.ToString();
        }

        /// <summary>Tolker én rad: anførselstegn, doble anførselstegn og linjeskift inne i anførselstegn. false ved slutten av filen.</summary>
        private bool TolkRad(TextReader kilde, List<string> rad, ref long linjeNr)
        {
            bool iSitat = false, varSitert = false, harTegn = false, bareBlank = true;
            long start = linjeNr;
            sb.Clear();
            while (true)
            {
                int c = kilde.Read();
                if (c < 0)
                {
                    if (iSitat) throw new InvalidDataException(Sprak.T("{0}: anførselstegn som ikke er lukket, fra rad {1}.", Path.GetFileName(Fil), start));
                    if (!harTegn) return false;
                    rad.Add(varSitert ? sb.ToString() : sb.ToString().Trim());
                    return true;
                }
                harTegn = true;
                char ch = (char)c;
                if (iSitat)
                {
                    if (ch == '"')
                    {
                        if (kilde.Peek() == '"') { kilde.Read(); sb.Append('"'); }
                        else iSitat = false;
                        continue;
                    }
                    if (ch == '\n') linjeNr++;
                    sb.Append(ch);
                    continue;
                }
                if (ch == '"' && bareBlank) { sb.Clear(); iSitat = true; varSitert = true; bareBlank = false; continue; }
                if (ch == skille)
                {
                    rad.Add(varSitert ? sb.ToString() : sb.ToString().Trim());
                    sb.Clear(); varSitert = false; bareBlank = true;
                    continue;
                }
                if (ch == '\r' || ch == '\n')
                {
                    if (ch == '\r' && kilde.Peek() == '\n') kilde.Read();
                    linjeNr++;
                    rad.Add(varSitert ? sb.ToString() : sb.ToString().Trim());
                    return true;
                }
                if (!char.IsWhiteSpace(ch)) bareBlank = false;
                sb.Append(ch);
            }
        }

        protected override void LukkFil() { r.Dispose(); }

        /// <summary>UTF-8/UTF-16 med BOM, ellers UTF-8 hvis hele filen er gyldig UTF-8, ellers Windows-1252 (ANSI fra Excel).
        /// Filen gås gjennom i biter, så den holdes ikke i minnet.</summary>
        public static Encoding FinnTegnsett(string fil)
        {
            using (var s = new FileStream(fil, FileMode.Open, FileAccess.Read, FileShare.ReadWrite, 1 << 16))
            {
                var bom = new byte[3];
                int n = s.Read(bom, 0, 3);
                if (n >= 3 && bom[0] == 0xEF && bom[1] == 0xBB && bom[2] == 0xBF) return new UTF8Encoding(false);
                if (n >= 2 && bom[0] == 0xFF && bom[1] == 0xFE) return Encoding.Unicode;
                if (n >= 2 && bom[0] == 0xFE && bom[1] == 0xFF) return Encoding.BigEndianUnicode;
                s.Position = 0;
                var dekoder = new UTF8Encoding(false, true).GetDecoder();
                var buf = new byte[1 << 16];
                var tegn = new char[(1 << 16) + 4];
                try
                {
                    int les;
                    while ((les = s.Read(buf, 0, buf.Length)) > 0) dekoder.GetChars(buf, 0, les, tegn, 0, false);
                    dekoder.GetChars(buf, 0, 0, tegn, 0, true);
                    return new UTF8Encoding(false);
                }
                catch (DecoderFallbackException) { return Encoding.GetEncoding(1252); }
            }
        }
    }

    // ==================================================================== Excel (.xlsx)

    /// <summary>Første ark i en .xlsx-fil, lest rad for rad med XmlReader direkte fra zip-filen.</summary>
    public class ExcelLeser : FilLeser
    {
        private const string NsHoved = "http://schemas.openxmlformats.org/spreadsheetml/2006/main";
        private const string NsRel = "http://schemas.openxmlformats.org/officeDocument/2006/relationships";

        private readonly FileStream strom;
        private readonly ZipArchive zip;
        private readonly Stream arkStrom;
        private readonly XmlReader x;
        private readonly List<string> delte;
        private long nesteRadNr = 1;

        protected override bool HoppOverUtenOverskrift { get { return true; } }

        public ExcelLeser(string fil) : base(fil)
        {
            strom = new FileStream(fil, FileMode.Open, FileAccess.Read, FileShare.ReadWrite, 1 << 16);
            try
            {
                try { zip = new ZipArchive(strom, ZipArchiveMode.Read); }
                catch (InvalidDataException) { throw new InvalidDataException(Sprak.T("{0} er ikke en gyldig .xlsx-fil.", Path.GetFileName(fil))); }
                string ark = FinnForsteArk(zip);
                delte = LesDelteTekster(zip);
                var oppforing = zip.GetEntry(ark);
                if (oppforing == null) throw new InvalidDataException(Sprak.T("Finner ikke arket {0} i {1}.", ark, Path.GetFileName(fil)));
                arkStrom = oppforing.Open();
                x = XmlReader.Create(arkStrom, new XmlReaderSettings { DtdProcessing = DtdProcessing.Prohibit, IgnoreWhitespace = true });
                LesOverskrifter();
            }
            catch
            {
                LukkFil();
                throw;
            }
        }

        protected override void LukkFil()
        {
            if (x != null) x.Close();
            if (arkStrom != null) arkStrom.Dispose();
            if (zip != null) zip.Dispose();
            if (strom != null) strom.Dispose();
        }

        protected override bool LesRad(List<string> rad)
        {
            // Finn neste <row>
            while (true)
            {
                if (!x.Read()) return false;
                if (x.NodeType == XmlNodeType.Element && x.LocalName == "row") break;
            }
            long nr;
            RadNr = long.TryParse(x.GetAttribute("r"), NumberStyles.Integer, CultureInfo.InvariantCulture, out nr) ? nr : nesteRadNr;
            nesteRadNr = RadNr + 1;
            if (x.IsEmptyElement) return true;
            int dybde = x.Depth;
            while (x.Read())
            {
                if (x.NodeType == XmlNodeType.EndElement && x.Depth == dybde) break;
                if (x.NodeType == XmlNodeType.Element && x.LocalName == "c")
                {
                    string referanse = x.GetAttribute("r");
                    string type = x.GetAttribute("t") ?? "n";
                    int kol = string.IsNullOrEmpty(referanse) ? rad.Count : FilKilde.KolonneIndeks(referanse);
                    string verdi = x.IsEmptyElement ? "" : LesCelle(type);
                    while (rad.Count < kol) rad.Add("");
                    if (rad.Count == kol) rad.Add(verdi); else rad[kol] = verdi;
                }
            }
            return true;
        }

        /// <summary>Leser verdien i en celle (står på &lt;c&gt;) og stopper på &lt;/c&gt;.</summary>
        private string LesCelle(string type)
        {
            string v = null;
            var inline = new StringBuilder();
            int dybde = x.Depth;
            bool iFonetisk = false;
            bool mer = x.Read();
            while (mer)
            {
                if (x.NodeType == XmlNodeType.EndElement && x.Depth == dybde) break;
                if (x.NodeType == XmlNodeType.Element && !x.IsEmptyElement)
                {
                    if (x.LocalName == "rPh") iFonetisk = true;
                    else if (x.LocalName == "v" || (x.LocalName == "t" && !iFonetisk))
                    {
                        bool erV = x.LocalName == "v";
                        string innhold = x.ReadElementContentAsString();   // står nå på noden etter sluttaggen
                        if (erV) v = innhold; else inline.Append(innhold);
                        mer = !x.EOF;
                        continue;
                    }
                }
                else if (x.NodeType == XmlNodeType.EndElement && x.LocalName == "rPh") iFonetisk = false;
                mer = x.Read();
            }
            switch (type)
            {
                case "s":
                    int i;
                    if (v != null && int.TryParse(v, NumberStyles.Integer, CultureInfo.InvariantCulture, out i) && i >= 0 && i < delte.Count) return delte[i];
                    return "";
                case "inlineStr": return inline.ToString();
                case "str": case "e": return v ?? "";
                case "b": return v == "1" ? "1" : "0";
                default: return FilKilde.Tall(v);
            }
        }

        private static XmlDocument LesXml(ZipArchive zip, string navn)
        {
            var e = zip.GetEntry(navn);
            if (e == null) return null;
            var d = new XmlDocument { XmlResolver = null };
            using (var s = e.Open()) d.Load(s);
            return d;
        }

        /// <summary>Stien til første ark: workbook.xml gir r:id, og workbook.xml.rels gir filen.</summary>
        private static string FinnForsteArk(ZipArchive zip)
        {
            var wb = LesXml(zip, "xl/workbook.xml");
            if (wb == null) throw new InvalidDataException(Sprak.T("Filen mangler xl/workbook.xml og er ikke en gyldig .xlsx-fil."));
            var ns = new XmlNamespaceManager(wb.NameTable);
            ns.AddNamespace("m", NsHoved);
            var ark = wb.SelectSingleNode("//m:sheets/m:sheet", ns) as XmlElement;
            if (ark == null) throw new InvalidDataException(Sprak.T("Excel-filen har ingen ark."));
            string rid = ark.GetAttribute("id", NsRel);
            var rels = LesXml(zip, "xl/_rels/workbook.xml.rels");
            if (rels != null && rid.Length > 0)
            {
                foreach (XmlElement r in rels.GetElementsByTagName("Relationship"))
                {
                    if (r.GetAttribute("Id") != rid) continue;
                    string maal = r.GetAttribute("Target").Replace('\\', '/');
                    if (maal.StartsWith("/")) return maal.TrimStart('/');
                    return "xl/" + maal;
                }
            }
            return "xl/worksheets/sheet1.xml";
        }

        private static List<string> LesDelteTekster(ZipArchive zip)
        {
            var liste = new List<string>();
            var e = zip.GetEntry("xl/sharedStrings.xml");
            if (e == null) return liste;
            using (var s = e.Open())
            using (var x = XmlReader.Create(s, new XmlReaderSettings { DtdProcessing = DtdProcessing.Prohibit }))
            {
                StringBuilder sb = null;
                bool iFonetisk = false;
                bool mer = x.Read();
                while (mer)
                {
                    if (x.NodeType == XmlNodeType.Element)
                    {
                        if (x.LocalName == "si") { sb = new StringBuilder(); if (x.IsEmptyElement) { liste.Add(""); sb = null; } }
                        else if (x.LocalName == "rPh") iFonetisk = !x.IsEmptyElement;
                        else if (x.LocalName == "t" && sb != null && !iFonetisk && !x.IsEmptyElement)
                        {
                            sb.Append(x.ReadElementContentAsString());   // står nå på noden etter </t>
                            mer = !x.EOF;
                            continue;
                        }
                    }
                    else if (x.NodeType == XmlNodeType.EndElement)
                    {
                        if (x.LocalName == "rPh") iFonetisk = false;
                        else if (x.LocalName == "si" && sb != null) { liste.Add(sb.ToString()); sb = null; }
                    }
                    mer = x.Read();
                }
            }
            return liste;
        }
    }

    // ==================================================================== Excel binær arbeidsbok (.xlsb)

    /// <summary>
    /// Første ark i en .xlsb-fil (Excel binær arbeidsbok), lest rad for rad direkte fra zip-filen. Formatet er beskrevet i [MS-XLSB]:
    /// arket er en strøm av poster med variabel lengde (posttype og lengde er 7-bits tall med fortsettelsesbit). Bare postene som trengs, tolkes:
    /// BrtRowHdr (0) starter en rad, cellepostene 1–11 gir verdiene, BrtEndSheetData (146) avslutter arket. Delte tekster (BrtSSTItem, 19) leses
    /// fra xl/sharedStrings.bin, og første ark finnes fra BrtBundleSh (156) i xl/workbook.bin og xl/_rels/workbook.bin.rels.
    /// Verdiene blir tekst på samme måte som i <see cref="ExcelLeser"/>: tall med <see cref="FilKilde.Tall"/>, sannhetsverdier som 1/0, feil som #N/A osv.
    /// </summary>
    public class XlsbLeser : FilLeser
    {
        public const int BrtRowHdr = 0, BrtCellBlank = 1, BrtCellRk = 2, BrtCellError = 3, BrtCellBool = 4, BrtCellReal = 5,
            BrtCellSt = 6, BrtCellIsst = 7, BrtFmlaString = 8, BrtFmlaNum = 9, BrtFmlaBool = 10, BrtFmlaError = 11,
            BrtSstItem = 19, BrtEndSheetData = 146, BrtBundleSh = 156;

        private readonly FileStream strom;
        private readonly ZipArchive zip;
        private readonly Stream arkStrom;
        private readonly List<string> delte;
        private byte[] buf = new byte[256];
        private long ventendeRad = -1;   // radnummeret (0-basert) fra en BrtRowHdr som er lest, men ikke behandlet
        private bool slutt;

        protected override bool HoppOverUtenOverskrift { get { return true; } }

        public XlsbLeser(string fil) : base(fil)
        {
            strom = new FileStream(fil, FileMode.Open, FileAccess.Read, FileShare.ReadWrite, 1 << 16);
            try
            {
                try { zip = new ZipArchive(strom, ZipArchiveMode.Read); }
                catch (InvalidDataException) { throw new InvalidDataException(Sprak.T("{0} er ikke en gyldig .xlsb-fil.", Path.GetFileName(fil))); }
                string ark = FinnForsteArk(zip);
                delte = LesDelteTekster(zip);
                var oppforing = zip.GetEntry(ark);
                if (oppforing == null) throw new InvalidDataException(Sprak.T("Finner ikke arket {0} i {1}.", ark, Path.GetFileName(fil)));
                arkStrom = new BufferedStream(oppforing.Open(), 1 << 16);
                LesOverskrifter();
            }
            catch
            {
                LukkFil();
                throw;
            }
        }

        protected override void LukkFil()
        {
            if (arkStrom != null) arkStrom.Dispose();
            if (zip != null) zip.Dispose();
            if (strom != null) strom.Dispose();
        }

        // ------------------------------------------------------------ poster

        /// <summary>Leser én post: type og innhold (i buf, lengden i lengde). false ved slutten av strømmen.</summary>
        public static bool LesPost(Stream s, ref byte[] buf, out int type, out int lengde)
        {
            type = 0; lengde = 0;
            int b = s.ReadByte();
            if (b < 0) return false;
            type = b & 0x7F;
            if ((b & 0x80) != 0)
            {
                int b2 = s.ReadByte();
                if (b2 < 0) throw new EndOfStreamException();
                type |= (b2 & 0x7F) << 7;
            }
            for (int i = 0; i < 4; i++)
            {
                int l = s.ReadByte();
                if (l < 0) throw new EndOfStreamException();
                lengde |= (l & 0x7F) << (7 * i);
                if ((l & 0x80) == 0) break;
            }
            if (lengde > buf.Length) buf = new byte[Math.Max(lengde, buf.Length * 2)];
            int lest = 0;
            while (lest < lengde)
            {
                int n = s.Read(buf, lest, lengde - lest);
                if (n <= 0) throw new EndOfStreamException();
                lest += n;
            }
            return true;
        }

        /// <summary>XLWideString: antall tegn (4 byte) og UTF-16-tekst. 0xFFFFFFFF (tom, i XLNullableWideString) gir tom tekst.</summary>
        public static string LesTekst(byte[] b, ref int pos, int lengde)
        {
            if (pos + 4 > lengde) return "";
            uint antall = BitConverter.ToUInt32(b, pos);
            pos += 4;
            if (antall == 0xFFFFFFFF || antall == 0) return "";
            int bytes = (int)Math.Min((long)antall * 2, lengde - pos);
            string t = Encoding.Unicode.GetString(b, pos, bytes);
            pos += bytes;
            return t;
        }

        /// <summary>RkNumber: bit 0 = verdien er delt på 100, bit 1 = heltall (30 bit med fortegn), ellers de 30 høyeste bitene av en double.</summary>
        public static string RkTekst(int rk)
        {
            bool del100 = (rk & 1) != 0, heltall = (rk & 2) != 0;
            if (heltall)
            {
                long n = rk >> 2;
                if (!del100) return n.ToString(CultureInfo.InvariantCulture);
                return FilKilde.Tall((n / 100m).ToString(CultureInfo.InvariantCulture));
            }
            double d = BitConverter.Int64BitsToDouble((long)((ulong)(uint)(rk & ~3) << 32));
            if (del100) d /= 100;
            return FilKilde.Tall(d.ToString("R", CultureInfo.InvariantCulture));
        }

        /// <summary>Feilkodene i Excel som tekst, slik de står i .xlsx.</summary>
        public static string FeilTekst(byte kode)
        {
            switch (kode)
            {
                case 0x00: return "#NULL!";
                case 0x07: return "#DIV/0!";
                case 0x0F: return "#VALUE!";
                case 0x17: return "#REF!";
                case 0x1D: return "#NAME?";
                case 0x24: return "#NUM!";
                case 0x2A: return "#N/A";
                case 0x2B: return "#GETTING_DATA";
                default: return "#ERR";
            }
        }

        // ------------------------------------------------------------ rader

        protected override bool LesRad(List<string> rad)
        {
            try { return LesRadFraArk(rad); }
            catch (EndOfStreamException)
            {
                throw new InvalidDataException(Sprak.T("{0} slutter midt i en post etter rad {1}. Filen er skadet eller ikke ferdig lagret.", Path.GetFileName(Fil), RadNr));
            }
        }

        private bool LesRadFraArk(List<string> rad)
        {
            if (slutt) return false;
            int type, lengde;
            // Finn starten på neste rad
            while (ventendeRad < 0)
            {
                if (!LesPost(arkStrom, ref buf, out type, out lengde) || type == BrtEndSheetData) { slutt = true; return false; }
                if (type == BrtRowHdr && lengde >= 4) ventendeRad = BitConverter.ToUInt32(buf, 0);
            }
            RadNr = ventendeRad + 1;
            ventendeRad = -1;
            // Cellene til neste BrtRowHdr eller slutten av arket
            while (true)
            {
                if (!LesPost(arkStrom, ref buf, out type, out lengde) || type == BrtEndSheetData) { slutt = true; return true; }
                if (type == BrtRowHdr) { if (lengde >= 4) ventendeRad = BitConverter.ToUInt32(buf, 0); return true; }
                if (type < BrtCellBlank || type > BrtFmlaError || lengde < 8) continue;
                int kol = (int)BitConverter.ToUInt32(buf, 0);
                if (kol < 0 || kol > 16383) continue;
                string verdi = CelleVerdi(type, lengde);
                while (rad.Count < kol) rad.Add("");
                if (rad.Count == kol) rad.Add(verdi); else rad[kol] = verdi;
            }
        }

        /// <summary>Verdien i en cellepost. De første 8 bytene er kolonne og stil.</summary>
        private string CelleVerdi(int type, int lengde)
        {
            int pos = 8;
            switch (type)
            {
                case BrtCellRk:
                    return lengde >= 12 ? RkTekst(BitConverter.ToInt32(buf, 8)) : "";
                case BrtCellReal:
                case BrtFmlaNum:
                    return lengde >= 16 ? FilKilde.Tall(BitConverter.ToDouble(buf, 8).ToString("R", CultureInfo.InvariantCulture)) : "";
                case BrtCellBool:
                case BrtFmlaBool:
                    return lengde >= 9 && buf[8] != 0 ? "1" : "0";
                case BrtCellError:
                case BrtFmlaError:
                    return lengde >= 9 ? FeilTekst(buf[8]) : "";
                case BrtCellSt:
                case BrtFmlaString:
                    return LesTekst(buf, ref pos, lengde);
                case BrtCellIsst:
                    if (lengde < 12) return "";
                    uint i = BitConverter.ToUInt32(buf, 8);
                    return i < delte.Count ? delte[(int)i] : "";
                default:
                    return "";   // BrtCellBlank
            }
        }

        // ------------------------------------------------------------ arbeidsbok og delte tekster

        /// <summary>Stien til første ark: første BrtBundleSh i workbook.bin gir r:id, og workbook.bin.rels gir filen.</summary>
        private static string FinnForsteArk(ZipArchive zip)
        {
            var wb = zip.GetEntry("xl/workbook.bin");
            if (wb == null) throw new InvalidDataException(Sprak.T("Filen mangler xl/workbook.bin og er ikke en gyldig .xlsb-fil."));
            string rid = null;
            using (var s = new BufferedStream(wb.Open()))
            {
                var b = new byte[256];
                int type, lengde;
                while (LesPost(s, ref b, out type, out lengde))
                {
                    if (type != BrtBundleSh || lengde < 12) continue;
                    int pos = 8;   // hsState (4) og iTabID (4)
                    rid = LesTekst(b, ref pos, lengde);
                    break;
                }
            }
            if (rid == null) throw new InvalidDataException(Sprak.T("Excel-filen har ingen ark."));
            var relsOppforing = zip.GetEntry("xl/_rels/workbook.bin.rels");
            if (relsOppforing != null && rid.Length > 0)
            {
                var rels = new XmlDocument { XmlResolver = null };
                using (var s = relsOppforing.Open()) rels.Load(s);
                foreach (XmlElement r in rels.GetElementsByTagName("Relationship"))
                {
                    if (r.GetAttribute("Id") != rid) continue;
                    string maal = r.GetAttribute("Target").Replace('\\', '/');
                    if (maal.StartsWith("/")) return maal.TrimStart('/');
                    return "xl/" + maal;
                }
            }
            return "xl/worksheets/sheet1.bin";
        }

        /// <summary>BrtSSTItem: ett flaggbyte (rik tekst, fonetikk) og deretter teksten. Formatering og fonetikk etter teksten hoppes over.</summary>
        private static List<string> LesDelteTekster(ZipArchive zip)
        {
            var liste = new List<string>();
            var e = zip.GetEntry("xl/sharedStrings.bin");
            if (e == null) return liste;
            using (var s = new BufferedStream(e.Open(), 1 << 16))
            {
                var b = new byte[256];
                int type, lengde;
                while (LesPost(s, ref b, out type, out lengde))
                {
                    if (type != BrtSstItem) continue;
                    int pos = 1;
                    liste.Add(lengde >= 5 ? LesTekst(b, ref pos, lengde) : "");
                }
            }
            return liste;
        }
    }
}
