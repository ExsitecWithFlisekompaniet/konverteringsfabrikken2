using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Konverteringsfabrikken
{
    public class HovedVindu : Form
    {
        private static readonly Color Lilla = Color.FromArgb(81, 18, 173);
        private static readonly Color LysLilla = Color.FromArgb(239, 234, 254);

        private Innstillinger inn;
        private List<StegDef> steg = new List<StegDef>();
        private AvstemmingFil avstemming = new AvstemmingFil();
        private CancellationTokenSource avbryt;

        private TextBox tbInstans, tbM3Db, tbVbDb, tbLogin, tbPassord, tbSkjema, tbDivi;
        private NumericUpDown nuFirma, nuFraAar;
        private CheckBox cbProve, cbTriggere;
        private FlowLayoutPanel stegPanel;
        private TextBox loggBoks;
        private ToolStripStatusLabel statusTekst;
        private Label lblPush;
        private FlowLayoutPanel valgLinje;

        /// <summary>Midtstiller alt på den lilla linjen i høyden: avkrysningsbokser, knapper og sitat får lik avstand over og under.</summary>
        private void MidtstillValgLinje()
        {
            if (valgLinje == null) return;
            int hoyde = valgLinje.ClientSize.Height;
            foreach (Control c in valgLinje.Controls)
            {
                int topp = Math.Max(0, (hoyde - c.Height) / 2);
                if (c.Margin.Top != topp || c.Margin.Bottom != 0)
                    c.Margin = new Padding(c.Margin.Left, topp, c.Margin.Right, 0);
            }
        }
        private Button btnStopp;
        private SplitContainer delt;
        private readonly List<Control> handlinger = new List<Control>();
        private readonly Dictionary<string, Label> statusEtiketter = new Dictionary<string, Label>();
        private readonly ToolTip tips = new ToolTip { AutoPopDelay = 20000 };

        public HovedVindu()
        {
            Text = "Konverteringsfabrikken " + Versjon.Nummer + " – M3 til Visma Business";
            Font = new Font("Segoe UI", 9f);
            Size = new Size(1280, 860);
            MinimumSize = new Size(1000, 640);
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = Tema.Bakgrunn;
            try { Icon = Icon.ExtractAssociatedIcon(Application.ExecutablePath); } catch (Exception) { }

            ByggVindu();
            Logg.NyLinje += SkrivLogg;
            inn = Innstillinger.Les(Program.KonfigFil);
            VisInnstillinger();
            LastMapping();
            Logg.Info("Konverteringsfabrikken " + Versjon.Nummer + " startet. Loggfil: " + Logg.Fil);
            if (!string.IsNullOrEmpty(inn.PassordMelding)) Logg.Advarsel(inn.PassordMelding);
            OppdaterPushStatus();
        }

        /// <summary>Viser etter versjonsnummeret om denne versjonen er sendt til GitHub. Leser bare lokal Git, så det går fort.</summary>
        private async void OppdaterPushStatus()
        {
            var t = PushTilstand.Ukjent;
            try
            {
                string git = GitArkiv.FinnGit();
                t = git == null ? PushTilstand.IkkePushet : await Task.Run(() => new GitArkiv(Program.Rot, git, null).LesPushTilstand(Versjon.Tag));
            }
            catch (Exception) { }
            if (IsDisposed) return;
            switch (t)
            {
                case PushTilstand.Pushet:
                    lblPush.Text = "·  pushet til GitHub"; lblPush.ForeColor = Color.FromArgb(170, 240, 190); break;
                case PushTilstand.EndretEtterPush:
                    lblPush.Text = "·  endret etter push – ikke på GitHub"; lblPush.ForeColor = Color.FromArgb(255, 205, 160); break;
                case PushTilstand.IkkePushet:
                    lblPush.Text = "·  ikke pushet til GitHub"; lblPush.ForeColor = Color.FromArgb(255, 205, 160); break;
                default:
                    lblPush.Text = ""; break;
            }
        }

        // ================================================================ oppbygging

        private void ByggVindu()
        {
            var topp = new Panel { Dock = DockStyle.Top, Height = 58, BackColor = Lilla };
            var tittel = new Label { Text = "Konverteringsfabrikken", ForeColor = Color.White, Font = new Font("Segoe UI Semibold", 17f), AutoSize = true, Location = new Point(16, 6) };
            topp.Controls.Add(tittel);
            var versjon = new Label { Text = "versjon " + Versjon.Nummer, ForeColor = Color.FromArgb(216, 207, 255), Font = new Font("Segoe UI", 10f), AutoSize = true, Location = new Point(16 + tittel.PreferredWidth + 4, 15) };
            topp.Controls.Add(versjon);
            lblPush = new Label { Text = "", ForeColor = Color.FromArgb(216, 207, 255), Font = new Font("Segoe UI", 9f), AutoSize = true, Location = new Point(versjon.Right + 6, 16) };
            topp.Controls.Add(lblPush);
            topp.Controls.Add(new Label { Text = "M3  →  Visma Business   ·   regnskap, reskontro, lager og ordre", ForeColor = Color.FromArgb(216, 207, 255), AutoSize = true, Location = new Point(19, 36) });

            var innstillinger = new Panel { Dock = DockStyle.Top, Height = 192, Padding = new Padding(10, 8, 10, 4) };
            var innSkap = new RetroSkap { Tittel = "Tilkobling og utvalg", Dock = DockStyle.Fill, Padding = new Padding(12, 26, 12, 6) };
            innstillinger.Controls.Add(innSkap);
            var tl = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 8, RowCount = 4, BackColor = Color.Transparent };
            for (int i = 0; i < 8; i++) tl.ColumnStyles.Add(new ColumnStyle(i % 2 == 0 ? SizeType.AutoSize : SizeType.Percent, 25f));
            for (int i = 0; i < 4; i++) tl.RowStyles.Add(new RowStyle(SizeType.Absolute, 32f));

            tbInstans = new TextBox { Dock = DockStyle.Fill };
            tbM3Db = new TextBox { Dock = DockStyle.Fill };
            tbVbDb = new TextBox { Dock = DockStyle.Fill };
            tbLogin = new TextBox { Dock = DockStyle.Fill };
            tbPassord = new TextBox { Dock = DockStyle.Fill, UseSystemPasswordChar = true };
            tbSkjema = new TextBox { Dock = DockStyle.Fill };
            tbDivi = new TextBox { Dock = DockStyle.Fill, MaxLength = 3 };
            nuFirma = new NumericUpDown { Dock = DockStyle.Fill, Maximum = 999, Minimum = 0 };
            nuFraAar = new NumericUpDown { Dock = DockStyle.Fill, Minimum = 1990, Maximum = 2100, Value = 2015 };

            tl.Controls.Add(Etikett("SQL-instans"), 0, 0); tl.Controls.Add(Felt(tbInstans), 1, 0);
            tl.Controls.Add(Etikett("SQL-login"), 2, 0); tl.Controls.Add(Felt(tbLogin), 3, 0);
            tl.Controls.Add(Etikett("Passord"), 4, 0); tl.Controls.Add(Felt(tbPassord), 5, 0);
            var fellesTekst = new Label { Text = "Felles for M3 og Visma Business", AutoSize = true, Anchor = AnchorStyles.Left, Margin = new Padding(3, 8, 8, 0), ForeColor = Color.DimGray };
            tl.Controls.Add(fellesTekst, 6, 0); tl.SetColumnSpan(fellesTekst, 2);
            tl.Controls.Add(Etikett("M3-database"), 0, 1); tl.Controls.Add(Felt(tbM3Db), 1, 1);
            tl.Controls.Add(Etikett("M3-skjema"), 2, 1); tl.Controls.Add(Felt(tbSkjema), 3, 1);
            tl.Controls.Add(Etikett("VB-database"), 4, 1); tl.Controls.Add(Felt(tbVbDb), 5, 1);
            tl.Controls.Add(Etikett("Firma (CONO)"), 0, 2); tl.Controls.Add(Felt(nuFirma), 1, 2);
            tl.Controls.Add(Etikett("Divisjon (DIVI)"), 2, 2); tl.Controls.Add(Felt(tbDivi), 3, 2);
            tl.Controls.Add(Etikett("Hovedbok fra år"), 4, 2); tl.Controls.Add(Felt(nuFraAar), 5, 2);
            tips.SetToolTip(tbInstans, "SQL Server-instansen der både M3- og Visma Business-databasen ligger, f.eks. SERVER eller SERVER\\INSTANS");
            tips.SetToolTip(tbVbDb, "Firmadatabasen i Visma Business, f.eks. F0001");
            tips.SetToolTip(tbLogin, "SQL Server-login (SQL-pålogging). Brukes mot både M3 og Visma Business.");
            tips.SetToolTip(tbPassord, "Lagres kryptert (Windows DPAPI) for innlogget Windows-bruker. Logger du på som en annen bruker, må passordet skrives inn på nytt.");

            var knapper = new FlowLayoutPanel { Dock = DockStyle.Fill, FlowDirection = FlowDirection.LeftToRight, Margin = new Padding(0), BackColor = Color.Transparent };
            knapper.Controls.Add(Liten("Test tilkoblinger", TestTilkoblinger));
            knapper.Controls.Add(Liten("Lagre innstillinger", (s, e) => { LesInnstillinger(); inn.Lagre(Program.KonfigFil); Logg.Ok("Innstillinger lagret"); }));
            knapper.Controls.Add(Liten("Valider mapping", Valider));
            knapper.Controls.Add(Liten("Last mapping på nytt", (s, e) => LastMapping()));
            knapper.Controls.Add(Liten("Ta backup av VB-databasen", TaBackup));
            knapper.Controls.Add(Liten("Gjenopprett VB-databasen", Gjenopprett));
            knapper.Controls.Add(Liten("Åpne mappe", (s, e) => System.Diagnostics.Process.Start(Program.Rot)));
            tl.Controls.Add(knapper, 0, 3); tl.SetColumnSpan(knapper, 8);
            innSkap.Controls.Add(tl);

            var valg = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 60, BackColor = LysLilla, Padding = new Padding(12, 0, 0, 0), FlowDirection = FlowDirection.LeftToRight, WrapContents = false };
            cbProve = new CheckBox { Text = "Prøvekjøring – alt rulles tilbake etter kjøring", Checked = true, AutoSize = true, Margin = new Padding(0, 5, 40, 0), Font = new Font("Segoe UI Semibold", 9f) };
            cbTriggere = new CheckBox { Text = "Kjør databasetriggere i Visma Business under import", AutoSize = true, Margin = new Padding(0, 5, 40, 0) };
            cbProve.CheckedChanged += (s, e) => { cbProve.ForeColor = cbProve.Checked ? Color.Black : Color.FromArgb(192, 0, 0); cbProve.Text = cbProve.Checked ? "Prøvekjøring – alt rulles tilbake etter kjøring" : "SKARP KJØRING – data lagres i Visma Business"; };
            var veiledning = new RetroKnapp(KnappStil.Vanlig) { Text = "Brukerveiledning (PDF)", AutoSize = true, Height = 27, Margin = new Padding(0, 0, 0, 0) };
            veiledning.Click += (s, e) => ApneVeiledning();
            var github = new RetroKnapp(KnappStil.Hoved) { Text = "Push til GitHub", AutoSize = true, Height = 27, Margin = new Padding(8, 0, 0, 0) };
            github.Click += PushTilGitHub;
            handlinger.Add(github);
            tips.SetToolTip(github, "Arkiverer en testet versjon av programmet i GitHub-repoet: commit, versjonsmerke og push.\nLogg, innstillinger og nummerkart sendes aldri.");
            var sitat = new Label { AutoSize = false, AutoEllipsis = true, Height = 60, Width = 300, Margin = new Padding(16, 0, 0, 0), TextAlign = ContentAlignment.MiddleRight, ForeColor = Color.FromArgb(90, 60, 150), Font = new Font("Segoe UI", 10f, FontStyle.Bold | FontStyle.Italic) };
            try
            {
                var valgt = Sitater.Velg(Sitater.Les(Path.Combine(Program.Rot, "konfig", "sitater.txt")), Path.Combine(Program.LoggMappe, "sist_sitat.txt"), new Random());
                if (valgt != null) { sitat.Text = valgt.ToString(); tips.SetToolTip(sitat, valgt.ToString()); }
            }
            catch (Exception) { }
            valg.Controls.Add(cbProve); valg.Controls.Add(cbTriggere); valg.Controls.Add(veiledning); valg.Controls.Add(github); valg.Controls.Add(sitat);
            valg.Resize += (s, e) => sitat.Width = Math.Max(100, valg.ClientSize.Width - sitat.Left - 16);
            valgLinje = valg;

            delt = new SplitContainer { Dock = DockStyle.Fill, FixedPanel = FixedPanel.Panel1 };
            delt.Panel1.Padding = new Padding(10, 8, 4, 8);

            var stegSkap = new RetroSkap { Tittel = "Importsteg", Ensfarget = true, Dock = DockStyle.Fill, Padding = new Padding(10, 24, 6, 8) };
            stegPanel = new FlowLayoutPanel { Dock = DockStyle.Fill, FlowDirection = FlowDirection.TopDown, WrapContents = false, AutoScroll = true, BackColor = Tema.Skap1 };
            var bunn = new FlowLayoutPanel { Dock = DockStyle.Bottom, Height = 52, FlowDirection = FlowDirection.LeftToRight, Padding = new Padding(0, 8, 0, 0), BackColor = Tema.Skap1 };
            var kjorAlle = Stor("Kjør alle aktive steg", KjorAlle, 190);
            var avstem = Stor("Avstem M3 mot Visma Business", Avstem, 230);
            btnStopp = new RetroKnapp(KnappStil.Fare) { Text = "Stopp", Width = 90, Height = 36, Enabled = false };
            btnStopp.Click += (s, e) => { if (avbryt != null) { avbryt.Cancel(); Logg.Advarsel("Stopp forespurt …"); } };
            bunn.Controls.Add(kjorAlle); bunn.Controls.Add(avstem); bunn.Controls.Add(btnStopp);
            stegSkap.Controls.Add(stegPanel);
            stegSkap.Controls.Add(bunn);
            delt.Panel1.Controls.Add(stegSkap);

            loggBoks = new TextBox { Multiline = true, ReadOnly = true, ScrollBars = ScrollBars.Vertical, WordWrap = true, BorderStyle = BorderStyle.None, Font = new Font("Consolas", 9.5f), BackColor = TvSkjerm.SkjermFarge, ForeColor = TvSkjerm.SkjermTekst };
            var tv = new TvSkjerm(loggBoks) { Dock = DockStyle.Fill };
            tips.SetToolTip(tv, "Klikk på KANAL-knappen for å slå blafringen av og på.");
            delt.Panel2.Controls.Add(tv);
            delt.Panel2.Controls.Add(new Label { Text = "Aktivitetsvinduet. Kopier inn feil og mangler herfra og inn til Claude for videre utvikling.", Dock = DockStyle.Top, Height = 22, ForeColor = Lilla, Font = new Font("Segoe UI Semibold", 9f), TextAlign = ContentAlignment.MiddleLeft });
            delt.Panel2.Padding = new Padding(4, 8, 10, 8);

            var status = new StatusStrip { RenderMode = ToolStripRenderMode.System, BackColor = Tema.Skap2 };
            statusTekst = new ToolStripStatusLabel("Klar") { ForeColor = Lilla, Font = new Font("Segoe UI Semibold", 9f) };
            status.Items.Add(statusTekst);

            Controls.Add(delt);
            Controls.Add(valg);
            Controls.Add(innstillinger);
            Controls.Add(topp);
            Controls.Add(status);
        }

        private void ApneVeiledning()
        {
            string fil = Path.Combine(Program.Rot, "Brukerveiledning.pdf");
            if (!File.Exists(fil))
            {
                MessageBox.Show(this, "Finner ikke " + fil, "Brukerveiledning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            try { System.Diagnostics.Process.Start(fil); }
            catch (Exception ex) { MessageBox.Show(this, "Kunne ikke åpne brukerveiledningen: " + ex.Message, "Brukerveiledning", MessageBoxButtons.OK, MessageBoxIcon.Warning); }
        }

        // ================================================================ GitHub

        private async void PushTilGitHub(object sender, EventArgs e)
        {
            string git = GitArkiv.FinnGit();
            if (git == null)
            {
                if (MessageBox.Show(this, "Git for Windows er ikke installert på denne maskinen. Det trengs for å sende programmet til GitHub.\n\nVil du åpne nedlastingssiden?",
                    "Push til GitHub", MessageBoxButtons.YesNo, MessageBoxIcon.Information) == DialogResult.Yes)
                {
                    try { System.Diagnostics.Process.Start(GitArkiv.NedlastingGit); } catch (Exception) { }
                }
                return;
            }

            var arkiv = new GitArkiv(Program.Rot, git, Logg.Info);
            GitStatus status = null;
            await Utfor("Leser Git-status", ct => { status = arkiv.LesStatus(); });
            if (status == null) return;

            using (var d = new PushDialog(status))
            {
                if (d.ShowDialog(this) != DialogResult.OK) return;
                string versjon = d.Versjon, beskrivelse = d.Beskrivelse, url = d.RepoUrl, navn = d.Navn, epost = d.Epost;
                bool ok = false;
                await Utfor("Sender til GitHub", ct => { arkiv.Publiser(versjon, beskrivelse, url, navn, epost); ok = true; });
                if (ok)
                {
                    string side = url.Trim().TrimEnd('/');
                    if (side.EndsWith(".git", StringComparison.OrdinalIgnoreCase)) side = side.Substring(0, side.Length - 4);
                    Logg.Ok(string.Format("{0} er arkivert på GitHub: {1}/releases/tag/{0}", versjon, side));
                    MessageBox.Show(this, string.Format("{0} er sendt til GitHub.\n\n{1}", versjon, side), "Push til GitHub", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                    MessageBox.Show(this, "Sendingen til GitHub feilet. Se loggen for detaljer.", "Push til GitHub", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                OppdaterPushStatus();
            }
        }

        private static Label Etikett(string t) { return new Label { Text = t, AutoSize = true, Anchor = AnchorStyles.Left, Margin = new Padding(3, 8, 8, 0) }; }

        /// <summary>Innskrivingsfelt som liten mørk TV-skjerm.</summary>
        private static RetroFelt Felt(Control c) { return new RetroFelt(c) { Dock = DockStyle.Fill, Margin = new Padding(2, 2, 8, 2) }; }

        private Button Liten(string tekst, EventHandler klikk)
        {
            var b = new RetroKnapp(KnappStil.Vanlig) { Text = tekst, AutoSize = true, Height = 27, Margin = new Padding(3, 4, 6, 3) };
            b.Click += klikk;
            handlinger.Add(b);
            return b;
        }

        private Button Stor(string tekst, EventHandler klikk, int bredde)
        {
            var b = new RetroKnapp(KnappStil.Hoved) { Text = tekst, Width = bredde, Height = 36, Font = new Font("Segoe UI Semibold", 9.5f) };
            b.Click += klikk;
            handlinger.Add(b);
            return b;
        }

        // ================================================================ innstillinger

        private void VisInnstillinger()
        {
            tbInstans.Text = inn.SqlInstans; tbM3Db.Text = inn.M3Database; tbVbDb.Text = inn.VbDatabase;
            tbLogin.Text = inn.SqlLogin; tbPassord.Text = inn.SqlPassord;
            tbSkjema.Text = inn.M3Skjema; tbDivi.Text = inn.Divisjon;
            nuFirma.Value = Math.Max(nuFirma.Minimum, Math.Min(nuFirma.Maximum, inn.Firma));
            nuFraAar.Value = Math.Max(nuFraAar.Minimum, Math.Min(nuFraAar.Maximum, inn.FraAar));
            cbTriggere.Checked = inn.KjorTriggere;
        }

        private void LesInnstillinger()
        {
            inn.SqlInstans = tbInstans.Text.Trim(); inn.M3Database = tbM3Db.Text.Trim(); inn.VbDatabase = tbVbDb.Text.Trim();
            inn.SqlLogin = tbLogin.Text.Trim(); inn.SqlPassord = tbPassord.Text;
            inn.M3Skjema = tbSkjema.Text.Trim();
            inn.Divisjon = tbDivi.Text.Trim(); inn.Firma = (int)nuFirma.Value; inn.FraAar = (int)nuFraAar.Value;
            inn.KjorTriggere = cbTriggere.Checked;
        }

        private Motor NyMotor()
        {
            LesInnstillinger();
            return new Motor(inn, new Transformasjoner(Program.KodeMappe, inn));
        }

        // ================================================================ steg-knapper

        private void LastMapping()
        {
            var feil = new List<string>();
            steg = MappingLaster.LesSteg(Program.MappingMappe, feil);
            avstemming = MappingLaster.LesAvstemming(Program.MappingMappe, feil);
            foreach (var f in feil) Logg.Feil(f);

            foreach (var c in stegPanel.Controls.OfType<Control>().ToList())
            {
                foreach (var b in c.Controls.OfType<Control>()) handlinger.Remove(b);
                c.Dispose();
            }
            stegPanel.Controls.Clear();
            statusEtiketter.Clear();

            string gruppe = null;
            foreach (var s in steg)
            {
                if (s.Gruppe != gruppe)
                {
                    gruppe = s.Gruppe;
                    stegPanel.Controls.Add(new Label { Text = (gruppe ?? "Øvrig").ToUpperInvariant(), AutoSize = true, ForeColor = Lilla, Font = new Font("Segoe UI Semibold", 8.5f), Margin = new Padding(2, 12, 0, 2) });
                }
                var rad = new Panel { Width = 620, Height = 42, Margin = new Padding(0, 2, 0, 2) };
                // Begge avkrysningsboksene har samme høyde som stegknappen og ruten midtstilt, så de står på linje med hverandre og knappen
                var aktiv = new CheckBox { Checked = s.ErAktiv, AutoSize = false, Size = new Size(20, 38), Location = new Point(2, 2), CheckAlign = ContentAlignment.MiddleLeft };
                var kilde = new CheckBox { Text = "Fil/SQL", Checked = !inn.FraFil(s.Id), AutoSize = false, Size = new Size(70, 38), Location = new Point(24, 2), CheckAlign = ContentAlignment.MiddleLeft, TextAlign = ContentAlignment.MiddleLeft };
                var b = new RetroKnapp(KnappStil.Steg)
                {
                    Text = s.Knapp, Width = 250, Height = 38, Location = new Point(96, 2), TextAlign = ContentAlignment.MiddleLeft,
                    Font = new Font("Segoe UI Semibold", 9.5f), Padding = new Padding(10, 0, 0, 0)
                };
                var lokalt = s;
                b.Click += async (o, e) => await KjorEtt(lokalt);
                var vis = new RetroKnapp(KnappStil.Vanlig) { Text = "Forhåndsvis", Width = 92, Height = 38, Location = new Point(352, 2) };
                vis.Click += async (o, e) => await Forhandsvis(lokalt);
                var st = new Label { Text = "–", AutoSize = false, Width = 170, Height = 36, Location = new Point(450, 3), TextAlign = ContentAlignment.MiddleLeft, ForeColor = Color.DimGray, AutoEllipsis = true };
                st.Text = HvileTekst(s);
                VisAktiv(s, b, st, s.ErAktiv);
                aktiv.CheckedChanged += (o, e) => SettAktiv(lokalt, aktiv, b, st);
                kilde.CheckedChanged += (o, e) => SettKilde(lokalt, kilde, b, st);
                tips.SetToolTip(aktiv, "Kryss av for at steget skal være med i «Kjør alle aktive steg». Lagres i mapping\\" + s.Fil + ".");
                VisKilde(lokalt, kilde, b);
                rad.Controls.Add(aktiv); rad.Controls.Add(kilde); rad.Controls.Add(b); rad.Controls.Add(vis); rad.Controls.Add(st);
                handlinger.Add(aktiv); handlinger.Add(kilde); handlinger.Add(b); handlinger.Add(vis);
                statusEtiketter[s.Id] = st;
                stegPanel.Controls.Add(rad);
            }
            Logg.Info(string.Format("Lastet {0} steg og {1} avstemmingskontroller fra mapping-mappen", steg.Count, avstemming.Kontroller.Count));
        }

        private void VisAktiv(StegDef s, Button b, Label st, bool aktiv)
        {
            var rk = b as RetroKnapp;
            if (rk != null) rk.Stil = aktiv ? KnappStil.Steg : KnappStil.StegAv;
            if (!aktiv) { st.Text = "deaktivert"; st.ForeColor = Color.DimGray; }
            else if (st.Text == "deaktivert") st.Text = HvileTekst(s);
        }

        /// <summary>Teksten i statusfeltet før steget er kjørt: deaktivert, filnavnet når steget leser fra fil, ellers en strek.</summary>
        private string HvileTekst(StegDef s)
        {
            if (!s.ErAktiv) return "deaktivert";
            if (inn.FraFil(s.Id))
            {
                string fil = inn.Kilde(s.Id).Fil;
                return "fil: " + (string.IsNullOrEmpty(fil) ? "ikke valgt" : Path.GetFileName(fil));
            }
            return "–";
        }

        /// <summary>Verktøytips på knappen og avkrysningsboksen Fil/SQL viser hvor steget henter data fra.</summary>
        private void VisKilde(StegDef s, CheckBox kilde, Button b)
        {
            bool fil = inn.FraFil(s.Id);
            string sti = inn.Kilde(s.Id).Fil;
            string hvor = fil ? "Kilde: fil " + (string.IsNullOrEmpty(sti) ? "(ikke valgt)" : sti) : "Kilde: M3 (SQL)";
            tips.SetToolTip(kilde, "Fil/SQL: avkrysset henter steget data fra M3 med SQL. Uten kryss hentes data fra en CSV- eller Excel-fil,\n" +
                "der overskriftene heter som M3-kolonnene i mappingen. Valget og filen huskes i konfig\\innstillinger.json.\n\n" + hvor);
            tips.SetToolTip(b, string.Format("{0}\n\nMål: {1}\nFil: mapping\\{2}\n{3}{4}", s.Beskrivelse, s.MaalTabell, s.Fil, hvor,
                string.IsNullOrEmpty(s.Merknad) ? "" : "\n\nMerk: " + s.Merknad));
        }

        private bool settKildeIGang;

        /// <summary>Avkrysset: SQL mot M3. Uten kryss: spør etter fil (forrige fil foreslås) og husk valget i innstillinger.json.
        /// Avbrytes filvalget, står steget fortsatt på SQL.</summary>
        private void SettKilde(StegDef s, CheckBox cb, Button b, Label st)
        {
            if (settKildeIGang) return;
            var forrige = inn.Kilde(s.Id);
            string fil = forrige.Fil ?? "";
            if (!cb.Checked)
            {
                using (var d = new OpenFileDialog
                {
                    Title = "Velg fil for «" + s.Knapp + "» (overskrifter som M3-kolonnene)",
                    Filter = FilKilde.Filter,
                    CheckFileExists = true,
                    RestoreDirectory = true
                })
                {
                    try
                    {
                        if (fil.Length > 0)
                        {
                            string mappe = Path.GetDirectoryName(fil);
                            if (!string.IsNullOrEmpty(mappe) && Directory.Exists(mappe)) d.InitialDirectory = mappe;
                            d.FileName = Path.GetFileName(fil);
                        }
                    }
                    catch (ArgumentException) { }
                    if (d.ShowDialog(this) != DialogResult.OK)
                    {
                        settKildeIGang = true;
                        cb.Checked = true;
                        settKildeIGang = false;
                        Logg.Info(string.Format("«{0}»: ingen fil valgt, steget henter fortsatt fra M3.", s.Knapp));
                        return;
                    }
                    fil = d.FileName;
                }
            }
            try
            {
                inn.SettKilde(s.Id, cb.Checked, fil);
                inn.LagreStegKilder(Program.KonfigFil);
                if (cb.Checked) Logg.Info(string.Format("«{0}» henter fra M3 med SQL (lagret i konfig\\innstillinger.json)", s.Knapp));
                else Logg.Info(string.Format("«{0}» henter fra filen {1} (lagret i konfig\\innstillinger.json)", s.Knapp, fil));
            }
            catch (Exception ex)
            {
                Logg.Feil(string.Format("Kunne ikke lagre kilden for «{0}» i innstillinger.json: {1}", s.Knapp, ex.Message));
            }
            if (s.ErAktiv) { st.Text = HvileTekst(s); st.ForeColor = Color.DimGray; }
            VisKilde(s, cb, b);
        }

        /// <summary>Slår steget av eller på og lagrer det i mapping-filen ("Aktiv").</summary>
        private void SettAktiv(StegDef s, CheckBox cb, Button b, Label st)
        {
            if (cb.Checked == s.ErAktiv) return;
            try
            {
                MappingLaster.SettAktiv(Path.Combine(Program.MappingMappe, s.Fil), cb.Checked);
                s.Aktiv = cb.Checked;
                VisAktiv(s, b, st, cb.Checked);
                Logg.Info(string.Format("«{0}» er {1} (lagret i mapping\\{2})", s.Knapp, cb.Checked ? "aktivert" : "deaktivert", s.Fil));
            }
            catch (Exception ex)
            {
                Logg.Feil(string.Format("Kunne ikke lagre «{0}» i {1}: {2}", s.Knapp, s.Fil, ex.Message));
                cb.Checked = s.ErAktiv;
            }
        }

        // ================================================================ handlinger

        private async Task Utfor(string beskrivelse, Action<CancellationToken> arbeid)
        {
            avbryt = new CancellationTokenSource();
            foreach (var c in handlinger) c.Enabled = false;
            btnStopp.Enabled = true;
            statusTekst.Text = beskrivelse + " …";
            Cursor = Cursors.AppStarting;
            try
            {
                var token = avbryt.Token;
                await Task.Run(() => arbeid(token));
                statusTekst.Text = "Klar";
            }
            catch (OperationCanceledException) { Logg.Advarsel("Stoppet av bruker. Steget ble rullet tilbake."); statusTekst.Text = "Stoppet"; }
            catch (Exception ex) { Logg.Feil(ex.Message); statusTekst.Text = "Feil – se logg"; }
            finally
            {
                foreach (var c in handlinger) c.Enabled = true;
                btnStopp.Enabled = false;
                Cursor = Cursors.Default;
            }
        }

        private bool BekreftSkarp(string hva)
        {
            if (cbProve.Checked) return true;
            string db = tbVbDb.Text.Trim() + " på " + tbInstans.Text.Trim();
            return MessageBox.Show(this, string.Format("{0} skrives til Visma Business-databasen «{1}».\n\nHar du tatt backup? Fortsette?", hva, db),
                "Skarp kjøring", MessageBoxButtons.YesNo, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2) == DialogResult.Yes;
        }

        private async Task KjorEtt(StegDef s)
        {
            if (!s.ErAktiv) { Logg.Advarsel(s.Knapp + " er deaktivert. Kryss av for steget for å aktivere det."); return; }
            if (!BekreftSkarp("«" + s.Knapp + "»")) return;
            var motor = NyMotor();
            bool prove = cbProve.Checked;
            await Utfor(s.Knapp, ct => KjorOgVis(motor, s, prove, ct));
        }

        private void KjorOgVis(Motor motor, StegDef s, bool prove, CancellationToken ct)
        {
            SettStatus(s.Id, "kjører …", Color.DarkOrange);
            try
            {
                var r = motor.KjorSteg(s, prove, ct, n => BeginInvoke((Action)(() => statusTekst.Text = string.Format("{0}: {1:N0} rader lest", s.Knapp, n))));
                SettStatus(s.Id, string.Format("{0}{1:N0} skrevet{2}", prove ? "Prøve: " : "", r.Skrevet, r.Feil > 0 ? string.Format(", {0:N0} feil", r.Feil) : ""),
                    r.Feil > 0 ? Color.DarkOrange : (prove ? Color.SteelBlue : Color.ForestGreen));
            }
            catch (OperationCanceledException) { SettStatus(s.Id, "stoppet", Color.Firebrick); throw; }
            catch (Exception ex) { SettStatus(s.Id, "feilet", Color.Firebrick); Logg.Feil(string.Format("«{0}»: {1}", s.Knapp, ex.Message)); throw; }
        }

        private async void KjorAlle(object sender, EventArgs e)
        {
            var aktive = steg.Where(s => s.ErAktiv).ToList();
            if (aktive.Count == 0) { Logg.Advarsel("Ingen steg er aktive. Kryss av for stegene som skal kjøres."); return; }
            if (!BekreftSkarp(string.Format("Alle {0} aktive steg", aktive.Count))) return;
            var motor = NyMotor();
            bool prove = cbProve.Checked;
            await Utfor("Kjører alle steg", ct =>
            {
                if (prove) Logg.Info("Merk: i prøvekjøring rulles hvert steg tilbake, så steg som slår opp i tidligere steg kan melde feil.");
                foreach (var s in aktive)
                {
                    ct.ThrowIfCancellationRequested();
                    KjorOgVis(motor, s, prove, ct);
                }
                Logg.Ok("Alle steg er kjørt.");
            });
        }

        private void SettStatus(string id, string tekst, Color farge)
        {
            Label l;
            if (!statusEtiketter.TryGetValue(id, out l)) return;
            BeginInvoke((Action)(() => { l.Text = tekst; l.ForeColor = farge; }));
        }

        private async Task Forhandsvis(StegDef s)
        {
            var motor = NyMotor();
            DataTable dt = null;
            await Utfor("Forhåndsviser " + s.Knapp, ct => { dt = motor.Forhandsvis(s, 200); });
            if (dt != null)
            {
                int feil = dt.AsEnumerable().Count(r => !string.IsNullOrEmpty(r.Field<string>("_Feil")));
                string fra = inn.FraFil(s.Id) ? "filen " + Path.GetFileName(inn.Kilde(s.Id).Fil) : "M3";
                new Tabellvindu(string.Format("Forhåndsvisning – {0} → {1}", s.Knapp, s.MaalTabell),
                    string.Format("De første {0} radene fra {2}, slik de blir i Visma Business. {1} rader har merknader i kolonnen _Feil. Ingenting er skrevet.", dt.Rows.Count, feil, fra), dt).Show(this);
            }
        }

        private async void TestTilkoblinger(object sender, EventArgs e)
        {
            var motor = NyMotor();
            await Utfor("Tester tilkoblinger", ct => { foreach (var l in motor.TestTilkoblinger()) (l.StartsWith("OK") ? (Action<string>)Logg.Ok : Logg.Feil)(l); });
        }

        private async void Valider(object sender, EventArgs e)
        {
            var motor = NyMotor();
            await Utfor("Validerer mapping", ct =>
            {
                Logg.Info("Validerer mapping mot M3 og Visma Business …");
                int feil = motor.Valider(steg, avstemming);
                if (feil == 0) Logg.Ok("Alle steg er validert uten feil."); else Logg.Advarsel(string.Format("Validering fant {0} feil. Rett mapping-filene og trykk «Last mapping på nytt».", feil));
            });
        }

        private async void Avstem(object sender, EventArgs e)
        {
            var motor = NyMotor();
            DataTable dt = null;
            await Utfor("Avstemmer", ct => { dt = motor.Avstem(avstemming); });
            if (dt != null)
                new Tabellvindu("Avstemming M3 mot Visma Business", "Differanse = Visma Business − kilden. Kilden er M3, eller filen når steget er importert fra fil (kolonnen Kilde). Kontrollene ligger i mapping\\avstemming.json.", dt).Show(this);
        }

        private async void TaBackup(object sender, EventArgs e)
        {
            var motor = NyMotor();
            await Utfor("Tar backup", ct => { Logg.Info("Tar backup av Visma Business-databasen …"); Logg.Ok("Backup lagret på SQL-serveren: " + motor.TaBackup()); });
        }

        private async void Gjenopprett(object sender, EventArgs e)
        {
            var motor = NyMotor();
            string db = inn.VbDatabase;
            if (string.IsNullOrWhiteSpace(db)) { Logg.Feil("VB-database er ikke fylt inn."); return; }

            string mappe = null;
            await Utfor("Finner backupmappen", ct => { mappe = motor.FinnBackupMappe(); });

            string fil;
            using (var d = new OpenFileDialog
            {
                Title = "Velg backup som skal gjenopprettes over " + db,
                Filter = "SQL Server-backup (*.bak)|*.bak|Alle filer (*.*)|*.*",
                CheckFileExists = Motor.ErLokalInstans(inn.SqlInstans),
                RestoreDirectory = true
            })
            {
                if (!string.IsNullOrEmpty(mappe) && Directory.Exists(mappe)) d.InitialDirectory = mappe;
                if (d.ShowDialog(this) != DialogResult.OK) return;
                fil = d.FileName;
            }

            BackupInfo info = null;
            await Utfor("Leser backupfilen", ct => { info = motor.LesBackupInfo(fil); });
            if (info == null) return;

            bool backupForst;
            using (var b = new GjenopprettDialog(db, inn.SqlInstans, info, Motor.ErLokalInstans(inn.SqlInstans)))
            {
                if (b.ShowDialog(this) != DialogResult.OK) { Logg.Info("Gjenoppretting avbrutt."); return; }
                backupForst = b.BackupForst;
            }

            await Utfor("Gjenoppretter " + db, ct =>
            {
                if (backupForst)
                {
                    Logg.Info("Tar backup av nåværende database før gjenoppretting …");
                    Logg.Ok("Backup lagret på SQL-serveren: " + motor.TaBackup());
                }
                Logg.Info(string.Format("Gjenoppretter {0} fra {1} (tatt {2:dd.MM.yyyy HH:mm:ss}) …", db, Path.GetFileName(info.Fil), info.Tatt));
                motor.Gjenopprett(info);
                Logg.Ok(string.Format("{0} er gjenopprettet fra {1}.", db, Path.GetFileName(info.Fil)));
            });
        }

        // ================================================================ logg

        private void SkrivLogg(string linje)
        {
            if (IsDisposed) return;
            if (InvokeRequired) { BeginInvoke((Action<string>)SkrivLogg, linje); return; }
            loggBoks.AppendText(linje + Environment.NewLine);
        }

        protected override void OnShown(EventArgs e)
        {
            base.OnShown(e);
            MidtstillValgLinje();
            delt.Panel1MinSize = 400;
            delt.SplitterDistance = Math.Min(680, Math.Max(400, ClientSize.Width - 420));
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            Logg.NyLinje -= SkrivLogg;
            base.OnFormClosed(e);
        }
    }

    /// <summary>Bekreftelse før gjenoppretting. Viser hva som overskrives og krever at databasenavnet skrives inn.</summary>
    public class GjenopprettDialog : Form
    {
        private readonly CheckBox cbBackup;
        public bool BackupForst { get { return cbBackup.Checked; } }

        public GjenopprettDialog(string db, string instans, BackupInfo b, bool lokal)
        {
            Text = "Gjenopprett VB-databasen";
            Font = new Font("Segoe UI", 9f);
            BackColor = Tema.Skap1;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false; MinimizeBox = false;
            StartPosition = FormStartPosition.CenterParent;

            var tl = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, Padding = new Padding(12) };
            tl.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            tl.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f));
            int rad = 0;
            var advarsel = new Label
            {
                Text = string.Format("Databasen «{0}» på {1} overskrives med innholdet i backupen. Alle tilkoblinger mot databasen kobles fra, og arbeid som ikke er lagret i Visma Business går tapt.", db, instans),
                AutoSize = true, MaximumSize = new Size(550, 0), ForeColor = Color.FromArgb(192, 0, 0), Font = new Font("Segoe UI Semibold", 9f), Margin = new Padding(3, 0, 3, 10)
            };
            tl.Controls.Add(advarsel, 0, rad); tl.SetColumnSpan(advarsel, 2); rad++;

            Linje(tl, "Backupfil", b.Fil, rad++);
            Linje(tl, "Tatt", b.Tatt.HasValue ? b.Tatt.Value.ToString("dd.MM.yyyy HH:mm:ss") : "ukjent", rad++);
            Linje(tl, "Tatt av database", b.Database + (string.IsNullOrEmpty(b.Server) ? "" : " på " + b.Server), rad++);
            Linje(tl, "Overskriver", db + " på " + instans, rad++);

            var merknader = new List<string>();
            if (!string.Equals(b.Database, db, StringComparison.OrdinalIgnoreCase))
                merknader.Add(string.Format("Backupen er tatt av en annen database ({0}).", b.Database));
            if (b.Antall > 1) merknader.Add(string.Format("Filen inneholder {0} backuper. Den første gjenopprettes.", b.Antall));
            if (!lokal) merknader.Add("SQL Server kjører på en annen maskin. Stien til filen må finnes på SQL-serveren.");
            if (merknader.Count > 0)
            {
                var m = new Label { Text = "Merk: " + string.Join(" ", merknader), AutoSize = true, MaximumSize = new Size(550, 0), ForeColor = Color.DarkOrange, Margin = new Padding(3, 8, 3, 0) };
                tl.Controls.Add(m, 0, rad); tl.SetColumnSpan(m, 2); rad++;
            }

            cbBackup = new CheckBox { Text = "Ta backup av nåværende database først", Checked = true, AutoSize = true, Margin = new Padding(3, 12, 3, 3) };
            tl.Controls.Add(cbBackup, 0, rad); tl.SetColumnSpan(cbBackup, 2); rad++;

            var lBekreft = new Label { Text = string.Format("Skriv databasenavnet «{0}» for å bekrefte:", db), AutoSize = true, Margin = new Padding(3, 12, 3, 3) };
            tl.Controls.Add(lBekreft, 0, rad); tl.SetColumnSpan(lBekreft, 2); rad++;
            var tbBekreft = new TextBox();
            var bekreftFelt = new RetroFelt(tbBekreft) { Width = 210, Height = 28 };
            tl.Controls.Add(bekreftFelt, 0, rad); tl.SetColumnSpan(bekreftFelt, 2); rad++;

            var knapper = new FlowLayoutPanel { Dock = DockStyle.Bottom, Height = 44, FlowDirection = FlowDirection.RightToLeft, Padding = new Padding(8) };
            var avbryt = new RetroKnapp(KnappStil.Vanlig) { Text = "Avbryt", DialogResult = DialogResult.Cancel, Width = 90, Height = 30 };
            var ok = new RetroKnapp(KnappStil.Fare) { Text = "Gjenopprett", DialogResult = DialogResult.OK, Width = 110, Height = 30, Enabled = false };
            tbBekreft.TextChanged += (s, e) => ok.Enabled = string.Equals(tbBekreft.Text.Trim(), db, StringComparison.OrdinalIgnoreCase);
            knapper.Controls.Add(avbryt); knapper.Controls.Add(ok);
            CancelButton = avbryt;
            AcceptButton = ok;

            ClientSize = new Size(580, merknader.Count > 0 ? 385 : 345);
            Controls.Add(tl);
            Controls.Add(knapper);
            ActiveControl = tbBekreft;
        }

        private static void Linje(TableLayoutPanel tl, string etikett, string verdi, int rad)
        {
            tl.Controls.Add(new Label { Text = etikett, AutoSize = true, ForeColor = Color.DimGray, Margin = new Padding(3, 3, 12, 3) }, 0, rad);
            tl.Controls.Add(new Label { Text = verdi, AutoSize = true, MaximumSize = new Size(420, 0), Margin = new Padding(3) }, 1, rad);
        }
    }

    /// <summary>Spør etter versjon, beskrivelse og GitHub-adresse før push. Krever at brukeren bekrefter at versjonen er testet.</summary>
    public class PushDialog : Form
    {
        private readonly TextBox tbUrl, tbVersjon, tbBeskrivelse, tbNavn, tbEpost;
        private readonly CheckBox cbTestet;
        private readonly Button ok;
        private readonly bool trengerBruker;
        private readonly ToolTip tips = new ToolTip();

        public string RepoUrl { get { return tbUrl.Text.Trim(); } }
        public string Versjon { get { return tbVersjon.Text.Trim(); } }
        public string Beskrivelse { get { return tbBeskrivelse.Text.Trim(); } }
        public string Navn { get { return tbNavn.Text.Trim(); } }
        public string Epost { get { return tbEpost.Text.Trim(); } }

        public PushDialog(GitStatus status)
        {
            trengerBruker = !status.HarBruker;
            Text = "Push til GitHub";
            Font = new Font("Segoe UI", 9f);
            BackColor = Tema.Skap1;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false; MinimizeBox = false;
            StartPosition = FormStartPosition.CenterParent;
            ClientSize = new Size(560, trengerBruker ? 400 : 336);

            var tl = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, Padding = new Padding(12) };
            tl.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            tl.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f));

            string info = !status.ErRepo
                ? "Første gang: programmappen gjøres til et Git-repo og kobles til GitHub. Repoet på GitHub må finnes og være tomt."
                : string.Format("Gren: {0}   ·   Siste versjon: {1}   ·   {2} endrede filer", status.Gren, status.SisteVersjon ?? "ingen", status.Endringer);
            var lInfo = new Label { Text = info, AutoSize = true, MaximumSize = new Size(530, 0), ForeColor = Color.DimGray, Margin = new Padding(3, 0, 3, 10) };
            tl.Controls.Add(lInfo, 0, 0); tl.SetColumnSpan(lInfo, 2);

            tbUrl = new TextBox { Dock = DockStyle.Fill, Text = status.RepoUrl ?? GitArkiv.StandardRepo };
            tbVersjon = new TextBox { Width = 100, Text = Konverteringsfabrikken.Versjon.Tag, ReadOnly = true };
            tbBeskrivelse = new TextBox { Dock = DockStyle.Fill, Multiline = true, Height = 90, ScrollBars = ScrollBars.Vertical };
            tbNavn = new TextBox { Dock = DockStyle.Fill, Text = Environment.UserName };
            tbEpost = new TextBox { Dock = DockStyle.Fill };

            int rad = 1;
            Legg(tl, "GitHub-repo", new RetroFelt(tbUrl) { Dock = DockStyle.Fill, Height = 28 }, rad++);
            Legg(tl, "Versjon", new RetroFelt(tbVersjon) { Width = 110, Height = 28 }, rad++);
            tips.SetToolTip(tbVersjon, "Programmets versjonsnummer, slik det vises øverst i vinduet. Endres i src\\Versjon.cs.");
            Legg(tl, "Hva er endret og testet", new RetroFelt(tbBeskrivelse) { Dock = DockStyle.Fill, Height = 96 }, rad++);
            if (trengerBruker)
            {
                Legg(tl, "Ditt navn", new RetroFelt(tbNavn) { Dock = DockStyle.Fill, Height = 28 }, rad++);
                Legg(tl, "Din e-post", new RetroFelt(tbEpost) { Dock = DockStyle.Fill, Height = 28 }, rad++);
            }
            cbTestet = new CheckBox { Text = "Denne versjonen er testet (enhetstester, Valider mapping og prøvekjøring)", AutoSize = true, Margin = new Padding(3, 10, 3, 3) };
            tl.Controls.Add(cbTestet, 0, rad); tl.SetColumnSpan(cbTestet, 2); rad++;
            var merk = new Label { Text = "Logg, innstillinger, nummerkart og exe-filen sendes ikke.", AutoSize = true, ForeColor = Color.DimGray };
            tl.Controls.Add(merk, 0, rad); tl.SetColumnSpan(merk, 2); rad++;

            var knapper = new FlowLayoutPanel { Dock = DockStyle.Bottom, Height = 44, FlowDirection = FlowDirection.RightToLeft, Padding = new Padding(8) };
            var avbryt = new RetroKnapp(KnappStil.Vanlig) { Text = "Avbryt", DialogResult = DialogResult.Cancel, Width = 90, Height = 30 };
            ok = new RetroKnapp(KnappStil.Hoved) { Text = "Push til GitHub", Width = 130, Height = 30, Enabled = false };
            ok.Click += Godkjenn;
            knapper.Controls.Add(avbryt); knapper.Controls.Add(ok);
            CancelButton = avbryt;

            EventHandler sjekk = (s, e) => ok.Enabled = cbTestet.Checked && Versjon.Length > 0 && Beskrivelse.Length > 0 && RepoUrl.Length > 0;
            cbTestet.CheckedChanged += sjekk; tbVersjon.TextChanged += sjekk; tbBeskrivelse.TextChanged += sjekk; tbUrl.TextChanged += sjekk;

            Controls.Add(tl);
            Controls.Add(knapper);
            ActiveControl = tbBeskrivelse;
        }

        private static void Legg(TableLayoutPanel tl, string tekst, Control c, int rad)
        {
            tl.Controls.Add(new Label { Text = tekst, AutoSize = true, Anchor = AnchorStyles.Left | AnchorStyles.Top, Margin = new Padding(3, 6, 10, 0) }, 0, rad);
            tl.Controls.Add(c, 1, rad);
        }

        private void Godkjenn(object sender, EventArgs e)
        {
            string feil = GitArkiv.SjekkRepoUrl(RepoUrl);
            if (feil == null && !GitArkiv.GyldigVersjon(Versjon)) feil = "Versjonen må ha formen v1.0 eller v1.0.1.";
            if (feil == null && trengerBruker && (Navn.Length == 0 || Epost.IndexOf('@') < 1)) feil = "Fyll inn navn og en gyldig e-postadresse. De står som forfatter av versjonen på GitHub.";
            if (feil != null) { MessageBox.Show(this, feil, Text, MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
            DialogResult = DialogResult.OK;
        }
    }

    /// <summary>Viser en tabell (forhåndsvisning eller avstemming) med eksport til CSV.</summary>
    public class Tabellvindu : Form
    {
        private readonly DataTable data;

        public Tabellvindu(string tittel, string forklaring, DataTable data)
        {
            this.data = data;
            Text = tittel;
            Size = new Size(1150, 620);
            StartPosition = FormStartPosition.CenterParent;
            Font = new Font("Segoe UI", 9f);

            var grid = new DataGridView
            {
                Dock = DockStyle.Fill, DataSource = data, ReadOnly = true, AllowUserToAddRows = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.DisplayedCells, BackgroundColor = Color.White,
                RowHeadersVisible = false
            };
            grid.CellFormatting += (s, e) =>
            {
                var navn = grid.Columns[e.ColumnIndex].Name;
                if ((navn == "Status" || navn == "_Feil") && e.Value != null && e.Value.ToString() != "" && e.Value.ToString() != "OK")
                    e.CellStyle.BackColor = Color.FromArgb(255, 228, 225);
                else if (navn == "Status" && e.Value != null && e.Value.ToString() == "OK")
                    e.CellStyle.BackColor = Color.FromArgb(226, 245, 226);
            };
            var topp = new Panel { Dock = DockStyle.Top, Height = 40 };
            topp.Controls.Add(new Label { Text = forklaring, AutoSize = true, Location = new Point(10, 12) });
            var eksport = new RetroKnapp(KnappStil.Vanlig) { Text = "Eksporter CSV", Dock = DockStyle.Right, Width = 120 };
            eksport.Click += Eksporter;
            topp.Controls.Add(eksport);
            Controls.Add(grid);
            Controls.Add(topp);
        }

        private void Eksporter(object sender, EventArgs e)
        {
            using (var d = new SaveFileDialog { Filter = "CSV (*.csv)|*.csv", FileName = "eksport.csv" })
            {
                if (d.ShowDialog(this) != DialogResult.OK) return;
                var sb = new StringBuilder();
                sb.AppendLine(string.Join(";", data.Columns.Cast<DataColumn>().Select(c => c.ColumnName)));
                foreach (DataRow r in data.Rows)
                    sb.AppendLine(string.Join(";", r.ItemArray.Select(v => "\"" + Transformasjoner.Tekst(v).Replace("\"", "\"\"") + "\"")));
                File.WriteAllText(d.FileName, sb.ToString(), new UTF8Encoding(true));
            }
        }
    }
}
