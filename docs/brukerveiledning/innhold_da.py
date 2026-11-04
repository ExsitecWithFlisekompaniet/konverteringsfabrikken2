"""Brugervejledningen på dansk. Oversat fra innhold_no.py. Ændres teksten i innhold_no.py, skal denne fil ændres tilsvarende."""
from veiledning_felles import *

# Tekstene på forsiden, i toppen og i bunnen av hver side
RAMME = {
    'omslag': 'B R U G E R V E J L E D N I N G',
    'undertittel': 'Migrering af firmaklient fra M3 til Visma Business',
    'versjon': 'VERSION', 'dato': 'DATO', 'av': 'UDARBEJDET AF',
    'topp': 'Brugervejledning',
    'bunn': 'Konverteringsfabrikken – brugervejledning v%s',
    'side': 'Side %d',
    'tittel': 'Konverteringsfabrikken – brugervejledning',
    'emne': 'Migrering fra M3 til Visma Business',
}


def innhold():
    s = []
    s += [P('Indhold', 'h1'), Linje(), Spacer(1, 4 * mm)]
    kap = ['Om Konverteringsfabrikken', 'Før du starter', 'Installere og starte', 'Vinduet', 'Indstillinger',
           'Arbejdsgang trin for trin', 'Prøvekørsel og skarp kørsel', 'Afstemning', 'Efter importen i Visma Business',
           'Log og fejlfiler', 'Tilpasse mapping', 'Arkivere en testet version på GitHub', 'Fejlsøgning', 'Tjekliste før go-live',
           'Råd og bedste praksis']
    s += [P('<font name="Poppins-Medium" color="#5112AD">%d</font>&nbsp;&nbsp;&nbsp;%s' % (i + 1, k), 'lead') for i, k in enumerate(kap)]
    s += [Spacer(1, 6 * mm), boks('Vigtigt', 'Tag altid backup af Visma Business-databasen før skarp kørsel, og kør hele forløbet i et testfirma før produktion. Programmet skriver direkte i databasen.', ORANSJE, RODLYS)]

    s += [PageBreak()] + H1('1  Om Konverteringsfabrikken')
    s += [P('Konverteringsfabrikken flytter én firmaklient fra M3 til en tom Visma Business-database. Programmet læser direkte fra M3-databasen på SQL Server og skriver direkte i Visma Business-tabellerne. Hver del af migreringen har sin egen knap, så du kan køre, kontrollere og gentage del for del.', 'lead')]
    s += [H2('Hvad der flyttes')]
    s += tabell(['Knap', 'Fra M3', 'Til Visma Business', 'Bemærkning'], [
        ['Importér kontoplan', 'FCHACC', 'Ac (Finanskonto)', 'Kontoart og resultatkonto udledes af kontonummeret'],
        ['Importér kunder', 'OCUSMA', 'Actor (kundenr.)', 'Alle kunder, uanset status'],
        ['Importér leverandører', 'CIDMAS, CIDVEN, CIDADR', 'Actor (lev.nr.)', 'Adressetype 1'],
        ['Importér lagre', 'MITWHL', 'Stc (Lager)', 'Lagerkoder får lagernummer 1, 2, 3 …'],
        ['Importér varer', 'MITMAS', 'Prod', 'Uden priser'],
        ['Importér lagerbeholdning', 'MITBAL', 'StcBal', 'Fysisk beholdning pr. lager'],
        ['Importér kundeordrer (hoved)', 'OOHEAD', 'Ord (TrTp 1 Salg)', 'Åbne ordrer'],
        ['Importér kundeordrelinjer', 'OOLINE', 'OrdLn', 'Restantal i »Antal«'],
        ['Importér indkøbsordrer (hoved)', 'MPHEAD', 'Ord (TrTp 6 Indkøb)', 'Åbne indkøb, egen nummerserie'],
        ['Importér indkøbslinjer', 'MPLINE', 'OrdLn', 'Restantal i »Antal«'],
        ['Importér finansposteringer', 'FGLEDG', 'AcTr', 'Fuld historik fra valgt år'],
        ['Importér debitorposter', 'FSLEDG', 'CustTr', 'Med restbeløb og status'],
        ['Importér kreditorposter', 'FPLEDG', 'SupTr', 'Med restbeløb og status'],
    ], [30, 20, 22, 30])
    s += [H2('Sådan virker programmet')]
    s += [P('Det er nyttigt at kende de fire byggesten, før du starter. Så er det lettere at forstå, hvad der sker, og hvor du skal rette, når noget ikke stemmer.')]
    s += tabell(['Byggesten', 'Hvad det er', 'Hvor det ligger'], [
        ['Trin', 'Én del af migreringen, for eksempel kunder. Hvert trin har sin egen knap og køres for sig, så du kan kontrollere og gentage del for del.', 'mapping\\*.json, én fil pr. trin'],
        ['Mapping', 'Hvilket felt i Visma Business der får værdien fra hvilket felt i M3, og hvordan værdien behandles undervejs (transformation).', 'I trin-filen og i vinduet Se/ret mapping'],
        ['Kodemapping', 'Oversættelse af koder, der er forskellige i de to systemer, for eksempel landekode NO i M3 til landenummer 578 i Visma Business.', 'kodemapping\\*.csv'],
        ['Nummertabel', 'Oversættelse af M3-nøgler med bogstaver til heltal i Visma Business, for eksempel kunde K1001 til 900001. Dannes under skarp kørsel og bruges af senere trin.', 'kodemapping\\nummerkart_*.csv'],
    ], [18, 56, 26])
    s += [P('Hvert trin læser rækkerne fra M3 (eller fra en fil), behandler hver værdi efter mappingen og skriver alle rækkerne til Visma Business i én operation. Går noget galt undervejs, rulles hele trinnet tilbage, så databasen aldrig efterlades halvfærdig.')]
    s += [boks('Råd', 'Læs kapitel 6 (arbejdsgangen) før første kørsel, og hold dig til rækkefølgen der. De fleste problemer i en migrering skyldes, at trin køres i forkert rækkefølge, eller at kodemappingen ikke er udfyldt.')]
    s += [H2('Hvad der ikke flyttes')]
    s += [liste(['Priser og kostpriser. Salgspriser ligger i Visma Business-tabellen PrDcMat og kostpris i StcBal.',
                 'Rabatter og tekstlinjer på ordrer.',
                 'Nøjagtig udligning af debitorer og kreditorer. Linjer med samme kunde eller leverandør og fakturanummer regnes som én post.',
                 'Brugere, rettigheder, formularer, dokumenter og integrationer.'])]
    s += [P('Det, der ikke flyttes, skal sættes op manuelt i Visma Business eller flyttes på anden måde. Aftal med kunden på forhånd, hvem der gør det, og hvornår.')]

    s += H1('2  Før du starter')
    s += [P('Dette skal være på plads før første kørsel:')]
    s += [avkrysning([
        '<b>Server:</b> Windows med .NET Framework 4.8 (standard på Windows Server 2016 og nyere).',
        '<b>Databaseadgang:</b> Læseadgang til M3-databasen og skriveadgang til Visma Business-firmadatabasen. Til backup kræves rettigheden til at tage backup.',
        '<b>Tom firmadatabase:</b> Firmaet er oprettet i Visma Business, og databasen har ingen transaktioner.',
        '<b>Grundopsætning i Visma Business:</b> Valuta, lande, enheder, momskoder, betalingsbetingelser og regnskabsperioder er sat op.',
        '<b>Kontonr-serie (AcInt):</b> Intervallerne for kunder og leverandører er sat, og nummerserierne i indstillingerne ligger inden for dem.',
        '<b>Kodemapping:</b> Filerne i mappen <i>kodemapping</i> er udfyldt, så M3-koder oversættes til numrene i Visma Business.',
        '<b>Backup:</b> Der findes en backup af den tomme Visma Business-database.',
        '<b>Afklaringer:</b> Det er afklaret med kunden, hvilken division og fra hvilket år finans skal hentes.',
    ])]
    s += [H2('Spørgsmål, der skal afklares med kunden')]
    s += [P('Afklar disse spørgsmål, før du starter. Svarene bestemmer indstillingerne og hvilke trin der skal med, og de er lettere at få på plads tidligt end midt i en migrering.')]
    s += tabell(['Spørgsmål', 'Hvorfor det har betydning'], [
        ['Hvilket firma (CONO) og hvilken division (DIVI) skal flyttes?', 'Kun data for det valgte firma og den valgte division hentes. Et forkert valg giver forkerte eller ingen data.'],
        ['Hvor mange års finanshistorik er der brug for?', 'Flere år giver længere kørselstid og en større database. Revisor har ofte et krav til, hvor meget der skal være tilgængeligt.'],
        ['Hvad er overgangsdatoen, og hvornår stopper registreringen i M3?', 'Det, der registreres i M3 efter sidste udtræk, kommer ikke med. Aftal en dato, hvor M3 fryses.'],
        ['Skal åbne ordrer og indkøb flyttes?', 'Skal de ikke flyttes, slår du trinnene fra med Aktiv/Deaktiveret.'],
        ['Hvilke koder bruges i M3 (lande, valuta, enheder, betalingsbetingelser, momskoder)?', 'Alle koder, der bruges, skal findes i kodemappingen. Ellers fejler rækkerne.'],
        ['Hvem godkender resultatet hos kunden?', 'Afstemningen og kontrollen i Visma Business bør laves sammen med en, der kender tallene.'],
    ], [42, 58])
    s += [boks('Tidsforbrug', 'Stamdata og ordrer tager normalt minutter. Finans kan tage lang tid, hvis der er mange år og millioner af posteringer. Lav en prøvekørsel af finans i testfirmaet, og brug den tid, den tager, til at planlægge produktionskørslen.')]

    s += [PageBreak()] + H1('3  Installere og starte')
    s += [liste(['Pak zip-filen ud til en mappe på migreringsserveren, for eksempel <font name="Mono" size="9">C:\\Exsitec\\Konverteringsfabrikken</font>.',
                 'Start <b>Konverteringsfabrikken.exe</b>.',
                 'Starter programmet ikke, bygger du det selv: dobbeltklik på <b>build.bat</b>. Den bruger den compiler, der følger med Windows, og kræver hverken Visual Studio eller internet.'], True)]
    s += [H2('Første gang du starter')]
    s += [liste([
        'Programmet åbner på fanen <b>Forbindelse og udvalg</b>, fordi forbindelsen ikke er udfyldt endnu.',
        'Udfyld felterne (kapitel 5). Hold musen over et felt for at se en forklaring.',
        'Tryk på <b>Test forbindelser</b>. Aktivitetsvinduet skal vise OK for både M3 og Visma Business.',
        'Tryk på <b>Gem indstillinger</b>. Næste gang åbner programmet direkte på fanen Import.',
        'Dobbeltklik på <font name="Mono" size="9">lag_snarvei.bat</font>, hvis du vil have en genvej på skrivebordet.',
    ], True)]
    s += [H2('Mapperne')]
    s += tabell(['Mappe eller fil', 'Indhold'], [
        ['konfig\\innstillinger.json', 'SQL-instans, databaser, SQL-login og krypteret adgangskode, firma, division, fra-år, batchstørrelse, timeout og nummerserier'],
        ['mapping\\', 'Én fil pr. trin (knap) og avstemming.json med kontrollerne'],
        ['kodemapping\\', 'Oversættelse af koder (M3;Visma Business) og de nummertabeller, der dannes under kørsel'],
        ['logg\\', 'Log for hver session og CSV-filer med rækker, der fejlede'],
        ['src\\', 'Kildekode'],
        ['Brukerveiledning.pdf, Brukerveiledning_sv.pdf, _da.pdf, _en.pdf', 'Dette dokument på norsk, svensk, dansk og engelsk. Knappen Brugervejledning (PDF) i programmet åbner det på det valgte sprog.'],
    ], [32, 68])

    s += [PageBreak()] + H1('4  Vinduet')
    s += [P('Programmet har samme udseende som Visma Business NXT: lys blågrå baggrund, hvide paneler, hvide knapper med grå kant, der bliver ferskenfarvede, når du peger på dem, mørke hovedknapper og skrifttypen Inter. Skrifttypen ligger i mappen fonter og bruges, uden at den skal installeres. Knapper, der ikke kan bruges, og deaktiverede trin er lysegrå.')]
    s += [P('Vinduet har to faner (17). På fanen <b>Forbindelse og udvalg</b> udfylder du forbindelsen og bruger værktøjsknapperne (2 og 3), med et eget aktivitetsvindue nedenunder. Fanen <b>Import</b> har trinnene, prøvekørslen og aktivitetsvinduet. Programmet åbner på Import, når SQL-instans og VB-database er udfyldt, ellers på Forbindelse og udvalg. Vinduet åbner med samme størrelse og placering, som da du sidst lukkede programmet.')]
    s += [boks('Værktøjstip', 'Hold musen over en knap, et afkrydsningsfelt eller et felt, så vises en forklaring på, hvad den gør. Det gælder alle knapper og felter i programmet, også dem, der er grå, fordi de ikke kan bruges lige nu, og knapperne i dialogvinduerne. Over en trinknap ser du også beskrivelse, måltabel og hvor data hentes fra.')]
    s += [bilde('tilkobling_merket'), Spacer(1, 3 * mm)]
    s += [bilde('vindu_merket'), Spacer(1, 4 * mm)]
    s += tabell(['Nr.', 'Del', 'Funktion'], [
        ['1', 'Version og GitHub-status', 'Programmets versionsnummer, og om netop denne version er pushet til GitHub: »pushet til GitHub«, »ikke pushet til GitHub« eller »ændret efter push«.'],
        ['2', 'Forbindelse og udvalg', 'SQL-instans, SQL-login og adgangskode (fælles for M3 og Visma Business), M3-database og -skema, VB-database, firma (CONO), division (DIVI) og første år for finans.'],
        ['3', 'Værktøjsknapper', 'Test forbindelser og Gem indstillinger.'],
        ['4', 'Prøvekørsel', 'Når der er sat kryds, rulles alt tilbage efter kørslen. Uden kryds gemmes data, og teksten bliver rød.'],
        ['5', 'Databasetriggere', 'Om triggerne i Visma Business-databasen skal køres under import. Standard er fra.'],
        ['6', 'Brugervejledning (PDF)', 'Åbner dette dokument på det valgte sprog.'],
        ['7', 'Push til GitHub', 'Arkiverer en testet version af programmet i GitHub-repoet. Se kapitel 12.'],
        ['8', 'Dagens citat', 'Et nyt citat fra en kendt person, hver gang programmet startes. Citaterne ligger i konfig\\sitater.txt, og du kan tilføje dine egne.'],
        ['9', 'Trinknapper', 'Efter overskriften Importtrin står status: Klar, eller trinnet der køres, og hvor mange rækker der er læst. Én knap pr. del, grupperet og i rækkefølge. Grupperne har skiftevis hvid og lysegrå baggrund. Afkrydsningsfeltet Aktiv/Deaktiveret helt til venstre slår trinnet til og fra: kun trin med kryds køres med Kør alle aktive trin. Hold musen over en knap for at se beskrivelse, måltabel og kilde.'],
        ['10', 'Vis eksempel', 'Viser de første 200 rækker, som de bliver i Visma Business. Intet skrives.'],
        ['11', 'Status', 'Resultatet af seneste kørsel: antal skrevet og fejl. Blå betyder prøvekørsel, grøn betyder gemt, orange betyder fejl, og rød betyder, at trinnet mislykkedes. Har trinnet fejl, er teksten understreget: klik på den for at se fejlene grupperet efter årsag (kapitel 10).'],
        ['12', 'Kør alle, Afstem, Stop, Fri dataimport og Vis fejlfil', 'Kører alle aktive trin i rækkefølge, sammenligner M3 med Visma Business, stopper en igangværende kørsel, importerer til en valgfri tabel med eget SQL-script (kapitel 11) eller åbner en fejlfil fra mappen logg (kapitel 10).'],
        ['13', 'Aktivitetsvinduet', 'Alt, hvad der sker, med klokkeslæt. Det samme skrives til en fil i mappen logg. Kopiér fejl og mangler herfra, og indsæt dem til Claude, når noget skal rettes.'],
        ['14', 'Sprog', 'Vælger sprog for hele programmet: norsk, svensk, dansk eller engelsk. Se nedenfor.'],
        ['15', 'Fil/SQL', 'Med kryds henter trinnet data fra M3 med SQL. Uden kryds hentes data fra en CSV- eller Excel-fil. Se kapitel 6.'],
        ['16', 'Se/ret mapping', 'Åbner mappingen for trinnet: hvilke felter i Visma Business der hentes fra hvilke felter i M3 eller importfilen. Alt kan rettes og gemmes. Se kapitel 11.'],
        ['17', 'Faner', 'Skifter mellem Forbindelse og udvalg (2 og 3) og Import (resten). Hver fane husker det, du har gjort der. Aktivitetsvinduet findes på begge faner og viser det samme.'],
        ['18', 'Backup og gendannelse', 'Tag backup af VB-databasen og Gendan VB-databasen. Se kapitel 7.'],
        ['19', 'Valider mapping og Indlæs mapping igen', 'Kontrollerer mappingfilerne mod databaserne eller indlæser dem igen efter en ændring. Se kapitel 11.'],
    ], [6, 22, 72])
    s += [H2('Vælge sprog')]
    s += [P('Øverst til højre i vinduet vælger du sprog: <b>Norsk</b>, <b>Svenska</b>, <b>Dansk</b> eller <b>English</b>. Hele programmet skifter sprog med det samme: knapper, felter, værktøjstip, dialoger, meddelelser, aktivitetsvinduet og fejlmeddelelser. Navnene på trinnene og afstemningskontrollerne skiftes også.')]
    s += [liste([
        'Det, du har udfyldt, valget af prøvekørsel og status for trinnene bevares, når du skifter.',
        'Linjer, der allerede står i aktivitetsvinduet, bliver stående på det sprog, de blev skrevet på. Nye linjer kommer på det nye sprog.',
        'Sproget gemmes i <font name="Mono" size="9">konfig\\innstillinger.json</font>, og programmet starter med det sprog, der sidst var valgt.',
        'Knappen <b>Brugervejledning (PDF)</b> åbner brugervejledningen på det valgte sprog.',
    ])]

    s += H1('5  Indstillinger')
    s += [P('Udfyld felterne øverst i vinduet, og tryk på <b>Gem indstillinger</b>. Indstillingerne gemmes i <font name="Mono" size="9">konfig\\innstillinger.json</font>.')]
    s += tabell(['Felt', 'Forklaring', 'Eksempel'], [
        ['SQL-instans', 'Den SQL Server-instans, hvor både M3- og Visma Business-databasen ligger', 'localhost eller SERVER\\INSTANS'],
        ['SQL-login', 'SQL Server-login, der bruges mod begge databaser', 'sa'],
        ['Adgangskode', 'Adgangskoden til SQL-login. Vises skjult og gemmes krypteret for den indloggede Windows-bruger.', '–'],
        ['M3-database', 'Databasen med M3-tabellerne', 'M3BE'],
        ['VB-database', 'Den tomme firmadatabase i Visma Business', 'F0001'],
        ['M3-skema', 'Det skema, M3-tabellerne ligger i', 'MVXJDTA'],
        ['Firma (CONO)', 'M3-firmanummer', '100'],
        ['Division (DIVI)', 'M3-division for regnskab og ordrer', 'AAA'],
        ['Finans fra år', 'Første år, der hentes for finans, debitorer og kreditorer', '2015'],
    ], [24, 40, 36])
    s += [boks('Adgangskode', 'Adgangskoden gemmes krypteret med Windows (DPAPI) og kan kun læses af samme Windows-bruger på samme maskine. Logger du på som en anden bruger, skal adgangskoden indtastes igen.')]
    s += [H2('Sådan finder du værdierne')]
    s += [P('Ved du ikke, hvad du skal udfylde, kan du selv finde det i SQL Server Management Studio eller spørge kundens IT.')]
    s += [liste([
        '<b>SQL-instans:</b> Det navn, du logger ind med i Management Studio. Er SQL Server installeret på samme maskine, er det ofte nok med <font name="Mono" size="9">localhost</font>.',
        '<b>Databaserne:</b> Ligger under Databases i Management Studio. Firmadatabasen i Visma Business hedder normalt F og firmanummeret, for eksempel F0001.',
        '<b>Firma og division:</b> Kør forespørgslen nedenfor mod M3-databasen. Den viser, hvilke firmaer og divisioner der har kunder.',
    ])]
    s += [kode('SELECT OKCONO, OKDIVI, COUNT(*) AS Antall FROM MVXJDTA.OCUSMA GROUP BY OKCONO, OKDIVI')]
    s += [boks('Råd om login', 'Programmet bruger samme SQL-login mod begge databaser. Login sa virker altid, men et separat login til migreringen er mere overskueligt: det skal have læseadgang til M3, skriveadgang til Visma Business og sysadmin, hvis du vil tage backup og gendanne fra programmet. Gem først indstillingerne, når Test forbindelser viser OK.')]
    s += [H2('Indstillinger, der kun findes i filen')]
    s += tabell(['Indstilling', 'Forklaring'], [
        ['Batchstorrelse', 'Antal rækker, der skrives ad gangen. Standard 5000.'],
        ['KommandoTimeoutSek', 'Hvor længe en forespørgsel må køre, før den afbrydes. Standard 3600 sekunder. Øg den ved meget store finansposteringer.'],
        ['BackupMappe', 'Mappen på SQL-serveren, hvor backup gemmes. Den oprettes automatisk, hvis den mangler. Lad den stå tom for at bruge SQL Servers standard backupmappe.'],
        ['Nummerserier', 'Startnummer for nye kunde-, leverandør-, lager- og ordrenumre. Se kapitel 11.'],
        ['StegKilder', 'Om hvert trin henter fra M3 eller fra fil, og hvilken fil. Sættes med afkrydsningsfeltet Fil/SQL i vinduet. Se kapitel 6.'],
        ['Sprak', 'Det sprog, programmet bruger: no, sv, da eller en. Sættes med sprogvalget øverst til højre i vinduet.'],
    ], [28, 72])

    s += [PageBreak()] + H1('6  Arbejdsgang trin for trin')
    s += [P('Følg denne rækkefølge. Gennemfør hele forløbet i et testfirma først, og gentag det i produktion, når testen er godkendt.', 'lead')]
    s += [liste([
        '<b>Tag backup af VB-databasen.</b> Giver et punkt at vende tilbage til.',
        '<b>Test forbindelser.</b> Loggen skal vise OK for både M3 og Visma Business og antal kunder i firmaet.',
        '<b>Valider mapping.</b> Programmet kontrollerer, at alle tabeller og kolonner findes i begge databaser, og at kodemapping-filerne er på plads. Ret alt, der meldes som FEJL, og tryk på <b>Indlæs mapping igen</b>.',
        '<b>Vis eksempel</b> for hvert trin. Gennemgå kolonnen _Fejl, og kontrollér, at værdierne ser rigtige ud.',
        '<b>Prøvekør</b> hvert trin med kryds ved Prøvekørsel. Du får antal rækker og fejl, uden at noget gemmes.',
        '<b>Kør skarpt i rækkefølge.</b> Fjern krydset ved Prøvekørsel, og kør trinnene oppefra og ned, eller brug <b>Kør alle aktive trin</b>. Bekræft, når programmet spørger.',
        '<b>Afstem M3 mod Visma Business.</b> Alle kontrolpunkter skal vise OK. Se kapitel 8.',
        '<b>Regenerér saldi i Visma Business.</b> Se kapitel 9.',
        '<b>Kontrollér i Visma Business.</b> Kontrollér saldobalance pr. år, åbne poster, ordrer og lager, og få kunden til at godkende.',
    ], True)]
    s += [H2('Hvad du skal se efter i hvert trin')]
    s += tabell(['Trin', 'Godt resultat', 'Hvis ikke'], [
        ['Test forbindelser', 'OK for M3 med antal kunder i firmaet og OK for Visma Business', 'Kontrollér instans, database, login og adgangskode. Er antallet af kunder 0, er firma (CONO) forkert.'],
        ['Valider mapping', 'Ingen linjer med FEJL. Advarsler (ADVAR) bør læses, men stopper ikke.', 'Ret mapping-filen eller kodemappingen, tryk på Indlæs mapping igen, og validér igen.'],
        ['Vis eksempel', 'Værdierne ser rigtige ud, og kolonnen _Fejl er tom', 'Læs fejlen i _Fejl. Den fortæller, hvilket felt og hvilken værdi der er problemet.'],
        ['Prøvekørsel', 'Status viser antal skrevet og 0 fejl, i blåt', 'Klik på status, og se fejlene grupperet efter årsag (kapitel 10). Ret, og prøvekør igen.'],
        ['Skarp kørsel', 'Samme antal som prøvekørslen, nu i grønt', 'Ved fejl er resten af trinnet gemt. Ret årsagen, og kør trinnet igen; rækker, der findes, springes over.'],
        ['Afstemning', 'OK på alle kontrolpunkter', 'Se kapitel 8 om almindelige årsager til afvigelser.'],
    ], [18, 38, 44])
    s += [boks('Råd', 'Tag ét trin ad gangen første gang: vis eksempel, prøvekør, og se på resultatet, før du går videre. Når alle trin kører fejlfrit i prøvekørsel, kan du bruge Kør alle aktive trin. Kopiér gerne fejlmeddelelser fra aktivitetsvinduet til Claude, hvis du sidder fast.')]
    s += [H2('Anbefalet forløb fra test til produktion')]
    s += tabell(['Hvornår', 'Hvad', 'Hvor'], [
        ['1–3 uger før', 'Fuld testmigrering: alle trin, afstemning og kontrol sammen med kunden. Ret mapping og kodemapping, indtil alt kører fejlfrit.', 'Testfirma'],
        ['Nogle dage før', 'Ny testmigrering med friske data for at fange nye koder og nye kunder. Notér, hvor lang tid hver del tager.', 'Testfirma'],
        ['Overgangsdagen', 'M3 fryses. Backup af den tomme produktionsdatabase, skarp kørsel af alle trin, afstemning og regenerering af saldi.', 'Produktion'],
        ['Bagefter', 'Kunden kontrollerer og godkender. Log, fejlfiler og afstemning arkiveres.', 'Produktion'],
    ], [18, 64, 18])
    s += [H2('Vælge hvilke trin der køres')]
    s += [P('Foran hver trinknap er der et afkrydsningsfelt, <b>Aktiv/Deaktiveret</b>. Fjern krydset for trin, der ikke skal med for denne kunde, for eksempel indkøbsordrer. Trinnet bliver gråt og springes over i <b>Kør alle aktive trin</b>. Valget gemmes i mapping-filen for trinnet og huskes til næste gang.')]
    s += [H2('Hente data fra fil i stedet for M3')]
    s += [P('Afkrydsningsfeltet <b>Fil/SQL</b> foran hver trinknap vælger, hvor trinnet henter data fra. Med kryds (standard) læses M3 med SQL. Uden kryds læses en CSV- eller Excel-fil, for eksempel et udtræk, som kunden har lavet, eller en fil, der er rettet i hånden.')]
    s += [liste([
        'Fjern krydset ved <b>Fil/SQL</b>. Et filvindue åbnes.',
        'Vælg filen (.csv, .txt, .xlsx eller .xlsb). Den forrige fil for trinnet er valgt på forhånd.',
        'Statusfeltet til højre viser filnavnet. Valget og filen gemmes i <font name="Mono" size="9">konfig\\innstillinger.json</font> og huskes til næste gang.',
        'Sæt kryds igen for at gå tilbage til M3. Filen huskes, så den foreslås, hvis du fjerner krydset igen. Sådan skifter du også til en anden fil.',
    ], True)]
    s += tabell(['Krav til filen', 'Forklaring'], [
        ['Overskrifter', 'Første række er overskrifter, og de skal hedde som M3-kolonnerne i mapping-filen for trinnet (for eksempel OKCUNO, OKCUNM). Store og små bogstaver er ligegyldige. Ekstra kolonner ignoreres.'],
        ['CSV', 'Semikolon, komma eller tabulator, genkendes automatisk. Tekst med skilletegn eller linjeskift sættes i anførselstegn. UTF-8 eller ANSI (Windows-1252), som Excel gemmer.'],
        ['Excel', '.xlsx, .xlsm og .xlsb (binær Excel-projektmappe, almindelig ved store eksporter). Første ark læses. Formler giver den værdi, der sidst blev beregnet i Excel. Programmet ser på indholdet i filen, ikke kun filtypenavnet. Det gamle .xls-format og adgangskodebeskyttede filer understøttes ikke: gem dem som .xlsx, .xlsb eller CSV uden adgangskode.'],
        ['Værdier', 'Læses som tekst og går gennem de samme transformationer og kodemappinger som data fra M3. Datoer skal være tal på formen yyyymmdd, som i M3.'],
        ['Store filer', 'Filen læses række for række, så også meget store udtræk, for eksempel alle finansposteringer, kan importeres. Excel har en grænse på godt 1 million rækker pr. ark; brug CSV til større udtræk.'],
        ['Afstemning', 'Afstem M3 mod Visma Business sammenligner med filen for trin, der er importeret fra fil. Se kapitel 8.'],
        ['Udvalg', 'Hele filen importeres. Filteret i KildeSql (firma, division, år, status) gælder ikke, og rækkerne læses i filens rækkefølge.'],
    ], [22, 78])
    s += [boks('Luk filen i Excel', 'Er filen åben i Excel, kan den være låst. Gem og luk den, før du viser eksempel eller kører trinnet. Vis eksempel, Valider mapping og prøvekørsel virker på samme måde som med M3.')]
    s += [boks('Rækkefølgen har betydning', 'Kunder og leverandører skal køres skarpt før ordrer, debitorer og kreditorer. Lagre skal køres skarpt før lagerbeholdning og ordrelinjer. Årsagen er, at senere trin bruger de nummertabeller, der dannes i de første trin.')]

    s += H1('7  Prøvekørsel og skarp kørsel')
    s += [liste([
        '<b>Én transaktion pr. trin.</b> Hvert trin køres i én databasetransaktion. Fejler noget, eller trykker du på <b>Stop</b>, rulles hele trinnet tilbage, og intet er gemt.',
        '<b>Prøvekørsel</b> skriver alt og ruller tilbage til sidst. Nummertabellerne gemmes ikke.',
        '<b>Skarp kørsel</b> beder dig bekræfte og viser, hvilken database der skrives til.',
        '<b>Rækker med fejl</b> springes over og skrives til en CSV-fil i mappen logg. Resten af trinnet gemmes. Status viser antal fejl i orange. Klik på den for at se fejlene (kapitel 10).',
        '<b>Stamdata og ordrer</b> springer rækker over, der findes i forvejen, for eksempel samme kundenummer. Du kan køre dem igen for at få rækker med, der fejlede.',
        '<b>Finans, debitorer og kreditorer</b> køres kun, når måltabellen er tom. Det forhindrer dobbelt import af historik. Skal de køres igen, gendanner du backup og sletter nummertabellerne.',
    ])]

    s += [H2('Hvornår bruger du hvad')]
    s += [liste([
        '<b>Prøvekørsel</b> bruger du, så længe du retter fejl og vil se resultatet. Den kan køres så mange gange, du vil, også i produktionsdatabasen, fordi intet gemmes.',
        '<b>Skarp kørsel</b> bruger du, når prøvekørslen er fejlfri. Tag backup lige før. Teksten Prøvekørsel bliver rød, når krydset er fjernet, som en påmindelse om, at data nu gemmes.',
        '<b>Databasetriggere</b> lader du normalt være slået fra. Importen går meget hurtigere uden, og Visma Business danner saldiene, når du regenererer dem bagefter (kapitel 9).',
    ])]
    s += [boks('Råd', 'Tag backup før hvert skarpt trin, der er svært at gøre om, især finans, debitorer og kreditorer. Notér, hvilken backupfil der blev taget før hvilket trin, så er det let at vælge den rigtige fil, hvis du skal tilbage.')]

    s += [H2('Gendanne VB-databasen fra backup')]
    s += [P('Med <b>Gendan VB-databasen</b> sætter du Visma Business-databasen tilbage til en tidligere backup, for eksempel den tomme database før en skarp kørsel, der skal gøres om.')]
    s += [liste([
        'Tryk på <b>Gendan VB-databasen</b>. Et filvindue åbnes i backupmappen.',
        'Vælg backupfilen. Navnet viser database, dato og klokkeslæt, for eksempel <font name="Mono" size="9">F0001_20261025___095756.bak</font>.',
        'Kontrollér i bekræftelsesvinduet, hvornår backuppen er taget, hvilken database den er taget af, og hvilken database der overskrives.',
        'Lad <b>Tag backup af den nuværende database først</b> være markeret, hvis du vil kunne fortryde.',
        'Skriv databasenavnet for at bekræfte, og tryk på <b>Gendan</b>.',
    ], True)]
    s += [bilde('gjenopprett', 100 * mm), Spacer(1, 3 * mm)]
    s += [boks('Overskriver databasen', 'Alle, der er forbundet til databasen, også brugere i Visma Business, afbrydes med det samme, og arbejde, der ikke er gemt, rulles tilbage. Hele databasen erstattes med indholdet af backuppen. Aftal tidspunktet med kunden, hvis databasen er i brug.', ORANSJE, RODLYS)]

    s += [PageBreak()] + H1('8  Afstemning')
    s += [P('Tryk på <b>Afstem M3 mod Visma Business</b>. Et vindue viser hvert kontrolpunkt med kilden (M3 eller fil), værdien i kilden, værdien i Visma Business og differencen (Visma Business minus kilden). Status er OK, når differencen er inden for tolerancen, og ellers AFVIGELSE. Tryk på <b>Eksportér CSV</b> for at vedlægge resultatet migreringsdokumentationen.')]
    s += tabell(['Kontrol', 'Hvad sammenlignes'], [
        ['Antal kunder, leverandører og varer', 'Antal i M3 mod antal i Visma Business'],
        ['Lagerbeholdning', 'Sum antal på lager'],
        ['Finans pr. år', 'Antal posteringer og sum debet pr. regnskabsår'],
        ['Finans pr. konto', 'Saldo pr. konto for hele den importerede periode'],
        ['Debitorer og kreditorer', 'Saldo, og sum af åbne poster for kunder'],
        ['Åbne ordrelinjer', 'Sum restantal for kundeordrer og indkøb'],
    ], [38, 62])
    s += [H2('Afstemning mod fil')]
    s += [P('Er et trin importeret fra fil (Fil/SQL uden kryds), afstemmes kontrollerne for det trin mod filen i stedet for mod M3. Kolonnen <b>Kilde</b> viser »M3« eller filnavnet. Programmet summerer filen på samme måde som forespørgslen i M3, for eksempel antal rækker, sum beløb pr. år eller saldo pr. konto. Hvilken kolonne i filen der bruges, står i <font name="Mono" size="9">mapping\\avstemming.json</font> (Steg, FilVerdi og FilNokkel).')]
    s += [P('Står der <b>IKKE KONTROLLERET</b>, er trinnet importeret fra fil, men kontrollen ved ikke, hvilken kolonne i filen den skal summere. Tilføj FilVerdi for kontrollen. <b>Valider mapping</b> kontrollerer også, at de kolonner, som afstemningen bruger, findes i filen.')]
    s += [H2('Når afstemningen viser AFVIGELSE')]
    s += [P('En afvigelse betyder, at tallene ikke stemmer mellem kilden og Visma Business. Find årsagen, før du går videre. Disse årsager er de mest almindelige:')]
    s += tabell(['Afvigelse', 'Almindelig årsag', 'Hvad du gør'], [
        ['Færre rækker i Visma Business', 'Rækker fejlede og ligger i fejlfilen, eller trinnet er ikke kørt skarpt', 'Se status og fejlfilen for trinnet. Ret, og kør trinnet igen.'],
        ['Flere rækker i Visma Business', 'Der fandtes data i databasen i forvejen, for eksempel fra en tidligere kørsel', 'Gendan backuppen af den tomme database, og kør igen.'],
        ['Sum pr. år stemmer ikke', 'Fra-året er ændret, eller der er registreret posteringer i M3 efter udtrækket', 'Kontrollér Finans fra år, og om M3 var frosset.'],
        ['Saldo pr. konto stemmer ikke', 'Konti er slået sammen eller oversat i kodemappingen', 'Kontrollér, om det er tilsigtet. Dokumentér forklaringen, hvis afvigelsen er korrekt.'],
        ['IKKE KONTROLLERET', 'Trinnet er importeret fra fil, og kontrollen mangler FilVerdi', 'Se afsnittet ovenfor.'],
    ], [24, 40, 36])
    s += [boks('Revisor', 'Afstemningen, logfilen og eventuelle fejlfiler er dokumentationen for, at migreringen er fuldstændig og korrekt. Gem dem sammen med kundens godkendelse.')]

    s += H1('9  Efter importen i Visma Business')
    s += [P('Konverteringsfabrikken skriver transaktionerne direkte i tabellerne. Saldotabellerne i Visma Business (AcBal, CustCurBal og SupCurBal) bygges derfor ikke automatisk. Gør dette i Visma Business:')]
    s += [liste([
        'Kør <b>Regenerer regnskabssaldi</b> (behandling 196) fra første importerede år og periode. Behandlingen kræver systemadministrator.',
        'Kør <b>Regenerer lagersaldi</b> (behandling 244).',
        'Udskriv saldobalance pr. år, og sammenlign med M3.',
        'Kontrollér åbne poster for debitorer og kreditorer mod M3 pr. overgangsdato.',
        'Kontrollér nogle ordrer og varer ved stikprøver sammen med kunden.',
    ], True)]

    s += [PageBreak()] + H1('10  Log og fejlfiler')
    s += [P('Hver session får en logfil i mappen <i>logg</i> med navnet KF_dato_klokkeslæt.log. Rækker, der fejler, skrives til feil_trin_dato_klokkeslæt.csv.')]
    s += [H2('Se fejlene i programmet')]
    s += [P('Når et trin har fejl, er status til højre for trinknappen understreget, for eksempel »134.458 skrevet, 38 fejl«. Klik på den, så åbnes fejlvinduet. Med knappen <b>Vis fejlfil</b> åbner du en hvilken som helst fejlfil fra mappen logg, også fra tidligere kørsler og fra versioner før 1.33.')]
    s += [bilde('feilvindu'), Spacer(1, 3 * mm)]
    s += [liste([
        '<b>Årsager</b> (øverst): én linje pr. fejl, med flest rækker først. Mange ens fejl bliver på den måde til en kort liste. Kolonnen <b>Felt</b> viser den mappinglinje, der fejlede (M3-felt → Visma Business-felt), og <b>Hvad du kan gøre</b> foreslår en handling. Mangler en kode i kodemappingen, står der hvilken værdi og hvilken fil.',
        '<b>Rækker</b> (nederst): de rækker, der fejlede, med rækkenummer, nøgle, fejl og felt, og derefter alle felterne fra kilden i egne kolonner. De felter, der er mappet, står først.',
        'Klik på en årsag for kun at se rækkerne med den årsag. <b>Vis alle rækker</b> viser alle igen.',
        '<b>Åbn i Excel</b> åbner fejlfilen.',
    ])]
    s += [H2('Fejlfilen')]
    s += [P('Fejlfilen er en CSV-fil med semikolon som skilletegn. Den har disse kolonner (de fire første overskrifter står på det sprog, der var valgt):')]
    s += tabell(['Kolonne', 'Indhold'], [
        ['Række', 'Rækkenummeret i kilden (M3-forespørgslen eller importfilen)'],
        ['Nøgle', 'Nøglen til rækken, for eksempel kundenummeret. Fejler rækken, før nøglen i Visma Business er lavet, står M3-feltet og værdien, for eksempel OKCUNO=10023.'],
        ['Fejl', 'Hvad der var galt, for eksempel en kode, der mangler i kodemappingen'],
        ['Felt', 'Den mappinglinje, der fejlede, for eksempel OKCSCD → CountryNo'],
        ['M3-kolonnerne', 'Én kolonne pr. felt i kilden, med M3-navnet som overskrift'],
    ], [20, 80])
    s += [P('Ret årsagen, enten i kodemappingen eller i M3. Kør derefter trinnet igen. For stamdata og ordrer springes rækker, der allerede er gemt, over.')]
    s += [H2('Eksempel: landekoder, der mangler')]
    s += [P('Den mest almindelige fejl er en kode, der mangler i kodemappingen. Sådan retter du den:')]
    s += [liste([
        'Klik på status for trinnet, for eksempel »134.458 skrevet, 38 fejl«. Fejlvinduet viser årsagerne, for eksempel at værdien IT ikke findes i land.csv.',
        'Åbn <font name="Mono" size="9">kodemapping\\land.csv</font> i Notesblok eller Excel.',
        'Tilføj en linje pr. kode, der mangler, med M3-koden og landenummeret i Visma Business, for eksempel <font name="Mono" size="9">IT;380</font>. Kontrollér, at numrene findes i Visma Business (landetabellen, Ctry).',
        'Gem filen, og luk den, hvis den er åben i Excel.',
        'Kør trinnet igen med prøvekørsel og derefter skarpt. Rækker, der er gemt i forvejen, springes over, så kun de 38 rækker, der fejlede, kommer med.',
    ], True)]
    s += [boks('Ret i filen og importér den', 'Fordi M3-kolonnerne har deres egne kolonner, kan du rette værdierne i fejlfilen i Excel, gemme den og bruge den som importfil for trinnet med Fil/SQL (kapitel 6). Kun rækkerne i filen importeres. Sæt trinnet tilbage til SQL bagefter.')]

    s += H1('11  Tilpasse mapping')
    s += [P('Hvert trin er en JSON-fil i mappen <i>mapping</i>. Knapperne dannes automatisk ud fra filerne. Efter en ændring trykker du på <b>Indlæs mapping igen</b> og <b>Valider mapping</b>.')]
    s += [H2('Se og ret mappingen i vinduet')]
    s += [P('Knappen <b>Se/ret mapping</b> til højre for hver trinknap åbner mappingen for trinnet i et separat vindue. Du behøver ikke åbne JSON-filen.')]
    s += [bilde('mapping'), Spacer(1, 3 * mm)]
    s += [liste([
        '<b>Navn i Visma Business</b>: feltnavnet, som brugerne ser det i Visma Business, på det sprog, der er valgt i Konverteringsfabrikken (for eksempel Kundenr. for CustNo). Kolonnen udfyldes af programmet og kan ikke ændres. Navnene ligger i <font name="Mono" size="9">konfig\\vb_feltnavn.csv</font> og kommer fra Visma Business-dokumentationen. Er den tom, er feltet ikke med på listen endnu.',
        '<b>Visma Business</b>: feltet (SQL-navnet) i måltabellen, for eksempel Nm eller CustNo.',
        '<b>M3</b>: kolonnen i M3, som værdien hentes fra, for eksempel OKCUNM. Henter trinnet fra fil (Fil/SQL uden kryds), hedder kolonnen <b>Importfil</b> med filnavnet, og navnet skal være en overskrift i filen. Skriv <font name="Mono" size="9">=værdi</font> for en fast værdi (for eksempel =1) eller <font name="Mono" size="9">#max</font> for fortløbende nummer fra det højeste eksisterende.',
        '<b>Transformation</b>: hvordan værdien behandles undervejs, for eksempel <font name="Mono" size="9">trim|lookup:land</font>. Tom betyder, at værdien kopieres, som den er. Se tabellen nedenfor.',
        'Nederst er der altid fem ledige linjer til nye felter. Udfyldes de, kommer der nye ledige linjer.',
        'Tøm alle felter på en linje, eller markér linjen og tryk Delete, for at fjerne mappingen af feltet.',
        'Under tabellen står M3-forespørgslen (KildeSql). Nye M3-kolonner indsættes automatisk i SELECT, når du gemmer, med den rigtige tabelforkortelse (for eksempel m.IDCUA3), når forespørgslen har flere tabeller. Kolonnen skal findes i en af tabellerne i forespørgslen. Et felt fra en anden M3-tabel kræver en JOIN, som skal skrives manuelt. Programmet advarer om kolonner, det ikke kan placere sikkert, og om kolonner, der mangler i importfilen.',
        'Tryk på <b>Gem</b>. Mappingen gemmes i mapping-filen for trinnet og bruges med det samme. Kør <b>Valider mapping</b> bagefter.'
    ])]
    s += [H2('Eksempel: tilføje et felt')]
    s += [P('Kunden vil have adresselinje 3 med på kunderne. Sådan gør du:')]
    s += [liste([
        'Tryk på <b>Se/ret mapping</b> ved trinnet Importér kunder.',
        'Skriv Visma Business-feltet i en ledig linje nederst og M3-kolonnen ved siden af. Kolonnen Navn i Visma Business viser feltnavnet, så du kan se, at du har valgt det rigtige felt.',
        'Skriv <font name="Mono" size="9">trim</font> i Transformation for at fjerne mellemrum.',
        'Tryk på <b>Gem</b>. M3-kolonnen indsættes automatisk i forespørgslen.',
        'Tryk på <b>Valider mapping</b> og derefter <b>Vis eksempel</b> for at se, at værdierne kommer med.',
    ], True)]
    s += [boks('Råd', 'Ret mappingen i testfirmaet først, og gem de mapping-filer, der blev brugt i produktion. Arkivér gerne versionen med Push til GitHub, så ændringerne er dokumenteret.')]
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
    s += tabell(['Felt', 'Betydning'], [
        ['KildeSql', 'SQL mod M3. {M3} erstattes med skemaet. @CONO, @DIVI og @FROMYEAR udfyldes fra indstillingerne.'],
        ['MaalTabell, Nokkel', 'Tabellen i Visma Business og de kolonner, der identificerer en række'],
        ['Modus', 'hoppOverEksisterende (standard) eller insert'],
        ['KunHvisTom', 'true = trinnet køres kun mod en tom tabel'],
        ['Aktiv', 'false = knappen vises grå og springes over i Kør alle. Sættes nemmest med afkrydsningsfeltet foran trinnet i vinduet.'],
        ['Oversettelser', 'Knapp, Gruppe, Beskrivelse og Merknad på svensk, dansk og engelsk (sv, da, en). Mangler en oversættelse, vises den norske tekst. Nye trin skal have alle fire sprog.'],
        ['Kolonner', 'Maal (VB-kolonne) og enten Kilde (M3-kolonne), Konstant eller Sekvens ("max" = fortsæt fra højeste). Transform er valgfri.'],
    ], [24, 76])
    s += [CondPageBreak(70 * mm), H2('Transformationer')]
    s += tabell(['Transform', 'Virkning'], [
        ['trim, upper, lower', 'Tekstbehandling'],
        ['int, long, decimal', 'Konverterer til tal. Tom værdi bliver 0.'],
        ['date, year, month', 'Dato som tal yyyymmdd, eller år eller måned fra sådan en dato'],
        ['negate, abs, positiv', 'Vender fortegnet, giver absolut værdi eller gør negative tal til 0 (bruges til sum debet)'],
        ['left:N, right:N, siffer', 'De første eller sidste N tegn, eller kun cifrene'],
        ['default:X, nullhvistom', 'Erstatter tom værdi med X eller med NULL'],
        ['lookup:NAVN', 'Slår op i kodemapping\\NAVN.csv. Rækken * er standardværdi. Uden match bliver der fejl på rækken.'],
        ['lookupellersamme:NAVN', 'Som lookup, men beholder værdien, hvis den ikke findes i filen'],
        ['nummer:SERIE', 'Gør M3-nøgler med bogstaver til heltal via en nummertabel'],
    ], [28, 72])
    s += [H2('Kodemapping og nummerserier')]
    s += [P('Kodemapping-filerne er CSV-filer med to kolonner adskilt af semikolon: M3-værdi og Visma Business-værdi. Første linje er overskrift, og linjer, der starter med #, er kommentarer.')]
    s += [P('Nummerserierne oversætter M3-nøgler til heltal. Rene tal under seriens startværdi bevares. Andre værdier får et nyt nummer fra startværdien. Tabellen gemmes i <font name="Mono" size="9">kodemapping\\nummerkart_SERIE.csv</font> efter skarp kørsel, så ordrer, debitorer og kreditorer får samme nummer som kunden eller leverandøren. Slet nummertabellerne, hvis du gendanner Visma Business-databasen fra backup.')]

    s += [CondPageBreak(90 * mm), H2('Fri dataimport: valgfri tabel med eget SQL-script')]
    s += [P('Med knappen <b>Fri dataimport</b> (mellem Stop og Vis fejlfil) importerer du til en hvilken som helst tabel i Visma Business, uden om mapping-filerne. Brug den til data, der ikke har et eget trin, for eksempel priser, e-mailadresser eller en ekstra tabel fra kunden. Kan du ikke SQL-script, så spørg Claude.')]
    s += [bilde('dataimport', 125 * mm), Spacer(1, 3 * mm)]
    s += [liste(['<b>Tabel i Visma Business</b> øverst til venstre: rullelisten viser alle tabeller i Visma Business-databasen, læst hver gang vinduet åbnes. Skriv for at søge. Ved siden af står antal felter, hvor mange der er obligatoriske, og hvor mange rækker tabellen har nu (orange, hvis den ikke er tom). <b>Lav SELECT-skabelon</b> laver et script med alle felterne, obligatoriske felter først.',
                 '<b>SQL-script til importen</b> under tabellen. Datakilden hedder <font name="Mono" size="9">#Kilde</font> i scriptet. Starter scriptet med SELECT eller WITH, skrives rækkerne til tabellen, og kolonnenavnene skal hedde som felterne i tabellen (brug AS). Værdierne kontrolleres som i importtrinnene, obligatoriske felter, der mangler, får 0, tom tekst eller 1900-01-01, og rækker med fejl går til en fejlfil. Tomt script skriver #Kilde direkte ind; kolonner, der ikke findes i tabellen, springes da over og vises i aktivitetsvinduet. Andre scripts (INSERT, UPDATE, MERGE …) køres, som de er, i Visma Business-databasen.',
                 '<b>Datakilde</b> øverst til højre: en <b>fil</b> (CSV eller Excel, alle kolonner som tekst) eller en <b>database på samme server (SQL)</b>. Vinduet åbnes med database (SQL) som datakilde. Vælger du database, kommer der en rulleliste med tabellerne i den database og et eget scriptfelt til <b>udlæsningen</b> (SELECT) nedenunder, ved siden af importscriptet. Med fil går importscriptet over hele bredden. Når du vælger en tabel, udfyldes udlæsningen med kolonnerne. Tom udlæsning læser hele tabellen. Resultatet bliver #Kilde, med kolonnetyperne fra databasen.'])]
    s += [P('Vinduet lægger sig øverst, kant i kant med hovedvinduet, og har en lidt mørkere baggrund, så det er let at skelne fra hovedvinduet. Alt skrives i én transaktion. <b>Prøvekørsel</b> i vinduet ruller tilbage til sidst, præcis som for trinnene. Følg med i aktivitetsvinduet; <b>Stop</b> i hovedvinduet afbryder og ruller tilbage. <b>Forhåndsvis</b> viser de første 200 rækker med fejl markeret, uden at skrive noget. Valgene huskes til næste gang. Eksempel på et importscript fra en kundetabel:')]
    s += [kode('SELECT\n    k.Kundenr  AS CustNo,\n    k.Kundenr  AS ActNo,\n    k.Navn     AS Nm,\n    k.Postnr   AS PNo\nFROM #Kilde k')]
    s += [boks('Husk', 'Tag backup før skarp kørsel. Fri dataimport skriver direkte i tabellen, uden om trinnene, nummerkortene og afstemningen. I scriptet erstattes {VB} af Visma Business-databasen og {KILDE} af kildedatabasen, og @CONO, @DIVI og @FROMYEAR udfyldes fra Forbindelse og udvalg.', ORANSJE, RODLYS)]

    s += [PageBreak()] + H1('12  Arkivere en testet version på GitHub')
    s += [P('Når en version af programmet er testet, arkiveres den i GitHub-repoet med knappen <b>Push til GitHub</b>. Så findes hver godkendt version med versionsnummer og beskrivelse, og den kan hentes frem igen senere.', 'lead')]
    s += [H2('Før første gang')]
    s += [avkrysning([
        '<b>Git for Windows</b> er installeret på migreringsserveren (git-scm.com/download/win). Standardvalgene i installationen er rigtige. Mangler Git, tilbyder programmet at åbne downloadsiden.',
        '<b>Repoet findes på GitHub:</b> <font name="Mono" size="9">github.com/ExsitecWithFlisekompaniet/konverteringsfabrikken</font>, oprettet som Private og helt tomt, altså uden README, .gitignore eller licens.',
        '<b>Du har adgang</b> til repoet med en GitHub-bruger.',
    ])]
    s += [H2('Sådan gør du')]
    s += [liste([
        'Test versionen: kør enhedstestene (<font name="Mono" size="9">tests\\kjor_tester.bat</font>), <b>Valider mapping</b> og prøvekørsel mod et testfirma.',
        'Tryk på <b>Push til GitHub</b>.',
        'Kontrollér, at versionsnummeret er det samme som øverst i vinduet, for eksempel v1.0.',
        'Skriv kort, hvad der er ændret, og hvordan det er testet.',
        'Sæt kryds ved <b>Denne version er testet</b>. Knappen i vinduet kan ikke bruges, før det er gjort.',
        'Tryk på <b>Push til GitHub</b> i vinduet. Loggen viser hvert trin og til sidst en meddelelse om, at versionen er sendt.',
    ], True)]
    s += [bilde('pushdialog', 92 * mm), Spacer(1, 3 * mm)]
    s += [P('Versionsnummeret i vinduet er programmets eget og kan ikke ændres i vinduet. Det øges med én decimal for hver ny version, der lægges ud (1.0, 1.1, 1.2 …). Hovedversionen (1 → 2) øges kun efter beslutning. Efter push viser toppen af vinduet <b>pushet til GitHub</b>. Ændres koden bagefter, vises <b>ændret efter push</b>, indtil næste version er pushet.')]
    s += [H2('Første gang')]
    s += [liste([
        'Programmappen gøres til et Git-repo og forbindes med GitHub-adressen.',
        'Vinduet spørger desuden efter navn og e-mail. De står som forfatter af versionen på GitHub.',
        'GitHub åbner et loginvindue. Log ind med GitHub-brugeren. Windows husker login, så du slipper for det næste gang.',
    ])]
    s += [boks('Kundedata', 'Logfiler, fejlfiler, innstillinger.json (med servernavn og krypteret adgangskode), nummertabeller og exe-filen sendes aldrig til GitHub. De er udeladt i filen .gitignore, og programmet stopper desuden, hvis nogen af dem alligevel kommer med.', ORANSJE, RODLYS)]
    s += [P('Hver version bliver én commit med et versionsmærke (tag) på GitHub. Under <i>Tags</i> på repoets side ser du alle arkiverede versioner. Programmet ser aldrig GitHub-adgangskoden. Login håndteres af Git Credential Manager, der følger med Git for Windows.')]

    s += [CondPageBreak(90 * mm), H2('Give en kollega adgang og klone programmet')]
    s += [P('Skal en kollega bruge eller videreudvikle programmet, giver du adgang til repoet på GitHub, og kollegaen henter (kloner) det til sin egen maskine. Giv ikke din egen programmappe væk: den indeholder logs og indstillinger, og forbindelsen i mappen har dit navn og din e-mail som forfatter.')]
    s += [P('<b>Giv adgang</b> (gøres af dig på github.com):')]
    s += [liste([
        'Åbn repoet <font name="Mono" size="9">github.com/ExsitecWithFlisekompaniet/konverteringsfabrikken</font>, og vælg <b>Settings</b>.',
        'Vælg <b>Collaborators and teams</b> (eller <b>Collaborators</b>) og <b>Add people</b>. Søg kollegaens GitHub-brugernavn eller e-mail frem.',
        'Vælg rolle: <b>Read</b>, hvis kollegaen kun skal bruge programmet (kan klone, men ikke pushe), eller <b>Write</b>, hvis kollegaen skal videreudvikle og pushe nye versioner.',
        'Kollegaen får en e-mail med invitationen og skal acceptere den, før kloningen virker.',
    ], True)]
    s += [P('<b>Klon</b> (gøres af kollegaen på sin maskine):')]
    s += [liste([
        'Installér Git for Windows (git-scm.com/download/win).',
        'Åbn kommandoprompten, og kør kommandoen nedenfor. Første gang åbnes et loginvindue: log ind med <b>din egen</b> GitHub-bruger.',
    ], True)]
    s += [kode('git clone https://github.com/ExsitecWithFlisekompaniet/konverteringsfabrikken.git C:\\Exsitec\\Konverteringsfabrikken')]
    s += [liste([
        'Dobbeltklik på <font name="Mono" size="9">build.bat</font> i mappen for at lave <font name="Mono" size="9">Konverteringsfabrikken.exe</font>. Exe-filen ligger ikke på GitHub.',
        'Dobbeltklik på <font name="Mono" size="9">lag_snarvei.bat</font> for at få en genvej på skrivebordet.',
        'Start programmet, og udfyld dine egne indstillinger. Første gang bruges eksempelindstillingerne, fordi innstillinger.json ikke følger med.',
    ], True, start=3)]
    s += [P('Logs, indstillinger, nummertabeller og GitHub-login følger ikke med. Første gang kollegaen trykker på <b>Push til GitHub</b>, spørger programmet efter kollegaens navn og e-mail, så nye versioner får den rigtige forfatter.')]
    s += [boks('Hente nye versioner', 'Når en ny version er pushet, henter kollegaen den med <font name="Mono" size="9">git pull</font> i programmappen og kører <font name="Mono" size="9">build.bat</font> igen. Luk programmet først, ellers kan exe-filen ikke erstattes.')]

    s += [PageBreak()] + H1('13  Fejlsøgning')
    s += [P('Start altid med aktivitetsvinduet: det viser, hvad der skete, med klokkeslæt. Fejl pr. række står i fejlfilen for trinnet (kapitel 10). Finder du ikke meddelelsen i tabellen nedenfor, så kopiér linjerne fra aktivitetsvinduet, og indsæt dem til Claude, eller send dem til den, der udvikler programmet.')]
    s += tabell(['Meddelelse eller symptom', 'Årsag', 'Løsning'], [
        ['Forbindelsen mislykkes', 'Forkert instans, databasenavn, SQL-login eller adgangskode, eller SQL-godkendelse er ikke slået til', 'Test samme login i SQL Server Management Studio. SQL Server skal tillade SQL Server-godkendelse (mixed mode).'],
        ['Den gemte SQL-adgangskode kunne ikke læses', 'Adgangskoden er gemt af en anden Windows-bruger eller på en anden maskine', 'Indtast adgangskoden, og tryk på Gem indstillinger'],
        ['Måltabellen findes ikke', 'Forkert tabelnavn i mappingen eller forkert database', 'Kontrollér tabelnavnet, og at forbindelsen går til firmadatabasen'],
        ['Kolonnen … findes ikke i …', 'Mappingen bruger et kolonnenavn, der ikke findes i Visma Business', 'Ret Maal i mapping-filen'],
        ['Kildekolonnen … findes ikke i M3-forespørgslen', 'Kilde er ikke med i SELECT, eller M3-kolonnen hedder noget andet', 'Ret KildeSql eller Kilde'],
        ['Værdien … findes ikke i kodemapping …', 'M3-koden mangler i CSV-filen', 'Tilføj koden i filen, og kør trinnet igen'],
        ['… er ikke et heltal', 'Et decimaltal skal i en heltalskolonne', 'Kontrollér mappingen. Brug kun int til værdier uden decimaler.'],
        ['Tekst afkortet til N tegn', 'M3-teksten er længere end kolonnen i Visma Business', 'Kun en advarsel. Kontrollér, om det er acceptabelt.'],
        ['… har allerede N rækker', 'Finans, debitorer eller kreditorer er importeret i forvejen', 'Gendan backup, og slet nummertabellerne før ny kørsel'],
        ['Backuppen kunne ikke skrives til …', 'Backupmappen findes ikke på SQL-serveren, eller SQL Server-tjenesten har ikke skriveadgang', 'Vælg en anden BackupMappe i innstillinger.json, eller lad den stå tom for SQL Servers standardmappe'],
        ['Backuppen er taget af en database med andre datafiler', 'Backuppen kommer fra en anden database, og filerne skal flyttes ved gendannelse', 'Gendan med SQL Server Management Studio, og vælg nye filplaceringer'],
        ['Timeout', 'Meget store tabeller', 'Øg KommandoTimeoutSek i innstillinger.json'],
        ['Git for Windows er ikke installeret', 'Push til GitHub kan ikke finde git.exe', 'Installér Git for Windows, og start programmet igen'],
        ['GitHub har ændringer, der ikke findes her', 'Repoet på GitHub blev oprettet med README eller andre filer', 'Opret repoet igen uden filer, eller bed en udvikler hente ændringerne ned'],
        ['Fandt ikke repoet på GitHub', 'Forkert adresse, repoet er ikke oprettet, eller brugeren har ikke adgang', 'Kontrollér adressen, og log ind med den rigtige GitHub-bruger'],
        ['git clone: Repository not found', 'Kollegaen har ikke adgang eller har ikke accepteret invitationen', 'Giv adgang under Settings på GitHub, og bed kollegaen acceptere invitationen i e-mailen'],
        ['Versionen findes allerede på GitHub', 'Versionen er pushet før, og koden er ændret bagefter', 'Øg versionsnummeret (ny programversion), byg programmet, og push igen'],
        ['Filen … mangler kolonnerne …', 'Overskrifterne i filen hedder ikke som M3-kolonnerne i mappingen', 'Giv kolonnerne i filen samme navn som Kilde i mapping-filen'],
        ['Kan ikke finde filen …', 'Filen er flyttet eller slettet, efter at den blev valgt', 'Sæt kryds ved Fil/SQL, og fjern krydset igen for at vælge filen på ny'],
        ['Række N i … har flere kolonner end overskriftsrækken', 'Rækken har et skilletegn for meget, ofte et semikolon i en tekst uden anførselstegn', 'Ret rækken i filen, eller sæt teksten i anførselstegn. Trinnet er rullet tilbage.'],
        ['Kunne ikke læse … Er den åben i Excel?', 'Filen er låst af et andet program', 'Gem og luk filen i Excel, og prøv igen'],
        ['Ugyldig dato', 'M3-datoen er ikke et gyldigt yyyymmdd-tal', 'Se Kilderække i fejlfilen, og ret i M3, eller filtrér rækken fra i KildeSql'],
    ], [27, 35, 38], fet_forste=True)

    s += H1('14  Tjekliste før go-live')
    s += [avkrysning([
        'Testmigrering er gennemført i et testfirma og godkendt af kunden.',
        'Valider mapping melder ingen fejl.',
        'Der er taget backup af den tomme produktionsdatabase, og det vides, hvordan den gendannes med Gendan VB-databasen.',
        'Alle trin er kørt skarpt uden fejl, eller fejlfilerne er gennemgået og godkendt.',
        'Afstemningen viser OK på alle kontrolpunkter og er eksporteret til CSV.',
        'Regnskabssaldi og lagersaldi er regenereret i Visma Business.',
        'Saldobalance pr. år og åbne poster stemmer med M3.',
        'Logfil, fejlfiler og afstemning er arkiveret i projektet.',
        'Den anvendte programversion er arkiveret på GitHub med Push til GitHub.',
        'Kunden har godkendt migreringen skriftligt.',
    ])]

    s += [PageBreak()] + H1('15  Råd og bedste praksis')
    s += [P('Rådene nedenfor bygger på erfaring fra migreringer. De gør arbejdet sikrere og gør det lettere at dokumentere resultatet.', 'lead')]
    s += [H2('Før migreringen')]
    s += [liste([
        '<b>Planlæg med to testmigreringer.</b> Den første finder fejl i mapping og kodemapping. Den anden bekræfter, at alt kører fejlfrit med friske data, og viser, hvor lang tid produktionskørslen tager.',
        '<b>Ryd op i M3 før udtrækket.</b> Kunder og varer, der ikke er i brug, ordrer, der aldrig bliver leveret, og fejl i koder er lettere at rette i M3 end bagefter.',
        '<b>Udfyld kodemappingen grundigt.</b> Brug Vis eksempel på alle trin tidligt. Kolonnen _Fejl viser koder, der mangler, før noget er kørt.',
    ])]
    s += [H2('Under migreringen')]
    s += [liste([
        '<b>Én person kører.</b> Lad kun én person køre programmet mod databasen ad gangen, og hold brugerne ude af Visma Business, mens importen står på.',
        '<b>Backup før hvert skarpt trin, der er svært at gøre om.</b> Finans, debitorer og kreditorer kan kun køres mod tomme tabeller. Med backup kan du gå tilbage og køre igen.',
        '<b>Læs aktivitetsvinduet.</b> Advarsler om afkortet tekst og manglende koder kommer der, også når trinnet ellers går godt.',
        '<b>Slet ikke nummertabellerne</b> midt i en migrering. Ordrer, debitorer og kreditorer har brug for dem for at finde de rigtige kunde- og leverandørnumre. Slet dem kun sammen med en gendannelse til en tom database.',
    ])]
    s += [H2('Efter migreringen')]
    s += [liste([
        '<b>Regenerér saldiene</b>, før kunden ser på tallene (kapitel 9). Uden regenerering viser Visma Business forkerte saldi.',
        '<b>Afstem og eksportér.</b> Gem afstemningen som CSV sammen med logfilen og fejlfilerne i projektmappen.',
        '<b>Få skriftlig godkendelse</b> fra kunden, før M3 lukkes.',
        '<b>Arkivér programversionen</b> med Push til GitHub, så det er kendt, hvilken version og hvilken mapping der blev brugt.',
    ])]
    s += [boks('Sikkerhed', 'Log, fejlfiler og indstillinger indeholder kundedata og servernavne. De skal ligge på migreringsserveren eller i kundens projektmappe og må ikke sendes med e-mail eller uploades andre steder. Adgangskoden gemmes krypteret og vises aldrig.', ORANSJE, RODLYS)]

    return s
