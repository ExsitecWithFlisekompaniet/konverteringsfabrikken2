using System;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace Konverteringsfabrikken
{
    /// <summary>
    /// Prosjektvalget som vises når programmet starter (fra 1.73): Velg prosjekt, Nytt prosjekt (med «Kopier fra eksisterende») og Slett prosjekt.
    /// Logikken ligger i <see cref="Prosjekter"/>. <see cref="ValgtMappe"/> er prosjektmappen som skal åpnes.
    /// </summary>
    public class ProsjektVindu : Form
    {
        private readonly string rot;
        private readonly ComboBox cbVelg, cbKopier, cbSlett, cbFraSystem;
        private readonly TextBox tbNytt;
        private readonly CheckBox cbKopierFra;
        private readonly Button btnApne, btnOpprett, btnSlett;
        private readonly Label lblInfo, lblFraSystem;
        /// <summary>Systemene i cbFraSystem (fra 1.85). Siste valg i listen er «Nytt Fra system …».</summary>
        private System.Collections.Generic.List<FraSystemDef> systemer = new System.Collections.Generic.List<FraSystemDef>();
        private readonly ToolTip tips = new ToolTip { AutoPopDelay = 30000, ShowAlways = true };

        public string ValgtMappe { get; private set; }

        private static string T(string tekst, params object[] a) { return Sprak.T(tekst, a); }

        public ProsjektVindu(string rot)
        {
            this.rot = rot;
            Text = T("Konverteringsfabrikken {0} – velg prosjekt", Versjon.Nummer);
            Font = Tema.Skrift(9.5f);
            BackColor = Tema.Bakgrunn;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false; MinimizeBox = false;
            StartPosition = FormStartPosition.CenterScreen;
            ShowInTaskbar = true;
            ClientSize = new Size(900, 428);
            try { Icon = Icon.ExtractAssociatedIcon(Application.ExecutablePath); } catch (Exception) { }

            var kort = new NxtPanel { Name = "prosjektKort", Tittel = T("Prosjekter"), Dock = DockStyle.Fill, Padding = new Padding(16, 44, 16, 12) };
            var ytre = new Panel { Dock = DockStyle.Fill, Padding = new Padding(14, 14, 14, 0) };
            ytre.Controls.Add(kort);

            var tl = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 4, RowCount = 6, BackColor = Tema.Flate };
            tl.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 150));
            tl.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 42f));
            tl.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 58f));
            tl.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 120));
            for (int i = 0; i < 4; i++) tl.RowStyles.Add(new RowStyle(SizeType.Absolute, 48));
            tl.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));
            kort.Controls.Add(tl);

            // Velg prosjekt
            cbVelg = Liste("cbVelg");
            btnApne = new NxtKnapp(KnappStil.Hoved) { Name = "btnApne", Text = T("Åpne"), Width = 110, Height = 30, Anchor = AnchorStyles.Right };
            btnApne.Click += (s, e) => Apne();
            cbVelg.DoubleClick += (s, e) => Apne();
            Rad(tl, 0, T("Velg prosjekt"), cbVelg, null, btnApne);
            tl.SetColumnSpan(cbVelg, 2);

            // Nytt prosjekt
            tbNytt = new TextBox { Name = "tbNytt", BorderStyle = BorderStyle.None, MaxLength = Prosjekter.MaksLengde };
            var nyttFelt = new NxtFelt(tbNytt) { Dock = DockStyle.Fill, Height = 30, Margin = new Padding(3, 9, 8, 9) };
            cbKopierFra = new NxtAvkrysning { Name = "cbKopierFra", Text = T("Kopier fra eksisterende"), AutoSize = true, Margin = new Padding(0, 6, 8, 0) };
            cbKopier = Liste("cbKopier");
            cbKopier.Visible = false; cbKopier.Margin = new Padding(0, 3, 8, 0);
            var kopierRad = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 1, Margin = new Padding(0, 9, 0, 0), BackColor = Tema.Flate };
            kopierRad.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            kopierRad.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f));
            kopierRad.Controls.Add(cbKopierFra, 0, 0); kopierRad.Controls.Add(cbKopier, 1, 0);
            cbKopierFra.CheckedChanged += (s, e) => { cbKopier.Visible = cbKopierFra.Checked; if (cbKopierFra.Checked && cbKopier.SelectedIndex < 0 && cbKopier.Items.Count > 0) cbKopier.SelectedIndex = 0; VisFraSystem(); };
            cbKopier.SelectedIndexChanged += (s, e) => VisFraSystem();
            btnOpprett = new NxtKnapp(KnappStil.Vanlig) { Name = "btnOpprett", Text = T("Opprett"), Width = 110, Height = 30, Anchor = AnchorStyles.Right };
            btnOpprett.Click += (s, e) => Opprett();
            tbNytt.KeyDown += (s, e) => { if (e.KeyCode == Keys.Enter) { e.SuppressKeyPress = true; Opprett(); } };
            Rad(tl, 1, T("Nytt prosjekt"), nyttFelt, kopierRad, btnOpprett);

            // Fra 1.85: Fra system for et prosjekt som lages fra et malprosjekt (MAL): M3, M3 (fil), egne systemer eller «Nytt Fra system …»
            cbFraSystem = Liste("cbFraSystem");
            lblFraSystem = Rad(tl, 2, T("Fra system"), cbFraSystem, null, null);
            tl.SetColumnSpan(cbFraSystem, 2);
            lblFraSystem.Visible = cbFraSystem.Visible = false;

            // Slett prosjekt
            cbSlett = Liste("cbSlett");
            btnSlett = new NxtKnapp(KnappStil.Fare) { Name = "btnSlett", Text = T("Slett"), Width = 110, Height = 30, Anchor = AnchorStyles.Right };
            btnSlett.Click += (s, e) => Slett();
            Rad(tl, 3, T("Slett prosjekt"), cbSlett, null, btnSlett);
            tl.SetColumnSpan(cbSlett, 2);

            lblInfo = new Label { Name = "lblInfo", AutoSize = true, MaximumSize = new Size(820, 0), ForeColor = Tema.Dempet, Margin = new Padding(3, 12, 3, 0), BackColor = Tema.Flate };
            tl.Controls.Add(lblInfo, 0, 4); tl.SetColumnSpan(lblInfo, 4);

            var knapper = new FlowLayoutPanel { Dock = DockStyle.Bottom, Height = 50, FlowDirection = FlowDirection.RightToLeft, Padding = new Padding(10) };
            var avslutt = new NxtKnapp(KnappStil.Vanlig) { Name = "btnAvslutt", Text = T("Avslutt"), DialogResult = DialogResult.Cancel, Width = 100, Height = 30 };
            knapper.Controls.Add(avslutt);
            CancelButton = avslutt;

            tips.SetToolTip(cbVelg, T("Prosjektene som finnes. Hvert prosjekt har egne innstillinger, mapping, kodemapping, nummerkart, logg og kundefiler."));
            tips.SetToolTip(btnApne, T("Åpner det valgte prosjektet."));
            Tema.SettTips(tips, tbNytt, T("Navnet på det nye prosjektet, f.eks. kundenavnet. Navnet blir navnet på prosjektmappen."));
            tips.SetToolTip(cbKopierFra, T("Kryss av for å kopiere innstillinger, mapping og kodemapping fra et prosjekt som finnes. Uten kryss lages prosjektet fra malen i programmappen. Finnes prosjektet MAL, er det valgt på forhånd."));
            tips.SetToolTip(cbKopier, T("Prosjektet som innstillinger, mapping og kodemapping kopieres fra. Nummerkart, logg og kundefiler kopieres ikke."));
            tips.SetToolTip(btnOpprett, T("Lager prosjektmappen med undermappen Kundefiler og åpner prosjektet."));
            tips.SetToolTip(cbFraSystem, T("Systemet det konverteres fra. Kildedelen av mappingen (kolonnene, spørringene, avstemmingen og kodemappingen) for systemet legges inn i det nye prosjektet. Velg «Nytt Fra system …» for et system som ikke finnes ennå: da fyller du inn kildene selv i Se/Endre mapping."));
            tips.SetToolTip(cbSlett, T("Prosjektet som skal slettes."));
            tips.SetToolTip(btnSlett, T("Sletter hele prosjektmappen etter en advarsel: innstillinger, mapping, kodemapping, nummerkart, logg og kundefiler."));
            tips.SetToolTip(avslutt, T("Lukker programmet uten å åpne et prosjekt."));
            Tema.TipsForDeaktiverte(tl, tips);

            Controls.Add(ytre);
            Controls.Add(knapper);
            Fyll(Prosjekter.LesSist(rot));
        }

        private static ComboBox Liste(string navn)
        {
            return new ComboBox { Name = navn, DropDownStyle = ComboBoxStyle.DropDownList, Dock = DockStyle.Fill, Margin = new Padding(3, 12, 8, 0), MaxDropDownItems = 20 };
        }

        private static Label Rad(TableLayoutPanel tl, int rad, string tekst, Control c1, Control c2, Control knapp)
        {
            var l = new Label { Text = tekst, AutoSize = true, Anchor = AnchorStyles.Left, Font = Tema.Halvfet(9.5f), ForeColor = Tema.Tekst, BackColor = Tema.Flate };
            tl.Controls.Add(l, 0, rad);
            tl.Controls.Add(c1, 1, rad);
            if (c2 != null) tl.Controls.Add(c2, 2, rad);
            if (knapp != null) tl.Controls.Add(knapp, 3, rad);
            return l;
        }

        /// <summary>Fra 1.85: raden Fra system vises når det kopieres fra et malprosjekt (Fra system = INGEN, som MAL).
        /// Listen har M3, M3 (fil), de egne systemene i FraSystemer\ og til slutt «Nytt Fra system …».</summary>
        private void VisFraSystem()
        {
            if (cbFraSystem == null) return;
            string kopi = cbKopierFra.Checked ? cbKopier.SelectedItem as string : null;
            bool vis = kopi != null && Prosjekter.ErMal(rot, kopi);
            lblFraSystem.Visible = cbFraSystem.Visible = vis;
            if (!vis) return;
            string forrige = cbFraSystem.SelectedIndex >= 0 && cbFraSystem.SelectedIndex < systemer.Count ? systemer[cbFraSystem.SelectedIndex].Id : null;
            systemer = FraSystemer.Liste(rot);
            cbFraSystem.Items.Clear();
            foreach (var s in systemer) cbFraSystem.Items.Add(s.Visning);
            cbFraSystem.Items.Add(T("Nytt Fra system …"));
            int i = forrige == null ? -1 : systemer.FindIndex(s => string.Equals(s.Id, forrige, StringComparison.OrdinalIgnoreCase));
            cbFraSystem.SelectedIndex = i >= 0 ? i : 0;
        }

        /// <summary>Fyller nedtrekkslistene på nytt og velger <paramref name="velg"/> hvis det finnes.</summary>
        private void Fyll(string velg)
        {
            var liste = Prosjekter.Liste(rot);
            foreach (var cb in new[] { cbVelg, cbKopier, cbSlett })
            {
                cb.Items.Clear();
                foreach (var n in liste) cb.Items.Add(n);
            }
            int i = velg == null ? -1 : liste.FindIndex(n => string.Equals(n, velg, StringComparison.OrdinalIgnoreCase));
            if (liste.Count > 0)
            {
                cbVelg.SelectedIndex = i >= 0 ? i : 0;
                cbKopier.SelectedIndex = cbVelg.SelectedIndex;
                cbSlett.SelectedIndex = -1;
            }
            bool har = liste.Count > 0;
            cbVelg.Enabled = btnApne.Enabled = har;
            cbSlett.Enabled = btnSlett.Enabled = har;
            cbKopierFra.Enabled = har;
            if (!har) cbKopierFra.Checked = false;
            // Fra 1.84: nye prosjekter kopieres fra MAL som standard
            string mal = Prosjekter.StandardKopi(liste);
            if (mal != null)
            {
                cbKopier.SelectedIndex = liste.IndexOf(mal);
                cbKopierFra.Checked = true;
            }
            AcceptButton = har ? btnApne : btnOpprett;

            string tekst = T("Prosjektene ligger i {0}. Hvert prosjekt har sin egen mappe med innstillinger, mapping, kodemapping, logg og undermappen {1}, der filvelgeren starter ved import fra fil.",
                Prosjekter.Mappe(rot), Prosjekter.KundefilerNavn);
            if (Prosjekter.HarGammeltOppsett(rot))
                tekst += "\n\n" + T("Første gang: innstillingene, mappingen, kodemappingen, nummerkartene og loggen du har i programmappen i dag, flyttes inn i det første prosjektet du lager.");
            else if (!har)
                tekst += "\n\n" + T("Det finnes ingen prosjekter ennå. Skriv inn et navn under Nytt prosjekt og trykk Opprett.");
            lblInfo.Text = tekst;
            VisFraSystem();
            ActiveControl = har ? (Control)cbVelg : tbNytt;
        }

        private void Apne()
        {
            if (cbVelg.SelectedItem == null) return;
            string m = Prosjekter.ProsjektMappe(rot, (string)cbVelg.SelectedItem);
            if (!Directory.Exists(m)) { MessageBox.Show(this, T("Prosjektet «{0}» finnes ikke.", cbVelg.SelectedItem), Text, MessageBoxButtons.OK, MessageBoxIcon.Warning); Fyll(null); return; }
            ValgtMappe = m;
            DialogResult = DialogResult.OK;
        }

        private void Opprett()
        {
            string navn = tbNytt.Text.Trim();
            string kopier = cbKopierFra.Checked ? cbKopier.SelectedItem as string : null;
            if (cbKopierFra.Checked && kopier == null) { MessageBox.Show(this, T("Velg prosjektet det skal kopieres fra."), Text, MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
            string feil = Prosjekter.SjekkNavn(rot, navn);
            if (feil != null) { MessageBox.Show(this, feil, Text, MessageBoxButtons.OK, MessageBoxIcon.Warning); tbNytt.Focus(); return; }
            // Fra 1.85: fra et malprosjekt velges Fra system, eventuelt et nytt
            FraSystemDef sys = null;
            if (cbFraSystem.Visible)
            {
                int i = cbFraSystem.SelectedIndex;
                if (i >= 0 && i < systemer.Count) sys = systemer[i];
                else
                {
                    using (var d = new NyttFraSystemDialog(rot))
                    {
                        if (d.ShowDialog(this) != DialogResult.OK) return;
                        try { sys = FraSystemer.Opprett(rot, d.Navn, d.Type); }
                        catch (Exception ex) { MessageBox.Show(this, ex.Message, Text, MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
                        Logg.Info(T("Nytt Fra system «{0}» er laget i {1}.", sys.Navn, sys.Mappe));
                    }
                }
            }
            try
            {
                Cursor = Cursors.WaitCursor;
                ValgtMappe = Prosjekter.Opprett(rot, navn, kopier, sys, Logg.Info);
                DialogResult = DialogResult.OK;
            }
            catch (Exception ex)
            {
                Logg.Feil(ex.ToString());
                MessageBox.Show(this, T("Prosjektet kunne ikke lages: {0}", ex.Message), Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally { Cursor = Cursors.Default; }
        }

        private void Slett()
        {
            var navn = cbSlett.SelectedItem as string;
            if (navn == null) { MessageBox.Show(this, T("Velg prosjektet som skal slettes."), Text, MessageBoxButtons.OK, MessageBoxIcon.Information); return; }
            string m = Prosjekter.ProsjektMappe(rot, navn);
            int filer = 0;
            try { filer = Directory.GetFiles(m, "*", SearchOption.AllDirectories).Length; } catch (Exception) { }
            if (MessageBox.Show(this,
                    T("Slette prosjektet «{0}»?\n\nHele mappen {1} slettes, med {2} filer: innstillinger, mapping, kodemapping, nummerkart, logg og alle kundefiler.\n\nDette kan ikke angres.", navn, m, filer),
                    T("Slett prosjekt"), MessageBoxButtons.YesNo, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2) != DialogResult.Yes)
                return;
            try
            {
                Prosjekter.Slett(rot, navn);
                Logg.Info(T("Prosjektet «{0}» er slettet.", navn));
            }
            catch (Exception ex)
            {
                Logg.Feil(ex.ToString());
                MessageBox.Show(this, T("Prosjektet kunne ikke slettes helt: {0}", ex.Message), Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            string forrige = cbVelg.SelectedItem as string;
            Fyll(string.Equals(forrige, navn, StringComparison.OrdinalIgnoreCase) ? null : forrige);
        }
    }

    /// <summary>Fra 1.85: navn og type for et nytt Fra system (Nytt prosjekt fra MAL → «Nytt Fra system …»).</summary>
    public class NyttFraSystemDialog : Form
    {
        private readonly string rot;
        private readonly TextBox tbNavn;
        private readonly ComboBox cbType;
        private readonly ToolTip tips = new ToolTip { AutoPopDelay = 30000, ShowAlways = true };

        public string Navn { get { return tbNavn.Text.Trim(); } }
        public string Type { get { return cbType.SelectedIndex == 1 ? FraSystemDef.TypeFil : FraSystemDef.TypeSql; } }

        private static string T(string tekst, params object[] a) { return Sprak.T(tekst, a); }

        public NyttFraSystemDialog(string rot)
        {
            this.rot = rot;
            Text = T("Nytt Fra system");
            Font = Tema.Skrift(9.5f);
            BackColor = Tema.Flate;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false; MinimizeBox = false; ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterParent;
            ClientSize = new Size(560, 230);

            var tl = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 4, Padding = new Padding(14, 14, 14, 0), BackColor = Tema.Flate };
            tl.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 120));
            tl.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f));
            tl.RowStyles.Add(new RowStyle(SizeType.Absolute, 46));
            tl.RowStyles.Add(new RowStyle(SizeType.Absolute, 46));
            tl.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));
            tbNavn = new TextBox { Name = "tbNavn", BorderStyle = BorderStyle.None, MaxLength = FraSystemer.MaksLengde };
            var navnFelt = new NxtFelt(tbNavn) { Dock = DockStyle.Fill, Height = 30, Margin = new Padding(3, 8, 3, 8) };
            cbType = new ComboBox { Name = "cbType", DropDownStyle = ComboBoxStyle.DropDownList, Dock = DockStyle.Fill, Margin = new Padding(3, 11, 3, 0) };
            cbType.Items.Add(T("SQL eller fil per steg"));
            cbType.Items.Add(T("Bare fil (CSV eller Excel)"));
            cbType.SelectedIndex = 0;
            tl.Controls.Add(new Label { Text = T("Navn"), AutoSize = true, Anchor = AnchorStyles.Left, Font = Tema.Halvfet(9.5f) }, 0, 0);
            tl.Controls.Add(navnFelt, 1, 0);
            tl.Controls.Add(new Label { Text = T("Type"), AutoSize = true, Anchor = AnchorStyles.Left, Font = Tema.Halvfet(9.5f) }, 0, 1);
            tl.Controls.Add(cbType, 1, 1);
            var info = new Label
            {
                AutoSize = true, MaximumSize = new Size(520, 0), ForeColor = Tema.Dempet, Margin = new Padding(3, 8, 3, 0),
                Text = T("Systemet lagres i programmappen under FraSystemer, så det kan velges i neste prosjekt. Prosjektet får mappingen fra malen uten kilder: fyll inn kolonnene fra systemet i Se/Endre mapping, og trykk «Lagre som Fra system» når mappingen er klar.")
            };
            tl.Controls.Add(info, 0, 2); tl.SetColumnSpan(info, 2);

            var knapper = new FlowLayoutPanel { Dock = DockStyle.Bottom, Height = 50, FlowDirection = FlowDirection.RightToLeft, Padding = new Padding(10) };
            var avbryt = new NxtKnapp(KnappStil.Vanlig) { Name = "btnAvbryt", Text = T("Avbryt"), DialogResult = DialogResult.Cancel, Width = 100, Height = 30 };
            var ok = new NxtKnapp(KnappStil.Hoved) { Name = "btnOk", Text = T("Lag Fra system"), Width = 140, Height = 30 };
            ok.Click += (s, e) =>
            {
                string feil = FraSystemer.SjekkNavn(this.rot, Navn);
                if (feil != null) { MessageBox.Show(this, feil, Text, MessageBoxButtons.OK, MessageBoxIcon.Warning); tbNavn.Focus(); return; }
                DialogResult = DialogResult.OK;
            };
            knapper.Controls.Add(avbryt); knapper.Controls.Add(ok);
            AcceptButton = ok; CancelButton = avbryt;

            Tema.SettTips(tips, tbNavn, T("Navnet på kildesystemet, f.eks. Visma Global eller SAP. Navnet blir navnet på mappen i FraSystemer."));
            tips.SetToolTip(cbType, T("SQL eller fil per steg: som M3, med egen SQL-tilkobling og spørringer, eller fil per steg. Bare fil: alle steg hentes fra filer i Kundefiler, uten SQL."));
            tips.SetToolTip(ok, T("Lager Fra system og deretter prosjektet."));
            tips.SetToolTip(avbryt, T("Lukker uten å lage noe."));

            Controls.Add(tl);
            Controls.Add(knapper);
            ActiveControl = tbNavn;
        }
    }
}
