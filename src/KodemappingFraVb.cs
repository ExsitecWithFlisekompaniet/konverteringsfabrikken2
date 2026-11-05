using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;

namespace Konverteringsfabrikken
{
    /// <summary>
    /// Henter land og valuta fra Visma Business-databasen (dbo.Ctry og dbo.Cur) til kodemapping\land.csv og valuta.csv (fra 1.70).
    /// M3 bruker ISO-koder (NO, SE … og NOK, SEK …). Nøkkelen er ISO-koden i VB-tabellen, verdien er landnr/valutanr i VB.
    /// Kolonnen med ISO-koden finnes ut fra innholdet (navnet kan variere mellom versjoner): kolonnen med flest koder på
    /// 2 bokstaver (land) eller 3 bokstaver (valuta), og kolonner med ISO i navnet går foran.
    /// Linjer i filen som ikke finnes i VB (f.eks. tom kode), beholdes. Peker de på et nummer som VB har endret, følger de med.
    /// </summary>
    public static class KodemappingFraVb
    {
        private static string T(string tekst, params object[] a) { return Sprak.T(tekst, a); }

        public class Resultat
        {
            public List<string> Linjer = new List<string>();
            public int Antall, Nye, Uendret;
            public List<string> Endret = new List<string>();
            public List<string> Beholdt = new List<string>();
            public List<string> Doble = new List<string>();
        }

        /// <summary>Finner kolonnen med ISO-koden og kolonnen med nummeret. Gir null for kodekolonnen hvis ingen passer.</summary>
        public static void FinnKolonner(DataTable dt, int lengde, string nummerNavn, out DataColumn kode, out DataColumn nummer)
        {
            var rx = new Regex("^[A-Za-z]{" + lengde + "}$");
            kode = null; nummer = null;
            int best = 0; bool bestIso = false;
            foreach (DataColumn c in dt.Columns)
            {
                if (c.DataType != typeof(string)) continue;
                int n = dt.Rows.Cast<DataRow>().Select(r => r[c] as string).Where(s => s != null && rx.IsMatch(s.Trim())).Select(s => s.Trim().ToUpperInvariant()).Distinct().Count();
                if (n == 0) continue;
                bool iso = c.ColumnName.IndexOf("iso", StringComparison.OrdinalIgnoreCase) >= 0;
                if ((iso && !bestIso) || (iso == bestIso && n > best)) { kode = c; best = n; bestIso = iso; }
            }
            if (dt.Columns.Contains(nummerNavn)) nummer = dt.Columns[nummerNavn];
            else nummer = dt.Columns.Cast<DataColumn>().FirstOrDefault(c => c.DataType == typeof(int) || c.DataType == typeof(short) || c.DataType == typeof(byte) || c.DataType == typeof(long));
        }

        /// <summary>Kodene fra VB-tabellen: ISO-kode (store bokstaver) → nummer. Første (laveste nummer) vinner ved like koder.</summary>
        public static List<KeyValuePair<string, string>> Koder(DataTable dt, DataColumn kode, DataColumn nummer, List<string> doble)
        {
            var ut = new List<KeyValuePair<string, string>>();
            var sett = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            foreach (DataRow r in dt.Rows.Cast<DataRow>().OrderBy(r => r[nummer] == DBNull.Value ? long.MaxValue : Convert.ToInt64(r[nummer], CultureInfo.InvariantCulture)))
            {
                string k = (r[kode] as string ?? "").Trim().ToUpperInvariant();
                if (k.Length == 0 || r[nummer] == DBNull.Value) continue;
                string nr = Convert.ToString(r[nummer], CultureInfo.InvariantCulture);
                if (!sett.Add(k)) { doble.Add(k + " (" + nr + ")"); continue; }
                ut.Add(new KeyValuePair<string, string>(k, nr));
            }
            return ut.OrderBy(p => p.Key, StringComparer.Ordinal).ToList();
        }

        /// <summary>Slår sammen den gamle filen med kodene fra VB. Ren funksjon, testes i tests\Test.cs.</summary>
        public static Resultat SlaaSammen(string[] gamle, List<KeyValuePair<string, string>> fraVb, string kilde)
        {
            var res = new Resultat();
            string overskrift = "M3;VB";
            var kommentarer = new List<string>();
            var rader = new List<KeyValuePair<string, string>>();
            bool forste = true;
            foreach (var l in gamle ?? new string[0])
            {
                if (forste) { forste = false; if (l.Trim().Length > 0) overskrift = l.Trim(); continue; }
                string t = l.Trim();
                if (t.Length == 0) continue;
                if (t.StartsWith("#"))
                {
                    if (!t.StartsWith("# Hentet fra Visma Business") && !t.StartsWith("# Ikke i Visma Business")) kommentarer.Add(t);
                    continue;
                }
                var d = t.Split(';');
                if (d.Length < 2) continue;
                rader.Add(new KeyValuePair<string, string>(d[0].Trim(), d[1].Trim()));
            }
            var gammel = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            foreach (var r in rader) if (!gammel.ContainsKey(r.Key)) gammel[r.Key] = r.Value;
            var vb = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            foreach (var p in fraVb) vb[p.Key] = p.Value;

            // Gammelt nummer → nytt nummer, for koder som VB har gitt et annet nummer (brukes for linjene som beholdes)
            var flytt = new Dictionary<string, string>();
            foreach (var r in rader)
            {
                string ny;
                if (r.Key.Length > 0 && vb.TryGetValue(r.Key, out ny) && ny != r.Value && !flytt.ContainsKey(r.Value)) flytt[r.Value] = ny;
            }

            res.Linjer.Add(overskrift);
            res.Linjer.AddRange(kommentarer);
            res.Linjer.Add("# Hentet fra Visma Business " + kilde + " " + DateTime.Now.ToString("dd.MM.yyyy", CultureInfo.InvariantCulture) + ".");
            foreach (var p in fraVb)
            {
                res.Linjer.Add(p.Key + ";" + p.Value);
                res.Antall++;
                string g;
                if (!gammel.TryGetValue(p.Key, out g)) res.Nye++;
                else if (g == p.Value) res.Uendret++;
                else res.Endret.Add(p.Key + ": " + g + " → " + p.Value);
            }
            var behold = rader.Where(r => !vb.ContainsKey(r.Key)).GroupBy(r => r.Key, StringComparer.OrdinalIgnoreCase).Select(g => g.First())
                              .OrderBy(r => r.Key.Length == 0 ? 1 : 0).ThenBy(r => r.Key, StringComparer.Ordinal).ToList();
            if (behold.Count > 0) res.Linjer.Add("# Ikke i Visma Business (beholdt fra før):");
            foreach (var r in behold)
            {
                string verdi = r.Value, ny;
                string navn = r.Key.Length == 0 ? T("(tom verdi)") : r.Key;
                if (flytt.TryGetValue(verdi, out ny)) { res.Endret.Add(navn + ": " + verdi + " → " + ny); verdi = ny; }
                res.Linjer.Add(r.Key + ";" + verdi);
                res.Beholdt.Add(navn + " = " + verdi);
            }
            return res;
        }

        /// <summary>Leser én VB-tabell og skriver kodefilen. Den gamle filen tas vare på som .bak.</summary>
        public static void Oppdater(SqlConnection c, string database, string tabell, string nummerNavn, int lengde, string fil, int timeout)
        {
            var dt = new DataTable();
            using (var cmd = new SqlCommand("SELECT * FROM dbo." + tabell, c) { CommandTimeout = timeout })
            using (var da = new SqlDataAdapter(cmd)) da.Fill(dt);
            DataColumn kode, nummer;
            FinnKolonner(dt, lengde, nummerNavn, out kode, out nummer);
            string navn = Path.GetFileName(fil);
            if (kode == null || nummer == null)
            {
                Logg.Feil(T("{0}: fant ingen kolonne med ISO-koder i dbo.{1}. Kolonnene er: {2}. Filen er ikke endret.", navn, tabell,
                    string.Join(", ", dt.Columns.Cast<DataColumn>().Select(x => x.ColumnName))));
                return;
            }
            var doble = new List<string>();
            var koder = Koder(dt, kode, nummer, doble);
            if (koder.Count == 0) { Logg.Feil(T("{0}: dbo.{1} har ingen rader med ISO-kode. Filen er ikke endret.", navn, tabell)); return; }
            string[] gamle = File.Exists(fil) ? File.ReadAllLines(fil, Encoding.UTF8) : new string[0];
            var res = SlaaSammen(gamle, koder, database + " (dbo." + tabell + "." + nummer.ColumnName + ", ISO-kode fra kolonnen " + kode.ColumnName + ")");
            if (File.Exists(fil)) File.Copy(fil, fil + ".bak", true);
            File.WriteAllText(fil, string.Join("\n", res.Linjer) + "\n", new UTF8Encoding(false));
            Logg.Ok(T("{0}: {1:N0} koder fra dbo.{2} (ISO-kode i kolonnen {3}). {4:N0} nye, {5:N0} endret, {6:N0} uendret. Den gamle filen er lagret som {0}.bak.",
                navn, res.Antall, tabell, kode.ColumnName, res.Nye, res.Endret.Count, res.Uendret));
            foreach (var e in res.Endret.Take(30)) Logg.Info("  " + T("Endret: {0}", e));
            if (res.Endret.Count > 30) Logg.Info("  " + T("… og {0:N0} til", res.Endret.Count - 30));
            foreach (var b in res.Beholdt) Logg.Info("  " + T("Finnes ikke i Visma Business, beholdt: {0}", b));
            if (doble.Count > 0) Logg.Advarsel("  " + T("Samme ISO-kode på flere rader i dbo.{0}, laveste nummer er brukt: {1}", tabell, string.Join(", ", doble)));
        }
    }

    public partial class Motor
    {
        /// <summary>Oppdaterer kodemapping\land.csv og valuta.csv fra Visma Business-databasen (fra 1.70). Leser bare fra databasen.</summary>
        public void HentLandOgValutaFraVb(string kodeMappe)
        {
            using (var c = Vb())
            {
                KodemappingFraVb.Oppdater(c, inn.VbDatabase, "Ctry", "CtryNo", 2, Path.Combine(kodeMappe, "land.csv"), inn.KommandoTimeoutSek);
                KodemappingFraVb.Oppdater(c, inn.VbDatabase, "Cur", "CurNo", 3, Path.Combine(kodeMappe, "valuta.csv"), inn.KommandoTimeoutSek);
            }
        }
    }
}
