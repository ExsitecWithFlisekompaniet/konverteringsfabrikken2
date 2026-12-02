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

        private static string T(string tekst, params object[] a) { return Sprak.T(tekst, a); }

        private Innstillinger inn;
        private List<StegDef> steg = new List<StegDef>();
        /// <summary>Om stegknappene sist ble bygget for Visma NXT (null = ikke bygget ennå). Fra 1.63.</summary>
        private bool? stegForNxt;
        /// <summary>Stegene som vises: alle for Visma Business, og bare de med NxtTabell for Visma NXT (fra 1.63).</summary>
        private List<StegDef> VisteSteg { get { return inn.TilNxt ? steg.Where(NxtImport.StoetterNxt).ToList() : steg; } }
        private AvstemmingFil avstemming = new AvstemmingFil();
        private CancellationTokenSource avbryt;

        private TextBox tbInstans, tbM3Db, tbVbDb, tbLogin, tbPassord, tbSkjema, tbDivi;
        private TextBox tbM3Instans, tbM3Login, tbM3Passord, tbNxtFirma, tbNxtKlient, tbNxtHemmelighet;
        private ComboBox cbFraSystem, cbTilSystem;
        private Label fraFilInfo, lblM3Db, lblSkjema;
        private bool fyllerFraListe;
        private TableLayoutPanel fraTabell;
        private bool? stegForKunFil;
        private Label lblTilSystem;
        private TableLayoutPanel vbTabell, nxtTabell;
        private Label nxtVarsel, undertittel;
        private NumericUpDown nuFirma, nuFraAar;
        private CheckBox cbProve, cbTriggere;
        private ComboBox cbSprak;
        private FlowLayoutPanel stegPanel;
        private TextBox loggBoks, loggBoks2;
        private Label sitat;
        private LogoFelt logo;
        private string sitatTekst;
        private Label statusTekst;
        private NxtKnapp github;   // Push til GitHub i topplinjen (fra 1.100), med «Ikke» i rødt når versjonen ikke er pushet
        private FlowLayoutPanel valgLinje, valgLinje2;
        private Button btnStopp;
        private DataImportVindu dataImportVindu;
        private SplitContainer delt;
        private NxtFaner faner;
        private bool importKlar;
        private bool vist;
        private readonly List<Control> handlinger = new List<Control>();
        private readonly Dictionary<string, Label> statusEtiketter = new Dictionary<string, Label>();
        /// <summary>Siste resultat per steg, så statusfeltet kan vises på nytt på et annet språk.</summary>
        private readonly Dictionary<string, StegStatus> stegStatus = new Dictionary<string, StegStatus>();
        private readonly ToolTip tips = new ToolTip { AutoPopDelay = 30000, ShowAlways = true };

        private enum Tilstand { Kjorer, Ferdig, Stoppet, Feilet }
        private class StegStatus { public Tilstand Tilstand; public StegResultat Resultat; }

        /// <summary>Satt når brukeren trykker «Bytt prosjekt»: Program.Main viser da prosjektvalget igjen (fra 1.73).</summary>
        public bool ByttProsjekt { get; private set; }

        public HovedVindu()
        {
            Font = Tema.Skrift(9f);
            // Språket og vindusstørrelsen som var valgt sist, leses før vinduet bygges
            inn = Innstillinger.Les(Program.KonfigFil);
            // Standard første gang: 1560 px bredt (fra 1.43), så knappelinjen over stegene får plass på én rad. Er skjermen smalere, åpnes vinduet maksimert.
            // Fra 1.44 husker programmet størrelsen vinduet hadde da det sist ble lukket (BrukLagretVindu).
            var skjerm = Screen.PrimaryScreen != null ? Screen.PrimaryScreen.WorkingArea : new Rectangle(0, 0, 1920, 1080);
            Size = new Size(Math.Min(1560, skjerm.Width), Math.Min(860, skjerm.Height));
            if (skjerm.Width < 1560) WindowState = FormWindowState.Maximized;
            MinimumSize = new Size(1000, 640);
            StartPosition = FormStartPosition.CenterScreen;
            BrukLagretVindu();
            BackColor = Tema.Bakgrunn;
            try { Icon = Icon.ExtractAssociatedIcon(Application.ExecutablePath); } catch (Exception) { }


            Sprak.Sett(inn.Sprak);
            // Fra 1.102: med et eget Fra system (f.eks. On Property) står navnet i stedet for «M3» i alle tekster
            Sprak.Kildesystem = inn.ErM3 || inn.ErMal ? null : inn.FraSystemVisning;
            VelgSitat();

            ByggVindu();
            Tema.TipsForDeaktiverte(this, tips);
            Logg.NyLinje += SkrivLogg;
            VisInnstillinger();
            LastMapping();
            Logg.Info(T("Konverteringsfabrikken {0} startet. Loggfil: {1}", Versjon.Nummer, Logg.Fil));
            if (Program.ProsjektNavn != null) Logg.Info(T("Prosjekt: {0} ({1})", Program.ProsjektNavn, Program.ProsjektMappe));
            if (inn.PassordUlesbart || inn.M3PassordUlesbart) Logg.Advarsel(T("Det lagrede SQL-passordet kunne ikke leses. Det er lagret av en annen Windows-bruker eller på en annen maskin. Skriv inn passordet på nytt og lagre."));
            if (inn.NxtHemmelighetUlesbar) Logg.Advarsel(T("Den lagrede klienthemmeligheten for Visma NXT kunne ikke leses. Skriv den inn på nytt og lagre."));
            OppdaterPushStatus();
        }

        private void VelgSitat()
        {
            try
            {
                var valgt = Sitater.Velg(Sitater.Les(Path.Combine(Program.Rot, "konfig", "sitater.txt")), Path.Combine(Program.LoggMappe, "sist_sitat.txt"), new Random());
                if (valgt != null) sitatTekst = valgt.ToString();
            }
            catch (Exception) { }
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
            if (IsDisposed || github == null || github.IsDisposed) return;
            // Fra 1.100: statusen vises på knappen. «Ikke» er rødt når versjonen ikke er pushet (også endret etter push),
            // ellers samme farge som knappen, så det ikke synes.
            bool ikke = t == PushTilstand.IkkePushet || t == PushTilstand.EndretEtterPush;
            github.ForstavelseFarge = ikke ? Tema.PushIkke : Color.Empty;
            string status = t == PushTilstand.Pushet ? T("Denne versjonen er pushet til GitHub.")
                : t == PushTilstand.EndretEtterPush ? T("Koden er endret etter push. Endringene er ikke på GitHub.")
                : t == PushTilstand.IkkePushet ? T("Denne versjonen er ikke pushet til GitHub.") : "";
            tips.SetToolTip(github, (status.Length > 0 ? status + "\n" : "") + T("Arkiverer en testet versjon av programmet i GitHub-repoet: commit, versjonsmerke og push.\nLogg, innstillinger og nummerkart sendes aldri."));
        }

        // ================================================================ oppbygging

        private void ByggVindu()
        {

            var topp = new Panel { Dock = DockStyle.Top, Height = 58, BackColor = Tema.Navigasjon };
            var tittel = new Label { Text = "Konverteringsfabrikken", ForeColor = Tema.Tekst, Font = Tema.Halvfet(15f), AutoSize = true, Location = new Point(16, 5) };
            topp.Controls.Add(tittel);
            var versjon = new Label { Name = "versjon", Text = T("versjon {0}", Versjon.Nummer), ForeColor = Tema.NavDempet, Font = Tema.Skrift(10f), AutoSize = true, Location = new Point(16 + tittel.PreferredWidth + 4, 13) };
            topp.Controls.Add(versjon);
            // Fra 1.100: Push til GitHub står her, der statusteksten («pushet til GitHub» / «ikke pushet til GitHub») sto før.
            // Knappen heter «Ikke Pushet til GitHub»; «Ikke» er rødt før push og usynlig (knappens farge) etter (OppdaterPushStatus).
            github = new NxtKnapp(KnappStil.Hoved) { Name = "github", Text = T("Pushet til GitHub"), Forstavelse = T("Ikke"), Height = 27 };
            github.Width = github.GetPreferredSize(Size.Empty).Width;   // med «Ikke» i fet skrift (1.101)
            github.Location = new Point(versjon.Right + 10, versjon.Top + (versjon.PreferredHeight - github.Height) / 2);
            github.Click += PushTilGitHub;
            handlinger.Add(github);
            tips.SetToolTip(github, T("Arkiverer en testet versjon av programmet i GitHub-repoet: commit, versjonsmerke og push.\nLogg, innstillinger og nummerkart sendes aldri."));
            topp.Controls.Add(github);
            undertittel = new Label { Name = "undertittel", Text = "", ForeColor = Tema.NavDempet, AutoSize = true, Location = new Point(19, 36) };
            topp.Controls.Add(undertittel);

            // Språkvalg øverst til høyre
            cbSprak = new ComboBox { Name = "cbSprak", DropDownStyle = ComboBoxStyle.DropDownList, Width = 120, Font = Tema.Skrift(9.5f), Anchor = AnchorStyles.Top | AnchorStyles.Right };
            foreach (var navn in Sprak.Navn) cbSprak.Items.Add(navn);
            cbSprak.SelectedIndex = Sprak.Indeks;
            cbSprak.SelectedIndexChanged += (s, e) => ByttSprak(cbSprak.SelectedIndex);
            var lblSprak = new Label { Text = T("Språk"), ForeColor = Tema.NavDempet, AutoSize = true, Anchor = AnchorStyles.Top | AnchorStyles.Right };
            topp.Controls.Add(cbSprak);
            topp.Controls.Add(lblSprak);
            // Fra 1.73: Bytt prosjekt står til venstre for språkvalget og viser prosjektvalget igjen
            var byttProsjekt = new NxtKnapp(KnappStil.Vanlig) { Name = "byttProsjekt", Text = T("Bytt prosjekt"), AutoSize = true, Height = 27, Anchor = AnchorStyles.Top | AnchorStyles.Right };
            byttProsjekt.Click += (s, e) => BeOmByttProsjekt();
            tips.SetToolTip(byttProsjekt, T("Lukker dette prosjektet og viser prosjektvalget, der du kan åpne, lage eller slette prosjekter."));
            topp.Controls.Add(byttProsjekt);
            handlinger.Add(byttProsjekt);
            EventHandler plasser = (s, e) =>
            {
                cbSprak.Location = new Point(topp.ClientSize.Width - cbSprak.Width - 16, (topp.Height - cbSprak.Height) / 2);
                lblSprak.Location = new Point(cbSprak.Left - lblSprak.PreferredWidth - 6, cbSprak.Top + (cbSprak.Height - lblSprak.PreferredHeight) / 2);
                byttProsjekt.Location = new Point(lblSprak.Left - byttProsjekt.Width - 20, (topp.Height - byttProsjekt.Height) / 2);
            };
            topp.Resize += plasser;
            plasser(null, null);
            tips.SetToolTip(cbSprak, T("Velg språk for hele programmet. Valget huskes til neste gang."));
            handlinger.Add(cbSprak);

            // Tilkobling og utvalg (fra 1.57): to rammer side om side, Fra system (M3) og Til system (Visma Business eller Visma NXT).
            // Hver ramme har sin egen nedtrekksliste og sin egen pålogging, så M3 kan ligge på en annen SQL Server enn Visma Business.
            var innstillinger = new Panel { Name = "innstillinger", Dock = DockStyle.Top, Height = 268, Padding = new Padding(12, 10, 12, 6) };
            var rammer = new TableLayoutPanel { Name = "rammer", Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 1, BackColor = Color.Transparent, Margin = new Padding(0) };
            rammer.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50f));
            rammer.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50f));
            rammer.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));
            var fraSkap = new NxtPanel { Name = "fraSkap", Tittel = T("Fra system"), Dock = DockStyle.Fill, Padding = new Padding(12, 36, 12, 6), Margin = new Padding(0, 0, 6, 0) };
            var tilSkap = new NxtPanel { Name = "tilSkap", Tittel = T("Til system"), Dock = DockStyle.Fill, Padding = new Padding(12, 36, 12, 6), Margin = new Padding(6, 0, 0, 0) };
            rammer.Controls.Add(fraSkap, 0, 0);
            rammer.Controls.Add(tilSkap, 1, 0);
            innstillinger.Controls.Add(rammer);

            // ---- Fra system: M3 (foreløpig det eneste valget)
            // Fra 1.77 også «M3 (fil)»: bare filimport, ingen SQL mot M3. Valget gjelder prosjektet (lagres i prosjektets innstillinger).
            cbFraSystem = SystemListe("cbFraSystem", new[] { "M3", T("M3 (fil)") });
            FyllFraSystemListe();
            tips.SetToolTip(cbFraSystem, T("Systemet det konverteres fra. M3 henter data med SQL eller fra fil per steg. M3 (fil) henter alle steg fra filer (CSV eller Excel) i Kundefiler, uten SQL mot M3. Valget gjelder bare dette prosjektet."));
            tbM3Instans = new TextBox { Name = "tbM3Instans", Dock = DockStyle.Fill };
            tbM3Login = new TextBox { Name = "tbM3Login", Dock = DockStyle.Fill };
            tbM3Passord = new TextBox { Name = "tbM3Passord", Dock = DockStyle.Fill, UseSystemPasswordChar = true };
            tbM3Db = new TextBox { Name = "tbM3Db", Dock = DockStyle.Fill };
            tbSkjema = new TextBox { Name = "tbSkjema", Dock = DockStyle.Fill };
            tbDivi = new TextBox { Name = "tbDivi", Dock = DockStyle.Fill, MaxLength = 3 };
            nuFirma = new NumericUpDown { Name = "nuFirma", Dock = DockStyle.Fill, Maximum = 999, Minimum = 0 };
            nuFraAar = new NumericUpDown { Name = "nuFraAar", Dock = DockStyle.Fill, Minimum = 1990, Maximum = 2100, Value = 2015 };
            var fraTab = Tabell("fraTabell", 5);
            fraTab.Controls.Add(Etikett(T("System")), 0, 0); fraTab.Controls.Add(cbFraSystem, 1, 0);
            fraTab.Controls.Add(Etikett(T("SQL-instans")), 0, 1); fraTab.Controls.Add(Felt(tbM3Instans), 1, 1);
            fraTab.Controls.Add(Etikett(T("SQL-login")), 2, 1); fraTab.Controls.Add(Felt(tbM3Login), 3, 1);
            fraTab.Controls.Add(Etikett(T("Passord")), 0, 2); fraTab.Controls.Add(Felt(tbM3Passord), 1, 2);
            lblM3Db = Etikett(T("M3-database")); fraTab.Controls.Add(lblM3Db, 2, 2); fraTab.Controls.Add(Felt(tbM3Db), 3, 2);
            lblSkjema = Etikett(T("M3-skjema")); fraTab.Controls.Add(lblSkjema, 0, 3); fraTab.Controls.Add(Felt(tbSkjema), 1, 3);
            fraTab.Controls.Add(Etikett(T("Firma (CONO)")), 2, 3); fraTab.Controls.Add(Felt(nuFirma), 3, 3);
            fraTab.Controls.Add(Etikett(T("Divisjon (DIVI)")), 0, 4); fraTab.Controls.Add(Felt(tbDivi), 1, 4);
            fraTab.Controls.Add(Etikett(T("Hovedbok fra år")), 2, 4); fraTab.Controls.Add(Felt(nuFraAar), 3, 4);
            // Med M3 (fil) skjules SQL-feltene (rad 1–4), og denne teksten står der i stedet (fra 1.77)
            fraFilInfo = new Label
            {
                Name = "fraFilInfo", AutoSize = false, Dock = DockStyle.Fill, ForeColor = Tema.Dempet, Margin = new Padding(3, 6, 8, 0), Visible = false,
                Text = T("Alle steg hentes fra filer (CSV eller Excel) med M3-kolonnenavn som overskrifter. Det kobles ikke til M3 med SQL.\nVelg filen for hvert steg med «Velg fil» på Import-fanen. Filvelgeren starter i Kundefiler i prosjektet.")
            };
            fraTab.Controls.Add(fraFilInfo, 0, 1); fraTab.SetColumnSpan(fraFilInfo, 4); fraTab.SetRowSpan(fraFilInfo, 4);
            fraTabell = fraTab;
            cbFraSystem.SelectedIndexChanged += (s, e) => { if (fyllerFraListe || !inn.ErM3) return; inn.FraSystem = cbFraSystem.SelectedIndex == 1 ? Innstillinger.SystemM3Fil : Innstillinger.SystemM3; VisFraSystem(); };
            fraSkap.Controls.Add(fraTab);
            // Verktøytips på alle felt (fra 1.49 også på rammen rundt feltet, så tipset vises uansett hvor musen står)
            Tips(tbM3Instans, T("SQL Server-instansen der M3-databasen ligger, f.eks. SERVER eller SERVER\\INSTANS. Kan være en annen server enn Visma Business."));
            Tips(tbM3Login, T("SQL Server-login (SQL-pålogging) mot M3-databasen."));
            Tips(tbM3Passord, T("Passordet til SQL-login mot M3. Lagres kryptert (Windows DPAPI) for innlogget Windows-bruker."));
            Tips(tbM3Db, T("Navnet på M3-databasen på SQL Server, f.eks. M3BE. Spør kundens IT hvis du ikke kjenner navnet."));
            Tips(tbSkjema, T("Skjemaet M3-tabellene ligger i. Standard er MVXJDTA."));
            Tips(nuFirma, T("Firmanummeret (CONO) i M3 som skal flyttes, f.eks. 100."));
            Tips(tbDivi, T("Divisjonen (DIVI) i M3 som skal flyttes, tre tegn. Har firmaet flere divisjoner, avklar med kunden hvilken som skal flyttes."));
            Tips(nuFraAar, T("Hovedbokstransaksjoner hentes fra og med 1. januar dette året. Eldre år blir ikke med. Avklar med kunden og revisor hvor mye historikk som trengs."));

            // ---- Til system: Visma Business (SQL Server) eller Visma NXT (GraphQL-API)
            cbTilSystem = SystemListe("cbTilSystem", new[] { "Visma Business", "Visma NXT" });
            cbTilSystem.SelectedIndex = inn.TilNxt ? 1 : 0;
            tips.SetToolTip(cbTilSystem, T("Systemet det konverteres til: Visma Business (firmadatabase på SQL Server) eller Visma NXT (firma i skyen, via API)."));
            // Raden med System står øverst i tabellen som vises (vbTabell eller nxtTabell), så nedtrekkslisten får samme
            // kolonne og bredde som feltene under. VisTilSystem flytter den mellom tabellene (fra 1.61; 1.60 synket
            // kolonnebreddene fra en egen tabell, og det ga en endeløs layout-løkke på Windows).
            lblTilSystem = Etikett(T("System"));

            tbInstans = new TextBox { Name = "tbInstans", Dock = DockStyle.Fill };
            tbLogin = new TextBox { Name = "tbLogin", Dock = DockStyle.Fill };
            tbPassord = new TextBox { Name = "tbPassord", Dock = DockStyle.Fill, UseSystemPasswordChar = true };
            tbVbDb = new TextBox { Name = "tbVbDb", Dock = DockStyle.Fill };
            vbTabell = Tabell("vbTabell", 5);
            vbTabell.Controls.Add(Etikett(T("SQL-instans")), 0, 1); vbTabell.Controls.Add(Felt(tbInstans), 1, 1);
            vbTabell.Controls.Add(Etikett(T("SQL-login")), 2, 1); vbTabell.Controls.Add(Felt(tbLogin), 3, 1);
            vbTabell.Controls.Add(Etikett(T("Passord")), 0, 2); vbTabell.Controls.Add(Felt(tbPassord), 1, 2);
            vbTabell.Controls.Add(Etikett(T("VB-database")), 2, 2); vbTabell.Controls.Add(Felt(tbVbDb), 3, 2);
            Tips(tbInstans, T("SQL Server-instansen der Visma Business-databasen ligger, f.eks. SERVER eller SERVER\\INSTANS"));
            Tips(tbVbDb, T("Firmadatabasen i Visma Business, f.eks. F0001"));
            Tips(tbLogin, T("SQL Server-login (SQL-pålogging) mot Visma Business-databasen."));
            Tips(tbPassord, T("Lagres kryptert (Windows DPAPI) for innlogget Windows-bruker. Logger du på som en annen bruker, må passordet skrives inn på nytt."));

            tbNxtFirma = new TextBox { Name = "tbNxtFirma", Dock = DockStyle.Fill };
            tbNxtKlient = new TextBox { Name = "tbNxtKlient", Dock = DockStyle.Fill };
            tbNxtHemmelighet = new TextBox { Name = "tbNxtHemmelighet", Dock = DockStyle.Fill, UseSystemPasswordChar = true };
            nxtTabell = Tabell("nxtTabell", 5);
            nxtTabell.Controls.Add(Etikett(T("Firma-ID")), 0, 1); nxtTabell.Controls.Add(Felt(tbNxtFirma), 1, 1);
            nxtTabell.Controls.Add(Etikett(T("ISV-bruker")), 0, 2); nxtTabell.Controls.Add(Felt(tbNxtKlient), 1, 2);
            nxtTabell.Controls.Add(Etikett(T("Klienthemmelighet")), 2, 2); nxtTabell.Controls.Add(Felt(tbNxtHemmelighet), 3, 2);
            var nxtInfo = new Label
            {
                Name = "nxtInfo", AutoSize = false, Dock = DockStyle.Fill, ForeColor = Tema.Dempet, Margin = new Padding(3, 6, 8, 0),
                Text = T("Pålogging som tjenesteapp (client credentials) fra Visma Developer Portal. Appen må ha tilgang til firmaet i Business NXT (Connect Application Access).\nImport til Visma NXT kommer i en senere versjon. Nå kan tilkoblingen lagres og testes.")
            };
            nxtTabell.Controls.Add(nxtInfo, 0, 3); nxtTabell.SetColumnSpan(nxtInfo, 4); nxtTabell.SetRowSpan(nxtInfo, 2);
            Tips(tbNxtFirma, T("Firma-ID i Visma NXT (Visma.net company ID), f.eks. 9112233. Står i Visma.net Admin og i Business NXT under firmaet."));
            Tips(tbNxtKlient, T("ISV-brukeren: klient-ID-en til tjenesteappen fra Visma Developer Portal. Samme navn som brukeren med Connect application i Business NXT."));
            Tips(tbNxtHemmelighet, T("Klienthemmeligheten til tjenesteappen. Vises bare én gang når den lages i Visma Developer Portal. Lagres kryptert (Windows DPAPI) for innlogget Windows-bruker."));
            tilSkap.Controls.Add(vbTabell);
            tilSkap.Controls.Add(nxtTabell);
            // Raden med System står i en egen tabell over feltene. Kolonnene følger tabellen som vises, så nedtrekkslisten
            // står rett over og er like bred som feltene under (fra 1.60).
            cbTilSystem.SelectedIndexChanged += (s, e) => { inn.TilSystem = cbTilSystem.SelectedIndex == 1 ? Innstillinger.SystemNXT : Innstillinger.SystemVB; VisTilSystem(); };

            // Egne knapper for hver ramme (fra 1.58): Test tilkobling og Lagre innstillinger for Fra system og for Til system
            var knapperFra = Knapperad("knapperFra");
            var testFra = Liten(T("Test tilkobling"), TestFraSystem);
            testFra.Name = "testFra";
            tips.SetToolTip(testFra, T("Kobler til M3 med feltene i Fra system og viser resultatet i aktivitetsvinduet. Endrer ingenting."));
            var lagreFra = Liten(T("Lagre innstillinger"), (s, e) => { LesInnstillinger(); inn.LagreFraSystem(Program.KonfigFil); Logg.Ok(T("Innstillingene for Fra system er lagret")); });
            tips.SetToolTip(lagreFra, T("Lagrer bare feltene i Fra system i konfig\\innstillinger.json. Passordet lagres kryptert. Til system endres ikke."));
            // Fra 1.85: lagrer kildedelen av mappingen i et eget Fra system (FraSystemer\<navn>), så det kan velges i neste prosjekt
            var lagreSystem = Liten(T("Lagre som Fra system"), LagreSomFraSystem);
            lagreSystem.Name = "lagreSystem";
            tips.SetToolTip(lagreSystem, T("Lagrer kildedelen av mappingen i dette prosjektet (kolonnene fra kildesystemet, spørringene, avstemmingen og kodemappingen) i Fra system i programmappen, så neste prosjekt fra MAL kan velge det. Gjelder bare egne Fra system, ikke M3."));
            knapperFra.Controls.Add(testFra); knapperFra.Controls.Add(lagreFra); knapperFra.Controls.Add(lagreSystem);
            fraSkap.Controls.Add(knapperFra);
            fraTab.BringToFront();

            var knapperTil = Knapperad("knapperTil");
            var testTil = Liten(T("Test tilkobling"), TestTilSystem);
            tips.SetToolTip(testTil, T("Kobler til Visma Business (SQL) eller Visma NXT (API) med feltene i Til system og viser resultatet i aktivitetsvinduet. Endrer ingenting."));
            var lagreTil = Liten(T("Lagre innstillinger"), (s, e) => { LesInnstillinger(); inn.LagreTilSystem(Program.KonfigFil); Logg.Ok(T("Innstillingene for Til system er lagret")); });
            tips.SetToolTip(lagreTil, T("Lagrer bare feltene i Til system i konfig\\innstillinger.json. Passord og klienthemmelighet lagres kryptert. Fra system endres ikke."));
            var hentKoder = Liten(T("Hent land og valuta fra VB"), HentLandOgValuta);
            hentKoder.Name = "hentKoder";
            tips.SetToolTip(hentKoder, T("Leser tabellene Land (Ctry) og Valuta (Cur) i Visma Business-databasen og oppdaterer kodemapping\\land.csv og valuta.csv: M3-koden (ISO, f.eks. NO og NOK) får nummeret i Visma Business.\nDatabasen endres ikke. De gamle filene lagres som .bak."));
            knapperTil.Controls.Add(testTil); knapperTil.Controls.Add(lagreTil); knapperTil.Controls.Add(hentKoder);
            tilSkap.Controls.Add(knapperTil);
            vbTabell.BringToFront(); nxtTabell.BringToFront(); knapperTil.SendToBack();

            // Én linje over stegene (fra 1.43): til venstre prøvekjøring, triggere, Valider mapping, Last mapping på nytt og Brukerveiledning;
            // høyrestilt Push til GitHub, Ta backup og Gjenopprett (valg2, forankret til høyre i linjen)
            var valgRad = new Panel { Name = "valgRad", Dock = DockStyle.Top, Height = 50, BackColor = Tema.Bakgrunn };
            var valg = new FlowLayoutPanel { Name = "valg", Dock = DockStyle.Fill, BackColor = Tema.Bakgrunn, Padding = new Padding(12, 0, 0, 0), FlowDirection = FlowDirection.LeftToRight, WrapContents = false };
            var valg2 = new FlowLayoutPanel { Name = "valg2", Dock = DockStyle.Right, AutoSize = true, AutoSizeMode = AutoSizeMode.GrowAndShrink, BackColor = Tema.Bakgrunn, Padding = new Padding(0, 0, 12, 0), FlowDirection = FlowDirection.LeftToRight, WrapContents = false };
            valgRad.Controls.Add(valg);
            valgRad.Controls.Add(valg2);
            cbProve = new NxtAvkrysning { Name = "cbProve", Text = T("Prøvekjøring – alt rulles tilbake etter kjøring"), Checked = true, AutoSize = true, Margin = new Padding(0, 5, 20, 0), Font = Tema.Halvfet(9f) };
            cbTriggere = new NxtAvkrysning { Name = "cbTriggere", Text = T("Kjør databasetriggere"), AutoSize = true, Margin = new Padding(0, 5, 20, 0) };
            tips.SetToolTip(cbTriggere, T("Kjør databasetriggere i Visma Business under import"));
            tips.SetToolTip(cbProve, T("Avkrysset: stegene kjøres helt, men alt rulles tilbake til slutt, så ingenting lagres i Visma Business. Bruk dette til resultatet er riktig.\nUten kryss lagres dataene (skarp kjøring). Ta backup først."));
            cbProve.CheckedChanged += (s, e) => VisProve();
            var veiledning = new NxtKnapp(KnappStil.Vanlig) { Name = "veiledning", Text = T("Brukerveiledning (PDF)"), AutoSize = true, Height = 27, Margin = new Padding(8, 0, 0, 0) };
            var valider = Liten(T("Valider mapping"), Valider);
            valider.Name = "valider"; valider.Height = 27; valider.Margin = new Padding(0, 0, 0, 0);
            var lastMapping = Liten(T("Last mapping på nytt"), (s, e) => LastMapping());
            lastMapping.Name = "lastMapping"; lastMapping.Height = 27; lastMapping.Margin = new Padding(8, 0, 0, 0);
            veiledning.Click += (s, e) => ApneVeiledning();
            tips.SetToolTip(veiledning, T("Åpner brukerveiledningen (PDF) på valgt språk."));
            tips.SetToolTip(valider, T("Sjekker alle mapping-filene mot databasene: at tabeller og kolonner finnes i M3 og Visma Business, og at importfilene har riktige kolonner. Endrer ingenting.\nKjør dette før første prøvekjøring og etter hver endring i mappingen."));
            tips.SetToolTip(lastMapping, T("Leser mapping-filene i mappen mapping på nytt. Bruk dette etter at du har endret en mapping-fil utenfor programmet."));
            // Dagens sitat står i topplinjen fra 1.40, mellom tittelen og språkvalget, så linjen med knapper får plass til backup og gjenoppretting
            sitat = new Label { Name = "sitat", AutoSize = false, AutoEllipsis = true, Height = 46, Width = 300, TextAlign = ContentAlignment.MiddleRight, BackColor = Color.Transparent, ForeColor = Tema.Dempet, Font = Tema.Skrift(9.5f, FontStyle.Italic) };
            if (sitatTekst != null) { sitat.Text = sitatTekst; tips.SetToolTip(sitat, sitatTekst); }
            // Backup og gjenoppretting står etter Push til GitHub (fra 1.40; lå før blant verktøyknappene på Tilkobling-fanen)
            var backup = Liten(T("Ta backup av VB-databasen"), TaBackup);
            backup.Name = "backup"; backup.Height = 27; backup.Margin = new Padding(8, 0, 0, 0);
            var gjenopprett = Liten(T("Gjenopprett VB-databasen"), Gjenopprett);
            gjenopprett.Name = "gjenopprett"; gjenopprett.Height = 27; gjenopprett.Margin = new Padding(8, 0, 0, 0);
            tips.SetToolTip(backup, T("Tar full backup av Visma Business-databasen til mappen Backup i prosjektet (når SQL Server kjører på denne maskinen). Gjør dette før hver skarp kjøring, så du kan gå tilbake."));
            tips.SetToolTip(gjenopprett, T("Setter Visma Business-databasen tilbake til en tidligere backup fra mappen Backup i prosjektet. Alt som er gjort etter backupen, forsvinner. Du må bekrefte med databasenavnet."));
            valg.Controls.Add(cbProve); valg.Controls.Add(cbTriggere); valg.Controls.Add(valider); valg.Controls.Add(lastMapping); valg.Controls.Add(veiledning);
            backup.Margin = new Padding(0, 0, 0, 0);
            valg2.Controls.Add(backup); valg2.Controls.Add(gjenopprett);
            topp.Controls.Add(sitat);
            // Fra 1.82: kundelogoen (konfig\logo.png i prosjektet) midt i topplinjen, ellers rammen «Kundelogo her». Klikk = hent/bytt logo.
            logo = new LogoFelt { Name = "kundeLogo", Size = new Size(190, 46), Bilde = KundeLogo.Les(KundeLogo.Fil) };
            logo.Click += (s, e) => ByttLogo();
            tips.SetToolTip(logo, T("Kundens logo. Klikk for å hente logoen fra kundens nettsted eller fra en bildefil. Logoen gjelder bare dette prosjektet."));
            topp.Controls.Add(logo);
            EventHandler plasserSitat = (s, e) =>
            {
                // Fra 1.105 også undertittelen, så en lang undertittel (prosjekt, Fra system, språk) ikke havner under logoen
                int fra = Math.Max(Math.Max(github.Right, versjon.Right), Math.Max(470, undertittel.Right)) + 30;
                int midt = (topp.ClientSize.Width - logo.Width) / 2;
                logo.Location = new Point(Math.Max(fra - 20, Math.Min(midt, byttProsjekt.Left - 20 - logo.Width)), (topp.Height - logo.Height) / 2);
                fra = logo.Right + 20;
                sitat.Bounds = new Rectangle(fra, 6, Math.Max(0, byttProsjekt.Left - 20 - fra), 46);
            };
            topp.Resize += plasserSitat;
            undertittel.SizeChanged += plasserSitat;   // AutoSize: bredden er ny først etter TextChanged
            plasserSitat(null, null);
            valgLinje = valg;
            valgLinje2 = valg2;

            delt = new SplitContainer { Dock = DockStyle.Fill, FixedPanel = FixedPanel.Panel1 };
            delt.Panel1.Padding = new Padding(12, 4, 6, 10);

            var stegSkap = new NxtPanel { Tittel = T("Importsteg"), Dock = DockStyle.Fill, Padding = new Padding(12, 38, 6, 8) };
            // Statusfeltet («Klar», «Kjører …») står på tittellinjen etter «Importsteg» (fra 1.55; lå før i en statuslinje nederst i vinduet)
            int tittelBredde, tittelHoyde;
            using (var ft = Tema.Halvfet(11.5f))
            {
                var mt = TextRenderer.MeasureText(stegSkap.Tittel, ft);
                tittelBredde = TextRenderer.MeasureText(stegSkap.Tittel, ft, Size.Empty, TextFormatFlags.NoPadding).Width;
                tittelHoyde = mt.Height;
            }
            statusTekst = new Label
            {
                Name = "statusTekst", Text = T("Klar"), AutoSize = false, AutoEllipsis = true, ForeColor = Tema.Tekst, BackColor = Tema.Flate,
                Font = Tema.Halvfet(9f), TextAlign = ContentAlignment.BottomLeft, Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right,
                Location = new Point(16 + tittelBredde + 18, 10), Size = new Size(Math.Max(50, stegSkap.Width - (16 + tittelBredde + 18) - 12), tittelHoyde - 2)
            };
            stegSkap.Controls.Add(statusTekst);
            stegSkap.SizeChanged += (o, e) => statusTekst.Width = Math.Max(50, stegSkap.ClientSize.Width - statusTekst.Left - 12);
            tips.SetToolTip(statusTekst, T("Hva programmet gjør nå: Klar, eller steget som kjører og hvor mange rader som er lest."));
            stegPanel = new FlowLayoutPanel { Name = "stegPanel", Dock = DockStyle.Fill, FlowDirection = FlowDirection.TopDown, WrapContents = false, AutoScroll = true, BackColor = Tema.Flate, Padding = new Padding(0) };
            stegPanel.SizeChanged += (o, e) => TilpassGruppeBredde();
            // Tynn mørk grå ramme rundt stegene og rullefeltet (1.38, mørk grå fra 1.39): panel med rammefarge og 1 px innvendig marg
            var stegRamme = new Panel { Name = "stegRamme", Dock = DockStyle.Fill, BackColor = Tema.Ramme, Padding = new Padding(1) };
            stegRamme.Controls.Add(stegPanel);
            var bunn = new FlowLayoutPanel { Name = "bunn", Dock = DockStyle.Bottom, Height = 52, FlowDirection = FlowDirection.LeftToRight, Padding = new Padding(0, 8, 0, 0), BackColor = Tema.Flate };
            var kjorAlle = Stor(T("Kjør alle aktive steg"), KjorAlle, 190);
            var avstem = Stor(T("Avstem M3 mot Visma Business"), Avstem, 230);
            avstem.Name = "avstem";
            btnStopp = new NxtKnapp(KnappStil.Fare) { Text = T("Stopp"), Width = 90, Height = 36, Enabled = false };
            btnStopp.Click += (s, e) => { if (avbryt != null) { avbryt.Cancel(); Logg.Advarsel(T("Stopp forespurt …")); } };
            tips.SetToolTip(kjorAlle, T("Kjører alle avkryssede (aktive) steg ovenfra og ned. Følger valget Prøvekjøring. Ved skarp kjøring spør programmet først."));
            tips.SetToolTip(avstem, T("Sammenligner antall og summer i M3 (eller importfilen) med det som ligger i Visma Business, og viser avvikene. Endrer ingenting."));
            tips.SetToolTip(btnStopp, T("Stopper kjøringen. Steget som pågår, rulles tilbake. Knappen kan bare brukes mens noe kjører."));
            bunn.Controls.Add(kjorAlle); bunn.Controls.Add(avstem); bunn.Controls.Add(btnStopp);
            // Fri Data Import står mellom Stopp og Vis feilfil (fra 1.51): import til en valgfri tabell med eget SQL-skript
            var dataImport = new NxtKnapp(KnappStil.Vanlig) { Name = "dataImport", Text = T("Fri Data Import"), Height = 36 };
            dataImport.Width = Math.Max(130, TextRenderer.MeasureText(dataImport.Text, dataImport.Font).Width + 36);
            dataImport.Click += ApneDataImport;
            handlinger.Add(dataImport);
            tips.SetToolTip(dataImport, T("Importer til en valgfri tabell i Visma Business med ditt eget SQL-skript, fra en fil eller en database på samme server. Utenom mapping-filene."));
            bunn.Controls.Add(dataImport);
            // Vis feilfil står ved siden av Stopp (fra 1.48, var blant verktøyknappene på Tilkobling-fanen)
            var visFeil = new NxtKnapp(KnappStil.Vanlig) { Name = "visFeil", Text = T("Vis feilfil"), Height = 36 };
            visFeil.Width = Math.Max(110, TextRenderer.MeasureText(visFeil.Text, visFeil.Font).Width + 36);
            visFeil.Click += VelgFeilfil;
            handlinger.Add(visFeil);
            tips.SetToolTip(visFeil, T("Åpne en feilfil fra logg-mappen og se radene som feilet, gruppert etter årsak."));
            bunn.Controls.Add(visFeil);
            stegSkap.Controls.Add(stegRamme);
            stegSkap.Controls.Add(bunn);
            delt.Panel1.Controls.Add(stegSkap);

            loggBoks = NyLoggBoks();
            // Aktivitetsvinduet: hjelpeteksten står på tittellinjen, og loggen har samme ramme som stegene. Panelene har samme
            // innvendige marg (12, 38, 6), og bunnen er 52 px høyere (høyden på knapperaden under stegene), så både tittel, toppen
            // og bunnen av rammene står på linje med Importsteg (fra 1.39).
            var aktivitet = Aktivitetsvindu("aktivitet", loggBoks, 8 + 52);
            delt.Panel2.Controls.Add(aktivitet);
            delt.Panel2.Padding = new Padding(6, 4, 12, 10);


            // Fanene (fra 1.37): «Tilkobling og utvalg» og «Import» (resten av vinduet)
            var sideTilkobling = new Panel { Name = "sideTilkobling", Dock = DockStyle.Fill, BackColor = Tema.Bakgrunn };
            // Eget aktivitetsvindu på Tilkobling-fanen (fra 1.40), under panelet. Det viser den samme loggen som på Import-fanen.
            loggBoks2 = NyLoggBoks();
            var aktivitet2 = Aktivitetsvindu("aktivitetTilkobling", loggBoks2, 8);
            var aktivitet2Ramme = new Panel { Dock = DockStyle.Fill, BackColor = Tema.Bakgrunn, Padding = new Padding(12, 4, 12, 10) };
            aktivitet2Ramme.Controls.Add(aktivitet2);
            sideTilkobling.Controls.Add(aktivitet2Ramme);
            innstillinger.Dock = DockStyle.Top;
            sideTilkobling.Controls.Add(innstillinger);
            var sideImport = new Panel { Name = "sideImport", Dock = DockStyle.Fill, BackColor = Tema.Bakgrunn };
            sideImport.Controls.Add(delt);
            sideImport.Controls.Add(valgRad);
            // Varsel øverst på Import når Til system er Visma NXT (fra 1.57): stegene skriver bare til Visma Business ennå
            nxtVarsel = new Label
            {
                Name = "nxtVarsel", Dock = DockStyle.Top, Height = 34, AutoSize = false, TextAlign = ContentAlignment.MiddleLeft, Padding = new Padding(14, 0, 12, 0),
                BackColor = Tema.BlaaSvak, ForeColor = Tema.Tekst, Font = Tema.Halvfet(9f), Visible = false,
                Text = ""
            };
            tips.SetToolTip(nxtVarsel, T("Til system velges på fanen Tilkobling og utvalg. Bare stegene som kan sendes til Visma NXT, vises."));
            sideImport.Controls.Add(nxtVarsel);
            faner = new NxtFaner { Name = "faner", Dock = DockStyle.Top };
            faner.LeggTil(T("Tilkobling og utvalg"), sideTilkobling);
            faner.LeggTil(T("Import"), sideImport);
            faner.Byttet += i => { if (i == 1) KlargjorImport(); };
            tips.SetToolTip(faner, T("Tilkobling og utvalg: databaser, pålogging, firma og divisjon.\nImport: stegene, kjøring, avstemming og backup."));

            Controls.Add(sideTilkobling);
            Controls.Add(sideImport);
            Controls.Add(faner);
            Controls.Add(topp);
            VisTilSystem();
        }

        /// <summary>Knappelinjen nederst i rammene Fra system og Til system (fra 1.58).</summary>
        private static FlowLayoutPanel Knapperad(string navn)
        {
            return new FlowLayoutPanel { Name = navn, Dock = DockStyle.Bottom, Height = 36, FlowDirection = FlowDirection.LeftToRight, WrapContents = false, Margin = new Padding(0), Padding = new Padding(0, 2, 0, 0), BackColor = Color.Transparent };
        }

        /// <summary>Nedtrekksliste for Fra system / Til system. Står uten NxtFelt-ramme, som de andre nedtrekkslistene (fra 1.52).</summary>
        private ComboBox SystemListe(string navn, string[] valg)
        {
            // Like bred som feltene i samme kolonne (fra 1.60): forankret til begge sider med samme marg som Felt (2 + 8 px)
            // og like høy (28 px, som NxtFelt i en rad på 32 px): egentegnet med ItemHeight, se TegnValg
            var cb = new ComboBox { Name = navn, DropDownStyle = ComboBoxStyle.DropDownList, Font = Tema.Skrift(9.5f), Anchor = AnchorStyles.Left | AnchorStyles.Right, Margin = new Padding(2, 2, 8, 2),
                DrawMode = DrawMode.OwnerDrawFixed, ItemHeight = 22, BackColor = Tema.Flate, ForeColor = Tema.Tekst };
            cb.DrawItem += TegnValg;
            foreach (var v in valg) cb.Items.Add(v);
            handlinger.Add(cb);
            return cb;
        }

        /// <summary>Tegner et valg i nedtrekkslistene for System: tekst midtstilt i høyden, mintgrønn bak valgt rad i listen.</summary>
        private static void TegnValg(object sender, DrawItemEventArgs e)
        {
            var cb = (ComboBox)sender;
            if (e.Index < 0) return;
            bool valgt = (e.State & DrawItemState.Selected) != 0 && (e.State & DrawItemState.ComboBoxEdit) == 0;
            using (var b = new SolidBrush(valgt ? Tema.BlaaSvak : Tema.Flate)) e.Graphics.FillRectangle(b, e.Bounds);
            var r = new Rectangle(e.Bounds.X + 4, e.Bounds.Y, e.Bounds.Width - 6, e.Bounds.Height);
            TextRenderer.DrawText(e.Graphics, cb.Items[e.Index].ToString(), cb.Font, r, Tema.Tekst,
                TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix);
        }

        /// <summary>Flytter System-raden i Til system (etikett og nedtrekksliste) til første rad i tabellen som vises.
        /// Ingen hendelser og ingen layout-synking: bare et bytte av forelder når valget endres.</summary>
        private void PlasserTilSystem()
        {
            if (cbTilSystem == null || lblTilSystem == null || vbTabell == null || nxtTabell == null) return;
            var mal = inn.TilNxt ? nxtTabell : vbTabell;
            if (cbTilSystem.Parent == mal) return;
            mal.Controls.Add(lblTilSystem, 0, 0);
            mal.Controls.Add(cbTilSystem, 1, 0);
        }

        /// <summary>Tabell med fire kolonner (etikett, felt, etikett, felt) og radene på 32 px, til rammene Fra system og Til system.</summary>
        private static TableLayoutPanel Tabell(string navn, int rader)
        {
            var tl = new TableLayoutPanel { Name = navn, Dock = DockStyle.Fill, ColumnCount = 4, RowCount = rader + 1, BackColor = Color.Transparent, Margin = new Padding(0) };
            for (int i = 0; i < 4; i++) tl.ColumnStyles.Add(new ColumnStyle(i % 2 == 0 ? SizeType.AutoSize : SizeType.Percent, 50f));
            for (int i = 0; i < rader; i++) tl.RowStyles.Add(new RowStyle(SizeType.Absolute, 32f));
            tl.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));   // resten av høyden, så den siste raden ikke strekkes
            return tl;
        }

        /// <summary>Viser feltene for valgt Til system (Visma Business eller Visma NXT), og oppdaterer tittelen og varselet på Import.</summary>
        private void VisTilSystem()
        {
            bool nxt = inn.TilNxt;
            if (vbTabell != null) vbTabell.Visible = !nxt;
            if (nxtTabell != null) nxtTabell.Visible = nxt;
            // Når brukeren bytter i listen, flyttes listen etter at hendelsen er ferdig (ikke midt i sin egen hendelse)
            // BeginInvoke går via hovedvinduet, så det er hovedvinduets handle som må finnes (1.61 sjekket listens handle,
            // som på Windows lages tidligere – da feilet oppstarten med InvalidOperationException)
            if (IsHandleCreated && !IsDisposed) BeginInvoke((Action)PlasserTilSystem);
            else PlasserTilSystem();
            if (nxtVarsel != null)
            {
                nxtVarsel.Visible = nxt;
                nxtVarsel.Text = T("Til system er Visma NXT (firma-ID {0}). Stegene under sendes til Visma NXT med API-et. Prøvekjøring kontrollerer radene uten å sende noe. Det siste en skarp kjøring laget, kan slettes med «Slett i NXT».", tbNxtFirma != null ? tbNxtFirma.Text.Trim() : inn.NxtFirmaId);
            }
            // Visma NXT har ingen databasetriggere, backup, gjenoppretting, avstemming mot SQL eller Fri Data Import (fra 1.63)
            foreach (var navn in new[] { "cbTriggere", "backup", "gjenopprett", "avstem", "dataImport", "hentKoder" })
                foreach (var c in Controls.Find(navn, true)) c.Visible = !nxt;
            if (cbProve != null) VisProve();
            if (stegPanel != null && stegForNxt.HasValue && stegForNxt.Value != nxt) ByggStegKnapper();
            string til = nxt ? "Visma NXT" : "Visma Business";
            Text = T("Konverteringsfabrikken {0} – {1} til {2}", Versjon.Nummer, inn.ErM3 ? "M3" : inn.FraSystemVisning, til);
            string prosjekt = Program.ProsjektNavn;
            if (prosjekt != null) Text += "   ·   " + T("Prosjekt: {0}", prosjekt);
            if (undertittel != null) undertittel.Text = (prosjekt != null ? T("Prosjekt: {0}", prosjekt) + "   ·   " : "") + (inn.ErM3 ? "M3" : inn.FraSystemVisning) + "  →  " + til + "   ·   " + T("regnskap, reskontro, lager og ordre");
        }

        /// <summary>Fra 1.77: med Fra system «M3 (fil)» skjules SQL-feltene og Test tilkobling i rammen Fra system, og stegradene
        /// får «Velg fil» i stedet for Fil/SQL. Med M3 vises alt som før.</summary>
        private void VisFraSystem()
        {
            bool kunFil = inn.KunFil;
            bool m3 = inn.ErM3;
            if (fraTabell != null)
            {
                fraTabell.SuspendLayout();
                foreach (Control c in fraTabell.Controls)
                {
                    if (c == fraFilInfo) continue;
                    int rad = fraTabell.GetRow(c), kol = fraTabell.GetColumn(c);
                    if (rad < 1) continue;
                    // Fra 1.85: firma (CONO), divisjon (DIVI) og hovedbok fra år gjelder bare M3
                    bool bareM3 = (rad == 3 && kol >= 2) || rad == 4;
                    c.Visible = !kunFil && (m3 || !bareM3);
                }
                if (fraFilInfo != null)
                {
                    fraFilInfo.Visible = kunFil;
                    if (inn.ErMal)
                        fraFilInfo.Text = T("Dette er et malprosjekt uten Fra system. Mappingen har bare Visma Business-siden (alle feltene), og stegene kan ikke kjøres her.\nLag et nytt prosjekt med «Kopier fra eksisterende» og dette prosjektet, og velg Fra system der: M3, M3 (fil), et lagret system eller et nytt.");
                    else if (m3)
                        fraFilInfo.Text = T("Alle steg hentes fra filer (CSV eller Excel) med M3-kolonnenavn som overskrifter. Det kobles ikke til M3 med SQL.\nVelg filen for hvert steg med «Velg fil» på Import-fanen. Filvelgeren starter i Kundefiler i prosjektet.");
                    else
                        fraFilInfo.Text = T("Alle steg hentes fra filer (CSV eller Excel) fra {0}. Kolonnene i filen må hete som i M3-kolonnen i Se/Endre mapping.\nVelg filen for hvert steg med «Velg fil» på Import-fanen. Filvelgeren starter i Kundefiler i prosjektet.", inn.FraSystemVisning);
                }
                if (lblM3Db != null) lblM3Db.Text = m3 ? T("M3-database") : T("Database");
                if (lblSkjema != null) lblSkjema.Text = m3 ? T("M3-skjema") : T("Skjema");
                fraTabell.ResumeLayout();
            }
            foreach (var c in Controls.Find("testFra", true)) c.Visible = !kunFil;
            foreach (var c in Controls.Find("lagreSystem", true)) c.Visible = !m3 && !inn.ErMal;
            if (stegPanel != null && stegForKunFil.HasValue && stegForKunFil.Value != kunFil) ByggStegKnapper();
        }

        /// <summary>Fra 1.85: med M3 kan det byttes mellom M3 og M3 (fil) som før. Andre Fra system (egne systemer og malprosjektet)
        /// er valgt da prosjektet ble laget, og listen viser bare det.</summary>
        private void FyllFraSystemListe()
        {
            if (cbFraSystem == null) return;
            fyllerFraListe = true;
            try
            {
                cbFraSystem.Items.Clear();
                if (inn.ErM3)
                {
                    cbFraSystem.Items.Add("M3"); cbFraSystem.Items.Add(T("M3 (fil)"));
                    cbFraSystem.SelectedIndex = inn.KunFil ? 1 : 0;
                }
                else
                {
                    cbFraSystem.Items.Add(inn.ErMal ? inn.FraSystemVisning
                        : inn.FraSystemVisning + " (" + (inn.KunFil ? T("bare fil") : T("SQL eller fil")) + ")");
                    cbFraSystem.SelectedIndex = 0;
                }
            }
            finally { fyllerFraListe = false; }
        }

        /// <summary>Fra 1.85: knappen «Lagre som Fra system» i rammen Fra system (bare for egne systemer).</summary>
        private void LagreSomFraSystem(object sender, EventArgs e)
        {
            var sys = FraSystemer.Finn(Program.Rot, inn.FraSystem);
            if (sys == null || sys.Innebygd || inn.ErMal || Program.ProsjektMappe == null)
            {
                Logg.Advarsel(T("Lagre som Fra system gjelder bare egne Fra system. Dette prosjektet har {0}.", inn.FraSystemVisning));
                return;
            }
            if (MessageBox.Show(this, T("Lagre kildedelen av mappingen i dette prosjektet som Fra system «{0}»?\n\nFilene i {1} overskrives: mappingen fra kildesystemet per steg, avstemmingen og kodemappingen. Neste prosjekt fra MAL som velger «{0}», får denne mappingen.", sys.Navn, sys.Mappe),
                    T("Lagre som Fra system"), MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) != DialogResult.Yes) return;
            try { FraSystemer.LagreFraProsjekt(sys, Program.ProsjektMappe, Logg.Ok); }
            catch (Exception ex) { Logg.Feil(T("Fra system kunne ikke lagres: {0}", ex.Message)); }
        }

        /// <summary>Stegene, avstemmingen, backup og Fri Data Import skriver bare til Visma Business. Er Til system Visma NXT,
        /// stoppes handlingen med en melding (fra 1.57).</summary>
        private bool StoppForNxt(string hva)
        {
            if (!inn.TilNxt) return false;
            Logg.Advarsel(T("{0}: finnes bare for Visma Business. Til system er Visma NXT.", hva));
            return true;
        }

        private void VisProve()
        {
            cbProve.ForeColor = cbProve.Checked ? Tema.Tekst : Tema.Feil;
            if (inn.TilNxt) cbProve.Text = cbProve.Checked ? T("Prøvekjøring – radene kontrolleres, ingenting sendes til Visma NXT") : T("SKARP KJØRING – data sendes til Visma NXT");
            else cbProve.Text = cbProve.Checked ? T("Prøvekjøring – alt rulles tilbake etter kjøring") : T("SKARP KJØRING – data lagres i Visma Business");
        }

        /// <summary>Bytter språk: lagrer valget i innstillinger.json og bygger vinduet på nytt. Utfylte felt, loggen, prøvekjøring
        /// og status per steg beholdes.</summary>
        private void ByttSprak(int indeks)
        {
            if (indeks < 0 || indeks == Sprak.Indeks) return;
            LesInnstillinger();
            string logg = loggBoks.Text;
            bool prove = cbProve.Checked;
            int splitt = delt.SplitterDistance, fane = faner.Valgt;
            bool varKlar = importKlar;

            if (dataImportVindu != null && !dataImportVindu.IsDisposed) dataImportVindu.Close();
            Sprak.Sett(Sprak.Koder[indeks]);
            inn.Sprak = Sprak.Kode;
            try { inn.LagreSprak(Program.KonfigFil); }
            catch (Exception ex) { Logg.Feil(T("Kunne ikke lagre språkvalget i innstillinger.json: {0}", ex.Message)); }

            SuspendLayout();
            foreach (var c in Controls.Cast<Control>().ToList()) { Controls.Remove(c); c.Dispose(); }
            handlinger.Clear();
            statusEtiketter.Clear();
            tips.RemoveAll();
            ByggVindu();
            Tema.TipsForDeaktiverte(this, tips);
            VisInnstillinger();
            ByggStegKnapper();
            cbProve.Checked = prove;
            VisProve();
            foreach (var lb in new[] { loggBoks, loggBoks2 })
            {
                lb.Text = logg;
                lb.SelectionStart = lb.TextLength;
                lb.ScrollToCaret();
            }
            ResumeLayout(true);
            if (vist)
            {
                importKlar = false;
                faner.Velg(fane < 0 ? 1 : fane);
                if (varKlar)
                {
                    if (fane != 1) { faner.Velg(1); faner.Velg(fane); }
                    delt.Panel1MinSize = 400;
                    delt.SplitterDistance = Math.Max(400, Math.Min(splitt, ClientSize.Width - 300));
                }
            }
            OppdaterPushStatus();
            Logg.Info(T("Språket er endret til norsk."));
        }

        /// <summary>Midtstiller alt på den lilla linjen i høyden: avkrysningsbokser, knapper og sitat får lik avstand over og under.</summary>
        private void MidtstillValgLinje()
        {
            foreach (var linje in new[] { valgLinje, valgLinje2 })
            {
                if (linje == null) continue;
                int hoyde = linje.ClientSize.Height;
                foreach (Control c in linje.Controls)
                {
                    int topp = Math.Max(0, (hoyde - c.Height) / 2);
                    if (c.Margin.Top != topp || c.Margin.Bottom != 0)
                        c.Margin = new Padding(c.Margin.Left, topp, c.Margin.Right, 0);
                }
            }
        }

        /// <summary>Åpner brukerveiledningen på valgt språk. Finnes den ikke, åpnes den norske.</summary>
        private void ApneVeiledning()
        {
            string fil = Path.Combine(Program.Rot, Sprak.VeiledningFil(Sprak.Kode));
            if (!File.Exists(fil))
            {
                string norsk = Path.Combine(Program.Rot, Sprak.VeiledningFil("no"));
                if (File.Exists(norsk))
                {
                    Logg.Advarsel(T("Finner ikke {0}. Åpner den norske brukerveiledningen.", Path.GetFileName(fil)));
                    fil = norsk;
                }
                else
                {
                    MessageBox.Show(this, T("Finner ikke {0}", fil), T("Brukerveiledning"), MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
            }
            try { System.Diagnostics.Process.Start(fil); }
            catch (Exception ex) { MessageBox.Show(this, T("Kunne ikke åpne brukerveiledningen: {0}", ex.Message), T("Brukerveiledning"), MessageBoxButtons.OK, MessageBoxIcon.Warning); }
        }

        // ================================================================ GitHub

        private async void PushTilGitHub(object sender, EventArgs e)
        {
            string git = GitArkiv.FinnGit();
            if (git == null)
            {
                if (MessageBox.Show(this, T("Git for Windows er ikke installert på denne maskinen. Det trengs for å sende programmet til GitHub.\n\nVil du åpne nedlastingssiden?"),
                    T("Push til GitHub"), MessageBoxButtons.YesNo, MessageBoxIcon.Information) == DialogResult.Yes)
                {
                    try { System.Diagnostics.Process.Start(GitArkiv.NedlastingGit); } catch (Exception) { }
                }
                return;
            }

            var arkiv = new GitArkiv(Program.Rot, git, Logg.Info);
            GitStatus status = null;
            await Utfor(T("Leser Git-status"), ct => { status = arkiv.LesStatus(); });
            if (status == null) return;

            using (var d = new PushDialog(status))
            {
                if (d.ShowDialog(this) != DialogResult.OK) return;
                string versjon = d.Versjon, beskrivelse = d.Beskrivelse, url = d.RepoUrl, navn = d.Navn, epost = d.Epost, utfortAv = d.UtfortAv;
                bool ok = false;
                await Utfor(T("Sender til GitHub"), ct => { arkiv.Publiser(versjon, beskrivelse, url, navn, epost, utfortAv); ok = true; });
                if (ok)
                {
                    string side = url.Trim().TrimEnd('/');
                    if (side.EndsWith(".git", StringComparison.OrdinalIgnoreCase)) side = side.Substring(0, side.Length - 4);
                    Logg.Ok(T("{0} er arkivert på GitHub: {1}/releases/tag/{0}", versjon, side));
                    MessageBox.Show(this, T("{0} er sendt til GitHub.\n\n{1}", versjon, side), T("Push til GitHub"), MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                    MessageBox.Show(this, T("Sendingen til GitHub feilet. Se loggen for detaljer."), T("Push til GitHub"), MessageBoxButtons.OK, MessageBoxIcon.Warning);
                OppdaterPushStatus();
            }
        }

        private static Label Etikett(string t) { return new Label { Text = t, AutoSize = true, Anchor = AnchorStyles.Left, Margin = new Padding(3, 8, 8, 0) }; }

        /// <summary>Innskrivingsfelt i NXT-stil.</summary>
        /// <summary>Verktøytips på et felt og på rammen (NxtFelt) rundt det.</summary>
        private void Tips(Control c, string tekst)
        {
            Tema.SettTips(tips, c, tekst);
        }

        private static NxtFelt Felt(Control c) { return new NxtFelt(c) { Dock = DockStyle.Fill, Margin = new Padding(2, 2, 8, 2) }; }

        private Button Liten(string tekst, EventHandler klikk)
        {
            var b = new NxtKnapp(KnappStil.Vanlig) { Text = tekst, AutoSize = true, Height = 27, Margin = new Padding(3, 4, 6, 3) };
            b.Click += klikk;
            handlinger.Add(b);
            return b;
        }

        private Button Stor(string tekst, EventHandler klikk, int bredde)
        {
            var b = new NxtKnapp(KnappStil.Hoved) { Text = tekst, Width = bredde, Height = 36, Font = Tema.Halvfet(9.5f) };
            // Fra 1.105: bredere når teksten er lengre, f.eks. «Avstem On Property mot Visma Business» med et eget Fra system
            b.Width = Math.Max(bredde, TextRenderer.MeasureText(tekst, b.Font).Width + 36);
            b.Click += klikk;
            handlinger.Add(b);
            return b;
        }

        // ================================================================ innstillinger

        private void VisInnstillinger()
        {
            tbInstans.Text = inn.SqlInstans; tbM3Db.Text = inn.M3Database; tbVbDb.Text = inn.VbDatabase;
            tbLogin.Text = inn.SqlLogin; tbPassord.Text = inn.SqlPassord;
            tbM3Instans.Text = inn.M3SqlInstans; tbM3Login.Text = inn.M3SqlLogin; tbM3Passord.Text = inn.M3SqlPassord;
            tbNxtFirma.Text = inn.NxtFirmaId; tbNxtKlient.Text = inn.NxtKlientId; tbNxtHemmelighet.Text = inn.NxtKlientHemmelighet;
            cbTilSystem.SelectedIndex = inn.TilNxt ? 1 : 0;
            VisTilSystem();
            FyllFraSystemListe();
            VisFraSystem();
            tbSkjema.Text = inn.M3Skjema; tbDivi.Text = inn.Divisjon;
            nuFirma.Value = Math.Max(nuFirma.Minimum, Math.Min(nuFirma.Maximum, inn.Firma));
            nuFraAar.Value = Math.Max(nuFraAar.Minimum, Math.Min(nuFraAar.Maximum, inn.FraAar));
            cbTriggere.Checked = inn.KjorTriggere;
        }

        private void LesInnstillinger()
        {
            inn.SqlInstans = tbInstans.Text.Trim(); inn.M3Database = tbM3Db.Text.Trim(); inn.VbDatabase = tbVbDb.Text.Trim();
            inn.SqlLogin = tbLogin.Text.Trim(); inn.SqlPassord = tbPassord.Text;
            inn.M3SqlInstans = tbM3Instans.Text.Trim(); inn.M3SqlLogin = tbM3Login.Text.Trim(); inn.M3SqlPassord = tbM3Passord.Text;
            inn.NxtFirmaId = tbNxtFirma.Text.Trim(); inn.NxtKlientId = tbNxtKlient.Text.Trim(); inn.NxtKlientHemmelighet = tbNxtHemmelighet.Text;
            inn.TilSystem = cbTilSystem.SelectedIndex == 1 ? Innstillinger.SystemNXT : Innstillinger.SystemVB;
            if (inn.ErM3) inn.FraSystem = cbFraSystem.SelectedIndex == 1 ? Innstillinger.SystemM3Fil : Innstillinger.SystemM3;
            inn.M3Skjema = tbSkjema.Text.Trim();
            inn.Divisjon = tbDivi.Text.Trim(); inn.Firma = (int)nuFirma.Value; inn.FraAar = (int)nuFraAar.Value;
            inn.KjorTriggere = cbTriggere.Checked;
        }

        private Motor NyMotor()
        {
            LesInnstillinger();
            return new Motor(inn, new Transformasjoner(Program.KodeMappe, inn)) { ProsjektBackupMappe = Program.BackupMappe };
        }

        // ================================================================ steg-knapper

        private void LastMapping()
        {
            var feil = new List<string>();
            steg = MappingLaster.LesSteg(Program.MappingMappe, feil);
            avstemming = MappingLaster.LesAvstemming(Program.MappingMappe, feil);
            foreach (var f in feil) Logg.Feil(f);
            stegStatus.Clear();
            ByggStegKnapper();
            Logg.Info(T("Lastet {0} steg og {1} avstemmingskontroller fra mapping-mappen", steg.Count, avstemming.Kontroller.Count));
        }

        private void ByggStegKnapper()
        {
            foreach (var c in stegPanel.Controls.OfType<Control>().ToList())
            {
                foreach (var b in Etterkommere(c)) handlinger.Remove(b);
                c.Dispose();
            }
            stegPanel.Controls.Clear();
            statusEtiketter.Clear();

            // Fra 1.46 ligger hver gruppe (overskrift og steg) i sitt eget felt, annenhver hvit og lys grå (som topplinjen)
            string gruppe = null;
            bool forste = true;
            FlowLayoutPanel felt = null;
            int nr = 0;
            stegForNxt = inn.TilNxt;
            stegForKunFil = inn.KunFil;
            foreach (var s in VisteSteg)
            {
                if (forste || s.GruppeTekst != gruppe)
                {
                    forste = false;
                    gruppe = s.GruppeTekst;
                    felt = new FlowLayoutPanel
                    {
                        Name = "gruppe" + nr, FlowDirection = FlowDirection.TopDown, WrapContents = false, AutoSize = true, AutoSizeMode = AutoSizeMode.GrowAndShrink,
                        BackColor = nr % 2 == 0 ? Tema.Flate : Tema.Bakgrunn, Margin = new Padding(0), Padding = new Padding(6, 0, 6, 8)
                    };
                    nr++;
                    felt.Controls.Add(new Label { Text = (gruppe ?? T("Øvrig")).ToUpper(Sprak.Kultur), AutoSize = true, ForeColor = Tema.Dempet, Font = Tema.Halvfet(8.5f), Margin = new Padding(2, 10, 0, 2) });
                    stegPanel.Controls.Add(felt);
                }
                // Med Visma NXT står knappen «Slett i NXT» etter Forhåndsvis (fra 1.65), og raden er 108 px bredere
                var rad = new Panel { Name = "rad_" + s.Id, Width = inn.TilNxt ? 1000 : 892, Height = 42, Margin = new Padding(0, 2, 0, 2) };
                // Begge avkrysningsboksene har samme høyde som stegknappen og ruten midtstilt, så de står på linje med hverandre og knappen.
                // Fra 1.45 har Aktiv/Deaktivert følgetekst som Fil/SQL, og det er 18 px luft mellom boksene og foran stegknappen, så det er tydelig hvilken rute teksten hører til.
                var aktiv = new NxtAvkrysning { Name = "aktiv", Text = T("Aktiv/Deaktivert"), Checked = s.ErAktiv, AutoSize = false, Size = new Size(126, 38), Location = new Point(2, 2), CheckAlign = ContentAlignment.MiddleLeft, TextAlign = ContentAlignment.MiddleLeft };
                var kilde = new NxtAvkrysning { Name = "kilde", Text = T("Fil/SQL"), Checked = !inn.FraFil(s.Id), AutoSize = false, Size = new Size(84, 38), Location = new Point(146, 2), CheckAlign = ContentAlignment.MiddleLeft, TextAlign = ContentAlignment.MiddleLeft };
                var b = new NxtKnapp(KnappStil.Steg)
                {
                    Name = "steg", Text = s.KnappTekst, Width = 230, Height = 38, Location = new Point(248, 2), TextAlign = ContentAlignment.MiddleLeft,
                    Font = Tema.Skrift(9.5f), Padding = new Padding(10, 0, 0, 0)
                };
                var lokalt = s;
                b.Click += async (o, e) => await KjorEtt(lokalt);
                var mapping = new NxtKnapp(KnappStil.Vanlig) { Name = "mapping", Text = T("Se/Endre mapping"), Width = 130, Height = 38, Location = new Point(484, 2) };
                mapping.Click += (o, e) => SeEndreMapping(lokalt, b);
                var vis = new NxtKnapp(KnappStil.Vanlig) { Name = "vis", Text = T("Forhåndsvis"), Width = 122, Height = 38, Location = new Point(620, 2) };
                vis.Click += async (o, e) => await Forhandsvis(lokalt);
                tips.SetToolTip(vis, inn.TilNxt ? T("Viser de første radene slik de sendes til Visma NXT, med feltnavnene i NXT, etter transformasjonene. Sender ingenting.")
                    : T("Viser de første radene slik de blir i Visma Business, etter transformasjonene. Endrer ingenting."));
                var st = new Label { Name = "status", Text = "–", AutoSize = false, Width = 140, Height = 36, Location = new Point(inn.TilNxt ? 856 : 748, 3), TextAlign = ContentAlignment.MiddleLeft, ForeColor = Tema.Dempet, AutoEllipsis = true };
                if (inn.TilNxt)
                {
                    var slett = new NxtKnapp(KnappStil.Fare) { Name = "slett", Text = T("Slett i NXT"), Width = 100, Height = 38, Location = new Point(748, 2) };
                    slett.Click += async (o, e) => await SlettINxt(lokalt);
                    tips.SetToolTip(slett, T("Sletter i Visma NXT radene som siste skarpe kjøring av dette steget laget. Ingenting annet røres. Med Prøvekjøring vises bare hvor mange rader det gjelder."));
                    rad.Controls.Add(slett);
                    handlinger.Add(slett);
                }
                st.Text = HvileTekst(s);
                st.Click += (o, e) => VisFeilForSteg(lokalt);
                tips.SetToolTip(st, T("Når steget har feil: klikk her for å se radene som feilet, gruppert etter årsak."));
                VisAktiv(s, b, st, s.ErAktiv);
                aktiv.CheckedChanged += (o, e) => SettAktiv(lokalt, aktiv, b, st);
                tips.SetToolTip(aktiv, T("Kryss av for at steget skal være med i «Kjør alle aktive steg». Lagres i mapping\\{0}.", s.Fil));
                // Fra 1.77: med Fra system «M3 (fil)» står knappen «Velg fil» der Fil/SQL står, og SQL kan ikke velges
                Control kildeKontroll;
                if (inn.KunFil)
                {
                    kilde.Dispose();
                    var velg = new NxtKnapp(KnappStil.Vanlig) { Name = "velgFil", Text = T("Velg fil"), Width = 84, Height = 38, Location = new Point(146, 2) };
                    velg.Click += (o, e) => VelgFilForSteg(lokalt, velg, b, st);
                    VisKilde(lokalt, velg, b);
                    kildeKontroll = velg;
                }
                else
                {
                    kilde.CheckedChanged += (o, e) => SettKilde(lokalt, kilde, b, st);
                    VisKilde(lokalt, kilde, b);
                    kildeKontroll = kilde;
                }
                tips.SetToolTip(mapping, T("Vis og endre hvilke felt i Visma Business som hentes fra hvilke felt i M3 eller importfilen. Lagres i mapping\\{0}.", s.Fil));
                rad.Controls.Add(aktiv); rad.Controls.Add(kildeKontroll); rad.Controls.Add(b); rad.Controls.Add(mapping); rad.Controls.Add(vis); rad.Controls.Add(st);
                handlinger.Add(aktiv); handlinger.Add(kildeKontroll); handlinger.Add(b); handlinger.Add(mapping); handlinger.Add(vis);
                statusEtiketter[s.Id] = st;
                StegStatus ss;
                if (s.ErAktiv && stegStatus.TryGetValue(s.Id, out ss)) VisStatus(st, ss);
                felt.Controls.Add(rad);
            }
            // Knapper som er grå (deaktivert) under kjøring, viser også verktøytipset
            foreach (Control g in stegPanel.Controls) Tema.TipsForDeaktiverte(g, tips);
            TilpassGruppeBredde();
        }

        /// <summary>Gruppefeltene i stegene fyller hele bredden, så bakgrunnsfargen går helt ut til rammen og rullefeltet.</summary>
        private void TilpassGruppeBredde()
        {
            if (stegPanel == null) return;
            // Regnes fra Width (ikke ClientSize), så bredden ikke avhenger av om rullefeltene er synlige i øyeblikket;
            // er stegene høyere enn feltet, trekkes det loddrette rullefeltet fra, så det ikke kommer et vannrett rullefelt.
            int hoyde = 0;
            foreach (Control g in stegPanel.Controls) hoyde += g.Height + g.Margin.Vertical;
            int b = Math.Max(0, stegPanel.Width - (hoyde > stegPanel.Height ? SystemInformation.VerticalScrollBarWidth : 0));
            stegPanel.SuspendLayout();
            foreach (Control g in stegPanel.Controls) g.MinimumSize = new Size(b, 0);
            stegPanel.ResumeLayout();
        }

        private static IEnumerable<Control> Etterkommere(Control c)
        {
            foreach (Control b in c.Controls)
            {
                yield return b;
                foreach (var bb in Etterkommere(b)) yield return bb;
            }
        }

        private void VisAktiv(StegDef s, Button b, Label st, bool aktiv)
        {
            var rk = b as NxtKnapp;
            if (rk != null) rk.Stil = aktiv ? KnappStil.Steg : KnappStil.StegAv;
            if (!aktiv) { st.Text = T("deaktivert"); st.ForeColor = Tema.Dempet; }
            else if (st.Text == T("deaktivert")) st.Text = HvileTekst(s);
        }

        /// <summary>Teksten i statusfeltet før steget er kjørt: deaktivert, filnavnet når steget leser fra fil, ellers en strek.</summary>
        private string HvileTekst(StegDef s)
        {
            if (!s.ErAktiv) return T("deaktivert");
            if (inn.FraFil(s.Id))
            {
                var k = inn.Kilde(s.Id);
                string fil = k.Fil;
                string tekst = T("fil: {0}", string.IsNullOrEmpty(fil) ? T("ikke valgt") : fil.Substring(fil.LastIndexOfAny(new[] { '\\', '/' }) + 1));
                return k.HarTillegg && !string.IsNullOrEmpty(fil) ? tekst + " " + T("+ {0} til", k.Tillegg.Count) : tekst;
            }
            return "–";
        }

        private static string FlereFilerTips() { return T("Velg flere filer for å koble dem på en nøkkel, f.eks. MITMAS og MITAUN på artikkelnummeret."); }

        /// <summary>Verktøytips på knappen og avkrysningsboksen Fil/SQL viser hvor steget henter data fra.</summary>
        private void VisKilde(StegDef s, Control kilde, Button b)
        {
            bool fil = inn.FraFil(s.Id);
            var sk = inn.Kilde(s.Id);
            string sti = sk.Fil;
            string hvor = fil ? T("Kilde: fil {0}", string.IsNullOrEmpty(sti) ? T("(ikke valgt)") : sti) : T("Kilde: M3 (SQL)");
            if (fil && sk.HarTillegg && !string.IsNullOrEmpty(sti))
                hvor += "\n" + T("Nøkkel: {0}", sk.Nokkel) + string.Concat(sk.Tillegg.Select(t => "\n" + T("+ {0}, nøkkel {1}", t.Fil, t.Nokkel) + (string.IsNullOrWhiteSpace(t.Filter) ? "" : ", " + T("filter {0}", t.Filter))));
            if (inn.KunFil)
                tips.SetToolTip(kilde, T("Velg filen (CSV eller Excel) steget skal hente data fra. Overskriftene må hete som M3-kolonnene i mappingen. Filen huskes i konfig\\innstillinger.json.") + "\n" + FlereFilerTips() + "\n\n" + hvor);
            else
                tips.SetToolTip(kilde, T("Fil/SQL: avkrysset henter steget data fra M3 med SQL. Uten kryss hentes data fra en CSV- eller Excel-fil,\nder overskriftene heter som M3-kolonnene i mappingen. Valget og filen huskes i konfig\\innstillinger.json.") + "\n" + FlereFilerTips() + "\n\n" + hvor);
            string merk = s.MerknadTekst;
            tips.SetToolTip(b, T("{0}\n\nMål: {1}\nFil: mapping\\{2}\n{3}", s.BeskrivelseTekst, s.MaalTabell, s.Fil, hvor)
                + (string.IsNullOrEmpty(merk) ? "" : "\n\n" + T("Merk: {0}", merk)));
        }

        /// <summary>Åpner vinduet Se/Endre mapping for steget. Lagres mappingen, brukes den med en gang (steget i minnet oppdateres).</summary>
        private void SeEndreMapping(StegDef s, Button b)
        {
            bool fil = inn.FraFil(s.Id);
            // Fra 1.95: feltypene i Visma Business, så Se/Endre mapping kan stoppe flere felt (A#B) til et felt som ikke er tekst.
            // Med Visma NXT sjekkes det i stedet når steget kjøres.
            Func<Dictionary<string, MaalKolonne>> skjema = null;
            if (!inn.TilNxt) skjema = () => { var m = NyMotor(); using (var vb = m.Vb()) return Motor.LesSkjema(vb, null, s.MaalTabell); };
            using (var d = new MappingVindu(s, Path.Combine(Program.MappingMappe, s.Fil), fil, inn.Kilde(s.Id).AlleFiler(), skjema))
            {
                d.ShowDialog(this);
                if (d.Lagret)
                {
                    stegStatus.Remove(s.Id);
                    Label st;
                    if (s.ErAktiv && statusEtiketter.TryGetValue(s.Id, out st)) { st.Text = HvileTekst(s); st.ForeColor = Tema.Dempet; }
                }
            }
        }

        private bool settKildeIGang;

        /// <summary>Avkrysset: SQL mot M3. Uten kryss: spør etter fil (forrige fil foreslås) og husk valget i innstillinger.json.
        /// Avbrytes filvalget, står steget fortsatt på SQL.</summary>
        private void SettKilde(StegDef s, CheckBox cb, Button b, Label st)
        {
            if (settKildeIGang) return;
            var forrige = inn.Kilde(s.Id);
            string fil = forrige.Fil ?? "";
            FilValg valgt = null;
            if (!cb.Checked)
            {
                valgt = VelgFiler(s, fil);
                if (valgt == null)
                {
                    settKildeIGang = true;
                    cb.Checked = true;
                    settKildeIGang = false;
                    Logg.Info(T("«{0}»: ingen fil valgt, steget henter fortsatt fra M3.", s.KnappTekst));
                    return;
                }
            }
            try
            {
                if (cb.Checked) inn.SettKilde(s.Id, true, fil);
                else inn.SettFiler(s.Id, valgt.Fil, valgt.Nokkel, valgt.Tillegg);
                inn.LagreStegKilder(Program.KonfigFil);
                if (cb.Checked) Logg.Info(T("«{0}» henter fra M3 med SQL (lagret i konfig\\innstillinger.json)", s.KnappTekst));
                else LoggFilValg(s, valgt);
            }
            catch (Exception ex)
            {
                Logg.Feil(T("Kunne ikke lagre kilden for «{0}» i innstillinger.json: {1}", s.KnappTekst, ex.Message));
            }
            if (s.ErAktiv) { st.Text = HvileTekst(s); st.ForeColor = Tema.Dempet; }
            stegStatus.Remove(s.Id);
            VisKilde(s, cb, b);
        }

        /// <summary>Fra 1.96: filene for et steg. Hovedfilen, nøkkelen i den og tilleggsfilene (tom ved én fil).</summary>
        private class FilValg
        {
            public string Fil;
            public string Nokkel;
            public List<TilleggsFil> Tillegg;
        }

        /// <summary>Fra 1.96: velg én eller flere filer. Med flere filer åpnes <see cref="FilKoblingDialog"/> for hovedfil, nøkler og filter.
        /// Gir null hvis brukeren avbryter.</summary>
        private FilValg VelgFiler(StegDef s, string forrige)
        {
            var filer = VelgFil(s, forrige, true);
            if (filer == null) return null;
            if (filer.Length == 1) return new FilValg { Fil = filer[0] };
            using (var k = new FilKoblingDialog(s.KnappTekst, filer, inn.Kilde(s.Id)))
            {
                if (k.ShowDialog(this) != DialogResult.OK) return null;
                return new FilValg { Fil = k.Hovedfil, Nokkel = k.Nokkel, Tillegg = k.Tillegg };
            }
        }

        private void LoggFilValg(StegDef s, FilValg v)
        {
            if (v.Tillegg == null || v.Tillegg.Count == 0)
                Logg.Info(T("«{0}» henter fra filen {1} (lagret i konfig\\innstillinger.json)", s.KnappTekst, v.Fil));
            else
                Logg.Info(T("«{0}» henter fra hovedfilen {1} med nøkkelen {2}, og fra {3} (lagret i konfig\\innstillinger.json)", s.KnappTekst, v.Fil, v.Nokkel,
                    string.Join(", ", v.Tillegg.Select(t => Path.GetFileName(t.Fil) + " (" + t.Nokkel + (string.IsNullOrWhiteSpace(t.Filter) ? "" : ", " + t.Filter) + ")"))));
        }

        /// <summary>Filvelgeren for et steg. Starter i Kundefiler i prosjektet (fra 1.73), og forrige fil foreslås når den ligger der.
        /// Gir null hvis brukeren avbryter. Fra 1.96 kan flere filer velges (<paramref name="flere"/>).</summary>
        private string[] VelgFil(StegDef s, string forrige, bool flere)
        {
            using (var d = new OpenFileDialog
            {
                Title = flere ? T("Velg én eller flere filer for «{0}» (overskrifter som M3-kolonnene)", s.KnappTekst) : T("Velg fil for «{0}» (overskrifter som M3-kolonnene)", s.KnappTekst),
                Filter = FilKilde.Filter(),
                CheckFileExists = true,
                RestoreDirectory = true,
                Multiselect = flere
            })
            {
                try
                {
                    string kundefiler = Program.KundefilMappe;
                    Directory.CreateDirectory(kundefiler);
                    d.InitialDirectory = kundefiler;
                    if (!string.IsNullOrEmpty(forrige) && string.Equals(Path.GetFullPath(Path.GetDirectoryName(forrige) ?? "").TrimEnd('\\', '/'), Path.GetFullPath(kundefiler).TrimEnd('\\', '/'), StringComparison.OrdinalIgnoreCase))
                        d.FileName = Path.GetFileName(forrige);
                }
                catch (Exception) { }
                return d.ShowDialog(this) == DialogResult.OK ? d.FileNames : null;
            }
        }

        /// <summary>Knappen «Velg fil» i stegraden når Fra system er «M3 (fil)» (fra 1.77). Filen lagres i StegKilder (BrukSql = false).
        /// Fra 1.96 kan flere filer velges.</summary>
        private void VelgFilForSteg(StegDef s, Control knapp, Button b, Label st)
        {
            var valgt = VelgFiler(s, inn.Kilde(s.Id).Fil ?? "");
            if (valgt == null) return;
            try
            {
                inn.SettFiler(s.Id, valgt.Fil, valgt.Nokkel, valgt.Tillegg);
                inn.LagreStegKilder(Program.KonfigFil);
                LoggFilValg(s, valgt);
            }
            catch (Exception ex)
            {
                Logg.Feil(T("Kunne ikke lagre kilden for «{0}» i innstillinger.json: {1}", s.KnappTekst, ex.Message));
            }
            if (s.ErAktiv) { st.Text = HvileTekst(s); st.ForeColor = Tema.Dempet; }
            stegStatus.Remove(s.Id);
            VisKilde(s, knapp, b);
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
                Logg.Info(cb.Checked ? T("«{0}» er aktivert (lagret i mapping\\{1})", s.KnappTekst, s.Fil) : T("«{0}» er deaktivert (lagret i mapping\\{1})", s.KnappTekst, s.Fil));
            }
            catch (Exception ex)
            {
                Logg.Feil(T("Kunne ikke lagre «{0}» i {1}: {2}", s.KnappTekst, s.Fil, ex.Message));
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
                statusTekst.Text = T("Klar");
            }
            catch (OperationCanceledException)
            {
                Logg.Advarsel(inn.TilNxt ? T("Stoppet av bruker. Rader som alt er sendt til Visma NXT, er lagret der og kan slettes med «Slett i NXT».") : T("Stoppet av bruker. Steget ble rullet tilbake."));
                statusTekst.Text = T("Stoppet");
            }
            catch (Exception ex) { Logg.Feil(ex.Message); statusTekst.Text = T("Feil – se logg"); }
            finally
            {
                foreach (var c in handlinger) c.Enabled = true;
                btnStopp.Enabled = false;
                Cursor = Cursors.Default;
                // Fra 1.76: null betyr «ingenting kjører» (Bytt prosjekt og Stopp sjekker dette).
                avbryt.Dispose();
                avbryt = null;
            }
        }

        private bool BekreftSkarp(string hva, IEnumerable<StegDef> stegene)
        {
            if (cbProve.Checked) return true;
            if (inn.TilNxt)
                return MessageBox.Show(this, T("{0} sendes til Visma NXT, firma-ID {1}.\n\nNXT har ingen tilbakerulling, men radene denne kjøringen lager, kan slettes igjen med knappen «Slett i NXT» i stegraden. Har du kjørt prøvekjøring først? Fortsette?", hva, inn.NxtFirmaId),
                    T("Skarp kjøring"), MessageBoxButtons.YesNo, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2) == DialogResult.Yes;
            string db = T("{0} på {1}", tbVbDb.Text.Trim(), tbInstans.Text.Trim());
            // Fra 1.89: steg med «Erstatt hele tabellen» sletter alle rader i måltabellen først
            var erstatt = stegene.Where(x => x.Erstatt).Select(x => string.Format("«{0}» ({1})", x.KnappTekst, x.MaalTabell)).ToList();
            string slett = erstatt.Count == 0 ? "" : T("ALLE eksisterende rader slettes før importen: {0}", string.Join(", ", erstatt)) + "\n\n";
            return MessageBox.Show(this, slett + T("{0} skrives til Visma Business-databasen «{1}».\n\nHar du tatt backup? Fortsette?", hva, db),
                T("Skarp kjøring"), MessageBoxButtons.YesNo, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2) == DialogResult.Yes;
        }

        private async Task KjorEtt(StegDef s)
        {
            LesInnstillinger();
            if (!s.ErAktiv) { Logg.Advarsel(T("{0} er deaktivert. Kryss av for steget for å aktivere det.", s.KnappTekst)); return; }
            if (!BekreftSkarp("«" + s.KnappTekst + "»", new[] { s })) return;
            var kjorer = NyKjorer();
            bool prove = cbProve.Checked;
            await Utfor(s.KnappTekst, ct => KjorOgVis(kjorer, s, prove, ct));
        }

        /// <summary>Kjører ett steg mot Til system: Visma Business (Motor) eller Visma NXT (NxtImport, fra 1.63).</summary>
        private Func<StegDef, bool, CancellationToken, Action<int>, StegResultat> NyKjorer()
        {
            if (inn.TilNxt) { var nxt = new NxtImport(inn, new Transformasjoner(Program.KodeMappe, inn), steg); return nxt.KjorSteg; }
            var motor = NyMotor();
            return motor.KjorSteg;
        }

        private void KjorOgVis(Func<StegDef, bool, CancellationToken, Action<int>, StegResultat> kjorer, StegDef s, bool prove, CancellationToken ct)
        {
            SettStatus(s.Id, new StegStatus { Tilstand = Tilstand.Kjorer });
            try
            {
                var r = kjorer(s, prove, ct, n => BeginInvoke((Action)(() => statusTekst.Text = T("{0}: {1:N0} rader lest", s.KnappTekst, n))));
                SettStatus(s.Id, new StegStatus { Tilstand = Tilstand.Ferdig, Resultat = r });
                if (r.Feil > 0 && r.FeilFil != null)
                    Logg.Advarsel("  " + T("Klikk på «{0}» i stegraden for å se feilene gruppert etter årsak.", T("{0:N0} feil", r.Feil)));
            }
            catch (OperationCanceledException) { SettStatus(s.Id, new StegStatus { Tilstand = Tilstand.Stoppet }); throw; }
            catch (Exception ex) { SettStatus(s.Id, new StegStatus { Tilstand = Tilstand.Feilet }); Logg.Feil(T("«{0}»: {1}", s.KnappTekst, ex.Message)); throw; }
        }

        private async void KjorAlle(object sender, EventArgs e)
        {
            LesInnstillinger();
            var aktive = VisteSteg.Where(s => s.ErAktiv).ToList();
            if (aktive.Count == 0) { Logg.Advarsel(T("Ingen steg er aktive. Kryss av for stegene som skal kjøres.")); return; }
            if (!BekreftSkarp(T("Alle {0} aktive steg", aktive.Count), aktive)) return;
            var kjorer = NyKjorer();
            bool prove = cbProve.Checked;
            await Utfor(T("Kjører alle steg"), ct =>
            {
                if (prove) Logg.Info(T("Merk: i prøvekjøring rulles hvert steg tilbake, så steg som slår opp i tidligere steg kan melde feil."));
                foreach (var s in aktive)
                {
                    ct.ThrowIfCancellationRequested();
                    KjorOgVis(kjorer, s, prove, ct);
                }
                Logg.Ok(T("Alle steg er kjørt."));
            });
        }

        private void SettStatus(string id, StegStatus ss)
        {
            BeginInvoke((Action)(() =>
            {
                stegStatus[id] = ss;
                Label l;
                if (statusEtiketter.TryGetValue(id, out l)) VisStatus(l, ss);
            }));
        }

        /// <summary>Statusfeltet etter kjøring, på valgt språk. Har steget en feilfil, er feltet understreket og kan klikkes.</summary>
        private static void VisStatus(Label l, StegStatus ss)
        {
            bool klikkbar = ss.Tilstand == Tilstand.Ferdig && ss.Resultat != null && ss.Resultat.Feil > 0 && ss.Resultat.FeilFil != null;
            l.Font = new Font(l.Font, klikkbar ? FontStyle.Underline : FontStyle.Regular);
            l.Cursor = klikkbar ? Cursors.Hand : Cursors.Default;
            switch (ss.Tilstand)
            {
                case Tilstand.Kjorer: l.Text = T("kjører …"); l.ForeColor = Tema.Advarsel; break;
                case Tilstand.Stoppet: l.Text = T("stoppet"); l.ForeColor = Tema.Feil; break;
                case Tilstand.Feilet: l.Text = T("feilet"); l.ForeColor = Tema.Feil; break;
                default:
                    var r = ss.Resultat;
                    l.Text = (r.Provekjoring ? T("Prøve: {0:N0} skrevet", r.Skrevet) : T("{0:N0} skrevet", r.Skrevet)) + (r.Feil > 0 ? ", " + T("{0:N0} feil", r.Feil) : "");
                    l.ForeColor = r.Feil > 0 ? Tema.Advarsel : (r.Provekjoring ? Tema.Blaa : Tema.Suksess);
                    break;
            }
        }

        // ================================================================ feil

        /// <summary>Klikk på statusfeltet: viser feilfilen fra siste kjøring av steget.</summary>
        private void VisFeilForSteg(StegDef s)
        {
            StegStatus ss;
            if (!stegStatus.TryGetValue(s.Id, out ss) || ss.Resultat == null || ss.Resultat.Feil == 0 || ss.Resultat.FeilFil == null) return;
            VisFeil(ss.Resultat.FeilFil, s.KnappTekst);
        }

        /// <summary>Knappen Vis feilfil: velg en feilfil i logg-mappen, nyeste foreslått.</summary>
        private void VelgFeilfil(object sender, EventArgs e)
        {
            string mappe = Logg.Mappe ?? Program.LoggMappe;
            using (var d = new OpenFileDialog
            {
                Title = T("Vis feilfil"),
                InitialDirectory = mappe,
                Filter = T("Feilfiler (feil_*.csv)|feil_*.csv|CSV (*.csv)|*.csv|Alle filer (*.*)|*.*")
            })
            {
                try
                {
                    var nyeste = new DirectoryInfo(mappe).GetFiles("feil_*.csv").OrderByDescending(f => f.LastWriteTime).FirstOrDefault();
                    if (nyeste != null) d.FileName = nyeste.Name;
                }
                catch { }
                if (d.ShowDialog(this) != DialogResult.OK) return;
                VisFeil(d.FileName, null);
            }
        }

        private void VisFeil(string fil, string stegNavn)
        {
            try
            {
                var r = FeilRapport.Les(fil);
                string id = FeilRapport.StegId(fil);
                var st = steg == null || id == null ? null : steg.FirstOrDefault(x => string.Equals(x.Id, id, StringComparison.OrdinalIgnoreCase));
                r.MappedeForst(st);
                if (stegNavn == null && st != null) stegNavn = st.KnappTekst;
                string tittel = stegNavn == null ? T("Feil – {0}", Path.GetFileName(fil)) : T("Feil – {0} – {1}", stegNavn, Path.GetFileName(fil));
                new FeilVindu(tittel, r).Show(this);
                Logg.Info(T("Viser {0}: {1:N0} rader, {2:N0} årsaker", Path.GetFileName(fil), r.Rader.Rows.Count, r.Grupper.Count));
            }
            catch (Exception ex) { Logg.Feil(T("Kunne ikke vise feilfilen {0}: {1}", Path.GetFileName(fil), ex.Message)); }
        }

        /// <summary>«Slett i NXT» (fra 1.65): sletter radene siste skarpe kjøring av steget laget i Visma NXT, etter bekreftelse.</summary>
        private async Task SlettINxt(StegDef s)
        {
            LesInnstillinger();
            SisteImport sist = null;
            try { sist = SisteImport.Les(SisteImport.Fil(s.Id)); } catch (Exception ex) { Logg.Feil(ex.Message); return; }
            if (sist == null || sist.Rader.Count == 0) { Logg.Advarsel(T("«{0}» har ingen import til Visma NXT å slette.", s.KnappTekst)); return; }
            bool prove = cbProve.Checked;
            if (!prove && MessageBox.Show(this, T("Slette {0:N0} rader i Visma NXT (firma-ID {1}, tabell {2}) som «{3}» laget {4:g}?\n\nDette kan ikke angres.", sist.Rader.Count, sist.FirmaId, sist.Tabell, s.KnappTekst, sist.Tid),
                    T("Slett i NXT"), MessageBoxButtons.YesNo, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2) != DialogResult.Yes) return;
            var nxt = new NxtImport(inn, new Transformasjoner(Program.KodeMappe, inn), steg);
            await Utfor(T("Sletter {0} i Visma NXT", s.KnappTekst), ct => nxt.SlettSiste(s, prove, ct));
        }

        private async Task Forhandsvis(StegDef s)
        {
            LesInnstillinger();
            DataTable dt = null;
            if (inn.TilNxt)
            {
                var nxt = new NxtImport(inn, new Transformasjoner(Program.KodeMappe, inn), steg);
                await Utfor(T("Forhåndsviser {0}", s.KnappTekst), ct => { dt = nxt.Forhandsvis(s, 200); });
                if (dt != null)
                {
                    int f = dt.AsEnumerable().Count(r => !string.IsNullOrEmpty(r.Field<string>("_Feil")));
                    string kilde = inn.FraFil(s.Id) ? T("filen {0}", Path.GetFileName(inn.Kilde(s.Id).Fil)) : Sprak.KildeNavn;
                    new Tabellvindu(T("Forhåndsvisning – {0} → Visma NXT {1}", s.KnappTekst, s.NxtTabell),
                        T("De første {0} radene fra {2}, slik de sendes til Visma NXT (kolonnene har feltnavnene i NXT). {1} rader har merknader i kolonnen _Feil. Ingenting er sendt.", dt.Rows.Count, f, kilde), dt).Show(this);
                }
                return;
            }
            var motor = NyMotor();
            await Utfor(T("Forhåndsviser {0}", s.KnappTekst), ct => { dt = motor.Forhandsvis(s, 200); });
            if (dt != null)
            {
                int feil = dt.AsEnumerable().Count(r => !string.IsNullOrEmpty(r.Field<string>("_Feil")));
                string fra = inn.FraFil(s.Id) ? T("filen {0}", Path.GetFileName(inn.Kilde(s.Id).Fil)) : Sprak.KildeNavn;
                new Tabellvindu(T("Forhåndsvisning – {0} → {1}", s.KnappTekst, s.MaalTabell),
                    T("De første {0} radene fra {2}, slik de blir i Visma Business. {1} rader har merknader i kolonnen _Feil. Ingenting er skrevet.", dt.Rows.Count, feil, fra), dt).Show(this);
            }
        }

        // ================================================================ Fri Data Import (fra 1.51)

        /// <summary>Åpner vinduet Fri Data Import. Tabellene og databasene leses fra SQL Server hver gang vinduet åpnes.</summary>
        private async void ApneDataImport(object sender, EventArgs e)
        {
            LesInnstillinger();
            if (StoppForNxt(T("Fri Data Import"))) return;
            if (dataImportVindu != null && !dataImportVindu.IsDisposed) { dataImportVindu.Activate(); return; }
            var motor = NyMotor();
            List<string> tabeller = null, databaser = null;
            // Med Fra system «M3 (fil)» (fra 1.80) leses ikke databaselisten: datakilden kan bare være en fil
            bool kunFil = inn.KunFil;
            await Utfor(T("Leser tabellene i Visma Business"), ct => { tabeller = motor.ListTabeller(); databaser = kunFil ? new List<string>() : motor.ListDatabaser(); });
            if (tabeller == null) return;
            if (kunFil) Logg.Info(T("Fri Data Import: {0:N0} tabeller i {1}. Datakilden er fil (Fra system er M3 (fil)).", tabeller.Count, inn.VbDatabase));
            else Logg.Info(T("Fri Data Import: {0:N0} tabeller i {1}, {2:N0} databaser på serveren", tabeller.Count, inn.VbDatabase, databaser.Count));
            var v = new DataImportVindu(inn.DataImport, tabeller, databaser, cbProve.Checked, kunFil);
            v.HentTabell = t => { long rader; var k = NyMotor().TabellKolonner(t, out rader); return Tuple.Create(k, rader); };
            v.HentKildeTabeller = db => NyMotor().ListTabeller(db);
            v.HentKildeKolonner = (db, t) => NyMotor().KildeKolonner(db, t);
            v.Forhandsvis = ForhandsvisDataImport;
            v.Kjor = KjorDataImport;
            v.FormClosed += (s, a) => { if (dataImportVindu == v) dataImportVindu = null; };
            dataImportVindu = v;
            PlasserDataImport(v);
            v.Show(this);
        }

        /// <summary>Fri Data Import legger seg kant i kant med hovedvinduets øvre kant, midt over hovedvinduet (fra 1.54),
        /// og holdes innenfor skjermen hovedvinduet står på (blir lavere hvis skjermen ikke har plass).</summary>
        private void PlasserDataImport(Form v)
        {
            var skjerm = Screen.FromControl(this).WorkingArea;
            var hoved = WindowState == FormWindowState.Maximized ? skjerm : Bounds;
            int b = Math.Min(v.Width, skjerm.Width), h = Math.Min(v.Height, skjerm.Bottom - Math.Max(hoved.Top, skjerm.Top));
            int x = hoved.Left + (hoved.Width - b) / 2;
            x = Math.Max(skjerm.Left, Math.Min(x, skjerm.Right - b));
            int y = Math.Max(skjerm.Top, hoved.Top);
            v.StartPosition = FormStartPosition.Manual;
            v.Bounds = new Rectangle(x, y, b, Math.Max(v.MinimumSize.Height, h));
        }

        private void HuskDataImport(DataImportValg valg)
        {
            inn.DataImport = valg.Kopi();
            try { inn.LagreDataImport(Program.KonfigFil); } catch (Exception ex) { Logg.Advarsel(T("Kunne ikke lagre valgene for Fri Data Import: {0}", ex.Message)); }
        }

        private async Task ForhandsvisDataImport(DataImportValg valg)
        {
            HuskDataImport(valg);
            var motor = NyMotor();
            DataTable dt = null;
            string merknad = null;
            await Utfor(T("Forhåndsviser Fri Data Import til {0}", valg.Tabell), ct => { dt = motor.ForhandsvisDataImport(valg, 200, ct, out merknad); });
            if (dt == null) return;
            int feil = dt.AsEnumerable().Count(r => !string.IsNullOrEmpty(r.Field<string>("_Feil")));
            string fra = valg.FraFil ? T("filen {0}", Path.GetFileName(valg.Fil)) : T("databasen {0}", valg.Database);
            new Tabellvindu(T("Forhåndsvisning – Fri Data Import → {0}", valg.Tabell),
                T("De første {0} radene fra {2}, slik de blir i Visma Business. {1} rader har merknader i kolonnen _Feil. Ingenting er skrevet.", dt.Rows.Count, feil, fra)
                + (string.IsNullOrEmpty(merknad) ? "" : " " + merknad), dt).Show(dataImportVindu ?? (IWin32Window)this);
        }

        private async Task KjorDataImport(DataImportValg valg, bool prove)
        {
            HuskDataImport(valg);
            if (!prove)
            {
                string db = T("{0} på {1}", tbVbDb.Text.Trim(), tbInstans.Text.Trim());
                if (MessageBox.Show(dataImportVindu ?? (IWin32Window)this, T("Fri Data Import skriver til tabellen {0} i Visma Business-databasen «{1}».\n\nHar du tatt backup? Fortsette?", valg.Tabell, db),
                    T("Skarp kjøring"), MessageBoxButtons.YesNo, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2) != DialogResult.Yes) return;
            }
            var motor = NyMotor();
            await Utfor(T("Fri Data Import til {0}", valg.Tabell), ct =>
            {
                var r = motor.KjorDataImport(valg, prove, ct, n => BeginInvoke((Action)(() => statusTekst.Text = T("Fri Data Import: {0:N0} rader lest", n))));
                if (r.Feil > 0 && r.FeilFil != null) Logg.Advarsel("  " + T("Trykk «Vis feilfil» for å se feilene gruppert etter årsak."));
            });
        }

        private async void TestFraSystem(object sender, EventArgs e)
        {
            var motor = NyMotor();
            await Utfor(T("Tester tilkoblingen til Fra system"), ct => { foreach (var l in motor.TestFraSystem()) (l.Ok ? (Action<string>)Logg.Ok : Logg.Feil)(l.Tekst); });
        }

        private async void TestTilSystem(object sender, EventArgs e)
        {
            var motor = NyMotor();
            await Utfor(T("Tester tilkoblingen til Til system"), ct => { foreach (var l in motor.TestTilSystem()) (l.Ok ? (Action<string>)Logg.Ok : Logg.Feil)(l.Tekst); });
        }

        /// <summary>Oppdaterer kodemapping\land.csv og valuta.csv fra Visma Business-databasen (fra 1.70).</summary>
        private async void HentLandOgValuta(object sender, EventArgs e)
        {
            LesInnstillinger();
            if (StoppForNxt(T("Hent land og valuta fra VB"))) return;
            var motor = NyMotor();
            await Utfor(T("Henter land og valuta fra Visma Business"), ct => motor.HentLandOgValutaFraVb(Program.KodeMappe));
        }

        private async void Valider(object sender, EventArgs e)
        {
            LesInnstillinger();
            if (inn.TilNxt)
            {
                var nxt = new NxtImport(inn, new Transformasjoner(Program.KodeMappe, inn), steg);
                await Utfor(T("Validerer mapping"), ct =>
                {
                    Logg.Info(T("Validerer mapping mot M3 og Visma NXT …"));
                    int f = nxt.Valider(steg);
                    if (f == 0) Logg.Ok(T("Alle steg er validert uten feil.")); else Logg.Advarsel(T("Validering fant {0} feil. Rett mapping-filene og trykk «Last mapping på nytt».", f));
                });
                return;
            }
            var motor = NyMotor();
            await Utfor(T("Validerer mapping"), ct =>
            {
                Logg.Info(T("Validerer mapping mot M3 og Visma Business …"));
                int feil = motor.Valider(steg, avstemming);
                if (feil == 0) Logg.Ok(T("Alle steg er validert uten feil.")); else Logg.Advarsel(T("Validering fant {0} feil. Rett mapping-filene og trykk «Last mapping på nytt».", feil));
            });
        }

        private async void Avstem(object sender, EventArgs e)
        {
            LesInnstillinger();
            if (StoppForNxt(T("Avstem M3 mot Visma Business"))) return;
            var motor = NyMotor();
            DataTable dt = null;
            await Utfor(T("Avstemmer"), ct => { dt = motor.Avstem(avstemming); });
            if (dt != null)
                new Tabellvindu(T("Avstem M3 mot Visma Business"), T("Differanse = Visma Business − kilden. Kilden er M3, eller filen når steget er importert fra fil (kolonnen Kilde). Kontrollene ligger i mapping\\avstemming.json."), dt).Show(this);
        }

        private async void TaBackup(object sender, EventArgs e)
        {
            LesInnstillinger();
            if (StoppForNxt(T("Ta backup av VB-databasen"))) return;
            var motor = NyMotor();
            await Utfor(T("Tar backup"), ct => { Logg.Info(T("Tar backup av Visma Business-databasen …")); Logg.Ok(T("Backup lagret: {0}", motor.TaBackup())); });
        }

        private async void Gjenopprett(object sender, EventArgs e)
        {
            LesInnstillinger();
            if (StoppForNxt(T("Gjenopprett VB-databasen"))) return;
            var motor = NyMotor();
            string db = inn.VbDatabase;
            if (string.IsNullOrWhiteSpace(db)) { Logg.Feil(T("VB-database er ikke fylt inn.")); return; }

            string mappe = null;
            await Utfor(T("Finner backupmappen"), ct => { mappe = motor.FinnBackupMappe(); });

            string fil;
            using (var d = new OpenFileDialog
            {
                Title = T("Velg backup som skal gjenopprettes over {0}", db),
                Filter = T("SQL Server-backup (*.bak)|*.bak|Alle filer (*.*)|*.*"),
                CheckFileExists = Motor.ErLokalInstans(inn.SqlInstans),
                RestoreDirectory = true
            })
            {
                if (!string.IsNullOrEmpty(mappe) && Directory.Exists(mappe)) d.InitialDirectory = mappe;
                if (d.ShowDialog(this) != DialogResult.OK) return;
                fil = d.FileName;
            }

            BackupInfo info = null;
            await Utfor(T("Leser backupfilen"), ct => { info = motor.LesBackupInfo(fil); });
            if (info == null) return;

            bool backupForst;
            using (var b = new GjenopprettDialog(db, inn.SqlInstans, info, Motor.ErLokalInstans(inn.SqlInstans)))
            {
                if (b.ShowDialog(this) != DialogResult.OK) { Logg.Info(T("Gjenoppretting avbrutt.")); return; }
                backupForst = b.BackupForst;
            }

            await Utfor(T("Gjenoppretter {0}", db), ct =>
            {
                if (backupForst)
                {
                    Logg.Info(T("Tar backup av nåværende database før gjenoppretting …"));
                    Logg.Ok(T("Backup lagret: {0}", motor.TaBackup()));
                }
                Logg.Info(T("Gjenoppretter {0} fra {1} (tatt {2:dd.MM.yyyy HH:mm:ss}) …", db, Path.GetFileName(info.Fil), info.Tatt));
                motor.Gjenopprett(info);
                Logg.Ok(T("{0} er gjenopprettet fra {1}.", db, Path.GetFileName(info.Fil)));
            });
        }

        // ================================================================ logg

        private void SkrivLogg(string linje)
        {
            if (IsDisposed) return;
            if (InvokeRequired) { BeginInvoke((Action<string>)SkrivLogg, linje); return; }
            foreach (var lb in new[] { loggBoks, loggBoks2 })
                if (lb != null && !lb.IsDisposed) lb.AppendText(linje + Environment.NewLine);
        }

        private static TextBox NyLoggBoks()
        {
            return new TextBox { Multiline = true, ReadOnly = true, ScrollBars = ScrollBars.Vertical, WordWrap = true, BorderStyle = BorderStyle.None, Font = new Font("Consolas", 9.5f), BackColor = Tema.Flate, ForeColor = Tema.Tekst, Dock = DockStyle.Fill };
        }

        /// <summary>Aktivitetsvinduet: panel med tittel og hjelpetekst på samme linje, og loggen i en mørk grå ramme (1.39).
        /// Brukes på begge fanene (fra 1.40); <paramref name="bunnMarg"/> er avstanden fra rammen til bunnen av panelet.</summary>
        private NxtPanel Aktivitetsvindu(string navn, TextBox logg, int bunnMarg)
        {
            var panel = new NxtPanel { Name = navn, Tittel = T("Aktivitetsvinduet"), Undertittel = T("Kopier inn feil og mangler herfra og inn til Claude for videre utvikling."), Dock = DockStyle.Fill, Padding = new Padding(12, 38, 6, bunnMarg) };
            var ramme = new Panel { Dock = DockStyle.Fill, BackColor = Tema.Ramme, Padding = new Padding(1) };
            var flate = new Panel { Dock = DockStyle.Fill, BackColor = Tema.Flate, Padding = new Padding(6, 4, 0, 0) };
            flate.Controls.Add(logg);
            ramme.Controls.Add(flate);
            panel.Controls.Add(ramme);
            tips.SetToolTip(panel, panel.Undertittel);   // hjelpeteksten kuttes med … når panelet er smalt
            return panel;
        }

        protected override void OnShown(EventArgs e)
        {
            base.OnShown(e);
            vist = true;
            // Programmet åpner på Import når tilkoblingen er fylt ut, ellers på Tilkobling og utvalg
            bool tilKlar = inn.TilNxt ? !string.IsNullOrWhiteSpace(inn.NxtFirmaId) : !string.IsNullOrWhiteSpace(inn.SqlInstans) && !string.IsNullOrWhiteSpace(inn.VbDatabase);
            faner.Velg(tilKlar && (inn.KunFil || !string.IsNullOrWhiteSpace(inn.M3SqlInstans)) ? 1 : 0);
        }

        /// <summary>Første gang Import-fanen vises: midtstill linjen med prøvekjøring og sett delelinjen. Gjøres når siden er synlig,
        /// fordi en skjult SplitContainer ikke har riktig størrelse.</summary>
        private void KlargjorImport()
        {
            if (!vist) return;
            MidtstillValgLinje();
            if (importKlar) return;
            importKlar = true;
            delt.Panel1MinSize = 400;
            delt.SplitterDistance = Math.Min(inn.TilNxt ? 1080 : 970, Math.Max(400, ClientSize.Width - 420));
        }

        /// <summary>Åpner vinduet med størrelsen og plasseringen det hadde da programmet sist ble lukket (fra 1.44),
        /// så lenge det fortsatt er synlig på en skjerm. Ellers brukes standarden over.</summary>
        private void BrukLagretVindu()
        {
            var v = inn.Vindu;
            if (v == null || v.Bredde < MinimumSize.Width || v.Hoyde < MinimumSize.Height) return;
            var r = new Rectangle(v.X, v.Y, v.Bredde, v.Hoyde);
            bool synlig = Screen.AllScreens.Any(s => { var o = Rectangle.Intersect(s.WorkingArea, r); return o.Width >= 200 && o.Height >= 100; });
            if (!synlig) return;
            StartPosition = FormStartPosition.Manual;
            WindowState = FormWindowState.Normal;
            Bounds = r;
            if (v.Maksimert) WindowState = FormWindowState.Maximized;
        }

        /// <summary>Bytt prosjekt (fra 1.73): ikke mens noe kjører. Vinduet lukkes, og Program.Main viser prosjektvalget.</summary>
        /// <summary>Fra 1.82: henter eller bytter kundelogoen i prosjektet (konfig\logo.png).</summary>
        private void ByttLogo()
        {
            using (var d = new LogoDialog(logo.Bilde != null))
            {
                if (d.ShowDialog(this) != DialogResult.OK) return;
                try
                {
                    if (d.Fjernet)
                    {
                        if (File.Exists(KundeLogo.Fil)) File.Delete(KundeLogo.Fil);
                        logo.Bilde = null;
                        Logg.Info(T("Kundelogoen er fjernet."));
                    }
                    else if (d.Resultat != null)
                    {
                        KundeLogo.Lagre(d.Resultat, KundeLogo.Fil);
                        logo.Bilde = new Bitmap(d.Resultat);
                        Logg.Info(T("Kundelogoen er lagret: {0}", KundeLogo.Fil));
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(this, T("Logoen kunne ikke lagres: {0}", ex.Message), Text, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
        }

        private void BeOmByttProsjekt()
        {
            if (avbryt != null) { MessageBox.Show(this, T("Vent til kjøringen er ferdig, eller trykk Stopp, før du bytter prosjekt."), Text, MessageBoxButtons.OK, MessageBoxIcon.Information); return; }
            ByttProsjekt = true;
            Close();
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            base.OnFormClosing(e);
            if (e.Cancel || WindowState == FormWindowState.Minimized && RestoreBounds.Width <= 0) return;
            var r = WindowState == FormWindowState.Normal ? Bounds : RestoreBounds;
            inn.Vindu = new VinduPlass { X = r.X, Y = r.Y, Bredde = r.Width, Hoyde = r.Height, Maksimert = WindowState == FormWindowState.Maximized };
            try { inn.LagreVindu(Program.KonfigFil); } catch (Exception) { }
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
        private readonly ToolTip tips = new ToolTip { AutoPopDelay = 30000, ShowAlways = true };
        private readonly CheckBox cbBackup;
        public bool BackupForst { get { return cbBackup.Checked; } }

        private static string T(string tekst, params object[] a) { return Sprak.T(tekst, a); }

        public GjenopprettDialog(string db, string instans, BackupInfo b, bool lokal)
        {
            Text = T("Gjenopprett VB-databasen");
            Font = Tema.Skrift(9f);
            BackColor = Tema.Flate;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false; MinimizeBox = false;
            StartPosition = FormStartPosition.CenterParent;

            var tl = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, Padding = new Padding(12) };
            tl.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            tl.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f));
            int rad = 0;
            var advarsel = new Label
            {
                Text = T("Databasen «{0}» på {1} overskrives med innholdet i backupen. Alle tilkoblinger mot databasen kobles fra, og arbeid som ikke er lagret i Visma Business går tapt.", db, instans),
                AutoSize = true, MaximumSize = new Size(550, 0), ForeColor = Tema.FeilTekst, Font = Tema.Halvfet(9f), Margin = new Padding(3, 0, 3, 10)
            };
            tl.Controls.Add(advarsel, 0, rad); tl.SetColumnSpan(advarsel, 2); rad++;

            Linje(tl, T("Backupfil"), b.Fil, rad++);
            Linje(tl, T("Tatt"), b.Tatt.HasValue ? b.Tatt.Value.ToString("dd.MM.yyyy HH:mm:ss") : T("ukjent"), rad++);
            Linje(tl, T("Tatt av database"), string.IsNullOrEmpty(b.Server) ? b.Database : T("{0} på {1}", b.Database, b.Server), rad++);
            Linje(tl, T("Overskriver"), T("{0} på {1}", db, instans), rad++);

            var merknader = new List<string>();
            if (!string.Equals(b.Database, db, StringComparison.OrdinalIgnoreCase))
                merknader.Add(T("Backupen er tatt av en annen database ({0}).", b.Database));
            if (b.Antall > 1) merknader.Add(T("Filen inneholder {0} backuper. Den første gjenopprettes.", b.Antall));
            if (!lokal) merknader.Add(T("SQL Server kjører på en annen maskin. Stien til filen må finnes på SQL-serveren."));
            if (merknader.Count > 0)
            {
                var m = new Label { Text = T("Merk: {0}", string.Join(" ", merknader)), AutoSize = true, MaximumSize = new Size(550, 0), ForeColor = Tema.Advarsel, Margin = new Padding(3, 8, 3, 0) };
                tl.Controls.Add(m, 0, rad); tl.SetColumnSpan(m, 2); rad++;
            }

            cbBackup = new NxtAvkrysning { Text = T("Ta backup av nåværende database først"), Checked = true, AutoSize = true, Margin = new Padding(3, 12, 3, 3) };
            tl.Controls.Add(cbBackup, 0, rad); tl.SetColumnSpan(cbBackup, 2); rad++;

            var lBekreft = new Label { Text = T("Skriv databasenavnet «{0}» for å bekrefte:", db), AutoSize = true, Margin = new Padding(3, 12, 3, 3) };
            tl.Controls.Add(lBekreft, 0, rad); tl.SetColumnSpan(lBekreft, 2); rad++;
            var tbBekreft = new TextBox();
            var bekreftFelt = new NxtFelt(tbBekreft) { Width = 210, Height = 28 };
            tl.Controls.Add(bekreftFelt, 0, rad); tl.SetColumnSpan(bekreftFelt, 2); rad++;

            var knapper = new FlowLayoutPanel { Dock = DockStyle.Bottom, Height = 44, FlowDirection = FlowDirection.RightToLeft, Padding = new Padding(8) };
            var avbryt = new NxtKnapp(KnappStil.Vanlig) { Text = T("Avbryt"), DialogResult = DialogResult.Cancel, Width = 90, Height = 30 };
            var ok = new NxtKnapp(KnappStil.Fare) { Text = T("Gjenopprett"), DialogResult = DialogResult.OK, Width = 110, Height = 30, Enabled = false };
            tbBekreft.TextChanged += (s, e) => ok.Enabled = string.Equals(tbBekreft.Text.Trim(), db, StringComparison.OrdinalIgnoreCase);
            tips.SetToolTip(cbBackup, T("Anbefalt. Tar backup av databasen slik den er nå, før den overskrives, så du kan angre."));
            tips.SetToolTip(tbBekreft, T("Skriv navnet på databasen for å bekrefte at du vil overskrive den. Knappen Gjenopprett kan ikke trykkes før navnet stemmer."));
            tips.SetToolTip(bekreftFelt, tips.GetToolTip(tbBekreft));
            tips.SetToolTip(avbryt, T("Lukker uten å endre noe."));
            tips.SetToolTip(ok, T("Overskriver databasen med valgt backup. Kan bare angres med en ny gjenoppretting."));
            Tema.TipsForDeaktiverte(knapper, tips);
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
            tl.Controls.Add(new Label { Text = etikett, AutoSize = true, ForeColor = Tema.Dempet, Margin = new Padding(3, 3, 12, 3) }, 0, rad);
            tl.Controls.Add(new Label { Text = verdi, AutoSize = true, MaximumSize = new Size(420, 0), Margin = new Padding(3) }, 1, rad);
        }
    }

    /// <summary>Spør etter versjon, beskrivelse og GitHub-adresse før push. Krever at brukeren bekrefter at versjonen er testet.</summary>
    public class PushDialog : Form
    {
        private readonly TextBox tbUrl, tbVersjon, tbUtfortAv, tbBeskrivelse, tbNavn, tbEpost;
        private readonly CheckBox cbTestet;
        private readonly Button ok;
        private readonly bool trengerBruker;
        private readonly ToolTip tips = new ToolTip { AutoPopDelay = 30000, ShowAlways = true };

        private static string T(string tekst, params object[] a) { return Sprak.T(tekst, a); }

        public string RepoUrl { get { return tbUrl.Text.Trim(); } }
        public string Versjon { get { return tbVersjon.Text.Trim(); } }
        public string Beskrivelse { get { return tbBeskrivelse.Text.Trim(); } }
        /// <summary>Hvem som har gjort endringene (fra 1.99). Står i commit-meldingen og versjonsmerket, ikke som Git-forfatter.</summary>
        public string UtfortAv { get { return tbUtfortAv.Text.Trim(); } }
        public string Navn { get { return tbNavn.Text.Trim(); } }
        public string Epost { get { return tbEpost.Text.Trim(); } }

        public PushDialog(GitStatus status)
        {
            trengerBruker = !status.HarBruker;
            Text = T("Push til GitHub");
            Font = Tema.Skrift(9f);
            BackColor = Tema.Flate;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false; MinimizeBox = false;
            StartPosition = FormStartPosition.CenterParent;
            ClientSize = new Size(560, trengerBruker ? 436 : 372);

            var tl = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, Padding = new Padding(12) };
            tl.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            tl.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f));

            string info = !status.ErRepo
                ? T("Første gang: programmappen gjøres til et Git-repo og kobles til GitHub. Repoet på GitHub må finnes og være tomt.")
                : T("Gren: {0}   ·   Siste versjon: {1}   ·   {2} endrede filer", status.Gren, status.SisteVersjon ?? T("ingen"), status.Endringer);
            var lInfo = new Label { Text = info, AutoSize = true, MaximumSize = new Size(530, 0), ForeColor = Tema.Dempet, Margin = new Padding(3, 0, 3, 10) };
            tl.Controls.Add(lInfo, 0, 0); tl.SetColumnSpan(lInfo, 2);

            tbUrl = new TextBox { Dock = DockStyle.Fill, Text = status.RepoUrl ?? GitArkiv.StandardRepo };
            tbVersjon = new TextBox { Width = 100, Text = Konverteringsfabrikken.Versjon.Tag, ReadOnly = true };
            tbUtfortAv = new TextBox { Dock = DockStyle.Fill };
            tbBeskrivelse = new TextBox { Dock = DockStyle.Fill, Multiline = true, Height = 90, ScrollBars = ScrollBars.Vertical };
            tbNavn = new TextBox { Dock = DockStyle.Fill, Text = Environment.UserName };
            tbEpost = new TextBox { Dock = DockStyle.Fill };

            int rad = 1;
            Legg(tl, T("GitHub-repo"), new NxtFelt(tbUrl) { Dock = DockStyle.Fill, Height = 28 }, rad++);
            Legg(tl, T("Versjon"), new NxtFelt(tbVersjon) { Width = 110, Height = 28 }, rad++);
            tips.SetToolTip(tbVersjon, T("Programmets versjonsnummer, slik det vises øverst i vinduet. Endres i src\\Versjon.cs."));
            Legg(tl, T("Utført av"), new NxtFelt(tbUtfortAv) { Dock = DockStyle.Fill, Height = 28 }, rad++);
            tips.SetToolTip(tbUtfortAv, T("Navnet på den som har gjort endringene. Alle pusher med samme GitHub-bruker, så navnet settes inn i versjonshistorikken, for eksempel «v1.99 (Kari): …»."));
            Legg(tl, T("Hva er endret og testet"), new NxtFelt(tbBeskrivelse) { Dock = DockStyle.Fill, Height = 96 }, rad++);
            if (trengerBruker)
            {
                Legg(tl, T("Ditt navn"), new NxtFelt(tbNavn) { Dock = DockStyle.Fill, Height = 28 }, rad++);
                Legg(tl, T("Din e-post"), new NxtFelt(tbEpost) { Dock = DockStyle.Fill, Height = 28 }, rad++);
            }
            cbTestet = new NxtAvkrysning { Text = T("Denne versjonen er testet (enhetstester, Valider mapping og prøvekjøring)"), AutoSize = true, MaximumSize = new Size(530, 0), Margin = new Padding(3, 10, 3, 3) };
            tl.Controls.Add(cbTestet, 0, rad); tl.SetColumnSpan(cbTestet, 2); rad++;
            var merk = new Label { Text = T("Logg, innstillinger, nummerkart og exe-filen sendes ikke."), AutoSize = true, ForeColor = Tema.Dempet };
            tl.Controls.Add(merk, 0, rad); tl.SetColumnSpan(merk, 2); rad++;

            var knapper = new FlowLayoutPanel { Dock = DockStyle.Bottom, Height = 44, FlowDirection = FlowDirection.RightToLeft, Padding = new Padding(8) };
            var avbryt = new NxtKnapp(KnappStil.Vanlig) { Text = T("Avbryt"), DialogResult = DialogResult.Cancel, Width = 90, Height = 30 };
            ok = new NxtKnapp(KnappStil.Hoved) { Text = T("Push til GitHub"), Width = 130, Height = 30, Enabled = false };
            ok.Click += Godkjenn;
            tips.SetToolTip(tbUrl, T("Adressen til GitHub-repoet versjonen sendes til."));
            tips.SetToolTip(tbBeskrivelse, T("Skriv kort hva som er endret og hvordan det er testet. Teksten blir med i versjonshistorikken på GitHub."));
            tips.SetToolTip(tbNavn, T("Navnet ditt, slik det skal stå som forfatter på GitHub."));
            tips.SetToolTip(tbEpost, T("E-postadressen din, slik den skal stå som forfatter på GitHub."));
            tips.SetToolTip(cbTestet, T("Bekreft at versjonen er testet. Knappen Push til GitHub kan ikke trykkes før dette er krysset av."));
            tips.SetToolTip(avbryt, T("Lukker uten å endre noe."));
            tips.SetToolTip(ok, T("Sender versjonen til GitHub: commit, versjonsmerke og push."));
            Tema.TipsForDeaktiverte(knapper, tips);
            knapper.Controls.Add(avbryt); knapper.Controls.Add(ok);
            CancelButton = avbryt;

            EventHandler sjekk = (s, e) => ok.Enabled = cbTestet.Checked && Versjon.Length > 0 && UtfortAv.Length > 0 && Beskrivelse.Length > 0 && RepoUrl.Length > 0;
            cbTestet.CheckedChanged += sjekk; tbVersjon.TextChanged += sjekk; tbUtfortAv.TextChanged += sjekk; tbBeskrivelse.TextChanged += sjekk; tbUrl.TextChanged += sjekk;

            Controls.Add(tl);
            Controls.Add(knapper);
            ActiveControl = tbUtfortAv;
        }

        private static void Legg(TableLayoutPanel tl, string tekst, Control c, int rad)
        {
            tl.Controls.Add(new Label { Text = tekst, AutoSize = true, Anchor = AnchorStyles.Left | AnchorStyles.Top, Margin = new Padding(3, 6, 10, 0) }, 0, rad);
            tl.Controls.Add(c, 1, rad);
        }

        private void Godkjenn(object sender, EventArgs e)
        {
            string feil = GitArkiv.SjekkRepoUrl(RepoUrl);
            if (feil == null && !GitArkiv.GyldigVersjon(Versjon)) feil = T("Versjonen må ha formen v1.0 eller v1.0.1.");
            if (feil == null && trengerBruker && (Navn.Length == 0 || Epost.IndexOf('@') < 1)) feil = T("Fyll inn navn og en gyldig e-postadresse. De står som forfatter av versjonen på GitHub.");
            if (feil != null) { MessageBox.Show(this, feil, Text, MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
            DialogResult = DialogResult.OK;
        }
    }

    /// <summary>Viser en tabell (forhåndsvisning eller avstemming) med eksport til CSV. Kolonneoverskriftene er kolonnenes Caption,
    /// så de vises på valgt språk. Kolonner merket med ExtendedProperties["Status"] fargelegges: OK grønn, annen tekst rød.</summary>
    public class Tabellvindu : Form
    {
        private readonly ToolTip tips = new ToolTip { AutoPopDelay = 30000, ShowAlways = true };
        private readonly DataTable data;

        public Tabellvindu(string tittel, string forklaring, DataTable data)
        {
            this.data = data;
            Text = tittel;
            Size = new Size(1150, 620);
            StartPosition = FormStartPosition.CenterParent;
            Font = Tema.Skrift(9f);

            var grid = new DataGridView
            {
                Dock = DockStyle.Fill, DataSource = data, ReadOnly = true, AllowUserToAddRows = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.DisplayedCells, BackgroundColor = Color.White,
                RowHeadersVisible = false
            };
            Tema.StilTabell(grid);
            grid.DataBindingComplete += (s, e) =>
            {
                foreach (DataGridViewColumn c in grid.Columns)
                    if (data.Columns.Contains(c.DataPropertyName)) c.HeaderText = data.Columns[c.DataPropertyName].Caption;
            };
            grid.CellFormatting += (s, e) =>
            {
                var navn = grid.Columns[e.ColumnIndex].DataPropertyName;
                if (!data.Columns.Contains(navn) || !data.Columns[navn].ExtendedProperties.ContainsKey("Status")) return;
                string v = e.Value == null ? "" : e.Value.ToString();
                if (v == "OK") e.CellStyle.BackColor = Tema.SuksessFlate;
                else if (v != "") e.CellStyle.BackColor = Tema.FeilFlate;
            };
            var topp = new Panel { Dock = DockStyle.Top, Height = 40 };
            topp.Controls.Add(new Label { Text = forklaring, AutoSize = true, Location = new Point(10, 12) });
            var eksport = new NxtKnapp(KnappStil.Vanlig) { Text = Sprak.T("Eksporter CSV"), Dock = DockStyle.Right, Width = 120 };
            eksport.Click += Eksporter;
            tips.SetToolTip(eksport, Sprak.T("Lagrer tabellen som en CSV-fil som kan åpnes i Excel."));
            topp.Controls.Add(eksport);
            Controls.Add(grid);
            Controls.Add(topp);
        }

        private void Eksporter(object sender, EventArgs e)
        {
            using (var d = new SaveFileDialog { Filter = "CSV (*.csv)|*.csv", FileName = Sprak.T("eksport") + ".csv" })
            {
                if (d.ShowDialog(this) != DialogResult.OK) return;
                var sb = new StringBuilder();
                sb.AppendLine(string.Join(";", data.Columns.Cast<DataColumn>().Select(c => c.Caption)));
                foreach (DataRow r in data.Rows)
                    sb.AppendLine(string.Join(";", r.ItemArray.Select(v => "\"" + Transformasjoner.Tekst(v).Replace("\"", "\"\"") + "\"")));
                File.WriteAllText(d.FileName, sb.ToString(), new UTF8Encoding(true));
            }
        }
    }
}
