using System;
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
        // Farger målt i Business NXT (skjermbilder, 29.10.2026)
        public static readonly Color Navigasjon = Farge("#F2F3F5");     // topplinjen har samme farge som bakgrunnen
        public static readonly Color NavTekst = Farge("#1B2A2C");
        public static readonly Color NavDempet = Farge("#4A5A5E");
        public static readonly Color Bakgrunn = Farge("#F2F3F5");       // sidebakgrunn
        public static readonly Color Flate = Color.White;                // paneler, tabeller, felt
        public static readonly Color FlateSvak = Farge("#F7F8F9");      // faner som ikke er valgt, rader i filterlinje
        public static readonly Color Kant = Farge("#E1E4E6");           // tynne skillelinjer i tabeller og paneler
        public static readonly Color FeltKant = Farge("#7A8388");       // kant på knapper og felt
        public static readonly Color Fokus = Farge("#2B4953");          // mørk petrol: understrek på valgt fane, fokus
        public static readonly Color Tekst = Farge("#1B2A2C");          // brødtekst og overskrifter
        public static readonly Color Dempet = Farge("#647473");         // ledetekster og hjelpetekst
        public static readonly Color Deaktivert = Farge("#A7B0B3");
        public static readonly Color Primaer = Farge("#2B4953");        // hovedknapp: mørk petrol med hvit tekst
        public static readonly Color PrimaerOver = Farge("#1F3740");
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
                    flate = Tema.FlateSvak; kant = Tema.Kant; tekst = Tema.Deaktivert; break;
                default:   // Vanlig og Steg
                    flate = nede ? Tema.BlaaNede : (over ? Tema.BlaaOver : Tema.Flate); kant = Tema.FeltKant; tekst = Tema.Tekst; break;
            }
            if (!Enabled) { flate = Tema.Bakgrunn; kant = Tema.Kant; tekst = Tema.Deaktivert; }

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
            TextRenderer.DrawText(g, Text, Font, tr, tekst, flagg);
        }
    }

    /// <summary>Panel (kort) i NXT-stil: hvitt uten kant, med runde hjørner, på den lyse bakgrunnen, med valgfri tittel øverst til venstre.
    /// Panelets BackColor er hvit, så barn med gjennomsiktig bakgrunn får hvit bakgrunn.</summary>
    public class NxtPanel : Panel
    {
        public string Tittel { get; set; }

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
                    TextRenderer.DrawText(g, Tittel, f, new Point(16, 10), Tema.Tekst);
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
            felt.Click += (s, e) => felt.Focus();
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
}
