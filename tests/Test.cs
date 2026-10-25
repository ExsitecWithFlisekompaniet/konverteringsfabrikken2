using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Konverteringsfabrikken;

public static class Test
{
    static int feil = 0;
    static void Er(object faktisk, object forventet, string hva)
    {
        bool ok = Equals(faktisk, forventet) || (faktisk != null && forventet != null && faktisk.ToString() == forventet.ToString());
        Console.WriteLine("{0} {1}: {2}{3}", ok ? "OK  " : "FEIL", hva, faktisk, ok ? "" : " (forventet " + forventet + ")");
        if (!ok) feil++;
    }
    static void Kaster(Action a, string hva)
    {
        try { a(); Console.WriteLine("FEIL {0}: kastet ikke", hva); feil++; }
        catch (Exception ex) { Console.WriteLine("OK   {0}: {1}", hva, ex.Message); }
    }

    public static int Main(string[] args)
    {
        string rot = args[0];
        Program.Rot = rot;
        var inn = Innstillinger.Les(Path.Combine(rot, "konfig", "innstillinger.json"));
        Er(inn.Firma, 100, "innstillinger Firma");
        Er(inn.Nummerserier.Count, 5, "nummerserier");
        Er(inn.Serie("innkjop").BeholdTall, false, "innkjop BeholdTall");

        var f = new List<string>();
        var steg = MappingLaster.LesSteg(Path.Combine(rot, "mapping"), f);
        var av = MappingLaster.LesAvstemming(Path.Combine(rot, "mapping"), f);
        Er(f.Count, 0, "JSON-feil");
        foreach (var x in f) Console.WriteLine("   " + x);
        Er(steg.Count, 13, "antall steg");
        Er(steg[0].Id, "kontoplan", "første steg");
        Er(steg.Last().Id, "leverandorreskontro", "siste steg");
        Er(steg.All(s => s.ErAktiv), true, "alle aktive");
        Er(steg.First(s => s.Id == "hovedbok").KunHvisTom, true, "hovedbok KunHvisTom");
        Er(steg.First(s => s.Id == "kunder").Kolonner.Count, 13, "kunder kolonner");
        Er(av.Kontroller.Count, 12, "avstemmingskontroller");

        // Kopier kodemapping til temp så nummerkart ikke skrives i leveransen
        string tmp = Path.Combine(Path.GetTempPath(), "kftest_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tmp);
        foreach (var fil in Directory.GetFiles(Path.Combine(rot, "kodemapping"))) File.Copy(fil, Path.Combine(tmp, Path.GetFileName(fil)));
        var tf = new Transformasjoner(tmp, inn);

        Er(tf.Bruk("  ABC  ", "trim"), "ABC", "trim");
        Er(tf.Bruk("10", "trim|lookup:betalingsbetingelser"), "1", "lookup betaling");
        Er(tf.Bruk("99", "trim|lookup:betalingsbetingelser"), "1", "lookup betaling * standard");
        Er(tf.Bruk("NOK", "trim|lookup:valuta"), "578", "lookup valuta ISO");
        Er(tf.Bruk("NO987654321MVA", "siffer|left:9"), "987654321", "siffer orgnr");
        Kaster(() => tf.Bruk("XYZ", "lookup:valuta"), "lookup uten treff kaster");
        Er(tf.Bruk("3000 ", "trim|lookupellersamme:konto|int"), 3000, "konto ellersamme int");
        Er(tf.Bruk(20240131m, "date"), 20240131, "dato fra decimal");
        Er(tf.Bruk(0, "date"), 0, "dato 0");
        Kaster(() => tf.Bruk(20241399, "date"), "ugyldig dato kaster");
        Er(tf.Bruk("1 234,50", "decimal"), 1234.50m, "desimal med komma");
        Er(tf.Bruk(-15.5m, "negate"), 15.5m, "negate");
        Er(tf.Bruk("Abcdefgh", "left:3"), "Abc", "left");
        Er(tf.Bruk("", "default:X"), "X", "default");
        Er(tf.Bruk(DBNull.Value, "trim|nullhvistom"), null, "nullhvistom");
        Kaster(() => tf.Bruk("a", "finnesikke"), "ukjent transformasjon kaster");

        Er(tf.Bruk("10023", "trim|nummer:kunde"), 10023, "kunde rent tall beholdes");
        Er(tf.Bruk("K-77", "trim|nummer:kunde"), 900000, "kunde med bokstav får nytt");
        Er(tf.Bruk("K-78", "trim|nummer:kunde"), 900001, "neste nye kunde");
        Er(tf.Bruk("K-77", "trim|nummer:kunde"), 900000, "samme kunde samme nummer");
        Er(tf.Bruk("950000", "trim|nummer:kunde"), 900002, "tall over serien får nytt");
        Er(tf.Bruk("123", "trim|nummer:innkjop"), 9500000, "innkjop beholder ikke tall");
        tf.LagreNummerkart();
        var tf2 = new Transformasjoner(tmp, inn);
        Er(tf2.Bruk("K-78", "nummer:kunde"), 900001, "nummerkart lest fra fil");
        Er(tf2.Bruk("K-99", "nummer:kunde"), 900003, "ny etter innlesing hopper over brukte");
        Er(tf2.Bruk("123", "nummer:innkjop"), 9500000, "innkjop fra fil");
        Console.WriteLine(File.ReadAllText(Path.Combine(tmp, "nummerkart_kunde.csv")));

        var intKol = new MaalKolonne { Navn = "CustNo", Type = "int" };
        var txtKol = new MaalKolonne { Navn = "Nm", Type = "nvarchar", Lengde = 5 };
        var datoKol = new MaalKolonne { Navn = "D", Type = "datetime", Nullbar = false };
        bool kuttet;
        Er(Motor.TilMaal("42", intKol, out kuttet), 42, "TilMaal int");
        Kaster(() => Motor.TilMaal(1.5m, intKol, out kuttet), "TilMaal int med desimal kaster");
        Er(Motor.TilMaal("Exsitec AS", txtKol, out kuttet), "Exsit", "TilMaal kutter tekst");
        Er(kuttet, true, "kuttet-flagg");
        Er(Motor.TilMaal(null, intKol, out kuttet), 0, "TilMaal null til påkrevd int");
        Er(Motor.TilMaal(20240131, datoKol, out kuttet), new DateTime(2024, 1, 31), "TilMaal dato");
        Er(Motor.Sitér("dbo.Actor"), "[dbo].[Actor]", "sitering");

        var motor = new Motor(inn, tf);
        Er(motor.ByttTokens("SELECT * FROM {M3}OCUSMA"), "SELECT * FROM [MVXJDTA].OCUSMA", "M3-skjema");

        Directory.Delete(tmp, true);
        // SQL-pålogging: tilkoblingsstrenger, kryptert passord og eldre innstillingsfiler
        Er(inn.SqlLogin, "sa", "SQL-login fra innstillinger");
        var t = new Innstillinger { SqlInstans = "SQLSRV\\INST", M3Database = "M3BE", VbDatabase = "F0001", SqlLogin = "kf", SqlPassord = "hemmelig;=1" };
        var m3 = new System.Data.SqlClient.SqlConnectionStringBuilder(t.M3Tilkobling());
        Er(m3.DataSource + "|" + m3.InitialCatalog + "|" + m3.UserID + "|" + m3.Password + "|" + m3.IntegratedSecurity, "SQLSRV\\INST|M3BE|kf|hemmelig;=1|False", "M3-tilkobling med SQL-login");
        var vb = new System.Data.SqlClient.SqlConnectionStringBuilder(t.VbTilkobling());
        Er(vb.DataSource + "|" + vb.InitialCatalog + "|" + vb.UserID, "SQLSRV\\INST|F0001|kf", "VB-tilkobling med samme instans og login");
        Kaster(() => new Innstillinger { SqlInstans = "x", M3Database = "y", SqlLogin = "" }.M3Tilkobling(), "mangler SQL-login");
        string tmpKf = Path.Combine(Path.GetTempPath(), "kf_test_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tmpKf);
        try
        {
            string fil = Path.Combine(tmpKf, "innstillinger.json");
            t.Lagre(fil);
            Er(File.ReadAllText(fil).Contains("hemmelig"), false, "passord ikke i klartekst på disk");
            var lest = Innstillinger.Les(fil);
            Er(lest.SqlPassord, "hemmelig;=1", "passord dekryptert ved innlesing");
            File.WriteAllText(fil, "{\"M3Tilkobling\":\"Server=GAMMEL;Database=M3X;User ID=sa1;Password=p\",\"VbTilkobling\":\"Server=VBGAMMEL;Database=F0002;Integrated Security=true\"}");
            var gml = Innstillinger.Les(fil);
            Er(gml.SqlInstans + "|" + gml.M3Database + "|" + gml.VbDatabase + "|" + gml.SqlLogin, "VBGAMMEL|M3X|F0002|sa1", "eldre tilkoblingsstrenger hentes inn");
            Er(new Innstillinger().SqlLogin, "sa", "SQL-login er sa som standard");
        }
        finally { Directory.Delete(tmpKf, true); }

        // GitHub-arkivering: versjoner, adresse og filer som aldri skal sendes (krever ikke Git)
        Er(GitArkiv.NesteVersjon(null), "v1.0", "første versjon");
        Er(GitArkiv.NesteVersjon("v1.0"), "v1.1", "neste versjon");
        Er(GitArkiv.NesteVersjon("v1.2.9"), "v1.2.10", "neste versjon med tre ledd");
        Er(GitArkiv.GyldigVersjon("1.0"), false, "versjon uten v avvises");
        Er(GitArkiv.SjekkRepoUrl(GitArkiv.StandardRepo), null, "standardadressen er gyldig");
        Er(GitArkiv.SjekkRepoUrl("https://github.com/ExsitecWithFlisekompaniet/konverteringsfabrikken"), null, "adresse uten .git er gyldig");
        Er(GitArkiv.SjekkRepoUrl("https://bruker:token@github.com/a/b.git") != null, true, "adresse med token avvises");
        Er(GitArkiv.SjekkRepoUrl("https://gitlab.com/a/b") != null, true, "annen vert avvises");
        Er(GitArkiv.ErForbudt("logg/KF_20261024_085151.log"), true, "logg sendes ikke");
        Er(GitArkiv.ErForbudt("konfig/innstillinger.json"), true, "innstillinger sendes ikke");
        Er(GitArkiv.ErForbudt("konfig/innstillinger.eksempel.json"), false, "eksempelinnstillinger sendes");
        Er(GitArkiv.ErForbudt("kodemapping/nummerkart_kunde.csv"), true, "nummerkart sendes ikke");
        Er(GitArkiv.ErForbudt("kodemapping/valuta.csv"), false, "kodemapping sendes");
        Er(GitArkiv.ErForbudt("Konverteringsfabrikken.exe"), true, "exe sendes ikke");
        Er(GitArkiv.ErForbudt("src/GitHub.cs"), false, "kildekode sendes");
        Er(GitArkiv.Siter("v1.0: Rettet \"avstemming\" i C:\\Mappe\\"), "\"v1.0: Rettet \\\"avstemming\\\" i C:\\Mappe\\\\\"", "argument med mellomrom og anførselstegn");

        // Slå steg av og på: bare "Aktiv" endres i mapping-filen
        string tmpMap = Path.Combine(Path.GetTempPath(), "kf_map_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tmpMap);
        try
        {
            string kilde = Path.Combine(rot, "mapping", steg[0].Fil);
            string kopi = Path.Combine(tmpMap, steg[0].Fil);
            File.Copy(kilde, kopi);
            MappingLaster.SettAktiv(kopi, false);
            var f2 = new List<string>();
            var lest = MappingLaster.LesSteg(tmpMap, f2);
            Er(lest.Count == 1 && !lest[0].ErAktiv && f2.Count == 0, true, "steg deaktivert i fil");
            MappingLaster.SettAktiv(kopi, true);
            Er(File.ReadAllText(kopi), File.ReadAllText(kilde), "aktivert igjen gir identisk fil");
            File.WriteAllText(kopi, "{\n  \"Id\": \"x\",\n  \"Knapp\": \"X\"\n}");
            MappingLaster.SettAktiv(kopi, false);
            Er(MappingLaster.LesSteg(tmpMap, f2)[0].ErAktiv, false, "Aktiv legges til når den mangler");
        }
        finally { Directory.Delete(tmpMap, true); }

        // Dagens sitat: lest fra konfig\sitater.txt, aldri det samme to ganger på rad
        var sitater = Sitater.Les(Path.Combine(rot, "konfig", "sitater.txt"));
        Er(sitater.Count >= 20 && sitater.All(x => x.Tekst.Length > 0 && x.Hvem.Length > 0), true, "sitater lest");
        string husk = Path.Combine(Path.GetTempPath(), "kf_sitat_" + Guid.NewGuid().ToString("N") + ".txt");
        try
        {
            var tilf = new Random(1);
            bool likt = false;
            string forrige = null;
            for (int n = 0; n < 50; n++) { var v = Sitater.Velg(sitater, husk, tilf); if (v.Tekst == forrige) likt = true; forrige = v.Tekst; }
            Er(likt, false, "nytt sitat hver gang");
            Er(Sitater.Velg(new List<Sitater.Sitat>(), husk, tilf) == null, true, "ingen sitater gir tomt felt");
        }
        finally { File.Delete(husk); }

        // Gjenoppretting: tilkobling til master og lokal/ekstern SQL-instans
        var mt = new System.Data.SqlClient.SqlConnectionStringBuilder(new Innstillinger { SqlInstans = "localhost", VbDatabase = "F0001", SqlLogin = "sa", SqlPassord = "x" }.MasterTilkobling());
        Er(mt.InitialCatalog + "|" + mt.DataSource, "master|localhost", "gjenoppretting kobler til master");
        Er(Motor.ErLokalInstans("localhost"), true, "localhost er lokal");
        Er(Motor.ErLokalInstans(".\\SQLEXPRESS"), true, "punktum med instans er lokal");
        Er(Motor.ErLokalInstans("(local)"), true, "(local) er lokal");
        Er(Motor.ErLokalInstans(Environment.MachineName + "\\INST"), true, "maskinnavnet er lokal");
        Er(Motor.ErLokalInstans("SQLSRV01\\INST"), false, "annen server er ikke lokal");
        Er(Motor.ErLokalInstans("tcp:10.0.0.5,1433"), false, "IP-adresse er ikke lokal");

        Console.WriteLine(feil == 0 ? "\nALLE TESTER OK" : "\n" + feil + " TESTER FEILET");
        return feil;
    }
}
