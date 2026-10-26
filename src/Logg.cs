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

    /// <summary>Skriver rader som feilet til CSV, slik at de kan rettes og kjøres på nytt.</summary>
    public class FeilFil : IDisposable
    {
        private StreamWriter w;
        private readonly string sti;
        public int Antall { get; private set; }
        public string Sti { get { return sti; } }

        public FeilFil(string stegId)
        {
            sti = Path.Combine(Logg.Mappe ?? ".", string.Format("feil_{0}_{1:yyyyMMdd_HHmmss}.csv", stegId, DateTime.Now));
        }

        public void Skriv(string nokkel, string melding, string rad)
        {
            if (w == null)
            {
                w = new StreamWriter(sti, false, new UTF8Encoding(true));
                w.WriteLine(Sprak.T("Nokkel;Feil;Kilderad"));
            }
            Antall++;
            w.WriteLine("{0};{1};{2}", Rens(nokkel), Rens(melding), Rens(rad));
        }

        private static string Rens(string s) { return "\"" + (s ?? "").Replace("\"", "\"\"").Replace("\r", " ").Replace("\n", " ") + "\""; }

        public void Dispose() { if (w != null) w.Dispose(); }
    }
}
