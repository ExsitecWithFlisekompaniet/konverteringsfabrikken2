"""Användarhandboken på svenska. Ändras texten här, ska innhold_no.py, innhold_da.py och innhold_en.py ändras på samma sätt."""
from veiledning_felles import *

# Texterna på framsidan, överst och nederst på varje sida
RAMME = {
    'omslag': 'A N V Ä N D A R H A N D B O K',
    'undertittel': 'Migrering av företagsklient från M3 till Visma Business',
    'versjon': 'VERSION', 'dato': 'DATUM', 'av': 'UTARBETAD AV',
    'topp': 'Användarhandbok',
    'bunn': 'Konverteringsfabrikken – användarhandbok v%s',
    'side': 'Sida %d',
    'tittel': 'Konverteringsfabrikken – användarhandbok',
    'emne': 'Migrering från M3 till Visma Business',
}


def innhold():
    s = []
    s += [P('Innehåll', 'h1'), Linje(), Spacer(1, 4 * mm)]
    kap = ['Om Konverteringsfabrikken', 'Innan du börjar', 'Installera och starta', 'Fönstret', 'Inställningar',
           'Arbetsflöde steg för steg', 'Testkörning och skarp körning', 'Avstämning', 'Efter importen i Visma Business',
           'Logg och felfiler', 'Anpassa mappningen', 'Arkivera en testad version på GitHub', 'Felsökning', 'Checklista före go-live']
    s += [P('<font name="Poppins-Medium" color="#5112AD">%d</font>&nbsp;&nbsp;&nbsp;%s' % (i + 1, k), 'lead') for i, k in enumerate(kap)]
    s += [Spacer(1, 6 * mm), boks('Viktigt', 'Ta alltid en säkerhetskopia av Visma Business-databasen före skarp körning, och kör hela flödet i ett testföretag före produktion. Programmet skriver direkt i databasen.', ORANSJE, RODLYS)]

    s += [PageBreak()] + H1('1  Om Konverteringsfabrikken')
    s += [P('Konverteringsfabrikken flyttar en företagsklient från M3 till en tom Visma Business-databas. Programmet läser direkt från M3-databasen på SQL Server och skriver direkt i Visma Business-tabellerna. Varje del av migreringen har en egen knapp, så du kan köra, kontrollera och upprepa del för del.', 'lead')]
    s += [H2('Vad som flyttas')]
    s += tabell(['Knapp', 'Från M3', 'Till Visma Business', 'Anmärkning'], [
        ['Importera kontoplan', 'FCHACC', 'Ac (Huvudbokskonto)', 'Kontotyp och resultatkonto härleds från kontonumret'],
        ['Importera kunder', 'OCUSMA', 'Actor (kundnr)', 'Alla kunder, oavsett status'],
        ['Importera leverantörer', 'CIDMAS, CIDVEN, CIDADR', 'Actor (lev.nr)', 'Adresstyp 1'],
        ['Importera lager', 'MITWHL', 'Stc (Lager)', 'Lagerkoderna får lagernummer 1, 2, 3 …'],
        ['Importera artiklar', 'MITMAS', 'Prod', 'Utan priser'],
        ['Importera lagersaldo', 'MITBAL', 'StcBal', 'Realiserat saldo per lager'],
        ['Importera kundorder (huvud)', 'OOHEAD', 'Ord (TrTp 1 Försäljning)', 'Öppna order'],
        ['Importera kundorderrader', 'OOLINE', 'OrdLn', 'Restantal i ”Antal”'],
        ['Importera inköpsorder (huvud)', 'MPHEAD', 'Ord (TrTp 6 Inköp)', 'Öppna inköp, egen nummerserie'],
        ['Importera inköpsrader', 'MPLINE', 'OrdLn', 'Restantal i ”Antal”'],
        ['Importera huvudbokstransaktioner', 'FGLEDG', 'AcTr', 'Full historik från valt år'],
        ['Importera kundreskontra', 'FSLEDG', 'CustTr', 'Med restbelopp och status'],
        ['Importera leverantörsreskontra', 'FPLEDG', 'SupTr', 'Med restbelopp och status'],
    ], [30, 20, 22, 30])
    s += [H2('Vad som inte flyttas')]
    s += [liste(['Priser och självkostnadspriser. Försäljningspriser finns i Visma Business-tabellen PrDcMat och självkostnadspris i StcBal.',
                 'Rabatter och textrader på order.',
                 'Exakt avprickning i reskontran. Rader med samma kund eller leverantör och fakturanummer räknas som en post.',
                 'Användare, behörigheter, blanketter, dokument och integrationer.'])]

    s += H1('2  Innan du börjar')
    s += [P('Det här måste vara på plats före den första körningen:')]
    s += [avkrysning([
        '<b>Server:</b> Windows med .NET Framework 4.8 (standard på Windows Server 2016 och senare).',
        '<b>Databasåtkomst:</b> Läsrätt till M3-databasen och skrivrätt till Visma Business-företagsdatabasen. För säkerhetskopiering krävs behörighet att ta säkerhetskopior.',
        '<b>Tom företagsdatabas:</b> Företaget är upplagt i Visma Business, och databasen har inga transaktioner.',
        '<b>Grundinställningar i Visma Business:</b> Valuta, länder, enheter, momskoder, betalningsvillkor och redovisningsperioder är upplagda.',
        '<b>Kontonummerserie (AcInt):</b> Intervallen för kunder och leverantörer är angivna, och nummerserierna i inställningarna ligger inom dem.',
        '<b>Kodmappning:</b> Filerna i mappen <i>kodemapping</i> är ifyllda, så att M3-koder översätts till numren i Visma Business.',
        '<b>Säkerhetskopia:</b> Det finns en säkerhetskopia av den tomma Visma Business-databasen.',
        '<b>Klargörande:</b> Det är klarlagt med kunden vilken division och från vilket år huvudboken ska hämtas.',
    ])]

    s += [PageBreak()] + H1('3  Installera och starta')
    s += [liste(['Packa upp zip-filen till en mapp på migreringsservern, till exempel <font name="Mono" size="9">C:\\Exsitec\\Konverteringsfabrikken</font>.',
                 'Starta <b>Konverteringsfabrikken.exe</b>.',
                 'Startar inte programmet bygger du det själv: dubbelklicka på <b>build.bat</b>. Det använder kompilatorn som följer med Windows och kräver varken Visual Studio eller internet.'], True)]
    s += [H2('Mapparna')]
    s += tabell(['Mapp eller fil', 'Innehåll'], [
        ['konfig\\innstillinger.json', 'SQL-instans, databaser, SQL-inloggning och krypterat lösenord, företag, division, från-år, batchstorlek, timeout och nummerserier'],
        ['mapping\\', 'En fil per steg (knapp), och avstemming.json med kontrollerna'],
        ['kodemapping\\', 'Översättning av koder (M3;Visma Business) och nummerkartorna som skapas vid körning'],
        ['logg\\', 'Logg för varje session, och CSV-filer med rader som misslyckades'],
        ['src\\', 'Källkod'],
        ['Brukerveiledning.pdf, Brukerveiledning_sv.pdf, _da.pdf, _en.pdf', 'Det här dokumentet på norska, svenska, danska och engelska. Knappen Användarhandbok (PDF) i programmet öppnar det på det valda språket.'],
    ], [32, 68])

    s += [PageBreak()] + H1('4  Fönstret')
    s += [P('Programmet har samma utseende som Visma Business NXT: ljus blågrå bakgrund, vita paneler, vita knappar med grå kant som blir persikofärgade när du pekar på dem, mörka huvudknappar och typsnittet Inter. Typsnittet ligger i mappen fonter och används utan att det behöver installeras. Knappar som inte kan användas, och inaktiva steg, är ljusgrå.')]
    s += [P('Fönstret har två flikar (17). På fliken <b>Anslutning och urval</b> fyller du i anslutningen och använder verktygsknapparna (2 och 3), med ett eget aktivitetsfönster under. Fliken <b>Import</b> har stegen, testkörningen och aktivitetsfönstret. Programmet öppnas på Import när SQL-instans och VB-databas är ifyllda, annars på Anslutning och urval. Fönstret öppnas med samma storlek och placering som när du senast stängde programmet.')]
    s += [bilde('tilkobling_merket'), Spacer(1, 3 * mm)]
    s += [bilde('vindu_merket'), Spacer(1, 4 * mm)]
    s += tabell(['Nr', 'Del', 'Funktion'], [
        ['1', 'Version och GitHub-status', 'Programmets versionsnummer, och om just den här versionen är pushad till GitHub: ”pushad till GitHub”, ”inte pushad till GitHub” eller ”ändrad efter push”.'],
        ['2', 'Anslutning och urval', 'SQL-instans, SQL-inloggning och lösenord (gemensamt för M3 och Visma Business), M3-databas och -schema, VB-databas, företag (CONO), division (DIVI) och första år för huvudboken.'],
        ['3', 'Verktygsknappar', 'Testa anslutningar och Spara inställningar.'],
        ['4', 'Testkörning', 'När rutan är ikryssad rullas allt tillbaka efter körningen. Utan kryss sparas data, och texten blir röd.'],
        ['5', 'Databastriggers', 'Om triggrarna i Visma Business-databasen ska köras vid import. Standard är av.'],
        ['6', 'Användarhandbok (PDF)', 'Öppnar det här dokumentet på valt språk.'],
        ['7', 'Pusha till GitHub', 'Arkiverar en testad version av programmet i GitHub-repot. Se kapitel 12.'],
        ['8', 'Dagens citat', 'Ett nytt citat från en känd person varje gång programmet startas. Citaten finns i konfig\\sitater.txt, och du kan lägga till egna.'],
        ['9', 'Stegknappar', 'En knapp per del, grupperade och i ordning. Grupperna har varannan vit och ljusgrå bakgrund. Kryssrutan Aktiv/Inaktiv längst till vänster slår av och på steget: bara ikryssade steg körs med Kör alla aktiva steg. Håll muspekaren över en knapp för att se beskrivning, måltabell och källa.'],
        ['10', 'Förhandsgranska', 'Visar de första 200 raderna så som de blir i Visma Business. Inget skrivs.'],
        ['11', 'Status', 'Resultatet av den senaste körningen: antal skrivna och fel. Blått betyder testkörning, grönt betyder sparat, orange betyder fel och rött betyder att steget misslyckades. Har steget fel är texten understruken: klicka på den för att se felen grupperade efter orsak (kapitel 10).'],
        ['12', 'Kör alla, Stäm av, Stoppa och Visa felfil', 'Kör alla aktiva steg i ordning, jämför M3 med Visma Business, stoppar pågående körning, eller öppnar en felfil från mappen logg (kapitel 10).'],
        ['13', 'Aktivitetsfönstret', 'Allt som händer, med klockslag. Samma sak skrivs till en fil i mappen logg. Kopiera fel och brister härifrån och klistra in dem till Claude när något ska rättas.'],
        ['14', 'Språk', 'Väljer språk för hela programmet: norska, svenska, danska eller engelska. Se nedan.'],
        ['15', 'Fil/SQL', 'Ikryssad hämtar steget data från M3 med SQL. Utan kryss hämtas data från en CSV- eller Excel-fil. Se kapitel 6.'],
        ['16', 'Visa/ändra mappning', 'Öppnar mappningen för steget: vilka fält i Visma Business som hämtas från vilka fält i M3 eller importfilen. Allt kan ändras och sparas. Se kapitel 11.'],
        ['17', 'Flikar', 'Växlar mellan Anslutning och urval (2 och 3) och Import (resten). Varje flik behåller det du har gjort där. Aktivitetsfönstret finns på båda flikarna och visar samma sak.'],
        ['18', 'Säkerhetskopiering och återställning', 'Säkerhetskopiera VB-databasen och Återställ VB-databasen. Se kapitel 7.'],
        ['19', 'Validera mappning och Läs in mappning igen', 'Kontrollerar mappningsfilerna mot databaserna, eller läser in dem igen efter en ändring. Se kapitel 11.'],
    ], [6, 22, 72])
    s += [H2('Välja språk')]
    s += [P('Uppe till höger i fönstret väljer du språk: <b>Norsk</b>, <b>Svenska</b>, <b>Dansk</b> eller <b>English</b>. Hela programmet byter språk direkt: knappar, fält, verktygstips, dialogrutor, meddelanden, aktivitetsfönstret och felmeddelanden. Namnen på stegen och avstämningskontrollerna byts också.')]
    s += [liste([
        'Det du har fyllt i, valet av testkörning och status för stegen behålls när du byter.',
        'Rader som redan står i aktivitetsfönstret blir kvar på det språk de skrevs på. Nya rader kommer på det nya språket.',
        'Språket sparas i <font name="Mono" size="9">konfig\\innstillinger.json</font>, och programmet startar med det språk som valdes senast.',
        'Knappen <b>Användarhandbok (PDF)</b> öppnar användarhandboken på valt språk.',
    ])]

    s += H1('5  Inställningar')
    s += [P('Fyll i fälten överst i fönstret och klicka på <b>Spara inställningar</b>. Inställningarna sparas i <font name="Mono" size="9">konfig\\innstillinger.json</font>.')]
    s += tabell(['Fält', 'Förklaring', 'Exempel'], [
        ['SQL-instans', 'SQL Server-instansen där både M3- och Visma Business-databasen ligger', 'localhost eller SERVER\\INSTANS'],
        ['SQL-inloggning', 'SQL Server-inloggning som används mot båda databaserna', 'sa'],
        ['Lösenord', 'Lösenordet till SQL-inloggningen. Visas dolt och sparas krypterat för inloggad Windows-användare.', '–'],
        ['M3-databas', 'Databasen med M3-tabellerna', 'M3BE'],
        ['VB-databas', 'Den tomma företagsdatabasen i Visma Business', 'F0001'],
        ['M3-schema', 'Schemat som M3-tabellerna ligger i', 'MVXJDTA'],
        ['Företag (CONO)', 'M3-företagsnummer', '100'],
        ['Division (DIVI)', 'M3-division för redovisning och order', 'AAA'],
        ['Huvudbok från år', 'Första år som hämtas för huvudbok och reskontra', '2015'],
    ], [24, 40, 36])
    s += [boks('Lösenord', 'Lösenordet sparas krypterat med Windows (DPAPI) och kan bara läsas av samma Windows-användare på samma dator. Loggar du in som en annan användare måste lösenordet skrivas in igen.')]
    s += [H2('Inställningar som bara finns i filen')]
    s += tabell(['Inställning', 'Förklaring'], [
        ['Batchstorrelse', 'Antal rader som skrivs åt gången. Standard 5000.'],
        ['KommandoTimeoutSek', 'Hur länge en fråga får köra innan den avbryts. Standard 3600 sekunder. Öka den för mycket stora huvudböcker.'],
        ['BackupMappe', 'Mappen på SQL-servern där säkerhetskopior sparas. Den skapas automatiskt om den saknas. Lämna den tom för att använda SQL Servers standardmapp för säkerhetskopior.'],
        ['Nummerserier', 'Startnummer för nya kund-, leverantörs-, lager- och ordernummer. Se kapitel 11.'],
        ['StegKilder', 'Om varje steg hämtar från M3 eller från fil, och vilken fil. Anges med kryssrutan Fil/SQL i fönstret. Se kapitel 6.'],
        ['Sprak', 'Språket som programmet använder: no, sv, da eller en. Anges med språkvalet uppe till höger i fönstret.'],
    ], [28, 72])

    s += [PageBreak()] + H1('6  Arbetsflöde steg för steg')
    s += [P('Följ den här ordningen. Gör hela flödet i ett testföretag först, och upprepa det i produktion när testet är godkänt.', 'lead')]
    s += [liste([
        '<b>Säkerhetskopiera VB-databasen.</b> Ger en punkt att gå tillbaka till.',
        '<b>Testa anslutningar.</b> Loggen ska visa OK för både M3 och Visma Business, och antal kunder i företaget.',
        '<b>Validera mappning.</b> Programmet kontrollerar att alla tabeller och kolumner finns i båda databaserna, och att kodmappningsfilerna finns på plats. Rätta allt som rapporteras som FEL, och klicka på <b>Läs in mappning igen</b>.',
        '<b>Förhandsgranska</b> varje steg. Gå igenom kolumnen _Fel och kontrollera att värdena ser rätt ut.',
        '<b>Testkör</b> varje steg med Testkörning ikryssad. Du får antal rader och fel utan att något sparas.',
        '<b>Kör skarpt i ordning.</b> Ta bort krysset för Testkörning och kör stegen uppifrån och ned, eller använd <b>Kör alla aktiva steg</b>. Bekräfta när programmet frågar.',
        '<b>Stäm av M3 mot Visma Business.</b> Alla kontrollpunkter ska visa OK. Se kapitel 8.',
        '<b>Regenerera saldon i Visma Business.</b> Se kapitel 9.',
        '<b>Kontrollera i Visma Business.</b> Kontrollera saldobalans per år, öppna poster, order och lager, och låt kunden godkänna.',
    ], True)]
    s += [H2('Välja vilka steg som körs')]
    s += [P('Framför varje stegknapp finns en kryssruta, <b>Aktiv/Inaktiv</b>. Ta bort krysset för steg som inte ska vara med för den här kunden, till exempel inköpsorder. Steget blir grått och hoppas över i <b>Kör alla aktiva steg</b>. Valet sparas i mapping-filen för steget och gäller även nästa gång.')]
    s += [H2('Hämta data från fil i stället för M3')]
    s += [P('Kryssrutan <b>Fil/SQL</b> framför varje stegknapp väljer var steget hämtar data från. Ikryssad (standard) läses M3 med SQL. Utan kryss läses en CSV- eller Excel-fil, till exempel ett uttag som kunden har gjort, eller en fil som har rättats för hand.')]
    s += [liste([
        'Ta bort krysset för <b>Fil/SQL</b>. Ett filfönster öppnas.',
        'Välj filen (.csv, .txt eller .xlsx). Föregående fil för steget är förvald.',
        'Statusfältet till höger visar filnamnet. Valet och filen sparas i <font name="Mono" size="9">konfig\\innstillinger.json</font> och gäller även nästa gång.',
        'Kryssa i igen för att gå tillbaka till M3. Filen sparas, så den föreslås om du tar bort krysset på nytt. Så byter du också till en annan fil.',
    ], True)]
    s += tabell(['Krav på filen', 'Förklaring'], [
        ['Rubriker', 'Första raden är rubriker, och de måste heta som M3-kolumnerna i mapping-filen för steget (till exempel OKCUNO, OKCUNM). Stora och små bokstäver spelar ingen roll. Extra kolumner ignoreras.'],
        ['CSV', 'Semikolon, komma eller tabb, upptäcks automatiskt. Text med avgränsare eller radbrytningar sätts inom citattecken. UTF-8 eller ANSI (Windows-1252), som Excel sparar.'],
        ['Excel', 'Bara .xlsx. Första bladet läses. Formler ger värdet som senast beräknades i Excel. Spara det gamla .xls-formatet som .xlsx.'],
        ['Värden', 'Läses som text och går igenom samma transformationer och kodmappningar som data från M3. Datum ska vara tal på formen yyyymmdd, som i M3.'],
        ['Stora filer', 'Filen läses rad för rad, så även mycket stora uttag, till exempel hela huvudboken, kan importeras. Excel har en gräns på drygt 1 miljon rader per blad; använd CSV för större uttag.'],
        ['Avstämning', 'Stäm av M3 mot Visma Business jämför med filen för steg som har importerats från fil. Se kapitel 8.'],
        ['Urval', 'Hela filen importeras. Filtret i KildeSql (företag, division, år, status) gäller inte, och raderna läses i filens ordning.'],
    ], [22, 78])
    s += [boks('Stäng filen i Excel', 'Är filen öppen i Excel kan den vara låst. Spara och stäng den innan du förhandsgranskar eller kör steget. Förhandsgranska, Validera mappning och testkörning fungerar på samma sätt som med M3.')]
    s += [boks('Ordningen spelar roll', 'Kunder och leverantörer måste köras skarpt före order och reskontra. Lager måste köras skarpt före lagersaldo och orderrader. Skälet är att senare steg använder nummerkartorna som skapas i de första stegen.')]

    s += H1('7  Testkörning och skarp körning')
    s += [liste([
        '<b>En transaktion per steg.</b> Varje steg körs i en databastransaktion. Misslyckas något, eller klickar du på <b>Stoppa</b>, rullas hela steget tillbaka och inget har sparats.',
        '<b>Testkörning</b> skriver allt och rullar tillbaka till sist. Nummerkartorna sparas inte.',
        '<b>Skarp körning</b> ber dig bekräfta och visar vilken databas som skrivs till.',
        '<b>Rader med fel</b> hoppas över och skrivs till en CSV-fil i mappen logg. Resten av steget sparas. Statusen visar antal fel i orange. Klicka på den för att se felen (kapitel 10).',
        '<b>Grunddata och order</b> hoppar över rader som redan finns, till exempel samma kundnummer. Du kan köra dem igen för att få med rader som misslyckades.',
        '<b>Huvudbok och reskontra</b> körs bara när måltabellen är tom. Det förhindrar dubbel import av historik. Måste de köras igen återställer du säkerhetskopian och raderar nummerkartorna.',
    ])]

    s += [H2('Återställa VB-databasen från säkerhetskopia')]
    s += [P('Med <b>Återställ VB-databasen</b> sätter du tillbaka Visma Business-databasen till en tidigare säkerhetskopia, till exempel den tomma databasen före en skarp körning som måste göras om.')]
    s += [liste([
        'Klicka på <b>Återställ VB-databasen</b>. Ett filfönster öppnas i backupmappen.',
        'Välj säkerhetskopian. Namnet visar databas, datum och klockslag, till exempel <font name="Mono" size="9">F0001_20261025___095756.bak</font>.',
        'Kontrollera i bekräftelsefönstret när säkerhetskopian togs, vilken databas den är tagen av och vilken databas som skrivs över.',
        'Låt <b>Säkerhetskopiera nuvarande databas först</b> vara ikryssad om du vill kunna ångra.',
        'Skriv databasnamnet för att bekräfta, och klicka på <b>Återställ</b>.',
    ], True)]
    s += [bilde('gjenopprett', 100 * mm), Spacer(1, 3 * mm)]
    s += [boks('Skriver över databasen', 'Alla som är anslutna till databasen, även användare i Visma Business, kopplas från direkt, och arbete som inte är sparat rullas tillbaka. Hela databasen ersätts med innehållet i säkerhetskopian. Kom överens med kunden om tidpunkten om databasen används.', ORANSJE, RODLYS)]

    s += [PageBreak()] + H1('8  Avstämning')
    s += [P('Klicka på <b>Stäm av M3 mot Visma Business</b>. Ett fönster visar varje kontrollpunkt med källan (M3 eller fil), värdet i källan, värdet i Visma Business och differensen (Visma Business minus källan). Status är OK när differensen ligger inom toleransen, annars AVVIKELSE. Klicka på <b>Exportera CSV</b> för att lägga resultatet till migreringsdokumentationen.')]
    s += tabell(['Kontroll', 'Vad som jämförs'], [
        ['Antal kunder, leverantörer och artiklar', 'Antal i M3 mot antal i Visma Business'],
        ['Lagersaldo', 'Summa antal i lager'],
        ['Huvudbok per år', 'Antal konteringar och summa debet per räkenskapsår'],
        ['Huvudbok per konto', 'Saldo per konto för hela den importerade perioden'],
        ['Kundreskontra och leverantörsreskontra', 'Saldo, och summa öppna poster för kunder'],
        ['Öppna orderrader', 'Summa restantal för kundorder och inköp'],
    ], [38, 62])
    s += [H2('Avstämning mot fil')]
    s += [P('Har ett steg importerats från fil (Fil/SQL utan kryss), stäms kontrollerna för det steget av mot filen i stället för mot M3. Kolumnen <b>Källa</b> visar ”M3” eller filnamnet. Programmet summerar filen på samma sätt som frågan i M3, till exempel antal rader, summa belopp per år eller saldo per konto. Vilken kolumn i filen som används står i <font name="Mono" size="9">mapping\\avstemming.json</font> (Steg, FilVerdi och FilNokkel).')]
    s += [P('Står det <b>INTE KONTROLLERAD</b>, har steget importerats från fil, men kontrollen vet inte vilken kolumn i filen den ska summera. Lägg till FilVerdi för kontrollen. <b>Validera mappning</b> kontrollerar också att kolumnerna som avstämningen använder finns i filen.')]
    s += [boks('Revisor', 'Avstämningen, loggfilen och eventuella felfiler är dokumentationen på att migreringen är fullständig och korrekt. Spara dem tillsammans med kundens godkännande.')]

    s += H1('9  Efter importen i Visma Business')
    s += [P('Konverteringsfabrikken skriver transaktionerna direkt i tabellerna. Saldotabellerna i Visma Business (AcBal, CustCurBal och SupCurBal) byggs därför inte automatiskt. Gör så här i Visma Business:')]
    s += [liste([
        'Kör <b>Regenerera redovisningssaldon</b> (bearbetning 196) från första importerade år och period. Bearbetningen kräver systemadministratör.',
        'Kör <b>Regenerera lagersaldon</b> (bearbetning 244).',
        'Ta ut saldobalans per år och jämför med M3.',
        'Kontrollera öppna poster i kund- och leverantörsreskontran mot M3 per övergångsdatum.',
        'Kontrollera några order och artiklar stickprovsvis tillsammans med kunden.',
    ], True)]

    s += [PageBreak()] + H1('10  Logg och felfiler')
    s += [P('Varje session får en loggfil i mappen <i>logg</i> med namnet KF_datum_klockslag.log. Rader som misslyckas skrivs till feil_steg_datum_klockslag.csv.')]
    s += [H2('Se felen i programmet')]
    s += [P('När ett steg har fel är statusen till höger om stegknappen understruken, till exempel ”134 458 skrivna, 38 fel”. Klicka på den så öppnas felfönstret. Med knappen <b>Visa felfil</b> öppnar du valfri felfil från mappen logg, även från tidigare körningar och från versioner före 1.33.')]
    s += [bilde('feilvindu'), Spacer(1, 3 * mm)]
    s += [liste([
        '<b>Orsaker</b> (överst): en rad per fel, med flest rader först. Många likadana fel blir på så sätt en kort lista. Kolumnen <b>Fält</b> visar mappningsraden som misslyckades (M3-fält → Visma Business-fält), och <b>Vad du kan göra</b> föreslår en åtgärd. Saknas en kod i kodmappningen står det vilket värde och vilken fil.',
        '<b>Rader</b> (nederst): raderna som misslyckades, med radnummer, nyckel, fel och fält, och därefter alla fält från källan i egna kolumner. Fälten som är mappade står först.',
        'Klicka på en orsak för att se bara raderna med den orsaken. <b>Visa alla rader</b> visar alla igen.',
        '<b>Öppna i Excel</b> öppnar felfilen.',
    ])]
    s += [H2('Felfilen')]
    s += [P('Felfilen är en CSV-fil med semikolon som avgränsare. Den har de här kolumnerna (de fyra första rubrikerna står på det språk som var valt):')]
    s += tabell(['Kolumn', 'Innehåll'], [
        ['Rad', 'Radnumret i källan (M3-frågan eller importfilen)'],
        ['Nyckel', 'Nyckeln till raden, till exempel kundnumret. Misslyckas raden innan nyckeln i Visma Business har skapats står M3-fältet och värdet, till exempel OKCUNO=10023.'],
        ['Fel', 'Vad som var fel, till exempel en kod som saknas i kodmappningen'],
        ['Fält', 'Mappningsraden som misslyckades, till exempel OKCSCD → CountryNo'],
        ['M3-kolumnerna', 'En kolumn per fält i källan, med M3-namnet som rubrik'],
    ], [20, 80])
    s += [P('Rätta orsaken, antingen i kodmappningen eller i M3. Kör sedan steget igen. För grunddata och order hoppas rader som redan har sparats över.')]
    s += [boks('Rätta i filen och importera den', 'Eftersom M3-kolumnerna har egna kolumner kan du rätta värdena i felfilen i Excel, spara den och använda den som importfil för steget med Fil/SQL (kapitel 6). Bara raderna i filen importeras. Ställ tillbaka steget till SQL efteråt.')]

    s += H1('11  Anpassa mappningen')
    s += [P('Varje steg är en JSON-fil i mappen <i>mapping</i>. Knapparna skapas automatiskt från filerna. Efter en ändring klickar du på <b>Läs in mappning igen</b> och <b>Validera mappning</b>.')]
    s += [H2('Visa och ändra mappningen i fönstret')]
    s += [P('Knappen <b>Visa/ändra mappning</b> till höger om varje stegknapp öppnar mappningen för steget i ett eget fönster. Du behöver inte öppna JSON-filen.')]
    s += [bilde('mapping'), Spacer(1, 3 * mm)]
    s += [liste([
        '<b>Namn i Visma Business</b>: fältnamnet så som användarna ser det i Visma Business, på det språk som är valt i Konverteringsfabrikken (till exempel Kundnr. för CustNo). Kolumnen fylls i av programmet och kan inte ändras. Namnen finns i <font name="Mono" size="9">konfig\\vb_feltnavn.csv</font> och kommer från Visma Business-dokumentationen. Är den tom finns fältet inte med i listan ännu.',
        '<b>Visma Business</b>: fältet (SQL-namnet) i måltabellen, till exempel Nm eller CustNo.',
        '<b>M3</b>: kolumnen i M3 som värdet hämtas från, till exempel OKCUNM. Hämtar steget från fil (Fil/SQL utan kryss) heter kolumnen <b>Importfil</b> med filnamnet, och namnet måste vara en rubrik i filen. Skriv <font name="Mono" size="9">=värde</font> för ett fast värde (till exempel =1) eller <font name="Mono" size="9">#max</font> för löpande nummer från det högsta befintliga.',
        '<b>Transformation</b>: hur värdet behandlas på vägen, till exempel <font name="Mono" size="9">trim|lookup:land</font>. Tom betyder att värdet kopieras som det är. Se tabellen nedan.',
        'Längst ned finns alltid fem lediga rader för nya fält. Fylls de kommer nya lediga rader.',
        'Töm alla fält på en rad, eller markera raden och tryck Delete, för att ta bort mappningen av fältet.',
        'Under tabellen står M3-frågan (KildeSql). Nya M3-kolumner läggs in i SELECT automatiskt när du sparar, med rätt tabellförkortning (till exempel m.IDCUA3) när frågan har flera tabeller. Kolumnen måste finnas i en av tabellerna i frågan. Ett fält från en annan M3-tabell kräver en JOIN, som måste skrivas för hand. Programmet varnar för kolumner det inte kan placera säkert och för kolumner som saknas i importfilen.',
        'Klicka på <b>Spara</b>. Mappningen sparas i mappningsfilen för steget och används direkt. Kör <b>Validera mappning</b> efteråt.'
    ])]
    s += [kode('''{
  "Id": "kunder",  "Rekkefolge": 20,  "Gruppe": "Kunder og leverandører",
  "Knapp": "Importer kunder",
  "KildeSql": "SELECT OKCUNO, OKCUNM FROM {M3}OCUSMA WHERE OKCONO = @CONO",
  "MaalTabell": "Actor",  "Nokkel": ["CustNo"],
  "Kolonner": [
    { "Maal": "ActNo",  "Sekvens": "max" },
    { "Maal": "CustNo", "Kilde": "OKCUNO", "Transform": "trim|nummer:kunde" },
    { "Maal": "Nm",     "Kilde": "OKCUNM", "Transform": "trim" }
  ]
}''')]
    s += tabell(['Fält', 'Betydelse'], [
        ['KildeSql', 'SQL mot M3. {M3} ersätts med schemat. @CONO, @DIVI och @FROMYEAR fylls i från inställningarna.'],
        ['MaalTabell, Nokkel', 'Tabellen i Visma Business, och kolumnerna som identifierar en rad'],
        ['Modus', 'hoppOverEksisterende (standard) eller insert'],
        ['KunHvisTom', 'true = steget körs bara mot en tom tabell'],
        ['Aktiv', 'false = knappen visas grå och hoppas över i Kör alla. Anges enklast med kryssrutan framför steget i fönstret.'],
        ['Oversettelser', 'Knapp, Gruppe, Beskrivelse och Merknad på svenska, danska och engelska (sv, da, en). Saknas en översättning visas den norska texten. Nya steg ska ha alla fyra språk.'],
        ['Kolonner', 'Maal (VB-kolumn), och antingen Kilde (M3-kolumn), Konstant eller Sekvens ("max" = fortsätt från högsta). Transform är valfri.'],
    ], [24, 76])
    s += [CondPageBreak(70 * mm), H2('Transformationer')]
    s += tabell(['Transform', 'Verkan'], [
        ['trim, upper, lower', 'Textbehandling'],
        ['int, long, decimal', 'Gör om till tal. Tomt värde blir 0.'],
        ['date, year, month', 'Datum som tal yyyymmdd, eller år eller månad från ett sådant datum'],
        ['negate, abs, positiv', 'Byter tecken, ger absolutvärde, eller gör negativa tal till 0 (används för summa debet)'],
        ['left:N, right:N, siffer', 'De första eller sista N tecknen, eller bara siffrorna'],
        ['default:X, nullhvistom', 'Ersätter tomt värde med X, eller med NULL'],
        ['lookup:NAVN', 'Slår upp i kodemapping\\NAVN.csv. Raden * är standardvärde. Utan träff blir det fel på raden.'],
        ['lookupellersamme:NAVN', 'Som lookup, men behåller värdet om det inte finns i filen'],
        ['nummer:SERIE', 'Gör om M3-nycklar med bokstäver till heltal via en nummerkarta'],
    ], [28, 72])
    s += [H2('Kodmappning och nummerserier')]
    s += [P('Kodmappningsfilerna är CSV-filer med två kolumner åtskilda med semikolon: M3-värde och Visma Business-värde. Första raden är rubrik, och rader som börjar med # är kommentarer.')]
    s += [P('Nummerserierna översätter M3-nycklar till heltal. Rena tal under seriens startvärde behålls. Andra värden får nytt nummer från startvärdet. Kartan sparas i <font name="Mono" size="9">kodemapping\\nummerkart_SERIE.csv</font> efter skarp körning, så att order och reskontra får samma nummer som kunden. Radera nummerkartorna om du återställer Visma Business-databasen från en säkerhetskopia.')]

    s += [PageBreak()] + H1('12  Arkivera en testad version på GitHub')
    s += [P('När en version av programmet är testad arkiveras den i GitHub-repot med knappen <b>Pusha till GitHub</b>. Då finns varje godkänd version med versionsnummer och beskrivning, och den kan hämtas fram igen senare.', 'lead')]
    s += [H2('Före första gången')]
    s += [avkrysning([
        '<b>Git for Windows</b> är installerat på migreringsservern (git-scm.com/download/win). Standardvalen i installationen är rätt. Saknas Git erbjuder programmet att öppna nedladdningssidan.',
        '<b>Repot finns på GitHub:</b> <font name="Mono" size="9">github.com/ExsitecWithFlisekompaniet/konverteringsfabrikken</font>, skapat som Private och helt tomt, alltså utan README, .gitignore eller licens.',
        '<b>Du har åtkomst</b> till repot med en GitHub-användare.',
    ])]
    s += [H2('Så gör du')]
    s += [liste([
        'Testa versionen: kör enhetstesterna (<font name="Mono" size="9">tests\\kjor_tester.bat</font>), <b>Validera mappning</b> och testkörning mot ett testföretag.',
        'Klicka på <b>Pusha till GitHub</b>.',
        'Kontrollera att versionsnumret är detsamma som överst i fönstret, till exempel v1.0.',
        'Skriv kort vad som är ändrat och hur det är testat.',
        'Kryssa i <b>Den här versionen är testad</b>. Knappen i fönstret går inte att klicka på förrän det är gjort.',
        'Klicka på <b>Pusha till GitHub</b> i fönstret. Loggen visar varje steg, och till sist ett meddelande om att versionen är skickad.',
    ], True)]
    s += [bilde('pushdialog', 92 * mm), Spacer(1, 3 * mm)]
    s += [P('Versionsnumret i fönstret är programmets eget och kan inte ändras i fönstret. Det ökas med en decimal för varje ny version som läggs ut (1.0, 1.1, 1.2 …). Huvudversionen (1 → 2) ökas bara efter beslut. Efter push visar toppen av fönstret <b>pushad till GitHub</b>. Ändras koden efteråt visas <b>ändrad efter push</b> tills nästa version är pushad.')]
    s += [H2('Första gången')]
    s += [liste([
        'Programmappen görs till ett Git-repo och kopplas till GitHub-adressen.',
        'Fönstret frågar dessutom efter namn och e-post. De står som författare av versionen på GitHub.',
        'GitHub öppnar ett inloggningsfönster. Logga in med GitHub-användaren. Windows kommer ihåg inloggningen, så du slipper det nästa gång.',
    ])]
    s += [boks('Kunddata', 'Loggfiler, felfiler, innstillinger.json (med servernamn och krypterat lösenord), nummerkartor och exe-filen skickas aldrig till GitHub. De är undantagna i filen .gitignore, och programmet stoppar dessutom om någon av dem ändå kommer med.', ORANSJE, RODLYS)]
    s += [P('Varje version blir en commit med en versionstagg (tag) på GitHub. Under <i>Tags</i> på repots sida ser du alla arkiverade versioner. Programmet ser aldrig GitHub-lösenordet. Inloggningen hanteras av Git Credential Manager, som följer med Git for Windows.')]

    s += [CondPageBreak(90 * mm), H2('Ge en kollega åtkomst och klona programmet')]
    s += [P('Ska en kollega använda eller vidareutveckla programmet ger du åtkomst till repot på GitHub, och kollegan hämtar (klonar) det till sin egen dator. Ge inte bort din egen programmapp: den innehåller loggar och inställningar, och kopplingen i mappen har ditt namn och din e-post som författare.')]
    s += [P('<b>Ge åtkomst</b> (görs av dig på github.com):')]
    s += [liste([
        'Öppna repot <font name="Mono" size="9">github.com/ExsitecWithFlisekompaniet/konverteringsfabrikken</font> och välj <b>Settings</b>.',
        'Välj <b>Collaborators and teams</b> (eller <b>Collaborators</b>) och <b>Add people</b>. Sök upp kollegans GitHub-användarnamn eller e-post.',
        'Välj roll: <b>Read</b> om kollegan bara ska använda programmet (kan klona men inte pusha), eller <b>Write</b> om kollegan ska vidareutveckla och pusha nya versioner.',
        'Kollegan får ett e-postmeddelande med inbjudan och måste godkänna den innan kloningen fungerar.',
    ], True)]
    s += [P('<b>Klona</b> (görs av kollegan på sin dator):')]
    s += [liste([
        'Installera Git for Windows (git-scm.com/download/win).',
        'Öppna kommandotolken och kör kommandot nedan. Första gången öppnas ett inloggningsfönster: logga in med <b>din egen</b> GitHub-användare.',
    ], True)]
    s += [kode('git clone https://github.com/ExsitecWithFlisekompaniet/konverteringsfabrikken.git C:\\Exsitec\\Konverteringsfabrikken')]
    s += [liste([
        'Dubbelklicka på <font name="Mono" size="9">build.bat</font> i mappen för att skapa <font name="Mono" size="9">Konverteringsfabrikken.exe</font>. Exe-filen finns inte på GitHub.',
        'Dubbelklicka på <font name="Mono" size="9">lag_snarvei.bat</font> för att få en genväg på skrivbordet.',
        'Starta programmet och fyll i egna inställningar. Första gången används exempelinställningarna, eftersom innstillinger.json inte följer med.',
    ], True, start=3)]
    s += [P('Loggar, inställningar, nummerkartor och GitHub-inloggningen följer inte med. Första gången kollegan klickar på <b>Pusha till GitHub</b> frågar programmet efter kollegans namn och e-post, så att nya versioner får rätt författare.')]
    s += [boks('Hämta nya versioner', 'När en ny version är pushad hämtar kollegan den med <font name="Mono" size="9">git pull</font> i programmappen och kör <font name="Mono" size="9">build.bat</font> igen. Stäng programmet först, annars kan exe-filen inte ersättas.')]

    s += [PageBreak()] + H1('13  Felsökning')
    s += tabell(['Meddelande eller symptom', 'Orsak', 'Åtgärd'], [
        ['Anslutningen misslyckas', 'Fel instans, databasnamn, SQL-inloggning eller lösenord, eller SQL-autentisering är inte påslagen', 'Testa samma inloggning i SQL Server Management Studio. SQL Server måste tillåta SQL Server-autentisering (mixed mode).'],
        ['Det sparade SQL-lösenordet kunde inte läsas', 'Lösenordet har sparats av en annan Windows-användare eller på en annan dator', 'Skriv in lösenordet och klicka på Spara inställningar'],
        ['Måltabellen finns inte', 'Fel tabellnamn i mappningen, eller fel databas', 'Kontrollera tabellnamnet och att anslutningen går till företagsdatabasen'],
        ['Kolumnen … finns inte i …', 'Mappningen använder ett kolumnnamn som inte finns i Visma Business', 'Rätta Maal i mapping-filen'],
        ['Källkolumnen … finns inte i M3-frågan', 'Kilde är inte med i SELECT, eller M3-kolumnen heter något annat', 'Rätta KildeSql eller Kilde'],
        ['Värdet … finns inte i kodmappning …', 'M3-koden saknas i CSV-filen', 'Lägg till koden i filen och kör steget igen'],
        ['… är inte ett heltal', 'Ett decimaltal ska till en heltalskolumn', 'Kontrollera mappningen. Använd int bara för värden utan decimaler.'],
        ['Text kortad till N tecken', 'M3-texten är längre än kolumnen i Visma Business', 'Bara en varning. Kontrollera om det är acceptabelt.'],
        ['… har redan N rader', 'Huvudbok eller reskontra har redan importerats', 'Återställ säkerhetskopian och radera nummerkartorna före ny körning'],
        ['Säkerhetskopian kunde inte skrivas till …', 'Backupmappen finns inte på SQL-servern, eller SQL Server-tjänsten har inte skrivrätt', 'Välj en annan BackupMappe i innstillinger.json, eller lämna den tom för SQL Servers standardmapp'],
        ['Säkerhetskopian är tagen av en databas med andra datafiler', 'Säkerhetskopian kommer från en annan databas, och filerna måste flyttas vid återställning', 'Återställ med SQL Server Management Studio och välj nya filplatser'],
        ['Tidsgränsen överskreds', 'Mycket stora tabeller', 'Öka KommandoTimeoutSek i innstillinger.json'],
        ['Git for Windows är inte installerat', 'Pusha till GitHub hittar inte git.exe', 'Installera Git for Windows och starta om programmet'],
        ['GitHub har ändringar som inte finns här', 'Repot på GitHub skapades med README eller andra filer', 'Skapa repot på nytt utan filer, eller be en utvecklare hämta ned ändringarna'],
        ['Hittade inte repot på GitHub', 'Fel adress, repot är inte skapat, eller användaren har inte åtkomst', 'Kontrollera adressen och logga in med rätt GitHub-användare'],
        ['git clone: Repository not found', 'Kollegan har inte åtkomst, eller har inte godkänt inbjudan', 'Ge åtkomst under Settings på GitHub, och be kollegan godkänna inbjudan i e-postmeddelandet'],
        ['Versionen finns redan på GitHub', 'Versionen har pushats tidigare, och koden är ändrad efteråt', 'Öka versionsnumret (ny programversion), bygg programmet och pusha igen'],
        ['Filen … saknar kolumnerna …', 'Rubrikerna i filen heter inte som M3-kolumnerna i mappningen', 'Ge kolumnerna i filen samma namn som Kilde i mapping-filen'],
        ['Hittar inte filen …', 'Filen har flyttats eller raderats efter att den valdes', 'Kryssa i Fil/SQL och ta bort krysset igen för att välja filen på nytt'],
        ['Rad N i … har fler kolumner än rubrikraden', 'Raden har en avgränsare för mycket, ofta ett semikolon i en text utan citattecken', 'Rätta raden i filen, eller sätt texten inom citattecken. Steget har rullats tillbaka.'],
        ['Kunde inte läsa … Är den öppen i Excel?', 'Filen är låst av ett annat program', 'Spara och stäng filen i Excel och försök igen'],
        ['Ogiltigt datum', 'M3-datumet är inte ett giltigt yyyymmdd-tal', 'Se Källrad i felfilen och rätta i M3, eller filtrera bort raden i KildeSql'],
    ], [27, 35, 38], fet_forste=True)

    s += H1('14  Checklista före go-live')
    s += [avkrysning([
        'Testmigrering är genomförd i ett testföretag och godkänd av kunden.',
        'Validera mappning rapporterar inga fel.',
        'Det finns en säkerhetskopia av den tomma produktionsdatabasen, och det är känt hur den återställs med Återställ VB-databasen.',
        'Alla steg är körda skarpt utan fel, eller så är felfilerna genomgångna och godkända.',
        'Avstämningen visar OK på alla kontrollpunkter och är exporterad till CSV.',
        'Redovisningssaldon och lagersaldon är regenererade i Visma Business.',
        'Saldobalans per år och öppna poster stämmer mot M3.',
        'Loggfil, felfiler och avstämning är arkiverade i projektet.',
        'Programversionen som användes är arkiverad på GitHub med Pusha till GitHub.',
        'Kunden har godkänt migreringen skriftligt.',
    ])]

    return s
