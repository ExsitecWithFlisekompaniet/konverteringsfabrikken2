using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace Konverteringsfabrikken
{
    /// <summary>
    /// Språkene i programmet: norsk, svensk, dansk og engelsk. Valgt språk lagres i innstillinger.json ("Sprak") og brukes ved neste oppstart.
    ///
    /// Alle tekster i grensesnittet, loggen og feilmeldingene går gjennom <see cref="T"/>. Nøkkelen er den norske teksten, så koden er lett
    /// å lese, og oversettelsene ligger i SprakTekster.cs. En tekst som mangler der, vises på norsk. Testene sjekker at alle tekster
    /// som brukes med T("…") i koden, finnes på alle fire språk med de samme {0}-plassholderne.
    /// </summary>
    public static partial class Sprak
    {
        public static readonly string[] Koder = { "no", "sv", "da", "en" };
        public static readonly string[] Navn = { "Norsk", "Svenska", "Dansk", "English" };
        private static readonly string[] Kulturer = { "nb-NO", "sv-SE", "da-DK", "en-GB" };

        private static int indeks;
        private static CultureInfo kultur = Lag(0);
        private static readonly Dictionary<string, string[]> tekster = new Dictionary<string, string[]>(StringComparer.Ordinal);

        static Sprak() { LeggInnTekster(); }

        /// <summary>0 = norsk, 1 = svensk, 2 = dansk, 3 = engelsk.</summary>
        public static int Indeks { get { return indeks; } }
        public static string Kode { get { return Koder[indeks]; } }
        /// <summary>Tall og datoer formateres etter valgt språk (for eksempel 1 234 på norsk og 1,234 på engelsk).</summary>
        public static CultureInfo Kultur { get { return kultur; } }

        /// <summary>Velger språk. Ukjent eller tom kode gir norsk.</summary>
        public static void Sett(string kode)
        {
            int i = Array.IndexOf(Koder, (kode ?? "").Trim().ToLowerInvariant());
            indeks = i < 0 ? 0 : i;
            kultur = Lag(indeks);
        }

        private static CultureInfo Lag(int i)
        {
            try { return CultureInfo.GetCultureInfo(Kulturer[i]); }
            catch (CultureNotFoundException) { return CultureInfo.InvariantCulture; }
        }

        /// <summary>Teksten på valgt språk. Med argumenter brukes string.Format med språkets tallformat.</summary>
        public static string T(string norsk, params object[] args)
        {
            string t = Hent(norsk, indeks);
            if (args == null || args.Length == 0) return t;
            return string.Format(kultur, t, args);
        }

        /// <summary>Teksten på et bestemt språk (indeks som i <see cref="Koder"/>).</summary>
        public static string Hent(string norsk, int sprak)
        {
            string[] t;
            if (norsk == null) return "";
            if (sprak > 0 && tekster.TryGetValue(norsk, out t) && !string.IsNullOrEmpty(t[sprak - 1])) return t[sprak - 1];
            return norsk;
        }

        public static bool Finnes(string norsk) { return tekster.ContainsKey(norsk); }
        public static IEnumerable<string> AlleNokler { get { return tekster.Keys; } }

        /// <summary>Filnavnet til brukerveiledningen på et språk. Den norske heter Brukerveiledning.pdf som før.</summary>
        public static string VeiledningFil(string kode)
        {
            return kode == "no" || string.IsNullOrEmpty(kode) ? "Brukerveiledning.pdf" : "Brukerveiledning_" + kode + ".pdf";
        }

        /// <summary>Legger inn én tekst: norsk (nøkkelen), svensk, dansk og engelsk.</summary>
        private static void L(string no, string sv, string da, string en)
        {
            if (tekster.ContainsKey(no)) throw new InvalidOperationException("Teksten finnes to ganger i SprakTekster.cs: " + no);
            tekster[no] = new[] { sv, da, en };
        }

        /// <summary>Velger oversettelse fra en ordbok med språkkoder (fra mapping-filene). Mangler språket, brukes den norske teksten.</summary>
        public static string Velg(string norsk, Dictionary<string, Dictionary<string, string>> oversettelser, string felt)
        {
            if (indeks == 0 || oversettelser == null) return norsk;
            Dictionary<string, string> d;
            string t;
            if (oversettelser.TryGetValue(Kode, out d) && d != null && d.TryGetValue(felt, out t) && !string.IsNullOrEmpty(t)) return t;
            return norsk;
        }
    }
}
