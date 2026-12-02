"""Användarhandboken på svenska. Ändras texten här, ska innhold_no.py, innhold_da.py och innhold_en.py ändras på samma sätt."""
from veiledning_felles import *

# Texterna på framsidan, överst och nederst på varje sida
RAMME = {
    'omslag': 'A N V Ä N D A R H A N D B O K',
    'undertittel': 'Migrering av företagsklient till Visma Business och Visma NXT',
    'versjon': 'VERSION', 'dato': 'DATUM', 'av': 'UTARBETAD AV',
    'topp': 'Användarhandbok',
    'bunn': 'Konverteringsfabrikken – användarhandbok v%s',
    'side': 'Sida %d',
    'tittel': 'Konverteringsfabrikken – användarhandbok',
    'emne': 'Migrering till Visma Business och Visma NXT',
}


def innhold():
    s = []
    s += [P('Innehåll', 'h1'), Linje(), Spacer(1, 4 * mm)]
    kap = ['Om Konverteringsfabrikken', 'Innan du börjar', 'Installera och starta', 'Fönstret', 'Inställningar',
           'Arbetsflöde steg för steg', 'Testkörning och skarp körning', 'Avstämning', 'Efter importen i Visma Business',
           'Logg och felfiler', 'Anpassa mappningen', 'Arkivera en testad version på GitHub', 'Felsökning', 'Checklista före go-live',
           'Råd och bästa praxis', 'Skapa tjänsteapp för Visma NXT']
    s += [P('<font name="Poppins-Medium" color="#5112AD">%d</font>&nbsp;&nbsp;&nbsp;%s' % (i + 1, k), 'lead') for i, k in enumerate(kap)]
    s += [Spacer(1, 6 * mm), boks('Viktigt', 'Ta alltid en säkerhetskopia av Visma Business-databasen före skarp körning, och kör hela flödet i ett testföretag före produktion. Programmet skriver direkt i databasen.', ORANSJE, RODLYS)]

    s += [PageBreak()] + H1('1  Om Konverteringsfabrikken')
    s += [P('Konverteringsfabrikken flyttar en företagsklient från ett källsystem (<b>Från system</b>) till en tom Visma Business-databas eller ett företag i Visma NXT. Källsystemet kan vara M3, ett annat system eller filer från kunden: programmet läser med SQL från databasen i källsystemet, eller från CSV- och Excel-filer, och skriver direkt i Visma Business-tabellerna. Varje del av migreringen har en egen knapp, så du kan köra, kontrollera och upprepa del för del.', 'lead')]
    s += [H2('Vad som flyttas')]
    s += [P('Tabellen visar stegen med M3 som exempel på källsystem. Med ett annat Från system heter tabellerna i källan något annat, men stegen och tabellerna i Visma Business är desamma.')]
    s += tabell(['Knapp', 'Från M3 (exempel)', 'Till Visma Business', 'Anmärkning'], [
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
    s += [P('Projekt som har skapats från mallprojektet MAL (kapitel 3) har dessutom <b>Importera avdelning</b> (R1, ansvarsenhet 1), <b>Importera projekt</b> (R7), <b>Importera anställd</b> (R3) och <b>Importera ordertransaktioner</b> (FreeInf3). Vilka fält i källan de hämtar från fyller du i under Visa/ändra mappning.')]
    s += [H2('Så fungerar programmet')]
    s += [P('Det är bra att känna till de fyra byggstenarna innan du börjar. Då är det lättare att förstå vad som händer, och var du rättar när något inte stämmer.')]
    s += tabell(['Byggsten', 'Vad det är', 'Var det finns'], [
        ['Steg', 'En del av migreringen, till exempel kunder. Varje steg har en egen knapp och körs för sig, så du kan kontrollera och upprepa del för del.', 'mapping\\*.json, en fil per steg'],
        ['Mappning', 'Vilket fält i Visma Business som får värdet från vilket fält i källsystemet, och hur värdet behandlas på vägen (transformation).', 'I stegfilen, och i fönstret Visa/ändra mappning'],
        ['Kodmappning', 'Översättning av koder som skiljer sig mellan de två systemen, till exempel landskod NO i källsystemet till landsnummer 578 i Visma Business.', 'kodemapping\\*.csv'],
        ['Nummerkarta', 'Översättning av nycklar med bokstäver från källsystemet till heltal i Visma Business, till exempel kund K1001 till 900001. Skapas vid skarp körning och används av senare steg.', 'kodemapping\\nummerkart_*.csv'],
    ], [18, 56, 26])
    s += [P('Varje steg läser raderna från källsystemet (med SQL eller från en fil), behandlar varje värde enligt mappningen och skriver alla rader till Visma Business i en enda operation. Går något fel under tiden rullas hela steget tillbaka, så att databasen aldrig blir stående halvfärdig.')]
    s += [boks('Råd', 'Läs kapitel 6 (arbetsflödet) före den första körningen, och håll dig till ordningen där. De flesta problem i en migrering beror på att steg körs i fel ordning, eller att kodmappningen inte är ifylld.')]
    s += [H2('Vad som inte flyttas')]
    s += [liste(['Priser och självkostnadspriser. Försäljningspriser finns i Visma Business-tabellen PrDcMat och självkostnadspris i StcBal.',
                 'Rabatter och textrader på order.',
                 'Exakt avprickning i reskontran. Rader med samma kund eller leverantör och fakturanummer räknas som en post.',
                 'Användare, behörigheter, blanketter, dokument och integrationer.'])]
    s += [P('Det som inte flyttas måste läggas upp manuellt i Visma Business eller flyttas på annat sätt. Kom överens med kunden i förväg om vem som gör det, och när.')]

    s += H1('2  Innan du börjar')
    s += [P('Det här måste vara på plats före den första körningen:')]
    s += [avkrysning([
        '<b>Server:</b> Windows med .NET Framework 4.8 (standard på Windows Server 2016 och senare).',
        '<b>Databasåtkomst:</b> Läsrätt till databasen i källsystemet (när data hämtas med SQL) och skrivrätt till Visma Business-företagsdatabasen. För säkerhetskopiering krävs behörighet att ta säkerhetskopior.',
        '<b>Tom företagsdatabas:</b> Företaget är upplagt i Visma Business, och databasen har inga transaktioner.',
        '<b>Grundinställningar i Visma Business:</b> Valuta, länder, enheter, momskoder, betalningsvillkor och redovisningsperioder är upplagda.',
        '<b>Kontonummerserie (AcInt):</b> Intervallen för kunder och leverantörer är angivna, och nummerserierna i inställningarna ligger inom dem.',
        '<b>Kodmappning:</b> Filerna i mappen <i>kodemapping</i> är ifyllda, så att koderna i källsystemet översätts till numren i Visma Business.',
        '<b>Säkerhetskopia:</b> Det finns en säkerhetskopia av den tomma Visma Business-databasen.',
        '<b>Klargörande:</b> Det är klarlagt med kunden vilka data som ska med (för M3: företag och division), och från vilket år huvudboken ska hämtas.',
    ])]
    s += [H2('Frågor att klargöra med kunden')]
    s += [P('Klargör de här frågorna innan du börjar. Svaren styr inställningarna och vilka steg som ska vara med, och de är lättare att få på plats tidigt än mitt i en migrering.')]
    s += tabell(['Fråga', 'Varför det är viktigt'], [
        ['Vilket företag ska flyttas (i M3: företag CONO och division DIVI)?', 'Bara data för valt företag hämtas. Fel val ger fel data eller inga data alls.'],
        ['Hur många års huvudbokshistorik behövs?', 'Fler år ger längre körtid och större databas. Revisorn har ofta krav på hur mycket som måste finnas tillgängligt.'],
        ['Vilket är övergångsdatumet, och när slutar registreringen i källsystemet?', 'Det som registreras i källsystemet efter det sista uttaget kommer inte med. Kom överens om ett datum då källsystemet fryses.'],
        ['Ska öppna order och inköp flyttas?', 'Ska de inte flyttas slår du av stegen med Aktiv/Inaktiv.'],
        ['Vilka koder används i källsystemet (länder, valutor, enheter, betalningsvillkor, momskoder)?', 'Alla koder som används måste finnas i kodmappningen. Annars får fältet värdet 999.'],
        ['Vem godkänner resultatet hos kunden?', 'Avstämningen och kontrollen i Visma Business bör göras tillsammans med någon som känner till siffrorna.'],
    ], [42, 58])
    s += [boks('Tidsåtgång', 'Grunddata och order tar oftast några minuter. Huvudboken kan ta lång tid om det är många år och miljontals konteringar. Gör en testkörning av huvudboken i testföretaget, och använd tiden den tar för att planera produktionskörningen.')]

    s += [PageBreak()] + H1('3  Installera och starta')
    s += [liste(['Packa upp zip-filen till en mapp på migreringsservern, till exempel <font name="Mono" size="9">C:\\Exsitec\\Konverteringsfabrikken</font>.',
                 'Starta <b>Konverteringsfabrikken.exe</b>.',
                 'Startar inte programmet bygger du det själv: dubbelklicka på <b>build.bat</b>. Det använder kompilatorn som följer med Windows och kräver varken Visual Studio eller internet.'], True)]
    s += [H2('Första gången du startar')]
    s += [liste([
        'Först visas <b>projektvalet</b> (se nedan). Skriv ett namn under <b>Nytt projekt</b>, till exempel kundnamnet, och klicka på <b>Skapa</b>.',
        'Programmet öppnas på fliken <b>Anslutning och urval</b>, eftersom anslutningen inte är ifylld ännu.',
        'Fyll i fälten (kapitel 5). Håll muspekaren över ett fält för att se en förklaring.',
        'Klicka på <b>Testa anslutning</b> i ramen Från system och i ramen Till system. Aktivitetsfönstret ska visa OK för både källsystemet och Visma Business (eller Visma NXT). Hämtar Från system bara från filer finns det inget att testa där.',
        'Klicka på <b>Spara inställningar</b> i båda ramarna. Nästa gång öppnas programmet direkt på fliken Import.',
        'Dubbelklicka på <font name="Mono" size="9">lag_snarvei.bat</font> om du vill ha en genväg på skrivbordet.',
    ], True)]
    s += [H2('Mapparna')]
    s += tabell(['Mapp eller fil', 'Innehåll'], [
        ['Prosjekter\\<namn>\\', 'En mapp per projekt, med konfig, mapping, kodemapping, logg och Kundefiler enligt nedan. Allt programmet sparar hamnar i projektet som är öppet.'],
        ['Prosjekter\\<namn>\\Kundefiler\\', 'Lägg kundens importfiler (CSV och Excel) här. Filväljaren startar alltid i den här mappen vid import från fil.'],
        ['Prosjekter\\<namn>\\Backup\\', 'Säkerhetskopior av Visma Business-databasen för projektet (när SQL Server körs på den här datorn)'],
        ['mapping\\, kodemapping\\ och konfig\\innstillinger.eksempel.json i programmappen', 'Mallen som nya projekt skapas från när du inte kopierar från ett projekt. Den är också källan till M3-delen av mappningen.'],
        ['FraSystemer\\<namn>\\', 'Egna Från system (källsystem) som kan väljas när ett nytt projekt skapas från MAL: källdelen av mappningen, avstämningen och kodmappningen. Se ”Mallprojektet MAL och Från system” nedan.'],
        ['konfig\\innstillinger.json', 'Från system och Till system, SQL-instanser, databaser, SQL-inloggningar och krypterade lösenord, Visma NXT-anslutning, företag, division, från-år, batchstorlek, timeout och nummerserier'],
        ['mapping\\', 'En fil per steg (knapp), och avstemming.json med kontrollerna'],
        ['kodemapping\\', 'Översättning av koder (källsystem;Visma Business) och nummerkartorna som skapas vid körning'],
        ['logg\\', 'Logg för varje session, och CSV-filer med rader som misslyckades'],
        ['src\\', 'Källkod'],
        ['Brukerveiledning.pdf, Brukerveiledning_sv.pdf, _da.pdf, _en.pdf', 'Det här dokumentet på norska, svenska, danska och engelska. Knappen Användarhandbok (PDF) i programmet öppnar det på det valda språket.'],
    ], [32, 68])

    s += [H2('Projekt')]
    s += [P('Varje kund eller migrering är ett <b>projekt</b>. Ett projekt har en egen mapp, <font name="Mono" size="9">Prosjekter\\&lt;namn&gt;</font> i programmappen, med egna inställningar (anslutningar och lösenord), mappning, kodmappning, nummerkartor, logg och undermappen <b>Kundefiler</b>. Det du gör i ett projekt påverkar aldrig de andra.')]
    s += [P('När programmet startar visas projektvalet först:')]
    s += [liste([
        '<b>Välj projekt</b>: välj ett projekt i listan och klicka på <b>Öppna</b> (eller Enter). Projektet du öppnade senast är valt.',
        '<b>Nytt projekt</b>: skriv namnet och klicka på <b>Skapa</b>. Finns projektet <b>MAL</b> är <b>Kopiera från befintligt</b> ikryssat med MAL valt. Med kryss kopieras inställningarna, mappningen och kodmappningen från projektet du väljer. Nummerkartor, logg, kundfiler och logotyp kopieras inte, och inga filer är valda för stegen i det nya projektet. Kopierar du från MAL väljer du också <b>Från system</b> (se nedan). Utan kryss skapas projektet från mallen i programmappen.',
        '<b>Ta bort projekt</b>: välj projektet och klicka på <b>Ta bort</b>. Du får en varning med mappen och antalet filer. Svarar du Ja tas hela projektmappen bort, även kundfilerna. Det går inte att ångra.',
        '<b>Byt projekt</b> (22) högst upp i huvudfönstret stänger projektet och visar projektvalet igen. Projektnamnet står i titelraden och under programnamnet.',
    ])]
    s += [bilde('prosjekt'), Spacer(1, 3 * mm)]
    s += [boks('Första gången med projekt', 'Har du använt programmet före version 1.73 flyttas din konfiguration (inställningar, mappning, kodmappning, nummerkartor och logg) automatiskt in i projektet <b>Flisekompaniet</b> första gången programmet startar. Mappningen och kodmappningen i programmappen blir kvar som mall för nya projekt.')]

    s += [H2('Mallprojektet MAL och Från system')]
    s += [P('<b>MAL</b> är mallprojektet för nya uppdrag. Det har inget Från system: mappningen har bara Visma Business-sidan (alla fält i måltabellerna, fasta värden och löpande nummer), och stegen kan inte köras i MAL. Ändringar på Visma Business-sidan som ska gälla alla nya uppdrag gör du i MAL.')]
    s += [P('När du skapar ett nytt projekt med kopia från MAL väljer du <b>Från system</b> i projektvalet. Källdelen av mappningen (kolumnerna i källan, frågorna, avstämningen och kodmappningen) läggs då in i det nya projektet:')]
    s += [liste([
        '<b>M3</b>: M3 med SQL, eller fil per steg med Fil/SQL. M3-delen hämtas från mallen i programmappen.',
        '<b>M3 (fil)</b>: som M3, men alla steg hämtas från filer (kapitel 5).',
        '<b>Ett sparat Från system</b>, till exempel <i>On Property</i>: ett källsystem som har sparats från ett tidigare projekt med knappen <b>Spara som Från system</b>.',
        '<b>Nytt Från system …</b>: skriv namnet och välj typen: <b>SQL eller fil per steg</b> (egen SQL-anslutning och frågor, som M3) eller <b>Bara fil</b> (alla steg från filer). Projektet får mappningen från MAL utan källor. Fyll i kolumnerna från systemet under Visa/ändra mappning, och klicka på <b>Spara som Från system</b> i ramen Från system när mappningen är klar. Då kan nästa projekt välja systemet.',
    ])]
    s += [P('Systemen sparas i mappen <font name="Mono" size="9">FraSystemer</font> i programmappen och är gemensamma för alla projekt. Med ett eget Från system står systemets namn i stället för ”M3” överallt i programmet: i knappar, kolumnrubriker, verktygstips, meddelanden och aktivitetsfönstret (till exempel <b>Stäm av On Property mot Visma Business</b>).')]

    s += [H2('Kundlogotyp')]
    s += [P('Mitt i topplisten visas kundens logotyp (23), så att du alltid ser vilken kund du arbetar med. Har projektet ingen logotyp visas en streckad ram med texten <b>Kundlogotyp här</b>. Klicka på ramen eller logotypen för att hämta eller byta den:')]
    s += [liste([
        'Skriv adressen till kundens webbplats (till exempel www.flisekompaniet.no) eller till själva logotypbilden och klicka på <b>Hämta logotyp</b>. Logotypen visas i fönstret innan du sparar.',
        'Eller klicka på <b>Välj bildfil …</b> och välj en PNG-, JPG-, GIF- eller BMP-fil från datorn.',
        'Klicka på <b>Spara</b>. Logotypen sparas i projektet (<font name="Mono" size="9">konfig\\logo.png</font>) och gäller bara det projektet. Nya projekt, även kopior, börjar utan logotyp. <b>Ta bort logotyp</b> tar bort den, och ramen visas igen.',
    ], True)]
    s += [bilde('logo', 95 * mm), Spacer(1, 3 * mm)]
    s += [boks('SVG-logotyper', 'Programmet kan inte visa SVG-bilder. Har webbplatsen bara logotypen som SVG får du ett meddelande om det. Spara logotypen som PNG (till exempel med en skärmklippning) och använd <b>Välj bildfil …</b>.')]

    s += [PageBreak()] + H1('4  Fönstret')
    s += [P('Programmet har samma utseende som Visma Business NXT: ljusgrå bakgrund, vita paneler, vita knappar med grå kant som blir persikofärgade när du pekar på dem, huvudknappar i dämpad blågrön (petrol) och typsnittet Inter. Typsnittet ligger i mappen fonter och används utan att det behöver installeras. Knappar som inte kan användas, och inaktiva steg, är ljusgrå.')]
    s += [P('Fönstret har två flikar (17). På fliken <b>Anslutning och urval</b> fyller du i anslutningen och använder verktygsknapparna (2 och 3), med ett eget aktivitetsfönster under. Fliken <b>Import</b> har stegen, testkörningen och aktivitetsfönstret. Fliken Anslutning och urval har två ramar: <b>Från system</b> (2) och <b>Till system</b> (20). Programmet öppnas på Import när båda är ifyllda, annars på Anslutning och urval. Fönstret öppnas med samma storlek och placering som när du senast stängde programmet.')]
    s += [boks('Verktygstips', 'Håll muspekaren över en knapp, en kryssruta eller ett fält, så visas en förklaring av vad den gör. Det gäller alla knappar och fält i programmet, även de som är grå för att de inte kan användas just nu, och knapparna i dialogrutorna. Över en stegknapp ser du också beskrivning, måltabell och var data hämtas från.')]
    s += [bilde('tilkobling_merket'), Spacer(1, 3 * mm)]
    s += [bilde('vindu_merket'), Spacer(1, 4 * mm)]
    s += tabell(['Nr', 'Del', 'Funktion'], [
        ['1', 'Version', 'Programmets versionsnummer.'],
        ['2', 'Från system', 'Systemet som konverteras från (M3, M3 (fil) eller ett eget Från system), med egen SQL-instans, SQL-inloggning och lösenord, databas och schema, och för M3 företag (CONO), division (DIVI) och första år för huvudboken. Med M3 (fil) och andra system med bara fil hämtas allt från filer, och SQL-fälten är dolda (kapitel 5).'],
        ['3', 'Knapparna i Från system', 'Testa anslutning och Spara inställningar. Spara inställningar sparar bara fälten i Från system. Med ett eget Från system finns även <b>Spara som Från system</b> här (kapitel 3).'],
        ['4', 'Testkörning', 'När rutan är ikryssad rullas allt tillbaka efter körningen. Utan kryss sparas data, och texten blir röd.'],
        ['5', 'Databastriggers', 'Om triggrarna i Visma Business-databasen ska köras vid import. Standard är av.'],
        ['6', 'Användarhandbok (PDF)', 'Öppnar det här dokumentet på valt språk.'],
        ['7', 'Pusha till GitHub', 'Står direkt efter versionsnumret och visar samtidigt om versionen är arkiverad. På knappen står ”<font color="#E05050"><b>Inte</b></font> Pushad till GitHub”: ”Inte” är rött när den här versionen inte är pushad, eller koden har ändrats efter push. När versionen är pushad försvinner ”Inte”, och det står ”Pushad till GitHub”. Klicka på knappen för att arkivera en testad version i GitHub-repot. Se kapitel 12.'],
        ['8', 'Dagens citat', 'Ett nytt citat från en känd person varje gång programmet startas. Citaten finns i konfig\\sitater.txt, och du kan lägga till egna.'],
        ['9', 'Stegknappar', 'Efter rubriken Importsteg står status: Klar, eller steget som körs och hur många rader som har lästs. En knapp per del, grupperade och i ordning. Grupperna har varannan vit och ljusgrå bakgrund. Kryssrutan Aktiv/Inaktiv längst till vänster slår av och på steget: bara ikryssade steg körs med Kör alla aktiva steg. Håll muspekaren över en knapp för att se beskrivning, måltabell och källa.'],
        ['10', 'Förhandsgranska', 'Visar de första 200 raderna så som de blir i Visma Business. Inget skrivs.'],
        ['11', 'Status', 'Resultatet av den senaste körningen: antal skrivna och fel. Blått betyder testkörning, grönt betyder sparat, orange betyder fel och rött betyder att steget misslyckades. Har steget fel är texten understruken: klicka på den för att se felen grupperade efter orsak (kapitel 10).'],
        ['12', 'Kör alla, Stäm av, Stoppa, Fri dataimport och Visa felfil', 'Kör alla aktiva steg i ordning, jämför källsystemet med Visma Business, stoppar pågående körning, importerar till valfri tabell med eget SQL-skript (kapitel 11), eller öppnar en felfil från mappen logg (kapitel 10).'],
        ['13', 'Aktivitetsfönstret', 'Allt som händer, med klockslag. Samma sak skrivs till en fil i mappen logg. Kopiera fel och brister härifrån och klistra in dem till Claude när något ska rättas.'],
        ['14', 'Språk', 'Väljer språk för hela programmet: norska, svenska, danska eller engelska. Se nedan.'],
        ['15', 'Fil/SQL', 'Ikryssad hämtar steget data från källsystemet med SQL. Utan kryss hämtas data från en CSV- eller Excel-fil. Se kapitel 6. När Från system bara använder filer (till exempel M3 (fil)) står knappen <b>Välj fil</b> här i stället.'],
        ['16', 'Visa/ändra mappning', 'Öppnar mappningen för steget: vilka fält i Visma Business som hämtas från vilka fält i källsystemet eller importfilen. Allt kan ändras och sparas. Se kapitel 11.'],
        ['17', 'Flikar', 'Växlar mellan Anslutning och urval (2, 3, 20 och 21) och Import (resten). Varje flik behåller det du har gjort där. Aktivitetsfönstret finns på båda flikarna och visar samma sak.'],
        ['18', 'Säkerhetskopiering och återställning', 'Säkerhetskopiera VB-databasen och Återställ VB-databasen. Se kapitel 7.'],
        ['19', 'Validera mappning och Läs in mappning igen', 'Kontrollerar mappningsfilerna mot databaserna, eller läser in dem igen efter en ändring. Se kapitel 11.'],
        ['20', 'Till system', 'Systemet som konverteras till: Visma Business (SQL-instans, SQL-inloggning, lösenord och VB-databas) eller Visma NXT (företags-ID och tjänsteapp). Se kapitel 5.'],
        ['21', 'Knapparna i Till system', 'Testa anslutning och Spara inställningar för Visma Business eller Visma NXT. Spara inställningar sparar bara fälten i Till system. För Visma Business finns även Hämta land och valuta från VB här.'],
        ['22', 'Byt projekt', 'Stänger projektet och visar projektvalet, där du kan öppna, skapa eller ta bort projekt. Se kapitel 3.'],
        ['23', 'Kundlogotyp', 'Kundens logotyp mitt i topplisten. Utan logotyp visas ramen ”Kundlogotyp här”. Klicka för att hämta logotypen från kundens webbplats eller välja en bildfil. Logotypen gäller bara projektet. Se kapitel 3.'],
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
    s += [P('Fliken <b>Anslutning och urval</b> har två ramar. <b>Från system</b> är systemet som konverteras från, och <b>Till system</b> är systemet som konverteras till. Varje ram har en listruta <b>System</b> och sin egen inloggning, så källsystemet kan ligga på en annan SQL Server än Visma Business. Vilka fält Från system har beror på systemet: M3, M3 (fil) eller ett eget Från system (avsnitten nedan). Längst ned i varje ram finns knapparna <b>Testa anslutning</b> och <b>Spara inställningar</b>, som bara gäller den ramen. Fyll i fälten, testa och spara varje ram för sig. Inställningarna sparas i <font name="Mono" size="9">konfig\\innstillinger.json</font>.')]
    s += [H2('Från system: M3')]
    s += [P('Välj <b>M3</b> i listrutan System när data ska hämtas från M3-databasen med SQL (eller från fil för enskilda steg med Fil/SQL). Välj <b>M3 (fil)</b> när alla steg ska hämtas från filer, se nästa avsnitt.')]
    s += tabell(['Fält', 'Förklaring', 'Exempel'], [
        ['SQL-instans', 'SQL Server-instansen där M3-databasen ligger', 'M3SRV eller SERVER\\INSTANS'],
        ['SQL-inloggning', 'SQL Server-inloggning mot M3-databasen', 'sa'],
        ['Lösenord', 'Lösenordet till SQL-inloggningen. Visas dolt och sparas krypterat för inloggad Windows-användare.', '–'],
        ['M3-databas', 'Databasen med M3-tabellerna', 'M3BE'],
        ['M3-schema', 'Schemat som M3-tabellerna ligger i', 'MVXJDTA'],
        ['Företag (CONO)', 'M3-företagsnummer', '100'],
        ['Division (DIVI)', 'M3-division för redovisning och order', 'AAA'],
        ['Huvudbok från år', 'Första år som hämtas för huvudbok och reskontra', '2015'],
    ], [24, 40, 36])
    s += [H2('Från system: M3 (fil) – bara filimport')]
    s += [P('Har du inte tillgång till M3-databasen, men får uttag från kunden som filer, väljer du <b>M3 (fil)</b> i listrutan System under Från system. Valet gäller direkt; klicka på <b>Spara inställningar</b> i ramen för att komma ihåg det. Det sparas i projektets inställningar och gäller bara det projektet, så andra projekt kan fortfarande hämta från M3 med SQL.')]
    s += [bilde('tilkobling_m3fil'), Spacer(1, 3 * mm)]
    s += [liste([
        'SQL-fälten (SQL-instans, SQL-inloggning, lösenord, M3-databas, M3-schema, företag, division och huvudbok från år) och knappen <b>Testa anslutning</b> i Från system är dolda. I stället står texten ”Alla steg hämtas från filer (CSV eller Excel) med M3-kolumnnamn som rubriker. Ingen SQL-anslutning till M3 görs.”',
        'På fliken Import har varje stegrad knappen <b>Välj fil</b> i stället för kryssrutan Fil/SQL. Filväljaren börjar i <b>Kundefiler</b> i projektet. Till höger i raden står filnamnet, eller ”fil: inte vald”.',
        'Kör eller förhandsgranskar du ett steg som saknar fil, stoppar programmet med meddelandet ”Ingen fil är vald för ”…”. Klicka på ”Välj fil” i stegraden.”',
        'Filerna måste uppfylla samma krav som vid Fil/SQL (kapitel 6): rubrikerna ska heta som M3-kolumnerna i mappningen.',
        '<b>Fri dataimport</b> har bara fil som datakälla (kapitel 11).',
        'Avstämningen jämför med filerna. Kontroller som inte hör till ett steg visar INTE KONTROLLERAD (kapitel 8).',
    ])]
    s += [bilde('import_m3fil'), Spacer(1, 3 * mm)]
    s += [boks('Tillbaka till M3', 'Välj M3 i listrutan och spara, så kommer SQL-fälten, Testa anslutning och Fil/SQL tillbaka. Fälten du fyllde i tidigare finns kvar.')]
    s += [H2('Från system: eget system')]
    s += [P('Är projektet skapat med ett eget Från system (kapitel 3) visar listrutan System bara det systemet, och namnet står i titeln och undertiteln.')]
    s += [P('Exempel: projekt med Från system On Property (SQL eller fil per steg).'), bilde('tilkobling_eget'), Spacer(1, 3 * mm)]
    s += [liste([
        '<b>SQL eller fil per steg</b>: fälten är SQL-instans, SQL-inloggning, lösenord, <b>Databas</b> och <b>Schema</b>. Företag, division och huvudbok från år finns bara för M3 och är dolda. <b>Testa anslutning</b> visar namnet på databasen. Varje steg kan hämta från SQL eller från fil med Fil/SQL, som för M3.',
        '<b>Bara fil</b>: som M3 (fil). SQL-fälten är dolda, och varje stegrad har knappen <b>Välj fil</b>.',
        '<b>Spara som Från system</b> sparar källdelen av mappningen i projektet (kolumnerna från källan, frågorna, avstämningen och kodmappningen) tillbaka till systemet i <font name="Mono" size="9">FraSystemer</font>, så att nästa projekt får med den.',
        'Systemets namn står i stället för ”M3” i hela programmet, även i Visa/ändra mappning och i avstämningen.',
    ])]
    s += [P('Fliken Import med On Property som exempel. Knappen heter <b>Stäm av On Property mot Visma Business</b>.'), bilde('import_eget'), Spacer(1, 3 * mm)]
    s += [H2('Till system: Visma Business')]
    s += tabell(['Fält', 'Förklaring', 'Exempel'], [
        ['SQL-instans', 'SQL Server-instansen där Visma Business-databasen ligger', 'localhost eller SERVER\\INSTANS'],
        ['SQL-inloggning', 'SQL Server-inloggning mot Visma Business-databasen', 'sa'],
        ['Lösenord', 'Lösenordet till SQL-inloggningen. Visas dolt och sparas krypterat för inloggad Windows-användare.', '–'],
        ['VB-databas', 'Den tomma företagsdatabasen i Visma Business', 'F0001'],
    ], [24, 40, 36])
    s += [boks('Uppgraderat från en äldre version', 'Före version 1.57 använde M3 och Visma Business samma SQL-instans, inloggning och lösenord. Första gången du startar den nya versionen får Från system samma värden som Till system, så allt fungerar som förut. Ändra dem om M3 ligger på en annan server.')]
    s += [H2('Till system: Visma NXT')]
    s += [P('Välj <b>Visma NXT</b> i listrutan under Till system. Då byts fälten ut mot anslutningen till ett företag i Visma Business NXT. NXT har ingen SQL-åtkomst: programmet ansluter till GraphQL-API:et och loggar in som en <b>tjänsteapp</b> (client credentials) i Visma Connect.')]
    s += [bilde('tilkobling_nxt'), Spacer(1, 3 * mm)]
    s += tabell(['Fält', 'Förklaring', 'Exempel'], [
        ['Företags-ID', 'Företagets Visma.net-ID i Business NXT. Finns i Visma.net Admin och i Business NXT.', '9112233'],
        ['ISV-användare', 'Tjänsteappens klient-ID från Visma Developer Portal. Samma namn som användaren i Business NXT.', 'isv_kf'],
        ['Klienthemlighet', 'Tjänsteappens hemlighet. Visas dold och sparas krypterad för inloggad Windows-användare.', '–'],
    ], [24, 52, 24])
    s += [liste([
        'Registrera tjänsteappen i Visma Developer Portal, skapa klient-ID och klienthemlighet under Credentials och lägg till integrationen <b>Business NXT GraphQL Service API</b>. Visma måste godkänna den. Se kapitel 16 för en fullständig beskrivning.',
        'I Business NXT läggs klient-ID:t in som användare med «Connect application», och användaren får åtkomst till företaget i tabellen <b>Connect Application Access</b>.',
        'Fyll i fälten, klicka på <b>Testa anslutning</b> och sedan <b>Spara inställningar</b> i ramen Till system. Testet hämtar en token från Visma Connect och läser kontoplanen i företaget. OK visar antalet konton.',
    ], True)]
    s += [H2('Import till Visma NXT')]
    s += [P('När Till system är Visma NXT visar fliken Import samma steg som för Visma Business: kontoplan, kunder, leverantörer, lager, artiklar, lagersaldo, kund- och inköpsorder med rader, huvudbok och reskontra. En grön rad överst visar företags-ID:t. Knapparna för databasutlösare, säkerhetskopiering, återställning, avstämning och Fri dataimport finns bara för Visma Business och är dolda.')]
    s += [liste([
        '<b>Samma mappning som för Visma Business.</b> Programmet slår själv upp fältnamnen i NXT (datamodellen i NXT kopplar SQL-namnen, t.ex. CustNo, till fälten i API:et, t.ex. customerNo). Kolumner som inte finns i NXT, eller som NXT tilldelar själv (aktörsnumret), skickas inte och listas i aktivitetsfönstret.',
        '<b>Validera mappning</b> visar vilka fält som skickas till NXT för varje steg och om källkolumnerna finns. Kör den först.',
        '<b>Förhandsvisa</b> visar raderna så som de skickas till NXT, med fältnamnen i NXT.',
        '<b>Testkörning skickar ingenting.</b> NXT kan inte rulla tillbaka, så testkörningen läser och kontrollerar alla rader (kodmappning, tal och nycklar) och visar hur många som skulle ha skickats. Fel hamnar i felfilen som vanligt.',
        '<b>Skarp körning</b> skickar raderna i omgångar om 100. Rader som NXT avvisar skrivs till felfilen med meddelandet från NXT. Övriga sparas. Rader som redan finns (samma kontonummer, kundnummer, leverantörsnummer eller artikelnummer) hoppas över, så steget kan köras igen när felen är rättade.',
        '<b>Ordernummer tilldelas av NXT.</b> Kör orderhuvudet före orderraderna. Numret NXT ger varje order sparas i <font name="Mono" size="9">kodemapping\\nummerkart_nxt_kundeordre.csv</font> (och <font name="Mono" size="9">_innkjop</font>), och raderna kopplas till rätt order med det. Order som finns i filen har skickats tidigare och hoppas över.',
        '<b>Huvudbok och reskontra</b> skrivs direkt i transaktionstabellerna i NXT, som i Visma Business, och bara när tabellen är tom. Regenerera saldona i NXT efteråt (kapitel 9).',
        '<b>Radera i NXT</b> (röd knapp på stegraden) raderar de rader som den senaste skarpa körningen av steget skapade – inget annat. Programmet sparar primärnyckeln för varje rad det skapar (<font name="Mono" size="9">logg\\nxt_siste_&lt;steg&gt;.json</font>), och en ny skarp körning ersätter listan. Du måste bekräfta innan något raderas, och med Testkörning visas bara antalet. Radera i omvänd ordning mot importen: rader före huvud, reskontra och huvudbok före kunder och kontoplan. Raderade order tas bort från nummerkartan så att de kan importeras igen.',
    ])]
    s += [boks('Viktigt', 'NXT har ingen återställning: det som har skickats blir kvar – även om du stoppar körningen. Det som den senaste skarpa körningen av ett steg skapade kan raderas igen med ”Radera i NXT”. Testkör först, och kör gärna mot ett testföretag före produktionsföretaget.', ORANSJE, RODLYS)]
    s += [bilde('import_nxt'), Spacer(1, 3 * mm)]
    s += [boks('Lösenord', 'Lösenorden och klienthemligheten sparas krypterade med Windows (DPAPI) och kan bara läsas av samma Windows-användare på samma dator. Loggar du in som en annan användare måste de skrivas in igen.')]
    s += [H2('Så hittar du värdena')]
    s += [P('Vet du inte vad du ska fylla i kan du ta reda på det själv i SQL Server Management Studio, eller fråga kundens IT-avdelning.')]
    s += [liste([
        '<b>SQL-instans:</b> Namnet du loggar in med i Management Studio. Är SQL Server installerat på samma dator räcker det ofta med <font name="Mono" size="9">localhost</font>.',
        '<b>Databaserna:</b> Finns under Databases i Management Studio. Företagsdatabasen i Visma Business heter oftast F följt av företagsnumret, till exempel F0001.',
        '<b>Företag och division (M3):</b> Kör frågan nedan mot M3-databasen. Den visar vilka företag och divisioner som har kunder.',
    ])]
    s += [kode('SELECT OKCONO, OKDIVI, COUNT(*) AS Antall FROM MVXJDTA.OCUSMA GROUP BY OKCONO, OKDIVI')]
    s += [boks('Råd om inloggning', 'Från system och Till system har var sin SQL-inloggning. Inloggningen sa fungerar alltid, men egna inloggningar för migreringen är prydligare: källsystemet behöver bara läsrätt, Visma Business behöver skrivrätt, och sysadmin om du ska säkerhetskopiera och återställa från programmet. Spara inte inställningarna i en ram förrän Testa anslutning i den ramen visar OK.')]
    s += [H2('Inställningar som bara finns i filen')]
    s += tabell(['Inställning', 'Förklaring'], [
        ['Batchstorrelse', 'Antal rader som skrivs åt gången. Standard 5000.'],
        ['KommandoTimeoutSek', 'Hur länge en fråga får köra innan den avbryts. Standard 3600 sekunder. Öka den för mycket stora huvudböcker.'],
        ['BackupMappe', 'Mappen på SQL-servern där säkerhetskopior sparas när SQL Server inte körs på den här datorn (annars används mappen Backup i projektet). Den skapas automatiskt om den saknas. Lämna den tom för att använda SQL Servers standardmapp för säkerhetskopior.'],
        ['Nummerserier', 'Startnummer för nya kund-, leverantörs-, lager- och ordernummer. Se kapitel 11.'],
        ['StegKilder', 'Om varje steg hämtar från källsystemet med SQL eller från fil, och vilken fil. Anges med kryssrutan Fil/SQL i fönstret, eller med knappen Välj fil när Från system bara använder filer. Se kapitel 5 och 6.'],
        ['Sprak', 'Språket som programmet använder: no, sv, da eller en. Anges med språkvalet uppe till höger i fönstret.'],
    ], [28, 72])

    s += [PageBreak()] + H1('6  Arbetsflöde steg för steg')
    s += [P('Följ den här ordningen. Gör hela flödet i ett testföretag först, och upprepa det i produktion när testet är godkänt.', 'lead')]
    s += [liste([
        '<b>Säkerhetskopiera VB-databasen.</b> Ger en punkt att gå tillbaka till.',
        '<b>Testa anslutning</b> i Från system och i Till system. Loggen ska visa OK för både källsystemet och Visma Business (för M3 även antal kunder i företaget). Hämtar Från system bara från filer finns det inget att testa där.',
        '<b>Validera mappning.</b> Programmet kontrollerar att alla tabeller och kolumner finns i båda databaserna, och att kodmappningsfilerna finns på plats. Rätta allt som rapporteras som FEL, och klicka på <b>Läs in mappning igen</b>.',
        '<b>Förhandsgranska</b> varje steg. Gå igenom kolumnen _Fel och kontrollera att värdena ser rätt ut.',
        '<b>Testkör</b> varje steg med Testkörning ikryssad. Du får antal rader och fel utan att något sparas.',
        '<b>Kör skarpt i ordning.</b> Ta bort krysset för Testkörning och kör stegen uppifrån och ned, eller använd <b>Kör alla aktiva steg</b>. Bekräfta när programmet frågar.',
        '<b>Stäm av källsystemet mot Visma Business.</b> Knappen har namnet på Från system, till exempel Stäm av M3 mot Visma Business. Alla kontrollpunkter ska visa OK. Se kapitel 8.',
        '<b>Regenerera saldon i Visma Business.</b> Se kapitel 9.',
        '<b>Kontrollera i Visma Business.</b> Kontrollera saldobalans per år, öppna poster, order och lager, och låt kunden godkänna.',
    ], True)]
    s += [H2('Vad du ska titta efter i varje moment')]
    s += tabell(['Moment', 'Bra resultat', 'Om inte'], [
        ['Testa anslutning', 'OK för källsystemet (för M3 med antal kunder i företaget), och OK för Visma Business', 'Kontrollera instans, databas, inloggning och lösenord. Är antalet kunder 0 i M3 är företaget (CONO) fel.'],
        ['Validera mappning', 'Inga rader med FEL. Varningar (VARN) bör läsas, men stoppar inte.', 'Rätta mapping-filen eller kodmappningen, klicka på Läs in mappning igen och validera på nytt.'],
        ['Förhandsgranska', 'Värdena ser rätt ut, och kolumnen _Fel är tom', 'Läs felet i _Fel. Det anger vilket fält och vilket värde som är problemet.'],
        ['Testkörning', 'Status visar antal skrivna och 0 fel, i blått', 'Klicka på statusen och se felen grupperade efter orsak (kapitel 10). Rätta och testkör igen.'],
        ['Skarp körning', 'Samma antal som i testkörningen, nu i grönt', 'Vid fel har resten av steget sparats. Rätta orsaken och kör steget igen; rader som redan finns hoppas över.'],
        ['Avstämning', 'OK på alla kontrollpunkter', 'Se kapitel 8 om vanliga orsaker till avvikelser.'],
    ], [18, 38, 44])
    s += [boks('Råd', 'Ta ett steg i taget första gången: förhandsgranska, testkör och titta på resultatet innan du går vidare. När alla steg går felfritt i testkörning kan du använda Kör alla aktiva steg. Kopiera gärna felmeddelanden från aktivitetsfönstret till Claude om du kör fast.')]
    s += [H2('Rekommenderat förlopp från test till produktion')]
    s += tabell(['När', 'Vad', 'Var'], [
        ['1–3 veckor före', 'Full testmigrering: alla steg, avstämning och kontroll tillsammans med kunden. Rätta mappning och kodmappning tills allt går felfritt.', 'Testföretag'],
        ['Några dagar före', 'Ny testmigrering med färska data, för att fånga upp nya koder och nya kunder. Anteckna hur lång tid varje del tar.', 'Testföretag'],
        ['Övergångsdagen', 'Källsystemet fryses. Säkerhetskopia av den tomma produktionsdatabasen, skarp körning av alla steg, avstämning och regenerering av saldon.', 'Produktion'],
        ['Efteråt', 'Kunden kontrollerar och godkänner. Logg, felfiler och avstämning arkiveras.', 'Produktion'],
    ], [18, 64, 18])
    s += [H2('Välja vilka steg som körs')]
    s += [P('Framför varje stegknapp finns en kryssruta, <b>Aktiv/Inaktiv</b>. Ta bort krysset för steg som inte ska vara med för den här kunden, till exempel inköpsorder. Steget blir grått och hoppas över i <b>Kör alla aktiva steg</b>. Valet sparas i mapping-filen för steget och gäller även nästa gång.')]
    s += [H2('Hämta data från fil i stället för SQL')]
    s += [P('Kryssrutan <b>Fil/SQL</b> framför varje stegknapp väljer var steget hämtar data från. Ikryssad (standard) läses källsystemet med SQL. Utan kryss läses en CSV- eller Excel-fil, till exempel ett uttag som kunden har gjort, eller en fil som har rättats för hand.')]
    s += [liste([
        'Ta bort krysset för <b>Fil/SQL</b>. Ett filfönster öppnas.',
        'Välj filen (.csv, .txt, .xlsx eller .xlsb). Föregående fil för steget är förvald.',
        'Statusfältet till höger visar filnamnet. Valet och filen sparas i <font name="Mono" size="9">konfig\\innstillinger.json</font> och gäller även nästa gång.',
        'Kryssa i igen för att gå tillbaka till SQL. Filen sparas, så den föreslås om du tar bort krysset på nytt. Så byter du också till en annan fil.',
    ], True)]
    s += tabell(['Krav på filen', 'Förklaring'], [
        ['Rubriker', 'Första raden är rubriker, och de måste heta som källkolumnerna i mapping-filen för steget (för M3 till exempel OKCUNO, OKCUNM). Stora och små bokstäver spelar ingen roll. Extra kolumner ignoreras. Är första raden information (till exempel en rubrik från exporten) hoppas den över, och rubrikerna hämtas från raden under. Aktivitetsfönstret visar vilken rad som används.'],
        ['CSV', 'Semikolon, komma eller tabb, upptäcks automatiskt. Text med avgränsare eller radbrytningar sätts inom citattecken. UTF-8 eller ANSI (Windows-1252), som Excel sparar.'],
        ['Excel', '.xlsx, .xlsm och .xlsb (binär Excel-arbetsbok, vanligt för stora exporter). Första bladet läses. Formler ger värdet som senast beräknades i Excel. Programmet tittar på innehållet i filen, inte bara filändelsen. Det gamla .xls-formatet och lösenordsskyddade filer stöds inte: spara dem som .xlsx, .xlsb eller CSV utan lösenord. Kolumner som har värden men ingen rubrik läses inte; aktivitetsfönstret visar en varning med kolumnbokstaven.'],
        ['Kolumner som saknas', 'Saknas en kolumn från mappningen i filen stoppar steget. Är <font name="Mono" size="9">"HoppOverManglendeKolonner": true</font> satt i mapping-filen hoppas sådana fält över i stället (med varning), och fältet får 0 eller tom text. En nyckelkolumn som saknas stoppar alltid.'],
        ['Värden', 'Läses som text och går igenom samma transformationer och kodmappningar som data som hämtas med SQL. Datum måste ha den form som transformationerna i mappningen förväntar sig (för M3 tal på formen yyyymmdd).'],
        ['Stora filer', 'Filen läses rad för rad, så även mycket stora uttag, till exempel hela huvudboken, kan importeras. Excel har en gräns på drygt 1 miljon rader per blad; använd CSV för större uttag.'],
        ['Avstämning', 'Avstämningen jämför med filen för steg som har importerats från fil. Se kapitel 8.'],
        ['Urval', 'Hela filen importeras. Filtret i KildeSql (företag, division, år, status) gäller inte, och raderna läses i filens ordning.'],
    ], [22, 78])
    s += [boks('Stäng filen i Excel', 'Är filen öppen i Excel kan den vara låst. Spara och stäng den innan du förhandsgranskar eller kör steget. Förhandsgranska, Validera mappning och testkörning fungerar på samma sätt som med SQL.')]
    s += [boks('Ordningen spelar roll', 'Kunder och leverantörer måste köras skarpt före order och reskontra. Lager måste köras skarpt före lagersaldo och orderrader. Skälet är att senare steg använder nummerkartorna som skapas i de första stegen.')]
    s += [boks('Bara filer', 'Använder Från system bara filer, till exempel <b>M3 (fil)</b> (kapitel 5), finns inte Fil/SQL. Då har varje stegrad knappen <b>Välj fil</b>, och alla steg hämtas från filer. Saknar ett steg fil kommer meddelandet ”Ingen fil är vald för ”…”. Klicka på ”Välj fil” i stegraden.”')]
    s += [H2('Flera filer i ett steg')]
    s += [P('Ett steg kan hämta från flera filer som kopplas ihop på en nyckel, till exempel artiklar från MITMAS och försäljningsenheten från MITAUN, kopplade på artikelnumret (MMITNO i MITMAS och MUITNO i MITAUN).')]
    s += [liste([
        'Klicka på <b>Välj fil</b> (eller ta bort krysset för Fil/SQL) och markera alla filer i filväljaren med Ctrl.',
        'I fönstret som visas väljer du <b>Huvudfil</b>: varje rad i den blir en rad i Visma Business. De andra filerna är tilläggsfiler.',
        'Välj <b>nyckeln</b> för varje fil. Nyckeln i tilläggsfilerna föreslås från huvudfilen (samma namn, eller samma fält med ett annat prefix, som MMITNO → MUITNO).',
        'Skriv eventuellt ett <b>filter</b> för tilläggsfilerna, till exempel <font name="Mono" size="9">MUAUTY=1</font>. Flera villkor skiljs åt med semikolon, och alla måste passa.',
    ], True)]
    s += [P('För varje rad i huvudfilen används den första raden i tilläggsfilen med samma nyckel som passar filtret. Utan träff blir fälten från tilläggsfilen tomma, och raden behålls. Aktivitetsfönstret visar hur många rader som har lästs och passat filtret, och hur många rader som saknade träff. Alla filer måste ha rubriker. I Visa/ändra mappning får varje fil en egen Importfil-kolumn (kapitel 11).')]
    s += [boks('Avstämning', 'Avstämningen mot fil använder bara huvudfilen.')]

    s += H1('7  Testkörning och skarp körning')
    s += [liste([
        '<b>En transaktion per steg.</b> Varje steg körs i en databastransaktion. Misslyckas något, eller klickar du på <b>Stoppa</b>, rullas hela steget tillbaka och inget har sparats.',
        '<b>Testkörning</b> skriver allt och rullar tillbaka till sist. Nummerkartorna sparas inte.',
        '<b>Skarp körning</b> ber dig bekräfta och visar vilken databas som skrivs till.',
        '<b>Rader med fel</b> hoppas över och skrivs till en CSV-fil i mappen logg. Resten av steget sparas. Statusen visar antal fel i orange. Klicka på den för att se felen (kapitel 10).',
        '<b>Grunddata och order</b> hoppar över rader som redan finns, till exempel samma kundnummer. Du kan köra dem igen för att få med rader som misslyckades.',
        '<b>Huvudbok och reskontra</b> körs bara när måltabellen är tom. Det förhindrar dubbel import av historik. Måste de köras igen återställer du säkerhetskopian och raderar nummerkartorna.',
    ])]

    s += [H2('När använder du vad')]
    s += [liste([
        '<b>Testkörning</b> använder du så länge du rättar fel och vill se resultatet. Den kan köras hur många gånger som helst, även i produktionsdatabasen, eftersom inget sparas.',
        '<b>Skarp körning</b> använder du när testkörningen är felfri. Ta en säkerhetskopia precis innan. Texten Testkörning blir röd när krysset är borttaget, som en påminnelse om att data nu sparas.',
        '<b>Databastriggers</b> låter du normalt vara avslagna. Importen går mycket snabbare utan dem, och Visma Business bygger saldona när du regenererar dem efteråt (kapitel 9).',
    ])]
    s += [boks('Råd', 'Ta en säkerhetskopia före varje skarpt steg som är svårt att göra om, särskilt huvudbok och reskontra. Anteckna vilken säkerhetskopia som togs före vilket steg, så är det lätt att välja rätt fil om du måste gå tillbaka.')]
    s += [boks('Säkerhetskopior i projektet', 'Varje projekt har mappen <font name="Mono" size="9">Backup</font>. När SQL Server körs på samma dator som programmet sparar <b>Säkerhetskopiera VB-databasen</b> säkerhetskopian där, och <b>Återställ VB-databasen</b> öppnar filfönstret där. Programmet ger SQL Server-tjänsten skrivrätt till mappen. Finns SQL Server på en annan dator används BackupMappe på SQL-servern som tidigare, och aktivitetsfönstret meddelar det.')]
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
    s += [P('Klicka på <b>Stäm av … mot Visma Business</b>. Knappen har namnet på Från system, till exempel Stäm av M3 mot Visma Business. Ett fönster visar varje kontrollpunkt med källan (källsystemet eller fil), värdet i källan, värdet i Visma Business och differensen (Visma Business minus källan). Status är OK när differensen ligger inom toleransen, annars AVVIKELSE. Klicka på <b>Exportera CSV</b> för att lägga resultatet till migreringsdokumentationen.')]
    s += tabell(['Kontroll', 'Vad som jämförs'], [
        ['Antal kunder, leverantörer och artiklar', 'Antal i källan mot antal i Visma Business'],
        ['Lagersaldo', 'Summa antal i lager'],
        ['Huvudbok per år', 'Antal konteringar och summa debet per räkenskapsår'],
        ['Huvudbok per konto', 'Saldo per konto för hela den importerade perioden'],
        ['Kundreskontra och leverantörsreskontra', 'Saldo, och summa öppna poster för kunder'],
        ['Öppna orderrader', 'Summa restantal för kundorder och inköp'],
    ], [38, 62])
    s += [H2('Avstämning mot fil')]
    s += [P('Har ett steg importerats från fil (Fil/SQL utan kryss), stäms kontrollerna för det steget av mot filen i stället för mot källsystemet. Kolumnen <b>Källa</b> visar namnet på Från system (till exempel M3) eller filnamnet. Programmet summerar filen på samma sätt som frågan mot källsystemet, till exempel antal rader, summa belopp per år eller saldo per konto. Vilken kolumn i filen som används står i <font name="Mono" size="9">mapping\\avstemming.json</font> (Steg, FilVerdi och FilNokkel).')]
    s += [P('Står det <b>INTE KONTROLLERAD</b>, har steget importerats från fil, men kontrollen vet inte vilken kolumn i filen den ska summera. Lägg till FilVerdi för kontrollen. <b>Validera mappning</b> kontrollerar också att kolumnerna som avstämningen använder finns i filen.')]
    s += [H2('När avstämningen visar AVVIKELSE')]
    s += [P('En avvikelse betyder att siffrorna inte stämmer mellan källan och Visma Business. Hitta orsaken innan du går vidare. De här orsakerna är vanligast:')]
    s += tabell(['Avvikelse', 'Vanlig orsak', 'Vad du gör'], [
        ['Färre rader i Visma Business', 'Rader misslyckades och finns i felfilen, eller steget är inte kört skarpt', 'Titta på statusen och felfilen för steget. Rätta och kör steget igen.'],
        ['Fler rader i Visma Business', 'Det fanns redan data i databasen, till exempel från en tidigare körning', 'Återställ säkerhetskopian av den tomma databasen och kör igen.'],
        ['Summa per år stämmer inte', 'Från-året har ändrats, eller konteringar i källsystemet har registrerats efter uttaget', 'Kontrollera Huvudbok från år (M3), och om källsystemet var fryst.'],
        ['Saldo per konto stämmer inte', 'Konton har slagits ihop eller översatts i kodmappningen', 'Kontrollera om det är avsiktligt. Dokumentera förklaringen om avvikelsen är korrekt.'],
        ['INTE KONTROLLERAD', 'Steget har importerats från fil, och kontrollen saknar FilVerdi', 'Se avsnittet ovan.'],
        ['INTE KONTROLLERAD (bara fil)', 'Från system använder bara filer (till exempel M3 (fil)), och kontrollen hör inte till något steg (Steg saknas i avstemming.json)', 'Lägg till Steg och FilVerdi för kontrollen, eller bortse från den.'],
    ], [24, 40, 36])
    s += [boks('Revisor', 'Avstämningen, loggfilen och eventuella felfiler är dokumentationen på att migreringen är fullständig och korrekt. Spara dem tillsammans med kundens godkännande.')]

    s += H1('9  Efter importen i Visma Business')
    s += [P('Konverteringsfabrikken skriver transaktionerna direkt i tabellerna. Saldotabellerna i Visma Business (AcBal, CustCurBal och SupCurBal) byggs därför inte automatiskt. Gör så här i Visma Business:')]
    s += [liste([
        'Kör <b>Regenerera redovisningssaldon</b> (bearbetning 196) från första importerade år och period. Bearbetningen kräver systemadministratör.',
        'Kör <b>Regenerera lagersaldon</b> (bearbetning 244).',
        'Ta ut saldobalans per år och jämför med källsystemet.',
        'Kontrollera öppna poster i kund- och leverantörsreskontran mot källsystemet per övergångsdatum.',
        'Kontrollera några order och artiklar stickprovsvis tillsammans med kunden.',
    ], True)]

    s += [PageBreak()] + H1('10  Logg och felfiler')
    s += [P('Varje session får en loggfil i mappen <i>logg</i> med namnet KF_datum_klockslag.log. Rader som misslyckas skrivs till feil_steg_datum_klockslag.csv.')]
    s += [H2('Se felen i programmet')]
    s += [P('När ett steg har fel är statusen till höger om stegknappen understruken, till exempel ”134 458 skrivna, 38 fel”. Klicka på den så öppnas felfönstret. Med knappen <b>Visa felfil</b> öppnar du valfri felfil från mappen logg, även från tidigare körningar och från versioner före 1.33.')]
    s += [bilde('feilvindu'), Spacer(1, 3 * mm)]
    s += [liste([
        '<b>Orsaker</b> (överst): en rad per fel, med flest rader först. Många likadana fel blir på så sätt en kort lista. Kolumnen <b>Fält</b> visar mappningsraden som misslyckades (fält i källan → fält i Visma Business), och <b>Vad du kan göra</b> föreslår en åtgärd. Saknas en kod i kodmappningen står det vilket värde och vilken fil.',
        '<b>Rader</b> (nederst): raderna som misslyckades, med radnummer, nyckel, fel och fält, och därefter alla fält från källan i egna kolumner. Fälten som är mappade står först.',
        'Klicka på en orsak för att se bara raderna med den orsaken. <b>Visa alla rader</b> visar alla igen.',
        '<b>Öppna i Excel</b> öppnar felfilen.',
    ])]
    s += [H2('Felfilen')]
    s += [P('Felfilen är en CSV-fil med semikolon som avgränsare. Den har de här kolumnerna (de fyra första rubrikerna står på det språk som var valt):')]
    s += tabell(['Kolumn', 'Innehåll'], [
        ['Rad', 'Radnumret i källan (frågan mot källsystemet eller importfilen)'],
        ['Nyckel', 'Nyckeln till raden, till exempel kundnumret. Misslyckas raden innan nyckeln i Visma Business har skapats står fältet i källan och värdet, till exempel OKCUNO=10023 från M3.'],
        ['Fel', 'Vad som var fel, till exempel en kod som saknas i kodmappningen'],
        ['Fält', 'Mappningsraden som misslyckades, till exempel OKCSCD → CountryNo'],
        ['Källkolumnerna', 'En kolumn per fält i källan, med kolumnnamnet i källan som rubrik'],
    ], [20, 80])
    s += [P('Rätta orsaken, antingen i kodmappningen eller i källsystemet. Kör sedan steget igen. För grunddata och order hoppas rader som redan har sparats över.')]
    s += [H2('Exempel: landskoder som saknas')]
    s += [P('Den vanligaste bristen är en kod som inte finns i kodmappningen. Från version 1.97 stoppar raden inte av det: värdet blir <b>999</b> (eller värdet på raden <font name="Mono" size="9">*</font> om filen har en sådan rad), och aktivitetsfönstret visar en varning per kodmappningsfil efter körning och Förhandsgranska, till exempel ”38 rader har värden som inte finns i kodmappning land.csv och fick 999: IT (17), ES (9), PL (7) …”. 999 måste finnas i måltabellen i Visma Business där fältet är ett uppslag (land, valuta, prisgrupp). Så här lägger du in koderna som saknas:')]
    s += [liste([
        'Kör <b>Förhandsgranska</b> eller en testkörning, och läs varningen i aktivitetsfönstret. Den visar vilka värden som saknas, med antal rader.',
        'Öppna <font name="Mono" size="9">kodemapping\\land.csv</font> i Anteckningar eller Excel.',
        'Lägg till en rad per kod som saknas, med koden från källsystemet och landsnumret i Visma Business, till exempel <font name="Mono" size="9">IT;380</font>. Kontrollera att numren finns i Visma Business (landtabellen, Ctry).',
        'Spara filen, och stäng den om den är öppen i Excel.',
        'Kör steget igen med testkörning, och kontrollera att varningen är borta. Kör sedan skarpt.',
    ], True)]
    s += [boks('Redan kört skarpt?', 'Är raden sparad med 999 hoppar en ny körning över den, eftersom nyckeln finns. Återställ säkerhetskopian och kör steget igen, eller rätta fältet i Visma Business.')]
    s += [boks('Land och valuta från Visma Business', 'Knappen <b>Hämta land och valuta från VB</b> längst ned i ramen Till system läser tabellerna Land (Ctry) och Valuta (Cur) i Visma Business-databasen och skriver alla koder till <font name="Mono" size="9">land.csv</font> och <font name="Mono" size="9">valuta.csv</font>. Koden från källsystemet är ISO-koden (till exempel NO och NOK), och värdet är numret i Visma Business. Koder som inte finns i Visma Business, till exempel den tomma koden, behålls. Databasen ändras inte, och de gamla filerna sparas som .bak. Aktivitetsfönstret visar vilka nummer som har ändrats.')]
    s += [boks('Rätta i filen och importera den', 'Eftersom fälten från källan har egna kolumner kan du rätta värdena i felfilen i Excel, spara den och använda den som importfil för steget med Fil/SQL (kapitel 6). Bara raderna i filen importeras. Ställ tillbaka steget till SQL efteråt.')]

    s += H1('11  Anpassa mappningen')
    s += [P('Varje steg är en JSON-fil i mappen <i>mapping</i>. Knapparna skapas automatiskt från filerna. Efter en ändring klickar du på <b>Läs in mappning igen</b> och <b>Validera mappning</b>.')]
    s += [H2('Visa och ändra mappningen i fönstret')]
    s += [P('Knappen <b>Visa/ändra mappning</b> till höger om varje stegknapp öppnar mappningen för steget i ett eget fönster. Du behöver inte öppna JSON-filen.')]
    s += [bilde('mapping'), Spacer(1, 3 * mm)]
    s += [liste([
        '<b>Namn i Visma Business</b>: fältnamnet så som användarna ser det i Visma Business, på det språk som är valt i Konverteringsfabrikken (till exempel Kundnr. för CustNo). Kolumnen fylls i av programmet och kan inte ändras. Namnen finns i <font name="Mono" size="9">konfig\\vb_feltnavn.csv</font> och kommer från Visma Business-dokumentationen. Är den tom finns fältet inte med i listan ännu.',
        '<b>Visma Business</b>: fältet (SQL-namnet) i måltabellen, till exempel Nm eller CustNo.',
        '<b>Källkolumnen</b> (rubriken är namnet på Från system, till exempel M3): kolumnen i källsystemet som värdet hämtas från, till exempel OKCUNM i M3. Hämtar steget från fil (Fil/SQL utan kryss) heter kolumnen <b>Importfil</b> med filnamnet, och namnet måste vara en rubrik i filen. Skriv <font name="Mono" size="9">#max</font> för löpande nummer från det högsta befintliga.',
        '<b>Flera fält till ett textfält</b>: skriv fälten med # emellan, till exempel <font name="Mono" size="9">OKCUA1#OKCUA2</font>. Värdena slås ihop med ett mellanslag, och tomma fält hoppas över. Det är bara tillåtet för textfält i Visma Business; för tal och datum stoppas det vid sparande, i Validera mappning och före körning.',
        '<b>Hämtar steget från flera filer</b> (kapitel 6) har varje fil en egen kolumn: Importfil 1 (huvudfilen), Importfil 2 och så vidare. Fyll bara i en Importfil-kolumn per rad.',
        '<b>Fast värde</b>: ett värde som skrivs till fältet på alla rader, i stället för värdet från källkolumnen, till exempel 1. Det används som det är, utan transformation, så skriv det så som det ska stå i Visma Business. Källfältet och transformationen blir grå och sparas, så att de används igen om du tömmer Fast värde.',
        '<b>Transformation</b>: hur värdet behandlas på vägen, till exempel <font name="Mono" size="9">trim|lookup:land</font>. Tom betyder att värdet kopieras som det är. Se tabellen nedan.',
        '<b>Alla fält i måltabellen</b> finns i mappningen. Rader utan källfält och fast värde är grå: det är fält i Visma Business som inte är mappade, och de importeras inte. Fyll i ett fält i källan eller ett fast värde för att ta med fältet.',
        'Längst ned finns alltid fem lediga rader för nya fält. Fylls de kommer nya lediga rader.',
        'Töm alla fält på en rad, eller markera raden och tryck Delete, för att ta bort mappningen av fältet.',
        'Under tabellen står frågan mot källsystemet (KildeSql). Nya källkolumner läggs in i SELECT automatiskt när du sparar, med rätt tabellförkortning (till exempel m.IDCUA3) när frågan har flera tabeller. Kolumnen måste finnas i en av tabellerna i frågan. Ett fält från en annan tabell i källsystemet kräver en JOIN, som måste skrivas för hand. Programmet varnar för kolumner det inte kan placera säkert och för kolumner som saknas i importfilen.',
        'Klicka på <b>Spara</b>. Mappningen sparas i mappningsfilen för steget och används direkt. Kör <b>Validera mappning</b> efteråt.'
    ])]
    s += [H2('Exempel: lägga till ett fält')]
    s += [P('Kunden vill ha med adressrad 3 på kunderna. Så här gör du:')]
    s += [liste([
        'Klicka på <b>Visa/ändra mappning</b> för steget Importera kunder.',
        'Skriv Visma Business-fältet på en ledig rad längst ned, och källkolumnen bredvid (i M3 till exempel OKCUA3). Kolumnen Namn i Visma Business visar fältnamnet, så att du ser att du har valt rätt fält.',
        'Skriv <font name="Mono" size="9">trim</font> i Transformation för att ta bort blanksteg.',
        'Klicka på <b>Spara</b>. Källkolumnen läggs in i frågan automatiskt.',
        'Klicka på <b>Validera mappning</b>, och därefter på <b>Förhandsgranska</b> för att se att värdena kommer med.',
    ], True)]
    s += [boks('Råd', 'Ändra mappningen i testföretaget först, och spara mapping-filerna som användes i produktion. Arkivera gärna versionen med Pusha till GitHub, så att ändringarna är dokumenterade.')]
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
        ['KildeSql', 'SQL mot källsystemet (exemplet ovan är kundsteget från M3). {M3} ersätts med schemat i Från system, och @CONO, @DIVI och @FROMYEAR med företag, division och från-år från inställningarna.'],
        ['MaalTabell, Nokkel', 'Tabellen i Visma Business, och kolumnerna som identifierar en rad'],
        ['Modus', 'hoppOverEksisterende (standard), insert, eller erstatt: alla rader i måltabellen tas bort före importen (i samma transaktion, så testkörning och fel rullar tillbaka borttagningen). Med erstatt säger bekräftelsen före skarp körning att alla befintliga rader tas bort.'],
        ['HoppOverManglendeKolonner', 'true = vid import från fil hoppas fält över när kolumnen inte finns i filen (med varning), i stället för att steget stoppar. Se kapitel 6.'],
        ['KunHvisTom', 'true = steget körs bara mot en tom tabell'],
        ['Aktiv', 'false = knappen visas grå och hoppas över i Kör alla. Anges enklast med kryssrutan framför steget i fönstret.'],
        ['Oversettelser', 'Knapp, Gruppe, Beskrivelse och Merknad på svenska, danska och engelska (sv, da, en). Saknas en översättning visas den norska texten. Nya steg ska ha alla fyra språk.'],
        ['Kolonner', 'Maal (VB-kolumn), och antingen Kilde (källkolumn, flera med #), Konstant (Fast värde) eller Sekvens ("max" = fortsätt från högsta). Transform är valfri. En rad med bara Maal är ett fält som inte är mappat.'],
    ], [24, 76])
    s += [CondPageBreak(70 * mm), H2('Transformationer')]
    s += tabell(['Transform', 'Verkan'], [
        ['trim, upper, lower', 'Textbehandling'],
        ['int, long, decimal', 'Gör om till tal. Tomt värde blir 0.'],
        ['date, year, month', 'Datum som tal yyyymmdd, eller år eller månad från ett sådant datum'],
        ['negate, abs, positiv', 'Byter tecken, ger absolutvärde, eller gör negativa tal till 0 (används för summa debet)'],
        ['left:N, right:N, siffer', 'De första eller sista N tecknen, eller bara siffrorna'],
        ['default:X, nullhvistom', 'Ersätter tomt värde med X, eller med NULL'],
        ['bool01', 'Gör om ja/nej till 1 eller 0: 1, J, Y, true och X (stora eller små bokstäver) ger 1, och allt annat, även blankt, ger 0 (till exempel resultatkonto markerat med x i Excel)'],
        ['lookup:NAVN', 'Slår upp i kodemapping\\NAVN.csv. Raden * är standardvärde. Utan träff (och utan *-rad) blir värdet 999, och aktivitetsfönstret visar en varning med värdena som saknades (kapitel 10).'],
        ['vboppslag:TABELL.KOLONNE.VERDI', 'Slår upp i en tabell i Visma Business under körningen, till exempel vboppslag:Cur.ISO.CurNo (ISO-kod → valutanummer). Blankt ger tomt värde, och en okänd kod ger fel på raden. Bara för Visma Business.'],
        ['lookupellersamme:NAVN', 'Som lookup, men behåller värdet om det inte finns i filen'],
        ['nummer:SERIE', 'Gör om nycklar med bokstäver från källan till heltal via en nummerkarta'],
    ], [28, 72])
    s += [H2('Kodmappning och nummerserier')]
    s += [P('Kodmappningsfilerna är CSV-filer med två kolumner åtskilda med semikolon: värdet i källsystemet och värdet i Visma Business. Första raden är rubrik, och rader som börjar med # är kommentarer.')]
    s += [P('Nummerserierna översätter nycklar från källsystemet till heltal. Rena tal under seriens startvärde behålls. För kunder behålls alla kundnummer från källan som är rena tal, även över startvärdet, så att kunderna får samma nummer i Visma Business som i källsystemet (från 1.69). Andra värden får nytt nummer från startvärdet. Kartan sparas i <font name="Mono" size="9">kodemapping\\nummerkart_SERIE.csv</font> efter skarp körning, så att order och reskontra får samma nummer som kunden. Radera nummerkartorna om du återställer Visma Business-databasen från en säkerhetskopia.')]

    s += [CondPageBreak(90 * mm), H2('Fri dataimport: valfri tabell med eget SQL-skript')]
    s += [P('Med knappen <b>Fri dataimport</b> (mellan Stoppa och Visa felfil) importerar du till valfri tabell i Visma Business, utanför mappningsfilerna. Använd den för data som inte har ett eget steg, till exempel priser, e-postadresser eller en extra tabell från kunden. Kan du inte SQL-skript, fråga Claude.')]
    s += [bilde('dataimport', 125 * mm), Spacer(1, 3 * mm)]
    s += [liste(['<b>Tabell i Visma Business</b> överst till vänster: listrutan visar alla tabeller i Visma Business-databasen, lästa varje gång fönstret öppnas. Skriv för att söka. Bredvid står antal fält, hur många som är obligatoriska och hur många rader tabellen har nu (orange om den inte är tom). <b>Skapa SELECT-mall</b> skapar ett skript med alla fält, obligatoriska fält först.',
                 '<b>SQL-skript för importen</b> under tabellen. Datakällan heter <font name="Mono" size="9">#Kilde</font> i skriptet. Börjar skriptet med SELECT eller WITH skrivs raderna till tabellen, och kolumnnamnen måste heta som fälten i tabellen (använd AS). Värdena kontrolleras som i importstegen, obligatoriska fält som saknas får 0, tom text eller 1900-01-01, och rader med fel går till en felfil. Tomt skript skriver in #Kilde direkt; kolumner som inte finns i tabellen hoppas då över och visas i aktivitetsfönstret. Andra skript (INSERT, UPDATE, MERGE …) körs som de är i Visma Business-databasen.',
                 '<b>Datakälla</b> överst till höger: en <b>fil</b> (CSV eller Excel, alla kolumner som text), eller en <b>databas på samma server (SQL)</b>. Fönstret öppnas med databas (SQL) som datakälla. Väljer du databas visas en listruta med tabellerna i den databasen och ett eget skriptfält för <b>utläsningen</b> (SELECT) nedanför, bredvid importskriptet. Med fil går importskriptet över hela bredden. När du väljer en tabell fylls utläsningen i med kolumnerna. Tom utläsning läser hela tabellen. Resultatet blir #Kilde, med kolumntyperna från databasen.'])]
    s += [boks('Bara filer', 'Använder Från system bara filer (till exempel <b>M3 (fil)</b>) är fil den enda datakällan: valet ”Databas på samma server (SQL)” och databaslistan visas inte, och fil är vald när fönstret öppnas. Importskriptet går då över hela bredden.')]
    s += [P('Fönstret lägger sig överst, kant i kant med huvudfönstret, och har lite mörkare bakgrund, så att det är lätt att skilja från huvudfönstret. Allt skrivs i en transaktion. <b>Testkörning</b> i fönstret rullar tillbaka till slut, precis som för stegen. Följ med i aktivitetsfönstret; <b>Stoppa</b> i huvudfönstret avbryter och rullar tillbaka. <b>Förhandsgranska</b> visar de första 200 raderna med fel markerade, utan att skriva något. Valen sparas till nästa gång. Exempel på importskript från en kundtabell:')]
    s += [kode('SELECT\n    k.Kundenr  AS CustNo,\n    k.Kundenr  AS ActNo,\n    k.Navn     AS Nm,\n    k.Postnr   AS PNo\nFROM #Kilde k')]
    s += [boks('Kom ihåg', 'Ta backup före skarp körning. Fri dataimport skriver direkt i tabellen, utanför stegen, nummerkartorna och avstämningen. I skriptet byts {VB} mot Visma Business-databasen och {KILDE} mot källdatabasen, och @CONO, @DIVI och @FROMYEAR fylls i från Anslutning och urval.', ORANSJE, RODLYS)]

    s += [PageBreak()] + H1('12  Arkivera en testad version på GitHub')
    s += [P('När en version av programmet är testad arkiveras den i GitHub-repot med knappen <b>Pusha till GitHub</b>. Då finns varje godkänd version med versionsnummer och beskrivning, och den kan hämtas fram igen senare.', 'lead')]
    s += [H2('Före första gången')]
    s += [avkrysning([
        '<b>Git for Windows</b> är installerat på migreringsservern (git-scm.com/download/win). Standardvalen i installationen är rätt. Saknas Git erbjuder programmet att öppna nedladdningssidan.',
        '<b>Repot finns på GitHub:</b> <font name="Mono" size="9">github.com/ExsitecWithFlisekompaniet/konverteringsfabrikken2</font>, skapat som Private och helt tomt, alltså utan README, .gitignore eller licens.',
        '<b>Du har åtkomst</b> till repot med en GitHub-användare.',
    ])]
    s += [H2('Så gör du')]
    s += [liste([
        'Testa versionen: kör enhetstesterna (<font name="Mono" size="9">tests\\kjor_tester.bat</font>), <b>Validera mappning</b> och testkörning mot ett testföretag.',
        'Klicka på knappen <b>Pushad till GitHub</b> direkt efter versionsnumret högst upp i fönstret (med rött ”Inte” framför när versionen inte är pushad).',
        'Skriv ditt namn i <b>Utfört av</b>. Fältet måste fyllas i. Namnet står i commit-meddelandet och versionsmärket på GitHub, till exempel ”v1.103 (Kari): …”, så att det syns vem som har gjort versionen även när flera använder samma GitHub-användare.',
        'Kontrollera att versionsnumret är detsamma som överst i fönstret, till exempel v1.0.',
        'Skriv kort vad som är ändrat och hur det är testat.',
        'Kryssa i <b>Den här versionen är testad</b>. Knappen i fönstret går inte att klicka på förrän det är gjort.',
        'Klicka på <b>Pusha till GitHub</b> i fönstret. Loggen visar varje steg, och till sist ett meddelande om att versionen är skickad.',
    ], True)]
    s += [bilde('pushdialog', 92 * mm), Spacer(1, 3 * mm)]
    s += [P('Versionsnumret i fönstret är programmets eget och kan inte ändras i fönstret. Det ökas med en decimal för varje ny version som läggs ut (1.0, 1.1, 1.2 …). Huvudversionen (1 → 2) ökas bara efter beslut. Efter 1.9 kommer 1.10, och efter 1.99 kommer 1.100. Efter push försvinner det röda ”Inte” på knappen. Ändras koden efteråt kommer ”Inte” tillbaka tills nästa version är pushad. Håll musen över knappen för att se statusen i ord.')]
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
        'Öppna repot <font name="Mono" size="9">github.com/ExsitecWithFlisekompaniet/konverteringsfabrikken2</font> och välj <b>Settings</b>.',
        'Välj <b>Collaborators and teams</b> (eller <b>Collaborators</b>) och <b>Add people</b>. Sök upp kollegans GitHub-användarnamn eller e-post.',
        'Välj roll: <b>Read</b> om kollegan bara ska använda programmet (kan klona men inte pusha), eller <b>Write</b> om kollegan ska vidareutveckla och pusha nya versioner.',
        'Kollegan får ett e-postmeddelande med inbjudan och måste godkänna den innan kloningen fungerar.',
    ], True)]
    s += [P('<b>Klona</b> (görs av kollegan på sin dator):')]
    s += [liste([
        'Installera Git for Windows (git-scm.com/download/win).',
        'Öppna kommandotolken och kör kommandot nedan. Första gången öppnas ett inloggningsfönster: logga in med <b>din egen</b> GitHub-användare.',
    ], True)]
    s += [kode('git clone https://github.com/ExsitecWithFlisekompaniet/konverteringsfabrikken2.git C:\\Exsitec\\Konverteringsfabrikken')]
    s += [liste([
        'Dubbelklicka på <font name="Mono" size="9">build.bat</font> i mappen för att skapa <font name="Mono" size="9">Konverteringsfabrikken.exe</font>. Exe-filen finns inte på GitHub.',
        'Dubbelklicka på <font name="Mono" size="9">lag_snarvei.bat</font> för att få en genväg på skrivbordet.',
        'Starta programmet och fyll i egna inställningar. Första gången används exempelinställningarna, eftersom innstillinger.json inte följer med.',
    ], True, start=3)]
    s += [P('Loggar, inställningar, nummerkartor och GitHub-inloggningen följer inte med. Första gången kollegan klickar på <b>Pusha till GitHub</b> frågar programmet efter kollegans namn och e-post, så att nya versioner får rätt författare.')]
    s += [boks('Hämta nya versioner', 'När en ny version är pushad hämtar kollegan den med <font name="Mono" size="9">git pull</font> i programmappen och kör <font name="Mono" size="9">build.bat</font> igen. Stäng programmet först, annars kan exe-filen inte ersättas.')]

    s += [PageBreak()] + H1('13  Felsökning')
    s += [P('Börja alltid med aktivitetsfönstret: det visar vad som hände, med klockslag. Fel per rad finns i felfilen för steget (kapitel 10). Hittar du inte meddelandet i tabellen nedan kopierar du raderna från aktivitetsfönstret och klistrar in dem till Claude, eller skickar dem till den som utvecklar programmet.')]
    s += tabell(['Meddelande eller symptom', 'Orsak', 'Åtgärd'], [
        ['Anslutningen misslyckas', 'Fel instans, databasnamn, SQL-inloggning eller lösenord, eller SQL-autentisering är inte påslagen', 'Testa samma inloggning i SQL Server Management Studio. SQL Server måste tillåta SQL Server-autentisering (mixed mode).'],
        ['Det sparade SQL-lösenordet kunde inte läsas', 'Lösenordet har sparats av en annan Windows-användare eller på en annan dator', 'Skriv in lösenordet och klicka på Spara inställningar i ramen där lösenordet finns'],
        ['Måltabellen finns inte', 'Fel tabellnamn i mappningen, eller fel databas', 'Kontrollera tabellnamnet och att anslutningen går till företagsdatabasen'],
        ['Kolumnen … finns inte i …', 'Mappningen använder ett kolumnnamn som inte finns i Visma Business', 'Rätta Maal i mapping-filen'],
        ['Källkolumnen … finns inte i …-frågan', 'Kilde är inte med i SELECT, eller kolumnen heter något annat i källsystemet', 'Rätta KildeSql eller Kilde'],
        ['N rader har värden som inte finns i kodmappning … och fick 999', 'Koden från källan saknas i CSV-filen. Fältet får 999.', 'Lägg till koderna i filen och kör steget igen (kapitel 10). 999 måste finnas i måltabellen om fältet är ett uppslag.'],
        ['Flera fält med # kan bara mappas till textfält i Visma Business','Flera fält med # är mappade till ett fält som inte är text', 'Mappa bara ett fält, eller välj ett textfält i Visma Business'],
        ['Värdet … finns inte i Cur.ISO i Visma Business', 'vboppslag hittade inte koden i tabellen i Visma Business', 'Lägg in koden i Visma Business, eller rätta värdet i källan'],
        ['… är inte ett heltal', 'Ett decimaltal ska till en heltalskolumn', 'Kontrollera mappningen. Använd int bara för värden utan decimaler.'],
        ['Text kortad till N tecken', 'Texten från källan är längre än kolumnen i Visma Business', 'Bara en varning. Kontrollera om det är acceptabelt.'],
        ['… har redan N rader', 'Huvudbok eller reskontra har redan importerats', 'Återställ säkerhetskopian och radera nummerkartorna före ny körning'],
        ['Säkerhetskopian kunde inte skrivas till …', 'Backupmappen finns inte på SQL-servern, eller SQL Server-tjänsten har inte skrivrätt', 'Välj en annan BackupMappe i innstillinger.json, eller lämna den tom för SQL Servers standardmapp'],
        ['Säkerhetskopian är tagen av en databas med andra datafiler', 'Säkerhetskopian kommer från en annan databas, och filerna måste flyttas vid återställning', 'Återställ med SQL Server Management Studio och välj nya filplatser'],
        ['Tidsgränsen överskreds', 'Mycket stora tabeller', 'Öka KommandoTimeoutSek i innstillinger.json'],
        ['Git for Windows är inte installerat', 'Pusha till GitHub hittar inte git.exe', 'Installera Git for Windows och starta om programmet'],
        ['GitHub har ändringar som inte finns här', 'Repot på GitHub skapades med README eller andra filer', 'Skapa repot på nytt utan filer, eller be en utvecklare hämta ned ändringarna'],
        ['Hittade inte repot på GitHub', 'Fel adress, repot är inte skapat, eller användaren har inte åtkomst', 'Kontrollera adressen och logga in med rätt GitHub-användare'],
        ['git clone: Repository not found', 'Kollegan har inte åtkomst, eller har inte godkänt inbjudan', 'Ge åtkomst under Settings på GitHub, och be kollegan godkänna inbjudan i e-postmeddelandet'],
        ['Versionen finns redan på GitHub', 'Versionen har pushats tidigare, och koden är ändrad efteråt', 'Öka versionsnumret (ny programversion), bygg programmet och pusha igen'],
        ['Filen … saknar kolumnerna …', 'Rubrikerna i filen heter inte som källkolumnerna i mappningen', 'Ge kolumnerna i filen samma namn som Kilde i mapping-filen'],
        ['Ingen fil är vald för ”…”', 'Steget ska hämta från fil, men ingen fil är vald', 'När Från system bara använder filer: klicka på Välj fil i stegraden. Annars: ta bort och sätt krysset Fil/SQL.'],
        ['Hittar inte filen …', 'Filen har flyttats eller raderats efter att den valdes', 'Kryssa i Fil/SQL och ta bort krysset igen för att välja filen på nytt'],
        ['Rad N i … har fler kolumner än rubrikraden', 'Raden har en avgränsare för mycket, ofta ett semikolon i en text utan citattecken', 'Rätta raden i filen, eller sätt texten inom citattecken. Steget har rullats tillbaka.'],
        ['Kunde inte läsa … Är den öppen i Excel?', 'Filen är låst av ett annat program', 'Spara och stäng filen i Excel och försök igen'],
        ['Ogiltigt datum', 'Datumet från källan är inte giltigt (i M3 ett yyyymmdd-tal)', 'Se raden i felfilen och rätta i källsystemet, eller filtrera bort raden i KildeSql'],
    ], [27, 35, 38], fet_forste=True)

    s += H1('14  Checklista före go-live')
    s += [avkrysning([
        'Testmigrering är genomförd i ett testföretag och godkänd av kunden.',
        'Validera mappning rapporterar inga fel.',
        'Det finns en säkerhetskopia av den tomma produktionsdatabasen, och det är känt hur den återställs med Återställ VB-databasen.',
        'Alla steg är körda skarpt utan fel, eller så är felfilerna genomgångna och godkända.',
        'Avstämningen visar OK på alla kontrollpunkter och är exporterad till CSV.',
        'Redovisningssaldon och lagersaldon är regenererade i Visma Business.',
        'Saldobalans per år och öppna poster stämmer mot källsystemet.',
        'Loggfil, felfiler och avstämning är arkiverade i projektet.',
        'Programversionen som användes är arkiverad på GitHub med Pusha till GitHub.',
        'Kunden har godkänt migreringen skriftligt.',
    ])]

    s += [PageBreak()] + H1('15  Råd och bästa praxis')
    s += [P('Råden nedan bygger på erfarenhet från migreringar. De gör arbetet säkrare och gör det lättare att dokumentera resultatet.', 'lead')]
    s += [H2('Före migreringen')]
    s += [liste([
        '<b>Planera för två testmigreringar.</b> Den första hittar fel i mappning och kodmappning. Den andra bekräftar att allt går felfritt med färska data, och visar hur lång tid produktionskörningen tar.',
        '<b>Städa i källsystemet före uttaget.</b> Kunder och artiklar som inte används, order som aldrig kommer att levereras och fel i koder är lättare att rätta i källsystemet än efteråt.',
        '<b>Fyll i kodmappningen noggrant.</b> Använd Förhandsgranska på alla steg tidigt. Kolumnen _Fel visar koder som saknas, innan något har körts.',
    ])]
    s += [H2('Under migreringen')]
    s += [liste([
        '<b>En person kör.</b> Låt bara en person i taget köra programmet mot databasen, och håll användarna borta från Visma Business medan importen pågår.',
        '<b>Säkerhetskopia före varje skarpt steg som är svårt att göra om.</b> Huvudbok och reskontra kan bara köras mot tomma tabeller. Med en säkerhetskopia kan du gå tillbaka och köra igen.',
        '<b>Läs aktivitetsfönstret.</b> Varningar om kortad text och koder som saknas visas där, även när steget i övrigt går bra.',
        '<b>Radera inte nummerkartorna</b> mitt i en migrering. Order och reskontra behöver dem för att hitta rätt kund- och leverantörsnummer. Radera dem bara i samband med en återställning till tom databas.',
    ])]
    s += [H2('Efter migreringen')]
    s += [liste([
        '<b>Regenerera saldona</b> innan kunden tittar på siffrorna (kapitel 9). Utan regenerering visar Visma Business fel saldon.',
        '<b>Stäm av och exportera.</b> Spara avstämningen som CSV, tillsammans med loggfilen och felfilerna, i projektmappen.',
        '<b>Få ett skriftligt godkännande</b> från kunden innan källsystemet stängs.',
        '<b>Arkivera programversionen</b> med Pusha till GitHub, så att det är känt vilken version och vilken mappning som användes.',
    ])]
    s += [boks('Säkerhet', 'Logg, felfiler och inställningar innehåller kunddata och servernamn. De ska ligga på migreringsservern eller i kundens projektmapp, och inte skickas med e-post eller laddas upp någon annanstans. Lösenordet sparas krypterat och visas aldrig.', ORANSJE, RODLYS)]

    s += [PageBreak()] + H1('16  Skapa tjänsteapp för Visma NXT')
    s += [P('Konverteringsfabrikken loggar in i Visma Business NXT som en <b>tjänsteapp</b>: en app utan användare, som loggar in med klient-ID och klienthemlighet (client credentials). Kapitlet visar hur du skapar appen och ger den åtkomst till kundens företag. Det görs på tre ställen: i Visma Developer Portal, i Business NXT och i Konverteringsfabrikken.', 'lead')]
    s += [boks('Räkna med väntetid', 'Visma måste godkänna både appen och integrationen mot Business NXT. Börja därför tidigt, gärna samtidigt som du stämmer av resten av migreringen med kunden.')]
    s += [H2('Det här behöver du')]
    s += tabell(['Vad', 'Varför'], [
        ['Visma.net-användare med åtkomst till Visma Developer Portal', 'För att registrera appen och skapa klienthemligheten'],
        ['Rollerna <b>Application access</b> och <b>System supervisor</b> i Visma.net Admin', 'För att lägga till appen som användare i Business NXT'],
        ['Företags-ID för företaget i Business NXT', 'Programmet använder det för att välja företag. Se steg 6.'],
        ['Nätverk från migreringsservern till <font name="Mono" size="9">connect.visma.com</font> och <font name="Mono" size="9">business.visma.net</font> (HTTPS, port 443)', 'Programmet hämtar token och kommunicerar med Business NXT över nätet'],
    ], [50, 50])

    s += [H2('Steg 1: Registrera appen i Visma Developer Portal')]
    s += [liste([
        'Logga in på <font name="Mono" size="9">https://oauth.developers.visma.com</font>.',
        'Välj <b>My Applications</b> i menyn och klicka på <b>Add applications</b>.',
        'Välj applikationstypen <b>Service</b>.',
        'Fyll i namn, ett unikt klient-ID (client identifier) och en beskrivning, till exempel ”Konverteringsfabrikken – migrering till Visma NXT”.',
        'Klicka på <b>Save as draft</b> och sedan <b>Send for approval</b>. Appen står som <b>Pending approval</b> tills Visma har godkänt den.',
    ], True)]
    s += [boks('Klient-ID: högst 24 tecken', 'Klient-ID:t blir appens användarnamn i Business NXT, och användarnamn får ha högst 24 tecken. Använd bara bokstäver, siffror och understreck, till exempel <font name="Mono" size="9">kf_kundnamn</font>. I Konverteringsfabrikken fylls klient-ID:t i fältet <b>ISV-användare</b>.', ORANSJE, RODLYS)]

    s += [H2('Steg 2: Skapa klienthemligheten')]
    s += [liste([
        'Öppna appen under <b>My Applications</b> och välj fliken <b>Credentials</b>.',
        'Skapa en ny hemlighet (client secret).',
        'Kopiera hemligheten direkt. <b>Den visas bara en gång.</b>',
        'Förvara den säkert, till exempel i ett lösenordsvalv. Skicka den inte med e-post.',
    ], True)]
    s += [boks('Tappat bort hemligheten?', 'Skapa en ny under Credentials, ta bort den gamla och skriv in den nya i Konverteringsfabrikken (steg 7).')]

    s += [H2('Steg 3: Lägg till integrationen mot Business NXT')]
    s += [P('När appen är godkänd:')]
    s += [liste([
        'Öppna appen under <b>My Applications</b>, gå till <b>Integrations</b> och klicka på <b>New integration</b>.',
        'Sök fram och välj <b>Business NXT GraphQL Service API</b> och klicka på <b>Continue</b>.',
        'Välj scope <font name="Mono" size="9">business-graphql-service-api:access-group-based</font> (läsa och skriva) och klicka på <b>Continue</b>. Välj inte varianten som slutar på <font name="Mono" size="9">-readonly</font>: programmet ska skriva data och begär scopet utan readonly.',
        'Granska valen och klicka på <b>Confirm Integration</b>.',
        'Vänta tills Visma har godkänt integrationen. Först då är den aktiv.',
    ], True)]

    s += [H2('Steg 4: Lägg till appen som användare i Business NXT')]
    s += [P('Detta görs i kundens Business NXT, av en användare med rollerna Application access och System supervisor. Användaren är inte en Visma.net-användare och kostar ingen licens. Den kopplar bara klient-ID:t till en användare i Business NXT.')]
    s += [liste([
        'Skapa en ny layout och lägg till tabellen <b>User</b>.',
        'Visa kolumnen <b>Connect Application</b>. Den är dold som standard.',
        'Lägg till en ny användare med <b>exakt samma namn som klient-ID:t</b>.',
        'Kryssa i <b>Connect application</b> och spara.',
    ], True)]

    s += [H2('Steg 5: Ge appen åtkomst till företaget')]
    s += [liste([
        'Använd samma layout eller en ny och lägg till tabellen <b>Connect Application Access</b>.',
        'Lägg till en rad med användaren från steg 4 och välj företaget som appen ska ha åtkomst till.',
        'Välj behörighetsgruppen (access group) som bestämmer vad appen får läsa och skriva i företaget.',
        'Spara. Ska appen använda flera företag lägger du till en rad per företag.',
    ], True)]
    s += [boks('Behörighetsgrupp', 'Importen ska skriva kontoplan, kunder, leverantörer, artiklar, order och verifikationer. Behörighetsgruppen måste därför ge skrivrätt till dessa tabeller. I ett testföretag är det enklast att använda en grupp med full åtkomst.')]

    s += [H2('Steg 6: Hitta företags-ID')]
    s += [P('Företags-ID är företagets Visma.net-ID (Visma.net company ID), ett tal som till exempel 9112233. Det är <b>inte</b> företagsnumret i Business NXT (1, 2, 3 …). Fråga den som administrerar kundens Visma.net om du är osäker.')]
    s += [P('När appen är klar kan du också hämta listan över företagen som appen har åtkomst till, med frågan nedan (till exempel i Postman). Kundnumret är <b>Visma.net Customer ID</b>, som finns i Visma.net Admin (<font name="Mono" size="9">https://adm.visma.net</font>) på fliken <b>Configuration</b>.')]
    s += [kode('{\n  availableCompanies(customerNo: 12345678) {\n    items { name vismaNetCompanyId }\n  }\n}')]

    s += [H2('Steg 7: Fyll i och testa i Konverteringsfabrikken')]
    s += [liste([
        'Öppna fliken <b>Anslutning och urval</b> och välj <b>Visma NXT</b> under Till system.',
        'Fyll i <b>Företags-ID</b>, <b>ISV-användare</b> (klient-ID:t från steg 1) och <b>Klienthemlighet</b>.',
        'Klicka på <b>Testa anslutning</b> längst ner i ramen Till system. OK visar antalet konton i kontoplanen.',
        'Klicka på <b>Spara inställningar</b> i samma ram.',
    ], True)]

    s += [H2('När testet misslyckas')]
    s += tabell(['Meddelande eller symptom', 'Möjlig orsak', 'Åtgärd'], [
        ['Token avvisas: <font name="Mono" size="9">invalid_client</font> eller 401', 'Fel ISV-användare (klient-ID) eller hemlighet, eller hemligheten är borttagen', 'Kontrollera klient-ID:t. Skapa en ny hemlighet (steg 2).'],
        ['Token avvisas: <font name="Mono" size="9">invalid_scope</font> eller <font name="Mono" size="9">unauthorized_client</font>', 'Integrationen saknas eller är inte godkänd ännu', 'Kontrollera Integrations i Developer Portal (steg 3).'],
        ['Token hämtas, men Business NXT svarar med fel om åtkomst eller företag', 'Användaren saknas, Connect application är inte ikryssat, namnet är stavat annorlunda än klient-ID:t, eller företaget saknas i Connect Application Access', 'Gå igenom steg 4 och 5.'],
        ['Företaget finns inte', 'Företagsnumret har använts i stället för Visma.net-ID:t', 'Använd Visma.net company ID (steg 6).'],
        ['Tidsgräns eller ingen kontakt', 'Migreringsservern når inte Visma över nätet', 'Be kundens IT öppna för HTTPS till connect.visma.com och business.visma.net.'],
    ], [30, 38, 32])
    s += [boks('Källa', 'Stegen bygger på Vismas dokumentation för Business NXT API (docs.vismasoftware.no/businessnxtapi, avsnittet Authentication → Service), november 2026. Menynamnen i Developer Portal och Business NXT är på engelska och kan ändras av Visma.')]

    return s
