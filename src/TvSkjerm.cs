using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace Konverteringsfabrikken
{
    /// <summary>Aktivitetsvinduet tegnet som et TV-apparat fra 1960-tallet: skap i samme lyslilla farge som linjen over,
    /// avrundet svart-hvitt-skjerm, kanal- og volumknapp, høyttalergitter og små bein. Loggen (en TextBox) ligger inne i skjermen.
    /// Bildet blafrer, og omtrent hvert 30. sekund blafrer det inn et «Teknisk feil»-bilde i noen sekunder.
    /// Blafring og Teknisk feil er av når programmet starter. Klikk på DON'T TURN-knappen for å slå dem på og av.
    /// Mens bildet blafrer, spilles lyd\tv_lyd.wav (brum, sus og knitring) om og om igjen. Mangler filen, eller kan den ikke spilles, er det bare stille.</summary>
    public class TvSkjerm : Control
    {
        // Hvit skjerm med sort tekst. Blafringen gjør skjermen mørkere i rykk.
        public static readonly Color SkjermFarge = Color.White;
        public static readonly Color SkjermTekst = Color.Black;

        // Skapet har samme farge som den lilla linjen i hovedvinduet (LysLilla)
        private static readonly Color Skap1 = Color.FromArgb(239, 234, 254);
        private static readonly Color Skap2 = Color.FromArgb(214, 204, 246);
        private static readonly Color SkapKant = Color.FromArgb(170, 150, 225);
        private static readonly Color Lilla = Color.FromArgb(81, 18, 173);

        private const int Bein = 16, Panel = 100, Kant = 22;
        private static readonly TimeSpan FeilHvert = TimeSpan.FromSeconds(30);
        private static readonly TimeSpan FeilVarer = TimeSpan.FromSeconds(2.5);

        private readonly Control innhold;
        private readonly TekniskFeil feilbilde = new TekniskFeil { Visible = false };
        private readonly Timer blafreTimer = new Timer { Interval = 70 };
        private readonly Random tilfeldig = new Random();
        private Color skjermNaa = SkjermFarge;
        private int blaff, forrigeLys = int.MinValue;
        private bool blafrer = false;   // av ved oppstart, slås på med DON'T TURN-knappen
        private DateTime nesteFeil = DateTime.Now + FeilHvert, feilSlutt;
        private System.Media.SoundPlayer lyd;

        /// <summary>Teksten under knappen som slår blafring og lyd av og på. Den samme på alle språk (Toms ønske, versjon 1.26).</summary>
        public const string KnappTekst = "DON'T TURN";

        /// <summary>Lydfilen som spilles mens bildet blafrer.</summary>
        public static string LydFil { get { return System.IO.Path.Combine(Program.Rot ?? AppDomain.CurrentDomain.BaseDirectory, "lyd", "tv_lyd.wav"); } }

        public TvSkjerm(Control innhold)
        {
            this.innhold = innhold;
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw | ControlStyles.UserPaint, true);
            Controls.Add(feilbilde);
            Controls.Add(innhold);
            innhold.BackColor = SkjermFarge;
            innhold.ForeColor = SkjermTekst;
            feilbilde.Click += (s, e) => VisFeil(false);
            blafreTimer.Tick += Blafre;
            blafreTimer.Start();
        }

        /// <summary>Om bildet blafrer og viser Teknisk feil innimellom. Slås av og på med klikk på DON'T TURN-knappen.</summary>
        public bool Blafrer
        {
            get { return blafrer; }
            set
            {
                blafrer = value;
                Lyd(value);
                if (!value)
                {
                    VisFeil(false);
                    skjermNaa = SkjermFarge; innhold.BackColor = SkjermFarge; blaff = 0; forrigeLys = int.MinValue;
                }
                else nesteFeil = DateTime.Now + FeilHvert;
                Invalidate();
            }
        }

        /// <summary>Starter lyden i sløyfe eller stopper den. Feil ved avspilling (ingen lydenhet, manglende fil) ignoreres.</summary>
        private void Lyd(bool spill)
        {
            try
            {
                if (spill)
                {
                    if (!System.IO.File.Exists(LydFil)) return;
                    if (lyd == null) { lyd = new System.Media.SoundPlayer(LydFil); lyd.Load(); }
                    lyd.PlayLooping();
                }
                else if (lyd != null) lyd.Stop();
            }
            catch (Exception) { }
        }

        private static Color Lysere(Color c, int d)
        {
            return Color.FromArgb(Math.Max(0, Math.Min(255, c.R + d)), Math.Max(0, Math.Min(255, c.G + d)), Math.Max(0, Math.Min(255, c.B + d)));
        }

        private void VisFeil(bool vis)
        {
            if (feilbilde.Visible == vis) return;
            if (vis)
            {
                feilbilde.Bounds = innhold.Bounds;
                feilbilde.BringToFront();
                feilSlutt = DateTime.Now + FeilVarer;
            }
            else nesteFeil = DateTime.Now + FeilHvert;
            feilbilde.Visible = vis;
        }

        /// <summary>Den hvite skjermen blir mørkere i rykk hele tiden, og ofte kommer et kraftig mørkt blaff. Teksten står stille og er sort.
        /// Hvert 30. sekund vises Teknisk feil i 2,5 sekunder.</summary>
        private void Blafre(object sender, EventArgs e)
        {
            if (!blafrer || !Visible) return;
            var naa = DateTime.Now;
            if (feilbilde.Visible)
            {
                if (naa >= feilSlutt) VisFeil(false);
                else { feilbilde.Invalidate(); return; }
            }
            else if (naa >= nesteFeil) { VisFeil(true); return; }

            int lys;   // negativ = mørkere
            if (blaff > 0) { blaff--; lys = -(40 + tilfeldig.Next(30)); }
            else if (tilfeldig.Next(25) == 0) { blaff = 1 + tilfeldig.Next(3); lys = -55; }
            else lys = -tilfeldig.Next(0, 16);
            if (lys == forrigeLys) return;
            forrigeLys = lys;
            skjermNaa = Lysere(SkjermFarge, lys);
            innhold.BackColor = skjermNaa;
            Invalidate(Skjerm);
        }

        protected override void OnMouseClick(MouseEventArgs e)
        {
            base.OnMouseClick(e);
            var k = KanalKnapp;
            int dx = e.X - k.X, dy = e.Y - k.Y;
            if (dx * dx + dy * dy <= 22 * 22) Blafrer = !Blafrer;
        }

        private Point KanalKnapp { get { return new Point(Skjerm.Right + 6 + (Panel - 6) / 2, Skap.Y + 56); } }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                blafreTimer.Stop(); blafreTimer.Dispose();
                if (lyd != null) { try { lyd.Stop(); } catch (Exception) { } lyd.Dispose(); lyd = null; }
            }
            base.Dispose(disposing);
        }

        private Rectangle Skap { get { return new Rectangle(0, 0, Math.Max(10, Width - 1), Math.Max(10, Height - 1 - Bein)); } }

        private Rectangle Skjerm
        {
            get
            {
                var s = Skap;
                return new Rectangle(s.X + Kant, s.Y + Kant, Math.Max(40, s.Width - Kant - Panel - 10), Math.Max(40, s.Height - Kant - 40));
            }
        }

        protected override void OnLayout(LayoutEventArgs e)
        {
            base.OnLayout(e);
            var r = Skjerm;
            r.Inflate(-18, -16);
            if (r.Width > 10 && r.Height > 10) { innhold.Bounds = r; feilbilde.Bounds = r; }
        }

        internal static GraphicsPath Avrundet(Rectangle r, int radius)
        {
            int d = Math.Max(2, Math.Min(radius * 2, Math.Min(r.Width, r.Height)));
            var p = new GraphicsPath();
            p.AddArc(r.X, r.Y, d, d, 180, 90);
            p.AddArc(r.Right - d, r.Y, d, d, 270, 90);
            p.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
            p.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
            p.CloseFigure();
            return p;
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.Clear(Parent != null ? Parent.BackColor : SystemColors.Control);
            var skap = Skap;

            // Bein
            using (var b = new SolidBrush(SkapKant))
            {
                foreach (int x in new[] { skap.X + 40, skap.Right - 60 })
                    g.FillPolygon(b, new[] { new Point(x, skap.Bottom - 2), new Point(x + 20, skap.Bottom - 2), new Point(x + 14, skap.Bottom + Bein), new Point(x + 6, skap.Bottom + Bein) });
            }

            // Skap i lyslilla med svake årringer
            using (var sti = Avrundet(skap, 20))
            {
                using (var b = new LinearGradientBrush(skap, Skap1, Skap2, LinearGradientMode.Vertical))
                    g.FillPath(b, sti);
                var klipp = g.Clip;
                g.SetClip(sti, CombineMode.Intersect);
                using (var aare = new Pen(Color.FromArgb(22, Lilla), 1.5f))
                {
                    for (int y = skap.Y + 6; y < skap.Bottom; y += 9)
                        g.DrawBezier(aare, skap.X, y, skap.X + skap.Width / 3, y + 6, skap.X + 2 * skap.Width / 3, y - 6, skap.Right, y + 2);
                }
                g.Clip = klipp;
                using (var kant = new Pen(SkapKant, 2f)) g.DrawPath(kant, sti);
            }

            // Skjermramme og bilderør
            var skjerm = Skjerm;
            var ramme = skjerm; ramme.Inflate(6, 6);
            using (var sti = Avrundet(ramme, 30))
            using (var b = new LinearGradientBrush(ramme, Color.FromArgb(70, 70, 70), Color.FromArgb(20, 20, 20), LinearGradientMode.ForwardDiagonal))
                g.FillPath(b, sti);
            using (var sti = Avrundet(skjerm, 26))
            {
                using (var b = new SolidBrush(skjermNaa)) g.FillPath(b, sti);
                var glans = new Rectangle(skjerm.X + 8, skjerm.Y + 4, skjerm.Width / 2, 12);
                using (var gl = new LinearGradientBrush(glans, Color.FromArgb(40, 255, 255, 255), Color.FromArgb(0, 255, 255, 255), LinearGradientMode.Vertical))
                using (var glSti = Avrundet(glans, 6))
                    g.FillPath(gl, glSti);
            }

            // Merkeskilt under skjermen
            using (var f = new Font("Segoe UI", 8f, FontStyle.Bold))
            using (var b = new SolidBrush(Lilla))
            {
                string merke = "E X S I T E C";
                var str = g.MeasureString(merke, f);
                g.DrawString(merke, f, b, skjerm.X + (skjerm.Width - str.Width) / 2, skjerm.Bottom + 12);
            }

            // Kontrollpanel: DON'T TURN-knappen og høyttalergitter (volumknappen ble fjernet i 1.27)
            int px = skjerm.Right + 6 + (Panel - 6) / 2;
            Knapp(g, px, skap.Y + 56, KnappTekst, blafrer ? 40 : -40);
            using (var gitter = new Pen(SkapKant, 2f))
            {
                for (int y = skap.Y + 110; y < skap.Bottom - 24; y += 7)
                    g.DrawLine(gitter, px - 28, y, px + 28, y);
            }
        }

        private static void Knapp(Graphics g, int cx, int cy, string tekst, int vinkel)
        {
            const int r = 20;
            var rekt = new Rectangle(cx - r, cy - r, 2 * r, 2 * r);
            using (var skygge = new SolidBrush(Color.FromArgb(50, 40, 0, 90))) g.FillEllipse(skygge, cx - r + 2, cy - r + 3, 2 * r, 2 * r);
            using (var b = new LinearGradientBrush(rekt, Color.White, Color.FromArgb(190, 180, 225), LinearGradientMode.ForwardDiagonal))
                g.FillEllipse(b, rekt);
            using (var kant = new Pen(SkapKant, 1.5f)) g.DrawEllipse(kant, rekt);
            double rad = (vinkel - 90) * Math.PI / 180;
            using (var viser = new Pen(Lilla, 3f) { StartCap = LineCap.Round, EndCap = LineCap.Round })
                g.DrawLine(viser, cx, cy, cx + (float)(Math.Cos(rad) * (r - 5)), cy + (float)(Math.Sin(rad) * (r - 5)));
            using (var f = new Font("Segoe UI", 6.5f, FontStyle.Bold))
            using (var b = new SolidBrush(Lilla))
            {
                var str = g.MeasureString(tekst, f);
                g.DrawString(tekst, f, b, cx - str.Width / 2, cy + r + 3);
            }
        }
    }

    /// <summary>«Teknisk feil»-bilde som på gamle TV-sendinger: gråtonestriper, sirkel, tekstfelt og snø som flimrer.
    /// Tegnes over loggen i noen sekunder. Klikk på bildet for å fjerne det med en gang.</summary>
    public class TekniskFeil : Control
    {
        private readonly Random tilfeldig = new Random();

        public TekniskFeil()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw | ControlStyles.UserPaint, true);
            Cursor = Cursors.Hand;
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics;
            int w = Width, h = Height;
            if (w < 20 || h < 20) return;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            int rull = tilfeldig.Next(-3, 4);   // bildet hopper litt opp og ned

            // Gråtonestriper over hele bildet
            int[] toner = { 235, 205, 175, 145, 115, 85, 55, 25 };
            float bredde = w / (float)toner.Length;
            for (int i = 0; i < toner.Length; i++)
                using (var b = new SolidBrush(Color.FromArgb(toner[i], toner[i], toner[i])))
                    g.FillRectangle(b, i * bredde, 0, bredde + 1, h);

            // Sirkel i midten
            int d = Math.Min(w, h) * 3 / 4;
            var sirkel = new Rectangle((w - d) / 2, (h - d) / 2 + rull, d, d);
            using (var b = new SolidBrush(Color.FromArgb(200, 60, 60, 60))) g.FillEllipse(b, sirkel);
            using (var p = new Pen(Color.White, 3f)) { g.DrawEllipse(p, sirkel); g.DrawLine(p, w / 2, sirkel.Top, w / 2, sirkel.Bottom); g.DrawLine(p, sirkel.Left, h / 2 + rull, sirkel.Right, h / 2 + rull); }

            // Tekstfelt
            using (var stor = new Font("Segoe UI", Math.Max(12f, Math.Min(30f, w / 16f)), FontStyle.Bold))
            using (var liten = new Font("Segoe UI", Math.Max(8f, Math.Min(13f, w / 40f))))
            {
                string t1 = Sprak.T("TEKNISK FEIL"), t2 = Sprak.T("Vi beklager. Sendingen fortsetter straks.");
                var s1 = g.MeasureString(t1, stor); var s2 = g.MeasureString(t2, liten);
                float fw = Math.Max(s1.Width, s2.Width) + 40, fh = s1.Height + s2.Height + 24;
                var felt = new RectangleF((w - fw) / 2, (h - fh) / 2 + rull, fw, fh);
                using (var b = new SolidBrush(Color.Black)) g.FillRectangle(b, felt);
                using (var p = new Pen(Color.White, 2f)) g.DrawRectangle(p, felt.X, felt.Y, felt.Width, felt.Height);
                using (var b = new SolidBrush(Color.White))
                {
                    g.DrawString(t1, stor, b, (w - s1.Width) / 2, felt.Y + 10);
                    g.DrawString(t2, liten, b, (w - s2.Width) / 2, felt.Y + 14 + s1.Height);
                }
            }

            // Snø og rullende striper
            g.SmoothingMode = SmoothingMode.None;
            int antall = w * h / 60;
            using (var hvit = new SolidBrush(Color.FromArgb(150, 255, 255, 255)))
            using (var svart = new SolidBrush(Color.FromArgb(150, 0, 0, 0)))
                for (int i = 0; i < antall; i++)
                    g.FillRectangle(i % 2 == 0 ? hvit : svart, tilfeldig.Next(w), tilfeldig.Next(h), 2, 1);
            int band = tilfeldig.Next(h);
            using (var b = new SolidBrush(Color.FromArgb(60, 255, 255, 255))) g.FillRectangle(b, 0, band, w, 6 + tilfeldig.Next(10));
        }
    }
}
