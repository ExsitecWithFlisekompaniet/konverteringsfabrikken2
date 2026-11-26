using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace Konverteringsfabrikken
{
    /// <summary>Én årsak i feilrapporten: samme feilmelding i samme mapping-linje.</summary>
    public class FeilGruppe
    {
        public int Nr;
        public string Feil;
        public string Felt;
        public string Tiltak;
        public int Antall;
    }

    /// <summary>Leser en feilfil (logg\feil_*.csv) og grupperer radene etter årsak (fra 1.33). Uten grensesnitt, så den testes.
    /// Leser både formatet fra 1.33 (Rad;Nøkkel;Feil;Felt;kildekolonner …) og det eldre (Nøkkel;Feil;Kilderad med «KOL=verdi | KOL=verdi»).</summary>
    public class FeilRapport
    {
        public const string GruppeKolonne = "_Gruppe";
        public string Fil;
        /// <summary>Radene: _Gruppe (gruppenummer), _Rad, _Nokkel, _Feil, _Felt og deretter én kolonne per kildekolonne.</summary>
        public DataTable Rader;
        /// <summary>Gruppene, flest rader først.</summary>
        public List<FeilGruppe> Grupper;
        public bool GammeltFormat;
        /// <summary>Navnene på kildekolonnene (M3-kolonnene), i filens rekkefølge.</summary>
        public List<string> Kildekolonner;

        private static string T(string tekst, params object[] args) { return Sprak.T(tekst, args); }

        public static FeilRapport Les(string fil)
        {
            var inn = FilKilde.Les(fil, 0);
            var r = new FeilRapport { Fil = fil, Kildekolonner = new List<string>() };
            r.GammeltFormat = inn.Columns.Count == 3;
            int faste = r.GammeltFormat ? 2 : FeilFil.FasteKolonner;
            if (inn.Columns.Count < faste) throw new InvalidDataException(T("{0} er ikke en feilfil fra Konverteringsfabrikken.", Path.GetFileName(fil)));

            var dt = new DataTable("feil");
            dt.Locale = System.Globalization.CultureInfo.InvariantCulture;
            dt.Columns.Add(GruppeKolonne, typeof(int));
            dt.Columns.Add("_Rad", typeof(string)).Caption = T("Rad");
            dt.Columns.Add("_Nokkel", typeof(string)).Caption = T("Nøkkel");
            dt.Columns.Add("_Feil", typeof(string)).Caption = T("Feil");
            dt.Columns["_Feil"].ExtendedProperties["Status"] = true;
            dt.Columns.Add("_Felt", typeof(string)).Caption = T("Felt");

            if (!r.GammeltFormat)
                for (int i = faste; i < inn.Columns.Count; i++) r.Kildekolonner.Add(inn.Columns[i].ColumnName);

            // Gammelt format: kolonnene finnes bare inne i kilderaden, i samme rekkefølge på hver rad
            var gamle = new List<Dictionary<string, string>>();
            if (r.GammeltFormat)
                foreach (DataRow rad in inn.Rows)
                {
                    var d = DelKilderad(Convert.ToString(rad[2]));
                    foreach (var k in d.Keys) if (!r.Kildekolonner.Contains(k)) r.Kildekolonner.Add(k);
                    gamle.Add(d);
                }
            foreach (var k in r.Kildekolonner) if (!dt.Columns.Contains(k)) dt.Columns.Add(k, typeof(string));

            var grupper = new Dictionary<string, FeilGruppe>();
            for (int n = 0; n < inn.Rows.Count; n++)
            {
                var rad = inn.Rows[n];
                var ny = dt.NewRow();
                string feil, felt;
                if (r.GammeltFormat)
                {
                    ny["_Rad"] = "";
                    ny["_Nokkel"] = Convert.ToString(rad[0]);
                    feil = Convert.ToString(rad[1]);
                    felt = "";
                    foreach (var kv in gamle[n]) ny[kv.Key] = kv.Value;
                }
                else
                {
                    ny["_Rad"] = Convert.ToString(rad[0]);
                    ny["_Nokkel"] = Convert.ToString(rad[1]);
                    feil = Convert.ToString(rad[2]);
                    felt = Convert.ToString(rad[3]);
                    for (int i = faste; i < inn.Columns.Count; i++) ny[inn.Columns[i].ColumnName] = rad[i];
                }
                ny["_Feil"] = feil;
                ny["_Felt"] = felt;
                FeilGruppe g;
                string nokkel = feil + "\u001f" + felt;
                if (!grupper.TryGetValue(nokkel, out g))
                {
                    g = new FeilGruppe { Feil = feil, Felt = felt, Tiltak = Tiltak(feil, felt) };
                    grupper[nokkel] = g;
                }
                g.Antall++;
                ny[GruppeKolonne] = 0;
                dt.Rows.Add(ny);
            }

            r.Grupper = grupper.Values.OrderByDescending(g => g.Antall).ThenBy(g => g.Feil, StringComparer.CurrentCulture).ToList();
            for (int i = 0; i < r.Grupper.Count; i++) r.Grupper[i].Nr = i + 1;
            foreach (DataRow rad in dt.Rows)
            {
                string nokkel = Convert.ToString(rad["_Feil"]) + "\u001f" + Convert.ToString(rad["_Felt"]);
                rad[GruppeKolonne] = grupper[nokkel].Nr;
            }
            r.Rader = dt;
            return r;
        }

        /// <summary>Flytter kildekolonnene som brukes i mappingen til steget, fremst (rett etter Felt), i mappingens rekkefølge.
        /// En fil importert fra M3 kan ha flere hundre kolonner, og de som er mappet, er de interessante.</summary>
        public void MappedeForst(StegDef steg)
        {
            if (steg == null) return;
            int plass = 5; // etter _Gruppe, _Rad, _Nokkel, _Feil og _Felt
            // Fra 1.95 kan en linje lese flere felt (A#B); alle flyttes fram
            foreach (var navn in steg.Kolonner.SelectMany(KolonneDef.Kilder))
            {
                if (!Rader.Columns.Contains(navn)) continue;
                var c = Rader.Columns[navn];
                if (c.Ordinal < plass) continue;
                c.SetOrdinal(plass++);
            }
            Kildekolonner = Rader.Columns.Cast<DataColumn>().Skip(5).Select(c => c.ColumnName).ToList();
        }

        private static readonly Regex FilNavn = new Regex(@"^feil_(?<steg>.+)_\d{8}_\d{6}\.csv$", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);

        /// <summary>Steg-id fra filnavnet feil_&lt;steg&gt;_yyyyMMdd_HHmmss.csv, eller null.</summary>
        public static string StegId(string fil)
        {
            var m = FilNavn.Match(Path.GetFileName(fil ?? ""));
            return m.Success ? m.Groups["steg"].Value : null;
        }

        /// <summary>Deler «KOL=verdi | KOL=verdi» (kilderaden i feilfiler fra før 1.33) i kolonner.</summary>
        public static Dictionary<string, string> DelKilderad(string tekst)
        {
            var d = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            if (string.IsNullOrEmpty(tekst)) return d;
            foreach (var del in tekst.Split(new[] { " | " }, StringSplitOptions.None))
            {
                int p = del.IndexOf('=');
                if (p <= 0) continue;
                string navn = del.Substring(0, p).Trim();
                if (navn.Length > 0 && !d.ContainsKey(navn)) d[navn] = del.Substring(p + 1).Trim();
            }
            return d;
        }

        private static readonly Regex Kodemapping = new Regex(@"'(?<verdi>[^']*)'.*?(?<fil>[\w\-]+)\.csv", RegexOptions.CultureInvariant);

        /// <summary>Forslag til hva brukeren gjør med feilen. Kodemapping kjennes igjen på 'verdi' og filnavn.csv, som står i meldingen på alle språk.</summary>
        public static string Tiltak(string feil, string felt)
        {
            var m = Kodemapping.Match(feil ?? "");
            if (m.Success)
            {
                string verdi = m.Groups["verdi"].Value;
                return T("Legg til {0} i kodemapping\\{1}.csv med verdien i Visma Business.", verdi.Length == 0 ? T("(tom verdi)") : verdi, m.Groups["fil"].Value);
            }
            if (!string.IsNullOrEmpty(felt)) return T("Sjekk verdien i kilden og transformasjonen for {0} i Se/Endre mapping.", felt);
            return T("Rett kilden eller mappingen, og kjør steget på nytt.");
        }
    }

    /// <summary>Vinduet som viser en feilfil: årsakene øverst (antall, feil, felt, tiltak), radene under.
    /// Klikk på en årsak viser bare radene med den årsaken.</summary>
    public class FeilVindu : Form
    {
        private readonly ToolTip tips = new ToolTip { AutoPopDelay = 30000, ShowAlways = true };
        private readonly FeilRapport rapport;
        private readonly DataView visning;
        private readonly Label radTekst;
        private readonly DataGridView gruppeGrid;

        private static string T(string tekst, params object[] args) { return Sprak.T(tekst, args); }

        public FeilVindu(string tittel, FeilRapport rapport)
        {
            this.rapport = rapport;
            Text = tittel;
            Size = new Size(1200, 720);
            StartPosition = FormStartPosition.CenterParent;
            Font = Tema.Skrift(9f);
            BackColor = Tema.Bakgrunn;
            try { Icon = Icon.ExtractAssociatedIcon(Application.ExecutablePath); } catch { }

            // Øverst: oppsummering og knapper
            var topp = new Panel { Dock = DockStyle.Top, Height = 64, Padding = new Padding(10, 8, 10, 6), BackColor = Tema.Flate };
            var oppsummering = new Label
            {
                Name = "oppsummering", AutoSize = false, Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleLeft, ForeColor = Tema.Tekst,
                Font = Tema.Halvfet(9.5f),
                Text = T("{0:N0} rader feilet, med {1:N0} ulike årsaker. Klikk på en årsak for å se radene.",
                    rapport.Rader.Rows.Count, rapport.Grupper.Count)
            };
            var knapper = new FlowLayoutPanel { Dock = DockStyle.Right, AutoSize = true, FlowDirection = FlowDirection.LeftToRight, WrapContents = false, BackColor = Color.Transparent, Padding = new Padding(0, 6, 0, 0) };
            var alle = new NxtKnapp(KnappStil.Vanlig) { Name = "alle", Text = T("Vis alle rader"), AutoSize = true, Height = 30, Margin = new Padding(6, 0, 0, 0) };
            var excel = new NxtKnapp(KnappStil.Hoved) { Name = "excel", Text = T("Åpne i Excel"), AutoSize = true, Height = 30, Margin = new Padding(6, 0, 0, 0) };
            knapper.Controls.Add(alle); knapper.Controls.Add(excel);
            topp.Controls.Add(oppsummering);
            topp.Controls.Add(knapper);
            tips.SetToolTip(alle, T("Fjerner filteret og viser alle radene i feilfilen."));
            tips.SetToolTip(excel, rapport.GammeltFormat
                ? T("Åpner feilfilen. Filen er fra før versjon 1.33 og har hele kilderaden i én kolonne.")
                : T("Åpner feilfilen. Kolonnene etter Felt heter som M3-kolonnene, så filen kan rettes og brukes som importfil med Fil/SQL."));
            excel.Click += (s, e) =>
            {
                try { Process.Start(rapport.Fil); }
                catch (Exception ex) { MessageBox.Show(this, ex.Message, Text, MessageBoxButtons.OK, MessageBoxIcon.Warning); }
            };

            // Årsakene
            var grupper = new DataTable("grupper");
            grupper.Columns.Add("Nr", typeof(int));
            grupper.Columns.Add("Antall", typeof(int)).Caption = T("Antall rader");
            grupper.Columns.Add("Feil", typeof(string)).Caption = T("Feil");
            grupper.Columns.Add("Felt", typeof(string)).Caption = T("Felt (M3 → Visma Business)");
            grupper.Columns.Add("Tiltak", typeof(string)).Caption = T("Hva du kan gjøre");
            foreach (var g in rapport.Grupper) grupper.Rows.Add(g.Nr, g.Antall, g.Feil, g.Felt, g.Tiltak);
            gruppeGrid = Grid("grupper", grupper);
            gruppeGrid.MultiSelect = false;
            gruppeGrid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            gruppeGrid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            gruppeGrid.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
            gruppeGrid.DataBindingComplete += (s, e) =>
            {
                if (gruppeGrid.Columns.Contains("Nr")) gruppeGrid.Columns["Nr"].Visible = false;
                Fyll(gruppeGrid, "Antall", 12, DataGridViewContentAlignment.MiddleRight);
                Fyll(gruppeGrid, "Feil", 38, DataGridViewContentAlignment.MiddleLeft);
                Fyll(gruppeGrid, "Felt", 18, DataGridViewContentAlignment.MiddleLeft);
                Fyll(gruppeGrid, "Tiltak", 42, DataGridViewContentAlignment.MiddleLeft);
                gruppeGrid.ClearSelection();
            };

            // Radene
            visning = new DataView(rapport.Rader);
            var radGrid = Grid("rader", visning);
            radGrid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.DisplayedCells;
            radGrid.DataBindingComplete += (s, e) =>
            {
                if (radGrid.Columns.Contains(FeilRapport.GruppeKolonne)) radGrid.Columns[FeilRapport.GruppeKolonne].Visible = false;
                foreach (DataGridViewColumn c in radGrid.Columns)
                    if (rapport.Rader.Columns.Contains(c.DataPropertyName) && c.DataPropertyName.StartsWith("_"))
                        c.DefaultCellStyle.BackColor = Tema.FlateSvak;
            };
            radGrid.CellFormatting += (s, e) =>
            {
                if (e.ColumnIndex >= 0 && radGrid.Columns[e.ColumnIndex].DataPropertyName == "_Feil")
                    e.CellStyle.BackColor = Tema.FeilFlate;
            };

            radTekst = new Label { Dock = DockStyle.Top, Height = 24, ForeColor = Tema.Tekst, Font = Tema.Halvfet(9f), TextAlign = ContentAlignment.MiddleLeft };
            var gruppeTekst = new Label { Dock = DockStyle.Top, Height = 24, ForeColor = Tema.Tekst, Font = Tema.Halvfet(9f), TextAlign = ContentAlignment.MiddleLeft, Text = T("Årsaker – flest rader først") };

            var delt = new SplitContainer { Dock = DockStyle.Fill, Orientation = Orientation.Horizontal, BackColor = Tema.Bakgrunn };
            delt.Panel1.Padding = new Padding(10, 4, 10, 4);
            delt.Panel2.Padding = new Padding(10, 4, 10, 10);
            delt.Panel1.Controls.Add(gruppeGrid);
            delt.Panel1.Controls.Add(gruppeTekst);
            delt.Panel2.Controls.Add(radGrid);
            delt.Panel2.Controls.Add(radTekst);

            Controls.Add(delt);
            Controls.Add(topp);
            Load += (s, e) => { delt.SplitterDistance = Math.Max(130, Math.Min(300, 74 + 30 * rapport.Grupper.Count)); VisRader(0); };

            gruppeGrid.SelectionChanged += (s, e) =>
            {
                if (gruppeGrid.SelectedRows.Count == 0) return;
                var v = gruppeGrid.SelectedRows[0].Cells["Nr"].Value;
                if (v is int) VisRader((int)v);
            };
            gruppeGrid.CellClick += (s, e) =>
            {
                if (e.RowIndex < 0) return;
                var v = gruppeGrid.Rows[e.RowIndex].Cells["Nr"].Value;
                if (v is int) VisRader((int)v);
            };
            alle.Click += (s, e) => { gruppeGrid.ClearSelection(); VisRader(0); };
        }

        /// <summary>Viser radene for én gruppe, eller alle når <paramref name="nr"/> er 0.</summary>
        private void VisRader(int nr)
        {
            visning.RowFilter = nr > 0 ? FeilRapport.GruppeKolonne + " = " + nr : "";
            var g = rapport.Grupper.FirstOrDefault(x => x.Nr == nr);
            radTekst.Text = g == null
                ? T("Alle {0:N0} rader som feilet", rapport.Rader.Rows.Count)
                : T("{0:N0} rader: {1}", g.Antall, g.Feil);
        }

        private static DataGridView Grid(string navn, object kilde)
        {
            var grid = new DataGridView
            {
                Name = navn, Dock = DockStyle.Fill, ReadOnly = true, AllowUserToAddRows = false, AllowUserToDeleteRows = false,
                BackgroundColor = Color.White, RowHeadersVisible = false, BorderStyle = BorderStyle.FixedSingle
            };
            Tema.StilTabell(grid);
            grid.DataBindingComplete += (s, e) =>
            {
                var dt = kilde is DataView ? ((DataView)kilde).Table : kilde as DataTable;
                foreach (DataGridViewColumn c in grid.Columns)
                    if (dt != null && dt.Columns.Contains(c.DataPropertyName)) c.HeaderText = dt.Columns[c.DataPropertyName].Caption;
            };
            grid.DataSource = kilde;
            return grid;
        }

        private static void Fyll(DataGridView grid, string kolonne, float vekt, DataGridViewContentAlignment justering)
        {
            if (!grid.Columns.Contains(kolonne)) return;
            grid.Columns[kolonne].FillWeight = vekt;
            grid.Columns[kolonne].DefaultCellStyle.Alignment = justering;
            grid.Columns[kolonne].DefaultCellStyle.WrapMode = DataGridViewTriState.True;
        }
    }
}
