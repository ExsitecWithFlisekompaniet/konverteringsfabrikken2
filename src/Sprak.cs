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

        private static string kildesystem;

        /// <summary>Fra 1.102: navnet på et eget Fra system (f.eks. On Property). Når det er satt, står det i stedet for «M3» i alle
        /// tekster fra <see cref="T"/> og <see cref="Velg"/>. null = M3, M3 (fil) eller malprosjektet (tekstene som før).
        /// Settes av HovedVindu når prosjektet åpnes, og nulles når prosjektvalget vises.</summary>
        public static string Kildesystem
        {
            get { return kildesystem; }
            set { kildesystem = string.IsNullOrWhiteSpace(value) ? null : value.Trim(); }
        }

        /// <summary>Navnet på kildesystemet slik det vises: <see cref="Kildesystem"/>, ellers «M3».</summary>
        public static string KildeNavn { get { return kildesystem ?? "M3"; } }

        /// <summary>Tekster der «M3» betyr selve valget M3 i listen over Fra system, ikke kildesystemet i prosjektet. De byttes ikke.</summary>
        internal static readonly HashSet<string> BeholdM3 = new HashSet<string>(StringComparer.Ordinal)
        {
            "M3 (fil)",
            "Systemet det konverteres fra. M3 henter data med SQL eller fra fil per steg. M3 (fil) henter alle steg fra filer (CSV eller Excel) i Kundefiler, uten SQL mot M3. Valget gjelder bare dette prosjektet.",
            "Systemet det konverteres fra. Foreløpig kan bare M3 velges.",
            "{0} er innebygd og lagres ikke herfra. Endringer i M3-mappingen gjøres i malen i programmappen.",
            "Lagrer kildedelen av mappingen i dette prosjektet (kolonnene fra kildesystemet, spørringene, avstemmingen og kodemappingen) i Fra system i programmappen, så neste prosjekt fra MAL kan velge det. Gjelder bare egne Fra system, ikke M3.",
            "Dette er et malprosjekt uten Fra system. Mappingen har bare Visma Business-siden (alle feltene), og stegene kan ikke kjøres her.\nLag et nytt prosjekt med «Kopier fra eksisterende» og dette prosjektet, og velg Fra system der: M3, M3 (fil), et lagret system eller et nytt.",
            "SQL eller fil per steg: som M3, med egen SQL-tilkobling og spørringer, eller fil per steg. Bare fil: alle steg hentes fra filer i Kundefiler, uten SQL."
        };

        // «M3» som eget ord: ikke M3FIL, PrM3b, M3BE eller plassholderen {M3}
        private static readonly System.Text.RegularExpressions.Regex M3Ord = new System.Text.RegularExpressions.Regex(@"(?<![\p{L}\p{N}_{])M3(?![\p{L}\p{N}_}])");

        /// <summary>Bytter «M3» med <see cref="Kildesystem"/> når det er satt.</summary>
        public static string ByttKilde(string tekst)
        {
            if (kildesystem == null || string.IsNullOrEmpty(tekst)) return tekst;
            return M3Ord.Replace(tekst, kildesystem.Replace("$", "$$"));
        }

        /// <summary>Teksten på valgt språk. Med argumenter brukes string.Format med språkets tallformat.
        /// Fra 1.102 står navnet på et eget Fra system i stedet for «M3» (<see cref="Kildesystem"/>); argumentene byttes ikke.</summary>
        public static string T(string norsk, params object[] args)
        {
            string t = Hent(norsk, indeks);
            if (kildesystem != null && norsk != null && !BeholdM3.Contains(norsk)) t = ByttKilde(t);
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
            if (indeks == 0 || oversettelser == null) return ByttKilde(norsk);
            Dictionary<string, string> d;
            string t;
            if (oversettelser.TryGetValue(Kode, out d) && d != null && d.TryGetValue(felt, out t) && !string.IsNullOrEmpty(t)) return ByttKilde(t);
            return ByttKilde(norsk);
        }
    }
}
