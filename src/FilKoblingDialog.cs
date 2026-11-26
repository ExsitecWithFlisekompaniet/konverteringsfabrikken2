using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace Konverteringsfabrikken
{
    /// <summary>Fra 1.96: regler for valget av flere filer, uten grensesnitt (testes).</summary>
    public static class FilKoblingRegler
    {
        private static string T(string tekst, params object[] a) { return Sprak.T(tekst, a); }

        /// <summary>Foreslår nøkkelen i en tilleggsfil ut fra nøkkelen i hovedfilen: samme navn, ellers samme M3-felt med en annen
        /// tabellforstavelse (MMITNO i MITMAS → MUITNO i MITAUN). Null hvis ingen eller flere passer.</summary>
        public static string GjettNokkel(string hovedNokkel, IList<string> kolonner)
        {
            if (string.IsNullOrWhiteSpace(hovedNokkel) || kolonner == null) return null;
            string n = hovedNokkel.Trim();
            var lik = kolonner.FirstOrDefault(k => string.Equals(k, n, StringComparison.OrdinalIgnoreCase));
            if (lik != null) return lik;
            if (n.Length < 4) return null;
            string felt = n.Substring(2);
            var treff = kolonner.Where(k => k != null && k.Length == n.Length && k.Substring(2).Equals(felt, StringComparison.OrdinalIgnoreCase)).ToList();
            return treff.Count == 1 ? treff[0] : null;
        }

        /// <summary>Sjekker valget før det lagres: nøkkel i hver fil, at nøklene og filterkolonnene finnes i overskriftene, og at filteret kan tolkes.
        /// Overskrifter som er null (filen kunne ikke leses), sjekkes ikke mot.</summary>
        public static List<string> Sjekk(string hovedNavn, IList<string> hovedKolonner, string hovedNokkel,
            IList<string> navn, IList<IList<string>> kolonner, IList<TilleggsFil> tillegg)
        {
            var feil = new List<string>();
            Func<IList<string>, string, bool> finnes = (l, k) => l == null || l.Any(x => string.Equals(x, k, StringComparison.OrdinalIgnoreCase));
            if (string.IsNullOrWhiteSpace(hovedNokkel)) feil.Add(T("Velg nøkkelen i hovedfilen {0}.", hovedNavn));
            else if (!finnes(hovedKolonner, hovedNokkel.Trim())) feil.Add(T("Kolonnen {0} finnes ikke i {1}.", hovedNokkel.Trim(), hovedNavn));
            for (int i = 0; i < tillegg.Count; i++)
            {
                var t = tillegg[i];
                if (string.IsNullOrWhiteSpace(t.Nokkel)) feil.Add(T("Velg nøkkelen i {0}.", navn[i]));
                else if (!finnes(kolonner[i], t.Nokkel.Trim())) feil.Add(T("Kolonnen {0} finnes ikke i {1}.", t.Nokkel.Trim(), navn[i]));
                try
                {
                    foreach (var f in KoblingLeser.TolkFilter(t.Filter, navn[i]))
                        if (!finnes(kolonner[i], f.Key)) feil.Add(T("Kolonnen {0} finnes ikke i {1}.", f.Key, navn[i]));
                }
                catch (Exception ex) { feil.Add(ex.Message); }
            }
            return feil;
        }

        /// <summary>Overskriftene i en fil, eller null hvis den ikke kan leses.</summary>
        public static List<string> Overskrifter(string fil)
        {
            try
            {
                using (var l = FilKilde.Apne(fil, -1))
                {
                    var n = new List<string>();
                    for (int i = 0; i < l.FieldCount; i++) n.Add(l.GetName(i));
                    return n;
                }
            }
            catch (Exception) { return null; }
        }
    }

    /// <summary>Fra 1.96: dialogen når flere filer er valgt for et steg. Velg hovedfilen (én rad til Visma Business per rad i den),
    /// nøkkelen i hver fil og et valgfritt filter for hver tilleggsfil.</summary>
    public class FilKoblingDialog : Form
    {
        private readonly ToolTip tips = new ToolTip { AutoPopDelay = 30000, ShowAlways = true };
        private readonly List<string> filer;
        private readonly Dictionary<string, List<string>> overskrifter = new Dictionary<string, List<string>>(StringComparer.OrdinalIgnoreCase);
        private readonly ComboBox cbHoved;
        private readonly TableLayoutPanel tabell;
        private readonly Dictionary<string, ComboBox> nokler = new Dictionary<string, ComboBox>(StringComparer.OrdinalIgnoreCase);
        private readonly Dictionary<string, TextBox> filtre = new Dictionary<string, TextBox>(StringComparer.OrdinalIgnoreCase);
        private readonly Dictionary<string, NxtFelt> filterFelt = new Dictionary<string, NxtFelt>(StringComparer.OrdinalIgnoreCase);
        private readonly HashSet<ComboBox> gjettet = new HashSet<ComboBox>();
        private bool gjetter;

        /// <summary>Resultatet: hovedfilen, nøkkelen i den og tilleggsfilene.</summary>
        public string Hovedfil { get; private set; }
        public string Nokkel { get; private set; }
        public List<TilleggsFil> Tillegg { get; private set; }

        private static string T(string tekst, params object[] a) { return Sprak.T(tekst, a); }

        public FilKoblingDialog(string stegNavn, IList<string> valgte, StegKilde forrige)
        {
            // Forrige hovedfil først, hvis den er blant de valgte
            filer = valgte.OrderBy(f => forrige != null && string.Equals(f, forrige.Fil, StringComparison.OrdinalIgnoreCase) ? 0 : 1).ToList();
            foreach (var f in filer) overskrifter[f] = FilKoblingRegler.Overskrifter(f);

            Text = T("Flere filer – {0}", stegNavn);
            Font = Tema.Skrift(9.5f);
            BackColor = Tema.Flate;
            MaximizeBox = false; MinimizeBox = false; ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterParent;
            ClientSize = new Size(860, 210 + 40 * filer.Count);
            MinimumSize = new Size(640, 280);

            var topp = new TableLayoutPanel { Dock = DockStyle.Top, Height = 96, ColumnCount = 2, RowCount = 2, Padding = new Padding(14, 10, 14, 0) };
            topp.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 120));
            topp.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f));
            topp.RowStyles.Add(new RowStyle(SizeType.Absolute, 34));
            topp.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));
            cbHoved = new ComboBox { Name = "cbHoved", DropDownStyle = ComboBoxStyle.DropDownList, Dock = DockStyle.Fill, Margin = new Padding(3, 4, 3, 0) };
            foreach (var f in filer) cbHoved.Items.Add(Path.GetFileName(f));
            cbHoved.SelectedIndex = 0;
            topp.Controls.Add(new Label { Text = T("Hovedfil"), AutoSize = true, Anchor = AnchorStyles.Left, Font = Tema.Halvfet(9.5f) }, 0, 0);
            topp.Controls.Add(cbHoved, 1, 0);
            var info = new Label
            {
                AutoSize = true, MaximumSize = new Size(820, 0), ForeColor = Tema.Dempet, Margin = new Padding(3, 6, 3, 0),
                Text = T("Hver rad i hovedfilen blir én rad i Visma Business. Tilleggsfilene kobles på med nøkkelen: første rad med samme nøkkel (som passer filteret) brukes, og uten treff blir feltene fra filen tomme. Filteret skrives KOLONNE=verdi, flere skilt med ;, f.eks. MUAUTY=1.")
            };
            topp.Controls.Add(info, 0, 1); topp.SetColumnSpan(info, 2);
            tips.SetToolTip(cbHoved, T("Filen som styrer radene. Hver rad i den gir én rad til Visma Business. De andre filene er tilleggsfiler."));

            tabell = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 3, AutoScroll = true, Padding = new Padding(14, 6, 14, 0) };
            tabell.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 40f));
            tabell.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 30f));
            tabell.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 30f));
            int nr = 0;
            foreach (var f in filer)
            {
                var cb = new ComboBox { Name = "nokkel" + nr, DropDownStyle = ComboBoxStyle.DropDown, Dock = DockStyle.Fill, Margin = new Padding(3, 6, 3, 4), MaxDropDownItems = 20 };
                var l = overskrifter[f];
                if (l != null) cb.Items.AddRange(l.Cast<object>().ToArray());
                nokler[f] = cb;
                var tb = new TextBox { Name = "filter" + nr, BorderStyle = BorderStyle.None };
                filtre[f] = tb;
                filterFelt[f] = new NxtFelt(tb) { Dock = DockStyle.Fill, Margin = new Padding(3, 4, 3, 4) };
                // Forrige valg for samme fil
                if (forrige != null)
                {
                    if (string.Equals(f, forrige.Fil, StringComparison.OrdinalIgnoreCase)) cb.Text = forrige.Nokkel ?? "";
                    var ft = forrige.Tillegg == null ? null : forrige.Tillegg.FirstOrDefault(t => string.Equals(t.Fil, f, StringComparison.OrdinalIgnoreCase));
                    if (ft != null) { cb.Text = ft.Nokkel ?? ""; tb.Text = ft.Filter ?? ""; }
                }
                cb.TextChanged += (o, e) => { if (!gjetter) gjettet.Remove((ComboBox)o); if (o == nokler[Hoved]) GjettNokler(); };
                tips.SetToolTip(cb, T("Nøkkelkolonnen i denne filen, f.eks. MMITNO i MITMAS og MUITNO i MITAUN. Verdiene sammenlignes uten mellomrom foran og bak og uten hensyn til store og små bokstaver."));
                Tema.SettTips(tips, tb, T("Valgfritt filter for tilleggsfilen: KOLONNE=verdi, flere skilt med ; (alle må passe), f.eks. MUAUTY=1. Bare rader som passer, brukes."));
                tips.SetToolTip(filterFelt[f], tips.GetToolTip(tb));
                nr++;
            }
            cbHoved.SelectedIndexChanged += (o, e) => { ByggTabell(); GjettNokler(); };
            ByggTabell();
            GjettNokler();

            var knapper = new FlowLayoutPanel { Dock = DockStyle.Bottom, Height = 50, FlowDirection = FlowDirection.RightToLeft, Padding = new Padding(10) };
            var avbryt = new NxtKnapp(KnappStil.Vanlig) { Name = "btnAvbryt", Text = T("Avbryt"), DialogResult = DialogResult.Cancel, Width = 100, Height = 30 };
            var ok = new NxtKnapp(KnappStil.Hoved) { Name = "btnOk", Text = T("Bruk filene"), Width = 140, Height = 30 };
            ok.Click += (o, e) => Ok();
            knapper.Controls.Add(avbryt); knapper.Controls.Add(ok);
            AcceptButton = ok; CancelButton = avbryt;
            tips.SetToolTip(ok, T("Lagrer filene, nøklene og filtrene for steget i konfig\\innstillinger.json."));
            tips.SetToolTip(avbryt, T("Lukker uten å endre filvalget."));

            Controls.Add(tabell);
            Controls.Add(topp);
            Controls.Add(knapper);
        }

        private string Hoved { get { return filer[cbHoved.SelectedIndex]; } }

        /// <summary>Én rad per fil: filnavnet, nøkkelen og filteret (ikke for hovedfilen). Hovedfilen står først.</summary>
        private void ByggTabell()
        {
            tabell.SuspendLayout();
            tabell.Controls.Clear();
            tabell.RowStyles.Clear();
            tabell.RowCount = filer.Count + 2;
            tabell.RowStyles.Add(new RowStyle(SizeType.Absolute, 26));
            tabell.Controls.Add(new Label { Text = T("Fil"), AutoSize = true, Font = Tema.Halvfet(9.5f) }, 0, 0);
            tabell.Controls.Add(new Label { Text = T("Nøkkel"), AutoSize = true, Font = Tema.Halvfet(9.5f) }, 1, 0);
            tabell.Controls.Add(new Label { Text = T("Filter (tilleggsfiler)"), AutoSize = true, Font = Tema.Halvfet(9.5f) }, 2, 0);
            int rad = 1;
            foreach (var f in new[] { Hoved }.Concat(filer.Where(x => x != Hoved)))
            {
                tabell.RowStyles.Add(new RowStyle(SizeType.Absolute, 40));
                bool erHoved = f == Hoved;
                bool lesbar = overskrifter[f] != null;
                string tekst = Path.GetFileName(f) + (erHoved ? "  (" + T("hovedfil") + ")" : "") + (lesbar ? "" : "  – " + T("kan ikke leses"));
                tabell.Controls.Add(new Label { Text = tekst, AutoEllipsis = true, Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleLeft, ForeColor = lesbar ? Tema.Tekst : Tema.Feil }, 0, rad);
                tabell.Controls.Add(nokler[f], 1, rad);
                filterFelt[f].Visible = !erHoved;
                tabell.Controls.Add(filterFelt[f], 2, rad);
                rad++;
            }
            tabell.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));
            tabell.ResumeLayout();
        }

        /// <summary>Fyller nøklene i tilleggsfilene ut fra nøkkelen i hovedfilen (MMITNO → MUITNO). Bare tomme nøkler og nøkler som selv var gjettet, endres.</summary>
        private void GjettNokler()
        {
            if (gjetter) return;
            gjetter = true;
            try
            {
                string h = nokler[Hoved].Text;
                foreach (var f in filer.Where(x => x != Hoved))
                {
                    var t = nokler[f];
                    if (t.Text.Trim().Length > 0 && !gjettet.Contains(t)) continue;
                    string g = FilKoblingRegler.GjettNokkel(h, overskrifter[f]);
                    if (g != null) { t.Text = g; gjettet.Add(t); }
                }
            }
            finally { gjetter = false; }
        }

        private void Ok()
        {
            var andre = filer.Where(x => x != Hoved).ToList();
            var tillegg = andre.Select(f => new TilleggsFil { Fil = f, Nokkel = nokler[f].Text.Trim(), Filter = filtre[f].Text.Trim() }).ToList();
            var feil = FilKoblingRegler.Sjekk(Path.GetFileName(Hoved), overskrifter[Hoved], nokler[Hoved].Text,
                andre.Select(f => Path.GetFileName(f)).ToList(), andre.Select(f => (IList<string>)overskrifter[f]).ToList(), tillegg);
            if (feil.Count > 0)
            {
                MessageBox.Show(this, T("Filvalget er ikke lagret:") + "\n\n" + string.Join("\n", feil), Text, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            Hovedfil = Hoved;
            Nokkel = nokler[Hoved].Text.Trim();
            Tillegg = tillegg;
            DialogResult = DialogResult.OK;
        }
    }
}
