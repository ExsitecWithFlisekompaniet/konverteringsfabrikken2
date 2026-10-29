using System;
using System.IO;
using System.Text;

namespace Konverteringsfabrikken
{
    public static class Logg
    {
        private static readonly object laas = new object();
        public static string Mappe;
        public static string Fil;
        public static event Action<string> NyLinje;

        public static void Start(string mappe)
        {
            Mappe = mappe;
            Directory.CreateDirectory(mappe);
            Fil = Path.Combine(mappe, "KF_" + DateTime.Now.ToString("yyyyMMdd_HHmmss") + ".log");
        }

        public static void Info(string tekst) { Skriv(Sprak.T("INFO"), tekst); }
        public static void Advarsel(string tekst) { Skriv(Sprak.T("ADVAR"), tekst); }
        public static void Feil(string tekst) { Skriv(Sprak.T("FEIL"), tekst); }
        public static void Ok(string tekst) { Skriv("OK", tekst); }

        private static void Skriv(string niva, string tekst)
        {
            string linje = string.Format("{0:HH:mm:ss} {1,-5} {2}", DateTime.Now, niva, tekst);
            lock (laas)
            {
                if (Fil != null) File.AppendAllText(Fil, linje + Environment.NewLine, Encoding.UTF8);
            }
            var h = NyLinje;
            if (h != null) h(linje);
        }
    }

    /// <summary>Skriver rader som feilet til CSV, slik at de kan rettes og kjøres på nytt (fra 1.33).
    /// De fire første kolonnene er Rad (radnummer i kilden), Nøkkel, Feil og Felt (mapping-linjen som feilet, «M3-felt → VB-felt»).
    /// Deretter kommer hele kilderaden med ett felt per kolonne og M3-kolonnenavnene som overskrifter,
    /// så filen kan åpnes ryddig i Excel, rettes og brukes som importfil med Fil/SQL.
    /// Filer fra før 1.33 har bare Nøkkel;Feil;Kilderad, der kilderaden er «KOL=verdi | KOL=verdi»; <see cref="FeilRapport"/> leser begge.</summary>
    public class FeilFil : IDisposable
    {
        public const int FasteKolonner = 4;
        private StreamWriter w;
        private readonly string sti;
        public int Antall { get; private set; }
        public string Sti { get { return sti; } }

        public FeilFil(string stegId)
        {
            sti = Path.Combine(Logg.Mappe ?? ".", string.Format("feil_{0}_{1:yyyyMMdd_HHmmss}.csv", stegId, DateTime.Now));
        }

        /// <summary>Skriver én rad som feilet. <paramref name="rad"/> er kilderaden (M3 eller importfilen).</summary>
        public void Skriv(int radNr, string nokkel, string melding, string felt, System.Data.IDataRecord rad)
        {
            if (w == null)
            {
                w = new StreamWriter(sti, false, new UTF8Encoding(true));
                var sb = new StringBuilder(Sprak.T("Rad;Nøkkel;Feil;Felt"));
                for (int i = 0; i < rad.FieldCount; i++) sb.Append(';').Append(Rens(rad.GetName(i)));
                w.WriteLine(sb.ToString());
            }
            Antall++;
            var linje = new StringBuilder();
            linje.Append(radNr).Append(';').Append(Rens(nokkel)).Append(';').Append(Rens(melding)).Append(';').Append(Rens(felt));
            for (int i = 0; i < rad.FieldCount; i++)
                linje.Append(';').Append(Rens(Transformasjoner.Tekst(rad.GetValue(i)).Trim()));
            w.WriteLine(linje.ToString());
        }

        private static string Rens(string s) { return "\"" + (s ?? "").Replace("\"", "\"\"").Replace("\r", " ").Replace("\n", " ") + "\""; }

        public void Dispose() { if (w != null) w.Dispose(); }
    }
}
