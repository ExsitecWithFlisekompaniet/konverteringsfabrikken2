using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.IO;
using System.Linq;

namespace Konverteringsfabrikken
{
    /// <summary>
    /// Fra 1.96: flere importfiler i ett steg. Hovedfilen leses rad for rad, og tilleggsfilene kobles på med en nøkkel
    /// (f.eks. MMITNO i MITMAS mot MUITNO i MITAUN), slik at radene ser ut som én fil med kolonnene fra alle filene.
    /// <para>For hver rad i hovedfilen brukes første rad i tilleggsfilen med samme nøkkel som passer filteret (Tom: «Bruk første treff»).
    /// Uten treff blir kolonnene fra tilleggsfilen tomme, og raden beholdes (som LEFT JOIN).</para>
    /// <para>Kolonnene heter som i filene. Finnes et navn i en tidligere fil, brukes den tidligere (kolonnen hoppes over, se <see cref="Dubletter"/>).
    /// Tilleggsfilene lastes inn i minnet første gang en rad leses, og bare kolonnene i <see cref="Behov"/> (null = alle) og bare første treff per nøkkel.</para>
    /// </summary>
    public class KoblingLeser : IDataReader
    {
        private class Del
        {
            public FilLeser Leser;
            public string Navn;
            public string Nokkel;
            public List<KeyValuePair<string, string>> Filter;
            /// <summary>Kolonnene i filen som vises (indeks i filen), i samme rekkefølge som i koblingen.</summary>
            public List<int> Kolonner = new List<int>();
            public Dictionary<string, string[]> Rader;
            public string[] Gjeldende;
            public long Lest, Passet, UtenTreff;
        }

        private static string T(string tekst, params object[] a) { return Sprak.T(tekst, a); }

        private readonly FilLeser hoved;
        private readonly int hovedNokkel;
        private readonly List<Del> deler = new List<Del>();
        private readonly List<string> navn = new List<string>();
        private readonly Dictionary<string, int> indeks = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
        /// <summary>For kolonne i (fra hovedfilens antall): hvilken del og hvilken plass i radene til delen.</summary>
        private readonly List<KeyValuePair<Del, int>> plass = new List<KeyValuePair<Del, int>>();
        private bool lastet;

        /// <summary>Kolonner som bare trengs (de mappede). Null = alle. Settes før første <see cref="Read"/>.</summary>
        public HashSet<string> Behov;
        /// <summary>Kolonner i tilleggsfilene som hoppes over fordi en tidligere fil har samme navn («fil: kolonne»).</summary>
        public List<string> Dubletter = new List<string>();
        /// <summary>Hovedfilen, for overskriftsrad og advarsler.</summary>
        public FilLeser Hoved { get { return hoved; } }

        /// <param name="tillegg">Leseren for hver tilleggsfil, med nøkkel og filter fra <see cref="TilleggsFil"/>.</param>
        public KoblingLeser(FilLeser hoved, string hovedNavn, string nokkel, IList<KeyValuePair<FilLeser, TilleggsFil>> tillegg)
        {
            this.hoved = hoved;
            if (string.IsNullOrWhiteSpace(nokkel)) throw new InvalidOperationException(T("Nøkkelen i hovedfilen {0} mangler. Velg filene på nytt og fyll inn nøkkelen.", hovedNavn));
            hovedNokkel = Finn(hoved, nokkel.Trim(), hovedNavn);
            for (int i = 0; i < hoved.FieldCount; i++) { navn.Add(hoved.GetName(i)); indeks[hoved.GetName(i)] = i; }
            foreach (var t in tillegg)
            {
                string fn = Path.GetFileName(t.Value.Fil ?? "");
                if (string.IsNullOrWhiteSpace(t.Value.Nokkel)) throw new InvalidOperationException(T("Nøkkelen i tilleggsfilen {0} mangler. Velg filene på nytt og fyll inn nøkkelen.", fn));
                var d = new Del { Leser = t.Key, Navn = fn, Nokkel = t.Value.Nokkel.Trim(), Filter = TolkFilter(t.Value.Filter, fn) };
                Finn(t.Key, d.Nokkel, fn);
                foreach (var f in d.Filter) Finn(t.Key, f.Key, fn);
                for (int i = 0; i < t.Key.FieldCount; i++)
                {
                    string n = t.Key.GetName(i);
                    if (indeks.ContainsKey(n)) { Dubletter.Add(fn + ": " + n); continue; }
                    indeks[n] = navn.Count;
                    navn.Add(n);
                    plass.Add(new KeyValuePair<Del, int>(d, d.Kolonner.Count));
                    d.Kolonner.Add(i);
                }
                deler.Add(d);
            }
        }

        private static int Finn(FilLeser l, string kolonne, string fil)
        {
            for (int i = 0; i < l.FieldCount; i++)
                if (string.Equals(l.GetName(i), kolonne, StringComparison.OrdinalIgnoreCase)) return i;
            throw new InvalidOperationException(T("Kolonnen {0} finnes ikke i {1}. Sjekk nøkkelen og filteret for filen.", kolonne, fil));
        }

        /// <summary>«MUAUTY=1; MUALUN=STK» → par av kolonne og verdi. Tomt filter gir tom liste.</summary>
        public static List<KeyValuePair<string, string>> TolkFilter(string filter, string fil)
        {
            var l = new List<KeyValuePair<string, string>>();
            if (string.IsNullOrWhiteSpace(filter)) return l;
            foreach (var del in filter.Split(';'))
            {
                if (del.Trim().Length == 0) continue;
                int i = del.IndexOf('=');
                if (i <= 0) throw new InvalidOperationException(T("Filteret «{0}» for {1} er ugyldig. Skriv KOLONNE=verdi, flere skilt med ;, f.eks. MUAUTY=1.", filter, fil));
                l.Add(new KeyValuePair<string, string>(del.Substring(0, i).Trim(), del.Substring(i + 1).Trim()));
            }
            return l;
        }

        private static string Nokkel(object v) { return v == null ? "" : Convert.ToString(v, CultureInfo.InvariantCulture).Trim(); }

        /// <summary>Leser tilleggsfilene: første rad per nøkkel som passer filteret, med bare kolonnene som trengs.</summary>
        private void Last()
        {
            lastet = true;
            foreach (var d in deler)
            {
                int nk = Finn(d.Leser, d.Nokkel, d.Navn);
                var filter = d.Filter.Select(f => new KeyValuePair<int, string>(Finn(d.Leser, f.Key, d.Navn), f.Value)).ToList();
                var trengs = d.Kolonner.Select(i => Behov == null || Behov.Contains(d.Leser.GetName(i))).ToArray();
                d.Rader = new Dictionary<string, string[]>(StringComparer.OrdinalIgnoreCase);
                while (d.Leser.Read())
                {
                    d.Lest++;
                    bool passer = true;
                    foreach (var f in filter)
                        if (!string.Equals(Nokkel(d.Leser.GetValue(f.Key)), f.Value, StringComparison.OrdinalIgnoreCase)) { passer = false; break; }
                    if (!passer) continue;
                    d.Passet++;
                    string n = Nokkel(d.Leser.GetValue(nk));
                    if (d.Rader.ContainsKey(n)) continue;   // første treff brukes
                    var r = new string[d.Kolonner.Count];
                    for (int j = 0; j < r.Length; j++) r[j] = trengs[j] ? (string)d.Leser.GetValue(d.Kolonner[j]) : "";
                    d.Rader[n] = r;
                }
                d.Leser.Close();
                Logg.Info("  " + T("{0}: {1} rader lest, {2} passet filteret, {3} ulike nøkler i {4}. Første treff per nøkkel brukes.", d.Navn, d.Lest, d.Passet, d.Rader.Count, d.Nokkel));
            }
        }

        /// <summary>Antall rader i hovedfilen uten treff, per tilleggsfil (så langt).</summary>
        public List<long> UtenTreff() { return deler.Select(d => d.UtenTreff).ToList(); }

        public bool Read()
        {
            if (!hoved.Read()) return false;
            if (!lastet) Last();
            string n = Nokkel(hoved.GetValue(hovedNokkel));
            foreach (var d in deler)
            {
                string[] r;
                if (!d.Rader.TryGetValue(n, out r)) { r = null; d.UtenTreff++; }
                d.Gjeldende = r;
            }
            return true;
        }

        public object GetValue(int i)
        {
            if (i < hoved.FieldCount) return hoved.GetValue(i);
            var p = plass[i - hoved.FieldCount];
            return p.Key.Gjeldende == null ? "" : p.Key.Gjeldende[p.Value];
        }

        private bool lukket;

        public void Close()
        {
            if (lukket) return;
            lukket = true;
            hoved.Close();
            foreach (var d in deler)
            {
                d.Leser.Close();
                if (lastet && d.UtenTreff > 0)
                    Logg.Advarsel("  " + T("{0} rader i {1} hadde ikke treff i {2}. Feltene fra {2} er tomme for dem.", d.UtenTreff, hoved.FilNavn, d.Navn));
            }
        }
        public void Dispose() { Close(); }
        public bool IsClosed { get { return hoved.IsClosed; } }
        public int Depth { get { return 0; } }
        public int RecordsAffected { get { return -1; } }
        public bool NextResult() { return false; }
        public int FieldCount { get { return navn.Count; } }
        public string GetName(int i) { return navn[i]; }
        public int GetOrdinal(string name)
        {
            int i;
            if (indeks.TryGetValue(name, out i)) return i;
            throw new IndexOutOfRangeException(T("Kolonnen {0} finnes ikke i filene.", name));
        }
        public DataTable GetSchemaTable()
        {
            var t = new DataTable("Schema");
            t.Columns.Add("ColumnName", typeof(string));
            t.Columns.Add("ColumnOrdinal", typeof(int));
            t.Columns.Add("DataType", typeof(Type));
            for (int i = 0; i < navn.Count; i++) t.Rows.Add(navn[i], i, typeof(string));
            return t;
        }
        public string GetDataTypeName(int i) { return "nvarchar"; }
        public Type GetFieldType(int i) { return typeof(string); }
        public string GetString(int i) { return (string)GetValue(i); }
        public object this[int i] { get { return GetValue(i); } }
        public object this[string name] { get { return GetValue(GetOrdinal(name)); } }
        public bool IsDBNull(int i) { return false; }
        public int GetValues(object[] values)
        {
            int n = Math.Min(values.Length, navn.Count);
            for (int i = 0; i < n; i++) values[i] = GetValue(i);
            return n;
        }
        public bool GetBoolean(int i) { return Convert.ToBoolean(GetValue(i), CultureInfo.InvariantCulture); }
        public byte GetByte(int i) { return Convert.ToByte(GetValue(i), CultureInfo.InvariantCulture); }
        public char GetChar(int i) { return GetString(i)[0]; }
        public DateTime GetDateTime(int i) { return Convert.ToDateTime(GetValue(i), CultureInfo.InvariantCulture); }
        public decimal GetDecimal(int i) { return Transformasjoner.Desimal(GetString(i)); }
        public double GetDouble(int i) { return Convert.ToDouble(GetDecimal(i)); }
        public float GetFloat(int i) { return Convert.ToSingle(GetDecimal(i)); }
        public Guid GetGuid(int i) { return new Guid(GetString(i)); }
        public short GetInt16(int i) { return Convert.ToInt16(GetDecimal(i)); }
        public int GetInt32(int i) { return Convert.ToInt32(GetDecimal(i)); }
        public long GetInt64(int i) { return Convert.ToInt64(GetDecimal(i)); }
        public long GetBytes(int i, long fieldOffset, byte[] buffer, int bufferoffset, int length) { throw new NotSupportedException(); }
        public long GetChars(int i, long fieldoffset, char[] buffer, int bufferoffset, int length) { throw new NotSupportedException(); }
        public IDataReader GetData(int i) { throw new NotSupportedException(); }
    }
}
