using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace Konverteringsfabrikken
{
    /// <summary>Én linje i vinduet Se/Endre mapping: Visma Business-felt, M3-felt (eller #sekvens), fast verdi og transformasjon.
    /// Original er kolonnen linjen ble lest fra, så merknaden beholdes når linjen lagres.</summary>
    public class MappingLinje
    {
        public string Maal { get; set; }
        public string M3 { get; set; }
        /// <summary>Fra 1.94: Fast verdi (Konstant). Er den fylt ut, skrives den til feltet i stedet for M3-feltet, uten transformasjon.</summary>
        public string FastVerdi { get; set; }
        public string Transform { get; set; }
        public KolonneDef Original { get; set; }
        /// <summary>Fra 1.96: hvilken Importfil-kolonne M3 står i (1 = hovedfilen). Bare når steget har flere filer.</summary>
        public int FilNr { get; set; }
        /// <summary>Fra 1.96: linjen har felt i mer enn én Importfil-kolonne (feil).</summary>
        public bool FlereFiler { get; set; }

        public MappingLinje() { FilNr = 1; }

        public bool ErTom
        {
            get { return string.IsNullOrWhiteSpace(Maal) && string.IsNullOrWhiteSpace(M3) && string.IsNullOrWhiteSpace(FastVerdi) && string.IsNullOrWhiteSpace(Transform); }
        }
    }

    /// <summary>Logikken bak vinduet Se/Endre mapping, uten grensesnitt, så den kan testes.
    /// M3-kolonnen viser kolonnenavnet (Kilde) eller #max / #tall for fortløpende nummer (Sekvens). Fra 1.94 står den faste
    /// verdien (Konstant) i en egen kolonne, Fast verdi; =verdi i M3-kolonnen gir fortsatt en fast verdi.</summary>
    public static class MappingRedigering
    {
        /// <summary>Antall tomme linjer som alltid står nederst i vinduet.</summary>
        public const int LedigeLinjer = 5;

        private static string T(string tekst, params object[] a) { return Sprak.T(tekst, a); }

        /// <summary>Teksten i M3-kolonnen for en kolonne i mappingen.</summary>
        public static string M3Tekst(KolonneDef k)
        {
            if (k.Konstant != null) return "=" + k.Konstant;
            if (!string.IsNullOrEmpty(k.Sekvens)) return "#" + k.Sekvens;
            return k.Kilde ?? "";
        }

        /// <summary>Teksten i M3-kolonnen i vinduet fra 1.94: kolonnenavnet eller #sekvens. Den faste verdien står i egen kolonne.</summary>
        public static string M3Felt(KolonneDef k)
        {
            if (!string.IsNullOrEmpty(k.Sekvens)) return "#" + k.Sekvens;
            return k.Kilde ?? "";
        }

        public static List<MappingLinje> Linjer(StegDef s)
        {
            return (s.AlleKolonner ?? s.Kolonner).Select(k => new MappingLinje { Maal = k.Maal, M3 = M3Felt(k), FastVerdi = k.Konstant, Transform = k.Transform, Original = k,
                FilNr = k.FilNr.HasValue && k.FilNr.Value > 1 && !string.IsNullOrEmpty(k.Kilde) ? k.FilNr.Value : 1 }).ToList();
        }

        /// <summary>Gjør linjene om til kolonner. Tomme linjer hoppes over. Feil (manglende felt, dobbelt mappet felt,
        /// ugyldig sekvens) legges i feil, med linjenummer slik det vises i vinduet.</summary>
        public static List<KolonneDef> Bygg(IList<MappingLinje> linjer, List<string> feil)
        {
            var resultat = new List<KolonneDef>();
            var brukt = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            for (int i = 0; i < linjer.Count; i++)
            {
                var l = linjer[i];
                if (l.ErTom) continue;
                int nr = i + 1;
                string maal = (l.Maal ?? "").Trim();
                string m3 = (l.M3 ?? "").Trim();
                string transform = (l.Transform ?? "").Trim();
                string fast = (l.FastVerdi ?? "").Trim();
                if (maal.Length == 0) { feil.Add(T("Linje {0}: feltet i Visma Business mangler.", nr)); continue; }
                if (!brukt.Add(maal)) { feil.Add(T("Linje {0}: «{1}» er mappet mer enn én gang.", nr, maal)); continue; }
                if (l.FlereFiler) { feil.Add(T("Linje {0}: «{1}» har felt i mer enn én Importfil-kolonne. Bruk bare én fil per linje.", nr, maal)); continue; }
                var k = new KolonneDef { Maal = maal, Transform = transform.Length > 0 ? transform : null, Merknad = l.Original != null ? l.Original.Merknad : null };
                if (fast.Length > 0)
                {
                    // Fra 1.94: Fast verdi går foran M3-feltet. Kolonnenavnet beholdes, så det brukes igjen når Fast verdi tømmes.
                    // En sekvens (#max) eller =verdi i M3-kolonnen gjelder ikke da.
                    k.Konstant = fast;
                    if (m3.Length > 0 && !m3.StartsWith("=") && !m3.StartsWith("#")) k.Kilde = m3;
                }
                else if (m3.StartsWith("="))
                    k.Konstant = m3.Substring(1).Trim();
                else if (m3.StartsWith("#"))
                {
                    string sek = m3.Substring(1).Trim();
                    long tall;
                    if (!sek.Equals("max", StringComparison.OrdinalIgnoreCase) && !long.TryParse(sek, System.Globalization.NumberStyles.Integer, System.Globalization.CultureInfo.InvariantCulture, out tall))
                    { feil.Add(T("Linje {0}: «{1}» er ikke en gyldig sekvens. Skriv #max eller et heltall, f.eks. #1000.", nr, m3)); continue; }
                    k.Sekvens = sek.Equals("max", StringComparison.OrdinalIgnoreCase) ? "max" : sek;
                }
                else if (m3.Length > 0)
                {
                    // Fra 1.95: flere felt med #, f.eks. OKCUA1#OKCUA2. Ingen tomme felt mellom skilletegnene.
                    if (m3.IndexOf(KolonneDef.FeltSkille) >= 0 && m3.Split(KolonneDef.FeltSkille).Any(d => d.Trim().Length == 0))
                    { feil.Add(T("Linje {0}: «{1}» har et tomt felt. Skriv feltene med # mellom, f.eks. OKCUA1#OKCUA2.", nr, m3)); continue; }
                    k.Kilde = m3.IndexOf(KolonneDef.FeltSkille) >= 0 ? string.Join(KolonneDef.FeltSkille.ToString(), m3.Split(KolonneDef.FeltSkille).Select(d => d.Trim())) : m3;
                }
                else if (transform.Length == 0)
                    k.Merknad = l.Original != null ? l.Original.Merknad : null; // felt som ikke er mappet (fra 1.83): lagres med bare Maal
                else { feil.Add(T("Linje {0}: «{1}» mangler felt i M3-kolonnen (kolonnenavn eller #max) eller fast verdi.", nr, maal)); continue; }
                if (!string.IsNullOrEmpty(k.Kilde) && l.FilNr > 1) k.FilNr = l.FilNr;   // fra 1.96: feltet hentes fra en tilleggsfil
                resultat.Add(k);
            }
            if (!resultat.Any(KolonneDef.ErMappet) && feil.Count == 0) feil.Add(T("Mappingen må ha minst én linje."));
            return resultat;
        }

        /// <summary>Kolonner (Kilde) som ikke står i spørringen. Sammenligner hele ord uten hensyn til store og små bokstaver,
        /// så både «OKCUNO», «l.OBORNO» og aliaset «Konto» i «EAAITM AS Konto» regnes som funnet.</summary>
        public static List<string> ManglerISql(List<KolonneDef> kolonner, string kildeSql)
        {
            string sql = kildeSql ?? "";
            return kolonner.SelectMany(KolonneDef.Kilder).Distinct(StringComparer.OrdinalIgnoreCase)
                .Where(k => !Regex.IsMatch(sql, "(?<![A-Za-z0-9_])" + Regex.Escape(k) + "(?![A-Za-z0-9_])", RegexOptions.IgnoreCase)).ToList();
        }

        /// <summary>Legger M3-kolonner som mangler, inn i SELECT-listen i spørringen, rett før FROM på øverste nivå.
        /// <para>Én tabell: kolonnen legges inn som den er. Flere tabeller (JOIN/APPLY): kolonnen får forkortelsen til tabellen
        /// der de andre kolonnene i SELECT har samme to første bokstaver (M3-kolonner i samme tabell har samme forstavelse,
        /// for eksempel m.IDSUNO → m.IDCUA3). Hentes det fra en indre spørring (FROM (SELECT …) t med t.* i SELECT),
        /// legges kolonnen inn i den indre spørringen.</para>
        /// Kolonner som ikke kan plasseres sikkert (ukjent forstavelse ved flere tabeller, tabell som selv er en underspørring,
        /// eller navn som ikke er et vanlig kolonnenavn), legges i ikkeLagtTil og må legges inn for hånd.</summary>
        public static string LeggTilISelect(string kildeSql, IEnumerable<string> kolonner, List<string> lagtTil, List<string> ikkeLagtTil)
        {
            string sql = kildeSql ?? "";
            foreach (var k in kolonner)
            {
                string ny = null;
                if (Regex.IsMatch(k ?? "", "^[A-Za-z_][A-Za-z0-9_]*$")) ny = LeggTilEn(sql, k);
                if (ny == null) ikkeLagtTil.Add(k);
                else { sql = ny; lagtTil.Add(k); }
            }
            return sql;
        }

        /// <summary>Dybde i parenteser for hvert tegn. -1 = inne i en tekst ('…'), [navn] eller kommentar.</summary>
        private static int[] Dybde(string sql)
        {
            var d = new int[sql.Length];
            int n = 0;
            for (int i = 0; i < sql.Length; i++)
            {
                char c = sql[i];
                if (c == '\'')
                {
                    int j = i + 1;
                    while (j < sql.Length && !(sql[j] == '\'' && (j + 1 >= sql.Length || sql[j + 1] != '\''))) j += sql[j] == '\'' ? 2 : 1;
                    for (int x = i; x <= Math.Min(j, sql.Length - 1); x++) d[x] = -1;
                    i = j; continue;
                }
                if (c == '[')
                {
                    int j = sql.IndexOf(']', i); if (j < 0) j = sql.Length - 1;
                    for (int x = i; x <= j; x++) d[x] = -1;
                    i = j; continue;
                }
                if (c == '-' && i + 1 < sql.Length && sql[i + 1] == '-')
                {
                    int j = sql.IndexOf('\n', i); if (j < 0) j = sql.Length - 1;
                    for (int x = i; x <= j; x++) d[x] = -1;
                    i = j; continue;
                }
                if (c == '(') { d[i] = n; n++; continue; }
                if (c == ')') { n--; d[i] = n; continue; }
                d[i] = n;
            }
            return d;
        }

        /// <summary>Første forekomst av ordet på gitt dybde fra og med start, eller -1.</summary>
        private static int FinnOrd(string sql, int[] d, string ord, int start, int dybde)
        {
            foreach (Match m in Regex.Matches(sql, "(?<![A-Za-z0-9_])" + ord + "(?![A-Za-z0-9_])", RegexOptions.IgnoreCase))
                if (m.Index >= start && d[m.Index] == dybde) return m.Index;
            return -1;
        }

        private static string LeggTilEn(string sql, string kolonne)
        {
            var d = Dybde(sql);
            int sel = FinnOrd(sql, d, "SELECT", 0, 0);
            if (sel < 0) return null;
            int fra = FinnOrd(sql, d, "FROM", sel + 6, 0);
            if (fra < 0) return null;
            string liste = sql.Substring(sel + 6, fra - sel - 6);
            int slutt = sql.Length;
            foreach (var ord in new[] { "WHERE", "GROUP", "ORDER", "HAVING", "UNION" })
            {
                int i = FinnOrd(sql, d, ord, fra + 4, 0);
                if (i >= 0 && i < slutt) slutt = i;
            }
            string fraDel = sql.Substring(fra + 4, slutt - fra - 4);
            bool stjerne = Regex.IsMatch(liste, "(^|[\\s,.])\\*\\s*(,|$)");

            // FROM (SELECT …) t med t.* i SELECT: legg kolonnen inn i den indre spørringen
            string fraTrim = fraDel.TrimStart();
            if (fraTrim.StartsWith("("))
            {
                if (!stjerne) return null;
                int start = fra + 4 + (fraDel.Length - fraTrim.Length);
                int lukk = -1;
                for (int i = start + 1; i < sql.Length; i++) if (sql[i] == ')' && d[i] == d[start]) { lukk = i; break; }
                if (lukk < 0) return null;
                string indre = LeggTilEn(sql.Substring(start + 1, lukk - start - 1), kolonne);
                if (indre == null) return null;
                return sql.Substring(0, start + 1) + indre + sql.Substring(lukk);
            }
            if (stjerne && liste.Trim() == "*") return sql;

            bool flereTabeller = FinnOrd(sql, d, "JOIN", fra + 4, 0) >= 0 && FinnOrd(sql, d, "JOIN", fra + 4, 0) < slutt
                || FinnOrd(sql, d, "APPLY", fra + 4, 0) >= 0 && FinnOrd(sql, d, "APPLY", fra + 4, 0) < slutt
                || fraDel.Contains(",");
            string forstavelse = kolonne.Length >= 2 ? kolonne.Substring(0, 2) : kolonne;
            var aliaser = Regex.Matches(liste, "(?<![A-Za-z0-9_])([A-Za-z_][A-Za-z0-9_]*)\\.([A-Za-z_][A-Za-z0-9_]*)").Cast<Match>()
                .Where(m => m.Groups[2].Value.StartsWith(forstavelse, StringComparison.OrdinalIgnoreCase))
                .Select(m => m.Groups[1].Value).Distinct(StringComparer.OrdinalIgnoreCase).ToList();
            string ledd;
            if (aliaser.Count == 1)
            {
                // Tabellen må være en vanlig tabell, ikke en underspørring eller APPLY: «) a» eller «) AS a»
                if (Regex.IsMatch(fraDel, "\\)\\s*(AS\\s+)?" + Regex.Escape(aliaser[0]) + "(?![A-Za-z0-9_])", RegexOptions.IgnoreCase)) return null;
                ledd = aliaser[0] + "." + kolonne;
            }
            else if (aliaser.Count == 0 && !flereTabeller) ledd = kolonne;
            else return null;

            int ende = fra;
            while (ende > sel + 6 && char.IsWhiteSpace(sql[ende - 1])) ende--;
            return sql.Substring(0, ende) + ", " + ledd + " " + sql.Substring(fra);
        }

        /// <summary>Ting som bør sjekkes før lagring, men som ikke stopper den: kolonner som ikke står i M3-spørringen
        /// (eller ikke finnes i importfilen), og nøkkelfelt som ikke lenger er mappet.</summary>
        public static List<string> Advarsler(StegDef s, List<KolonneDef> kolonner, string kildeSql, bool fraFil, IList<string> filKolonner)
        {
            return Advarsler(s, kolonner, kildeSql, fraFil, filKolonner == null ? null : new List<IList<string>> { filKolonner }, null);
        }

        /// <summary>Fra 1.96: med flere filer sjekkes hvert felt mot overskriftene i filen det står i (FilNr). En fil som ikke kan leses (null), sjekkes ikke.</summary>
        public static List<string> Advarsler(StegDef s, List<KolonneDef> kolonner, string kildeSql, bool fraFil, IList<IList<string>> filKolonner, IList<string> filNavn)
        {
            var adv = new List<string>();
            if (fraFil)
            {
                if (filKolonner != null)
                {
                    for (int f = 0; f < filKolonner.Count; f++)
                    {
                        if (filKolonner[f] == null) continue;
                        var finnes = new HashSet<string>(filKolonner[f], StringComparer.OrdinalIgnoreCase);
                        int nr = f + 1;
                        var mangler = kolonner.Where(k => (k.FilNr ?? 1) == nr || (filKolonner.Count == 1 && nr == 1))
                            .SelectMany(KolonneDef.Kilder).Distinct(StringComparer.OrdinalIgnoreCase).Where(k => !finnes.Contains(k)).ToList();
                        if (mangler.Count == 0) continue;
                        if (filKolonner.Count == 1) adv.Add(T("Disse kolonnene finnes ikke i importfilen: {0}", string.Join(", ", mangler)));
                        else adv.Add(T("Disse kolonnene finnes ikke i importfil {0} ({1}): {2}", nr, filNavn != null && f < filNavn.Count ? filNavn[f] : "", string.Join(", ", mangler)));
                    }
                }
            }
            else
            {
                var mangler = ManglerISql(kolonner, kildeSql);
                if (mangler.Count > 0) adv.Add(T("Disse kolonnene kunne ikke legges inn i M3-spørringen (KildeSql) automatisk og må legges til i SELECT for hånd: {0}", string.Join(", ", mangler)));
            }
            var mappet = new HashSet<string>(kolonner.Where(KolonneDef.ErMappet).Select(k => k.Maal), StringComparer.OrdinalIgnoreCase);
            var nokler = (s.Nokkel ?? new List<string>()).Where(n => !mappet.Contains(n)).ToList();
            if (nokler.Count > 0) adv.Add(T("Nøkkelfeltet er ikke mappet: {0}", string.Join(", ", nokler)));
            return adv;
        }
    }

    /// <summary>Vinduet Se/Endre mapping for ett importsteg: en tabell med Visma Business-felt, M3-felt (eller importfil)
    /// og transformasjon, der alt kan redigeres. Nederst står det alltid fem ledige linjer. Lagre skriver til mapping-filen.</summary>
    public class MappingVindu : Form
    {
        private readonly ToolTip tips = new ToolTip { AutoPopDelay = 30000, ShowAlways = true };
        private readonly StegDef steg;
        private readonly string fil;
        private readonly bool fraFil;
        private readonly string importFil;
        /// <summary>Fra 1.96: alle importfilene (hovedfilen først). Én Importfil-kolonne per fil.</summary>
        private readonly List<string> importFiler;
        private readonly List<string> filKolonner = new List<string>();
        private readonly DataGridView grid;
        private readonly TextBox tbSql;
        private readonly VbFeltnavn feltnavn;
        private readonly Func<Dictionary<string, MaalKolonne>> hentSkjema;
        private bool fyller;

        public bool Lagret { get; private set; }

        private static string T(string tekst, params object[] a) { return Sprak.T(tekst, a); }

        public MappingVindu(StegDef s, string mappingFil, bool fraFil, string importFil) : this(s, mappingFil, fraFil, new List<string> { importFil ?? "" }, null) { }

        /// <param name="importFiler">Importfilene (hovedfilen først). Fra 1.96 får hver fil sin egen Importfil-kolonne.</param>
        /// <param name="hentSkjema">Fra 1.95: leser kolonnene i måltabellen i Visma Business, så flere felt (A#B) til et felt
        /// som ikke er tekst stoppes ved lagring. Null = sjekkes ikke her (Visma NXT; motoren sjekker ved kjøring).</param>
        public MappingVindu(StegDef s, string mappingFil, bool fraFil, IList<string> importFiler, Func<Dictionary<string, MaalKolonne>> hentSkjema)
        {
            this.hentSkjema = hentSkjema;
            steg = s;
            fil = mappingFil;
            this.fraFil = fraFil;
            this.importFiler = (importFiler == null || importFiler.Count == 0 ? new List<string> { "" } : importFiler.Select(f => f ?? "").ToList());
            if (!fraFil) this.importFiler = new List<string> { "" };
            this.importFil = this.importFiler[0];
            Text = T("Se/Endre mapping – {0}", s.KnappTekst);
            Font = Tema.Skrift(9f);
            BackColor = Tema.Flate;
            StartPosition = FormStartPosition.CenterParent;
            Size = new Size(Math.Min(1040 + 180 * (this.importFiler.Count - 1), Screen.PrimaryScreen.WorkingArea.Width), 740);
            MinimumSize = new Size(640, 460);
            MinimizeBox = false;
            ShowInTaskbar = false;

            string kilde = fraFil ? T("filen {0}", this.importFil.Length == 0 ? T("(ikke valgt)") : string.Join(" + ", this.importFiler.Select(f => Path.GetFileName(f)))) : T("M3 (SQL)");
            var info = new Label
            {
                Text = T("Mål: tabellen {0} i Visma Business   ·   Kilde: {1}   ·   Lagres i mapping\\{2}", s.MaalTabell, kilde, s.Fil),
                Dock = DockStyle.Top, Height = 30, TextAlign = ContentAlignment.MiddleLeft, ForeColor = Tema.Tekst,
                Font = Tema.Halvfet(9f), Padding = new Padding(10, 0, 0, 0)
            };

            grid = new DataGridView
            {
                Name = "mappingGrid", Dock = DockStyle.Fill, AllowUserToAddRows = false, AllowUserToDeleteRows = true, AllowUserToResizeRows = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill, BackgroundColor = Color.White, BorderStyle = BorderStyle.None,
                RowHeadersWidth = 28, SelectionMode = DataGridViewSelectionMode.CellSelect, EnableHeadersVisualStyles = false,
                ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing, ColumnHeadersHeight = 30,
                EditMode = DataGridViewEditMode.EditOnKeystrokeOrF2, Font = Tema.Skrift(9.5f)
            };
            Tema.StilTabell(grid);
            grid.CellBorderStyle = DataGridViewCellBorderStyle.Single;
            grid.DefaultCellStyle.Font = Tema.Skrift(9.5f);
            string m3Overskrift = fraFil ? T("Importfil ({0})", this.importFil.Length == 0 ? T("ikke valgt") : Path.GetFileName(this.importFil)) : Sprak.KildeNavn;
            // Første kolonne: feltnavnet slik brukerne ser det i Visma Business, på valgt språk (fra konfig\vb_feltnavn.csv). Kan ikke redigeres.
            feltnavn = VbFeltnavn.Les(VbFeltnavn.Fil);
            var navnKolonne = new DataGridViewTextBoxColumn { Name = "Navn", HeaderText = T("Navn i Visma Business"), FillWeight = 24, ReadOnly = true, SortMode = DataGridViewColumnSortMode.NotSortable };
            navnKolonne.DefaultCellStyle.BackColor = Tema.FlateSvak;
            navnKolonne.DefaultCellStyle.ForeColor = Tema.Dempet;
            grid.Columns.Add(navnKolonne);
            grid.Columns.Add(new DataGridViewTextBoxColumn { Name = "Maal", HeaderText = "Visma Business", FillWeight = 20, SortMode = DataGridViewColumnSortMode.NotSortable });
            // Fra 1.96: én Importfil-kolonne per fil. Den første heter fortsatt M3; de neste M3_2, M3_3 …
            for (int f = 0; f < importFiler.Count; f++)
            {
                string kn = f == 0 ? "M3" : "M3_" + (f + 1);
                string ov = f == 0 && importFiler.Count == 1 ? m3Overskrift
                    : T("Importfil {0} ({1})", f + 1, this.importFiler[f].Length == 0 ? T("ikke valgt") : Path.GetFileName(this.importFiler[f]));
                grid.Columns.Add(new DataGridViewTextBoxColumn { Name = kn, HeaderText = ov, FillWeight = 22, SortMode = DataGridViewColumnSortMode.NotSortable });
                filKolonner.Add(kn);
            }
            grid.Columns.Add(new DataGridViewTextBoxColumn { Name = "FastVerdi", HeaderText = T("Fast verdi"), FillWeight = 16, SortMode = DataGridViewColumnSortMode.NotSortable });
            grid.Columns.Add(new DataGridViewTextBoxColumn { Name = "Transform", HeaderText = T("Transformasjon"), FillWeight = 30, SortMode = DataGridViewColumnSortMode.NotSortable });
            foreach (var l in MappingRedigering.Linjer(s)) LeggTil(l);
            FyllLedige();
            grid.CellValueChanged += (o, e) =>
            {
                if (e.RowIndex >= 0 && e.ColumnIndex >= 0 && grid.Columns[e.ColumnIndex].Name == "Maal") VisNavn(grid.Rows[e.RowIndex]);
                if (e.RowIndex >= 0) VisMappet(grid.Rows[e.RowIndex]);
                FyllLedige();
            };
            grid.RowsRemoved += (o, e) => FyllLedige();

            var hjelp = new Label
            {
                Text = T("M3-kolonnen: kolonnenavnet i M3 eller importfilen, eller #max / #tall for fortløpende nummer. Tøm en linje (eller merk den og trykk Delete) for å fjerne mappingen.\nFast verdi: skrives til feltet på alle rader i stedet for verdien fra M3-kolonnen, som den er, uten transformasjon. Tom = M3-kolonnen brukes.\nTransformasjon: behandling av verdien, kjedet med |, f.eks. trim|lookup:land. Tom = verdien kopieres som den er. Kontroller med Valider mapping etter lagring.") + "\n" + T("Flere felt til ett tekstfelt: skriv feltene med # mellom, f.eks. OKCUA1#OKCUA2. Verdiene slås sammen med mellomrom, og tomme felt hoppes over.") + "\n" + T("Linjer uten M3-felt og fast verdi (grå) er felt i Visma Business som ikke er mappet. De importeres ikke."),
                Dock = DockStyle.Top, Height = 126, ForeColor = Tema.Dempet, Padding = new Padding(10, 4, 10, 0)
            };
            var lSql = new Label
            {
                Text = fraFil ? T("M3-spørring (KildeSql) – brukes ikke når steget henter fra fil") : T("M3-spørring (KildeSql) – nye M3-kolonner legges inn i SELECT automatisk ved lagring"),
                Dock = DockStyle.Top, Height = 22, ForeColor = Tema.Tekst, Font = Tema.Halvfet(9f), Padding = new Padding(10, 4, 0, 0)
            };
            tbSql = new TextBox { Name = "tbSql", Multiline = true, ScrollBars = ScrollBars.Vertical, WordWrap = true, Font = new Font("Consolas", 9f), Text = s.KildeSql ?? "" };
            var sqlFelt = new NxtFelt(tbSql) { Dock = DockStyle.Top, Height = 92 };
            var sqlRamme = new Panel { Dock = DockStyle.Top, Height = 98, Padding = new Padding(8, 2, 8, 4) };
            sqlRamme.Controls.Add(sqlFelt);
            var under = new Panel { Dock = DockStyle.Bottom, Height = 246 };
            under.Controls.Add(sqlRamme);
            under.Controls.Add(lSql);
            under.Controls.Add(hjelp);

            var knapper = new FlowLayoutPanel { Dock = DockStyle.Bottom, Height = 46, FlowDirection = FlowDirection.RightToLeft, Padding = new Padding(8) };
            var avbryt = new NxtKnapp(KnappStil.Vanlig) { Name = "avbryt", Text = T("Avbryt"), DialogResult = DialogResult.Cancel, Width = 90, Height = 30 };
            var lagre = new NxtKnapp(KnappStil.Hoved) { Name = "lagre", Text = T("Lagre"), Width = 110, Height = 30 };
            lagre.Click += (o, e) => Lagre();
            knapper.Controls.Add(avbryt); knapper.Controls.Add(lagre);
            CancelButton = avbryt;
            tips.SetToolTip(avbryt, T("Lukker uten å lagre endringene."));
            tips.SetToolTip(lagre, T("Kontrollerer og lagrer mappingen i mapping-filen. Steget bruker den nye mappingen med en gang."));
            tips.SetToolTip(tbSql, T("SQL-spørringen som henter dataene fra M3. Kolonnene i mappingen må være med i SELECT; nye kolonner legges inn automatisk ved lagring."));
            tips.SetToolTip(sqlFelt, tips.GetToolTip(tbSql));
            grid.Columns["Navn"].ToolTipText = T("Feltnavnet slik det vises i Visma Business. Fylles ut automatisk.");
            grid.Columns["Maal"].ToolTipText = T("Kolonnen i Visma Business-tabellen (SQL-navn), f.eks. CustNo.");
            grid.Columns["M3"].ToolTipText = T("Kolonnen i M3 eller importfilen, flere med # mellom (bare til tekstfelt), eller #max / #tall for fortløpende nummer. Brukes ikke når Fast verdi er fylt ut.");
            if (filKolonner.Count > 1)
                foreach (var k in filKolonner) grid.Columns[k].ToolTipText = T("Kolonnen i denne importfilen. Fyll ut bare én Importfil-kolonne per linje. Filene kobles på nøkkelen som er valgt med Velg fil.") + "\n" + grid.Columns["M3"].ToolTipText;
            grid.Columns["FastVerdi"].ToolTipText = T("Fast verdi som skrives til feltet i Visma Business på alle rader, i stedet for verdien fra M3-kolonnen. Verdien brukes som den er, uten transformasjon. Tom = M3-kolonnen brukes.");
            grid.Columns["Transform"].ToolTipText = T("Behandling av verdien, kjedet med |, f.eks. trim|lookup:land. Tom = verdien kopieres som den er.");

            var gridRamme = new Panel { Dock = DockStyle.Fill, Padding = new Padding(8, 0, 8, 0) };
            gridRamme.Controls.Add(grid);
            Controls.Add(gridRamme);
            Controls.Add(info);
            Controls.Add(under);
            Controls.Add(knapper);
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            fyller = true;
            base.OnFormClosed(e);
        }

        private void LeggTil(MappingLinje l)
        {
            int i = grid.Rows.Add(TomRad());
            var r = grid.Rows[i];
            r.Cells["Maal"].Value = l.Maal ?? "";
            // Fra 1.96: feltet står i kolonnen for filen det hentes fra. Er filen ikke valgt lenger, står det i den første.
            r.Cells[filKolonner[l.FilNr >= 1 && l.FilNr <= filKolonner.Count ? l.FilNr - 1 : 0]].Value = l.M3 ?? "";
            r.Cells["FastVerdi"].Value = l.FastVerdi ?? "";
            r.Cells["Transform"].Value = l.Transform ?? "";
            grid.Rows[i].Tag = l.Original;
            VisNavn(grid.Rows[i]);
            VisMappet(grid.Rows[i]);
            if (l.Original != null && !string.IsNullOrEmpty(l.Original.Merknad))
                foreach (DataGridViewCell c in grid.Rows[i].Cells) c.ToolTipText = l.Original.Merknad;
        }

        /// <summary>Viser feltnavnet i Visma Business for feltet på linjen, på valgt språk. Ukjent felt gir tom celle.</summary>
        private void VisNavn(DataGridViewRow r)
        {
            if (r == null || r.IsNewRow) return;
            bool forrige = fyller;
            fyller = true;
            try { r.Cells["Navn"].Value = feltnavn.Navn(steg.MaalTabell, Celle(r, "Maal")); }
            finally { fyller = forrige; }
        }

        /// <summary>Fra 1.83: felt i Visma Business uten M3-felt (ikke mappet) vises med grå tekst, så de mappede linjene skiller seg ut.
        /// Fra 1.94: når Fast verdi er fylt ut, er M3-feltet grått, fordi det ikke brukes.</summary>
        private void VisMappet(DataGridViewRow r)
        {
            if (r == null || r.IsNewRow) return;
            bool fast = Celle(r, "FastVerdi").Trim().Length > 0;
            bool ikkeMappet = !fast && filKolonner.All(k => Celle(r, k).Trim().Length == 0) && Celle(r, "Transform").Trim().Length == 0;
            r.Cells["Maal"].Style.ForeColor = ikkeMappet ? Tema.Dempet : Color.Empty;
            foreach (var k in filKolonner) r.Cells[k].Style.ForeColor = fast ? Tema.Dempet : Color.Empty;
            r.Cells["Transform"].Style.ForeColor = fast ? Tema.Dempet : Color.Empty;
        }

        /// <summary>Verdiene til en tom rad: én tom tekst per kolonne.</summary>
        private object[] TomRad() { return Enumerable.Repeat((object)"", grid.Columns.Count).ToArray(); }

        private static string Celle(DataGridViewRow r, string kolonne)
        {
            var v = r.Cells[kolonne].Value;
            return v == null ? "" : v.ToString();
        }

        private MappingLinje Linje(DataGridViewRow r)
        {
            // Fra 1.96: feltet hentes fra filen der det står. Står det noe i mer enn én Importfil-kolonne, er det en feil.
            var fylt = filKolonner.Select((k, i) => new { Nr = i + 1, Tekst = Celle(r, k) }).Where(x => x.Tekst.Trim().Length > 0).ToList();
            return new MappingLinje { Maal = Celle(r, "Maal"), M3 = fylt.Count > 0 ? fylt[0].Tekst : "", FilNr = fylt.Count > 0 ? fylt[0].Nr : 1, FlereFiler = fylt.Count > 1,
                FastVerdi = Celle(r, "FastVerdi"), Transform = Celle(r, "Transform"), Original = r.Tag as KolonneDef };
        }

        /// <summary>Sørger for at det alltid står fem tomme linjer nederst.</summary>
        private void FyllLedige()
        {
            // Ikke når vinduet lukkes: da fjernes kolonnene, og RowsRemoved kommer uten kolonner
            if (fyller || IsDisposed || Disposing || grid.IsDisposed || grid.Columns.Count < 4 + filKolonner.Count) return;
            fyller = true;
            try
            {
                int tomme = 0;
                for (int i = grid.Rows.Count - 1; i >= 0 && Linje(grid.Rows[i]).ErTom; i--) tomme++;
                for (; tomme < MappingRedigering.LedigeLinjer; tomme++) grid.Rows.Add(TomRad());
            }
            finally { fyller = false; }
        }

        /// <summary>Overskriftene i hver importfil (hovedfilen først). Null for en fil som ikke kan leses, og null uten filer.</summary>
        private IList<IList<string>> FilKolonner()
        {
            if (!fraFil || importFil.Length == 0) return null;
            var alle = new List<IList<string>>();
            foreach (var f in importFiler)
            {
                IList<string> navn = null;
                if (f.Length > 0 && File.Exists(f))
                {
                    try
                    {
                        using (var l = FilKilde.Apne(f, -1))
                        {
                            var n = new List<string>();
                            for (int i = 0; i < l.FieldCount; i++) n.Add(l.GetName(i));
                            navn = n;
                        }
                    }
                    catch (Exception) { navn = null; }
                }
                alle.Add(navn);
            }
            return alle;
        }

        private void Lagre()
        {
            grid.EndEdit();
            var feil = new List<string>();
            var linjer = grid.Rows.Cast<DataGridViewRow>().Select(Linje).ToList();
            var kolonner = MappingRedigering.Bygg(linjer, feil);
            // Fra 1.95: flere felt (A#B) bare til tekstfelt i Visma Business
            if (feil.Count == 0 && hentSkjema != null && kolonner.Any(k => KolonneDef.Kilder(k).Count > 1))
            {
                try
                {
                    foreach (var x in Motor.SammensattIkkeTekst(kolonner, hentSkjema()))
                        feil.Add(T("Flere felt med # kan bare mappes til tekstfelt i Visma Business: {0}", x));
                }
                catch (Exception ex) { Logg.Advarsel(T("Kunne ikke lese feltypene i Visma Business, så flere felt med # er ikke kontrollert: {0}", ex.Message)); }
            }
            if (feil.Count > 0)
            {
                MessageBox.Show(this, T("Mappingen er ikke lagret:") + "\n\n" + string.Join("\n", feil), Text, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            string sql = tbSql.Text.Trim();
            // Nye M3-kolonner legges inn i SELECT (også når steget henter fra fil, så spørringen er klar når det byttes tilbake til SQL)
            var lagtTil = new List<string>();
            var ikkeLagtTil = new List<string>();
            // Bare felt fra hovedfilen: felt fra en tilleggsfil (fra 1.96) hører ikke hjemme i M3-spørringen for steget
            sql = MappingRedigering.LeggTilISelect(sql, MappingRedigering.ManglerISql(kolonner.Where(k => (k.FilNr ?? 1) == 1).ToList(), sql), lagtTil, ikkeLagtTil);
            if (lagtTil.Count > 0) tbSql.Text = sql;
            var adv = MappingRedigering.Advarsler(steg, kolonner, sql, fraFil, FilKolonner(), importFiler.Select(f => Path.GetFileName(f)).ToList());
            if (adv.Count > 0 && MessageBox.Show(this, string.Join("\n\n", adv) + "\n\n" + T("Lagre likevel?"), Text,
                MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) != DialogResult.Yes) return;
            try
            {
                MappingLaster.LagreKolonner(fil, kolonner, sql);
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, T("Kunne ikke lagre mapping\\{0}: {1}", steg.Fil, ex.Message), Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            steg.SettKolonner(kolonner);
            steg.KildeSql = sql;
            Lagret = true;
            Logg.Ok(T("Mappingen for «{0}» er lagret i mapping\\{1} ({2} felt).", steg.KnappTekst, steg.Fil, kolonner.Count));
            if (lagtTil.Count > 0) Logg.Info(T("Lagt inn i SELECT i M3-spørringen: {0}", string.Join(", ", lagtTil)));
            DialogResult = DialogResult.OK;
            Close();
        }
    }
}
