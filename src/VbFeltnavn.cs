using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

namespace Konverteringsfabrikken
{
    /// <summary>Feltnavnene i Visma Business slik brukerne ser dem (for eksempel «Kundenr» for Actor.CustNo), på norsk, svensk,
    /// dansk og engelsk. Leses fra konfig\vb_feltnavn.csv: Tabell;Felt;no;sv;da;en. Tabell * er kontrollkolonnene, som finnes i alle tabeller.
    /// Navnene er hentet fra doc.visma.net (Visma Business 20.00) for alle språkene. Flere felt kan legges til i filen.</summary>
    public class VbFeltnavn
    {
        private readonly Dictionary<string, string[]> navn = new Dictionary<string, string[]>(StringComparer.OrdinalIgnoreCase);

        public static string Fil { get { return Path.Combine(Program.Rot, "konfig", "vb_feltnavn.csv"); } }

        public int Antall { get { return navn.Count; } }

        /// <summary>Leser filen. Mangler den eller kan den ikke leses, blir listen tom, og navnekolonnen står tom.</summary>
        public static VbFeltnavn Les(string fil)
        {
            var v = new VbFeltnavn();
            if (string.IsNullOrEmpty(fil) || !File.Exists(fil)) return v;
            try
            {
                bool forste = true;
                foreach (var raa in File.ReadAllLines(fil, Encoding.UTF8))
                {
                    string linje = raa.Trim().TrimStart('﻿');
                    if (linje.Length == 0 || linje.StartsWith("#")) continue;
                    var d = linje.Split(';');
                    if (forste) { forste = false; if (d[0].Equals("Tabell", StringComparison.OrdinalIgnoreCase)) continue; }
                    if (d.Length < 3) continue;
                    var tekster = new string[Sprak.Koder.Length];
                    for (int i = 0; i < tekster.Length; i++) tekster[i] = d.Length > i + 2 ? d[i + 2].Trim() : "";
                    v.navn[d[0].Trim() + "|" + d[1].Trim()] = tekster;
                }
            }
            catch (IOException) { }
            catch (UnauthorizedAccessException) { }
            return v;
        }

        /// <summary>Navnet på feltet på valgt språk. Finnes ikke feltet i tabellen, prøves kontrollkolonnene (*).
        /// Mangler oversettelsen, brukes det norske navnet. Ukjent felt gir tom tekst.</summary>
        public string Navn(string tabell, string felt)
        {
            return Navn(tabell, felt, Sprak.Indeks);
        }

        public string Navn(string tabell, string felt, int sprak)
        {
            if (string.IsNullOrWhiteSpace(felt)) return "";
            string[] t;
            if (!navn.TryGetValue((tabell ?? "").Trim() + "|" + felt.Trim(), out t) && !navn.TryGetValue("*|" + felt.Trim(), out t)) return "";
            string s = sprak >= 0 && sprak < t.Length ? t[sprak] : "";
            return s.Length > 0 ? s : t[0];
        }
    }
}
