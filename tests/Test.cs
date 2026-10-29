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
            File.WriteAllText(Path.Combine(mappe, "ikke.xlsx"), "tull");
            Kaster(() => FilKilde.Les(Path.Combine(mappe, "ikke.xlsx"), 0), "ugyldig xlsx kaster");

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

    static void TestMappingRedigering(string rot, List<StegDef> steg)
    {
        var kunder = steg.First(s => s.Id == "kunder");
        var linjer = MappingRedigering.Linjer(kunder);
        Er(linjer.Count, kunder.Kolonner.Count, "mappingvindu: én linje per felt");
        Er(linjer[0].Maal + "|" + linjer[0].M3, "ActNo|#max", "mappingvindu: sekvens vises som #max");
        Er(linjer[1].M3 + "|" + linjer[1].Transform, "OKCUNO|trim|nummer:kunde", "mappingvindu: kilde og transformasjon");
        var ordre = steg.First(s => s.Id == "kundeordre");
        Er(MappingRedigering.Linjer(ordre).First(l => l.Maal == "OrdTp").M3, "=1", "mappingvindu: konstant vises som =1");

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
            new MappingLinje { Maal = "Ad1" },
            new MappingLinje { Maal = "ActNo", M3 = "#neste" } }, feil);
        Er(feil.Count, 4, "mappingvindu: fire feil (mangler felt, dobbelt, mangler M3, ugyldig sekvens)");
        Er(feil[0].StartsWith("Linje 1"), true, "mappingvindu: feil med linjenummer: " + feil[0]);
        feil.Clear();
        MappingRedigering.Bygg(new List<MappingLinje> { new MappingLinje(), new MappingLinje() }, feil);
        Er(feil.Count, 1, "mappingvindu: tom mapping gir feil");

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
        Er(ColorTranslator.ToHtml(Tema.Primaer) + "|" + ColorTranslator.ToHtml(Tema.Navigasjon) + "|" + ColorTranslator.ToHtml(Tema.Bakgrunn), "#2B4953|#F2F3F5|#F2F3F5", "NXT-fargene: hovedknapp, topplinje, bakgrunn");

        Console.WriteLine(feil == 0 ? "\nALLE TESTER OK" : "\n" + feil + " TESTER FEILET");
        return feil;
    }
}
