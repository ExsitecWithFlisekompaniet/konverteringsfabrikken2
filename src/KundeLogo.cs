using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace Konverteringsfabrikken
{
    /// <summary>Kundelogoen midt i topplinjen (fra 1.82). Ligger per prosjekt i <c>konfig\logo.png</c>, så nye prosjekter
    /// (også kopier) starter uten logo og viser rammen «Kundelogo her». Logoen hentes fra en adresse (nettstedet eller selve bildet)
    /// eller fra en bildefil. Logikken uten nett og grensesnitt testes.</summary>
    public static class KundeLogo
    {
        public const string FilNavn = "logo.png";

        public static string Fil { get { return Path.Combine(Path.GetDirectoryName(Program.KonfigFil), FilNavn); } }

        /// <summary>Leser logoen inn i minnet (filen låses ikke). Null når den mangler eller ikke kan leses.</summary>
        public static Image Les(string fil)
        {
            try
            {
                if (!File.Exists(fil)) return null;
                return TilBilde(File.ReadAllBytes(fil));
            }
            catch (Exception) { return null; }
        }

        /// <summary>Bildet i bytes, eller null når det ikke er et bilde som Windows kan vise (SVG, HTML, for lite).</summary>
        public static Image TilBilde(byte[] data)
        {
            if (data == null || data.Length < 8) return null;
            try
            {
                using (var ms = new MemoryStream(data))
                using (var b = Image.FromStream(ms))
                {
                    if (b.Width < 16 || b.Height < 16) return null;
                    return new Bitmap(b);
                }
            }
            catch (Exception) { return null; }
        }

        public static void Lagre(Image bilde, string fil)
        {
            Directory.CreateDirectory(Path.GetDirectoryName(fil));
            string tmp = fil + ".tmp";
            using (var b = new Bitmap(bilde)) b.Save(tmp, ImageFormat.Png);
            if (File.Exists(fil)) File.Delete(fil);
            File.Move(tmp, fil);
        }

        /// <summary>Gjør «www.firma.no» om til en full adresse. Null når teksten ikke er en adresse.</summary>
        public static Uri Adresse(string tekst)
        {
            tekst = (tekst ?? "").Trim();
            if (tekst.Length == 0) return null;
            if (!Regex.IsMatch(tekst, "^[a-zA-Z][a-zA-Z0-9+.-]*://")) tekst = "https://" + tekst;
            Uri u;
            if (!Uri.TryCreate(tekst, UriKind.Absolute, out u)) return null;
            if (u.Scheme != Uri.UriSchemeHttp && u.Scheme != Uri.UriSchemeHttps) return null;
            if (u.Host.IndexOf('.') < 0 && u.Host != "localhost") return null;
            return u;
        }

        /// <summary>Mulige logobilder i en nettside, best først: bilder med «logo» i taggen (vanlige bildeformater før SVG),
        /// så apple-touch-icon og til slutt favicon. Adressene gjøres absolutte; data:-adresser beholdes.</summary>
        public static List<string> Kandidater(string html, Uri side)
        {
            var forst = new List<string>();
            var svg = new List<string>();
            var ikoner = new List<string>();
            var favicon = new List<string>();
            html = html ?? "";
            foreach (Match m in Regex.Matches(html, @"<img\b[^>]*>", RegexOptions.IgnoreCase))
            {
                string tag = m.Value;
                if (tag.IndexOf("logo", StringComparison.OrdinalIgnoreCase) < 0) continue;
                string src = Attributt(tag, "src");
                if (string.IsNullOrEmpty(src) || src.StartsWith("data:image/gif", StringComparison.OrdinalIgnoreCase)) src = Attributt(tag, "data-src");
                string abs = Absolutt(src, side);
                if (abs == null) continue;
                if (ErSvg(abs)) svg.Add(abs); else forst.Add(abs);
            }
            foreach (Match m in Regex.Matches(html, @"<link\b[^>]*>", RegexOptions.IgnoreCase))
            {
                string rel = (Attributt(m.Value, "rel") ?? "").ToLowerInvariant();
                string abs = Absolutt(Attributt(m.Value, "href"), side);
                if (abs == null || ErSvg(abs)) continue;
                if (rel.Contains("apple-touch-icon")) ikoner.Add(abs);
                else if (rel.Split(' ').Contains("icon")) favicon.Add(abs);
            }
            var alle = new List<string>();
            foreach (var l in new[] { forst, ikoner, favicon, svg })
                foreach (var s in l) if (!alle.Contains(s)) alle.Add(s);
            return alle;
        }

        public static bool ErSvg(string adresse)
        {
            if (adresse == null) return false;
            if (adresse.StartsWith("data:image/svg", StringComparison.OrdinalIgnoreCase)) return true;
            string sti = adresse.Split('?', '#')[0];
            return sti.EndsWith(".svg", StringComparison.OrdinalIgnoreCase);
        }

        /// <summary>Innholdet i en data:-adresse (base64 eller URL-kodet). Null for andre adresser.</summary>
        public static byte[] DataAdresse(string adresse)
        {
            if (adresse == null || !adresse.StartsWith("data:", StringComparison.OrdinalIgnoreCase)) return null;
            int komma = adresse.IndexOf(',');
            if (komma < 0) return null;
            string hode = adresse.Substring(5, komma - 5), data = adresse.Substring(komma + 1);
            try
            {
                if (hode.EndsWith(";base64", StringComparison.OrdinalIgnoreCase)) return Convert.FromBase64String(data);
                return Encoding.UTF8.GetBytes(Uri.UnescapeDataString(data));
            }
            catch (Exception) { return null; }
        }

        private static string Attributt(string tag, string navn)
        {
            var m = Regex.Match(tag, @"\s" + Regex.Escape(navn) + @"\s*=\s*(?:""([^""]*)""|'([^']*)'|([^\s>]+))", RegexOptions.IgnoreCase);
            if (!m.Success) return null;
            string v = m.Groups[1].Success ? m.Groups[1].Value : m.Groups[2].Success ? m.Groups[2].Value : m.Groups[3].Value;
            return WebUtility.HtmlDecode(v).Trim();
        }

        private static string Absolutt(string src, Uri side)
        {
            if (string.IsNullOrEmpty(src)) return null;
            if (src.StartsWith("data:", StringComparison.OrdinalIgnoreCase)) return src;
            Uri u;
            if (side != null && Uri.TryCreate(side, src, out u) && (u.Scheme == Uri.UriSchemeHttp || u.Scheme == Uri.UriSchemeHttps)) return u.ToString();
            return null;
        }

        // ------------------------------------------------------------------ nett

        /// <summary>Henter logoen fra adressen: er adressen et bilde, brukes det; ellers leses nettsiden og kandidatene prøves i tur.
        /// Gir bildet, eller null med feilteksten i <paramref name="feil"/>.</summary>
        public static Image Hent(string tekst, out string feil)
        {
            feil = null;
            Uri adr = Adresse(tekst);
            if (adr == null) { feil = Sprak.T("«{0}» er ikke en gyldig nettadresse.", tekst); return null; }
            ServicePointManager.SecurityProtocol |= SecurityProtocolType.Tls12;
            string type;
            byte[] data;
            Uri endelig;
            try { data = LastNed(adr, out type, out endelig); }
            catch (Exception ex) { feil = Sprak.T("Kunne ikke hente {0}: {1}", adr, ex.Message); return null; }

            var bilde = TilBilde(data);
            if (bilde != null) return bilde;
            if (ErSvg(adr.ToString()) || (type ?? "").Contains("svg"))
            { feil = Sprak.T("Logoen er en SVG-fil, som programmet ikke kan vise. Lagre den som PNG og bruk «Velg bildefil …»."); return null; }

            string html = Encoding.UTF8.GetString(data);
            var kandidater = Kandidater(html, endelig);
            bool fantSvg = false;
            foreach (var k in kandidater)
            {
                if (ErSvg(k)) { fantSvg = true; continue; }
                try
                {
                    string t2; Uri u2;
                    byte[] b = DataAdresse(k) ?? LastNed(new Uri(k), out t2, out u2);
                    bilde = TilBilde(b);
                    if (bilde != null) return bilde;
                    if (b != null && Encoding.UTF8.GetString(b, 0, Math.Min(b.Length, 200)).Contains("<svg")) fantSvg = true;
                }
                catch (Exception) { }
            }
            feil = fantSvg
                ? Sprak.T("Logoen på {0} er en SVG-fil, som programmet ikke kan vise. Lagre den som PNG og bruk «Velg bildefil …», eller oppgi adressen til et PNG- eller JPG-bilde.", adr.Host)
                : Sprak.T("Fant ingen logo på {0}. Oppgi adressen til selve bildet (PNG, JPG eller GIF), eller bruk «Velg bildefil …».", adr);
            return null;
        }

        private static byte[] LastNed(Uri adr, out string type, out Uri endelig)
        {
            var req = (HttpWebRequest)WebRequest.Create(adr);
            req.UserAgent = "Mozilla/5.0 (Windows NT 10.0; Win64; x64) Konverteringsfabrikken";
            req.Accept = "text/html,image/png,image/jpeg,image/*;q=0.8,*/*;q=0.5";
            req.AutomaticDecompression = DecompressionMethods.GZip | DecompressionMethods.Deflate;
            req.Timeout = 20000;
            req.ReadWriteTimeout = 20000;
            using (var svar = (HttpWebResponse)req.GetResponse())
            using (var s = svar.GetResponseStream())
            using (var ms = new MemoryStream())
            {
                type = (svar.ContentType ?? "").ToLowerInvariant();
                endelig = svar.ResponseUri ?? adr;
                var buf = new byte[81920];
                int n;
                while ((n = s.Read(buf, 0, buf.Length)) > 0)
                {
                    ms.Write(buf, 0, n);
                    if (ms.Length > 10 * 1024 * 1024) throw new InvalidOperationException(Sprak.T("Filen er større enn 10 MB."));
                }
                return ms.ToArray();
            }
        }
    }

    /// <summary>Logofeltet i topplinjen: logoen, eller en stiplet ramme med teksten «Kundelogo her». Klikk åpner <see cref="LogoDialog"/>.</summary>
    public class LogoFelt : Control
    {
        private Image bilde;
        private bool over;

        public LogoFelt()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.UserPaint | ControlStyles.ResizeRedraw | ControlStyles.SupportsTransparentBackColor, true);
            BackColor = Color.Transparent;
            Cursor = Cursors.Hand;
            Font = Tema.Skrift(9.5f);
        }

        public Image Bilde
        {
            get { return bilde; }
            set { if (bilde != null && bilde != value) bilde.Dispose(); bilde = value; Invalidate(); }
        }

        protected override void OnMouseEnter(EventArgs e) { over = true; Invalidate(); base.OnMouseEnter(e); }
        protected override void OnMouseLeave(EventArgs e) { over = false; Invalidate(); base.OnMouseLeave(e); }

        protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.InterpolationMode = InterpolationMode.HighQualityBicubic;
            var r = new Rectangle(0, 0, Width - 1, Height - 1);
            if (bilde != null)
            {
                float skala = Math.Min((float)(Width - 4) / bilde.Width, (float)(Height - 4) / bilde.Height);
                int w = (int)(bilde.Width * skala), h = (int)(bilde.Height * skala);
                g.DrawImage(bilde, new Rectangle((Width - w) / 2, (Height - h) / 2, w, h));
                if (over) using (var p = new Pen(Tema.FeltKant)) g.DrawRectangle(p, r);
                return;
            }
            if (over) using (var b = new SolidBrush(Tema.BlaaOver)) g.FillRectangle(b, r);
            using (var p = new Pen(over ? Tema.Fokus : Tema.FeltKant) { DashStyle = DashStyle.Dash })
                g.DrawRectangle(p, r);
            TextRenderer.DrawText(g, Sprak.T("Kundelogo her"), Font, r, Tema.Dempet,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing && bilde != null) { bilde.Dispose(); bilde = null; }
            base.Dispose(disposing);
        }
    }

    /// <summary>Spør etter adressen logoen skal hentes fra (eller en bildefil) og lagrer den i prosjektet.</summary>
    public class LogoDialog : Form
    {
        private readonly TextBox tbAdresse;
        private readonly Label lblStatus;
        private readonly PictureBox forhand;
        private readonly ToolTip tips = new ToolTip { AutoPopDelay = 30000, ShowAlways = true };
        private readonly Button ok;

        /// <summary>Det nye bildet etter OK, eller null når logoen er fjernet.</summary>
        public Image Resultat { get; private set; }
        public bool Fjernet { get; private set; }

        private static string T(string tekst, params object[] a) { return Sprak.T(tekst, a); }

        public LogoDialog(bool harLogo)
        {
            Text = T("Kundelogo");
            Font = Tema.Skrift(9f);
            BackColor = Tema.Flate;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false; MinimizeBox = false;
            StartPosition = FormStartPosition.CenterParent;
            ClientSize = new Size(560, 300);

            var info = new Label { Text = T("Skriv adressen til kundens nettsted (for eksempel www.flisekompaniet.no) eller til selve logobildet, og trykk Hent logo. Logoen lagres i prosjektet og vises bare her."), AutoSize = false, Location = new Point(12, 12), Size = new Size(536, 36), ForeColor = Tema.Dempet };
            Controls.Add(info);
            Controls.Add(new Label { Text = T("Adresse (URL):"), AutoSize = true, Location = new Point(12, 60) });
            tbAdresse = new TextBox { Name = "tbAdresse", Location = new Point(110, 57), Width = 316 };
            Controls.Add(tbAdresse);
            tips.SetToolTip(tbAdresse, T("Nettadressen til kundens nettsted eller til logobildet (PNG, JPG eller GIF)."));
            var hent = new NxtKnapp(KnappStil.Vanlig) { Name = "hent", Text = T("Hent logo"), Location = new Point(434, 54), Size = new Size(114, 28) };
            hent.Click += (s, e) => HentFraAdresse();
            Controls.Add(hent);
            tips.SetToolTip(hent, T("Henter logoen fra adressen og viser den under, før du lagrer."));
            AcceptButton = hent;

            forhand = new PictureBox { Location = new Point(12, 94), Size = new Size(536, 120), SizeMode = PictureBoxSizeMode.Zoom, BackColor = Tema.Navigasjon, BorderStyle = BorderStyle.FixedSingle };
            Controls.Add(forhand);
            lblStatus = new Label { AutoSize = false, Location = new Point(12, 218), Size = new Size(536, 34), ForeColor = Tema.Dempet };
            Controls.Add(lblStatus);

            var fil = new NxtKnapp(KnappStil.Vanlig) { Name = "velgFil", Text = T("Velg bildefil …"), Location = new Point(12, 260), Size = new Size(130, 30) };
            fil.Click += (s, e) => VelgFil();
            Controls.Add(fil);
            tips.SetToolTip(fil, T("Bruk en bildefil (PNG, JPG, GIF eller BMP) fra denne maskinen som logo."));
            if (harLogo)
            {
                var fjern = new NxtKnapp(KnappStil.Fare) { Name = "fjern", Text = T("Fjern logo"), Location = new Point(150, 260), Size = new Size(110, 30) };
                fjern.Click += (s, e) =>
                {
                    if (MessageBox.Show(this, T("Fjerne logoen fra dette prosjektet?"), Text, MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) != DialogResult.Yes) return;
                    Fjernet = true; DialogResult = DialogResult.OK; Close();
                };
                Controls.Add(fjern);
                tips.SetToolTip(fjern, T("Sletter logoen i prosjektet. Rammen «Kundelogo her» vises igjen."));
            }
            ok = new NxtKnapp(KnappStil.Hoved) { Name = "ok", Text = T("Lagre"), Location = new Point(352, 260), Size = new Size(96, 30), Enabled = false };
            ok.Click += (s, e) => { DialogResult = DialogResult.OK; Close(); };
            Controls.Add(ok);
            tips.SetToolTip(ok, T("Lagrer logoen i prosjektet og viser den øverst i vinduet."));
            var avbryt = new NxtKnapp(KnappStil.Vanlig) { Name = "avbryt", Text = T("Avbryt"), Location = new Point(456, 260), Size = new Size(92, 30), DialogResult = DialogResult.Cancel };
            Controls.Add(avbryt);
            tips.SetToolTip(avbryt, T("Lukker uten å endre logoen."));
            CancelButton = avbryt;
            Tema.TipsForDeaktiverte(this, tips);
        }

        private void Vis(Image bilde, string status)
        {
            if (Resultat != null && Resultat != bilde) Resultat.Dispose();
            Resultat = bilde;
            forhand.Image = bilde;
            ok.Enabled = bilde != null;
            lblStatus.Text = status ?? "";
            lblStatus.ForeColor = bilde != null ? Tema.Dempet : Tema.Feil;
        }

        private void HentFraAdresse()
        {
            string feil;
            Cursor = Cursors.WaitCursor;
            lblStatus.ForeColor = Tema.Dempet;
            lblStatus.Text = T("Henter …");
            lblStatus.Refresh();
            Image b;
            try { b = KundeLogo.Hent(tbAdresse.Text, out feil); }
            finally { Cursor = Cursors.Default; }
            Vis(b, b != null ? T("Logoen er hentet ({0} × {1} piksler). Trykk Lagre.", b.Width, b.Height) : feil);
        }

        private void VelgFil()
        {
            using (var d = new OpenFileDialog { Filter = T("Bilder") + " (*.png;*.jpg;*.jpeg;*.gif;*.bmp)|*.png;*.jpg;*.jpeg;*.gif;*.bmp" })
            {
                if (d.ShowDialog(this) != DialogResult.OK) return;
                var b = KundeLogo.TilBilde(File.ReadAllBytes(d.FileName));
                Vis(b, b != null ? T("Logoen er lest ({0} × {1} piksler). Trykk Lagre.", b.Width, b.Height) : T("Filen kan ikke leses som bilde."));
            }
        }
    }
}
