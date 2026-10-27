using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace Konverteringsfabrikken
{
    /// <summary>Én linje i vinduet Se/Endre mapping: Visma Business-felt, M3-felt (eller =konstant / #sekvens) og transformasjon.
    /// Original er kolonnen linjen ble lest fra, så merknaden beholdes når linjen lagres.</summary>
    public class MappingLinje
    {
        public string Maal { get; set; }
        public string M3 { get; set; }
        public string Transform { get; set; }
        public KolonneDef Original { get; set; }

        public bool ErTom
        {
            get { return string.IsNullOrWhiteSpace(Maal) && string.IsNullOrWhiteSpace(M3) && string.IsNullOrWhiteSpace(Transform); }
        }
    }

    /// <summary>Logikken bak vinduet Se/Endre mapping, uten grensesnitt, så den kan testes.
    /// M3-kolonnen viser kolonnenavnet (Kilde), =verdi for en fast verdi (Konstant) eller #max / #tall for fortløpende nummer (Sekvens).</summary>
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

        public static List<MappingLinje> Linjer(StegDef s)
        {
            return s.Kolonner.Select(k => new MappingLinje { Maal = k.Maal, M3 = M3Tekst(k), Transform = k.Transform, Original = k }).ToList();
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
                if (maal.Length == 0) { feil.Add(T("Linje {0}: feltet i Visma Business mangler.", nr)); continue; }
                if (!brukt.Add(maal)) { feil.Add(T("Linje {0}: «{1}» er mappet mer enn én gang.", nr, maal)); continue; }
                var k = new KolonneDef { Maal = maal, Transform = transform.Length > 0 ? transform : null, Merknad = l.Original != null ? l.Original.Merknad : null };
                if (m3.StartsWith("="))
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
                    k.Kilde = m3;
                else { feil.Add(T("Linje {0}: «{1}» mangler felt i M3-kolonnen (kolonnenavn, =fast verdi eller #max).", nr, maal)); continue; }
                resultat.Add(k);
            }
            if (resultat.Count == 0 && feil.Count == 0) feil.Add(T("Mappingen må ha minst én linje."));
            return resultat;
        }

        /// <summary>Ting som bør sjekkes før lagring, men som ikke stopper den: kolonner som ikke står i M3-spørringen
        /// (eller ikke finnes i importfilen), og nøkkelfelt som ikke lenger er mappet.</summary>
        public static List<string> Advarsler(StegDef s, List<KolonneDef> kolonner, string kildeSql, bool fraFil, IList<string> filKolonner)
        {
            var adv = new List<string>();
            var kilder = kolonner.Where(k => k.Konstant == null && string.IsNullOrEmpty(k.Sekvens) && !string.IsNullOrEmpty(k.Kilde))
                .Select(k => k.Kilde).Distinct(StringComparer.OrdinalIgnoreCase).ToList();
            if (fraFil)
            {
                if (filKolonner != null)
                {
                    var finnes = new HashSet<string>(filKolonner, StringComparer.OrdinalIgnoreCase);
                    var mangler = kilder.Where(k => !finnes.Contains(k)).ToList();
                    if (mangler.Count > 0) adv.Add(T("Disse kolonnene finnes ikke i importfilen: {0}", string.Join(", ", mangler)));
                }
            }
            else
            {
                string sql = kildeSql ?? "";
                var mangler = kilder.Where(k => !Regex.IsMatch(sql, "(?<![A-Za-z0-9_])" + Regex.Escape(k) + "(?![A-Za-z0-9_])", RegexOptions.IgnoreCase)).ToList();
                if (mangler.Count > 0) adv.Add(T("Disse kolonnene står ikke i M3-spørringen (KildeSql), og må legges til i SELECT: {0}", string.Join(", ", mangler)));
            }
            var mappet = new HashSet<string>(kolonner.Select(k => k.Maal), StringComparer.OrdinalIgnoreCase);
            var nokler = (s.Nokkel ?? new List<string>()).Where(n => !mappet.Contains(n)).ToList();
            if (nokler.Count > 0) adv.Add(T("Nøkkelfeltet er ikke mappet: {0}", string.Join(", ", nokler)));
            return adv;
        }
    }

    /// <summary>Vinduet Se/Endre mapping for ett importsteg: en tabell med Visma Business-felt, M3-felt (eller importfil)
    /// og transformasjon, der alt kan redigeres. Nederst står det alltid fem ledige linjer. Lagre skriver til mapping-filen.</summary>
    public class MappingVindu : Form
    {
        private readonly StegDef steg;
        private readonly string fil;
        private readonly bool fraFil;
        private readonly string importFil;
        private readonly DataGridView grid;
        private readonly TextBox tbSql;
        private bool fyller;

        public bool Lagret { get; private set; }

        private static string T(string tekst, params object[] a) { return Sprak.T(tekst, a); }

        public MappingVindu(StegDef s, string mappingFil, bool fraFil, string importFil)
        {
            steg = s;
            fil = mappingFil;
            this.fraFil = fraFil;
            this.importFil = importFil ?? "";
            Text = T("Se/Endre mapping – {0}", s.KnappTekst);
            Font = new Font("Segoe UI", 9f);
            BackColor = Tema.Skap1;
            StartPosition = FormStartPosition.CenterParent;
            Size = new Size(940, 700);
            MinimumSize = new Size(640, 460);
            MinimizeBox = false;
            ShowInTaskbar = false;

            string kilde = fraFil ? T("filen {0}", this.importFil.Length == 0 ? T("(ikke valgt)") : Path.GetFileName(this.importFil)) : T("M3 (SQL)");
            var info = new Label
            {
                Text = T("Mål: tabellen {0} i Visma Business   ·   Kilde: {1}   ·   Lagres i mapping\\{2}", s.MaalTabell, kilde, s.Fil),
                Dock = DockStyle.Top, Height = 30, TextAlign = ContentAlignment.MiddleLeft, ForeColor = Tema.Lilla,
                Font = new Font("Segoe UI Semibold", 9f), Padding = new Padding(10, 0, 0, 0)
            };

            grid = new DataGridView
            {
                Name = "mappingGrid", Dock = DockStyle.Fill, AllowUserToAddRows = false, AllowUserToDeleteRows = true, AllowUserToResizeRows = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill, BackgroundColor = Color.White, BorderStyle = BorderStyle.None,
                RowHeadersWidth = 28, SelectionMode = DataGridViewSelectionMode.CellSelect, EnableHeadersVisualStyles = false,
                ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing, ColumnHeadersHeight = 30,
                EditMode = DataGridViewEditMode.EditOnKeystrokeOrF2, Font = new Font("Segoe UI", 9.5f)
            };
            grid.ColumnHeadersDefaultCellStyle.BackColor = Tema.Skap2;
            grid.ColumnHeadersDefaultCellStyle.ForeColor = Tema.Lilla;
            grid.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI Semibold", 10f);
            grid.RowsDefaultCellStyle.SelectionBackColor = Tema.Skap2;
            grid.RowsDefaultCellStyle.SelectionForeColor = Color.Black;
            grid.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(250, 248, 255);
            string m3Overskrift = fraFil ? T("Importfil ({0})", this.importFil.Length == 0 ? T("ikke valgt") : Path.GetFileName(this.importFil)) : "M3";
            grid.Columns.Add(new DataGridViewTextBoxColumn { Name = "Maal", HeaderText = "Visma Business", FillWeight = 30, SortMode = DataGridViewColumnSortMode.NotSortable });
            grid.Columns.Add(new DataGridViewTextBoxColumn { Name = "M3", HeaderText = m3Overskrift, FillWeight = 30, SortMode = DataGridViewColumnSortMode.NotSortable });
            grid.Columns.Add(new DataGridViewTextBoxColumn { Name = "Transform", HeaderText = T("Transformasjon"), FillWeight = 40, SortMode = DataGridViewColumnSortMode.NotSortable });
            foreach (var l in MappingRedigering.Linjer(s)) LeggTil(l);
            FyllLedige();
            grid.CellValueChanged += (o, e) => FyllLedige();
            grid.RowsRemoved += (o, e) => FyllLedige();

            var hjelp = new Label
            {
                Text = T("M3-kolonnen: kolonnenavnet i M3 eller importfilen, =verdi for en fast verdi, eller #max / #tall for fortløpende nummer. Tøm en linje (eller merk den og trykk Delete) for å fjerne mappingen.\nTransformasjon: behandling av verdien, kjedet med |, f.eks. trim|lookup:land. Tom = verdien kopieres som den er. Kontroller med Valider mapping etter lagring."),
                Dock = DockStyle.Top, Height = 72, ForeColor = Color.DimGray, Padding = new Padding(10, 4, 10, 0)
            };
            var lSql = new Label
            {
                Text = fraFil ? T("M3-spørring (KildeSql) – brukes ikke når steget henter fra fil") : T("M3-spørring (KildeSql) – nye M3-kolonner må også stå i SELECT"),
                Dock = DockStyle.Top, Height = 22, ForeColor = Tema.Lilla, Font = new Font("Segoe UI Semibold", 9f), Padding = new Padding(10, 4, 0, 0)
            };
            tbSql = new TextBox { Name = "tbSql", Multiline = true, ScrollBars = ScrollBars.Vertical, WordWrap = true, Font = new Font("Consolas", 9f), Text = s.KildeSql ?? "" };
            var sqlFelt = new RetroFelt(tbSql) { Dock = DockStyle.Top, Height = 92 };
            var sqlRamme = new Panel { Dock = DockStyle.Top, Height = 98, Padding = new Padding(8, 2, 8, 4) };
            sqlRamme.Controls.Add(sqlFelt);
            var under = new Panel { Dock = DockStyle.Bottom, Height = 192 };
            under.Controls.Add(sqlRamme);
            under.Controls.Add(lSql);
            under.Controls.Add(hjelp);

            var knapper = new FlowLayoutPanel { Dock = DockStyle.Bottom, Height = 46, FlowDirection = FlowDirection.RightToLeft, Padding = new Padding(8) };
            var avbryt = new RetroKnapp(KnappStil.Vanlig) { Name = "avbryt", Text = T("Avbryt"), DialogResult = DialogResult.Cancel, Width = 90, Height = 30 };
            var lagre = new RetroKnapp(KnappStil.Hoved) { Name = "lagre", Text = T("Lagre"), Width = 110, Height = 30 };
            lagre.Click += (o, e) => Lagre();
            knapper.Controls.Add(avbryt); knapper.Controls.Add(lagre);
            CancelButton = avbryt;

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
            int i = grid.Rows.Add(l.Maal ?? "", l.M3 ?? "", l.Transform ?? "");
            grid.Rows[i].Tag = l.Original;
            if (l.Original != null && !string.IsNullOrEmpty(l.Original.Merknad))
                foreach (DataGridViewCell c in grid.Rows[i].Cells) c.ToolTipText = l.Original.Merknad;
        }

        private static string Celle(DataGridViewRow r, string kolonne)
        {
            var v = r.Cells[kolonne].Value;
            return v == null ? "" : v.ToString();
        }

        private MappingLinje Linje(DataGridViewRow r)
        {
            return new MappingLinje { Maal = Celle(r, "Maal"), M3 = Celle(r, "M3"), Transform = Celle(r, "Transform"), Original = r.Tag as KolonneDef };
        }

        /// <summary>Sørger for at det alltid står fem tomme linjer nederst.</summary>
        private void FyllLedige()
        {
            // Ikke når vinduet lukkes: da fjernes kolonnene, og RowsRemoved kommer uten kolonner
            if (fyller || IsDisposed || Disposing || grid.IsDisposed || grid.Columns.Count < 3) return;
            fyller = true;
            try
            {
                int tomme = 0;
                for (int i = grid.Rows.Count - 1; i >= 0 && Linje(grid.Rows[i]).ErTom; i--) tomme++;
                for (; tomme < MappingRedigering.LedigeLinjer; tomme++) grid.Rows.Add("", "", "");
            }
            finally { fyller = false; }
        }

        /// <summary>Overskriftene i importfilen, eller null hvis filen ikke kan leses.</summary>
        private IList<string> FilKolonner()
        {
            if (!fraFil || importFil.Length == 0 || !File.Exists(importFil)) return null;
            try
            {
                using (var l = FilKilde.Apne(importFil, -1))
                {
                    var navn = new List<string>();
                    for (int i = 0; i < l.FieldCount; i++) navn.Add(l.GetName(i));
                    return navn;
                }
            }
            catch (Exception) { return null; }
        }

        private void Lagre()
        {
            grid.EndEdit();
            var feil = new List<string>();
            var linjer = grid.Rows.Cast<DataGridViewRow>().Select(Linje).ToList();
            var kolonner = MappingRedigering.Bygg(linjer, feil);
            if (feil.Count > 0)
            {
                MessageBox.Show(this, T("Mappingen er ikke lagret:") + "\n\n" + string.Join("\n", feil), Text, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            string sql = tbSql.Text.Trim();
            var adv = MappingRedigering.Advarsler(steg, kolonner, sql, fraFil, FilKolonner());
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
            steg.Kolonner = kolonner;
            steg.KildeSql = sql;
            Lagret = true;
            Logg.Ok(T("Mappingen for «{0}» er lagret i mapping\\{1} ({2} felt).", steg.KnappTekst, steg.Fil, kolonner.Count));
            DialogResult = DialogResult.OK;
            Close();
        }
    }
}
