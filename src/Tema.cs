using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace Konverteringsfabrikken
{
    /// <summary>Retro-designet som matcher TV-en i aktivitetsvinduet: lyslilla skap med avrundede hjørner og lilla kant,
    /// knapper som ligner TV-knappene, og innskrivingsfelt som små mørke skjermer.</summary>
    public static class Tema
    {
        public static readonly Color Lilla = Color.FromArgb(81, 18, 173);
        public static readonly Color LysLilla = Color.FromArgb(239, 234, 254);
        public static readonly Color Skap1 = Color.FromArgb(239, 234, 254);
        public static readonly Color Skap2 = Color.FromArgb(214, 204, 246);
        public static readonly Color SkapKant = Color.FromArgb(170, 150, 225);
        public static readonly Color Bakgrunn = Color.FromArgb(247, 244, 255);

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

        /// <summary>Tegner det som ligger bak en kontroll (nærmeste skap eller forelder med farge), så avrundede hjørner blir gjennomsiktige.</summary>
        public static void TegnForelder(Control c, Graphics g)
        {
            int dx = c.Left, dy = c.Top;
            Control f = c.Parent;
            while (f != null && !(f is RetroSkap) && f.BackColor == Color.Transparent && f.Parent != null)
            {
                dx += f.Left; dy += f.Top;
                f = f.Parent;
            }
            if (f == null) { g.Clear(Bakgrunn); return; }
            var skap = f as RetroSkap;
            if (skap != null)
            {
                var tilstand = g.Save();
                g.TranslateTransform(-dx, -dy);
                skap.TegnSkap(g);
                g.Restore(tilstand);
            }
            else g.Clear(f.BackColor == Color.Transparent ? Bakgrunn : f.BackColor);
        }
    }

    public enum KnappStil { Vanlig, Hoved, Steg, StegAv, Fare }

    /// <summary>Knapp i TV-stil: avrundet, hvit-til-lilla som TV-knappene, eller fylt lilla for hovedknapper.</summary>
    public class RetroKnapp : Button
    {
        private bool over, nede;
        private KnappStil stil;

        public RetroKnapp(KnappStil stil)
        {
            this.stil = stil;
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw | ControlStyles.SupportsTransparentBackColor, true);
            FlatStyle = FlatStyle.Flat;
            FlatAppearance.BorderSize = 0;
            Font = new Font("Segoe UI Semibold", 9f);
            Cursor = Cursors.Hand;
        }

        public KnappStil Stil { get { return stil; } set { stil = value; Invalidate(); } }

        protected override void OnMouseEnter(EventArgs e) { over = true; Invalidate(); base.OnMouseEnter(e); }
        protected override void OnMouseLeave(EventArgs e) { over = false; nede = false; Invalidate(); base.OnMouseLeave(e); }
        protected override void OnMouseDown(MouseEventArgs e) { nede = true; Invalidate(); base.OnMouseDown(e); }
        protected override void OnMouseUp(MouseEventArgs e) { nede = false; Invalidate(); base.OnMouseUp(e); }
        protected override void OnEnabledChanged(EventArgs e) { Invalidate(); base.OnEnabledChanged(e); }

        public override Size GetPreferredSize(Size proposedSize)
        {
            var s = TextRenderer.MeasureText(Text, Font);
            return new Size(s.Width + 26, Math.Max(27, s.Height + 10));
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics;
            Tema.TegnForelder(this, g);
            g.SmoothingMode = SmoothingMode.AntiAlias;
            var r = new RectangleF(1, 1, Width - 3, Height - 4);
            Color f1, f2, kant, tekst;
            switch (stil)
            {
                case KnappStil.Hoved:
                    f1 = Color.FromArgb(124, 64, 214); f2 = Tema.Lilla; kant = Color.FromArgb(60, 10, 130); tekst = Color.White; break;
                case KnappStil.Fare:
                    f1 = Color.White; f2 = Color.FromArgb(250, 220, 220); kant = Color.FromArgb(200, 90, 90); tekst = Color.FromArgb(170, 0, 0); break;
                case KnappStil.Steg:
                    f1 = Color.White; f2 = Tema.Skap2; kant = Tema.SkapKant; tekst = Color.Black; break;
                case KnappStil.StegAv:
                    f1 = Color.FromArgb(246, 246, 246); f2 = Color.FromArgb(225, 225, 225); kant = Color.FromArgb(200, 200, 200); tekst = Color.Gray; break;
                default:
                    f1 = Color.White; f2 = Tema.Skap2; kant = Tema.SkapKant; tekst = Tema.Lilla; break;
            }
            if (!Enabled) { f1 = Color.FromArgb(245, 243, 250); f2 = Color.FromArgb(228, 224, 238); kant = Color.FromArgb(205, 200, 220); tekst = Color.FromArgb(160, 155, 175); }
            else if (nede) { var t = f1; f1 = f2; f2 = t; }
            else if (over) { f1 = Lys(f1, 12); f2 = Lys(f2, 12); }

            // skygge, som under TV-knappene
            using (var sti = Tema.Avrundet(new RectangleF(r.X + 1, r.Y + 2, r.Width, r.Height), 9))
            using (var b = new SolidBrush(Color.FromArgb(Enabled ? 45 : 15, 40, 0, 90))) g.FillPath(b, sti);
            using (var sti = Tema.Avrundet(r, 9))
            {
                using (var b = new LinearGradientBrush(new RectangleF(r.X, r.Y - 1, r.Width, r.Height + 2), f1, f2, LinearGradientMode.Vertical)) g.FillPath(b, sti);
                using (var p = new Pen(kant, 1.4f)) g.DrawPath(p, sti);
            }
            var tr = Rectangle.Round(r);
            tr = new Rectangle(tr.X + Padding.Left, tr.Y, tr.Width - Padding.Left - Padding.Right, tr.Height);
            var flagg = TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.SingleLine;
            flagg |= (TextAlign == ContentAlignment.MiddleLeft || TextAlign == ContentAlignment.TopLeft || TextAlign == ContentAlignment.BottomLeft) ? TextFormatFlags.Left : TextFormatFlags.HorizontalCenter;
            TextRenderer.DrawText(g, Text, Font, tr, tekst, flagg);
        }

        private static Color Lys(Color c, int d)
        {
            return Color.FromArgb(Math.Min(255, c.R + d), Math.Min(255, c.G + d), Math.Min(255, c.B + d));
        }
    }

    /// <summary>Ramme i samme stil som TV-skapet: lyslilla med avrundede hjørner, svake årringer og lilla kant. Valgfri tittel øverst.</summary>
    public class RetroSkap : Panel
    {
        public string Tittel { get; set; }
        public bool Aarringer { get; set; }
        /// <summary>Ensfarget lyslilla i stedet for overgang, for skap med rullbart innhold.</summary>
        public bool Ensfarget { get; set; }

        public RetroSkap()
        {
            Aarringer = true;
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw | ControlStyles.UserPaint, true);
            BackColor = Tema.Skap1;
        }

        protected override void OnPaintBackground(PaintEventArgs e) { TegnSkap(e.Graphics); }

        public void TegnSkap(Graphics g)
        {
            using (var b = new SolidBrush(Parent != null ? (Parent.BackColor == Color.Transparent ? Tema.Bakgrunn : Parent.BackColor) : Tema.Bakgrunn))
                g.FillRectangle(b, 0, 0, Width, Height);
            var tilstand = g.Save();
            g.SmoothingMode = SmoothingMode.AntiAlias;
            var r = new RectangleF(1, 1, Width - 3, Height - 3);
            using (var sti = Tema.Avrundet(r, 16))
            {
                using (var b = new LinearGradientBrush(new RectangleF(0, 0, Math.Max(1, Width), Math.Max(1, Height)), Tema.Skap1, Ensfarget ? Tema.Skap1 : Tema.Skap2, LinearGradientMode.Vertical))
                    g.FillPath(b, sti);
                if (Aarringer && !Ensfarget)
                {
                    var klipp = g.Clip;
                    g.SetClip(sti, CombineMode.Intersect);
                    using (var aare = new Pen(Color.FromArgb(18, Tema.Lilla), 1.2f))
                        for (int y = 6; y < Height; y += 9)
                            g.DrawBezier(aare, 0, y, Width / 3f, y + 5, 2 * Width / 3f, y - 5, Width, y + 2);
                    g.Clip = klipp;
                }
                using (var p = new Pen(Tema.SkapKant, 2f)) g.DrawPath(p, sti);
            }
            if (!string.IsNullOrEmpty(Tittel))
                using (var f = new Font("Segoe UI", 8.5f, FontStyle.Bold))
                    TextRenderer.DrawText(g, Tittel.ToUpperInvariant(), f, new Point(14, 6), Tema.Lilla);
            g.Restore(tilstand);
        }
    }

    /// <summary>Innskrivingsfelt som en liten mørk TV-skjerm: avrundet svart ramme rundt et felt med lys tekst.</summary>
    public class RetroFelt : Panel
    {
        private readonly Control felt;

        public RetroFelt(Control felt)
        {
            this.felt = felt;
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw | ControlStyles.UserPaint, true);
            Padding = new Padding(9, 5, 7, 3);
            felt.BackColor = TvSkjerm.SkjermFarge;
            felt.ForeColor = TvSkjerm.SkjermTekst;
            felt.Dock = DockStyle.Fill;
            var tb = felt as TextBox;
            if (tb != null) tb.BorderStyle = BorderStyle.None;
            var nu = felt as NumericUpDown;
            if (nu != null) nu.BorderStyle = BorderStyle.None;
            Controls.Add(felt);
            felt.Click += (s, e) => felt.Focus();
        }

        public Control Felt { get { return felt; } }

        protected override void OnPaintBackground(PaintEventArgs e)
        {
            var g = e.Graphics;
            Tema.TegnForelder(this, g);
            g.SmoothingMode = SmoothingMode.AntiAlias;
            var r = new RectangleF(1, 1, Width - 3, Height - 3);
            using (var sti = Tema.Avrundet(r, 7))
            {
                using (var b = new LinearGradientBrush(new RectangleF(0, 0, Math.Max(1, Width), Math.Max(1, Height)), Color.FromArgb(70, 70, 70), Color.FromArgb(20, 20, 20), LinearGradientMode.ForwardDiagonal))
                    g.FillPath(b, sti);
            }
            var indre = new RectangleF(4, 3, Width - 9, Height - 7);
            using (var sti = Tema.Avrundet(indre, 5))
            using (var b = new SolidBrush(TvSkjerm.SkjermFarge)) g.FillPath(b, sti);
        }
    }
}
