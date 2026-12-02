using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Text;
using System.IO;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace Konverteringsfabrikken
{
    /// <summary>Designet i Visma NXT-stil (fra 1.34, rettet i 1.35 etter skjermbilder av Business NXT 29.10.2026):
    /// lys blågrå bakgrunn uten farget topplinje, hvite paneler med runde hjørner, mørk skifergrå tekst, hvite knapper med grå kant,
    /// mintgrønn markering med mørk petrol strek for valgt rad/meny, ferskenfarge når en knapp er aktiv, og skriften Inter.
    /// Inter ligger i fonter\ og lastes privat for programmet (ingen installasjon). Mangler den, brukes Segoe UI.</summary>
    public static class Tema
    {
        /// <summary>Setter verktøytips på en kontroll, på kontrollene inni den (f.eks. tekstdelen av et tallfelt)
        /// og på NxtFelt-rammen rundt den, så tipset vises uansett hvor musen står (fra 1.49).</summary>
        public static void SettTips(ToolTip tips, Control c, string tekst)
        {
            tips.SetToolTip(c, tekst);
            foreach (Control b in c.Controls) SettTips(tips, b, tekst);
            if (c.Parent is NxtFelt) tips.SetToolTip(c.Parent, tekst);
        }

        private static readonly HashSet<Control> tipsKoblet = new HashSet<Control>();

        /// <summary>Viser verktøytipset også på knapper som er deaktivert (grå). WinForms viser ikke tips på deaktiverte kontroller,
        /// fordi de ikke får musehendelser; her følger beholderen musen og viser tipset for barnet under den (fra 1.49).
        /// Kobles på hver beholder én gang, også når den kalles flere ganger.</summary>
        public static void TipsForDeaktiverte(Control rot, ToolTip tips)
        {
            if (rot == null || tipsKoblet.Contains(rot)) return;
            if (rot.Controls.Count > 0 || rot is Panel)
            {
                tipsKoblet.Add(rot);
                rot.Disposed += (s, e) => tipsKoblet.Remove((Control)s);
                Control vist = null;
                rot.MouseMove += (s, e) =>
                {
                    var beholder = (Control)s;
                    var barn = beholder.GetChildAtPoint(e.Location, GetChildAtPointSkip.Invisible);
                    string t = barn != null && !barn.Enabled ? tips.GetToolTip(barn) : "";
                    if (!string.IsNullOrEmpty(t))
                    {
                        if (barn != vist) { vist = barn; tips.Show(t, beholder, barn.Left, barn.Bottom + 4, tips.AutoPopDelay > 0 ? tips.AutoPopDelay : 10000); }
                    }
                    else if (vist != null) { tips.Hide(beholder); vist = null; }
                };
                rot.MouseLeave += (s, e) => { if (vist != null) { tips.Hide((Control)s); vist = null; } };
            }
            foreach (Control c in rot.Controls) TipsForDeaktiverte(c, tips);
        }

        // Farger målt i Business NXT (skjermbilder, 29.10.2026)
        public static readonly Color Navigasjon = Farge("#EAECEF");     // topplinjen har samme farge som bakgrunnen
        public static readonly Color NavTekst = Farge("#1B2A2C");
        public static readonly Color NavDempet = Farge("#4A5A5E");
        public static readonly Color Bakgrunn = Farge("#EAECEF");       // sidebakgrunn (1.78: noen nyanser mørkere enn NXT sin #F2F3F5, Tom)
        public static readonly Color DialogBakgrunn = Farge("#E1E5E8");  // litt mørkere bakgrunn i Fri Data Import, så vinduet skiller seg fra hovedvinduet (1.54)
        public static readonly Color Flate = Color.White;                // paneler, tabeller, felt
        public static readonly Color FlateSvak = Farge("#F7F8F9");      // faner som ikke er valgt, rader i filterlinje
        public static readonly Color Stripe = Farge("#E0E3E6");         // bakgrunnen i fanelinjen (1.78: mørkere, så den skiller seg fra den nye bakgrunnen)
        public static readonly Color Ramme = Farge("#9AA3A7");          // grå ramme rundt stegene og aktivitetsvinduet (1.39: #4A5458, lysere fra 1.41)
        public static readonly Color Kant = Farge("#E1E4E6");           // tynne skillelinjer i tabeller og paneler
        public static readonly Color FeltKant = Farge("#7A8388");       // kant på knapper og felt
        public static readonly Color Fokus = Farge("#2B4953");          // mørk petrol: understrek på valgt fane, fokus
        public static readonly Color Tekst = Farge("#1B2A2C");          // brødtekst og overskrifter
        public static readonly Color Dempet = Farge("#647473");         // ledetekster og hjelpetekst
        public static readonly Color Deaktivert = Farge("#A7B0B3");
        // Inaktive knapper (fra 1.47): nøytral lys grå uten blåskjær, litt mørkere enn bakgrunnen og de grå stegfeltene, så de skiller seg ut
        public static readonly Color InaktivFlate = Farge("#E3E4E5");
        public static readonly Color InaktivKant = Farge("#C8CACB");
        public static readonly Color InaktivTekst = Farge("#8C9092");
        public static readonly Color Primaer = Farge("#507480");        // hovedknapp: petrol med hvit tekst (1.79: lysere enn NXT sin #2B4953, Tom syntes den var for mørk)
        public static readonly Color PrimaerOver = Farge("#3F616C");    // mørkere ved hover/trykk
        public static readonly Color Blaa = Farge("#2B6F8A");           // prøvekjøring i statusfeltet
        public static readonly Color BlaaOver = Farge("#FAE0CF");       // knapp under musen / aktiv: fersken
        public static readonly Color BlaaNede = Farge("#F5CDB4");
        public static readonly Color BlaaSvak = Farge("#EBF6F2");       // valgt rad: mintgrønn
        public static readonly Color Markering = Farge("#3E6262");      // streken til venstre for valgt rad og menypunkt
        public static readonly Color Suksess = Farge("#2E7D4F");
        public static readonly Color SuksessFlate = Farge("#E3F3EA");
        public static readonly Color Advarsel = Farge("#B45F06");
        public static readonly Color AdvarselFlate = Farge("#FCF2DC");
        public static readonly Color Feil = Farge("#C8323F");
        public static readonly Color PushIkke = Farge("#FF8A8A");       // «Ikke» på Push til GitHub-knappen (fra 1.100): lys rød, så den leses på petrol (1.101: lysere, var #FF5C5C)
        public static readonly Color FeilTekst = Farge("#A12036");
        public static readonly Color FeilFlate = Farge("#FDECEE");

        /// <summary>Hjørneradius i piksler, som i Business NXT: knapper 3, felt 2 og paneler 4 (1.36: var 6/4/6, Tom syntes det var for rundt).</summary>
        public const float RadiusKnapp = 3f, RadiusFelt = 2f, RadiusPanel = 4f;

        private static Color Farge(string hex) { return ColorTranslator.FromHtml(hex); }

        // ------------------------------------------------------------ skrift

        private const string Familie = "Inter";
        private const string FamilieHalvfet = "Inter SemiBold";
        private static PrivateFontCollection fonter;
        private static bool lastet;

        [DllImport("gdi32.dll", CharSet = CharSet.Unicode)]
        private static extern int AddFontResourceEx(string fil, uint flagg, IntPtr reservert);
        private const uint FR_PRIVATE = 0x10;

        /// <summary>Laster fontene i fonter\ (ved siden av exe-filen) for dette programmet: i GDI+ (PrivateFontCollection, til Font-objektene)
        /// og i GDI (AddFontResourceEx, så Windows-kontrollene og TextRenderer finner dem på navn). Feil ignoreres; da brukes Segoe UI.</summary>
        public static void LastFonter(string mappe)
        {
            if (lastet) return;
            lastet = true;
            try
            {
                if (!Directory.Exists(mappe)) return;
                fonter = new PrivateFontCollection();
                foreach (var fil in Directory.GetFiles(mappe, "*.ttf"))
                {
                    fonter.AddFontFile(fil);
                    try { AddFontResourceEx(fil, FR_PRIVATE, IntPtr.Zero); } catch (Exception) { }   // finnes ikke i mono
                }
            }
            catch (Exception) { fonter = null; }
        }

        /// <summary>Familien med akkurat dette navnet: installert på maskinen først, ellers fra fonter\. Null hvis den ikke finnes.</summary>
        private static FontFamily FinnFamilie(string navn)
        {
            if (!lastet) LastFonter(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "fonter"));
            try
            {
                var f = new FontFamily(navn);
                if (string.Equals(f.Name, navn, StringComparison.OrdinalIgnoreCase)) return f;
            }
            catch (ArgumentException) { }
            if (fonter != null)
                foreach (var f in fonter.Families)
                    if (string.Equals(f.Name, navn, StringComparison.OrdinalIgnoreCase)) return f;
            return null;
        }

        /// <summary>Inter i gitt størrelse (punkter) og stil, eller Segoe UI hvis Inter ikke finnes.</summary>
        public static Font Skrift(float storrelse, FontStyle stil = FontStyle.Regular)
        {
            var f = FinnFamilie(Familie);
            if (f != null && f.IsStyleAvailable(stil)) return new Font(f, storrelse, stil);
            return new Font("Segoe UI", storrelse, stil);
        }

        /// <summary>Inter SemiBold (overskrifter, knapper som skal fremheves), eller Segoe UI Semibold.</summary>
        public static Font Halvfet(float storrelse, FontStyle stil = FontStyle.Regular)
        {
            var f = FinnFamilie(FamilieHalvfet);
            if (f != null && f.IsStyleAvailable(stil)) return new Font(f, storrelse, stil);
            // Mono/fontconfig kjenner SemiBold bare som en stil i familien Inter: bruk fet der
            if (FinnFamilie(Familie) != null) return Skrift(storrelse, stil | FontStyle.Bold);
            return new Font("Segoe UI Semibold", storrelse, stil);
        }

        // ------------------------------------------------------------ tegning

        public static GraphicsPath Avrundet(RectangleF r, float radius)
        {
            float d = Math.Max(2f, Math.Min(radius * 2, Math.Min(r.Width, r.Height)));
            var p = new GraphicsPath();
            p.AddArc(r.X, r.Y, d, d, 180, 90);
            p.AddArc(r.Right - d, r.Y, d, d, 270, 90);
            p.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
            p.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
            p.CloseFigure();
            return p;
        }

        /// <summary>Fyller bak en kontroll med fargen til nærmeste forelder som har farge, så runde hjørner ser gjennomsiktige ut.</summary>
        public static void TegnForelder(Control c, Graphics g)
        {
            Control f = c.Parent;
            while (f != null && f.BackColor == Color.Transparent) f = f.Parent;
            g.Clear(f == null ? Bakgrunn : f.BackColor);
        }

        /// <summary>Tabell i NXT-stil: hvit, tynne grå linjer, halvfet overskrift, mintgrønt for valgt rad.</summary>
        public static void StilTabell(DataGridView grid)
        {
            grid.BackgroundColor = Flate;
            grid.BorderStyle = BorderStyle.None;
            grid.GridColor = Kant;
            grid.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            grid.EnableHeadersVisualStyles = false;
            grid.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
            grid.ColumnHeadersDefaultCellStyle.BackColor = Flate;
            grid.ColumnHeadersDefaultCellStyle.ForeColor = Tekst;
            grid.ColumnHeadersDefaultCellStyle.SelectionBackColor = Flate;
            grid.ColumnHeadersDefaultCellStyle.SelectionForeColor = Tekst;
            grid.ColumnHeadersDefaultCellStyle.Font = Halvfet(9f);
            grid.ColumnHeadersDefaultCellStyle.Padding = new Padding(4, 6, 4, 6);
            grid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            grid.DefaultCellStyle.BackColor = Flate;
            grid.DefaultCellStyle.ForeColor = Tekst;
            grid.DefaultCellStyle.SelectionBackColor = BlaaSvak;
            grid.DefaultCellStyle.SelectionForeColor = Tekst;
            grid.DefaultCellStyle.Font = Skrift(9f);
            grid.DefaultCellStyle.Padding = new Padding(4, 2, 4, 2);
            grid.RowTemplate.Height = 28;
            grid.RowHeadersDefaultCellStyle.BackColor = Flate;
            grid.RowHeadersDefaultCellStyle.SelectionBackColor = BlaaSvak;
        }
    }

    public enum KnappStil { Vanlig, Hoved, Steg, StegAv, Fare }

    /// <summary>Knapp i Visma NXT-stil: hvit med grå kant (Vanlig/Steg), mørk petrol (Hoved) eller rød kant (Fare). Ferskenfarget når musen er over eller knappen trykkes.</summary>
    public class NxtKnapp : Button
    {
        private bool over, nede;
        private KnappStil stil;

        public NxtKnapp(KnappStil stil)
        {
            this.stil = stil;
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw | ControlStyles.SupportsTransparentBackColor, true);
            FlatStyle = FlatStyle.Flat;
            FlatAppearance.BorderSize = 0;
            Font = Tema.Skrift(9.5f);
            Cursor = Cursors.Hand;
        }

        public KnappStil Stil { get { return stil; } set { stil = value; Invalidate(); } }

        private string forstavelse;
        private Color forstavelseFarge = Color.Empty;

        /// <summary>Ord foran teksten med egen farge, f.eks. «Ikke» på Push til GitHub (fra 1.100). Ordet tar alltid plass, så knappen ikke endrer bredde.</summary>
        public string Forstavelse { get { return forstavelse; } set { forstavelse = value; Invalidate(); } }
        /// <summary>Fargen på forstavelsen. Color.Empty = samme farge som knappen, så ordet ikke synes.</summary>
        public Color ForstavelseFarge { get { return forstavelseFarge; } set { forstavelseFarge = value; Invalidate(); } }

        private Font fetSkrift;
        /// <summary>Forstavelsen skrives med fet skrift (fra 1.101), samme størrelse som resten.</summary>
        private Font FetSkrift
        {
            get
            {
                if (fetSkrift == null || fetSkrift.Size != Font.Size) { if (fetSkrift != null) fetSkrift.Dispose(); fetSkrift = new Font(Font, FontStyle.Bold); }
                return fetSkrift;
            }
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing && fetSkrift != null) { fetSkrift.Dispose(); fetSkrift = null; }
            base.Dispose(disposing);
        }

        private static int Bredde(IDeviceContext g, string s, Font f)
        {
            var np = TextFormatFlags.NoPadding | TextFormatFlags.SingleLine;
            return g == null ? TextRenderer.MeasureText(s, f, Size.Empty, np).Width : TextRenderer.MeasureText(g, s, f, Size.Empty, np).Width;
        }

        /// <summary>Bredden på forstavelse (fet), mellomrom og tekst uten marg.</summary>
        private void MaalTekst(IDeviceContext g, out int bForan, out int bMellom, out int bResten)
        {
            bForan = Bredde(g, forstavelse, FetSkrift);
            bMellom = Bredde(g, "a a", Font) - Bredde(g, "aa", Font);
            bResten = Bredde(g, Text, Font);
        }

        protected override void OnMouseEnter(EventArgs e) { over = true; Invalidate(); base.OnMouseEnter(e); }
        protected override void OnMouseLeave(EventArgs e) { over = false; nede = false; Invalidate(); base.OnMouseLeave(e); }
        protected override void OnMouseDown(MouseEventArgs e) { nede = true; Invalidate(); base.OnMouseDown(e); }
        protected override void OnMouseUp(MouseEventArgs e) { nede = false; Invalidate(); base.OnMouseUp(e); }
        protected override void OnEnabledChanged(EventArgs e) { Invalidate(); base.OnEnabledChanged(e); }
        protected override void OnGotFocus(EventArgs e) { Invalidate(); base.OnGotFocus(e); }
        protected override void OnLostFocus(EventArgs e) { Invalidate(); base.OnLostFocus(e); }

        public override Size GetPreferredSize(Size proposedSize)
        {
            var s = TextRenderer.MeasureText(Text, Font);
            if (!string.IsNullOrEmpty(forstavelse))
            {
                int bForan, bMellom, bResten;
                MaalTekst(null, out bForan, out bMellom, out bResten);
                return new Size(bForan + bMellom + bResten + 40, Math.Max(30, s.Height + 12));
            }
            return new Size(s.Width + 32, Math.Max(30, s.Height + 12));
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics;
            Tema.TegnForelder(this, g);
            g.SmoothingMode = SmoothingMode.AntiAlias;
            var r = new RectangleF(0.5f, 0.5f, Width - 2f, Height - 3f);
            Color flate, kant, tekst;
            switch (stil)
            {
                case KnappStil.Hoved:
                    flate = nede || over ? Tema.PrimaerOver : Tema.Primaer; kant = flate; tekst = Color.White; break;
                case KnappStil.Fare:
                    flate = nede ? Tema.FeilFlate : (over ? Tema.FeilFlate : Tema.Flate); kant = Tema.Feil; tekst = Tema.FeilTekst; break;
                case KnappStil.StegAv:
                    flate = Tema.InaktivFlate; kant = Tema.InaktivKant; tekst = Tema.InaktivTekst; break;
                default:   // Vanlig og Steg
                    flate = nede ? Tema.BlaaNede : (over ? Tema.BlaaOver : Tema.Flate); kant = Tema.FeltKant; tekst = Tema.Tekst; break;
            }
            if (!Enabled) { flate = Tema.InaktivFlate; kant = Tema.InaktivKant; tekst = Tema.InaktivTekst; }

            using (var sti = Tema.Avrundet(r, Tema.RadiusKnapp))
            {
                using (var b = new SolidBrush(flate)) g.FillPath(b, sti);
                using (var p = new Pen(kant, 1f)) g.DrawPath(p, sti);
            }
            if (Focused && ShowFocusCues && Enabled)
                using (var sti = Tema.Avrundet(new RectangleF(r.X + 1.5f, r.Y + 1.5f, r.Width - 3f, r.Height - 3f), Math.Max(1f, Tema.RadiusKnapp - 1.5f)))
                using (var p = new Pen(Tema.Fokus, 2f)) g.DrawPath(p, sti);

            var tr = Rectangle.Round(r);
            tr = new Rectangle(tr.X + Padding.Left, tr.Y, tr.Width - Padding.Left - Padding.Right, tr.Height);
            var flagg = TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.SingleLine;
            flagg |= (TextAlign == ContentAlignment.MiddleLeft || TextAlign == ContentAlignment.TopLeft || TextAlign == ContentAlignment.BottomLeft) ? TextFormatFlags.Left : TextFormatFlags.HorizontalCenter;
            if (string.IsNullOrEmpty(forstavelse))
            {
                TextRenderer.DrawText(g, Text, Font, tr, tekst, flagg);
                return;
            }
            // Forstavelse i egen farge, så resten av teksten; begge midtstilt som én tekst
            int bForan, bMellom, bResten;
            MaalTekst(g, out bForan, out bMellom, out bResten);
            int x = tr.X + Math.Max(0, (tr.Width - (bForan + bMellom + bResten)) / 2);
            var fFarge = forstavelseFarge.IsEmpty ? flate : forstavelseFarge;
            var vs = TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine | TextFormatFlags.Left | TextFormatFlags.NoPadding;
            TextRenderer.DrawText(g, forstavelse, FetSkrift, new Rectangle(x, tr.Y, bForan + 2, tr.Height), fFarge, vs);
            TextRenderer.DrawText(g, Text, Font, new Rectangle(x + bForan + bMellom, tr.Y, Math.Max(0, tr.Right - (x + bForan + bMellom)), tr.Height), tekst, vs | TextFormatFlags.EndEllipsis);
        }
    }

    /// <summary>Panel (kort) i NXT-stil: hvitt uten kant, med runde hjørner, på den lyse bakgrunnen, med valgfri tittel øverst til venstre.
    /// Panelets BackColor er hvit, så barn med gjennomsiktig bakgrunn får hvit bakgrunn.</summary>
    public class NxtPanel : Panel
    {
        public string Tittel { get; set; }
        /// <summary>Hjelpetekst i vanlig skrift og dempet farge rett etter tittelen, på samme linje (fra 1.39).</summary>
        public string Undertittel { get; set; }

        public NxtPanel()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw | ControlStyles.UserPaint, true);
            BackColor = Tema.Flate;
        }

        protected override void OnPaintBackground(PaintEventArgs e)
        {
            var g = e.Graphics;
            Tema.TegnForelder(this, g);
            g.SmoothingMode = SmoothingMode.AntiAlias;
            var r = new RectangleF(0, 0, Width - 1f, Height - 1f);
            using (var sti = Tema.Avrundet(r, Tema.RadiusPanel))
            {
                using (var b = new SolidBrush(Tema.Flate)) g.FillPath(b, sti);
            }
            if (!string.IsNullOrEmpty(Tittel))
                using (var f = Tema.Halvfet(11.5f))
                {
                    TextRenderer.DrawText(g, Tittel, f, new Point(16, 10), Tema.Tekst);
                    if (!string.IsNullOrEmpty(Undertittel))
                    {
                        var st = TextRenderer.MeasureText(g, Tittel, f, Size.Empty, TextFormatFlags.NoPadding);
                        var fu = Font;
                        // Samme grunnlinje som tittelen: senk den mindre teksten med forskjellen i høyde
                        int y = 10 + (st.Height - TextRenderer.MeasureText(g, Undertittel, fu, Size.Empty, TextFormatFlags.NoPadding).Height) - 1;
                        var ru = new Rectangle(16 + st.Width + 14, y, Math.Max(0, Width - (16 + st.Width + 14) - 12), st.Height);
                        TextRenderer.DrawText(g, Undertittel, fu, ru, Tema.Dempet, TextFormatFlags.Left | TextFormatFlags.Top | TextFormatFlags.EndEllipsis | TextFormatFlags.SingleLine | TextFormatFlags.NoPadding);
                    }
                }
        }
    }

    /// <summary>Innskrivingsfelt i NXT-stil: hvitt med grå kant og små runde hjørner, blå kant når feltet har fokus.</summary>
    public class NxtFelt : Panel
    {
        private readonly Control felt;

        public NxtFelt(Control felt)
        {
            this.felt = felt;
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw | ControlStyles.UserPaint, true);
            Padding = new Padding(8, 6, 6, 4);
            felt.BackColor = Tema.Flate;
            felt.ForeColor = Tema.Tekst;
            felt.Dock = DockStyle.Fill;
            var tb = felt as TextBox;
            if (tb != null) tb.BorderStyle = BorderStyle.None;
            var nu = felt as NumericUpDown;
            if (nu != null) nu.BorderStyle = BorderStyle.None;
            Controls.Add(felt);
            // Ikke på nedtrekkslister: Focus() ved klikk lukker listen med en gang (fra 1.52)
            if (!(felt is ComboBox)) felt.Click += (s, e) => felt.Focus();
            felt.Enter += (s, e) => Invalidate();
            felt.Leave += (s, e) => Invalidate();
        }

        public Control Felt { get { return felt; } }

        protected override void OnPaintBackground(PaintEventArgs e)
        {
            var g = e.Graphics;
            Tema.TegnForelder(this, g);
            g.SmoothingMode = SmoothingMode.AntiAlias;
            bool fokus = felt.ContainsFocus;
            var r = new RectangleF(fokus ? 1f : 0.5f, fokus ? 1f : 0.5f, Width - (fokus ? 3f : 2f), Height - (fokus ? 3f : 2f));
            using (var sti = Tema.Avrundet(r, Tema.RadiusFelt))
            {
                using (var b = new SolidBrush(Tema.Flate)) g.FillPath(b, sti);
                using (var p = new Pen(fokus ? Tema.Fokus : Tema.FeltKant, fokus ? 2f : 1f)) g.DrawPath(p, sti);
            }
        }
    }

    /// <summary>Fanelinje i Business NXT-stil (fra 1.37): en lys grå, avrundet stripe med fanene ved siden av hverandre.
    /// Valgt fane er hvit med grå kant; de andre er tekst på stripen og blir ferskenfarget under musen.
    /// Hver fane har en side (Control) som vises når fanen velges; de andre sidene skjules.</summary>
    public class NxtFaner : Panel
    {
        private readonly List<string> titler = new List<string>();
        private readonly List<Control> sider = new List<Control>();
        private readonly List<Rectangle> felt = new List<Rectangle>();
        private int valgt = -1, over = -1;

        /// <summary>Kalles når en ny fane er valgt (etter at siden er vist).</summary>
        public event Action<int> Byttet;

        public NxtFaner()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw | ControlStyles.UserPaint, true);
            Height = 48;
            Padding = new Padding(12, 8, 12, 4);
            BackColor = Tema.Bakgrunn;
            Font = Tema.Skrift(9.5f);
            Cursor = Cursors.Hand;
        }

        public int Valgt { get { return valgt; } }
        public int Antall { get { return titler.Count; } }
        public string Tittel(int i) { return titler[i]; }

        public void LeggTil(string tittel, Control side)
        {
            titler.Add(tittel);
            sider.Add(side);
            side.Visible = false;
            Invalidate();
        }

        public void Velg(int i)
        {
            if (i < 0 || i >= sider.Count || i == valgt) return;
            valgt = i;
            for (int n = 0; n < sider.Count; n++) sider[n].Visible = n == i;
            sider[i].BringToFront();
            Invalidate();
            var h = Byttet;
            if (h != null) h(i);
        }

        /// <summary>Rektangelet til fane nummer i (klientkoordinater), brukt av skjermbildene i brukerveiledningen.</summary>
        public Rectangle Felt(int i) { Beregn(); return i >= 0 && i < felt.Count ? felt[i] : Rectangle.Empty; }

        private void Beregn()
        {
            felt.Clear();
            int x = Padding.Left + 4, h = Height - Padding.Top - Padding.Bottom - 8;
            foreach (var t in titler)
            {
                int b = TextRenderer.MeasureText(t, Font).Width + 40;
                felt.Add(new Rectangle(x, Padding.Top + 4, b, h));
                x += b + 2;
            }
        }

        protected override void OnMouseMove(MouseEventArgs e)
        {
            Beregn();
            int n = felt.FindIndex(r => r.Contains(e.Location));
            if (n != over) { over = n; Invalidate(); }
            base.OnMouseMove(e);
        }

        protected override void OnMouseLeave(EventArgs e) { over = -1; Invalidate(); base.OnMouseLeave(e); }

        protected override void OnMouseClick(MouseEventArgs e)
        {
            Beregn();
            int n = felt.FindIndex(r => r.Contains(e.Location));
            if (n >= 0) Velg(n);
            base.OnMouseClick(e);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics;
            g.Clear(BackColor);
            Beregn();
            if (felt.Count == 0) return;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            var siste = felt[felt.Count - 1];
            var stripe = new RectangleF(Padding.Left, Padding.Top, siste.Right + 4 - Padding.Left, Height - Padding.Top - Padding.Bottom - 1);
            using (var sti = Tema.Avrundet(stripe, Tema.RadiusPanel))
            {
                using (var b = new SolidBrush(Tema.Stripe)) g.FillPath(b, sti);
                using (var p = new Pen(Tema.Kant, 1f)) g.DrawPath(p, sti);
            }
            for (int i = 0; i < felt.Count; i++)
            {
                var r = felt[i];
                if (i == valgt || i == over)
                    using (var sti = Tema.Avrundet(new RectangleF(r.X, r.Y, r.Width, r.Height), Tema.RadiusKnapp))
                    {
                        using (var b = new SolidBrush(i == valgt ? Tema.Flate : Tema.BlaaOver)) g.FillPath(b, sti);
                        if (i == valgt) using (var p = new Pen(Tema.FeltKant, 1f)) g.DrawPath(p, sti);
                    }
                using (var f = i == valgt ? Tema.Halvfet(9.5f) : Tema.Skrift(9.5f))
                    TextRenderer.DrawText(g, titler[i], f, r, Tema.Tekst, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine);
            }
        }
    }

    /// <summary>Avkrysningsboks i NXT-stil (fra 1.46): hvit rute med grå kant og en mørk hake når den er avkrysset.
    /// Tegnes selv, fordi Windows fyller ruten med blått når den er avkrysset.</summary>
    public class NxtAvkrysning : CheckBox
    {
        public const int Rute = 15;
        public const int Luft = 6;
        private bool over;

        public NxtAvkrysning()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw | ControlStyles.UserPaint, true);
        }

        protected override void OnMouseEnter(EventArgs e) { over = true; Invalidate(); base.OnMouseEnter(e); }
        protected override void OnMouseLeave(EventArgs e) { over = false; Invalidate(); base.OnMouseLeave(e); }
        protected override void OnCheckedChanged(EventArgs e) { Invalidate(); base.OnCheckedChanged(e); }
        protected override void OnEnabledChanged(EventArgs e) { Invalidate(); base.OnEnabledChanged(e); }

        private TextFormatFlags Flagg
        {
            get
            {
                var f = TextFormatFlags.Left | TextFormatFlags.NoPrefix;
                f |= MaximumSize.Width > 0 ? TextFormatFlags.WordBreak : TextFormatFlags.SingleLine | TextFormatFlags.EndEllipsis;
                return f;
            }
        }

        public override Size GetPreferredSize(Size proposedSize)
        {
            int tekstBredde = MaximumSize.Width > 0 ? MaximumSize.Width - Rute - Luft - Padding.Horizontal : int.MaxValue;
            var t = TextRenderer.MeasureText(Text ?? "", Font, new Size(tekstBredde, int.MaxValue), Flagg);
            return new Size(Rute + Luft + t.Width + Padding.Horizontal + 2, Math.Max(Rute + 2, t.Height) + Padding.Vertical);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics;
            using (var b = new SolidBrush(BackColor)) g.FillRectangle(b, ClientRectangle);
            int y = (Height - Rute) / 2;
            int x = Padding.Left;
            var rute = new Rectangle(x, y, Rute - 1, Rute - 1);
            g.SmoothingMode = SmoothingMode.AntiAlias;
            using (var sti = Tema.Avrundet(new RectangleF(rute.X + 0.5f, rute.Y + 0.5f, rute.Width, rute.Height), Tema.RadiusFelt))
            {
                using (var b = new SolidBrush(Enabled ? Tema.Flate : Tema.Bakgrunn)) g.FillPath(b, sti);
                using (var p = new Pen(!Enabled ? Tema.Deaktivert : (over || Focused) ? Tema.Fokus : Tema.FeltKant, 1f)) g.DrawPath(p, sti);
            }
            if (Checked)
            {
                using (var p = new Pen(Enabled ? Tema.Tekst : Tema.Deaktivert, 2f))
                {
                    p.StartCap = LineCap.Round; p.EndCap = LineCap.Round; p.LineJoin = LineJoin.Round;
                    g.DrawLines(p, new[] {
                        new PointF(rute.X + 3.5f, rute.Y + 7.5f),
                        new PointF(rute.X + 6.2f, rute.Y + 10.2f),
                        new PointF(rute.X + 11.5f, rute.Y + 4.2f) });
                }
            }
            g.SmoothingMode = SmoothingMode.Default;
            int tx = x + Rute + Luft;
            var tr = new Rectangle(tx, Padding.Top, Math.Max(0, Width - tx - Padding.Right), Math.Max(0, Height - Padding.Vertical));
            TextRenderer.DrawText(g, Text ?? "", Font, tr, Enabled ? ForeColor : Tema.Deaktivert, Flagg | TextFormatFlags.VerticalCenter);
        }
    }
}
