using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Drawing;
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

    /// <summary>Import fra fil i stedet for M3: CSV, Excel, valget Fil/SQL i innstillingene og kilden motoren åpner.</summary>
    static void TestFilKilde(List<StegDef> steg)
    {
        string mappe = Path.Combine(Path.GetTempPath(), "kf_fil_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(mappe);
        try
        {
            // CSV: semikolon, anførselstegn, linjeskift i felt, tomme rader, BOM
            string csv = Path.Combine(mappe, "kunder.csv");
            File.WriteAllText(csv, "OKCUNO;OKCUNM;OKCUA1\r\n10023;\"Exsitec; AS\";\"Linje 1\nLinje 2\"\r\n\r\nK-77 ; Ørsta Bil ;\"Sier \"\"hei\"\"\"\r\n", new System.Text.UTF8Encoding(true));
            var dt = FilKilde.Les(csv, 0);
            Er(dt.Columns.Count + "|" + dt.Rows.Count, "3|2", "CSV kolonner og rader");
            Er(dt.Rows[0]["OKCUNM"], "Exsitec; AS", "CSV semikolon i anførselstegn");
            Er(dt.Rows[0]["OKCUA1"], "Linje 1\nLinje 2", "CSV linjeskift i felt");
            Er(dt.Rows[1]["OKCUNO"] + "|" + dt.Rows[1]["OKCUNM"], "K-77|Ørsta Bil", "CSV trim og UTF-8 med BOM");
            Er(dt.Rows[1]["OKCUA1"], "Sier \"hei\"", "CSV doble anførselstegn");
            Er(FilKilde.Les(csv, 1).Rows.Count, 1, "CSV maks rader");
            Er(FilKilde.FinnSkilletegn("A,B,C\n1;2,3"), ',', "skilletegn komma");
            Er(FilKilde.FinnSkilletegn("A\tB\tC"), '\t', "skilletegn tabulator");
            File.WriteAllBytes(csv, System.Text.Encoding.GetEncoding(1252).GetBytes("OKCUNO,OKCUNM\n1,Bærum\n"));
            Er(FilKilde.Les(csv, 0).Rows[0]["OKCUNM"], "Bærum", "CSV i ANSI (Windows-1252) med komma");
            File.WriteAllText(csv, "A;A\n1;2\n");
            Kaster(() => FilKilde.Les(csv, 0), "dobbel kolonne i overskrift kaster");
            File.WriteAllText(csv, "A;B\n1;\"2\n");
            Kaster(() => FilKilde.Les(csv, 0), "anførselstegn som ikke lukkes kaster");
            Kaster(() => FilKilde.Les(Path.Combine(mappe, "finnesikke.csv"), 0), "manglende fil kaster");

            // Rad for rad: tomme linjer før overskriften, radnummer i feilmelding, bare overskrifter, og stor fil uten å fylle minnet
            File.WriteAllText(csv, "\r\n\r\nA;B\r\n1;2\r\n\"3\r\nx\";4\r\n5;6;7\r\n");
            using (var l = FilKilde.Apne(csv, 0))
            {
                Er(l.FieldCount + "|" + l.GetName(1), "2|B", "overskrift etter tomme linjer");
                l.Read(); l.Read();
                Er(l.GetString(0) + "|" + l.RadNr, "3\r\nx|5", "radnummer for rad med linjeskift");
                try { l.Read(); Er("kastet ikke", "kastet", "for mange kolonner kaster"); }
                catch (InvalidDataException ex) { Er(ex.Message.Contains("Rad 7"), true, "radnummer i feilmelding: " + ex.Message); }
            }
            using (var l = FilKilde.Apne(csv, -1)) Er(l.FieldCount + "|" + l.Read(), "2|False", "bare overskrifter");
            string stor = Path.Combine(mappe, "stor.csv");
            using (var w = new StreamWriter(stor, false, new System.Text.UTF8Encoding(false)))
            {
                w.WriteLine("EGJRNO;EGJSNO;EGACAM;EGVTXT");
                for (int n = 0; n < 400000; n++) w.WriteLine("{0};{1};{2}.50;\"Bilag {0}; tekst med æøå\"", n / 10, n % 10, n);
            }
            GC.Collect(); GC.WaitForPendingFinalizers(); GC.Collect();
            long for_ = GC.GetTotalMemory(true), antall = 0;
            string siste = null;
            using (var l = FilKilde.Apne(stor, 0))
            {
                while (l.Read()) { antall++; siste = l.GetString(3); }
            }
            Er(siste, "Bilag 39999; tekst med æøå", "siste rad i stor fil");
            Er(antall, 400000L, "alle rader i stor fil (" + new FileInfo(stor).Length / 1048576 + " MB)");
            GC.Collect();
            Er(GC.GetTotalMemory(true) - for_ < 20L * 1048576, true, "minnet er ikke fylt opp etter stor fil");

            // Excel: delte tekster, tall, innebygd tekst, tom celle midt i raden og ark med annet navn
            string xlsx = Path.Combine(mappe, "kunder.xlsx");
            LagXlsx(xlsx);
            var x = FilKilde.Les(xlsx, 0);
            Er(string.Join(",", x.Columns.Cast<System.Data.DataColumn>().Select(c => c.ColumnName)), "OKCUNO,OKCUNM,OKCUA1,OKTEPY", "Excel overskrifter");
            Er(x.Rows.Count, 2, "Excel rader (tom rad hoppet over)");
            Er(x.Rows[0]["OKCUNO"] + "|" + x.Rows[0]["OKCUNM"] + "|" + x.Rows[0]["OKCUA1"] + "|" + x.Rows[0]["OKTEPY"], "10023|Exsitec AS||30", "Excel rad 1 med tom celle");
            Er(x.Rows[1]["OKCUNO"] + "|" + x.Rows[1]["OKCUNM"] + "|" + x.Rows[1]["OKCUA1"], "00042|Rik tekst|Inline", "Excel tekst med ledende null, rik tekst og inline");
            Er(x.Rows[1]["OKTEPY"], "0.3", "Excel flyttall rundes");
            Er(FilKilde.Tall("20261025"), "20261025", "Excel heltall beholdes");
            Er(FilKilde.Tall("1.5E-3"), "0.0015", "Excel eksponent");
            Er(FilKilde.KolonneIndeks("AB12"), 27, "kolonnebokstaver");
            // Fra 1.71: informasjonsrad over overskriftene hoppes over
            string info = Path.Combine(mappe, "info.xlsx");
            LagXlsxRader(info, new[] { new[] { "CRS610" }, new[] { "OKCUNO", "OKCUNM" }, new[] { "10023", "Exsitec AS" }, new[] { "10024", "Visma" } });
            using (var l = FilKilde.Apne(info, 0))
            {
                Er(l.HoppetOver + "|" + l.OverskriftRad + "|" + l.GetName(0), "1|2|OKCUNO", "informasjonsrad hoppet over");
                l.Read(); Er(l.GetString(0) + "|" + l.RadNr, "10023|3", "første datarad etter informasjonsrad");
                l.Read(); Er(l.GetString(1), "Visma", "andre datarad");
                Er(l.Read(), false, "ingen flere rader");
            }
            // Som Toms CRS610-fil (1.72): norske feltnavn i rad 1 (med ett ord som ligner et M3-navn), M3-navnene i rad 2, flere kolonner i rad 2
            LagXlsxRader(info, new[] { new[] { "FELTNAVN", "", "Kundenr", "Kundenavn" }, new[] { "FELTKODE M3", "OKCONO", "OKCUNO", "OKCUNM", "OKCUA1" }, new[] { "", "100", "20000001", "ENGDAL", "Gate 1" } });
            using (var l = FilKilde.Apne(info, 0))
            {
                Er(l.HoppetOver + "|" + l.FieldCount + "|" + l.GetName(2), "1|5|OKCUNO", "norske feltnavn i rad 1 hoppes over");
                l.Read(); Er(l.GetString(2) + "|" + l.GetString(4) + "|" + l.RadNr, "20000001|Gate 1|3", "data etter M3-navnene");
            }
            LagXlsxRader(info, new[] { new[] { "OKCUNO", "OKCUNM" }, new[] { "OKCUNO2", "OKCUNM2" } });
            using (var l = FilKilde.Apne(info, 0)) Er(l.HoppetOver + "|" + l.GetName(0), "0|OKCUNO", "overskrift i første rad brukes som før");
            Er(FilKilde.Les(info, 0).Rows.Count, 1, "rad 2 er data når rad 1 er overskrift");
            File.WriteAllText(Path.Combine(mappe, "ikke.xlsx"), "tull");
            Kaster(() => FilKilde.Les(Path.Combine(mappe, "ikke.xlsx"), 0), "ugyldig xlsx kaster");

            // Excel binær arbeidsbok (.xlsb): delte tekster, RK-tall, flyttall, tekst i cellen, lang tekst (posten over 127 byte),
            // sannhetsverdi, feil, formler, tom rad og hull i radnumrene
            string xlsb = Path.Combine(mappe, "kunder.xlsb");
            LagXlsb(xlsb, 0, false);
            Er(FilKilde.FinnFormat(xlsb), FilKilde.Format.Xlsb, "xlsb gjenkjennes");
            var xb = FilKilde.Les(xlsb, 0);
            Er(string.Join(",", xb.Columns.Cast<System.Data.DataColumn>().Select(c => c.ColumnName)), "OKCUNO,OKCUNM,OKCUA1,OKTEPY", "xlsb overskrifter");
            Er(xb.Rows.Count, 3, "xlsb rader (tom rad hoppet over)");
            Er(string.Join("|", xb.Rows[0].ItemArray), "10023|Exsitec AS||30", "xlsb RK-heltall, delt tekst, tom celle og flyttall");
            Er(string.Join("|", xb.Rows[1].ItemArray), "00042|" + new string('Ø', 200) + "|1|12.34", "xlsb tekst, lang tekst, sannhetsverdi og RK delt på 100");
            Er(string.Join("|", xb.Rows[2].ItemArray), "0.3|#N/A|Formel|7.5", "xlsb flyttall rundes, feil og formler");
            Er(XlsbLeser.RkTekst(0x3FE00000) + "|" + XlsbLeser.RkTekst(0x3FF80000 | 1) + "|" + XlsbLeser.RkTekst((-5 << 2) | 2), "0.5|0.015|-5", "xlsb RK-flyttall og negative heltall");
            using (var l = FilKilde.Apne(xlsb, 0)) { l.Read(); l.Read(); Er(l.RadNr, 5L, "xlsb radnummer med hull"); }
            Er(FilKilde.Les(xlsb, 1).Rows.Count, 1, "xlsb maks rader");
            using (var l = FilKilde.Apne(xlsb, -1)) Er(l.FieldCount + "|" + l.Read(), "4|False", "xlsb bare overskrifter");
            // Feil filendelse: innholdet avgjør, så en .xlsb med navnet .csv leses ikke som CSV (feilen fra 30.10.2026)
            string feilNavn = Path.Combine(mappe, "kunder_xlsb.csv");
            File.Copy(xlsb, feilNavn);
            Er(FilKilde.FinnFormat(feilNavn) + "|" + FilKilde.Les(feilNavn, 0).Rows.Count, "Xlsb|3", "xlsb med feil filendelse");
            File.Copy(xlsx, Path.Combine(mappe, "kunder_xlsx.csv"));
            Er(FilKilde.FinnFormat(Path.Combine(mappe, "kunder_xlsx.csv")), FilKilde.Format.Xlsx, "xlsx med feil filendelse");
            File.WriteAllBytes(Path.Combine(mappe, "gammel.xls"), new byte[] { 0xD0, 0xCF, 0x11, 0xE0, 0xA1, 0xB1, 0x1A, 0xE1, 0, 0 });
            Kaster(() => FilKilde.Les(Path.Combine(mappe, "gammel.xls"), 0), "gammel .xls eller passordbeskyttet kaster");
            File.WriteAllText(Path.Combine(mappe, "ikke.xlsb"), "tull");
            Kaster(() => FilKilde.Les(Path.Combine(mappe, "ikke.xlsb"), 0), "ugyldig xlsb kaster");
            string forMange = Path.Combine(mappe, "formange.xlsb");
            LagXlsb(forMange, 0, true);
            // Fra 1.87: i Excel er en verdi utenfor overskriftene en kolonne uten overskrift; den leses ikke og meldes én gang (Avdelinger.xlsx, 11.11.2026)
            using (var l = FilKilde.Apne(forMange, 0))
            {
                string meldt = "";
                l.UtenOverskrift = (kol, r) => meldt += kol + "@" + r + ";";
                int n = 0; string rad7 = null;
                while (l.Read()) { n++; if (l.RadNr == 7) rad7 = l.GetString(0) + "|" + l.FieldCount; }
                Er(n + "|" + rad7 + "|" + meldt + "|" + string.Join(",", l.KolonnerUtenOverskrift), "4|1|4|F@7;|F", "xlsb kolonne uten overskrift hoppes over og meldes");
            }
            string utenOverskrift = Path.Combine(mappe, "avdelinger.xlsx");
            LagXlsxRader(utenOverskrift, new[] { new[] { "EAAITM", "EATX40" }, new[] { "20001", "Lager", "", "0" }, new[] { "20003", "Proffbutikk", "", "0" } });
            using (var l = FilKilde.Apne(utenOverskrift, 0))
            {
                int meldinger = 0;
                l.UtenOverskrift = (kol, r) => meldinger++;
                l.Read(); l.Read();
                Er(l.GetString(0) + "|" + l.GetString(1) + "|" + l.FieldCount + "|" + meldinger + "|" + string.Join(",", l.KolonnerUtenOverskrift) + "|" + l.Read(),
                    "20003|Proffbutikk|2|1|D|False", "xlsx kolonne uten overskrift hoppes over og meldes én gang");
            }
            Er(FilKilde.KolonneBokstav(0) + FilKilde.KolonneBokstav(19) + "|" + FilKilde.KolonneBokstav(27) + "|" + FilKilde.KolonneBokstav(FilKilde.KolonneIndeks("XFD1")), "AT|AB|XFD", "kolonnebokstav fra indeks");
            // Stor .xlsb (200 000 rader) leses rad for rad uten å fylle minnet
            string storXlsb = Path.Combine(mappe, "stor.xlsb");
            LagXlsb(storXlsb, 200000, false);
            GC.Collect(); GC.WaitForPendingFinalizers(); GC.Collect();
            long forXlsb = GC.GetTotalMemory(true), antallXlsb = 0;
            string sisteXlsb = null;
            using (var l = FilKilde.Apne(storXlsb, 0)) while (l.Read()) { antallXlsb++; sisteXlsb = l.GetString(0) + "|" + l.GetString(1) + "|" + l.GetString(3); }
            Er(antallXlsb, 200003L, "alle rader i stor xlsb");
            Er(sisteXlsb, "1199999|Kunde 199999 æøå|199999.5", "siste rad i stor xlsb");
            GC.Collect();
            Er(GC.GetTotalMemory(true) - forXlsb < 20L * 1048576, true, "minnet er ikke fylt opp etter stor xlsb");

            // Valget Fil/SQL: SQL er standard, filen huskes, og bare StegKilder endres i innstillingsfilen
            var inn = new Innstillinger { SqlInstans = "SRV", VbDatabase = "F0001" };
            Er(inn.FraFil("kunder"), false, "SQL er standard");
            inn.SettKilde("kunder", false, xlsx);
            Er(inn.FraFil("kunder") && inn.Kilde("KUNDER").Fil == xlsx, true, "fil valgt for steget");
            inn.SettKilde("kunder", true, null);
            Er(!inn.FraFil("kunder") && inn.Kilde("kunder").Fil == xlsx, true, "SQL igjen, filen huskes");
            string innFil = Path.Combine(mappe, "innstillinger.json");
            File.WriteAllText(innFil, "{\"SqlInstans\":\"ANNEN\",\"Firma\":7,\"SqlPassordKryptert\":\"\"}");
            inn.SettKilde("kunder", false, xlsx);
            inn.LagreStegKilder(innFil);
            var lest = Innstillinger.Les(innFil);
            Er(lest.SqlInstans + "|" + lest.Firma, "ANNEN|7", "andre innstillinger urørt");
            Er(lest.FraFil("kunder") && lest.Kilde("kunder").Fil == xlsx && !lest.FraFil("artikler"), true, "kilde lest fra innstillingene");
            Er(new Innstillinger().StegKilder.Count, 0, "ingen kilder som standard");

            // Motoren åpner filen i stedet for M3 (ingen database trengs)
            var kunder = steg.First(s => s.Id == "kunder");
            var motor = new Motor(lest, new Transformasjoner(Path.Combine(Program.Rot, "kodemapping"), lest));
            using (var k = motor.ApneKilde(kunder, 0))
            {
                Er(k.FraFil, true, "kilden er fil");
                var mangler = Motor.ManglendeKolonner(kunder, k.Leser);
                Er(mangler.Contains("OKCUNO") || mangler.Contains("OKCUNM"), false, "kolonner i filen gjenkjennes");
                Er(mangler.Contains("OKVRNO"), true, "manglende kolonne meldes");
                // 1.89: HoppOverManglendeKolonner
                var kopi = new List<string>(mangler);
                Er(Motor.HoppOver(kunder, true, kopi).Count, 0, "uten valget hoppes ingen kolonner over");
                kunder.HoppOverManglendeKolonner = true;
                var nokkelKilde = kunder.Kolonner.First(c => kunder.Nokkel.Contains(c.Maal) && !string.IsNullOrEmpty(c.Kilde)).Kilde;
                kopi = new List<string>(mangler); kopi.Add(nokkelKilde);
                var hopp = Motor.HoppOver(kunder, true, kopi);
                Er(hopp.Contains("OKVRNO") && !kopi.Contains("OKVRNO"), true, "manglende kolonne hoppes over med valget");
                Er(kopi.Contains(nokkelKilde) && !hopp.Contains(nokkelKilde), true, "manglende nøkkelkolonne stopper fortsatt");
                Er(Motor.HoppOver(kunder, false, new List<string>(mangler)).Count, 0, "bare for fil, ikke SQL");
                Er(Motor.Hoppes(kunder.Kolonner.First(c => c.Kilde == "OKVRNO"), hopp), true, "linjen med manglende kolonne hoppes");
                kunder.HoppOverManglendeKolonner = false;
                Er(new StegDef { Modus = "Erstatt" }.Erstatt && !new StegDef().Erstatt, true, "modus erstatt");
                int n = 0; while (k.Leser.Read()) n++;
                Er(n, 2, "leser alle radene fra fil");
            }
            // Avstemming mot fil: hver kontroll peker på et steg, og kolonnene den bruker er kildekolonner i stegets mapping
            var av = MappingLaster.LesAvstemming(Path.Combine(Program.Rot, "mapping"), new List<string>());
            var galt = new List<string>();
            foreach (var kt in av.Kontroller)
            {
                var st = steg.FirstOrDefault(sd => string.Equals(sd.Id, kt.Steg, StringComparison.OrdinalIgnoreCase));
                if (st == null) { galt.Add(kt.Navn + ": ukjent steg " + kt.Steg); continue; }
                if (string.IsNullOrWhiteSpace(kt.FilVerdi)) { galt.Add(kt.Navn + ": mangler FilVerdi"); continue; }
                foreach (var u in new[] { kt.FilVerdi, kt.FilNokkel })
                {
                    if (string.IsNullOrWhiteSpace(u) || u == "antall") continue;
                    string kol, kjede;
                    Motor.DelFilUttrykk(u, out kol, out kjede);
                    if (!st.Kolonner.Any(c => string.Equals(c.Kilde, kol, StringComparison.OrdinalIgnoreCase))) galt.Add(kt.Navn + ": " + kol + " er ikke en kildekolonne i " + st.Fil);
                }
            }
            foreach (var g in galt) Console.WriteLine("   " + g);
            Er(galt.Count, 0, "avstemmingskontroller har steg og filkolonner");
            Er(new Transformasjoner(mappe, lest).Bruk("-12,5", "decimal|positiv") + "|" + new Transformasjoner(mappe, lest).Bruk("7", "positiv"), "0|7", "positiv");

            string hb = Path.Combine(mappe, "hovedbok.csv");
            File.WriteAllText(hb, "EGACDT;EGAIT1;EGACAM\n20230115;3000;-100\n20230115;1500;100,50\n20240301;3000;-25\n20240301; 1500 ;25\n");
            var tfa = new Transformasjoner(Path.Combine(Program.Rot, "kodemapping"), lest);
            var perAar = Motor.AvstemFil(new AvstemDef { FilVerdi = "antall", FilNokkel = "EGACDT|year" }, hb, tfa);
            Er(perAar["2023"] + "|" + perAar["2024"], "2|2", "avstem fil: antall per år");
            var debet = Motor.AvstemFil(new AvstemDef { FilVerdi = "EGACAM|decimal|positiv", FilNokkel = "EGACDT|year" }, hb, tfa);
            Er(debet["2023"] + "|" + debet["2024"], "100.50|25", "avstem fil: sum debet per år");
            var konto = Motor.AvstemFil(new AvstemDef { FilVerdi = "EGACAM|decimal", FilNokkel = "EGAIT1|trim|lookupellersamme:konto|int" }, hb, tfa);
            Er(konto.ContainsKey("1500") && konto["1500"] == 125.50m && konto["3000"] == -125m, true, "avstem fil: saldo per konto");
            Er(Motor.AvstemFil(new AvstemDef { FilVerdi = "EGACAM|decimal" }, hb, tfa)["(total)"], 0.50m, "avstem fil: total");
            Kaster(() => Motor.AvstemFil(new AvstemDef { FilVerdi = "FINNESIKKE|decimal" }, hb, tfa), "avstem fil: ukjent kolonne kaster");
            File.AppendAllText(hb, "20240301;3000;abc\n");
            Kaster(() => Motor.AvstemFil(new AvstemDef { FilVerdi = "EGACAM|decimal" }, hb, tfa), "avstem fil: ugyldig tall gir radnummer");

            using (var k = motor.ApneKilde(kunder, -1))
                Er(k.Leser.FieldCount + "|" + k.Leser.Read(), "4|False", "validering leser bare overskrifter");
        }
        finally { Directory.Delete(mappe, true); }
    }

    /// <summary>Skriver én post i .xlsb-format: type og lengde som 7-bits tall med fortsettelsesbit, deretter innholdet.</summary>
    static void XlsbPost(Stream s, int type, byte[] data)
    {
        if (type < 0x80) s.WriteByte((byte)type);
        else { s.WriteByte((byte)((type & 0x7F) | 0x80)); s.WriteByte((byte)(type >> 7)); }
        int n = data.Length;
        do { int b = n & 0x7F; n >>= 7; s.WriteByte((byte)(n > 0 ? b | 0x80 : b)); } while (n > 0);
        s.Write(data, 0, data.Length);
    }
    static byte[] XlsbTekst(string t)
    {
        var b = System.Text.Encoding.Unicode.GetBytes(t);
        return BitConverter.GetBytes((uint)t.Length).Concat(b).ToArray();
    }
    /// <summary>Cellepost: kolonne (4 byte), stil og flagg (4 byte) og verdien.</summary>
    static void XlsbCelle(Stream s, int type, int kol, byte[] verdi)
    {
        XlsbPost(s, type, BitConverter.GetBytes((uint)kol).Concat(new byte[4]).Concat(verdi).ToArray());
    }
    static void XlsbRad(Stream s, int rad)
    {
        XlsbPost(s, XlsbLeser.BrtRowHdr, BitConverter.GetBytes((uint)rad).Concat(new byte[13]).ToArray());
    }

    /// <summary>Lager en .xlsb-fil som Excel gjør det: workbook.bin med arket (BrtBundleSh), rels, sharedStrings.bin og arket.
    /// ekstra = antall ekstra kunderader, forMange = en rad med verdi utenfor overskriftene.</summary>
    static void LagXlsb(string fil, int ekstra, bool forMange)
    {
        using (var strom = new FileStream(fil, FileMode.Create))
        using (var z = new System.IO.Compression.ZipArchive(strom, System.IO.Compression.ZipArchiveMode.Create))
        {
            Action<string, string> skriv = (navn, innhold) =>
            {
                using (var w = new StreamWriter(z.CreateEntry(navn).Open(), new System.Text.UTF8Encoding(false))) w.Write(innhold);
            };
            skriv("[Content_Types].xml", "<?xml version=\"1.0\"?><Types xmlns=\"http://schemas.openxmlformats.org/package/2006/content-types\"/>");
            using (var s = z.CreateEntry("xl/workbook.bin").Open())
            {
                XlsbPost(s, 131, new byte[0]);                         // BrtBeginBook
                XlsbPost(s, 143, new byte[0]);                         // BrtBeginBundleShs
                XlsbPost(s, XlsbLeser.BrtBundleSh, new byte[8].Concat(XlsbTekst("rId3")).Concat(XlsbTekst("Kunder")).ToArray());
                XlsbPost(s, XlsbLeser.BrtBundleSh, new byte[8].Concat(XlsbTekst("rId4")).Concat(XlsbTekst("Annet")).ToArray());
                XlsbPost(s, 144, new byte[0]);
                XlsbPost(s, 132, new byte[0]);
            }
            skriv("xl/_rels/workbook.bin.rels", "<?xml version=\"1.0\"?><Relationships xmlns=\"http://schemas.openxmlformats.org/package/2006/relationships\"><Relationship Id=\"rId4\" Type=\"x\" Target=\"worksheets/sheet1.bin\"/><Relationship Id=\"rId3\" Type=\"x\" Target=\"worksheets/kundeark.bin\"/></Relationships>");
            var delte = new[] { "OKCUNO", "OKCUNM", "OKCUA1", "OKTEPY", "Exsitec AS" };
            using (var s = z.CreateEntry("xl/sharedStrings.bin").Open())
            {
                XlsbPost(s, 159, new byte[8]);                         // BrtBeginSst
                foreach (var t in delte) XlsbPost(s, XlsbLeser.BrtSstItem, new byte[] { 0 }.Concat(XlsbTekst(t)).ToArray());
                XlsbPost(s, 160, new byte[0]);
            }
            using (var s = new BufferedStream(z.CreateEntry("xl/worksheets/kundeark.bin").Open(), 1 << 16))
            {
                XlsbPost(s, 129, new byte[0]);                         // BrtBeginSheet
                XlsbPost(s, 148, BitConverter.GetBytes(0).Concat(BitConverter.GetBytes(5 + ekstra)).Concat(BitConverter.GetBytes(0)).Concat(BitConverter.GetBytes(forMange ? 5 : 3)).ToArray());   // BrtWsDim
                XlsbPost(s, 145, new byte[0]);                         // BrtBeginSheetData
                XlsbRad(s, 0);
                for (int k = 0; k < 4; k++) XlsbCelle(s, XlsbLeser.BrtCellIsst, k, BitConverter.GetBytes(k));
                XlsbRad(s, 1);
                XlsbCelle(s, XlsbLeser.BrtCellRk, 0, BitConverter.GetBytes((10023 << 2) | 2));
                XlsbCelle(s, XlsbLeser.BrtCellIsst, 1, BitConverter.GetBytes(4));
                XlsbCelle(s, XlsbLeser.BrtCellReal, 3, BitConverter.GetBytes(30.0));
                XlsbRad(s, 2);
                XlsbCelle(s, XlsbLeser.BrtCellBlank, 0, new byte[0]);
                XlsbRad(s, 4);
                XlsbCelle(s, XlsbLeser.BrtCellSt, 0, XlsbTekst("00042"));
                XlsbCelle(s, XlsbLeser.BrtCellSt, 1, XlsbTekst(new string('Ø', 200)));
                XlsbCelle(s, XlsbLeser.BrtCellBool, 2, new byte[] { 1 });
                XlsbCelle(s, XlsbLeser.BrtCellRk, 3, BitConverter.GetBytes((1234 << 2) | 3));
                XlsbRad(s, 5);
                XlsbCelle(s, XlsbLeser.BrtCellReal, 0, BitConverter.GetBytes(0.30000000000000004));
                XlsbCelle(s, XlsbLeser.BrtCellError, 1, new byte[] { 0x2A });
                XlsbCelle(s, XlsbLeser.BrtFmlaString, 2, XlsbTekst("Formel").Concat(new byte[] { 0, 0, 9, 0, 0, 0, 1, 2, 3, 4, 5, 6, 7, 8, 9 }).ToArray());
                XlsbCelle(s, XlsbLeser.BrtFmlaNum, 3, BitConverter.GetBytes(7.5).Concat(new byte[] { 0, 0, 3, 0, 0, 0, 1, 2, 3 }).ToArray());
                if (forMange)
                {
                    XlsbRad(s, 6);
                    XlsbCelle(s, XlsbLeser.BrtCellRk, 0, BitConverter.GetBytes((1 << 2) | 2));
                    XlsbCelle(s, XlsbLeser.BrtCellRk, 5, BitConverter.GetBytes((9 << 2) | 2));
                }
                for (int n = 0; n < ekstra; n++)
                {
                    XlsbRad(s, 6 + n);
                    XlsbCelle(s, XlsbLeser.BrtCellRk, 0, BitConverter.GetBytes(((1000000 + n) << 2) | 2));
                    XlsbCelle(s, XlsbLeser.BrtCellSt, 1, XlsbTekst("Kunde " + n + " æøå"));
                    XlsbCelle(s, XlsbLeser.BrtCellIsst, 2, BitConverter.GetBytes(4));
                    XlsbCelle(s, XlsbLeser.BrtCellReal, 3, BitConverter.GetBytes(n + 0.5));
                }
                XlsbPost(s, XlsbLeser.BrtEndSheetData, new byte[0]);
                XlsbPost(s, 130, new byte[0]);                         // BrtEndSheet
            }
        }
    }

    /// <summary>Fri Data Import (fra 1.51): tolking av skriptene, tokens, maler, typer i #Kilde og lagring av valgene. Ingen database.</summary>
    static void TestDataImport()
    {
        Er(DataImportSkript.ErUtvalg("SELECT 1"), true, "data import: SELECT er spørring");
        Er(DataImportSkript.ErUtvalg("  -- kommentar\n/* blokk\n */ ( with q AS (SELECT 1) SELECT * FROM q"), true, "data import: WITH etter kommentarer og parentes");
        Er(DataImportSkript.ErUtvalg("INSERT INTO Actor (ActNo) SELECT 1"), false, "data import: INSERT kjøres som skript");
        Er(DataImportSkript.ErUtvalg("UPDATE Actor SET Nm = ''"), false, "data import: UPDATE kjøres som skript");
        Er(DataImportSkript.ForsteOrd("/* uten slutt"), "", "data import: kommentar uten slutt");
        Er(DataImportSkript.ErTomt("  -- bare kommentar\n /* og blokk */ ;"), true, "data import: bare kommentarer er tomt");
        Er(DataImportSkript.ErTomt(null) && DataImportSkript.ErTomt(""), true, "data import: null og tom tekst er tomt");
        Er(DataImportSkript.ErTomt("#Kilde"), false, "data import: tekst som ikke starter med bokstav er ikke tomt");
        Er(DataImportSkript.ByttTokens("SELECT * FROM {KILDE}.dbo.Kunde k JOIN {VB}.dbo.Actor a ON 1=1", "M3 Kopi", "F0001"),
            "SELECT * FROM [M3 Kopi].dbo.Kunde k JOIN [F0001].dbo.Actor a ON 1=1", "data import: {KILDE} og {VB}");
        Kaster(() => DataImportSkript.ByttTokens("SELECT * FROM {KILDE}.dbo.X", null, "F0001"), "data import: {KILDE} uten database kaster");
        Er(DataImportSkript.Sitér("dbo.Kunde]x") + "|" + DataImportSkript.Sitér("[Actor]"), "[dbo].[Kunde]]x]|[Actor]", "data import: sitering av navn");
        var v = new DataImportValg { FraFil = false, Database = "M3", KildeTabell = "MVXJDTA.OCUSMA", Utlesing = "  -- tom\n" };
        Er(DataImportSkript.Utlesing(v), "SELECT * FROM [MVXJDTA].[OCUSMA]", "data import: tom utlesing gir hele kildetabellen");
        v.Utlesing = "SELECT OKCUNO FROM MVXJDTA.OCUSMA";
        Er(DataImportSkript.Utlesing(v), v.Utlesing, "data import: utlesingsskriptet brukes når det finnes");
        v.Utlesing = ""; v.KildeTabell = "";
        Er(DataImportSkript.Utlesing(v), "", "data import: ingen tabell og ingen utlesing");
        Er(DataImportSkript.UtlesingMal("dbo.Kunde", new[] { "Nr", "Navn" }), "SELECT\n    [Nr],\n    [Navn]\nFROM [dbo].[Kunde]", "data import: utlesingsmal med kolonner");
        Er(DataImportSkript.SqlType(typeof(int), 10, 0) + "|" + DataImportSkript.SqlType(typeof(decimal), 15, 2) + "|" + DataImportSkript.SqlType(typeof(decimal), 0, -1)
            + "|" + DataImportSkript.SqlType(typeof(DateTime), 0, 0) + "|" + DataImportSkript.SqlType(typeof(string), 0, 0),
            "INT|DECIMAL(15,2)|DECIMAL(38,10)|DATETIME2|NVARCHAR(MAX)", "data import: typer i #Kilde");
        var kol = new List<MaalKolonne>
        {
            new MaalKolonne { Navn = "Nm", Type = "nvarchar", Lengde = 50, Nullbar = true },
            new MaalKolonne { Navn = "ActNo", Type = "int", Nullbar = false },
            new MaalKolonne { Navn = "CustNo", Type = "int", Nullbar = false, HarStandard = true },
            new MaalKolonne { Navn = "Id", Type = "int", Identitet = true },
        };
        string mal = DataImportSkript.Mal("Actor", kol);
        Er(DataImportSkript.ErUtvalg(mal), true, "data import: malen er en spørring");
        Er(mal.IndexOf("[ActNo]") < mal.IndexOf("[Nm]") && mal.IndexOf("[ActNo]") < mal.IndexOf("[CustNo]"), true, "data import: påkrevde felt først i malen");
        Er(mal.Contains("[Id]"), false, "data import: identitet er ikke med i malen");
        Er(mal.Contains("nvarchar(50)") && mal.TrimEnd().EndsWith("FROM #Kilde"), true, "data import: type i kommentar og FROM #Kilde");

        // Valgene lagres i innstillingsfilen uten å røre resten
        string mappe = Path.Combine(Path.GetTempPath(), "kf_data_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(mappe);
        try
        {
            string innFil = Path.Combine(mappe, "innstillinger.json");
            File.WriteAllText(innFil, "{\"SqlInstans\":\"SRV\",\"Firma\":7}");
            var inn = new Innstillinger { DataImport = new DataImportValg { Tabell = "Actor", Skript = "SELECT [Nr] AS ActNo\nFROM #Kilde", FraFil = false, Database = "M3", KildeTabell = "dbo.Kunde", Utlesing = "SELECT * FROM dbo.Kunde" } };
            inn.LagreDataImport(innFil);
            var lest = Innstillinger.Les(innFil);
            Er(lest.SqlInstans + "|" + lest.Firma, "SRV|7", "data import: andre innstillinger urørt");
            var d = lest.DataImport;
            Er(d != null && d.Tabell == "Actor" && d.Skript == "SELECT [Nr] AS ActNo\nFROM #Kilde" && !d.FraFil && d.Database == "M3" && d.KildeTabell == "dbo.Kunde" && d.Utlesing == "SELECT * FROM dbo.Kunde",
                true, "data import: valgene lest tilbake");
            Er(new Innstillinger().DataImport, null, "data import: ingen valg som standard");
            Er(new DataImportValg().FraFil, false, "data import: database (SQL) er standard datakilde");
            Er(Motor.Kort(new List<string> { "A", "B" }), "A, B", "data import: kort liste");
            Er(Motor.Kort(Enumerable.Range(1, 25).Select(n => "K" + n).ToList()), "K1, K2, K3, K4, K5, K6, K7, K8, K9, K10 og 15 til", "data import: lang liste kortes ned");
        }
        finally { Directory.Delete(mappe, true); }
    }

    /// <summary>Lager en enkel .xlsx med tekstceller (inlineStr), én rad per tabell.</summary>
    static void LagXlsxRader(string fil, string[][] rader)
    {
        if (File.Exists(fil)) File.Delete(fil);
        using (var strom = new FileStream(fil, FileMode.Create))
        using (var z = new System.IO.Compression.ZipArchive(strom, System.IO.Compression.ZipArchiveMode.Create))
        {
            Action<string, string> skriv = (navn, innhold) =>
            {
                using (var w = new StreamWriter(z.CreateEntry(navn).Open(), new System.Text.UTF8Encoding(false))) w.Write(innhold);
            };
            skriv("[Content_Types].xml", "<?xml version=\"1.0\"?><Types xmlns=\"http://schemas.openxmlformats.org/package/2006/content-types\"/>");
            skriv("xl/workbook.xml", "<?xml version=\"1.0\"?><workbook xmlns=\"http://schemas.openxmlformats.org/spreadsheetml/2006/main\" xmlns:r=\"http://schemas.openxmlformats.org/officeDocument/2006/relationships\"><sheets><sheet name=\"Ark1\" sheetId=\"1\" r:id=\"rId1\"/></sheets></workbook>");
            skriv("xl/_rels/workbook.xml.rels", "<?xml version=\"1.0\"?><Relationships xmlns=\"http://schemas.openxmlformats.org/package/2006/relationships\"><Relationship Id=\"rId1\" Type=\"x\" Target=\"worksheets/sheet1.xml\"/></Relationships>");
            var sb = new System.Text.StringBuilder("<?xml version=\"1.0\"?><worksheet xmlns=\"http://schemas.openxmlformats.org/spreadsheetml/2006/main\"><sheetData>");
            for (int r = 0; r < rader.Length; r++)
            {
                sb.Append("<row r=\"" + (r + 1) + "\">");
                for (int c = 0; c < rader[r].Length; c++)
                    sb.Append("<c r=\"" + (char)('A' + c) + (r + 1) + "\" t=\"inlineStr\"><is><t>" + System.Security.SecurityElement.Escape(rader[r][c]) + "</t></is></c>");
                sb.Append("</row>");
            }
            skriv("xl/worksheets/sheet1.xml", sb.Append("</sheetData></worksheet>").ToString());
        }
    }

    static void LagXlsx(string fil)
    {
        using (var strom = new FileStream(fil, FileMode.Create))
        using (var z = new System.IO.Compression.ZipArchive(strom, System.IO.Compression.ZipArchiveMode.Create))
        {
            Action<string, string> skriv = (navn, innhold) =>
            {
                using (var w = new StreamWriter(z.CreateEntry(navn).Open(), new System.Text.UTF8Encoding(false))) w.Write(innhold);
            };
            skriv("[Content_Types].xml", "<?xml version=\"1.0\"?><Types xmlns=\"http://schemas.openxmlformats.org/package/2006/content-types\"/>");
            skriv("xl/workbook.xml", "<?xml version=\"1.0\"?><workbook xmlns=\"http://schemas.openxmlformats.org/spreadsheetml/2006/main\" xmlns:r=\"http://schemas.openxmlformats.org/officeDocument/2006/relationships\"><sheets><sheet name=\"Kunder\" sheetId=\"1\" r:id=\"rId7\"/></sheets></workbook>");
            skriv("xl/_rels/workbook.xml.rels", "<?xml version=\"1.0\"?><Relationships xmlns=\"http://schemas.openxmlformats.org/package/2006/relationships\"><Relationship Id=\"rId7\" Type=\"x\" Target=\"worksheets/kundeark.xml\"/></Relationships>");
            skriv("xl/sharedStrings.xml", "<?xml version=\"1.0\"?><sst xmlns=\"http://schemas.openxmlformats.org/spreadsheetml/2006/main\"><si><t>OKCUNO</t></si><si><t>OKCUNM</t></si><si><t>OKCUA1</t></si><si><t>OKTEPY</t></si><si><t>Exsitec AS</t></si><si><r><t>Rik </t></r><r><t>tekst</t></r><rPh><t>X</t></rPh></si><si><t>00042</t></si></sst>");
            skriv("xl/worksheets/kundeark.xml", "<?xml version=\"1.0\"?><worksheet xmlns=\"http://schemas.openxmlformats.org/spreadsheetml/2006/main\"><sheetData>" +
                "<row r=\"1\"><c r=\"A1\" t=\"s\"><v>0</v></c><c r=\"B1\" t=\"s\"><v>1</v></c><c r=\"C1\" t=\"s\"><v>2</v></c><c r=\"D1\" t=\"s\"><v>3</v></c></row>" +
                "<row r=\"2\"><c r=\"A2\"><v>10023</v></c><c r=\"B2\" t=\"s\"><v>4</v></c><c r=\"D2\"><f>10*3</f><v>30</v></c></row>" +
                "<row r=\"3\"><c r=\"A3\" s=\"1\"/></row>" +
                "<row r=\"4\"><c r=\"A4\" t=\"s\"><v>6</v></c><c r=\"B4\" t=\"s\"><v>5</v></c><c r=\"C4\" t=\"inlineStr\"><is><t>Inline</t></is></c><c r=\"D4\"><v>0.30000000000000004</v></c></row>" +
                "</sheetData></worksheet>");
        }
    }

    /// <summary>Land og valuta fra Visma Business (fra 1.70): ISO-kolonnen finnes ut fra innholdet, og den gamle filen slås sammen.</summary>
    static void TestKoderFraVb()
    {
        var dt = new System.Data.DataTable();
        dt.Columns.Add("CtryNo", typeof(int)); dt.Columns.Add("Nm", typeof(string)); dt.Columns.Add("Abbr", typeof(string)); dt.Columns.Add("ISOCtry", typeof(string));
        dt.Rows.Add(47, "Norge", "NO", "NO"); dt.Rows.Add(46, "Sverige", "SE", "se"); dt.Rows.Add(45, "Danmark", "DK", "DK"); dt.Rows.Add(99, "Norge 2", "NX", "NO"); dt.Rows.Add(1, "Ukjent", "XX", "");
        System.Data.DataColumn kode, nummer;
        KodemappingFraVb.FinnKolonner(dt, 2, "CtryNo", out kode, out nummer);
        Er(kode.ColumnName, "ISOCtry", "ISO-kolonnen går foran");
        Er(nummer.ColumnName, "CtryNo", "nummerkolonnen");
        var doble = new List<string>();
        var koder = KodemappingFraVb.Koder(dt, kode, nummer, doble);
        Er(string.Join(",", koder.Select(p => p.Key + "=" + p.Value)), "DK=45,NO=47,SE=46", "kodene fra VB, sortert, store bokstaver");
        Er(string.Join(",", doble), "NO (99)", "dobbel ISO-kode");
        var gammel = new[] { "M3;VB", "# kommentar", "NO;578", "SE;752", "DK;45", "XY;1", ";578" };
        var r = KodemappingFraVb.SlaaSammen(gammel, koder, "F0001");
        Er(r.Linjer[0], "M3;VB", "overskriften");
        Er(r.Linjer[1], "# kommentar", "kommentaren beholdes");
        Er(r.Linjer.Contains("NO;47") && r.Linjer.Contains("SE;46") && r.Linjer.Contains("DK;45"), true, "nye numre fra VB");
        Er(r.Linjer.Contains("XY;1"), true, "kode som ikke finnes i VB beholdes");
        Er(r.Linjer[r.Linjer.Count - 1], ";47", "tom kode følger nummeret NO fikk");
        Er(r.Uendret, 1, "uendret");
        Er(r.Endret.Count, 3, "endret (NO, SE og tom)");
        var r2 = KodemappingFraVb.SlaaSammen(r.Linjer.ToArray(), koder, "F0001");
        Er(r2.Linjer.Count(l => l.StartsWith("# Hentet")), 1, "kildelinjen skrives ikke dobbelt");
        Er(r2.Endret.Count, 0, "andre kjøring endrer ingenting");
    }

    /// <summary>Fire språk: alle tekster i koden finnes på norsk, svensk, dansk og engelsk med samme plassholdere,
    /// mapping- og avstemmingstekstene er oversatt, språkvalget lagres, og det finnes én brukerveiledning per språk.</summary>
    static void TestSprak(string rot, List<StegDef> steg)
    {
        var rx = new System.Text.RegularExpressions.Regex("\\bT\\(\\s*\"((?:[^\"\\\\]|\\\\.)*)\"", System.Text.RegularExpressions.RegexOptions.Singleline);
        var mangler = new List<string>();
        int brukt = 0;
        foreach (var fil in Directory.GetFiles(Path.Combine(rot, "src"), "*.cs"))
        {
            if (Path.GetFileName(fil) == "SprakTekster.cs") continue;
            // Kommentarlinjer tas bort, så eksempler som T("…") i dokumentasjonen ikke telles
            string kode = string.Join("\n", File.ReadAllLines(fil).Where(l => !l.TrimStart().StartsWith("//")));
            foreach (System.Text.RegularExpressions.Match m in rx.Matches(kode))
            {
                string nokkel = System.Text.RegularExpressions.Regex.Unescape(m.Groups[1].Value);
                brukt++;
                if (!Sprak.Finnes(nokkel)) mangler.Add(Path.GetFileName(fil) + ": " + nokkel);
            }
        }
        foreach (var x in mangler.Distinct()) Console.WriteLine("   mangler oversettelse: " + x);
        Er(brukt > 250 && mangler.Count == 0, true, "alle T(...)-tekster i koden er oversatt (" + brukt + " bruk)");

        var plass = new System.Text.RegularExpressions.Regex("\\{(\\d+)");
        Func<string, string> ph = t => string.Join(",", plass.Matches(t).Cast<System.Text.RegularExpressions.Match>().Select(m => m.Groups[1].Value).Distinct().OrderBy(v => v));
        var gale = new List<string>();
        foreach (var k in Sprak.AlleNokler)
            for (int i = 1; i < 4; i++)
            {
                string t = Sprak.Hent(k, i);
                if (string.IsNullOrWhiteSpace(t) || ph(t) != ph(k)) gale.Add(Sprak.Koder[i] + ": " + k);
                try { string.Format(t, new object[10]); } catch (FormatException) { gale.Add(Sprak.Koder[i] + " (format): " + k); }
            }
        foreach (var g in gale) Console.WriteLine("   " + g);
        Er(gale.Count, 0, "oversettelsene har samme plassholdere på alle språk");

        Sprak.Sett("sv");
        Er(Sprak.T("Test tilkoblinger") + "|" + Sprak.Kode + "|" + Sprak.Indeks, "Testa anslutningar|sv|1", "svensk");
        Sprak.Sett("en");
        Er(Sprak.T("{0:N0} skrevet", 1234), "1,234 written", "engelsk med engelsk tallformat");
        Er(Sprak.T("finnes ikke i tabellen"), "finnes ikke i tabellen", "ukjent tekst vises på norsk");
        Er(steg.First(s => s.Id == "kunder").KnappTekst, "Import customers", "stegnavn på engelsk");
        var av = MappingLaster.LesAvstemming(Path.Combine(rot, "mapping"), new List<string>());
        Er(av.Kontroller[0].NavnTekst, "Number of customers", "avstemmingsnavn på engelsk");
        Sprak.Sett("xx");
        Er(Sprak.Kode, "no", "ukjent språk gir norsk");
        Er(steg.First(s => s.Id == "kunder").KnappTekst, "Importer kunder", "stegnavn på norsk");

        var uten = new List<string>();
        foreach (var s in steg)
            foreach (var kode in new[] { "sv", "da", "en" })
            {
                Dictionary<string, string> d;
                if (s.Oversettelser == null || !s.Oversettelser.TryGetValue(kode, out d)) { uten.Add(s.Fil + " " + kode); continue; }
                foreach (var felt in new[] { "Knapp", "Gruppe", "Beskrivelse", "Merknad" })
                {
                    string t;
                    bool norsk = !string.IsNullOrEmpty(felt == "Knapp" ? s.Knapp : felt == "Gruppe" ? s.Gruppe : felt == "Beskrivelse" ? s.Beskrivelse : s.Merknad);
                    if (norsk && (!d.TryGetValue(felt, out t) || string.IsNullOrWhiteSpace(t))) uten.Add(s.Fil + " " + kode + " " + felt);
                }
            }
        foreach (var k in av.Kontroller)
            foreach (var kode in new[] { "sv", "da", "en" })
            {
                Dictionary<string, string> d; string t;
                if (k.Oversettelser == null || !k.Oversettelser.TryGetValue(kode, out d) || !d.TryGetValue("Navn", out t) || string.IsNullOrWhiteSpace(t)) uten.Add("avstemming " + k.Navn + " " + kode);
            }
        foreach (var u in uten) Console.WriteLine("   mangler: " + u);
        Er(uten.Count, 0, "mapping og avstemming er oversatt til sv, da og en");

        string mappe = Path.Combine(Path.GetTempPath(), "kf_sprak_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(mappe);
        try
        {
            string fil = Path.Combine(mappe, "innstillinger.json");
            File.WriteAllText(fil, "{\"SqlInstans\":\"SRV\",\"Firma\":5}");
            var inn = new Innstillinger { Sprak = "da" };
            inn.LagreSprak(fil);
            var lest = Innstillinger.Les(fil);
            Er(lest.Sprak + "|" + lest.SqlInstans + "|" + lest.Firma, "da|SRV|5", "språkvalget lagres uten å endre resten");
            Er(new Innstillinger().Sprak, "no", "norsk som standard");
            var iv = new Innstillinger { Vindu = new VinduPlass { X = 40, Y = 30, Bredde = 1400, Hoyde = 820, Maksimert = true } };
            iv.LagreVindu(fil);
            var lv = Innstillinger.Les(fil);
            Er(lv.Vindu.X + "," + lv.Vindu.Y + "," + lv.Vindu.Bredde + "," + lv.Vindu.Hoyde + "," + lv.Vindu.Maksimert + "|" + lv.Sprak + "|" + lv.SqlInstans,
                "40,30,1400,820,True|da|SRV", "vindusstørrelsen lagres uten å endre resten");
            Er(new Innstillinger().Vindu == null, true, "ingen lagret vindusstørrelse som standard");
        }
        finally { Directory.Delete(mappe, true); }

        var pdf = Sprak.Koder.Select(k => Sprak.VeiledningFil(k)).ToList();
        Er(string.Join(",", pdf), "Brukerveiledning.pdf,Brukerveiledning_sv.pdf,Brukerveiledning_da.pdf,Brukerveiledning_en.pdf", "filnavn for brukerveiledningene");
        var finnesIkke = pdf.Where(f => !File.Exists(Path.Combine(rot, f))).ToList();
        Er(finnesIkke.Count == 0 ? "alle" : string.Join(", ", finnesIkke), "alle", "brukerveiledning finnes på alle språk");
    }

    /// <summary>Vinduet Se/Endre mapping: linjene som vises, kontroll før lagring, og at lagringen bare endrer Kolonner og KildeSql.</summary>
    /// <summary>Feilfilen (1.33): én kolonne per kildekolonne, gruppering etter årsak, tiltak og lesing av feilfiler fra før 1.33.</summary>
    static void TestFeilRapport(List<StegDef> steg)
    {
        string mappe = Path.Combine(Path.GetTempPath(), "kf_feil_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(mappe);
        string forrige = Logg.Mappe;
        try
        {
            Logg.Mappe = mappe;
            var kilde = new System.Data.DataTable();
            kilde.Columns.Add("OKCUNO"); kilde.Columns.Add("OKCUNM"); kilde.Columns.Add("OKCSCD");
            kilde.Rows.Add("10023", "Exsitec; \"AS\"", "IT");
            kilde.Rows.Add("10024", "Linje 1\nLinje 2", "IT");
            kilde.Rows.Add("10025", "Bærum Bil", "ES");
            string sti;
            using (var ff = new FeilFil("kunder"))
            using (var rd = kilde.CreateDataReader())
            {
                int n = 0;
                while (rd.Read())
                {
                    n++;
                    string land = rd.GetString(2);
                    ff.Skriv(n * 10, "OKCUNO=" + rd.GetString(0), "Verdien '" + land + "' finnes ikke i kodemapping land.csv", "OKCSCD → CountryNo", rd);
                }
                sti = ff.Sti;
                Er(ff.Antall, 3, "feilfil: antall rader");
            }
            var dt = FilKilde.Les(sti, 0);
            Er(string.Join(";", dt.Columns.Cast<System.Data.DataColumn>().Select(c => c.ColumnName)), "Rad;Nøkkel;Feil;Felt;OKCUNO;OKCUNM;OKCSCD", "feilfil: kildekolonnene som egne kolonner");
            Er(dt.Rows[0]["OKCUNM"] + "|" + dt.Rows[1]["OKCUNM"] + "|" + dt.Rows[2]["Rad"], "Exsitec; \"AS\"|Linje 1 Linje 2|30", "feilfil: semikolon, anførselstegn og linjeskift i verdier");

            // Filen kan brukes som importfil: kolonnene heter som Kilde i mappingen
            var kunder = steg.First(x => x.Id == "kunder");
            using (var l = FilKilde.Apne(sti, 0))
            {
                var navn = new HashSet<string>(Enumerable.Range(0, l.FieldCount).Select(i => l.GetName(i)), StringComparer.OrdinalIgnoreCase);
                Er(navn.Contains("OKCUNO"), true, "feilfil: kan leses som importfil");
            }

            var r = FeilRapport.Les(sti);
            Er(r.GammeltFormat + "|" + r.Rader.Rows.Count + "|" + r.Grupper.Count, "False|3|2", "feilrapport: rader og grupper");
            Er(r.Grupper[0].Antall + "|" + r.Grupper[0].Feil, "2|Verdien 'IT' finnes ikke i kodemapping land.csv", "feilrapport: flest rader først");
            Er(r.Grupper[0].Tiltak, "Legg til IT i kodemapping\\land.csv med verdien i Visma Business.", "feilrapport: tiltak for kodemapping");
            Er(r.Rader.Select(FeilRapport.GruppeKolonne + " = 1").Length, 2, "feilrapport: filter per gruppe");
            Er(r.Rader.Rows[2]["OKCSCD"] + "|" + r.Rader.Rows[2]["_Felt"] + "|" + r.Rader.Rows[2]["_Nokkel"], "ES|OKCSCD → CountryNo|OKCUNO=10025", "feilrapport: felt, nøkkel og kildeverdi");
            Er(FeilRapport.Tiltak("Ugyldig dato: 20261341", "OKRGDT → CreDt"), "Sjekk verdien i kilden og transformasjonen for OKRGDT → CreDt i Se/Endre mapping.", "feilrapport: tiltak med felt");
            Er(FeilRapport.Tiltak("Verdien '' finnes ikke i kodemapping mva.csv", ""), "Legg til (tom verdi) i kodemapping\\mva.csv med verdien i Visma Business.", "feilrapport: tiltak for tom verdi");
            Sprak.Sett("en");
            Er(FeilRapport.Tiltak(Sprak.T("Verdien '{0}' finnes ikke i kodemapping {1}.csv", "PL", "land"), ""), "Add PL to code mapping\\land.csv with the value in Visma Business.", "feilrapport: tiltak kjennes igjen på engelsk");
            Sprak.Sett("no");

            Er(FeilRapport.StegId(sti) + "|" + FeilRapport.StegId("feil_kunder_20261029_065256.csv") + "|" + (FeilRapport.StegId("annet.csv") == null), "kunder|kunder|True", "feilrapport: steg fra filnavnet");
            var flytt = new StegDef { Kolonner = new List<KolonneDef> { new KolonneDef { Maal = "CountryNo", Kilde = "OKCSCD" }, new KolonneDef { Maal = "CustNo", Kilde = "OKCUNO" } } };
            r.MappedeForst(flytt);
            Er(string.Join(",", r.Kildekolonner), "OKCSCD,OKCUNO,OKCUNM", "feilrapport: mappede kolonner først");

            // Feilfil fra før 1.33: Nokkel;Feil;Kilderad
            string gammel = Path.Combine(mappe, "feil_kunder_gammel.csv");
            File.WriteAllText(gammel, "Nokkel;Feil;Kilderad\r\n\"\";\"Verdien 'IT' finnes ikke i kodemapping land.csv\";\"OKCONO=1 | OKCUNO=10023 | OKCSCD=IT | OKCUNM=A=B\"\r\n", new System.Text.UTF8Encoding(true));
            var g = FeilRapport.Les(gammel);
            Er(g.GammeltFormat + "|" + string.Join(",", g.Kildekolonner) + "|" + g.Rader.Rows[0]["OKCUNM"], "True|OKCONO,OKCUNO,OKCSCD,OKCUNM|A=B", "feilrapport: gammelt format deles i kolonner");

            // Nøkkelen når VB-nøkkelen ikke er beregnet: kildeverdien til første kolonne som hentes fra kilden
            using (var rd = kilde.CreateDataReader())
            {
                rd.Read();
                var ord = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
                for (int i = 0; i < rd.FieldCount; i++) ord[rd.GetName(i)] = i;
                Er(Motor.KildeNokkel(kunder, rd, ord), "OKCUNO=10023", "feilfil: nøkkel fra kilden");
            }
        }
        finally
        {
            Logg.Mappe = forrige;
            Sprak.Sett("no");
            try { Directory.Delete(mappe, true); } catch { }
        }
    }

    /// <summary>1.94: kolonnen Fast verdi i Se/Endre mapping.</summary>
    static void TestFastVerdi(string rot, StegDef kunder)
    {
        var feil = new List<string>();
        var kol = MappingRedigering.Bygg(new List<MappingLinje> {
            new MappingLinje { Maal = "CustNo", M3 = "OKCUNO", Transform = "trim" },
            new MappingLinje { Maal = "CustPrGr", M3 = "OKDISY", FastVerdi = " 101 ", Transform = "trim|lookup:kundeprisgruppe" },
            new MappingLinje { Maal = "Gr", FastVerdi = "5" },
            new MappingLinje { Maal = "Gr2", M3 = "= 7" },
            new MappingLinje { Maal = "ActNo", M3 = "#max", FastVerdi = "3" },
            new MappingLinje { Maal = "Gr3", M3 = "OKCUCD", FastVerdi = "  " } }, feil);
        Er(feil.Count, 0, "fast verdi: ingen feil");
        var pr = kol.First(k => k.Maal == "CustPrGr");
        Er(pr.Konstant + "|" + pr.Kilde + "|" + pr.Transform, "101|OKDISY|trim|lookup:kundeprisgruppe", "fast verdi: går foran M3-feltet, som beholdes");
        Er(kol.First(k => k.Maal == "Gr").Konstant + "|" + KolonneDef.ErMappet(kol.First(k => k.Maal == "Gr")), "5|True", "fast verdi alene er mappet");
        Er(kol.First(k => k.Maal == "Gr2").Konstant, "7", "fast verdi: =verdi i M3-kolonnen virker fortsatt");
        var act = kol.First(k => k.Maal == "ActNo");
        Er(act.Konstant + "|" + (act.Sekvens ?? "null"), "3|null", "fast verdi: går foran sekvens");
        var gr3 = kol.First(k => k.Maal == "Gr3");
        Er((gr3.Konstant ?? "null") + "|" + gr3.Kilde, "null|OKCUCD", "fast verdi: bare mellomrom = M3-feltet brukes");
        Er(MappingRedigering.ManglerISql(kol, "SELECT OKCUNO FROM OCUSMA").Contains("OKDISY"), false, "fast verdi: M3-feltet trengs ikke i spørringen");
        Er(MappingRedigering.Advarsler(kunder, kol, "", true, new List<string> { "OKCUNO", "OKCUCD" }).Count, 0, "fast verdi: M3-feltet trengs ikke i importfilen");
        Er(new MappingLinje { FastVerdi = "1" }.ErTom, false, "fast verdi: linje med bare fast verdi er ikke tom");
        feil.Clear();
        MappingRedigering.Bygg(new List<MappingLinje> { new MappingLinje { Maal = "Gr", Transform = "trim" } }, feil);
        Er(feil.Count == 1 && feil[0].Contains("fast verdi"), true, "fast verdi: transformasjon uten M3-felt eller fast verdi gir feil");

        string mappe = Path.Combine(Path.GetTempPath(), "kf_fast_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(mappe);
        try
        {
            string fil = Path.Combine(mappe, "02_kunder.json");
            File.Copy(Path.Combine(rot, "mapping", "02_kunder.json"), fil);
            MappingLaster.LagreKolonner(fil, kol, kunder.KildeSql);
            string tekst = File.ReadAllText(fil);
            Er(tekst.Contains("\"Maal\": \"CustPrGr\",\n      \"Konstant\": \"101\",\n      \"Kilde\": \"OKDISY\""), true, "fast verdi: lagres med Konstant og Kilde");
            var lf = new List<string>();
            var lest = MappingLaster.LesSteg(mappe, lf)[0];
            var linje = MappingRedigering.Linjer(lest).First(l => l.Maal == "CustPrGr");
            Er(linje.M3 + "|" + linje.FastVerdi, "OKDISY|101", "fast verdi: vises i egen kolonne, M3-feltet står igjen");
            MappingLaster.LagreKolonner(fil, MappingRedigering.Bygg(MappingRedigering.Linjer(lest), lf), lest.KildeSql);
            Er(File.ReadAllText(fil) == tekst && lf.Count == 0, true, "fast verdi: lagring uten endring gir samme fil");
            var tom = MappingRedigering.Linjer(lest);
            tom.First(l => l.Maal == "CustPrGr").FastVerdi = "";
            var uten = MappingRedigering.Bygg(tom, lf).First(k => k.Maal == "CustPrGr");
            Er((uten.Konstant ?? "null") + "|" + uten.Kilde, "null|OKDISY", "fast verdi tømt: M3-feltet brukes igjen");
        }
        finally { try { Directory.Delete(mappe, true); } catch { } }
    }

    /// <summary>1.96: flere importfiler i ett steg, koblet på en nøkkel (MITMAS + MITAUN).</summary>
    static void TestFlereFiler()
    {
        string mappe = Path.Combine(Path.GetTempPath(), "kf_flere_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(mappe);
        try
        {
            string mitmas = Path.Combine(mappe, "MITMAS.csv"), mitaun = Path.Combine(mappe, "MITAUN.csv"), mitpop = Path.Combine(mappe, "MITPOP.csv");
            File.WriteAllText(mitmas, "MMITNO;MMITDS;MMUNMS\nA1;Flis hvit;STK\n A2 ;Lim;KG\nA3;Fuge;STK\n");
            // Flere rader per artikkel: type 2 først, så type 1. A3 finnes ikke.
            File.WriteAllText(mitaun, "MUITNO;MUAUTY;MUALUN;MUCOFA;MMITDS\nA1;2;PAL;100;feil\nA1;1;STK;1;feil\na2;1;KG;1;feil\nA1;1;ESKE;10;feil\n");
            File.WriteAllText(mitpop, "MPITNO;MPPOPN\nA1;ALIAS-1\nA2;ALIAS-2\n");

            Er(FilKoblingRegler.GjettNokkel("MMITNO", new List<string> { "MUCONO", "MUITNO", "MUAUTY" }), "MUITNO", "flere filer: nøkkel gjettes (MMITNO → MUITNO)");
            Er(FilKoblingRegler.GjettNokkel("ITEM", new List<string> { "X", "item" }), "item", "flere filer: samme navn gjettes");
            Er(FilKoblingRegler.GjettNokkel("MMITNO", new List<string> { "MUITDS" }) == null, true, "flere filer: ingen gjetting uten treff");
            Er(KoblingLeser.TolkFilter(" MUAUTY = 1 ; MUALUN=STK", "f").Count, 2, "flere filer: filter med to vilkår");
            Kaster(() => KoblingLeser.TolkFilter("MUAUTY", "f"), "flere filer: ugyldig filter kaster");
            var sjekk = FilKoblingRegler.Sjekk("MITMAS.csv", new List<string> { "MMITNO" }, "", new List<string> { "MITAUN.csv" },
                new List<IList<string>> { new List<string> { "MUITNO" } }, new List<TilleggsFil> { new TilleggsFil { Nokkel = "MUXX", Filter = "MUAUTY=1" } });
            Er(sjekk.Count, 3, "flere filer: sjekk finner manglende nøkkel, ukjent nøkkel og ukjent filterkolonne");

            var inn = new Innstillinger { SqlInstans = "SRV", VbDatabase = "F0001" };
            inn.SettFiler("art", mitmas, "MMITNO", new List<TilleggsFil> {
                new TilleggsFil { Fil = mitaun, Nokkel = "MUITNO", Filter = "MUAUTY=1" },
                new TilleggsFil { Fil = mitpop, Nokkel = "MPITNO" } });
            string innFil = Path.Combine(mappe, "innstillinger.json");
            File.WriteAllText(innFil, "{\"SqlInstans\":\"ANNEN\"}");
            inn.LagreStegKilder(innFil);
            var lest = Innstillinger.Les(innFil);
            var sk = lest.Kilde("art");
            Er(lest.FraFil("art") + "|" + sk.Nokkel + "|" + sk.Tillegg.Count + "|" + sk.Tillegg[0].Filter + "|" + sk.AlleFiler().Count, "True|MMITNO|2|MUAUTY=1|3", "flere filer: lagres og leses i innstillingene");
            inn.SettFiler("art2", mitmas, null, null);
            inn.LagreStegKilder(innFil);
            var art2 = Innstillinger.Les(innFil).Kilde("art2");
            Er(art2.HarTillegg + "|" + (art2.Nokkel ?? "null") + "|" + File.ReadAllText(innFil).Contains("Tillegg\": null"), "False|null|False", "flere filer: én fil har ingen tillegg, og Tillegg skrives ikke");

            var s = new StegDef { Id = "art", Knapp = "Artikler", Nokkel = new List<string> { "ProdNo" } };
            s.SettKolonner(new List<KolonneDef> {
                new KolonneDef { Maal = "ProdNo", Kilde = "MMITNO" }, new KolonneDef { Maal = "Descr", Kilde = "MMITDS" },
                new KolonneDef { Maal = "StSaleUn", Kilde = "MUALUN", FilNr = 2 }, new KolonneDef { Maal = "Inf", Kilde = "MUALUN#MPPOPN", FilNr = 2 } });
            var motor = new Motor(lest, new Transformasjoner(Path.Combine(Program.Rot, "kodemapping"), lest));
            using (var k = motor.ApneKilde(s, 0))
            {
                Er(k.Navn, "MITMAS.csv + MITAUN.csv + MITPOP.csv", "flere filer: navnet viser alle filene");
                Er(Motor.ManglendeKolonner(s, k.Leser).Count, 0, "flere filer: kolonnene fra alle filene finnes");
                var kl = (KoblingLeser)k.Leser;
                Er(kl.Dubletter.Count == 1 && kl.Dubletter[0].Contains("MMITDS"), true, "flere filer: kolonne med samme navn i tilleggsfilen hoppes over");
                var rader = new List<string>();
                while (k.Leser.Read())
                    rader.Add(k.Leser["MMITNO"].ToString().Trim() + "=" + k.Leser["MMITDS"] + "/" + k.Leser["MUALUN"] + "/" + k.Leser["MUCOFA"] + "/" + k.Leser["MPPOPN"]);
                Er(string.Join(" ", rader), "A1=Flis hvit/STK//ALIAS-1 A2=Lim/KG//ALIAS-2 A3=Fuge///", "flere filer: første treff som passer filteret, nøkkel uten store/små og mellomrom, tomt uten treff, bare kolonnene som trengs");
                Er(string.Join(",", kl.UtenTreff()), "1,1", "flere filer: rader uten treff telles per fil");
            }
            using (var k = motor.ApneKilde(s, -1))
                Er(k.Leser.FieldCount + "|" + k.Leser.Read(), "9|False", "flere filer: validering leser bare overskrifter");
            using (var k = motor.ApneKilde(s, 2))
            {
                int n = 0; while (k.Leser.Read()) n++;
                Er(n, 2, "flere filer: forhåndsvisning begrenser hovedfilen");
            }
            inn.SettFiler("art", mitmas, "MMITNO", new List<TilleggsFil> { new TilleggsFil { Fil = mitaun, Nokkel = "FINNESIKKE" } });
            Kaster(() => { using (new Motor(inn, new Transformasjoner(Path.Combine(Program.Rot, "kodemapping"), inn)).ApneKilde(s, 0)) { } }, "flere filer: ukjent nøkkel stopper");

            // Se/Endre mapping: feltet står i kolonnen for sin fil, og bare én fil per linje
            var linjer = MappingRedigering.Linjer(s);
            Er(string.Join(",", linjer.Select(l => l.FilNr)), "1,1,2,2", "flere filer: linjene vet hvilken fil feltet er fra");
            var feil = new List<string>();
            var kol = MappingRedigering.Bygg(linjer, feil);
            Er(feil.Count + "|" + kol[2].FilNr + "|" + (kol[0].FilNr.HasValue ? "satt" : "null"), "0|2|null", "flere filer: FilNr lagres bare for tilleggsfiler");
            MappingRedigering.Bygg(new List<MappingLinje> { new MappingLinje { Maal = "Descr", M3 = "MMITDS", FlereFiler = true } }, feil);
            Er(feil.Count == 1 && feil[0].StartsWith("Linje 1"), true, "flere filer: felt i to Importfil-kolonner gir feil");
            var adv = MappingRedigering.Advarsler(s, new List<KolonneDef> { new KolonneDef { Maal = "Descr", Kilde = "MUALUN" }, new KolonneDef { Maal = "Inf", Kilde = "MMITDS", FilNr = 2 }, new KolonneDef { Maal = "ProdNo", Kilde = "MMITNO" } },
                "", true, new List<IList<string>> { new List<string> { "MMITNO", "MMITDS" }, new List<string> { "MUITNO", "MUALUN" } }, new List<string> { "MITMAS.csv", "MITAUN.csv" });
            Er(adv.Count == 2 && adv[0].Contains("MUALUN") && adv[0].Contains("MITMAS") && adv[1].Contains("MMITDS") && adv[1].Contains("MITAUN"), true, "flere filer: hvert felt sjekkes mot sin fil");
            string mf = Path.Combine(mappe, "17_art.json");
            File.WriteAllText(mf, "{\n  \"Id\": \"art\",\n  \"Kolonner\": []\n}\n");
            MappingLaster.LagreKolonner(mf, kol, null);
            string tekst = File.ReadAllText(mf);
            Er(tekst.Contains("\"Kilde\": \"MUALUN\",\n      \"FilNr\": 2") && !tekst.Contains("\"FilNr\": 1"), true, "flere filer: FilNr skrives i mapping-filen");
            var lestSteg = MappingLaster.LesSteg(mappe, new List<string>()).First(x => x.Id == "art");
            Er(lestSteg.Kolonner[2].FilNr, 2, "flere filer: FilNr leses fra mapping-filen");
        }
        finally { try { Directory.Delete(mappe, true); } catch { } }
    }

    /// <summary>1.95: flere importfelt til ett tekstfelt med #.</summary>
    static void TestFlereFelt(StegDef kunder)
    {
        var feil = new List<string>();
        var kol = MappingRedigering.Bygg(new List<MappingLinje> {
            new MappingLinje { Maal = "CustNo", M3 = "OKCUNO" },
            new MappingLinje { Maal = "Ad1", M3 = "OKCUA1 # OKCUA2", Transform = "trim" },
            new MappingLinje { Maal = "Ad2", M3 = "OKCUA3#OKCUA4", FastVerdi = "X" } }, feil);
        Er(feil.Count, 0, "flere felt: ingen feil");
        var ad1 = kol.First(k => k.Maal == "Ad1");
        Er(ad1.Kilde + "|" + string.Join(",", KolonneDef.Kilder(ad1)), "OKCUA1#OKCUA2|OKCUA1,OKCUA2", "flere felt: lagres som A#B og deles på #");
        Er(KolonneDef.Kilder(kol.First(k => k.Maal == "Ad2")).Count, 0, "flere felt: fast verdi går foran");
        Er(KolonneDef.Kilder(new KolonneDef { Maal = "ActNo", Sekvens = "max" }).Count, 0, "flere felt: sekvens leser ingen felt");
        feil.Clear();
        MappingRedigering.Bygg(new List<MappingLinje> { new MappingLinje { Maal = "Ad1", M3 = "OKCUA1##OKCUA2" }, new MappingLinje { Maal = "Ad2", M3 = "OKCUA3#" } }, feil);
        Er(feil.Count == 2 && feil[0].StartsWith("Linje 1") && feil[1].StartsWith("Linje 2"), true, "flere felt: tomt felt mellom # gir feil");
        feil.Clear();
        var sek = MappingRedigering.Bygg(new List<MappingLinje> { new MappingLinje { Maal = "ActNo", M3 = "#max" } }, feil);
        Er(sek[0].Sekvens + "|" + feil.Count, "max|0", "flere felt: #max er fortsatt sekvens");

        var verdier = new Dictionary<string, object>(StringComparer.OrdinalIgnoreCase) { { "OKCUA1", " Storgata 1 " }, { "OKCUA2", "" }, { "OKCUA3", DBNull.Value }, { "OKCUA4", "Postboks 5" }, { "OKCUNO", 10023 } };
        Func<string, object> hent = n => verdier[n];
        Er(KolonneDef.LesKilde(new KolonneDef { Maal = "Ad1", Kilde = "OKCUA1#OKCUA2#OKCUA3#OKCUA4" }, hent), "Storgata 1 Postboks 5", "flere felt: slått sammen med mellomrom, tomme hoppes over");
        Er(KolonneDef.LesKilde(new KolonneDef { Maal = "Ad1", Kilde = "OKCUA2#OKCUA3" }, hent), "", "flere felt: alle tomme gir tom tekst");
        Er(KolonneDef.LesKilde(new KolonneDef { Maal = "CustNo", Kilde = "OKCUNO" }, hent) is int, true, "flere felt: ett felt gir verdien uendret");
        var k2 = new KolonneDef { Maal = "Ad1", Kilde = "OKCUA1#OKCUA4" };
        Er(KolonneDef.LesKilde(k2, hent) + "|", "Storgata 1 Postboks 5|", "flere felt: samme linje to ganger");
        k2.Kilde = "OKCUA4";
        Er(KolonneDef.LesKilde(k2, hent), "Postboks 5", "flere felt: ny Kilde leses på nytt");

        Er(string.Join(",", MappingRedigering.ManglerISql(kol, "SELECT OKCUNO, OKCUA1 FROM OCUSMA")), "OKCUA2", "flere felt: hvert felt må stå i spørringen");
        var lagt = new List<string>(); var ikke = new List<string>();
        Er(MappingRedigering.LeggTilISelect("SELECT OKCUNO FROM OCUSMA", MappingRedigering.ManglerISql(kol, "SELECT OKCUNO FROM OCUSMA"), lagt, ikke), "SELECT OKCUNO, OKCUA1, OKCUA2 FROM OCUSMA", "flere felt: begge legges inn i SELECT");
        Er(MappingRedigering.Advarsler(kunder, kol, "", true, new List<string> { "OKCUNO", "OKCUA1" }).Any(a => a.Contains("OKCUA2") && !a.Contains("OKCUA3")), true, "flere felt: hvert felt må finnes i importfilen");

        var s = new StegDef { Id = "t", Nokkel = new List<string> { "CustNo" }, HoppOverManglendeKolonner = true };
        s.SettKolonner(kol);
        var tab = new System.Data.DataTable();
        tab.Columns.Add("OKCUNO"); tab.Columns.Add("OKCUA1");
        using (var rd = tab.CreateDataReader())
        {
            var mangler = Motor.ManglendeKolonner(s, rd);
            Er(string.Join(",", mangler), "OKCUA2", "flere felt: manglende felt i kilden");
            var hopp = Motor.HoppOver(s, true, mangler);
            Er(Motor.Hoppes(ad1, hopp) + "|" + mangler.Count, "True|0", "flere felt: linjen hoppes over når ett felt mangler");
        }
        var ord = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase) { { "OKCUA1", 0 }, { "OKCUA2", 1 } };
        var tab2 = new System.Data.DataTable(); tab2.Columns.Add("OKCUA1"); tab2.Columns.Add("OKCUA2"); tab2.Rows.Add("Storgata 1", "Postboks 5");
        var s2 = new StegDef { Id = "t2", Nokkel = new List<string> { "Ad1" } };
        s2.SettKolonner(new List<KolonneDef> { new KolonneDef { Maal = "Ad1", Kilde = "OKCUA1#OKCUA2" } });
        using (var rd = tab2.CreateDataReader())
        {
            rd.Read();
            Er(Motor.KildeNokkel(s2, rd, ord), "OKCUA1#OKCUA2=Storgata 1 Postboks 5", "flere felt: nøkkel i feilfilen");
        }

        var skjema = new Dictionary<string, MaalKolonne>(StringComparer.OrdinalIgnoreCase) {
            { "Ad1", new MaalKolonne { Navn = "Ad1", Type = "varchar" } }, { "CustNo", new MaalKolonne { Navn = "CustNo", Type = "int" } }, { "Ad2", new MaalKolonne { Navn = "Ad2", Type = "int" } } };
        Er(Motor.SammensattIkkeTekst(kol, skjema).Count, 0, "flere felt: til tekstfelt er lov (og fast verdi sjekkes ikke)");
        var tilTall = new List<KolonneDef> { new KolonneDef { Maal = "CustNo", Kilde = "OKCUNO#OKCUA1" }, new KolonneDef { Maal = "Ad1", Kilde = "OKCUA1#OKCUA2" } };
        Er(string.Join(",", Motor.SammensattIkkeTekst(tilTall, skjema)), "OKCUNO#OKCUA1 → CustNo (int)", "flere felt: til et felt som ikke er tekst gir feil");
        Er(new MaalKolonne { Type = "nvarchar" }.ErTekst + "|" + new MaalKolonne { Type = "decimal" }.ErTekst + "|" + new MaalKolonne { Type = "char" }.ErTekst, "True|False|True", "flere felt: tekstfelt kjennes igjen");
    }

    static void TestMappingRedigering(string rot, List<StegDef> steg)
    {
        var kunder = steg.First(s => s.Id == "kunder");
        var linjer = MappingRedigering.Linjer(kunder);
        Er(linjer.Count, kunder.Kolonner.Count, "mappingvindu: én linje per felt");
        Er(linjer[0].Maal + "|" + linjer[0].M3, "ActNo|#max", "mappingvindu: sekvens vises som #max");
        Er(linjer[1].M3 + "|" + linjer[1].Transform, "OKCUNO|trim|nummer:kunde", "mappingvindu: kilde og transformasjon");
        var ordre = steg.First(s => s.Id == "kundeordre");
        var ordTp = MappingRedigering.Linjer(ordre).First(l => l.Maal == "OrdTp");
        Er(ordTp.M3 + "|" + ordTp.FastVerdi, "|1", "mappingvindu: konstant vises i kolonnen Fast verdi");

        // Endre, legge til, tømme en linje og fem ledige linjer nederst
        linjer[2].M3 = "OKCUNM"; linjer[2].Transform = "trim|upper";
        linjer[3].Maal = ""; linjer[3].M3 = ""; linjer[3].Transform = "";
        linjer.Add(new MappingLinje { Maal = "MailAd", M3 = "CEMAIL", Transform = "trim" });
        linjer.Add(new MappingLinje { Maal = "Gr", M3 = "= 5" });
        for (int i = 0; i < MappingRedigering.LedigeLinjer; i++) linjer.Add(new MappingLinje());
        var feil = new List<string>();
        var nye = MappingRedigering.Bygg(linjer, feil);
        Er(feil.Count, 0, "mappingvindu: ingen feil");
        Er(nye.Count, kunder.Kolonner.Count + 1, "mappingvindu: tom linje fjernet, to nye lagt til");
        Er(nye.First(k => k.Maal == "Nm").Transform, "trim|upper", "mappingvindu: endret transformasjon");
        Er(nye.First(k => k.Maal == "Gr").Konstant, "5", "mappingvindu: =verdi blir konstant");
        Er(nye.First(k => k.Maal == "ActNo").Sekvens + "|" + nye.First(k => k.Maal == "ActNo").Merknad.Length, "max|" + kunder.Kolonner[0].Merknad.Length, "mappingvindu: sekvens og merknad beholdes");
        Er(nye.Any(k => k.Maal == "Ad1"), false, "mappingvindu: tømt linje er fjernet");

        feil.Clear();
        MappingRedigering.Bygg(new List<MappingLinje> {
            new MappingLinje { M3 = "OKCUNO" },
            new MappingLinje { Maal = "Nm", M3 = "OKCUNM" }, new MappingLinje { Maal = "nm", M3 = "OKCUA1" },
            new MappingLinje { Maal = "Ad1", Transform = "trim" },
            new MappingLinje { Maal = "ActNo", M3 = "#neste" } }, feil);
        Er(feil.Count, 4, "mappingvindu: fire feil (mangler felt, dobbelt, mangler M3, ugyldig sekvens)");
        Er(feil[0].StartsWith("Linje 1"), true, "mappingvindu: feil med linjenummer: " + feil[0]);
        feil.Clear();
        MappingRedigering.Bygg(new List<MappingLinje> { new MappingLinje(), new MappingLinje() }, feil);
        Er(feil.Count, 1, "mappingvindu: tom mapping gir feil");

        // 1.83: felt i Visma Business som ikke er mappet (bare Maal)
        feil.Clear();
        var umappet = MappingRedigering.Bygg(new List<MappingLinje> {
            new MappingLinje { Maal = "CustNo", M3 = "OKCUNO" }, new MappingLinje { Maal = "Ad3" }, new MappingLinje { Maal = "MailAd", M3 = " " } }, feil);
        Er(feil.Count + "|" + umappet.Count + "|" + umappet.Count(KolonneDef.ErMappet), "0|3|1", "ikke mappet: linje med bare Visma Business-felt lagres uten feil");
        Er(umappet[1].Kilde == null && umappet[1].Konstant == null && umappet[1].Sekvens == null, true, "ikke mappet: ingen kilde, konstant eller sekvens");
        feil.Clear();
        MappingRedigering.Bygg(new List<MappingLinje> { new MappingLinje { Maal = "Ad3" } }, feil);
        Er(feil.Count, 1, "ikke mappet: mapping med bare umappede felt gir feil");
        Er(MappingRedigering.Advarsler(kunder, new List<KolonneDef> { new KolonneDef { Maal = "CustNo" } }, "", true, null).Any(a => a.Contains("CustNo")), true, "ikke mappet: umappet nøkkelfelt varsles");
        var sd = new StegDef();
        sd.SettKolonner(umappet);
        Er(sd.AlleKolonner.Count + "|" + sd.Kolonner.Count + "|" + sd.Kolonner[0].Maal, "3|1|CustNo", "ikke mappet: Kolonner har bare de mappede, AlleKolonner alle");
        Er(string.Join(",", MappingRedigering.Linjer(sd).Select(l => l.Maal)), "CustNo,Ad3,MailAd", "ikke mappet: vises i Se/Endre mapping i filens rekkefølge");
        string umMappe = Path.Combine(Path.GetTempPath(), "kf_umappet_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(umMappe);
        try
        {
            string umFil = Path.Combine(umMappe, "02_kunder.json");
            File.Copy(Path.Combine(rot, "mapping", "02_kunder.json"), umFil);
            var kol = new List<KolonneDef>(kunder.Kolonner);
            kol.Add(new KolonneDef { Maal = "Ad3" });
            MappingLaster.LagreKolonner(umFil, kol, kunder.KildeSql);
            string lagret = File.ReadAllText(umFil);
            Er(lagret.Contains("{\n      \"Maal\": \"Ad3\"\n    }"), true, "ikke mappet: lagres som { \"Maal\": … } i mapping-filen");
            var umFeil = new List<string>();
            var lest = MappingLaster.LesSteg(umMappe, umFeil)[0];
            Er(lest.Kolonner.Count + "|" + lest.AlleKolonner.Count, kunder.Kolonner.Count + "|" + (kunder.Kolonner.Count + 1), "ikke mappet: LesSteg skiller mappede fra alle");
            MappingLaster.LagreKolonner(umFil, MappingRedigering.Bygg(MappingRedigering.Linjer(lest), umFeil), lest.KildeSql);
            Er(File.ReadAllText(umFil) == lagret && umFeil.Count == 0, true, "ikke mappet: lagring uten endring gir samme fil");
        }
        finally { try { Directory.Delete(umMappe, true); } catch { } }

        TestFastVerdi(rot, kunder);
        TestFlereFelt(kunder);
        TestFlereFiler();

        var adv = MappingRedigering.Advarsler(kunder, nye, kunder.KildeSql, false, null);
        Er(adv.Count == 1 && adv[0].Contains("CEMAIL") && !adv[0].Contains("OKCUNM"), true, "mappingvindu: varsler M3-kolonne som mangler i SELECT");
        adv = MappingRedigering.Advarsler(kunder, nye, kunder.KildeSql.Replace("OKCUNO,", "OKCUNO, CEMAIL,"), false, null);
        Er(adv.Count, 0, "mappingvindu: ingen varsel når kolonnen er i SELECT");
        adv = MappingRedigering.Advarsler(kunder, nye.Where(k => k.Maal != "CustNo").ToList(), "", true, new List<string> { "OKCUNM", "okcuno" });
        Er(adv.Count == 2 && adv[0].Contains("CEMAIL") && !adv[0].Contains("OKCUNO") && adv[1].Contains("CustNo"), true, "mappingvindu: varsler kolonner som mangler i filen og nøkkel som ikke er mappet");

        // Feltnavn i Visma Business slik brukerne ser dem, på valgt språk (konfig\vb_feltnavn.csv)
        var fn = VbFeltnavn.Les(Path.Combine(rot, "konfig", "vb_feltnavn.csv"));
        Er(fn.Antall > 150, true, "feltnavn: lest fra konfig\\vb_feltnavn.csv (" + fn.Antall + ")");
        Er(fn.Navn("Actor", "CustNo", 0) + "|" + fn.Navn("Actor", "CustNo", 1) + "|" + fn.Navn("Actor", "CustNo", 2) + "|" + fn.Navn("Actor", "CustNo", 3), "Kundenr|Kundnr.|Kundenr.|Cust. no.", "feltnavn: Actor.CustNo på fire språk");
        Er(fn.Navn("actor", " nm ", 3), "Name", "feltnavn: uavhengig av store/små bokstaver og mellomrom");
        Er(fn.Navn("Ord", "ChDt", 1), "Ändrad datum", "feltnavn: kontrollkolonne fra * i alle tabeller");
        Er(fn.Navn("Actor", "FinnesIkke", 0) + "|" + fn.Navn("Actor", "", 0), "|", "feltnavn: ukjent felt gir tom tekst");
        Er(VbFeltnavn.Les(Path.Combine(rot, "finnes_ikke.csv")).Navn("Actor", "Nm", 0), "", "feltnavn: manglende fil gir tom tekst");
        var utenNavn = new List<string>();
        foreach (var st in steg) foreach (var k in st.Kolonner)
            for (int sp = 0; sp < Sprak.Koder.Length; sp++)
                if (fn.Navn(st.MaalTabell, k.Maal, sp).Length == 0) utenNavn.Add(st.MaalTabell + "." + k.Maal + "/" + Sprak.Koder[sp]);
        Er(string.Join(", ", utenNavn.Distinct()), "", "feltnavn: alle felt i mapping-filene har navn på fire språk");

        // Nye M3-kolonner legges inn i SELECT automatisk
        Func<string, string, string> leggTil = (id, kol) =>
        {
            var lt = new List<string>(); var ikke = new List<string>();
            string r = MappingRedigering.LeggTilISelect(steg.First(x => x.Id == id).KildeSql, new[] { kol }, lt, ikke);
            return ikke.Count > 0 ? "IKKE" : r;
        };
        Er(leggTil("kunder", "OKCUA3").Contains("OKSTAT, OKCUA3 FROM {M3}OCUSMA WHERE"), true, "SELECT: én tabell får kolonnen før FROM");
        Er(leggTil("kontoplan", "EAAIT1").Contains("AS Resultatkonto, EAAIT1 FROM {M3}FCHACC"), true, "SELECT: etter CASE … AS");
        Er(leggTil("hovedbok", "EGAIT4").Contains("EGVTCD, EGAIT4 FROM {M3}FGLEDG"), true, "SELECT: hovedbok med regnestykke i SELECT");
        Er(leggTil("leverandorer", "IDCUA3").Contains("v.IICUCD, m.IDCUA3 FROM {M3}CIDMAS m"), true, "SELECT: flere tabeller, forkortelse fra samme forstavelse (m.)");
        Er(leggTil("leverandorer", "IIDIVI").Contains("v.IICUCD, v.IIDIVI FROM"), true, "SELECT: flere tabeller, forkortelse v.");
        Er(leggTil("leverandorer", "SAADR3"), "IKKE", "SELECT: tabell som er OUTER APPLY, legges ikke inn");
        Er(leggTil("leverandorer", "XXFOO"), "IKKE", "SELECT: ukjent forstavelse ved flere tabeller, legges ikke inn");
        Er(leggTil("kundeordrelinjer", "OBDIA1").Contains("l.OBDWDT, l.OBDIA1 FROM {M3}OOLINE l"), true, "SELECT: ordrelinjer l.");
        Er(leggTil("kundeordrelinjer", "MMITTY").Contains(", m.MMITTY FROM {M3}OOLINE"), true, "SELECT: ordrelinjer m. (LEFT JOIN MITMAS)");
        string res = leggTil("kundereskontro", "ESIVDT");
        Er(res.Contains("AS Nr, ESIVDT FROM {M3}FSLEDG") && res.StartsWith("SELECT t.*, CASE"), true, "SELECT: reskontro legges inn i den indre spørringen (t.*)");
        Er(leggTil("kunder", "OK CUNO"), "IKKE", "SELECT: ugyldig kolonnenavn legges ikke inn");
        var lt2 = new List<string>(); var ikke2 = new List<string>();
        string sql2 = MappingRedigering.LeggTilISelect(kunder.KildeSql, MappingRedigering.ManglerISql(nye, kunder.KildeSql), lt2, ikke2);
        Er(string.Join(",", lt2) + "|" + ikke2.Count + "|" + MappingRedigering.ManglerISql(nye, sql2).Count, "CEMAIL|0|0", "SELECT: bare kolonner som mangler, legges inn");
        Er(MappingRedigering.LeggTilISelect("SELECT A, 'x FROM y' AS B FROM T WHERE C = 1", new[] { "D" }, new List<string>(), new List<string>()), "SELECT A, 'x FROM y' AS B, D FROM T WHERE C = 1", "SELECT: FROM inne i tekst hoppes over");

        // Lagring: alle mapping-filer lagret uendret gir samme innhold, og en endring rører bare Kolonner og KildeSql
        string mappe = Path.Combine(Path.GetTempPath(), "kf_mapping_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(mappe);
        try
        {
            int like = 0;
            foreach (var s in steg)
            {
                string kilde = Path.Combine(rot, "mapping", s.Fil), kopi = Path.Combine(mappe, s.Fil);
                File.Copy(kilde, kopi);
                MappingLaster.LagreKolonner(kopi, s.Kolonner, s.KildeSql);
                string a = Convert.ToBase64String(File.ReadAllBytes(kilde)), b = Convert.ToBase64String(File.ReadAllBytes(kopi));
                if (a == b) like++; else Console.WriteLine("   endret ved lagring: " + s.Fil);
            }
            Er(like, steg.Count, "mappingvindu: lagring uten endring gir nøyaktig samme fil for alle mapping-filer");
            string kopiKunder = Path.Combine(mappe, kunder.Fil);
            string nySql = kunder.KildeSql.Replace("OKCUNO,", "OKCUNO, CEMAIL,");
            MappingLaster.LagreKolonner(kopiKunder, nye, nySql);
            string tekst = File.ReadAllText(kopiKunder);
            Er(tekst.Contains("«kunde»") && !tekst.Contains("\\u00"), true, "mappingvindu: æøå og «» skrives som tekst, ikke \\u-koder");
            Er(tekst.Contains("\n    {\n      \"Maal\": \"ActNo\""), true, "mappingvindu: innrykk med to mellomrom som før");
            var f2 = new List<string>();
            var lest = MappingLaster.LesSteg(mappe, f2).First(s => s.Id == "kunder");
            Er(f2.Count + "|" + lest.Kolonner.Count + "|" + lest.Kolonner.Last().Maal, "0|" + nye.Count + "|Gr", "mappingvindu: lagret mapping leses inn igjen");
            Er(lest.KildeSql.Contains("CEMAIL") && lest.Oversettelser["en"]["Knapp"] == "Import customers" && lest.Nokkel[0] == "CustNo", true, "mappingvindu: KildeSql lagret, oversettelser og nøkkel beholdt");
            var ordreKopi = Path.Combine(mappe, ordre.Fil);
            Er(File.ReadAllText(ordreKopi).Contains("< '77'"), true, "mappingvindu: < og ' i KildeSql skrives som tekst");
        }
        finally { try { Directory.Delete(mappe, true); } catch (Exception) { } }
    }

    /// <summary>Prosjektene (fra 1.73): navnesjekk, nytt prosjekt fra malen, flytting av det gamle oppsettet, kopi og sletting.</summary>
    static void TestKundeLogo()
    {
        Er(KundeLogo.Adresse("www.flisekompaniet.no").ToString(), "https://www.flisekompaniet.no/", "logo: adresse uten https får https");
        Er(KundeLogo.Adresse("http://firma.no/logo.png").ToString(), "http://firma.no/logo.png", "logo: full adresse beholdes");
        Er(KundeLogo.Adresse("") == null && KundeLogo.Adresse("ikke en adresse") == null && KundeLogo.Adresse("ftp://firma.no/x.png") == null, true, "logo: ugyldige adresser avvises");

        var side = new Uri("https://www.firma.no/om/");
        string html = "<html><head><link rel=\"icon\" href=\"/favicon.png\"><link rel='apple-touch-icon' href='touch.png'></head><body>"
            + "<img src=\"/bilder/forside.jpg\" alt=\"Forside\">"
            + "<img class=\"site-logo\" src=\"/assets/logo.svg\">"
            + "<img alt=\"Logo\" src=\"https://cdn.firma.no/logo.png?v=2\">"
            + "<IMG ALT=logo SRC=data:image/png;base64,AAAA>"
            + "</body></html>";
        var k = KundeLogo.Kandidater(html, side);
        Er(string.Join(" | ", k),
            "https://cdn.firma.no/logo.png?v=2 | data:image/png;base64,AAAA | https://www.firma.no/om/touch.png | https://www.firma.no/favicon.png | https://www.firma.no/assets/logo.svg",
            "logo: kandidatene i riktig rekkefølge (logo-bilder, ikon, favicon, SVG sist), uten vanlige bilder");
        Er(KundeLogo.ErSvg("https://x.no/a.SVG?x=1") && KundeLogo.ErSvg("data:image/svg+xml;utf8,<svg/>") && !KundeLogo.ErSvg("https://x.no/a.png"), true, "logo: SVG kjennes igjen");

        byte[] png;
        using (var b = new Bitmap(120, 40))
        using (var ms = new MemoryStream())
        {
            using (var g = Graphics.FromImage(b)) g.Clear(Color.Red);
            b.Save(ms, System.Drawing.Imaging.ImageFormat.Png);
            png = ms.ToArray();
        }
        var data = KundeLogo.DataAdresse("data:image/png;base64," + Convert.ToBase64String(png));
        Er(data != null && data.Length == png.Length, true, "logo: data:-adresse dekodes");
        using (var bilde = KundeLogo.TilBilde(data)) Er(bilde != null && bilde.Width == 120, true, "logo: PNG leses");
        Er(KundeLogo.TilBilde(System.Text.Encoding.UTF8.GetBytes("<svg xmlns='http://www.w3.org/2000/svg'></svg>")) == null, true, "logo: SVG/HTML gir ikke bilde");

        string mappe = Path.Combine(Path.GetTempPath(), "kf_logo_" + Guid.NewGuid().ToString("N"));
        try
        {
            string fil = Path.Combine(mappe, "konfig", KundeLogo.FilNavn);
            using (var bilde = KundeLogo.TilBilde(png)) KundeLogo.Lagre(bilde, fil);
            using (var lest = KundeLogo.Les(fil)) Er(lest != null && lest.Height == 40, true, "logo: lagres og leses igjen");
            File.Delete(fil);
            Er(File.Exists(fil), false, "logo: filen er ikke låst etter lesing");
            Er(KundeLogo.Les(fil) == null, true, "logo: mangler = ingen logo (rammen vises)");
        }
        finally { try { Directory.Delete(mappe, true); } catch (Exception) { } }
    }

    // 1.85: biblioteket med Fra system og malprosjektet uten kilder
    /// <summary>Fra 1.102: navnet på et eget Fra system står i stedet for «M3» i tekstene.</summary>
    static void TestKildesystem()
    {
        string gammel = Sprak.Kode;
        try
        {
            Sprak.Sett("no");
            Sprak.Kildesystem = null;
            Er(Sprak.T("Avstem M3 mot Visma Business"), "Avstem M3 mot Visma Business", "kildesystem: uten eget system står M3");
            Er(Sprak.KildeNavn, "M3", "kildesystem: KildeNavn uten eget system");
            Sprak.Kildesystem = "On Property";
            Er(Sprak.T("Avstem M3 mot Visma Business"), "Avstem On Property mot Visma Business", "kildesystem: knappen Avstem");
            Er(Sprak.T("M3-database"), "On Property-database", "kildesystem: M3- foran et ord");
            Er(Sprak.T("Kildekolonnen {0} finnes ikke i M3-spørringen", "OKCUNO M3"), "Kildekolonnen OKCUNO M3 finnes ikke i On Property-spørringen", "kildesystem: argumentene byttes ikke");
            Er(Sprak.ByttKilde("PrM3b M3FIL {M3}OCUSMA M3BE M3"), "PrM3b M3FIL {M3}OCUSMA M3BE On Property", "kildesystem: bare M3 som eget ord");
            Er(Sprak.KildeNavn, "On Property", "kildesystem: KildeNavn");
            Sprak.Sett("en");
            Er(Sprak.T("Avstem M3 mot Visma Business"), "Reconcile On Property with Visma Business", "kildesystem: også på engelsk");
            Sprak.Sett("no");
            Er(Sprak.BeholdM3.All(Sprak.Finnes) + "", "True", "kildesystem: unntakene finnes i SprakTekster");
            Er(Sprak.T("M3 (fil)"), "M3 (fil)", "kildesystem: valget M3 (fil) beholdes");
            Sprak.Kildesystem = "  ";
            Er(Sprak.KildeNavn, "M3", "kildesystem: blankt navn = M3");
        }
        finally { Sprak.Kildesystem = null; Sprak.Sett(gammel); }
    }

    static void TestFraSystemer(string ekteRot)
    {
        string rot = Path.Combine(Path.GetTempPath(), "kf_frasys_" + Guid.NewGuid().ToString("N"));
        string gammelRot = Program.Rot, gammelProsjekt = Program.ProsjektMappe;
        try
        {
            // Programmappe med M3-malen (kopi av den ekte malen) og et malprosjekt MAL uten kilder
            foreach (var d in new[] { "konfig", "mapping", "kodemapping" }) Directory.CreateDirectory(Path.Combine(rot, d));
            foreach (var f in Directory.GetFiles(Path.Combine(ekteRot, "mapping"), "*.json")) File.Copy(f, Path.Combine(rot, "mapping", Path.GetFileName(f)));
            foreach (var f in Directory.GetFiles(Path.Combine(ekteRot, "kodemapping"), "*.csv").Where(f => !Prosjekter.ErNummerkart(f))) File.Copy(f, Path.Combine(rot, "kodemapping", Path.GetFileName(f)));
            File.Copy(Path.Combine(ekteRot, "konfig", "innstillinger.eksempel.json"), Path.Combine(rot, "konfig", "innstillinger.eksempel.json"));
            Program.Rot = rot; Program.ProsjektMappe = null;
            string malMappe = Prosjekter.Opprett(rot, "MAL", null, null);
            // Gjør MAL nøytralt: kilde og transformasjon bort, KildeSql tom, FraSystem = INGEN, kodemapping tom
            string malKunder = Path.Combine(malMappe, "mapping", "02_kunder.json");
            var js = new System.Web.Script.Serialization.JavaScriptSerializer();
            var d0 = (Dictionary<string, object>)js.DeserializeObject(File.ReadAllText(malKunder));
            d0["KildeSql"] = ""; d0["Sortering"] = "";
            d0["Kolonner"] = ((object[])d0["Kolonner"]).Cast<Dictionary<string, object>>()
                .Select(k => k.ContainsKey("Kilde") ? (object)new Dictionary<string, object> { { "Maal", k["Maal"] } } : k)
                .Concat(new object[] { new Dictionary<string, object> { { "Maal", "Ad3" } } }).ToList();
            File.WriteAllText(malKunder, Json.Skriv(d0, "\n") + "\n");
            foreach (var f in Directory.GetFiles(Path.Combine(malMappe, "kodemapping"))) File.Delete(f);
            var malInn = Innstillinger.Les(Path.Combine(malMappe, "konfig", "innstillinger.json"));
            malInn.FraSystem = Innstillinger.SystemIngen; malInn.LagreFraSystem(Path.Combine(malMappe, "konfig", "innstillinger.json"));
            malInn = Innstillinger.Les(Path.Combine(malMappe, "konfig", "innstillinger.json"));
            Er(malInn.ErMal + "|" + malInn.KunFil + "|" + malInn.ErM3 + "|" + malInn.FraSystemVisning, "True|True|False|Ingen (mal)", "Fra system: malprosjektet har ingen Fra system");
            Er(Prosjekter.ErMal(rot, "mal") && !Prosjekter.ErMal(rot, "Finnes ikke"), true, "Fra system: MAL kjennes igjen som malprosjekt");

            // Listen: M3 og M3 (fil) er innebygde
            var liste = FraSystemer.Liste(rot);
            Er(string.Join(",", liste.Select(s => s.Id)) + "|" + liste[0].Mappe.Equals(rot) + "|" + liste[1].KunFil, "M3,M3FIL|True|True", "Fra system: M3 og M3 (fil) er innebygde med malen i programmappen");
            Er(FraSystemer.SjekkNavn(rot, "") != null && FraSystemer.SjekkNavn(rot, "m3") != null && FraSystemer.SjekkNavn(rot, "INGEN") != null && FraSystemer.SjekkNavn(rot, "A/B") != null && FraSystemer.SjekkNavn(rot, "Visma Global") == null, true, "Fra system: navnesjekk (tomt, reservert, ugyldig tegn, gyldig)");

            // Prosjekt fra MAL med M3: kildene fra malen flettes inn, tomme linjer følger etter
            var m3 = FraSystemer.Finn(rot, "M3");
            string p1 = Prosjekter.Opprett(rot, "Kunde M3", "MAL", m3, null);
            var lest = MappingLaster.LesSteg(Path.Combine(p1, "mapping"), new List<string>()).First(s => s.Id == "kunder");
            var mal = MappingLaster.LesSteg(Path.Combine(rot, "mapping"), new List<string>()).First(s => s.Id == "kunder");
            Er(lest.KildeSql == mal.KildeSql && lest.Sortering == mal.Sortering, true, "Fra system M3: KildeSql og Sortering fra malen");
            Er(string.Join(",", lest.Kolonner.Select(k => k.Maal + "=" + MappingRedigering.M3Tekst(k) + "|" + k.Transform)), string.Join(",", mal.Kolonner.Select(k => k.Maal + "=" + MappingRedigering.M3Tekst(k) + "|" + k.Transform)), "Fra system M3: de mappede linjene er som i malen");
            Er(lest.AlleKolonner.Count + "|" + lest.AlleKolonner.Last().Maal, (mal.Kolonner.Count + 1) + "|Ad3", "Fra system M3: feltene som ikke er mappet, står igjen etter");
            Er(lest.Beskrivelse, mal.Beskrivelse, "Fra system M3: beskrivelsen fra malen");
            var inn1 = Innstillinger.Les(Path.Combine(p1, "konfig", "innstillinger.json"));
            Er(inn1.FraSystem + "|" + inn1.ErM3 + "|" + inn1.KunFil, "M3|True|False", "Fra system M3: lagret i prosjektets innstillinger");
            Er(File.Exists(Path.Combine(p1, "kodemapping", "land.csv")), true, "Fra system M3: kodemappingen fra malen");
            string avst = File.ReadAllText(Path.Combine(p1, "mapping", "avstemming.json"));
            Er(avst.Contains("OCUSMA"), true, "Fra system M3: avstemmingen har KildeSql fra malen");
            var p1b = Prosjekter.Opprett(rot, "Kunde M3 fil", "MAL", FraSystemer.Finn(rot, "M3FIL"), null);
            Er(Innstillinger.Les(Path.Combine(p1b, "konfig", "innstillinger.json")).KunFil, true, "Fra system M3 (fil): bare fil");

            // Nytt Fra system: tomt, prosjektet får mappingen fra MAL uten kilder
            var ny = FraSystemer.Opprett(rot, "Visma Global", FraSystemDef.TypeFil);
            Er(File.Exists(Path.Combine(rot, "FraSystemer", "Visma Global", "system.json")) && FraSystemer.Finn(rot, "visma global") != null, true, "Fra system: nytt system lagres i FraSystemer");
            Er(FraSystemer.SjekkNavn(rot, "visma global") != null, true, "Fra system: navnet finnes allerede");
            Er(FraSystemer.Finn(rot, "Visma Global").Visning, "Visma Global (bare fil)", "Fra system: visningsnavn med type");
            string p2 = Prosjekter.Opprett(rot, "Kunde VG", "MAL", ny, null);
            var inn2 = Innstillinger.Les(Path.Combine(p2, "konfig", "innstillinger.json"));
            Er(inn2.FraSystem + "|" + inn2.FraSystemNavn + "|" + inn2.KunFil + "|" + inn2.ErM3 + "|" + inn2.FraSystemVisning, "Visma Global|Visma Global|True|False|Visma Global", "Fra system nytt: navn og type i innstillingene");
            var vg = MappingLaster.LesSteg(Path.Combine(p2, "mapping"), new List<string>()).First(s => s.Id == "kunder");
            Er(vg.KildeSql + "|" + vg.Kolonner.Count(k => !string.IsNullOrEmpty(k.Kilde)), "|0", "Fra system nytt: ingen kilder fra M3");

            // Fyll inn en kilde og lagre tilbake som Fra system, og bruk det i et nytt prosjekt
            string vgFil = Path.Combine(p2, "mapping", "02_kunder.json");
            var kol = new List<KolonneDef>(vg.AlleKolonner);
            kol.First(k => k.Maal == "CustNo").Kilde = "Kundenr";
            kol.First(k => k.Maal == "Nm").Kilde = "Navn"; kol.First(k => k.Maal == "Nm").Transform = "trim";
            MappingLaster.LagreKolonner(vgFil, kol, "SELECT Kundenr, Navn FROM Kunde");
            Er(FraSystemer.LagreFraProsjekt(FraSystemer.Finn(rot, "Visma Global"), p2, null) >= 2, true, "Fra system: lagret tilbake fra prosjektet");
            string lagretVg = File.ReadAllText(Path.Combine(rot, "FraSystemer", "Visma Global", "mapping", "02_kunder.json"));
            Er(lagretVg.Contains("\"Kundenr\"") && !lagretVg.Contains("\"Ad3\""), true, "Fra system: bare de mappede linjene lagres i systemet");
            string fikk = "";
            try { FraSystemer.LagreFraProsjekt(m3, p1, null); } catch (InvalidOperationException ex) { fikk = ex.Message; }
            Er(fikk.Length > 0, true, "Fra system: M3 kan ikke lagres tilbake");
            string p3 = Prosjekter.Opprett(rot, "Kunde VG 2", "MAL", FraSystemer.Finn(rot, "Visma Global"), null);
            var vg2 = MappingLaster.LesSteg(Path.Combine(p3, "mapping"), new List<string>()).First(s => s.Id == "kunder");
            Er(vg2.KildeSql + "|" + vg2.Kolonner.First(k => k.Maal == "Nm").Kilde + "|" + vg2.Kolonner.First(k => k.Maal == "Nm").Transform + "|" + vg2.Kolonner[0].Maal,
                "SELECT Kundenr, Navn FROM Kunde|Navn|trim|ActNo", "Fra system: neste prosjekt får den lagrede mappingen");
            Er(vg2.AlleKolonner.Count(k => k.Maal == "CustNo"), 1, "Fra system: ingen dobbel linje etter fletting");
        }
        finally
        {
            Program.Rot = gammelRot; Program.ProsjektMappe = gammelProsjekt;
            try { Directory.Delete(rot, true); } catch { }
        }
    }

    static void TestProsjekter()
    {
        // 1.84: nye prosjekter kopieres fra MAL som standard
        Er(Prosjekter.StandardKopi(new List<string> { "Flisekompaniet", "mal", "TEST 1" }), "mal", "prosjekter: MAL velges som standard for kopi (uansett store/små bokstaver)");
        Er(Prosjekter.StandardKopi(new List<string> { "Flisekompaniet", "MAL kopi" }) == null && Prosjekter.StandardKopi(null) == null, true, "prosjekter: uten MAL er ingen kopi valgt");
        string rot = Path.Combine(Path.GetTempPath(), "kf_prosj_" + Guid.NewGuid().ToString("N"));
        string gammelRot = Program.Rot, gammelProsjekt = Program.ProsjektMappe;
        try
        {
            foreach (var d in new[] { "konfig", "mapping", "kodemapping", "logg" }) Directory.CreateDirectory(Path.Combine(rot, d));
            File.WriteAllText(Path.Combine(rot, "mapping", "02_kunder.json"), "{\"Id\":\"kunder\"}");
            File.WriteAllText(Path.Combine(rot, "kodemapping", "land.csv"), "NO;578\n");
            File.WriteAllText(Path.Combine(rot, "kodemapping", "land.csv.bak"), "NO;47\n");
            File.WriteAllText(Path.Combine(rot, "kodemapping", "nummerkart_kunde.csv"), "10023;10023\n");
            File.WriteAllText(Path.Combine(rot, "konfig", "innstillinger.eksempel.json"), "{\"Sprak\":\"no\",\"Firma\":100}");
            File.WriteAllText(Path.Combine(rot, "konfig", "innstillinger.json"),
                "{\"Sprak\":\"en\",\"Firma\":555,\"StegKilder\":[{\"Steg\":\"kunder\",\"BrukSql\":false,\"Fil\":\"C:\\\\Kunde\\\\kunder.xlsb\"}],\"DataImport\":{\"Tabell\":\"Actor\",\"FraFil\":true,\"Fil\":\"C:\\\\Kunde\\\\x.csv\"}}");
            File.WriteAllText(Path.Combine(rot, "logg", "feil_kunder_20261105_091736.csv"), "Rad;Nøkkel\n");

            Er(Prosjekter.Liste(rot).Count, 0, "prosjekter: ingen til å begynne med");
            Er(Prosjekter.HarGammeltOppsett(rot), true, "prosjekter: gammelt oppsett oppdages");
            Er(Prosjekter.DialogSprak(rot), "en", "prosjekter: dialogspråket fra det gamle oppsettet");
            Er(Prosjekter.SjekkNavn(rot, "") != null, true, "prosjekter: tomt navn avvises");
            Er(Prosjekter.SjekkNavn(rot, "A/B") != null && Prosjekter.SjekkNavn(rot, "a:b") != null && Prosjekter.SjekkNavn(rot, "..") != null, true, "prosjekter: ugyldige tegn avvises");
            Er(Prosjekter.SjekkNavn(rot, "con") != null && Prosjekter.SjekkNavn(rot, "LPT1.txt") != null, true, "prosjekter: reserverte Windows-navn avvises");
            Er(Prosjekter.SjekkNavn(rot, new string('x', 61)) != null, true, "prosjekter: for langt navn avvises");
            Er(Prosjekter.SjekkNavn(rot, "Flisekompaniet AS 2026"), null, "prosjekter: vanlig navn med mellomrom godtas");

            // Første prosjekt: det gamle oppsettet flyttes inn
            var meld = new List<string>();
            string p1 = Prosjekter.Opprett(rot, " Flisekompaniet ", null, meld.Add);
            Er(Path.GetFileName(p1), "Flisekompaniet", "prosjekter: navnet trimmes");
            Er(Directory.Exists(Path.Combine(p1, "Kundefiler")), true, "prosjekter: Kundefiler lages");
            Er(Directory.Exists(Path.Combine(p1, "Backup")), true, "prosjekter: Backup lages (fra 1.75)");
            Er(File.Exists(Path.Combine(p1, "mapping", "02_kunder.json")) && File.Exists(Path.Combine(p1, "kodemapping", "land.csv")), true, "prosjekter: mapping og kodemapping kopiert");
            Er(File.Exists(Path.Combine(p1, "kodemapping", "nummerkart_kunde.csv")), true, "prosjekter: nummerkartet følger med det gamle oppsettet");
            Er(File.Exists(Path.Combine(rot, "kodemapping", "nummerkart_kunde.csv")), false, "prosjekter: nummerkartet er fjernet fra malen");
            Er(File.Exists(Path.Combine(rot, "konfig", "innstillinger.json")), false, "prosjekter: gamle innstillinger er fjernet fra programmappen");
            Er(Innstillinger.Les(Path.Combine(p1, "konfig", "innstillinger.json")).Firma, 555, "prosjekter: innstillingene er flyttet inn");
            Er(Innstillinger.Les(Path.Combine(p1, "konfig", "innstillinger.json")).FraFil("kunder"), true, "prosjekter: filvalget beholdes når det gamle oppsettet flyttes");
            Er(File.Exists(Path.Combine(p1, "logg", "feil_kunder_20261105_091736.csv")), true, "prosjekter: loggen er kopiert inn");
            Er(meld.Count, 1, "prosjekter: flyttingen logges");
            Er(Prosjekter.HarGammeltOppsett(rot), false, "prosjekter: det gamle oppsettet flyttes bare én gang");
            Er(Prosjekter.SjekkNavn(rot, "FLISEKOMPANIET") != null, true, "prosjekter: navn som finnes (uansett store/små bokstaver) avvises");

            // Nytt prosjekt fra malen
            string p2 = Prosjekter.Opprett(rot, "Tom mal", null, null);
            Er(Innstillinger.Les(Path.Combine(p2, "konfig", "innstillinger.json")).Firma, 100, "prosjekter: nytt prosjekt får eksempelinnstillingene");
            Er(File.Exists(Path.Combine(p2, "kodemapping", "nummerkart_kunde.csv")) || File.Exists(Path.Combine(p2, "kodemapping", "land.csv.bak")), false, "prosjekter: malen gir ikke nummerkart eller .bak");

            // Kopi av et prosjekt: innstillinger, mapping og kodemapping, men ikke nummerkart, logg, kundefiler eller filvalg
            File.WriteAllText(Path.Combine(p1, "Kundefiler", "kunder.xlsb"), "x");
            File.WriteAllText(Path.Combine(p1, "mapping", "02_kunder.json"), "{\"Id\":\"kunder\",\"Endret\":1}");
            File.WriteAllText(Path.Combine(p1, "konfig", "logo.png"), "x");
            string p3 = Prosjekter.Opprett(rot, "Kopi", "flisekompaniet", null);
            var inn3 = Innstillinger.Les(Path.Combine(p3, "konfig", "innstillinger.json"));
            Er(inn3.Firma + "|" + inn3.Sprak, "555|en", "prosjekter: kopien har innstillingene");
            Er(inn3.FraFil("kunder") + "|" + (inn3.DataImport == null ? "" : inn3.DataImport.Fil), "False|", "prosjekter: kopien henter fra SQL og peker ikke på filer i det andre prosjektet");
            Er(File.ReadAllText(Path.Combine(p3, "mapping", "02_kunder.json")).Contains("Endret"), true, "prosjekter: kopien har mappingen fra prosjektet");
            Er(File.Exists(Path.Combine(p3, "kodemapping", "nummerkart_kunde.csv")), false, "prosjekter: nummerkart kopieres ikke");
            Er(File.Exists(Path.Combine(p3, "konfig", "logo.png")), false, "prosjekter: kundelogoen kopieres ikke (fra 1.82: kopien viser «Kundelogo her»)");
            Er(Directory.GetFiles(Path.Combine(p3, "logg")).Length + Directory.GetFiles(Path.Combine(p3, "Kundefiler")).Length, 0, "prosjekter: logg og kundefiler kopieres ikke");
            Kaster(() => Prosjekter.Opprett(rot, "Kopi2", "Finnes ikke", null), "prosjekter: kopi fra prosjekt som ikke finnes");
            Er(Prosjekter.Finnes(rot, "Kopi2"), false, "prosjekter: ingen halvferdig mappe etter feil");
            Er(string.Join(",", Prosjekter.Liste(rot)), "Flisekompaniet,Kopi,Tom mal", "prosjekter: listen er sortert");

            // Prosjektene er uavhengige: stiene peker inn i prosjektmappen
            Program.Rot = rot; Program.ProsjektMappe = p3;
            Er(Program.KonfigFil.StartsWith(p3) && Program.MappingMappe.StartsWith(p3) && Program.KodeMappe.StartsWith(p3) && Program.LoggMappe.StartsWith(p3), true, "prosjekter: alle stier er i prosjektmappen");
            Er(Program.KundefilMappe, Path.Combine(p3, "Kundefiler"), "prosjekter: Kundefiler i prosjektet");
            Er(Program.ProsjektNavn, "Kopi", "prosjekter: prosjektnavnet");
            Er(Program.BackupMappe, Path.Combine(p3, "Backup"), "prosjekter: backup-mappen i prosjektet");
            Er(Motor.BrukProsjektBackup(Program.BackupMappe, ".") && Motor.BrukProsjektBackup(Program.BackupMappe, "localhost\\SQLEXPRESS") && Motor.BrukProsjektBackup(Program.BackupMappe, Environment.MachineName),
                true, "prosjekter: lokal SQL-instans bruker prosjektets backup-mappe");
            Er(Motor.BrukProsjektBackup(Program.BackupMappe, "sqlsrv01\\VB") || Motor.BrukProsjektBackup(null, "."), false, "prosjekter: ekstern SQL-instans eller uten prosjekt bruker BackupMappe som før");
            Er(new Motor(new Innstillinger { SqlInstans = "." }, null) { ProsjektBackupMappe = Program.BackupMappe }.FinnBackupMappe(), Path.Combine(p3, "Backup"), "prosjekter: Gjenopprett åpner prosjektets backup-mappe");
            new Innstillinger { Sprak = "da" }.LagreSprak(Program.KonfigFil);
            Er(Innstillinger.Les(Path.Combine(p1, "konfig", "innstillinger.json")).Sprak, "en", "prosjekter: lagring i ett prosjekt endrer ikke et annet");

            // Sist åpnet og sletting
            Prosjekter.LagreSist(rot, "Kopi");
            Er(Prosjekter.LesSist(rot) + "|" + Prosjekter.DialogSprak(rot), "Kopi|da", "prosjekter: sist åpnet og språket derfra");
            Kaster(() => Prosjekter.Slett(rot, "..\\Flisekompaniet"), "prosjekter: sletting utenfor Prosjekter avvises");
            Kaster(() => Prosjekter.Slett(rot, "Finnes ikke"), "prosjekter: sletting av prosjekt som ikke finnes");
            File.SetAttributes(Path.Combine(p1, "Kundefiler", "kunder.xlsb"), FileAttributes.ReadOnly);
            Prosjekter.Slett(rot, "Kopi");
            Prosjekter.Slett(rot, "Flisekompaniet");
            Er(string.Join(",", Prosjekter.Liste(rot)) + "|" + Directory.Exists(p1) + "|" + (Prosjekter.LesSist(rot) == null), "Tom mal|False|True", "prosjekter: slettet med alt innhold (også skrivebeskyttet), sist åpnet glemmes");
            Er(File.Exists(Path.Combine(rot, "mapping", "02_kunder.json")), true, "prosjekter: malen i programmappen røres ikke ved sletting");
            Er(GitArkiv.ErForbudt("Prosjekter/Flisekompaniet/mapping/02_kunder.json") && GitArkiv.ErForbudt("konfig/sist_prosjekt.txt"), true, "prosjekter: sendes ikke til GitHub");

            // Fra 1.74: Flisekompaniet forberedt med egen mapping og kodemapping (malen er satt tilbake til standard), resten flyttes inn
            string rot2 = rot + "_2";
            try
            {
                foreach (var d in new[] { "konfig", "mapping", "kodemapping", "logg" }) Directory.CreateDirectory(Path.Combine(rot2, d));
                File.WriteAllText(Path.Combine(rot2, "mapping", "02_kunder.json"), "{\"Id\":\"kunder\",\"Mal\":1}");
                File.WriteAllText(Path.Combine(rot2, "mapping", "03_leverandorer.json"), "{\"Id\":\"leverandorer\"}");
                File.WriteAllText(Path.Combine(rot2, "kodemapping", "valuta.csv"), "NOK;578\n");
                File.WriteAllText(Path.Combine(rot2, "kodemapping", "nummerkart_kunde.csv"), "1;1\n");
                File.WriteAllText(Path.Combine(rot2, "konfig", "innstillinger.json"), "{\"Firma\":777}");
                File.WriteAllText(Path.Combine(rot2, "logg", "feil_kunder_1.csv"), "x");
                string fk = Prosjekter.ProsjektMappe(rot2, Prosjekter.ForsteProsjekt);
                Directory.CreateDirectory(Path.Combine(fk, "mapping")); Directory.CreateDirectory(Path.Combine(fk, "kodemapping"));
                File.WriteAllText(Path.Combine(fk, "mapping", "02_kunder.json"), "{\"Id\":\"kunder\",\"Toms\":1}");
                File.WriteAllText(Path.Combine(fk, "kodemapping", "valuta.csv"), "NOK;47\n");
                Er(Prosjekter.HarGammeltOppsett(rot2), true, "prosjekter: forberedt Flisekompaniet uten innstillinger regnes som gammelt oppsett");
                Prosjekter.FlyttGammeltOppsett(rot2, Prosjekter.ForsteProsjekt, null);
                Er(File.ReadAllText(Path.Combine(fk, "mapping", "02_kunder.json")).Contains("Toms") && File.ReadAllText(Path.Combine(fk, "kodemapping", "valuta.csv")).Contains("47"), true, "prosjekter: forberedte filer i Flisekompaniet beholdes");
                Er(File.Exists(Path.Combine(fk, "mapping", "03_leverandorer.json")) && File.Exists(Path.Combine(fk, "kodemapping", "nummerkart_kunde.csv")) && File.Exists(Path.Combine(fk, "logg", "feil_kunder_1.csv")) && Directory.Exists(Path.Combine(fk, "Kundefiler")), true, "prosjekter: det som mangler, kopieres inn (mapping, nummerkart, logg, Kundefiler)");
                Er(Innstillinger.Les(Path.Combine(fk, "konfig", "innstillinger.json")).Firma + "|" + File.Exists(Path.Combine(rot2, "konfig", "innstillinger.json")) + "|" + File.Exists(Path.Combine(rot2, "kodemapping", "nummerkart_kunde.csv")), "777|False|False", "prosjekter: innstillingene flyttet, nummerkart fjernet fra malen");
                Er(File.ReadAllText(Path.Combine(rot2, "mapping", "02_kunder.json")).Contains("Mal") && Prosjekter.HarGammeltOppsett(rot2) == false, true, "prosjekter: malen står urørt, og flyttingen skjer bare én gang");
            }
            finally { try { Directory.Delete(rot2, true); } catch (Exception) { } }
        }
        finally
        {
            Program.Rot = gammelRot; Program.ProsjektMappe = gammelProsjekt;
            try { foreach (var f in Directory.GetFiles(rot, "*", SearchOption.AllDirectories)) File.SetAttributes(f, FileAttributes.Normal); Directory.Delete(rot, true); } catch (Exception) { }
        }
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
        // Aktiv/deaktivert er brukerens valg i vinduet, så testen krever ikke at alle steg er aktive
        Er(steg.All(s => s.Aktiv.HasValue), true, "alle steg har Aktiv");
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
        // Fra 1.97: lookup uten treff gir 999 (filen har ingen *-linje), og verdiene meldes per fil
        tf.IngenTreff();
        Er(tf.Bruk("XYZ", "lookup:valuta"), "999", "lookup uten treff gir 999");
        Er(tf.Bruk("XYZ", "trim|lookup:valuta|int"), 999, "lookup uten treff gir 999 som tall");
        Er(tf.Bruk("ABC", "lookup:valuta"), "999", "lookup uten treff, annen verdi");
        Er(tf.Bruk("99", "trim|lookup:betalingsbetingelser"), "1", "lookup uten treff: *-linjen i filen går foran 999");
        Er(tf.Bruk("NOK", "trim|lookup:valuta"), "578", "lookup med treff er uendret");
        var ingen = tf.IngenTreff();
        Er(ingen.Count, 1, "lookup uten treff: én melding per kodemapping-fil");
        Er(ingen.Count == 1 && ingen[0].Contains("valuta.csv") && ingen[0].Contains("XYZ (2)") && ingen[0].Contains("ABC (1)") && ingen[0].Contains("999")
            && ingen[0].IndexOf("XYZ") < ingen[0].IndexOf("ABC"), true, "lookup uten treff: verdiene med antall, flest først");
        Er(tf.IngenTreff().Count, 0, "lookup uten treff: listen tømmes etter melding");
        Er(tf.Bruk("XYZ", "lookupellersamme:valuta"), "XYZ", "lookupellersamme er uendret");
        Er(tf.IngenTreff().Count, 0, "lookupellersamme meldes ikke");
        Er(tf.Bruk("3000 ", "trim|lookupellersamme:konto|int"), 3000, "konto ellersamme int");
        Er(tf.Bruk(20240131m, "date"), 20240131, "dato fra decimal");
        Er(tf.Bruk(0, "date"), 0, "dato 0");
        Kaster(() => tf.Bruk(20241399, "date"), "ugyldig dato kaster");
        Er(tf.Bruk("1 234,50", "decimal"), 1234.50m, "desimal med komma");
        Er(tf.Bruk(-15.5m, "negate"), 15.5m, "negate");
        Er(tf.Bruk("Abcdefgh", "left:3"), "Abc", "left");
        Er(tf.Bruk("", "default:X"), "X", "default");
        Er(tf.Bruk(DBNull.Value, "trim|nullhvistom"), null, "nullhvistom");
        Er(string.Join(",", new object[] { "x", "X ", "", DBNull.Value, "1", "0" }.Select(v => tf.Bruk(v, "trim|bool01"))), "1,1,0,0,1,0", "bool01: x = avkrysset, blank = 0");
        // 1.90: vboppslag mot en tabell i Visma Business (her en falsk Cur-tabell)
        int vbLest = 0;
        tf.VbOppslag = (tab, kol, ver) => { vbLest++; return new Dictionary<string, object>(StringComparer.OrdinalIgnoreCase) { { "NOK", 47 }, { "SEK", 46 } }; };
        Er(tf.Bruk("NOK", "trim|vboppslag:Cur.ISO.CurNo") + "|" + tf.Bruk("sek ", "trim|vboppslag:Cur.ISO.CurNo") + "|" + (tf.Bruk("", "trim|vboppslag:Cur.ISO.CurNo") == null) + "|" + vbLest, "47|46|True|1", "vboppslag: ISO → CurNo, blank = null, tabellen leses én gang");
        try { tf.Bruk("XYZ", "vboppslag:Cur.ISO.CurNo"); Er("ingen feil", "feil", "vboppslag: ukjent kode feiler"); }
        catch (ArgumentException ex) { Er(ex.Message.Contains("'XYZ'"), true, "vboppslag: ukjent kode feiler med verdien"); }
        try { tf.Bruk("NOK", "vboppslag:Cur;DROP.ISO.CurNo"); Er("ingen feil", "feil", "vboppslag: ugyldig navn stoppes"); }
        catch (ArgumentException) { Er(true, true, "vboppslag: ugyldig navn stoppes"); }
        tf.VbOppslag = null;
        Kaster(() => tf.Bruk("a", "finnesikke"), "ukjent transformasjon kaster");

        Er(tf.Bruk("10023", "trim|nummer:kunde"), 10023, "kunde rent tall beholdes");
        Er(tf.Bruk("K-77", "trim|nummer:kunde"), 900000, "kunde med bokstav får nytt");
        Er(tf.Bruk("K-78", "trim|nummer:kunde"), 900001, "neste nye kunde");
        Er(tf.Bruk("K-77", "trim|nummer:kunde"), 900000, "samme kunde samme nummer");
        Er(tf.Bruk("950000", "trim|nummer:kunde"), 950000, "kunde: tall over serien beholdes også (fra 1.69)");
        Er(tf.Bruk("123", "trim|nummer:innkjop"), 9500000, "innkjop beholder ikke tall");
        tf.LagreNummerkart();
        var tf2 = new Transformasjoner(tmp, inn);
        Er(tf2.Bruk("K-78", "nummer:kunde"), 900001, "nummerkart lest fra fil");
        Er(tf2.Bruk("K-99", "nummer:kunde"), 900002, "ny etter innlesing hopper over brukte");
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
        // Fra 1.57 har M3 (Fra system) egen instans, login og passord, uavhengig av Til system
        var t = new Innstillinger { SqlInstans = "SQLSRV\\INST", M3Database = "M3BE", VbDatabase = "F0001", SqlLogin = "kf", SqlPassord = "hemmelig;=1",
            M3SqlInstans = "M3SRV", M3SqlLogin = "m3les", M3SqlPassord = "m3;hemmelig" };
        var m3 = new System.Data.SqlClient.SqlConnectionStringBuilder(t.M3Tilkobling());
        Er(m3.DataSource + "|" + m3.InitialCatalog + "|" + m3.UserID + "|" + m3.Password + "|" + m3.IntegratedSecurity, "M3SRV|M3BE|m3les|m3;hemmelig|False", "M3-tilkobling med egen instans og SQL-login");
        var vb = new System.Data.SqlClient.SqlConnectionStringBuilder(t.VbTilkobling());
        Er(vb.DataSource + "|" + vb.InitialCatalog + "|" + vb.UserID + "|" + vb.Password, "SQLSRV\\INST|F0001|kf|hemmelig;=1", "VB-tilkobling med egen instans og login");
        Kaster(() => new Innstillinger { M3SqlInstans = "x", M3Database = "y", M3SqlLogin = "" }.M3Tilkobling(), "mangler SQL-login for M3");
        Kaster(() => new Innstillinger { SqlInstans = "x", M3Database = "y" }.M3Tilkobling(), "M3 bruker ikke VB-instansen");
        Er(new Innstillinger().TilSystem + "|" + new Innstillinger().FraSystem + "|" + new Innstillinger().TilNxt, "VB|M3|False", "standard: M3 til Visma Business");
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
            Er(gml.M3SqlInstans + "|" + gml.M3SqlLogin + "|" + gml.TilSystem, "VBGAMMEL|sa1|VB", "eldre fil: M3 får den felles instansen og login");
            // Fil fra før 1.57 med felles passord: M3 får samme instans, login og passord
            var f156 = new Innstillinger { SqlInstans = "SRV", SqlLogin = "sa", SqlPassord = "felles", M3Database = "M3BE", VbDatabase = "F0001" };
            f156.Lagre(fil);
            var tekst156 = File.ReadAllText(fil);
            var raa156 = new System.Web.Script.Serialization.JavaScriptSerializer().Deserialize<Dictionary<string, object>>(tekst156);
            raa156.Remove("M3SqlInstans"); raa156.Remove("M3SqlLogin"); raa156.Remove("M3SqlPassordKryptert"); raa156.Remove("TilSystem"); raa156.Remove("FraSystem");
            File.WriteAllText(fil, new System.Web.Script.Serialization.JavaScriptSerializer().Serialize(raa156));
            var l156 = Innstillinger.Les(fil);
            Er(l156.M3SqlInstans + "|" + l156.M3SqlLogin + "|" + l156.M3SqlPassord + "|" + l156.TilSystem + "|" + l156.FraSystem, "SRV|sa|felles|VB|M3", "fil fra 1.56: M3 arver felles instans, login og passord");
            // Egen M3-pålogging og NXT lagres og leses, hemmeligheter kryptert
            var ny = new Innstillinger { SqlInstans = "VBSRV", SqlPassord = "vb-pw", M3SqlInstans = "M3SRV", M3SqlLogin = "m3", M3SqlPassord = "m3-pw",
                TilSystem = Innstillinger.SystemNXT, NxtFirmaId = "9112233", NxtKlientId = "isv_kf", NxtKlientHemmelighet = "nxt-hemmelig" };
            ny.Lagre(fil);
            string nyTekst = File.ReadAllText(fil);
            Er(nyTekst.Contains("m3-pw") || nyTekst.Contains("nxt-hemmelig") || nyTekst.Contains("vb-pw"), false, "M3-passord og NXT-hemmelighet ikke i klartekst på disk");
            var nyLest = Innstillinger.Les(fil);
            Er(nyLest.M3SqlInstans + "|" + nyLest.M3SqlLogin + "|" + nyLest.M3SqlPassord + "|" + nyLest.SqlInstans + "|" + nyLest.SqlPassord, "M3SRV|m3|m3-pw|VBSRV|vb-pw", "M3 og VB lagres hver for seg");
            Er(nyLest.TilNxt + "|" + nyLest.NxtFirmaId + "|" + nyLest.NxtKlientId + "|" + nyLest.NxtKlientHemmelighet, "True|9112233|isv_kf|nxt-hemmelig", "Visma NXT lagres og leses");
            // Fra 1.60: Tenant-ID er fjernet. En fil fra 1.57–1.59 med NxtTenantId leses som før, og Lagre i Til system fjerner nøkkelen
            var jsT = new System.Web.Script.Serialization.JavaScriptSerializer();
            var raaT = jsT.Deserialize<Dictionary<string, object>>(File.ReadAllText(fil)); raaT["NxtTenantId"] = "t-1";
            File.WriteAllText(fil, jsT.Serialize(raaT));
            var lestT = Innstillinger.Les(fil);
            Er(lestT.NxtFirmaId + "|" + lestT.NxtKlientId + "|" + lestT.NxtKlientHemmelighet, "9112233|isv_kf|nxt-hemmelig", "fil med NxtTenantId (1.57–1.59) leses");
            lestT.LagreTilSystem(fil);
            Er(File.ReadAllText(fil).Contains("NxtTenantId"), false, "Lagre i Til system fjerner NxtTenantId");
            // Fra 1.58: Lagre innstillinger i hver ramme lagrer bare sin del
            var del = Innstillinger.Les(fil);
            del.M3SqlInstans = "NYM3"; del.M3SqlPassord = "ny-m3"; del.SqlInstans = "IKKE_LAGRET";
            del.LagreFraSystem(fil);
            var etterFra = Innstillinger.Les(fil);
            Er(etterFra.M3SqlInstans + "|" + etterFra.M3SqlPassord + "|" + etterFra.SqlInstans + "|" + etterFra.NxtKlientHemmelighet, "NYM3|ny-m3|VBSRV|nxt-hemmelig", "Lagre Fra system endrer ikke Til system");
            Er(File.ReadAllText(fil).Contains("ny-m3"), false, "Lagre Fra system: passord kryptert");
            etterFra.SqlInstans = "NYVB"; etterFra.TilSystem = Innstillinger.SystemVB; etterFra.M3SqlInstans = "IKKE_LAGRET";
            etterFra.LagreTilSystem(fil);
            var etterTil = Innstillinger.Les(fil);
            Er(etterTil.SqlInstans + "|" + etterTil.TilSystem + "|" + etterTil.M3SqlInstans + "|" + etterTil.SqlPassord, "NYVB|VB|NYM3|vb-pw", "Lagre Til system endrer ikke Fra system");
            // Fil fra før 1.57: Lagre Til system skriver også M3, så M3 ikke arver den nye VB-instansen
            File.WriteAllText(fil, "{\"SqlInstans\":\"GAMMEL\",\"SqlLogin\":\"sa\",\"M3Database\":\"M3BE\"}");
            var gammel = Innstillinger.Les(fil);
            gammel.SqlInstans = "NYVB2";
            gammel.LagreTilSystem(fil);
            var g2 = Innstillinger.Les(fil);
            Er(g2.SqlInstans + "|" + g2.M3SqlInstans, "NYVB2|GAMMEL", "eldre fil: Lagre Til system beholder M3 på den gamle instansen");
            ny.Lagre(fil);
            nyLest = Innstillinger.Les(fil);
            nyLest.LagreSprak(fil);
            Er(Innstillinger.Les(fil).NxtKlientHemmelighet, "nxt-hemmelig", "NXT-hemmelighet beholdes når bare språket lagres");
            Er(new Innstillinger().SqlLogin, "sa", "SQL-login er sa som standard");
        }
        finally { Directory.Delete(tmpKf, true); }

        // Visma NXT (fra 1.57): feltsjekk, token-skjema, Basic-header, testspørring og tolking av svaret (uten nett)
        var nx = new Innstillinger { TilSystem = Innstillinger.SystemNXT };
        Er(NxtKlient.SjekkFelt(nx) != null, true, "NXT: mangler firma-ID");
        nx.NxtFirmaId = "abc";
        Er(NxtKlient.SjekkFelt(nx) != null && NxtKlient.SjekkFelt(nx).Contains("tall"), true, "NXT: firma-ID må være tall");
        nx.NxtFirmaId = " 9112233 "; nx.NxtKlientId = "isv_kf";
        Er(NxtKlient.SjekkFelt(nx) != null, true, "NXT: mangler hemmelighet");
        nx.NxtKlientHemmelighet = "s";
        Er(NxtKlient.SjekkFelt(nx), null, "NXT: alle felt fylt inn");
        Er(NxtKlient.TokenSkjema(), "grant_type=client_credentials&scope=business-graphql-service-api%3Aaccess-group-based", "NXT: token-skjema (uten tenant_id fra 1.60)");
        Er(System.Text.Encoding.UTF8.GetString(Convert.FromBase64String(NxtKlient.BasicHeader("isv_kf", "a:b").Substring(6))), "isv_kf:a%3Ab", "NXT: Basic-header med URL-kodet hemmelighet");
        Er(NxtKlient.TestSporring(" 9112233 "), "query { useCompany(no: 9112233) { generalLedgerAccount(first: 1) { totalCount items { accountNo name } } } }", "NXT: testspørring");
        var nOk = NxtKlient.TolkTestSvar("{\"data\":{\"useCompany\":{\"generalLedgerAccount\":{\"totalCount\":312,\"items\":[{\"accountNo\":1000,\"name\":\"x\"}]}}}}", "9112233");
        Er(nOk.Ok + "|" + nOk.Tekst.Contains("9112233") + "|" + nOk.Tekst.Contains("312"), "True|True|True", "NXT: svar med kontoer er OK");
        var nFeil = NxtKlient.TolkTestSvar("{\"errors\":[{\"message\":\"Access denied to company\"}],\"data\":{\"useCompany\":null}}", "9112233");
        Er(nFeil.Ok + "|" + nFeil.Tekst.Contains("Access denied to company"), "False|True", "NXT: feilmelding fra API-et vises");
        Er(NxtKlient.TolkTestSvar("<html>", "1").Ok, false, "NXT: ugyldig JSON gir feil");
        Er(NxtKlient.TolkTestSvar("{\"data\":{\"useCompany\":null}}", "1").Ok, false, "NXT: ingen tilgang uten feilmelding");

        // Import til Visma NXT (fra 1.63): steg, feltplan, typer, mutasjon, svar per rad og nøkkelsider (uten nett)
        {
            var fN = new List<string>();
            var stegN = MappingLaster.LesSteg(Path.Combine(rot, "mapping"), fN);
            Er(string.Join(",", stegN.Where(NxtImport.StoetterNxt).Select(x => x.Id + "=" + x.NxtTabell)),
                "kontoplan=GeneralLedgerAccount,kunder=Associate,leverandorer=Associate,lagre=Warehouse|Stock,artikler=Product,lagerbeholdning=WarehouseBalance|StockBalance|ProductInWarehouse|ProductWarehouse,"
                + "kundeordre=Order,kundeordrelinjer=OrderLine,innkjopsordre=Order,innkjopsordrelinjer=OrderLine,hovedbok=GeneralLedgerTransaction,kundereskontro=CustomerTransaction,leverandorreskontro=SupplierTransaction",
                "NXT: alle 13 steg har NxtTabell (fra 1.64)");
            Er(NxtImport.SmaaForbokstav("AssociateNo"), "associateNo", "NXT: feltnavn fra identifier");
            var tAs = new NxtTabell { Identifikator = "Associate", TabellNr = 152 };
            foreach (var p in new[] { "ActNo=AssociateNo", "CustNo=CustomerNo", "Nm=Name", "Ad1=AddressLine1", "Ctry=CountryNo", "Phone=Phone", "BsNo=CompanyNo" })
                tAs.SqlTilIdentifikator[p.Split('=')[0]] = p.Split('=')[1];
            tAs.Input = new Dictionary<string, NxtInputFelt>(StringComparer.OrdinalIgnoreCase);
            foreach (var p in new[] { "customerNo=Int", "name=String", "addressLine1=String", "countryNo=Int", "phone=String", "companyNo=String" })
                tAs.Input[p.Split('=')[0]] = new NxtInputFelt { Navn = p.Split('=')[0], Type = p.Split('=')[1] };
            Er(tAs.Felt + "|" + tAs.InputType, "associate|Associate_Input", "NXT: tabellnavn og input-type");
            var kunderN = stegN.First(x => x.Id == "kunder");
            var hoppetN = new List<string>();
            var plan = new NxtImport(new Innstillinger(), null).Plan(kunderN, tAs, hoppetN);
            Er(plan[0].Key.Maal + "=" + plan[0].Value.Navn, "CustNo=customerNo", "NXT: nøkkelen sendes først (NXT fyller standardverdier fra kundenummeret)");
            Er(plan.Any(p => p.Key.Maal == "ActNo"), false, "NXT: sekvens (aktørnr) sendes ikke");
            Er(hoppetN.Any(h => h.StartsWith("ActNo")) && hoppetN.Any(h => h.StartsWith("PNo")), true, "NXT: kolonner som ikke finnes i NXT, listes");
            Er(string.Join(",", plan.Select(p => p.Value.Navn)), "customerNo,name,addressLine1,countryNo,phone,companyNo", "NXT: feltplan for kunder");
            var kfInt = new NxtInputFelt { Navn = "customerNo", Type = "Int" };
            Er(NxtImport.TilNxt("10023", kfInt), 10023L, "NXT: tekst til heltall");
            Er(NxtImport.TilNxt("  ", kfInt), null, "NXT: tomt tall sendes ikke");
            Er(NxtImport.TilNxt(12.0m, kfInt), 12L, "NXT: desimal uten brøk til heltall");
            bool kastet = false; try { NxtImport.TilNxt("12,5", kfInt); } catch (FormatException) { kastet = true; }
            Er(kastet, true, "NXT: brøk til heltallsfelt gir feil");
            kastet = false; try { NxtImport.TilNxt("ABC", kfInt); } catch (FormatException) { kastet = true; }
            Er(kastet, true, "NXT: tekst til heltallsfelt gir feil");
            Er(NxtImport.TilNxt("12,50", new NxtInputFelt { Navn = "x", Type = "Decimal" }), 12.50m, "NXT: desimal med komma");
            Er(NxtImport.TilNxt(1234, new NxtInputFelt { Navn = "x", Type = "String" }), "1234", "NXT: tall til tekstfelt");
            Er(NxtImport.TilNxt("1", new NxtInputFelt { Navn = "x", Type = "Boolean" }), true, "NXT: 1 til Boolean");
            Er(NxtImport.TilNxt(new DateTime(2026, 11, 5), new NxtInputFelt { Navn = "x", Type = "Int" }), 20261105L, "NXT: dato til yyyymmdd");
            Er(NxtImport.Mutasjon(tAs, "customerNo"),
                "mutation ($cid: Int!, $v: [Associate_Input!]!) { useCompany(no: $cid) { associate_create(values: $v, onError: FAIL_ROW) { affectedRows items { customerNo } } } }", "NXT: mutasjon");
            Er(NxtImport.NokkelSporring(tAs, new List<string> { "customerNo" }, 9112233, null),
                "query { useCompany(no: 9112233) { associate(first: 5000) { pageInfo { hasNextPage endCursor } items { customerNo } } } }", "NXT: første side med nøkler");
            Er(NxtImport.NokkelSporring(tAs, new List<string> { "customerNo" }, 1, "NQ==").Contains("after: \"NQ==\""), true, "NXT: neste side med markør");
            var sv1 = NxtImport.TolkBatchSvar("{\"data\":{\"useCompany\":{\"associate_create\":{\"affectedRows\":2,\"items\":[{\"customerNo\":1},null,{\"customerNo\":3}]}}},"
                + "\"errors\":[{\"message\":\"Invalid country\",\"path\":[\"useCompany\",\"associate_create\",\"values/1\",\"countryNo\"]}]}", "associate", 3);
            Er(sv1.Lagret + "|" + string.Join(",", sv1.Feil.Keys) + "|" + sv1.Feil[1] + "|" + sv1.FeilFelt[1] + "|" + (sv1.Felles == null), "2|1|Invalid country|countryNo|True", "NXT: feil per rad fra path values/1");
            var sv2 = NxtImport.TolkBatchSvar("{\"data\":{\"useCompany\":{\"associate_create\":{\"affectedRows\":1,\"items\":[{\"customerNo\":1},null]}}}}", "associate", 2);
            Er(string.Join(",", sv2.Feil.Keys), "1", "NXT: null i items = raden feilet");
            var sv3 = NxtImport.TolkBatchSvar("{\"errors\":[{\"message\":\"Unknown argument onError\"}],\"data\":null}", "associate", 2);
            Er(sv3.Lagret + "|" + sv3.Felles, "0|Unknown argument onError", "NXT: hele forespørselen feilet");
            Er(NxtImport.TolkBatchSvar("<html>", "associate", 1).Felles != null, true, "NXT: ugyldig svar");
            Er(NxtImport.Normaliser(10023L) + "|" + NxtImport.Normaliser(10023.0m) + "|" + NxtImport.Normaliser(" ab "), "10023|10023|AB", "NXT: nøkler sammenlignes likt fra NXT og kilden");
            var dtR = new System.Data.DataTable(); dtR.Columns.Add("OKCUNO"); dtR.Columns.Add("OKCUNM"); dtR.Rows.Add("10023", "Kunde");
            RadKopi kopi;
            using (var rdR = dtR.CreateDataReader()) { rdR.Read(); kopi = new RadKopi(rdR); }
            Er(kopi.FieldCount + "|" + kopi.GetName(1) + "|" + kopi.GetValue(0) + "|" + kopi["okcunm"], "2|OKCUNM|10023|Kunde", "NXT: kopi av kilderaden til feilfilen");
            var tUten = new NxtTabell { Identifikator = "Product" };
            tUten.SqlTilIdentifikator["ProdNo"] = "ProductNo";
            string grunnU;
            Er(tUten.FeltFor("ProdNo", null, out grunnU).Navn + "|" + (tUten.FeltFor("Descr", null, out grunnU) == null), "productNo|True", "NXT: uten introspeksjon brukes identifier");
            Er(tAs.FeltFor("Nm", "CompanyNo", out grunnU).Navn, "companyNo", "NXT: NxtFelter overstyrer feltet");

            // Fra 1.64: numre som NXT tildeler selv (ordrenummer) og alternativer for tabellnavn
            Er(NxtImport.Serie("trim|nummer:kundeordre") + "|" + (NxtImport.Serie("trim|int") == null), "kundeordre|True", "NXT: nummerserien i kjeden");
            Er(NxtImport.ByttSerie("trim|nummer:kundeordre", "kundeordre", false), "trim|nxtnummer:kundeordre", "NXT: linjene bruker nummeret fra NXT");
            Er(NxtImport.ByttSerie("trim|nummer:kundeordre", "kundeordre", true), "trim", "NXT: M3-nøkkelen er delen før nummer:");
            Er(string.Join(",", NxtImport.Lignende("WarehouseBalance|StockBalance", new[] { "Warehouse", "Product", "StockTransaction", "Associate" })), "StockTransaction,Warehouse", "NXT: lignende tabeller i feilmeldingen");
            var tOrd = new NxtTabell { Identifikator = "Order" };
            foreach (var p in new[] { "OrdNo=OrderNo", "CustNo=CustomerNo", "OrdDt=OrderDate" }) tOrd.SqlTilIdentifikator[p.Split('=')[0]] = p.Split('=')[1];
            tOrd.Input = new Dictionary<string, NxtInputFelt>(StringComparer.OrdinalIgnoreCase);
            foreach (var p in new[] { "customerNo=Int", "orderDate=Int" }) tOrd.Input[p.Split('=')[0]] = new NxtInputFelt { Navn = p.Split('=')[0], Type = p.Split('=')[1] };
            Er(tOrd.TildelesAvNxt("OrdNo") + "|" + tOrd.TildelesAvNxt("CustNo") + "|" + tOrd.TildelesAvNxt("Ukjent"), "True|False|False", "NXT: ordrenummeret tildeles av NXT");
            ReturNokkel returN;
            var hoppetO = new List<string>();
            var planO = new NxtImport(new Innstillinger(), null, stegN).Plan(stegN.First(x => x.Id == "kundeordre"), tOrd, hoppetO, out returN);
            Er(returN != null ? returN.Kolonne.Maal + "|" + returN.Serie + "|" + returN.Felt + "|" + returN.ForKjede : "null", "OrdNo|kundeordre|orderNo|trim", "NXT: ordrehodet får nummeret fra NXT");
            Er(planO.Any(p => p.Key.Maal == "OrdNo"), false, "NXT: ordrenummeret sendes ikke");
            var kartMappe = Path.Combine(Path.GetTempPath(), "kf_nxtkart_" + Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(kartMappe);
            var tfK = new Transformasjoner(kartMappe, new Innstillinger());
            bool kastetK = false; try { tfK.Bruk("A100", "trim|nxtnummer:kundeordre"); } catch (ArgumentException) { kastetK = true; }
            Er(kastetK, true, "NXT: linje uten hode i NXT gir feil");
            tfK.NxtKart("kundeordre").Sett("A100", 439);
            Er(tfK.Bruk(" A100 ", "trim|nxtnummer:kundeordre"), 439, "NXT: linjen får ordrenummeret NXT ga hodet");
            tfK.LagreNummerkart();
            int lestK;
            Er(new Transformasjoner(kartMappe, new Innstillinger()).NxtKart("kundeordre").Finnes("A100", out lestK) + "|" + lestK, "True|439", "NXT: nummerkart_nxt_kundeordre.csv lagres og leses");
            // Fra 1.65: «Slett i NXT» – listen over rader siste kjøring laget, filteret og nummerkartet
            var sist = new SisteImport { Steg = "kundeordre", Tabell = "Order", FirmaId = 9112233, Tid = new DateTime(2026, 11, 5, 9, 30, 0), Felt = new List<string> { "orderNo" }, Serie = "kundeordre", SerieFelt = "orderNo" };
            sist.Rader.Add(new List<object> { 439L }); sist.Rader.Add(new List<object> { 440L });
            string sistFil = Path.Combine(kartMappe, "nxt_siste_kundeordre.json");
            sist.Lagre(sistFil);
            var sistL = SisteImport.Les(sistFil);
            Er(sistL.Tabell + "|" + sistL.FirmaId + "|" + sistL.Rader.Count + "|" + sistL.Rader[1][0] + "|" + sistL.Serie + "|" + sistL.Tid.ToString("yyyy-MM-dd HH:mm"), "Order|9112233|2|440|kundeordre|2026-11-05 09:30", "NXT: siste import lagres og leses");
            var js1 = new System.Web.Script.Serialization.JavaScriptSerializer();
            Er(js1.Serialize(SisteImport.Filter(sist.Felt, sist.Rader)), "{\"orderNo\":{\"_in\":[439,440]}}", "NXT: slettefilter med én nøkkel");
            Er(js1.Serialize(SisteImport.Filter(new List<string> { "orderNo", "lineNo" }, new[] { new List<object> { 439, 1 } })),
                "{\"_or\":[{\"_and\":[{\"orderNo\":{\"_eq\":439}},{\"lineNo\":{\"_eq\":1}}]}]}", "NXT: slettefilter med to nøkler");
            var kartF = new Transformasjoner(kartMappe, new Innstillinger()).NxtKart("kundeordre");
            kartF.FjernNummer(439);
            int fF;
            Er(kartF.Finnes("A100", out fF), false, "NXT: slettet ordre fjernes fra nummerkartet");
            Er(SisteImport.Les(Path.Combine(kartMappe, "finnes_ikke.json")) == null, true, "NXT: ingen import å slette");
            // Fra 1.66: typen læres av NXTs feilmelding (Toms kundeimport 05.11.2026: countryNo sendt som tekst)
            string tfF, tfT;
            Er(NxtImport.LesTypeFeil("Variable '$v[0].countryNo' is invalid. Unable to convert '578' to 'Int'", out tfF, out tfT) + "|" + tfF + "|" + tfT, "True|countryNo|Int", "NXT: felt og type fra feilmeldingen");
            Er(NxtImport.LesTypeFeil("Access denied", out tfF, out tfT), false, "NXT: andre feil er ikke typefeil");
            Er(NxtImport.TilNxt("578", new NxtInputFelt { Navn = "countryNo", Type = "Int" }), 578L, "NXT: landkoden sendes som tall når typen er kjent");
            // Fra 1.69: kundenummeret fra M3 beholdes (BeholdAlleTall, standard for serien «kunde»)
            var kAlle = new Nummerkart(Path.Combine(kartMappe, "nummerkart_kunde.csv"), 900000, true, true);
            Er(kAlle.Nummer("20040778") + "|" + kAlle.Nummer("100") + "|" + kAlle.Nummer("K1") + "|" + kAlle.Nummer("20040778"), "20040778|100|900000|20040778", "kunde: M3-nummeret beholdes, også over startverdien");
            var kGml = new Nummerkart(Path.Combine(kartMappe, "x.csv"), 900000, true);
            Er(kGml.Nummer("20040778") + "|" + kGml.Nummer("100"), "900000|100", "andre serier: bare tall under startverdien beholdes");
            kAlle.Lagre();
            var kAlle2 = new Nummerkart(Path.Combine(kartMappe, "nummerkart_kunde.csv"), 900000, true, true);
            Er(kAlle2.Nummer("K2") + "|" + kAlle2.Omnummerert, "900001|0", "kunde: beholdte numre lagres, og serien fortsetter etter");
            File.WriteAllText(Path.Combine(kartMappe, "nummerkart_gml.csv"), "M3;VB\r\n20040778;900000\r\nK1;900001\r\n");
            Er(new Nummerkart(Path.Combine(kartMappe, "nummerkart_gml.csv"), 900000, true, true).Omnummerert, 1, "kunde: gammelt kart med omnummererte M3-numre oppdages");
            Er(new Innstillinger().Serie("kunde").BeholdAlleTall == null, true, "BeholdAlleTall er ikke satt i innstillingene som standard");
            Directory.Delete(kartMappe, true);
        }

        // GitHub-arkivering: versjoner, adresse og filer som aldri skal sendes (krever ikke Git)
        Er(GitArkiv.NesteVersjon(null), "v1.0", "første versjon");
        Er(GitArkiv.NesteVersjon("v1.0"), "v1.1", "neste versjon");
        Er(GitArkiv.NesteVersjon("v1.2.9"), "v1.2.10", "neste versjon med tre ledd");
        Er(GitArkiv.GyldigVersjon("1.0"), false, "versjon uten v avvises");
        Er(GitArkiv.Melding("v1.99", " Kari ", " Ny knapp "), "v1.99 (Kari): Ny knapp", "commit-melding med navnet til den som gjorde endringene");
        Er(GitArkiv.Melding("v1.99", "", "Ny knapp"), "v1.99: Ny knapp", "commit-melding uten navn");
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
            MappingLaster.SettAktiv(kopi, steg[0].ErAktiv);
            Er(File.ReadAllText(kopi), File.ReadAllText(kilde), "tilbakestilt gir identisk fil");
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

        TestFilKilde(steg);
        TestDataImport();
        TestKoderFraVb();
        TestSprak(rot, steg);
        TestMappingRedigering(rot, steg);
        TestFeilRapport(steg);

        // Visma NXT-design: Open Sans ligger i fonter\ og lastes privat, så Windows-kontrollene får riktig skrift uten installasjon
        string fontMappe = Path.Combine(rot, "fonter");
        foreach (var navn in new[] { "Inter-Regular.ttf", "Inter-Medium.ttf", "Inter-SemiBold.ttf", "Inter-Bold.ttf", "Inter-Italic.ttf" })
            Er(File.Exists(Path.Combine(fontMappe, navn)), true, "font finnes: fonter\\" + navn);
        Tema.LastFonter(fontMappe);
        using (var sk = Tema.Skrift(9.5f)) Er(sk.Name, "Inter", "skriften i vinduet er Inter, som i Business NXT");
        using (var sk = Tema.Halvfet(11f)) Er(sk.Name.StartsWith("Inter"), true, "overskriftene er Inter SemiBold (i mono heter familien Inter): " + sk.Name);
        Er(ColorTranslator.ToHtml(Tema.Primaer) + "|" + ColorTranslator.ToHtml(Tema.Navigasjon) + "|" + ColorTranslator.ToHtml(Tema.Bakgrunn), "#507480|#EAECEF|#EAECEF", "NXT-fargene: hovedknapp, topplinje, bakgrunn");

        TestProsjekter();
        TestKundeLogo();
        TestFraSystemer(rot);
        TestKildesystem();
        Console.WriteLine(feil == 0 ? "\nALLE TESTER OK" : "\n" + feil + " TESTER FEILET");
        return feil;
    }
}
