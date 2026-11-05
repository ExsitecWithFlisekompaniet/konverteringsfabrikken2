using System;
using System.IO;
using System.Windows.Forms;

namespace Konverteringsfabrikken
{
    internal static class Program
    {
        public static string Rot;
        public static string KonfigFil { get { return Path.Combine(Rot, "konfig", "innstillinger.json"); } }
        public static string MappingMappe { get { return Path.Combine(Rot, "mapping"); } }
        public static string KodeMappe { get { return Path.Combine(Rot, "kodemapping"); } }
        public static string LoggMappe { get { return Path.Combine(Rot, "logg"); } }

        [STAThread]
        private static void Main()
        {
            Rot = AppDomain.CurrentDomain.BaseDirectory;
            Logg.Start(LoggMappe);
            Tema.LastFonter(Path.Combine(Rot, "fonter"));
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.ThreadException += (s, e) => { Logg.Feil(e.Exception.ToString()); MessageBox.Show(e.Exception.Message, "Feil", MessageBoxButtons.OK, MessageBoxIcon.Error); };
            // Fra 1.61: feil under oppstart (før vinduet vises) logges og vises i stedet for at programmet bare lukker seg
            AppDomain.CurrentDomain.UnhandledException += (s, e) => { try { Logg.Feil(e.ExceptionObject.ToString()); } catch (Exception) { } };
            HovedVindu vindu;
            try { vindu = new HovedVindu(); }
            catch (Exception ex)
            {
                try { Logg.Feil(ex.ToString()); } catch (Exception) { }
                MessageBox.Show(ex.ToString(), "Konverteringsfabrikken", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            Application.Run(vindu);
        }
    }
}
