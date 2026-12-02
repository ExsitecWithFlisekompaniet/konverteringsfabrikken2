using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Windows.Forms;
using Konverteringsfabrikken;

/// <summary>
/// Lager skjermbildene til brukerveiledningene: hovedvinduet, Se/Endre mapping, Push til GitHub og Gjenopprett VB-databasen på alle fire språk.
/// Hovedvinduet åpnes på norsk og byttes til de andre språkene med språkvalget (samme kode som når brukeren bytter), så byttet testes også.
/// For hovedvinduet skrives også plasseringen av de nummererte delene til en JSON-fil, som lag_veiledning.py tegner nummerene etter.
///
/// Bygges sammen med src\*.cs og kjøres med en programmappe som har mapping og konfig:
///   Skjermbilder.exe PROGRAMMAPPE UTMAPPE
/// (I Linux: under xvfb-run med mono.)
/// </summary>
public static class Skjermbilder
{
    // Nummer i veiledningen → navnet på kontrollen i HovedVindu
    static readonly string[][] Merker =
    {
        new[] { "1", "versjon" }, new[] { "2", "fraSkap" }, new[] { "3", "knapperFra" }, new[] { "4", "cbProve" },
        new[] { "5", "cbTriggere" }, new[] { "6", "veiledning" }, new[] { "7", "github" }, new[] { "8", "sitat" },
        new[] { "9", "steg" }, new[] { "10", "vis" }, new[] { "11", "status" }, new[] { "12", "bunn" }, new[] { "13", "aktivitet" },
        new[] { "14", "cbSprak" }, new[] { "15", "kilde" }, new[] { "16", "mapping" }, new[] { "17", "faner" }, new[] { "18", "backup" }, new[] { "19", "valider" }, new[] { "20", "tilSkap" }, new[] { "21", "knapperTil" }, new[] { "22", "byttProsjekt" }, new[] { "23", "kundeLogo" }
    };

    [STAThread]
    public static int Main(string[] args)
    {
        Program.Rot = args[0];
        // Fra 1.73: hovedvinduet viser et åpent prosjekt (eksempelmappen fra lag_skjermbilder.sh)
        string prosjekt = Path.Combine(args[0], Prosjekter.MappeNavn, "Eksempelkunde AS");
        if (Directory.Exists(prosjekt)) Program.ProsjektMappe = prosjekt;
        Tema.LastFonter(Path.Combine(args[0], "fonter"));
        string ut = args[1];
        Directory.CreateDirectory(ut);
        Logg.Start(Path.Combine(Path.GetTempPath(), "kf_skjermbilder_logg"));
        Application.EnableVisualStyles();

        var f = new HovedVindu { StartPosition = FormStartPosition.Manual, Location = new Point(0, 0), Size = new Size(1560, 860) };
        f.Show();
        Pump(1500);
        var bytt = typeof(HovedVindu).GetMethod("ByttSprak", BindingFlags.NonPublic | BindingFlags.Instance);
        for (int i = 0; i < Sprak.Koder.Length; i++)
        {
            if (i > 0) { bytt.Invoke(f, new object[] { i }); Pump(1200); }
            string kode = Sprak.Koder[i];
            if (Sprak.Kode != kode) { Console.WriteLine("FEIL: språket ble ikke byttet til " + kode); return 1; }
            // Aktivitetsvinduet viser oppstartslinjene på språket som vises
            // Fra 1.103 også aktivitetsvinduet på Tilkobling-fanen (loggBoks2), så bildet ikke viser midlertidige stier
            foreach (var loggNavn in new[] { "loggBoks", "loggBoks2" })
            {
                var lf = typeof(HovedVindu).GetField(loggNavn, BindingFlags.NonPublic | BindingFlags.Instance);
                var logg = lf == null ? null : lf.GetValue(f) as TextBox;
                if (logg == null) continue;
                logg.Clear();
                logg.AppendText("10:15:02 " + Sprak.T("INFO").PadRight(5) + " " + Sprak.T("Lastet {0} steg og {1} avstemmingskontroller fra mapping-mappen", 13, 12) + Environment.NewLine);
                logg.AppendText("10:15:02 " + Sprak.T("INFO").PadRight(5) + " " + Sprak.T("Konverteringsfabrikken {0} startet. Loggfil: {1}", Versjon.Nummer, @"C:\Exsitec\Konverteringsfabrikken\Prosjekter\Eksempelkunde AS\logg\KF_20261026_101502.log") + Environment.NewLine);
                logg.AppendText("10:15:40 OK    " + Sprak.T("M3: database {0}, {1:N0} kunder i firma {2}", "M3BE", 1834, 100) + Environment.NewLine);
                logg.AppendText("10:15:40 OK    " + Sprak.T("Visma Business: database {0}", "F0001") + Environment.NewLine);
            }
            Pump(300);
            // Fanene (fra 1.37): Import-fanen er hovedbildet, Tilkobling og utvalg får eget bilde med nummer 2 og 3
            var faner = (NxtFaner)typeof(HovedVindu).GetField("faner", BindingFlags.NonPublic | BindingFlags.Instance).GetValue(f);
            faner.Velg(1); Pump(400);
            Lagre(f, Path.Combine(ut, "vindu_" + kode + ".png"));
            if (i == 0) SjekkTips(f);
            File.WriteAllText(Path.Combine(ut, "vindu_" + kode + ".json"), Plasseringer(f, null), Encoding.UTF8);
            faner.Velg(0); Pump(400);
            Lagre(f, Path.Combine(ut, "tilkobling_" + kode + ".png"));
            if (i == 0) SjekkTips(f);
            File.WriteAllText(Path.Combine(ut, "tilkobling_" + kode + ".json"), Plasseringer(f, new[] { "2", "3", "20", "21" }), Encoding.UTF8);
            // Til system = Visma NXT (fra 1.57): feltene for tjenesteappen, med oppdiktede verdier
            var tilSystem = (ComboBox)typeof(HovedVindu).GetField("cbTilSystem", BindingFlags.NonPublic | BindingFlags.Instance).GetValue(f);
            var nxtFelt = new[] { new[] { "tbNxtFirma", "9112233" }, new[] { "tbNxtKlient", "isv_konverteringsfabrikken" }, new[] { "tbNxtHemmelighet", "eksempel" } };
            var gamle = new List<string>();
            foreach (var nf in nxtFelt)
            {
                var tb = (TextBox)typeof(HovedVindu).GetField(nf[0], BindingFlags.NonPublic | BindingFlags.Instance).GetValue(f);
                gamle.Add(tb.Text); tb.Text = nf[1];
            }
            tilSystem.SelectedIndex = 1; Pump(400);
            Lagre(f, Path.Combine(ut, "tilkobling_nxt_" + kode + ".png"));
            if (i == 0) SjekkTips(f);
            faner.Velg(1); Pump(400);
            Lagre(f, Path.Combine(ut, "import_nxt_" + kode + ".png"));
            faner.Velg(0);
            tilSystem.SelectedIndex = 0;
            for (int k = 0; k < nxtFelt.Length; k++) ((TextBox)typeof(HovedVindu).GetField(nxtFelt[k][0], BindingFlags.NonPublic | BindingFlags.Instance).GetValue(f)).Text = gamle[k];
            Pump(300);
            // Fra system = M3 (fil) (fra 1.77): SQL-feltene skjules, og stegradene får «Velg fil» i stedet for Fil/SQL
            var fraSystem = (ComboBox)typeof(HovedVindu).GetField("cbFraSystem", BindingFlags.NonPublic | BindingFlags.Instance).GetValue(f);
            fraSystem.SelectedIndex = 1; Pump(500);
            // Mono: skjulte felt holder fortsatt cellene sine i TableLayoutPanel, så infoteksten havner i siste rad med høyde nesten 0.
            // Windows hopper over skjulte felt, og teksten står rett under System. Raden 1–4 settes til 0 px bare for bildet.
            var fraTab = (TableLayoutPanel)typeof(HovedVindu).GetField("fraTabell", BindingFlags.NonPublic | BindingFlags.Instance).GetValue(f);
            bool mono = Environment.OSVersion.Platform == PlatformID.Unix;
            if (mono) { for (int r = 1; r <= 4; r++) fraTab.RowStyles[r].Height = 0; fraTab.PerformLayout(); Pump(300); }
            Lagre(f, Path.Combine(ut, "tilkobling_m3fil_" + kode + ".png"));
            if (i == 0) SjekkTips(f);
            if (mono) { for (int r = 1; r <= 4; r++) fraTab.RowStyles[r].Height = 32; fraTab.PerformLayout(); }
            faner.Velg(1); Pump(500);
            // Verktøytipset under musepekeren skal ikke være med på bildet (stegradene bygges på nytt under pekeren)
            var tipsHoved = (ToolTip)typeof(HovedVindu).GetField("tips", BindingFlags.NonPublic | BindingFlags.Instance).GetValue(f);
            tipsHoved.Active = false; Pump(200);
            Lagre(f, Path.Combine(ut, "import_m3fil_" + kode + ".png"));
            tipsHoved.Active = true;
            if (i == 0) SjekkTips(f);
            faner.Velg(0);
            fraSystem.SelectedIndex = 0; Pump(500);
            faner.Velg(1); Pump(300);

            // Kundelogo (fra 1.82): dialogen som åpnes når rammen «Kundelogo her» klikkes
            using (var d = new LogoDialog(false) { StartPosition = FormStartPosition.Manual, Location = new Point(0, 0) })
            {
                d.Show(); Pump(500);
                Lagre(d, Path.Combine(ut, "logo_" + kode + ".png"));
                if (i == 0) SjekkTips(d);
                d.Close();
            }

            var status = new GitStatus { ErRepo = true, HarBruker = true, Gren = "main", SisteVersjon = "v1.22", Endringer = 7, RepoUrl = GitArkiv.StandardRepo };
            using (var d = new PushDialog(status) { StartPosition = FormStartPosition.Manual, Location = new Point(0, 0) })
            {
                d.Show(); Pump(500);
                Lagre(d, Path.Combine(ut, "pushdialog_" + kode + ".png"));
                if (i == 0) SjekkTips(d);
                d.Close();
            }
            var b = new BackupInfo { Fil = @"C:\Exsitec\Backup\F0001_20261025___095756.bak", Database = "F0001", Server = "SQLSRV", Tatt = new DateTime(2026, 10, 25, 9, 57, 56), Type = 1, Antall = 1, HarKontrollsum = true };
            using (var d = new GjenopprettDialog("F0001", "SQLSRV", b, true) { StartPosition = FormStartPosition.Manual, Location = new Point(0, 0) })
            {
                d.Show(); Pump(500);
                Lagre(d, Path.Combine(ut, "gjenopprett_" + kode + ".png"));
                if (i == 0) SjekkTips(d);
                d.Close();
            }
            // Se/Endre mapping for leverandører (henter fra M3 i eksempelet)
            var alleSteg = (List<StegDef>)typeof(HovedVindu).GetField("steg", BindingFlags.NonPublic | BindingFlags.Instance).GetValue(f);
            var lev = alleSteg.First(x => x.Id == "leverandorer");
            using (var d = new MappingVindu(lev, Path.Combine(Program.MappingMappe, lev.Fil), false, "") { StartPosition = FormStartPosition.Manual, Location = new Point(0, 0), Size = new Size(900, 640) })
            {
                d.Show(); Pump(500);
                Lagre(d, Path.Combine(ut, "mapping_" + kode + ".png"));
                if (i == 0) SjekkTips(d);
                d.Close();
            }
            // Feilvinduet med en oppdiktet feilfil (ingen kundedata): manglende landkoder i kodemappingen
            using (var d = new FeilVindu(Sprak.T("Feil – {0} – {1}", alleSteg.First(x => x.Id == "kunder").KnappTekst, "feil_kunder_20261029_065256.csv"), Eksempelfeil(alleSteg.First(x => x.Id == "kunder")))
                { StartPosition = FormStartPosition.Manual, Location = new Point(0, 0), Size = new Size(1100, 640) })
            {
                d.Show(); Pump(600);
                var g = (DataGridView)Alle(d).First(x => x.Name == "grupper");
                if (g.Rows.Count > 0) { g.CurrentCell = g.Rows[0].Cells["Feil"]; g.Rows[0].Selected = true; Pump(300); }
                Lagre(d, Path.Combine(ut, "feilvindu_" + kode + ".png"));
                if (i == 0) SjekkTips(d);
                d.Close();
            }
            // Fri Data Import (fra 1.51) med en oppdiktet kildedatabase: kunder fra en annen database til Actor, utlesing og importskript
            var tabeller = new List<string> { "Ac", "AcTr", "Actor", "Ctry", "Cur", "CustTr", "Ord", "OrdLn", "Prod", "Stc", "StcBal", "SupTr" };
            var valg = new DataImportValg
            {
                Tabell = "Actor", FraFil = false, Database = "Kunderegister", KildeTabell = "dbo.Kunde",
                Utlesing = "SELECT Kundenr, Navn, Adresse, Postnr, Poststed, Land\nFROM dbo.Kunde\nWHERE Aktiv = 1",
                Skript = "SELECT\n    k.Kundenr  AS CustNo,\n    k.Kundenr  AS ActNo,\n    k.Navn     AS Nm,\n    k.Adresse  AS Ad1,\n    k.Postnr   AS PNo,\n    k.Poststed AS PArea\nFROM #Kilde k"
            };
            using (var d = new DataImportVindu(valg, tabeller, new List<string> { "Kunderegister", "M3BE", "Lagerdata" }, true) { StartPosition = FormStartPosition.Manual, Location = new Point(0, 0), Size = new Size(1200, 780) })
            {
                d.HentTabell = t => Tuple.Create(new List<MaalKolonne> { new MaalKolonne { Navn = "ActNo", Type = "int" }, new MaalKolonne { Navn = "CustNo", Type = "int" }, new MaalKolonne { Navn = "Nm", Type = "nvarchar", Lengde = 50, Nullbar = true } }, 0L);
                d.HentKildeTabeller = db => new List<string> { "dbo.Kunde", "dbo.Leverandor", "dbo.Vare" };
                d.HentKildeKolonner = (db, t) => new List<string> { "Kundenr", "Navn", "Adresse", "Postnr", "Poststed", "Land", "Aktiv" };
                d.Show(); Pump(700);
                Lagre(d, Path.Combine(ut, "dataimport_" + kode + ".png"));
                if (i == 0) SjekkTips(d);
                d.Close();
            }
            // Prosjektvalget ved oppstart (fra 1.73), med Nytt prosjekt utfylt og «Kopier fra eksisterende» krysset av
            using (var d = new ProsjektVindu(args[0]) { StartPosition = FormStartPosition.Manual, Location = new Point(0, 0) })
            {
                d.Show(); Pump(500);
                var alle = Alle(d).ToList();
                ((TextBox)alle.First(x => x.Name == "tbNytt")).Text = "Ny kunde AS";
                ((CheckBox)alle.First(x => x.Name == "cbKopierFra")).Checked = true;
                var info = alle.First(x => x.Name == "lblInfo");
                info.Text = info.Text.Replace(Prosjekter.Mappe(args[0]), @"C:\Exsitec\Konverteringsfabrikken\Prosjekter");
                Pump(400);
                Lagre(d, Path.Combine(ut, "prosjekt_" + kode + ".png"));
                if (i == 0) SjekkTips(d);
                d.Close();
            }
            Console.WriteLine("OK " + kode);
        }
        // Tilbake til norsk, så programmappens innstillinger står som før
        bytt.Invoke(f, new object[] { 0 });
        f.Close();
        Pump(300);

        // Fra 1.105: eget Fra system (On Property) – Tilkobling og Import, der navnet står i stedet for M3
        string eget = Path.Combine(args[0], Prosjekter.MappeNavn, "Eksempel On Property");
        if (Directory.Exists(eget))
        {
            string forrigeProsjekt = Program.ProsjektMappe;
            Program.ProsjektMappe = eget;
            foreach (var kode in Sprak.Koder)
            {
                var egetInn = Innstillinger.Les(Program.KonfigFil);
                egetInn.Sprak = kode;
                egetInn.LagreSprak(Program.KonfigFil);
                var g = new HovedVindu { StartPosition = FormStartPosition.Manual, Location = new Point(0, 0), Size = new Size(1560, 860) };
                g.Show(); Pump(1500);
                foreach (var loggNavn in new[] { "loggBoks", "loggBoks2" })
                {
                    var lf = typeof(HovedVindu).GetField(loggNavn, BindingFlags.NonPublic | BindingFlags.Instance);
                    var logg = lf == null ? null : lf.GetValue(g) as TextBox;
                    if (logg == null) continue;
                    logg.Clear();
                    logg.AppendText("10:15:02 " + Sprak.T("INFO").PadRight(5) + " " + Sprak.T("Lastet {0} steg og {1} avstemmingskontroller fra mapping-mappen", 13, 12) + Environment.NewLine);
                    logg.AppendText("10:15:02 " + Sprak.T("INFO").PadRight(5) + " " + Sprak.T("Konverteringsfabrikken {0} startet. Loggfil: {1}", Versjon.Nummer, @"C:\Exsitec\Konverteringsfabrikken\Prosjekter\Eksempel On Property\logg\KF_20261202_101502.log") + Environment.NewLine);
                }
                var fanerG = (NxtFaner)typeof(HovedVindu).GetField("faner", BindingFlags.NonPublic | BindingFlags.Instance).GetValue(g);
                var tipsG = (ToolTip)typeof(HovedVindu).GetField("tips", BindingFlags.NonPublic | BindingFlags.Instance).GetValue(g);
                tipsG.Active = false;
                fanerG.Velg(0); Pump(500);
                Lagre(g, Path.Combine(ut, "tilkobling_eget_" + kode + ".png"));
                fanerG.Velg(1); Pump(500);
                Lagre(g, Path.Combine(ut, "import_eget_" + kode + ".png"));
                tipsG.Active = true;
                g.Close(); Pump(300);
                Console.WriteLine("OK eget Fra system " + kode);
            }
            Program.ProsjektMappe = forrigeProsjekt;
            Sprak.Kildesystem = null;
        }
        if (manglerTips.Count > 0)
        {
            foreach (var m in manglerTips.Distinct()) Console.WriteLine("MANGLER VERKTØYTIPS: " + m);
            return 2;
        }
        Console.WriteLine("Verktøytips: alle knapper, avkrysningsbokser og felt har verktøytips");
        return 0;
    }

    /// <summary>En oppdiktet feilfil for kunder: fire landkoder som mangler i land.csv. Navn og adresser er laget for eksempelet.</summary>
    static FeilRapport Eksempelfeil(StegDef kunder)
    {
        var kilde = new System.Data.DataTable();
        foreach (var k in new[] { "OKCONO", "OKCUNO", "OKCUNM", "OKCUA1", "OKCUA4", "OKCSCD", "OKPHNO", "OKCUCD" }) kilde.Columns.Add(k);
        var rader = new[]
        {
            new[] { "100", "20417", "Trattoria Esempio Srl", "Via Inventata 12", "Milano", "IT", "+39 02 0000001", "EUR" },
            new[] { "100", "20533", "Ferramenta Prova SpA", "Corso Fittizio 4", "Torino", "IT", "+39 011 000002", "EUR" },
            new[] { "100", "20871", "Cantina Modello", "Piazza Campione 1", "Verona", "IT", "+39 045 000003", "EUR" },
            new[] { "100", "21004", "Ejemplo Maderas SL", "Calle Ficticia 8", "Valencia", "ES", "+34 96 0000004", "EUR" },
            new[] { "100", "21150", "Muestra Logística SA", "Avenida Prueba 21", "Sevilla", "ES", "+34 95 0000005", "EUR" },
            new[] { "100", "21388", "Przykład Drewno Sp. z o.o.", "ul. Testowa 3", "Gdańsk", "PL", "+48 58 0000006", "PLN" },
            new[] { "100", "21402", "Pavyzdys UAB", "Bandomoji g. 7", "Kaunas", "LT", "+370 37 000007", "EUR" },
        };
        foreach (var r in rader) kilde.Rows.Add(r);
        string mappe = Path.Combine(Path.GetTempPath(), "kf_skjermbilder_feil_" + Sprak.Kode);
        Directory.CreateDirectory(mappe);
        string forrige = Logg.Mappe;
        Logg.Mappe = mappe;
        string sti;
        try
        {
            using (var ff = new FeilFil("kunder"))
            using (var rd = kilde.CreateDataReader())
            {
                int n = 0;
                while (rd.Read())
                {
                    n += 4127;
                    ff.Skriv(n, "OKCUNO=" + rd.GetString(1), Sprak.T("Verdien '{0}' finnes ikke i kodemapping {1}.csv", rd.GetString(5), "land"), "OKCSCD → CountryNo", rd);
                }
                sti = ff.Sti;
            }
        }
        finally { Logg.Mappe = forrige; }
        var rapport = FeilRapport.Les(sti);
        rapport.MappedeForst(kunder);
        return rapport;
    }

    static readonly List<string> manglerTips = new List<string>();

    /// <summary>Fra 1.49: alle knapper, avkrysningsbokser, felt, nedtrekkslister og fanelinjen skal ha verktøytips
    /// (fra feltet «tips» i vinduet). Loggen (skrivebeskyttet tekst) og tabeller er unntatt.</summary>
    static void SjekkTips(Form f)
    {
        var felt = f.GetType().GetField("tips", BindingFlags.NonPublic | BindingFlags.Instance);
        var tips = felt == null ? null : (ToolTip)felt.GetValue(f);
        foreach (var c in Alle(f))
        {
            bool skal = c is ButtonBase || c is ComboBox || c is NumericUpDown || c is NxtFaner
                        || (c is TextBoxBase && !((TextBoxBase)c).ReadOnly && !(c.Parent is NumericUpDown) && !(c.Parent != null && c.Parent.Parent is NumericUpDown));
            if (!skal) continue;
            string t = tips == null ? "" : tips.GetToolTip(c);
            if (string.IsNullOrEmpty(t))
                manglerTips.Add(f.GetType().Name + ": " + c.GetType().Name + " «" + (string.IsNullOrEmpty(c.Text) ? c.Name : c.Text.Replace("\r\n", " ")) + "»");
        }
    }

    static void Pump(int ms)
    {
        var slutt = DateTime.Now.AddMilliseconds(ms);
        while (DateTime.Now < slutt) { Application.DoEvents(); System.Threading.Thread.Sleep(20); }
    }

    /// <summary>Tegner klientflaten av vinduet til PNG. I Linux (mono under xvfb) tegner DrawToBitmap ikke barnekontrollene,
    /// så der tas bildet av skjermen med ImageMagick (import).</summary>
    static void Lagre(Form f, string fil)
    {
        if (Environment.OSVersion.Platform == PlatformID.Unix)
        {
            f.Activate(); f.BringToFront(); Pump(400);
            var p = f.PointToScreen(Point.Empty);
            var psi = new System.Diagnostics.ProcessStartInfo("import", string.Format("-window root -crop {0}x{1}+{2}+{3} +repage \"{4}\"", f.ClientSize.Width, f.ClientSize.Height, p.X, p.Y, fil)) { UseShellExecute = false };
            using (var pr = System.Diagnostics.Process.Start(psi)) pr.WaitForExit();
            return;
        }
        var hele = new Bitmap(f.Width, f.Height);
        f.DrawToBitmap(hele, new Rectangle(0, 0, f.Width, f.Height));
        var o = Klientstart(f);
        using (var klient = new Bitmap(f.ClientSize.Width, f.ClientSize.Height))
        {
            using (var g = Graphics.FromImage(klient)) g.DrawImage(hele, new Rectangle(0, 0, klient.Width, klient.Height), new Rectangle(o.X, o.Y, klient.Width, klient.Height), GraphicsUnit.Pixel);
            klient.Save(fil, ImageFormat.Png);
        }
        hele.Dispose();
    }

    /// <summary>Hvor klientflaten begynner i bildet fra DrawToBitmap (rammen og tittellinjen tas med på Windows, ikke i mono).</summary>
    static Point Klientstart(Form f)
    {
        var p = f.PointToScreen(Point.Empty);
        int x = p.X - f.Location.X, y = p.Y - f.Location.Y;
        if (x < 0 || y < 0 || x > 40 || y > 60) return Point.Empty;
        return new Point(x, y);
    }

    static IEnumerable<Control> Alle(Control c)
    {
        foreach (Control b in c.Controls)
        {
            yield return b;
            foreach (var bb in Alle(b)) yield return bb;
        }
    }

    /// <summary>JSON med bredde, høyde og rektangel (x, y, b, h) for hver nummererte del, i klientkoordinater.</summary>
    static string Plasseringer(Form f, string[] bare)
    {
        var sb = new StringBuilder();
        sb.Append("{\"bredde\":").Append(f.ClientSize.Width).Append(",\"hoyde\":").Append(f.ClientSize.Height).Append(",\"deler\":{");
        var alle = Alle(f).ToList();
        bool forste = true;
        foreach (var m in Merker)
        {
            if (bare != null && !bare.Contains(m[0])) continue;
            // Fil/SQL vises på raden for kunder, som henter fra fil i eksempelet
            var c = alle.FirstOrDefault(x => x.Name == m[1] && x.Visible && (m[1] != "kilde" || (x.Parent != null && x.Parent.Name == "rad_kunder")));
            if (c == null) { Console.WriteLine("Mangler " + m[1]); continue; }
            var r = f.RectangleToClient(c.Parent.RectangleToScreen(c.Bounds));
            // Fanelinjen: bare området fanene dekker
            var fl = c as NxtFaner;
            if (fl != null && fl.Antall > 0) r = f.RectangleToClient(fl.RectangleToScreen(Rectangle.Union(fl.Felt(0), fl.Felt(fl.Antall - 1))));
            // Knapperader: bare området knappene dekker
            if (c is FlowLayoutPanel && c.Controls.Count > 0)
            {
                var barn = c.Controls.Cast<Control>().Where(x => x.Visible).Select(x => f.RectangleToClient(c.RectangleToScreen(x.Bounds))).ToList();
                r = barn.Aggregate(Rectangle.Union);
            }
            if (!forste) sb.Append(',');
            forste = false;
            sb.AppendFormat("\"{0}\":[{1},{2},{3},{4}]", m[0], r.X, r.Y, r.Width, r.Height);
        }
        sb.Append("}}");
        return sb.ToString();
    }
}
