using System.Reflection;

// Versjonsnummeret til programmet. Det står ett sted, her, og brukes i vinduet, i exe-filens egenskaper,
// som versjonsmerke på GitHub (v1.0, v1.1 …) og på forsiden av brukerveiledningen.
//
// Regel: Øk desimalen ved hver endring som legges ut (1.0 → 1.1 → 1.2 …).
// Hovedversjonen (1 → 2) økes bare når Tom sier fra.

[assembly: AssemblyTitle("Konverteringsfabrikken")]
[assembly: AssemblyProduct("Konverteringsfabrikken")]
[assembly: AssemblyCompany("Exsitec AS")]
[assembly: AssemblyVersion(Konverteringsfabrikken.Versjon.Nummer + ".0.0")]
[assembly: AssemblyFileVersion(Konverteringsfabrikken.Versjon.Nummer + ".0.0")]

namespace Konverteringsfabrikken
{
    public static class Versjon
    {
        public const string Nummer = "1.100";

        /// <summary>Versjonsmerket på GitHub, for eksempel v1.0.</summary>
        public static string Tag { get { return "v" + Nummer; } }
    }
}
