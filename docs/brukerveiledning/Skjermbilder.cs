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
        new[] { "1", "lblPush" }, new[] { "2", "innSkap" }, new[] { "3", "knapper" }, new[] { "4", "cbProve" },
        new[] { "5", "cbTriggere" }, new[] { "6", "veiledning" }, new[] { "7", "github" }, new[] { "8", "sitat" },
        new[] { "9", "steg" }, new[] { "10", "vis" }, new[] { "11", "status" }, new[] { "12", "bunn" }, new[] { "13", "tv" },
        new[] { "14", "cbSprak" }, new[] { "15", "kilde" }, new[] { "16", "mapping" }
    };

    [STAThread]
    public static int Main(string[] args)
    {
        Program.Rot = args[0];
        string ut = args[1];
        Directory.CreateDirectory(ut);
        Logg.Start(Path.Combine(Path.GetTempPath(), "kf_skjermbilder_logg"));
        Application.EnableVisualStyles();

        var f = new HovedVindu { StartPosition = FormStartPosition.Manual, Location = new Point(0, 0), Size = new Size(1280, 860) };
        f.Show();
        Pump(1500);
        var bytt = typeof(HovedVindu).GetMethod("ByttSprak", BindingFlags.NonPublic | BindingFlags.Instance);
        for (int i = 0; i < Sprak.Koder.Length; i++)
        {
            if (i > 0) { bytt.Invoke(f, new object[] { i }); Pump(1200); }
            string kode = Sprak.Koder[i];
            if (Sprak.Kode != kode) { Console.WriteLine("FEIL: språket ble ikke byttet til " + kode); return 1; }
            // Aktivitetsvinduet viser oppstartslinjene på språket som vises
            var logg = (TextBox)typeof(HovedVindu).GetField("loggBoks", BindingFlags.NonPublic | BindingFlags.Instance).GetValue(f);
            logg.Clear();
            logg.AppendText("10:15:02 " + Sprak.T("INFO").PadRight(5) + " " + Sprak.T("Lastet {0} steg og {1} avstemmingskontroller fra mapping-mappen", 13, 12) + Environment.NewLine);
            logg.AppendText("10:15:02 " + Sprak.T("INFO").PadRight(5) + " " + Sprak.T("Konverteringsfabrikken {0} startet. Loggfil: {1}", Versjon.Nummer, @"C:\Exsitec\Konverteringsfabrikken\logg\KF_20261026_101502.log") + Environment.NewLine);
            logg.AppendText("10:15:40 OK    " + Sprak.T("M3: database {0}, {1:N0} kunder i firma {2}", "M3BE", 1834, 100) + Environment.NewLine);
            logg.AppendText("10:15:40 OK    " + Sprak.T("Visma Business: database {0}", "F0001") + Environment.NewLine);
            Pump(300);
            Lagre(f, Path.Combine(ut, "vindu_" + kode + ".png"));
            File.WriteAllText(Path.Combine(ut, "vindu_" + kode + ".json"), Plasseringer(f), Encoding.UTF8);

            var status = new GitStatus { ErRepo = true, HarBruker = true, Gren = "main", SisteVersjon = "v1.22", Endringer = 7, RepoUrl = GitArkiv.StandardRepo };
            using (var d = new PushDialog(status) { StartPosition = FormStartPosition.Manual, Location = new Point(0, 0) })
            {
                d.Show(); Pump(500);
                Lagre(d, Path.Combine(ut, "pushdialog_" + kode + ".png"));
                d.Close();
            }
            var b = new BackupInfo { Fil = @"C:\Exsitec\Backup\F0001_20261025___095756.bak", Database = "F0001", Server = "SQLSRV", Tatt = new DateTime(2026, 10, 25, 9, 57, 56), Type = 1, Antall = 1, HarKontrollsum = true };
            using (var d = new GjenopprettDialog("F0001", "SQLSRV", b, true) { StartPosition = FormStartPosition.Manual, Location = new Point(0, 0) })
            {
                d.Show(); Pump(500);
                Lagre(d, Path.Combine(ut, "gjenopprett_" + kode + ".png"));
                d.Close();
            }
            // Se/Endre mapping for leverandører (henter fra M3 i eksempelet)
            var alleSteg = (List<StegDef>)typeof(HovedVindu).GetField("steg", BindingFlags.NonPublic | BindingFlags.Instance).GetValue(f);
            var lev = alleSteg.First(x => x.Id == "leverandorer");
            using (var d = new MappingVindu(lev, Path.Combine(Program.MappingMappe, lev.Fil), false, "") { StartPosition = FormStartPosition.Manual, Location = new Point(0, 0), Size = new Size(900, 640) })
            {
                d.Show(); Pump(500);
                Lagre(d, Path.Combine(ut, "mapping_" + kode + ".png"));
                d.Close();
            }
            Console.WriteLine("OK " + kode);
        }
        // Tilbake til norsk, så programmappens innstillinger står som før
        bytt.Invoke(f, new object[] { 0 });
        f.Close();
        return 0;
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
    static string Plasseringer(Form f)
    {
        var sb = new StringBuilder();
        sb.Append("{\"bredde\":").Append(f.ClientSize.Width).Append(",\"hoyde\":").Append(f.ClientSize.Height).Append(",\"deler\":{");
        var alle = Alle(f).ToList();
        bool forste = true;
        foreach (var m in Merker)
        {
            // Fil/SQL vises på raden for kunder, som henter fra fil i eksempelet
            var c = alle.FirstOrDefault(x => x.Name == m[1] && x.Visible && (m[1] != "kilde" || (x.Parent != null && x.Parent.Name == "rad_kunder")));
            if (c == null) { Console.WriteLine("Mangler " + m[1]); continue; }
            var r = f.RectangleToClient(c.Parent.RectangleToScreen(c.Bounds));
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
