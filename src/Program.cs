using System;
using System.IO;
using System.Windows.Forms;

namespace Konverteringsfabrikken
{
    internal static class Program
    {
        /// <summary>Programmappen (der exe-filen ligger): kode, fonter, brukerveiledninger, sitater, feltnavn og malen for nye prosjekter.</summary>
        public static string Rot;
        /// <summary>Mappen til prosjektet som er åpent (fra 1.73), f.eks. Prosjekter\Flisekompaniet. Alt programmet lagrer, havner her.
        /// Er det null (testene), brukes programmappen som før 1.73.</summary>
        public static string ProsjektMappe;
        public static string ProsjektNavn { get { return ProsjektMappe == null ? null : Path.GetFileName(ProsjektMappe.TrimEnd('\\', '/')); } }
        private static string Base { get { return ProsjektMappe ?? Rot; } }
        public static string KonfigFil { get { return Path.Combine(Base, "konfig", "innstillinger.json"); } }
        public static string MappingMappe { get { return Path.Combine(Base, "mapping"); } }
        public static string KodeMappe { get { return Path.Combine(Base, "kodemapping"); } }
        public static string LoggMappe { get { return Path.Combine(Base, "logg"); } }
        /// <summary>Kundefiler-mappen i prosjektet. Filvelgeren ved import fra fil starter alltid her.</summary>
        public static string KundefilMappe { get { return Path.Combine(Base, Prosjekter.KundefilerNavn); } }
        /// <summary>Backup-mappen i prosjektet (fra 1.75). Null uten prosjekt (testene), da gjelder BackupMappe i innstillingene som før.</summary>
        public static string BackupMappe { get { return ProsjektMappe == null ? null : Path.Combine(ProsjektMappe, Prosjekter.BackupNavn); } }

        [STAThread]
        private static void Main()
        {
            Rot = AppDomain.CurrentDomain.BaseDirectory;
            // Logg fra oppstarten (før et prosjekt er valgt) havner i logg\ i programmappen
            Logg.Start(LoggMappe);
            Tema.LastFonter(Path.Combine(Rot, "fonter"));
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.ThreadException += (s, e) => { Logg.Feil(e.Exception.ToString()); MessageBox.Show(e.Exception.Message, "Feil", MessageBoxButtons.OK, MessageBoxIcon.Error); };
            // Fra 1.61: feil under oppstart (før vinduet vises) logges og vises i stedet for at programmet bare lukker seg
            AppDomain.CurrentDomain.UnhandledException += (s, e) => { try { Logg.Feil(e.ExceptionObject.ToString()); } catch (Exception) { } };

            // Fra 1.73: oppsettet fra før prosjektene flyttes automatisk inn i prosjektet Flisekompaniet ved første oppstart
            if (Prosjekter.HarGammeltOppsett(Rot))
            {
                try { Prosjekter.FlyttGammeltOppsett(Rot, Prosjekter.ForsteProsjekt, Logg.Info); Prosjekter.LagreSist(Rot, Prosjekter.ForsteProsjekt); }
                catch (Exception ex)
                {
                    Logg.Feil(ex.ToString());
                    MessageBox.Show(Sprak.T("Prosjektet kunne ikke lages: {0}", ex.Message), "Konverteringsfabrikken", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }

            // Fra 1.73: velg prosjekt først. «Bytt prosjekt» i hovedvinduet lukker det og viser prosjektvalget igjen.
            while (true)
            {
                Sprak.Sett(Prosjekter.DialogSprak(Rot));
                Sprak.Kildesystem = null;   // prosjektvalget viser M3 som valg (fra 1.102)
                string mappe;
                using (var d = new ProsjektVindu(Rot))
                {
                    if (d.ShowDialog() != DialogResult.OK || d.ValgtMappe == null) return;
                    mappe = d.ValgtMappe;
                }
                ProsjektMappe = mappe;
                Prosjekter.LagreSist(Rot, ProsjektNavn);
                Directory.CreateDirectory(KundefilMappe);
                Directory.CreateDirectory(BackupMappe);
                Logg.Start(LoggMappe);

                HovedVindu vindu;
                try { vindu = new HovedVindu(); }
                catch (Exception ex)
                {
                    try { Logg.Feil(ex.ToString()); } catch (Exception) { }
                    MessageBox.Show(ex.ToString(), "Konverteringsfabrikken", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                Application.Run(vindu);
                if (!vindu.ByttProsjekt) return;
                ProsjektMappe = null;
                Logg.Start(LoggMappe);
            }
        }
    }
}
