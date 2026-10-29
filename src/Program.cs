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
            Application.Run(new HovedVindu());
        }
    }
}
