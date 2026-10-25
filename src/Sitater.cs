using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;

namespace Konverteringsfabrikken
{
    /// <summary>Dagens sitat: et tilfeldig sitat fra konfig\sitater.txt hver gang programmet startes, aldri det samme to ganger på rad.</summary>
    public static class Sitater
    {
        public class Sitat
        {
            public string Tekst, Hvem;
            public override string ToString() { return "«" + Tekst + "» – " + Hvem; }
        }

        public static List<Sitat> Les(string fil)
        {
            var liste = new List<Sitat>();
            if (!File.Exists(fil)) return liste;
            foreach (var raa in File.ReadAllLines(fil, Encoding.UTF8))
            {
                string linje = raa.Trim();
                if (linje.Length == 0 || linje.StartsWith("#")) continue;
                int i = linje.LastIndexOf('|');
                if (i <= 0 || i == linje.Length - 1) continue;
                liste.Add(new Sitat { Tekst = linje.Substring(0, i).Trim(), Hvem = linje.Substring(i + 1).Trim() });
            }
            return liste;
        }

        /// <summary>Velger et tilfeldig sitat som ikke er det samme som forrige gang. Forrige valg huskes i filen husk.</summary>
        public static Sitat Velg(List<Sitat> liste, string husk, Random tilfeldig)
        {
            if (liste == null || liste.Count == 0) return null;
            string forrige = null;
            try { if (File.Exists(husk)) forrige = File.ReadAllText(husk, Encoding.UTF8).Trim(); } catch (Exception) { }
            var kandidater = liste.Where(s => s.Tekst != forrige).ToList();
            if (kandidater.Count == 0) kandidater = liste;
            var valgt = kandidater[tilfeldig.Next(kandidater.Count)];
            try { File.WriteAllText(husk, valgt.Tekst, Encoding.UTF8); } catch (Exception) { }
            return valgt;
        }
    }
}
