"""Brukerveiledningen på norsk. Endres teksten her, skal innhold_sv.py, innhold_da.py og innhold_en.py endres tilsvarende."""
from veiledning_felles import *

# Tekstene på forsiden, i toppen og i bunnen av hver side
RAMME = {
    'omslag': 'B R U K E R V E I L E D N I N G',
    'undertittel': 'Migrering av firmaklient til Visma Business og Visma NXT',
    'versjon': 'VERSJON', 'dato': 'DATO', 'av': 'UTARBEIDET AV',
    'topp': 'Brukerveiledning',
    'bunn': 'Konverteringsfabrikken – brukerveiledning v%s',
    'side': 'Side %d',
    'tittel': 'Konverteringsfabrikken – brukerveiledning',
    'emne': 'Migrering til Visma Business og Visma NXT',
}


def innhold():
    s = []
    s += [P('Innhold', 'h1'), Linje(), Spacer(1, 4 * mm)]
    kap = ['Om Konverteringsfabrikken', 'Før du starter', 'Installere og starte', 'Vinduet', 'Innstillinger',
           'Arbeidsflyt steg for steg', 'Prøvekjøring og skarp kjøring', 'Avstemming', 'Etter importen i Visma Business',
           'Logg og feilfiler', 'Tilpasse mapping', 'Arkivere en testet versjon på GitHub', 'Feilsøking', 'Sjekkliste før go-live',
           'Råd og beste praksis', 'Lage tjenesteapp for Visma NXT']
    s += [P('<font name="Poppins-Medium" color="#5112AD">%d</font>&nbsp;&nbsp;&nbsp;%s' % (i + 1, k), 'lead') for i, k in enumerate(kap)]
    s += [Spacer(1, 6 * mm), boks('Viktig', 'Ta alltid backup av Visma Business-databasen før skarp kjøring, og kjør hele løpet i et testfirma før produksjon. Programmet skriver direkte i databasen.', ORANSJE, RODLYS)]

    s += [PageBreak()] + H1('1  Om Konverteringsfabrikken')
    s += [P('Konverteringsfabrikken flytter én firmaklient fra et kildesystem (<b>Fra system</b>) til en tom Visma Business-database eller et firma i Visma NXT. Kildesystemet kan være M3, et annet system eller filer fra kunden: programmet leser med SQL fra databasen i kildesystemet, eller fra CSV- og Excel-filer, og skriver direkte i Visma Business-tabellene. Hver del av migreringen har sin egen knapp, så du kan kjøre, kontrollere og gjenta del for del.', 'lead')]
    s += [H2('Hva som flyttes')]
    s += [P('Tabellen viser stegene med M3 som eksempel på kildesystem. Med et annet Fra system heter tabellene i kilden noe annet, men stegene og tabellene i Visma Business er de samme.')]
    s += tabell(['Knapp', 'Fra M3 (eksempel)', 'Til Visma Business', 'Merknad'], [
        ['Importer kontoplan', 'FCHACC', 'Ac (Hovedbokskonto)', 'Kontoart og resultatkonto utledes fra kontonummeret'],
        ['Importer kunder', 'OCUSMA', 'Actor (kundenr)', 'Alle kunder, uansett status'],
        ['Importer leverandører', 'CIDMAS, CIDVEN, CIDADR', 'Actor (lev.nr)', 'Adressetype 1'],
        ['Importer lagre', 'MITWHL', 'Stc (Lager)', 'Lagerkoder får lagernummer 1, 2, 3 …'],
        ['Importer artikler', 'MITMAS', 'Prod', 'Uten priser'],
        ['Importer lagerbeholdning', 'MITBAL', 'StcBal', 'Realisert beholdning per lager'],
        ['Importer kundeordre (hode)', 'OOHEAD', 'Ord (TrTp 1 Salg)', 'Åpne ordre'],
        ['Importer kundeordrelinjer', 'OOLINE', 'OrdLn', 'Restantall i «Antall»'],
        ['Importer innkjøpsordre (hode)', 'MPHEAD', 'Ord (TrTp 6 Innkjøp)', 'Åpne innkjøp, egen nummerserie'],
        ['Importer innkjøpslinjer', 'MPLINE', 'OrdLn', 'Restantall i «Antall»'],
        ['Importer hovedbokstransaksjoner', 'FGLEDG', 'AcTr', 'Full historikk fra valgt år'],
        ['Importer kundereskontro', 'FSLEDG', 'CustTr', 'Med restbeløp og status'],
        ['Importer leverandørreskontro', 'FPLEDG', 'SupTr', 'Med restbeløp og status'],
    ], [30, 20, 22, 30])
    s += [P('Prosjekter som er laget fra malprosjektet MAL (kapittel 3), har i tillegg <b>Importer avdeling</b> (R1, ansvarsenhet 1), <b>Importer prosjekt</b> (R7), <b>Importer ansatt</b> (R3) og <b>Importer Ordretranser</b> (FreeInf3). Hvilke felt i kilden de henter fra, fyller du inn i Se/Endre mapping.')]
    s += [H2('Slik virker programmet')]
    s += [P('Det er nyttig å kjenne de fire byggesteinene før du starter. Da er det lettere å forstå hva som skjer, og hvor du retter når noe ikke stemmer.')]
    s += tabell(['Byggestein', 'Hva det er', 'Hvor det ligger'], [
        ['Steg', 'Én del av migreringen, for eksempel kunder. Hvert steg har sin egen knapp og kjøres for seg, så du kan kontrollere og gjenta del for del.', 'mapping\\*.json, én fil per steg'],
        ['Mapping', 'Hvilket felt i Visma Business som får verdien fra hvilket felt i kildesystemet, og hvordan verdien behandles på veien (transformasjon).', 'I steg-filen, og i vinduet Se/Endre mapping'],
        ['Kodemapping', 'Oversetting av koder som er ulike i de to systemene, for eksempel landkode NO i kildesystemet til landnummer 578 i Visma Business.', 'kodemapping\\*.csv'],
        ['Nummerkart', 'Oversetting av nøkler med bokstaver fra kildesystemet til heltall i Visma Business, for eksempel kunde K1001 til 900001. Lages under skarp kjøring og brukes av senere steg.', 'kodemapping\\nummerkart_*.csv'],
    ], [18, 56, 26])
    s += [P('Hvert steg leser radene fra kildesystemet (med SQL eller fra en fil), behandler hver verdi etter mappingen, og skriver alle radene til Visma Business i én operasjon. Går noe galt underveis, rulles hele steget tilbake, slik at databasen aldri blir stående halvferdig.')]
    s += [boks('Råd', 'Les kapittel 6 (arbeidsflyten) før første kjøring, og hold deg til rekkefølgen der. De fleste problemer i en migrering kommer av at steg kjøres i feil rekkefølge, eller at kodemappingen ikke er fylt ut.')]
    s += [H2('Hva som ikke flyttes')]
    s += [liste(['Priser og kostpriser. Salgspriser ligger i Visma Business-tabellen PrDcMat og kostpris i StcBal.',
                 'Rabatter og tekstlinjer på ordre.',
                 'Eksakt utlikning i reskontro. Linjer med samme kunde eller leverandør og fakturanummer regnes som én post.',
                 'Brukere, rettigheter, formularer, dokumenter og integrasjoner.'])]
    s += [P('Det som ikke flyttes, må settes opp manuelt i Visma Business eller flyttes på annen måte. Avtal med kunden i forkant hvem som gjør det, og når.')]

    s += H1('2  Før du starter')
    s += [P('Dette må være på plass før første kjøring:')]
    s += [avkrysning([
        '<b>Server:</b> Windows med .NET Framework 4.8 (standard på Windows Server 2016 og nyere).',
        '<b>Databasetilgang:</b> Lesetilgang til databasen i kildesystemet (når det hentes med SQL), og skrivetilgang til Visma Business-firmadatabasen. Til backup kreves rettigheten til å ta backup.',
        '<b>Tom firmadatabase:</b> Firmaet er opprettet i Visma Business, og databasen har ingen transaksjoner.',
        '<b>Grunnoppsett i Visma Business:</b> Valuta, land, enheter, avgiftskoder, betalingsbetingelser og regnskapsperioder er satt opp.',
        '<b>Kontonr-serie (AcInt):</b> Intervallene for kunder og leverandører er satt, og nummerseriene i innstillingene ligger inne i dem.',
        '<b>Kodemapping:</b> Filene i mappen <i>kodemapping</i> er fylt ut, slik at kodene i kildesystemet oversettes til numrene i Visma Business.',
        '<b>Backup:</b> Det finnes backup av den tomme Visma Business-databasen.',
        '<b>Avklaringer:</b> Det er avklart med kunden hvilke data som skal med (for M3: firma og divisjon), og fra hvilket år hovedboken skal hentes.',
    ])]
    s += [H2('Spørsmål å avklare med kunden')]
    s += [P('Avklar disse spørsmålene før du starter. Svarene bestemmer innstillingene og hvilke steg som skal være med, og de er lettere å få på plass tidlig enn midt i en migrering.')]
    s += tabell(['Spørsmål', 'Hvorfor det betyr noe'], [
        ['Hvilket firma skal flyttes (i M3: firma CONO og divisjon DIVI)?', 'Bare data for valgt firma hentes. Feil valg gir feil eller ingen data.'],
        ['Hvor mange år med hovedbokshistorikk trengs?', 'Flere år gir lengre kjøretid og større database. Revisor har ofte et krav til hvor mye som må være tilgjengelig.'],
        ['Hva er overgangsdatoen, og når stopper registreringen i kildesystemet?', 'Det som registreres i kildesystemet etter siste uttrekk, kommer ikke med. Avtal en dato der kildesystemet fryses.'],
        ['Skal åpne ordre og innkjøp flyttes?', 'Skal de ikke flyttes, slår du av stegene med Aktiv/Deaktivert.'],
        ['Hvilke koder brukes i kildesystemet (land, valuta, enheter, betalingsbetingelser, avgiftskoder)?', 'Alle koder som brukes, må finnes i kodemappingen. Ellers får feltet verdien 999.'],
        ['Hvem godkjenner resultatet hos kunden?', 'Avstemmingen og kontrollen i Visma Business bør gjøres sammen med en som kjenner tallene.'],
    ], [42, 58])
    s += [boks('Tidsbruk', 'Grunndata og ordre tar vanligvis minutter. Hovedboken kan ta lang tid hvis det er mange år og millioner av posteringer. Gjør en prøvekjøring av hovedboken i testfirmaet, og bruk tiden den tar til å planlegge produksjonskjøringen.')]

    s += [PageBreak()] + H1('3  Installere og starte')
    s += [liste(['Pakk ut zip-filen til en mappe på migreringsserveren, for eksempel <font name="Mono" size="9">C:\\Exsitec\\Konverteringsfabrikken</font>.',
                 'Start <b>Konverteringsfabrikken.exe</b>.',
                 'Starter ikke programmet, bygger du det selv: dobbeltklikk <b>build.bat</b>. Det bruker kompilatoren som følger med Windows, og krever verken Visual Studio eller internett.'], True)]
    s += [H2('Første gang du starter')]
    s += [liste([
        'Først kommer <b>prosjektvalget</b> (se under). Skriv inn et navn under <b>Nytt prosjekt</b>, for eksempel kundenavnet, og trykk <b>Opprett</b>.',
        'Programmet åpner på fanen <b>Tilkobling og utvalg</b>, fordi tilkoblingen ikke er fylt inn ennå.',
        'Fyll inn feltene (kapittel 5). Hold musen over et felt for å se en forklaring.',
        'Trykk <b>Test tilkobling</b> i rammen Fra system og i rammen Til system. Aktivitetsvinduet skal vise OK for både kildesystemet og Visma Business (eller Visma NXT). Henter Fra system bare fra filer, er det ingenting å teste der.',
        'Trykk <b>Lagre innstillinger</b> i begge rammene. Neste gang åpner programmet rett på fanen Import.',
        'Dobbeltklikk <font name="Mono" size="9">lag_snarvei.bat</font> hvis du vil ha en snarvei på skrivebordet.',
    ], True)]
    s += [H2('Mappene')]
    s += tabell(['Mappe eller fil', 'Innhold'], [
        ['Prosjekter\\<navn>\\', 'Én mappe per prosjekt, med konfig, mapping, kodemapping, logg og Kundefiler som under. Alt programmet lagrer, havner i prosjektet som er åpent.'],
        ['Prosjekter\\<navn>\\Kundefiler\\', 'Legg kundens importfiler (CSV og Excel) her. Filvelgeren starter alltid i denne mappen ved import fra fil.'],
        ['Prosjekter\\<navn>\\Backup\\', 'Backup av Visma Business-databasen for prosjektet (når SQL Server kjører på denne maskinen)'],
        ['mapping\\, kodemapping\\ og konfig\\innstillinger.eksempel.json i programmappen', 'Malen som nye prosjekter lages fra når du ikke kopierer fra et prosjekt. Den er også kilden til M3-delen av mappingen.'],
        ['FraSystemer\\<navn>\\', 'Egne Fra system (kildesystemer) som kan velges når et nytt prosjekt lages fra MAL: kildedelen av mappingen, avstemmingen og kodemappingen. Se «Malprosjektet MAL og Fra system» under.'],
        ['konfig\\innstillinger.json', 'Fra system og Til system, SQL-instanser, databaser, SQL-login og krypterte passord, Visma NXT-tilkobling, firma, divisjon, fra-år, batchstørrelse, timeout og nummerserier'],
        ['mapping\\', 'Én fil per steg (knapp), og avstemming.json med kontrollene'],
        ['kodemapping\\', 'Oversetting av koder (kildesystem;Visma Business) og nummerkartene som lages under kjøring'],
        ['logg\\', 'Logg for hver økt, og CSV-filer med rader som feilet'],
        ['src\\', 'Kildekode'],
        ['Brukerveiledning.pdf, Brukerveiledning_sv.pdf, _da.pdf, _en.pdf', 'Dette dokumentet på norsk, svensk, dansk og engelsk. Knappen Brukerveiledning (PDF) i programmet åpner det på språket som er valgt.'],
    ], [32, 68])

    s += [H2('Prosjekter')]
    s += [P('Hver kunde eller migrering er et <b>prosjekt</b>. Et prosjekt har sin egen mappe, <font name="Mono" size="9">Prosjekter\\&lt;navn&gt;</font> i programmappen, med egne innstillinger (tilkoblinger og passord), mapping, kodemapping, nummerkart, logg og undermappen <b>Kundefiler</b>. Det du gjør i ett prosjekt, påvirker aldri de andre.')]
    s += [P('Når programmet starter, kommer prosjektvalget først:')]
    s += [liste([
        '<b>Velg prosjekt</b>: velg et prosjekt i listen og trykk <b>Åpne</b> (eller Enter). Prosjektet du åpnet sist, er valgt.',
        '<b>Nytt prosjekt</b>: skriv inn navnet og trykk <b>Opprett</b>. Finnes prosjektet <b>MAL</b>, er <b>Kopier fra eksisterende</b> krysset av med MAL valgt. Med kryss kopieres innstillingene, mappingen og kodemappingen fra prosjektet du velger. Nummerkart, logg, kundefiler og logo kopieres ikke, og ingen filer er valgt for stegene i det nye prosjektet. Kopierer du fra MAL, velger du også <b>Fra system</b> (se under). Uten kryss lages prosjektet fra malen i programmappen.',
        '<b>Slett prosjekt</b>: velg prosjektet og trykk <b>Slett</b>. Du får en advarsel med mappen og antall filer. Svarer du Ja, slettes hele prosjektmappen, også kundefilene. Det kan ikke angres.',
        '<b>Bytt prosjekt</b> (22) øverst i hovedvinduet lukker prosjektet og viser prosjektvalget igjen. Prosjektnavnet står i tittellinjen og under programnavnet.',
    ])]
    s += [bilde('prosjekt'), Spacer(1, 3 * mm)]
    s += [boks('Første gang med prosjekter', 'Har du brukt programmet før versjon 1.73, flyttes oppsettet ditt (innstillinger, mapping, kodemapping, nummerkart og logg) automatisk inn i prosjektet <b>Flisekompaniet</b> første gang programmet starter. Mapping og kodemapping i programmappen blir stående som mal for nye prosjekter.')]

    s += [H2('Malprosjektet MAL og Fra system')]
    s += [P('<b>MAL</b> er malprosjektet for nye oppdrag. Det har ikke noe Fra system: mappingen har bare Visma Business-siden (alle feltene i måltabellene, faste verdier og fortløpende nummer), og stegene kan ikke kjøres i MAL. Endringer på Visma Business-siden som skal gjelde alle nye oppdrag, gjør du i MAL.')]
    s += [P('Når du lager et nytt prosjekt med kopi fra MAL, velger du <b>Fra system</b> i prosjektvalget. Kildedelen av mappingen (kolonnene i kilden, spørringene, avstemmingen og kodemappingen) legges da inn i det nye prosjektet:')]
    s += [liste([
        '<b>M3</b>: M3 med SQL, eller fil per steg med Fil/SQL. M3-delen hentes fra malen i programmappen.',
        '<b>M3 (fil)</b>: som M3, men alle steg hentes fra filer (kapittel 5).',
        '<b>Et lagret Fra system</b>, for eksempel <i>On Property</i>: et kildesystem som er lagret fra et tidligere prosjekt med knappen <b>Lagre som Fra system</b>.',
        '<b>Nytt Fra system …</b>: skriv navnet og velg typen: <b>SQL eller fil per steg</b> (egen SQL-tilkobling og spørringer, som M3) eller <b>Bare fil</b> (alle steg fra filer). Prosjektet får mappingen fra MAL uten kilder. Fyll inn kolonnene fra systemet i Se/Endre mapping, og trykk <b>Lagre som Fra system</b> i rammen Fra system når mappingen er klar. Da kan neste prosjekt velge systemet.',
    ])]
    s += [P('Systemene lagres i mappen <font name="Mono" size="9">FraSystemer</font> i programmappen og er felles for alle prosjekter. Med et eget Fra system står navnet på systemet i stedet for «M3» overalt i programmet: i knapper, kolonneoverskrifter, verktøytips, meldinger og aktivitetsvinduet (for eksempel <b>Avstem On Property mot Visma Business</b>).')]

    s += [H2('Kundelogo')]
    s += [P('Midt i topplinjen står kundens logo (23), så du alltid ser hvilken kunde du jobber med. Har prosjektet ingen logo, står det en stiplet ramme med teksten <b>Kundelogo her</b>. Klikk på rammen eller logoen for å hente eller bytte den:')]
    s += [liste([
        'Skriv adressen til kundens nettsted (for eksempel www.flisekompaniet.no) eller til selve logobildet, og trykk <b>Hent logo</b>. Logoen vises i vinduet før du lagrer.',
        'Eller trykk <b>Velg bildefil …</b> og velg en PNG-, JPG-, GIF- eller BMP-fil fra maskinen.',
        'Trykk <b>Lagre</b>. Logoen lagres i prosjektet (<font name="Mono" size="9">konfig\\logo.png</font>) og gjelder bare det prosjektet. Nye prosjekter, også kopier, starter uten logo. <b>Fjern logo</b> sletter den, og rammen vises igjen.',
    ], True)]
    s += [bilde('logo', 95 * mm), Spacer(1, 3 * mm)]
    s += [boks('SVG-logoer', 'Programmet kan ikke vise SVG-bilder. Har nettstedet bare logoen som SVG, får du en melding om det. Lagre logoen som PNG (for eksempel med et skjermklipp), og bruk <b>Velg bildefil …</b>.')]

    s += [PageBreak()] + H1('4  Vinduet')
    s += [P('Programmet har samme utseende som Visma Business NXT: lys grå bakgrunn, hvite paneler, hvite knapper med grå kant som blir ferskenfarget når du peker på dem, hovedknapper i dempet blågrønn (petrol) og skriften Inter. Skriften ligger i mappen fonter og brukes uten at den må installeres. Knapper som ikke kan brukes, og deaktiverte steg, er lys grå.')]
    s += [P('Vinduet har to faner (17). På fanen <b>Tilkobling og utvalg</b> fyller du inn tilkoblingen og bruker verktøyknappene (2 og 3), med et eget aktivitetsvindu under. Fanen <b>Import</b> har stegene, prøvekjøring og aktivitetsvinduet. Fanen Tilkobling og utvalg har to rammer: <b>Fra system</b> (2) og <b>Til system</b> (20). Programmet åpner på Import når begge er fylt inn, ellers på Tilkobling og utvalg. Vinduet åpner med samme størrelse og plassering som da du sist lukket programmet.')]
    s += [boks('Verktøytips', 'Hold musen over en knapp, en avkrysningsboks eller et felt, så kommer det opp en forklaring på hva den gjør. Det gjelder alle knapper og felt i programmet, også de som er grå fordi de ikke kan brukes akkurat nå, og knappene i dialogvinduene. Over en stegknapp ser du også beskrivelse, måltabell og hvor dataene hentes fra.')]
    s += [bilde('tilkobling_merket'), Spacer(1, 3 * mm)]
    s += [bilde('vindu_merket'), Spacer(1, 4 * mm)]
    s += tabell(['Nr', 'Del', 'Funksjon'], [
        ['1', 'Versjon', 'Programmets versjonsnummer.'],
        ['2', 'Fra system', 'Systemet det konverteres fra (M3, M3 (fil) eller et eget Fra system), med egen SQL-instans, SQL-login og passord, database og skjema, og for M3 firma (CONO), divisjon (DIVI) og første år for hovedboken. Med M3 (fil) og andre systemer med bare fil hentes alt fra filer, og SQL-feltene er skjult (kapittel 5).'],
        ['3', 'Knappene i Fra system', 'Test tilkobling og Lagre innstillinger. Lagre innstillinger lagrer bare feltene i Fra system. Med et eget Fra system står også <b>Lagre som Fra system</b> her (kapittel 3).'],
        ['4', 'Prøvekjøring', 'Når den er krysset av, rulles alt tilbake etter kjøring. Uten kryss lagres data, og teksten blir rød.'],
        ['5', 'Databasetriggere', 'Om triggerne i Visma Business-databasen skal kjøres under import. Standard er av.'],
        ['6', 'Brukerveiledning (PDF)', 'Åpner dette dokumentet på valgt språk.'],
        ['7', 'Push til GitHub', 'Står rett etter versjonsnummeret og viser samtidig om versjonen er arkivert. På knappen står «<font color="#E05050"><b>Ikke</b></font> Pushet til GitHub»: «Ikke» er rødt når denne versjonen ikke er pushet, eller koden er endret etter push. Når versjonen er pushet, forsvinner «Ikke», og det står «Pushet til GitHub». Trykk knappen for å arkivere en testet versjon i GitHub-repoet. Se kapittel 12.'],
        ['8', 'Dagens sitat', 'Et nytt sitat fra en kjent person hver gang programmet startes. Sitatene ligger i konfig\\sitater.txt, og du kan legge til egne.'],
        ['9', 'Stegknapper', 'Etter overskriften Importsteg står status: Klar, eller steget som kjører og hvor mange rader som er lest. Én knapp per del, gruppert og i rekkefølge. Gruppene har annenhver hvit og lys grå bakgrunn. Avkrysningsboksen Aktiv/Deaktivert helt til venstre slår steget av og på: bare avkryssede steg kjøres med Kjør alle aktive steg. Hold musen over en knapp for å se beskrivelse, måltabell og kilde.'],
        ['10', 'Forhåndsvis', 'Viser de første 200 radene slik de blir i Visma Business. Ingenting skrives.'],
        ['11', 'Status', 'Resultatet av siste kjøring: antall skrevet og feil. Blått betyr prøvekjøring, grønt betyr lagret, oransje betyr feil og rødt betyr at steget feilet. Har steget feil, er teksten understreket: klikk på den for å se feilene gruppert etter årsak (kapittel 10).'],
        ['12', 'Kjør alle, Avstem, Stopp, Fri Data Import og Vis feilfil', 'Kjører alle aktive steg i rekkefølge, sammenligner kildesystemet med Visma Business, stopper pågående kjøring, importerer til en valgfri tabell med eget SQL-skript (kapittel 11), eller åpner en feilfil fra mappen logg (kapittel 10).'],
        ['13', 'Aktivitetsvinduet', 'Alt som skjer, med klokkeslett. Det samme skrives til en fil i mappen logg. Kopier feil og mangler herfra og lim dem inn til Claude når noe skal rettes.'],
        ['14', 'Språk', 'Velger språk for hele programmet: norsk, svensk, dansk eller engelsk. Se under.'],
        ['15', 'Fil/SQL', 'Avkrysset henter steget data fra kildesystemet med SQL. Uten kryss hentes data fra en CSV- eller Excel-fil. Se kapittel 6. Når Fra system bare bruker filer (for eksempel M3 (fil)), står knappen <b>Velg fil</b> her i stedet.'],
        ['16', 'Se/Endre mapping', 'Åpner mappingen for steget: hvilke felt i Visma Business som hentes fra hvilke felt i kildesystemet eller importfilen. Alt kan endres og lagres. Se kapittel 11.'],
        ['17', 'Faner', 'Bytter mellom Tilkobling og utvalg (2, 3, 20 og 21) og Import (resten). Hver fane husker det du har gjort der. Aktivitetsvinduet finnes på begge fanene og viser det samme.'],
        ['18', 'Backup og gjenoppretting', 'Ta backup av VB-databasen og Gjenopprett VB-databasen. Se kapittel 7.'],
        ['19', 'Valider mapping og Last mapping på nytt', 'Sjekker mapping-filene mot databasene, eller leser dem inn på nytt etter en endring. Se kapittel 11.'],
        ['20', 'Til system', 'Systemet det konverteres til: Visma Business (SQL-instans, SQL-login, passord og VB-database) eller Visma NXT (firma-ID og tjenesteapp). Se kapittel 5.'],
        ['21', 'Knappene i Til system', 'Test tilkobling og Lagre innstillinger for Visma Business eller Visma NXT. Lagre innstillinger lagrer bare feltene i Til system. For Visma Business står også Hent land og valuta fra VB her.'],
        ['22', 'Bytt prosjekt', 'Lukker prosjektet og viser prosjektvalget, der du kan åpne, lage eller slette prosjekter. Se kapittel 3.'],
        ['23', 'Kundelogo', 'Kundens logo midt i topplinjen. Uten logo står rammen «Kundelogo her». Klikk for å hente logoen fra kundens nettsted eller velge en bildefil. Logoen gjelder bare prosjektet. Se kapittel 3.'],
    ], [6, 22, 72])
    s += [H2('Velge språk')]
    s += [P('Øverst til høyre i vinduet velger du språk: <b>Norsk</b>, <b>Svenska</b>, <b>Dansk</b> eller <b>English</b>. Hele programmet bytter språk med en gang: knapper, felt, verktøytips, dialoger, meldinger, aktivitetsvinduet og feilmeldinger. Navnene på stegene og avstemmingskontrollene byttes også.')]
    s += [liste([
        'Det du har fylt inn, prøvekjøringsvalget og status for stegene beholdes når du bytter.',
        'Linjer som allerede står i aktivitetsvinduet, blir stående på språket de ble skrevet på. Nye linjer kommer på det nye språket.',
        'Språket lagres i <font name="Mono" size="9">konfig\\innstillinger.json</font>, og programmet starter med det språket som var valgt sist.',
        'Knappen <b>Brukerveiledning (PDF)</b> åpner brukerveiledningen på valgt språk.',
    ])]

    s += H1('5  Innstillinger')
    s += [P('Fanen <b>Tilkobling og utvalg</b> har to rammer. <b>Fra system</b> er systemet det konverteres fra, og <b>Til system</b> er systemet det konverteres til. Hver ramme har en nedtrekksliste <b>System</b> og sin egen pålogging, så kildesystemet kan ligge på en annen SQL Server enn Visma Business. Hvilke felt Fra system har, avhenger av systemet: M3, M3 (fil) eller et eget Fra system (avsnittene under). Nederst i hver ramme står knappene <b>Test tilkobling</b> og <b>Lagre innstillinger</b>, som bare gjelder den rammen. Fyll inn feltene, test, og lagre hver ramme for seg. Innstillingene lagres i <font name="Mono" size="9">konfig\\innstillinger.json</font>.')]
    s += [H2('Fra system: M3')]
    s += [P('Velg <b>M3</b> i nedtrekkslisten System når data skal hentes fra M3-databasen med SQL (eller fra fil for enkelte steg med Fil/SQL). Velg <b>M3 (fil)</b> når alle steg skal hentes fra filer, se neste avsnitt.')]
    s += tabell(['Felt', 'Forklaring', 'Eksempel'], [
        ['SQL-instans', 'SQL Server-instansen der M3-databasen ligger', 'M3SRV eller SERVER\\INSTANS'],
        ['SQL-login', 'SQL Server-pålogging mot M3-databasen', 'sa'],
        ['Passord', 'Passordet til SQL-login. Vises skjult, og lagres kryptert for innlogget Windows-bruker.', '–'],
        ['M3-database', 'Databasen med M3-tabellene', 'M3BE'],
        ['M3-skjema', 'Skjemaet M3-tabellene ligger i', 'MVXJDTA'],
        ['Firma (CONO)', 'M3-firmanummer', '100'],
        ['Divisjon (DIVI)', 'M3-divisjon for regnskap og ordre', 'AAA'],
        ['Hovedbok fra år', 'Første år som hentes for hovedbok og reskontro', '2015'],
    ], [24, 40, 36])
    s += [H2('Fra system: M3 (fil) – bare filimport')]
    s += [P('Har du ikke tilgang til M3-databasen, men får uttrekk fra kunden som filer, velger du <b>M3 (fil)</b> i nedtrekkslisten System under Fra system. Valget virker med en gang; trykk <b>Lagre innstillinger</b> i rammen for å huske det. Det lagres i prosjektets innstillinger og gjelder bare det prosjektet, så andre prosjekter kan fortsatt hente fra M3 med SQL.')]
    s += [bilde('tilkobling_m3fil'), Spacer(1, 3 * mm)]
    s += [liste([
        'SQL-feltene (SQL-instans, SQL-login, passord, M3-database, M3-skjema, firma, divisjon og hovedbok fra år) og knappen <b>Test tilkobling</b> i Fra system er skjult. I stedet står teksten «Alle steg hentes fra filer (CSV eller Excel) med M3-kolonnenavn som overskrifter. Det kobles ikke til M3 med SQL.»',
        'På fanen Import har hver stegrad knappen <b>Velg fil</b> i stedet for avkrysningsboksen Fil/SQL. Filvelgeren starter i <b>Kundefiler</b> i prosjektet. Til høyre i raden står filnavnet, eller «fil: ikke valgt».',
        'Kjører eller forhåndsviser du et steg som ikke har fil, stopper programmet med meldingen «Ingen fil er valgt for «…». Trykk «Velg fil» i stegraden.»',
        'Filene må oppfylle de samme kravene som ved Fil/SQL (kapittel 6): overskriftene skal hete som M3-kolonnene i mappingen.',
        '<b>Fri Data Import</b> har bare fil som datakilde (kapittel 11).',
        'Avstemmingen sammenligner med filene. Kontroller som ikke hører til et steg, viser IKKE KONTROLLERT (kapittel 8).',
    ])]
    s += [bilde('import_m3fil'), Spacer(1, 3 * mm)]
    s += [boks('Tilbake til M3', 'Velg M3 i nedtrekkslisten og lagre, så kommer SQL-feltene, Test tilkobling og Fil/SQL tilbake. Feltene du fylte inn før, er tatt vare på.')]
    s += [H2('Fra system: eget system')]
    s += [P('Er prosjektet laget med et eget Fra system (kapittel 3), viser nedtrekkslisten System bare det systemet, og navnet står i tittelen og undertittelen.')]
    s += [P('Eksempel: prosjekt med Fra system On Property (SQL eller fil per steg).'), bilde('tilkobling_eget'), Spacer(1, 3 * mm)]
    s += [liste([
        '<b>SQL eller fil per steg</b>: feltene er SQL-instans, SQL-login, passord, <b>Database</b> og <b>Skjema</b>. Firma, divisjon og hovedbok fra år finnes bare for M3 og er skjult. <b>Test tilkobling</b> viser navnet på databasen. Hvert steg kan hente fra SQL eller fra fil med Fil/SQL, som for M3.',
        '<b>Bare fil</b>: som M3 (fil). SQL-feltene er skjult, og hver stegrad har knappen <b>Velg fil</b>.',
        '<b>Lagre som Fra system</b> lagrer kildedelen av mappingen i prosjektet (kolonnene fra kilden, spørringene, avstemmingen og kodemappingen) tilbake til systemet i <font name="Mono" size="9">FraSystemer</font>, så neste prosjekt får den med seg.',
        'Navnet på systemet står i stedet for «M3» i hele programmet, også i Se/Endre mapping og i avstemmingen.',
    ])]
    s += [P('Fanen Import med On Property som eksempel. Knappen heter <b>Avstem On Property mot Visma Business</b>.'), bilde('import_eget'), Spacer(1, 3 * mm)]
    s += [H2('Til system: Visma Business')]
    s += tabell(['Felt', 'Forklaring', 'Eksempel'], [
        ['SQL-instans', 'SQL Server-instansen der Visma Business-databasen ligger', 'localhost eller SERVER\\INSTANS'],
        ['SQL-login', 'SQL Server-pålogging mot Visma Business-databasen', 'sa'],
        ['Passord', 'Passordet til SQL-login. Vises skjult, og lagres kryptert for innlogget Windows-bruker.', '–'],
        ['VB-database', 'Den tomme firmadatabasen i Visma Business', 'F0001'],
    ], [24, 40, 36])
    s += [boks('Oppgradert fra en eldre versjon', 'Før versjon 1.57 brukte M3 og Visma Business samme SQL-instans, login og passord. Første gang du starter den nye versjonen, får Fra system de samme verdiene som Til system, så alt virker som før. Endre dem hvis M3 ligger på en annen server.')]
    s += [H2('Til system: Visma NXT')]
    s += [P('Velg <b>Visma NXT</b> i nedtrekkslisten under Til system. Da byttes feltene ut med tilkoblingen til et firma i Visma Business NXT. NXT har ingen SQL-tilgang: programmet kobler til GraphQL-API-et og logger på som en <b>tjenesteapp</b> (client credentials) i Visma Connect.')]
    s += [bilde('tilkobling_nxt'), Spacer(1, 3 * mm)]
    s += tabell(['Felt', 'Forklaring', 'Eksempel'], [
        ['Firma-ID', 'Visma.net-ID-en til firmaet i Business NXT. Står i Visma.net Admin og i Business NXT.', '9112233'],
        ['ISV-bruker', 'Klient-ID-en til tjenesteappen fra Visma Developer Portal. Samme navn som brukeren i Business NXT.', 'isv_kf'],
        ['Klienthemmelighet', 'Hemmeligheten til tjenesteappen. Vises skjult, og lagres kryptert for innlogget Windows-bruker.', '–'],
    ], [24, 52, 24])
    s += [liste([
        'Registrer tjenesteappen i Visma Developer Portal, lag klient-ID og klienthemmelighet under Credentials, og legg til integrasjonen <b>Business NXT GraphQL Service API</b>. Visma må godkjenne den. Se kapittel 16 for en fullstendig fremgangsmåte.',
        'I Business NXT legges klient-ID-en inn som bruker med «Connect application», og brukeren gis tilgang til firmaet i tabellen <b>Connect Application Access</b>.',
        'Fyll inn feltene, trykk <b>Test tilkobling</b> og så <b>Lagre innstillinger</b> i rammen Til system. Testen henter token fra Visma Connect og leser kontoplanen i firmaet. OK viser antall kontoer.',
    ], True)]
    s += [H2('Import til Visma NXT')]
    s += [P('Når Til system er Visma NXT, viser fanen Import de samme stegene som for Visma Business: kontoplan, kunder, leverandører, lagre, artikler, lagerbeholdning, kunde- og innkjøpsordre med linjer, hovedbok og reskontro. En grønn linje øverst viser firma-ID-en. Knappene for databasetriggere, backup, gjenoppretting, avstemming og Fri Data Import finnes bare for Visma Business og er skjult.')]
    s += [liste([
        '<b>Samme mapping som for Visma Business.</b> Programmet slår opp feltnavnene i NXT selv (datamodellen i NXT kobler SQL-navnene, f.eks. CustNo, til feltene i API-et, f.eks. customerNo). Kolonner som ikke finnes i NXT, eller som NXT tildeler selv (aktørnummeret), sendes ikke og listes i aktivitetsvinduet.',
        '<b>Valider mapping</b> viser hvilke felt som sendes til NXT for hvert steg, og om kildekolonnene finnes. Kjør den først.',
        '<b>Forhåndsvis</b> viser radene slik de sendes til NXT, med feltnavnene i NXT.',
        '<b>Prøvekjøring sender ingenting.</b> NXT kan ikke rulle tilbake, så prøvekjøringen leser og kontrollerer alle radene (kodemapping, tall og nøkler) og viser hvor mange som ville blitt sendt. Feil havner i feilfilen som vanlig.',
        '<b>Skarp kjøring</b> sender radene i porsjoner på 100. Rader som NXT avviser, skrives til feilfilen med meldingen fra NXT. De andre lagres. Rader som finnes fra før (samme kontonummer, kundenummer, leverandørnummer eller artikkelnummer), hoppes over, så steget kan kjøres på nytt etter at feilene er rettet.',
        '<b>Ordrenummer tildeles av NXT.</b> Kjør ordrehodet før ordrelinjene. Nummeret NXT gir hver ordre, lagres i <font name="Mono" size="9">kodemapping\\nummerkart_nxt_kundeordre.csv</font> (og <font name="Mono" size="9">_innkjop</font>), og linjene kobles til riktig ordre med det. Ordre som står i filen, er sendt før og hoppes over.',
        '<b>Hovedbok og reskontro</b> skrives rett i transaksjonstabellene i NXT, som i Visma Business, og bare når tabellen er tom. Regenerer saldoene i NXT etterpå (kapittel 9).',
        '<b>Slett i NXT</b> (rød knapp i stegraden) sletter radene som siste skarpe kjøring av steget laget – ikke noe annet. Programmet husker primærnøkkelen til hver rad det lager (<font name="Mono" size="9">logg\\nxt_siste_&lt;steg&gt;.json</font>), og en ny skarp kjøring erstatter listen. Du må bekrefte før noe slettes, og med Prøvekjøring vises bare antallet. Slett i motsatt rekkefølge av importen: linjer før hode, reskontro og hovedbok før kunder og kontoplan. Slettede ordre fjernes fra nummerkartet, så de kan importeres på nytt.',
    ])]
    s += [boks('Viktig', 'NXT har ingen tilbakerulling: det som er sendt, blir liggende – også om du stopper kjøringen. Det siste en skarp kjøring av et steg laget, kan slettes igjen med «Slett i NXT». Kjør prøvekjøring først, og kjør gjerne mot et testfirma før produksjonsfirmaet.', ORANSJE, RODLYS)]
    s += [bilde('import_nxt'), Spacer(1, 3 * mm)]
    s += [boks('Passord', 'Passordene og klienthemmeligheten lagres kryptert med Windows (DPAPI) og kan bare leses av samme Windows-bruker på samme maskin. Logger du på som en annen bruker, må de skrives inn på nytt.')]
    s += [H2('Slik finner du verdiene')]
    s += [P('Vet du ikke hva du skal fylle inn, kan du finne det selv i SQL Server Management Studio, eller spørre kundens IT.')]
    s += [liste([
        '<b>SQL-instans:</b> Navnet du logger inn med i Management Studio. Er SQL Server installert på samme maskin, holder det ofte med <font name="Mono" size="9">localhost</font>.',
        '<b>Databasene:</b> Ligger under Databases i Management Studio. Firmadatabasen i Visma Business heter vanligvis F og firmanummeret, for eksempel F0001.',
        '<b>Firma og divisjon (M3):</b> Kjør spørringen under mot M3-databasen. Den viser hvilke firma og divisjoner som har kunder.',
    ])]
    s += [kode('SELECT OKCONO, OKDIVI, COUNT(*) AS Antall FROM MVXJDTA.OCUSMA GROUP BY OKCONO, OKDIVI')]
    s += [boks('Råd om pålogging', 'Fra system og Til system har hver sin SQL-login. Login sa virker alltid, men egne logins for migreringen er ryddigere: kildesystemet trenger bare lesetilgang, Visma Business trenger skrivetilgang, og sysadmin hvis du skal ta backup og gjenopprette fra programmet. Lagre innstillingene i en ramme først når Test tilkobling i den rammen viser OK.')]
    s += [H2('Innstillinger som bare finnes i filen')]
    s += tabell(['Innstilling', 'Forklaring'], [
        ['Batchstorrelse', 'Antall rader som skrives om gangen. Standard 5000.'],
        ['KommandoTimeoutSek', 'Hvor lenge en spørring får kjøre før den avbrytes. Standard 3600 sekunder. Øk den for svært store hovedbøker.'],
        ['BackupMappe', 'Mappen på SQL-serveren der backup lagres når SQL Server ikke kjører på denne maskinen (ellers brukes mappen Backup i prosjektet). Den opprettes automatisk hvis den mangler. La den stå tom for å bruke SQL Servers standard backupmappe.'],
        ['Nummerserier', 'Startnummer for nye kunde-, leverandør-, lager- og ordrenumre. Se kapittel 11.'],
        ['StegKilder', 'Om hvert steg henter fra kildesystemet med SQL eller fra fil, og hvilken fil. Settes med avkrysningsboksen Fil/SQL i vinduet, eller med knappen Velg fil når Fra system bare bruker filer. Se kapittel 5 og 6.'],
        ['Sprak', 'Språket programmet bruker: no, sv, da eller en. Settes med språkvalget øverst til høyre i vinduet.'],
    ], [28, 72])

    s += [PageBreak()] + H1('6  Arbeidsflyt steg for steg')
    s += [P('Følg denne rekkefølgen. Gjør hele løpet i et testfirma først, og gjenta det i produksjon når testen er godkjent.', 'lead')]
    s += [liste([
        '<b>Ta backup av VB-databasen.</b> Gir et punkt å gå tilbake til.',
        '<b>Test tilkobling</b> i Fra system og i Til system. Loggen skal vise OK for både kildesystemet og Visma Business (for M3 også antall kunder i firmaet). Henter Fra system bare fra filer, er det ingenting å teste der.',
        '<b>Valider mapping.</b> Programmet sjekker at alle tabeller og kolonner finnes i begge databasene, og at kodemapping-filene er på plass. Rett alt som meldes som FEIL, og trykk <b>Last mapping på nytt</b>.',
        '<b>Forhåndsvis</b> hvert steg. Se gjennom kolonnen _Feil og kontroller at verdiene ser riktige ut.',
        '<b>Prøvekjør</b> hvert steg med Prøvekjøring krysset av. Du får antall rader og feil uten at noe lagres.',
        '<b>Kjør skarpt i rekkefølge.</b> Fjern krysset for Prøvekjøring og kjør stegene ovenfra og ned, eller bruk <b>Kjør alle aktive steg</b>. Bekreft når programmet spør.',
        '<b>Avstem kildesystemet mot Visma Business.</b> Knappen har navnet på Fra system, for eksempel Avstem M3 mot Visma Business. Alle kontrollpunkter skal vise OK. Se kapittel 8.',
        '<b>Regenerer saldoer i Visma Business.</b> Se kapittel 9.',
        '<b>Kontroller i Visma Business.</b> Kontroller saldobalanse per år, åpne poster, ordre og lager, og få kunden til å godkjenne.',
    ], True)]
    s += [H2('Hva du ser etter i hvert trinn')]
    s += tabell(['Trinn', 'Bra resultat', 'Hvis ikke'], [
        ['Test tilkobling', 'OK for kildesystemet (for M3 med antall kunder i firmaet), og OK for Visma Business', 'Sjekk instans, database, login og passord. Er antall kunder 0 i M3, er firma (CONO) feil.'],
        ['Valider mapping', 'Ingen linjer med FEIL. Advarsler (ADVAR) bør leses, men stopper ikke.', 'Rett mapping-filen eller kodemappingen, trykk Last mapping på nytt og valider igjen.'],
        ['Forhåndsvis', 'Verdiene ser riktige ut, og kolonnen _Feil er tom', 'Les feilen i _Feil. Den sier hvilket felt og hvilken verdi som er problemet.'],
        ['Prøvekjøring', 'Status viser antall skrevet og 0 feil, i blått', 'Klikk på statusen og se feilene gruppert etter årsak (kapittel 10). Rett, og prøvekjør igjen.'],
        ['Skarp kjøring', 'Samme antall som prøvekjøringen, nå i grønt', 'Ved feil er resten av steget lagret. Rett årsaken og kjør steget på nytt; rader som finnes, hoppes over.'],
        ['Avstemming', 'OK på alle kontrollpunkter', 'Se kapittel 8 om vanlige årsaker til avvik.'],
    ], [18, 38, 44])
    s += [boks('Råd', 'Ta ett steg om gangen første gang: forhåndsvis, prøvekjør og se på resultatet før du går videre. Når alle steg går feilfritt i prøvekjøring, kan du bruke Kjør alle aktive steg. Kopier gjerne feilmeldinger fra aktivitetsvinduet til Claude hvis du står fast.')]
    s += [H2('Anbefalt løp fra test til produksjon')]
    s += tabell(['Når', 'Hva', 'Hvor'], [
        ['1–3 uker før', 'Full testmigrering: alle steg, avstemming og kontroll sammen med kunden. Rett mapping og kodemapping til alt går feilfritt.', 'Testfirma'],
        ['Noen dager før', 'Ny testmigrering med ferske data, for å fange opp nye koder og nye kunder. Noter hvor lang tid hver del tar.', 'Testfirma'],
        ['Overgangsdagen', 'Kildesystemet fryses. Backup av den tomme produksjonsdatabasen, skarp kjøring av alle steg, avstemming og regenerering av saldoer.', 'Produksjon'],
        ['Etterpå', 'Kunden kontrollerer og godkjenner. Logg, feilfiler og avstemming arkiveres.', 'Produksjon'],
    ], [18, 64, 18])
    s += [H2('Velge hvilke steg som kjøres')]
    s += [P('Foran hver stegknapp er det en avkrysningsboks, <b>Aktiv/Deaktivert</b>. Fjern krysset for steg som ikke skal være med for denne kunden, for eksempel innkjøpsordre. Steget blir grått og hoppes over i <b>Kjør alle aktive steg</b>. Valget lagres i mapping-filen for steget og huskes til neste gang.')]
    s += [H2('Hente data fra fil i stedet for SQL')]
    s += [P('Avkrysningsboksen <b>Fil/SQL</b> foran hver stegknapp velger hvor steget henter data fra. Avkrysset (standard) leses kildesystemet med SQL. Uten kryss leses en CSV- eller Excel-fil, for eksempel et uttrekk kunden har laget, eller en fil som er rettet for hånd.')]
    s += [liste([
        'Fjern krysset for <b>Fil/SQL</b>. Et filvindu åpnes.',
        'Velg filen (.csv, .txt, .xlsx eller .xlsb). Forrige fil for steget er valgt på forhånd.',
        'Statusfeltet til høyre viser filnavnet. Valget og filen lagres i <font name="Mono" size="9">konfig\\innstillinger.json</font> og huskes til neste gang.',
        'Kryss av igjen for å gå tilbake til SQL. Filen huskes, så den foreslås hvis du fjerner krysset på nytt. Slik bytter du også til en annen fil.',
    ], True)]
    s += tabell(['Krav til filen', 'Forklaring'], [
        ['Overskrifter', 'Første rad er overskrifter, og de må hete som kildekolonnene i mapping-filen for steget (for M3 for eksempel OKCUNO, OKCUNM). Store og små bokstaver spiller ingen rolle. Ekstra kolonner ignoreres. Er første rad informasjon (for eksempel en tittel fra eksporten), hoppes den over, og overskriftene hentes fra raden under. Aktivitetsvinduet viser hvilken rad som er brukt.'],
        ['CSV', 'Semikolon, komma eller tabulator, oppdages automatisk. Tekst med skilletegn eller linjeskift settes i anførselstegn. UTF-8 eller ANSI (Windows-1252), som Excel lagrer.'],
        ['Excel', '.xlsx, .xlsm og .xlsb (Excel binær arbeidsbok, vanlig for store eksporter). Første ark leses. Formler gir verdien som sist ble beregnet i Excel. Programmet ser på innholdet i filen, ikke bare filendelsen. Det gamle .xls-formatet og passordbeskyttede filer støttes ikke: lagre dem som .xlsx, .xlsb eller CSV uten passord. Kolonner som har verdier, men ingen overskrift, leses ikke; aktivitetsvinduet viser en advarsel med kolonnebokstaven.'],
        ['Kolonner som mangler', 'Mangler en kolonne fra mappingen i filen, stopper steget. Er <font name="Mono" size="9">"HoppOverManglendeKolonner": true</font> satt i mapping-filen, hoppes slike felt over i stedet (med advarsel), og feltet får 0 eller tom tekst. En nøkkelkolonne som mangler, stopper alltid.'],
        ['Verdier', 'Leses som tekst og går gjennom de samme transformasjonene og kodemappingene som data hentet med SQL. Datoer må ha formen transformasjonene i mappingen venter (for M3 tall på formen yyyymmdd).'],
        ['Store filer', 'Filen leses rad for rad, så også svært store uttrekk, for eksempel hele hovedboken, kan importeres. Excel har en grense på drøyt 1 million rader per ark; bruk CSV for større uttrekk.'],
        ['Avstemming', 'Avstemmingen sammenligner med filen for steg som er importert fra fil. Se kapittel 8.'],
        ['Utvalg', 'Hele filen importeres. Filteret i KildeSql (firma, divisjon, år, status) gjelder ikke, og radene leses i filens rekkefølge.'],
    ], [22, 78])
    s += [boks('Lukk filen i Excel', 'Er filen åpen i Excel, kan den være låst. Lagre og lukk den før du forhåndsviser eller kjører steget. Forhåndsvis, Valider mapping og prøvekjøring virker på samme måte som med SQL.')]
    s += [boks('Rekkefølgen betyr noe', 'Kunder og leverandører må kjøres skarpt før ordre og reskontro. Lagre må kjøres skarpt før lagerbeholdning og ordrelinjer. Grunnen er at senere steg bruker nummerkartene som lages i de første stegene.')]
    s += [boks('Bare filer', 'Bruker Fra system bare filer, for eksempel <b>M3 (fil)</b> (kapittel 5), finnes ikke Fil/SQL. Da har hver stegrad knappen <b>Velg fil</b>, og alle steg hentes fra filer. Mangler et steg fil, kommer meldingen «Ingen fil er valgt for «…». Trykk «Velg fil» i stegraden.»')]
    s += [H2('Flere filer i ett steg')]
    s += [P('Et steg kan hente fra flere filer som kobles sammen på en nøkkel, for eksempel artikler fra MITMAS og salgsenheten fra MITAUN, koblet på artikkelnummeret (MMITNO i MITMAS og MUITNO i MITAUN).')]
    s += [liste([
        'Trykk <b>Velg fil</b> (eller fjern krysset for Fil/SQL) og merk alle filene i filvelgeren med Ctrl.',
        'I vinduet som kommer, velger du <b>Hovedfil</b>: hver rad i den blir én rad i Visma Business. De andre filene er tilleggsfiler.',
        'Velg <b>nøkkelen</b> for hver fil. Nøkkelen i tilleggsfilene foreslås fra hovedfilen (samme navn, eller samme felt med en annen forstavelse, som MMITNO → MUITNO).',
        'Skriv eventuelt et <b>filter</b> for tilleggsfilene, for eksempel <font name="Mono" size="9">MUAUTY=1</font>. Flere vilkår skilles med semikolon, og alle må passe.',
    ], True)]
    s += [P('For hver rad i hovedfilen brukes den første raden i tilleggsfilen med samme nøkkel som passer filteret. Uten treff blir feltene fra tilleggsfilen tomme, og raden beholdes. Aktivitetsvinduet viser hvor mange rader som er lest og passet filteret, og hvor mange rader som var uten treff. Alle filene må ha overskrifter. I Se/Endre mapping får hver fil sin egen Importfil-kolonne (kapittel 11).')]
    s += [boks('Avstemming', 'Avstemmingen mot fil bruker bare hovedfilen.')]

    s += H1('7  Prøvekjøring og skarp kjøring')
    s += [liste([
        '<b>Én transaksjon per steg.</b> Hvert steg kjøres i én databasetransaksjon. Feiler noe, eller du trykker <b>Stopp</b>, rulles hele steget tilbake og ingenting er lagret.',
        '<b>Prøvekjøring</b> skriver alt og ruller tilbake til slutt. Nummerkartene lagres ikke.',
        '<b>Skarp kjøring</b> ber deg bekrefte og viser hvilken database som skrives til.',
        '<b>Rader med feil</b> hoppes over og skrives til en CSV-fil i mappen logg. Resten av steget lagres. Statusen viser antall feil i oransje. Klikk på den for å se feilene (kapittel 10).',
        '<b>Grunndata og ordre</b> hopper over rader som finnes fra før, for eksempel samme kundenummer. Du kan kjøre dem på nytt for å få med rader som feilet.',
        '<b>Hovedbok og reskontro</b> kjøres bare når måltabellen er tom. Det hindrer dobbel import av historikk. Må de kjøres på nytt, gjenoppretter du backup og sletter nummerkartene.',
    ])]

    s += [H2('Når bruker du hva')]
    s += [liste([
        '<b>Prøvekjøring</b> bruker du så lenge du retter feil og vil se resultatet. Den kan kjøres så mange ganger du vil, også i produksjonsdatabasen, fordi ingenting lagres.',
        '<b>Skarp kjøring</b> bruker du når prøvekjøringen er feilfri. Ta backup rett før. Teksten Prøvekjøring blir rød når krysset er fjernet, som en påminnelse om at data nå lagres.',
        '<b>Databasetriggere</b> lar du normalt stå av. Importen går mye raskere uten, og Visma Business bygger saldoene når du regenererer dem etterpå (kapittel 9).',
    ])]
    s += [boks('Råd', 'Ta backup før hvert skarpe steg som er vanskelig å gjøre om, særlig hovedbok og reskontro. Noter hvilken backupfil som ble tatt før hvilket steg, så er det lett å velge riktig fil hvis du må gå tilbake.')]
    s += [boks('Backup i prosjektet', 'Hvert prosjekt har mappen <font name="Mono" size="9">Backup</font>. Når SQL Server kjører på samme maskin som programmet, lagrer <b>Ta backup av VB-databasen</b> backupen der, og <b>Gjenopprett VB-databasen</b> åpner filvinduet der. Programmet gir SQL Server-tjenesten skrivetilgang til mappen. Ligger SQL Server på en annen maskin, brukes BackupMappe på SQL-serveren som før, og aktivitetsvinduet sier fra.')]
    s += [H2('Gjenopprette VB-databasen fra backup')]
    s += [P('Med <b>Gjenopprett VB-databasen</b> setter du Visma Business-databasen tilbake til en tidligere backup, for eksempel den tomme databasen før en skarp kjøring som må gjøres om.')]
    s += [liste([
        'Trykk <b>Gjenopprett VB-databasen</b>. Et filvindu åpnes i backupmappen.',
        'Velg backupfilen. Navnet viser database, dato og klokkeslett, for eksempel <font name="Mono" size="9">F0001_20261025___095756.bak</font>.',
        'Kontroller i bekreftelsesvinduet når backupen er tatt, hvilken database den er tatt av, og hvilken database som overskrives.',
        'La <b>Ta backup av nåværende database først</b> stå avkrysset hvis du vil kunne angre.',
        'Skriv databasenavnet for å bekrefte, og trykk <b>Gjenopprett</b>.',
    ], True)]
    s += [bilde('gjenopprett', 100 * mm), Spacer(1, 3 * mm)]
    s += [boks('Overskriver databasen', 'Alle som er koblet til databasen, også brukere i Visma Business, kobles fra med en gang, og arbeid som ikke er lagret rulles tilbake. Hele databasen erstattes med innholdet i backupen. Avtal tidspunktet med kunden hvis databasen er i bruk.', ORANSJE, RODLYS)]

    s += [PageBreak()] + H1('8  Avstemming')
    s += [P('Trykk <b>Avstem … mot Visma Business</b>. Knappen har navnet på Fra system, for eksempel Avstem M3 mot Visma Business. Et vindu viser hvert kontrollpunkt med kilden (kildesystemet eller fil), verdien i kilden, verdien i Visma Business og differansen (Visma Business minus kilden). Status er OK når differansen er innenfor toleransen, og AVVIK ellers. Trykk <b>Eksporter CSV</b> for å legge resultatet ved migreringsdokumentasjonen.')]
    s += tabell(['Kontroll', 'Hva sammenlignes'], [
        ['Antall kunder, leverandører og artikler', 'Antall i kilden mot antall i Visma Business'],
        ['Lagerbeholdning', 'Sum antall på lager'],
        ['Hovedbok per år', 'Antall posteringer og sum debet per regnskapsår'],
        ['Hovedbok per konto', 'Saldo per konto for hele den importerte perioden'],
        ['Kundereskontro og leverandørreskontro', 'Saldo, og sum åpne poster for kunder'],
        ['Åpne ordrelinjer', 'Sum restantall for kundeordre og innkjøp'],
    ], [38, 62])
    s += [H2('Avstemming mot fil')]
    s += [P('Er et steg importert fra fil (Fil/SQL uten kryss), avstemmes kontrollene for det steget mot filen i stedet for mot kildesystemet. Kolonnen <b>Kilde</b> viser navnet på Fra system (for eksempel M3) eller filnavnet. Programmet summerer filen på samme måte som spørringen mot kildesystemet, for eksempel antall rader, sum beløp per år eller saldo per konto. Hvilken kolonne i filen som brukes, står i <font name="Mono" size="9">mapping\\avstemming.json</font> (Steg, FilVerdi og FilNokkel).')]
    s += [P('Står det <b>IKKE KONTROLLERT</b>, er steget importert fra fil, men kontrollen vet ikke hvilken kolonne i filen den skal summere. Legg til FilVerdi for kontrollen. <b>Valider mapping</b> sjekker også at kolonnene som avstemmingen bruker, finnes i filen.')]
    s += [H2('Når avstemmingen viser AVVIK')]
    s += [P('Et avvik betyr at tallene ikke stemmer mellom kilden og Visma Business. Finn årsaken før du går videre. Disse årsakene er de vanligste:')]
    s += tabell(['Avvik', 'Vanlig årsak', 'Hva du gjør'], [
        ['Færre rader i Visma Business', 'Rader feilet og ligger i feilfilen, eller steget er ikke kjørt skarpt', 'Se statusen og feilfilen for steget. Rett og kjør steget på nytt.'],
        ['Flere rader i Visma Business', 'Data fantes i databasen fra før, for eksempel fra en tidligere kjøring', 'Gjenopprett backupen av den tomme databasen og kjør på nytt.'],
        ['Sum per år stemmer ikke', 'Fra-året er endret, eller posteringer i kildesystemet er registrert etter uttrekket', 'Sjekk Hovedbok fra år (M3), og om kildesystemet var frosset.'],
        ['Saldo per konto stemmer ikke', 'Kontoer er slått sammen eller oversatt i kodemappingen', 'Sjekk om det er tilsiktet. Dokumenter forklaringen hvis avviket er riktig.'],
        ['IKKE KONTROLLERT', 'Steget er importert fra fil, og kontrollen mangler FilVerdi', 'Se avsnittet over.'],
        ['IKKE KONTROLLERT (bare fil)', 'Fra system bruker bare filer (for eksempel M3 (fil)), og kontrollen hører ikke til noe steg (Steg mangler i avstemming.json)', 'Legg til Steg og FilVerdi for kontrollen, eller se bort fra den.'],
    ], [24, 40, 36])
    s += [boks('Revisor', 'Avstemmingen, loggfilen og eventuelle feilfiler er dokumentasjonen på at migreringen er fullstendig og korrekt. Ta vare på dem sammen med kundens godkjenning.')]

    s += H1('9  Etter importen i Visma Business')
    s += [P('Konverteringsfabrikken skriver transaksjonene direkte i tabellene. Saldotabellene i Visma Business (AcBal, CustCurBal og SupCurBal) bygges derfor ikke automatisk. Gjør dette i Visma Business:')]
    s += [liste([
        'Kjør <b>Regenerer regnskapssaldoer</b> (behandling 196) fra første importerte år og periode. Behandlingen krever systemadministrator.',
        'Kjør <b>Regenerer lagersaldoer</b> (behandling 244).',
        'Ta ut saldobalanse per år, og sammenlign med kildesystemet.',
        'Kontroller åpne poster i kunde- og leverandørreskontro mot kildesystemet per overgangsdato.',
        'Kontroller noen ordre og artikler stikkprøvevis sammen med kunden.',
    ], True)]

    s += [PageBreak()] + H1('10  Logg og feilfiler')
    s += [P('Hver økt får en loggfil i mappen <i>logg</i> med navnet KF_dato_klokkeslett.log. Rader som feiler, skrives til feil_steg_dato_klokkeslett.csv.')]
    s += [H2('Se feilene i programmet')]
    s += [P('Når et steg har feil, er statusen til høyre for stegknappen understreket, for eksempel «134 458 skrevet, 38 feil». Klikk på den, så åpnes feilvinduet. Med knappen <b>Vis feilfil</b> åpner du en hvilken som helst feilfil fra mappen logg, også fra tidligere kjøringer og fra versjoner før 1.33.')]
    s += [bilde('feilvindu'), Spacer(1, 3 * mm)]
    s += [liste([
        '<b>Årsaker</b> (øverst): én linje per feil, med flest rader først. Mange like feil blir slik til en kort liste. Kolonnen <b>Felt</b> viser mapping-linjen som feilet (felt i kilden → felt i Visma Business), og <b>Hva du kan gjøre</b> foreslår et tiltak. Mangler en kode i kodemappingen, står det hvilken verdi og hvilken fil.',
        '<b>Rader</b> (nederst): radene som feilet, med radnummer, nøkkel, feil og felt, og deretter alle feltene fra kilden i egne kolonner. Feltene som er mappet, står først.',
        'Klikk på en årsak for å se bare radene med den årsaken. <b>Vis alle rader</b> viser alle igjen.',
        '<b>Åpne i Excel</b> åpner feilfilen.',
    ])]
    s += [H2('Feilfilen')]
    s += [P('Feilfilen er en CSV-fil med semikolon som skilletegn. Den har disse kolonnene (de fire første overskriftene står på språket som var valgt):')]
    s += tabell(['Kolonne', 'Innhold'], [
        ['Rad', 'Radnummeret i kilden (spørringen mot kildesystemet eller importfilen)'],
        ['Nøkkel', 'Nøkkelen til raden, for eksempel kundenummeret. Feiler raden før nøkkelen i Visma Business er laget, står feltet i kilden og verdien, for eksempel OKCUNO=10023 fra M3.'],
        ['Feil', 'Hva som var galt, for eksempel en kode som mangler i kodemappingen'],
        ['Felt', 'Mapping-linjen som feilet, for eksempel OKCSCD → CountryNo'],
        ['Kildekolonnene', 'Én kolonne per felt i kilden, med kolonnenavnet i kilden som overskrift'],
    ], [20, 80])
    s += [P('Rett årsaken, enten i kodemappingen eller i kildesystemet. Kjør deretter steget på nytt. For grunndata og ordre hoppes rader som allerede er lagret, over.')]
    s += [H2('Eksempel: landkoder som mangler')]
    s += [P('Den vanligste mangelen er en kode som ikke finnes i kodemappingen. Fra versjon 1.97 stopper ikke raden av det: verdien blir <b>999</b> (eller verdien på linjen <font name="Mono" size="9">*</font> hvis filen har en slik linje), og aktivitetsvinduet viser én advarsel per kodemapping-fil etter kjøring og Forhåndsvis, for eksempel «38 rader har verdier som ikke finnes i kodemapping land.csv, og fikk 999: IT (17), ES (9), PL (7) …». 999 må finnes i måltabellen i Visma Business der feltet er et oppslag (land, valuta, prisgruppe). Slik legger du inn kodene som mangler:')]
    s += [liste([
        'Kjør <b>Forhåndsvis</b> eller en prøvekjøring, og les advarselen i aktivitetsvinduet. Den viser hvilke verdier som mangler, med antall rader.',
        'Åpne <font name="Mono" size="9">kodemapping\\land.csv</font> i Notisblokk eller Excel.',
        'Legg til en linje per kode som mangler, med koden fra kildesystemet og landnummeret i Visma Business, for eksempel <font name="Mono" size="9">IT;380</font>. Sjekk at numrene finnes i Visma Business (landtabellen, Ctry).',
        'Lagre filen, og lukk den hvis den er åpen i Excel.',
        'Kjør steget på nytt med prøvekjøring, og se at advarselen er borte. Kjør deretter skarpt.',
    ], True)]
    s += [boks('Allerede kjørt skarpt?', 'Er raden lagret med 999, hopper en ny kjøring over den, fordi nøkkelen finnes. Gjenopprett backupen og kjør steget på nytt, eller rett feltet i Visma Business.')]
    s += [boks('Land og valuta fra Visma Business', 'Knappen <b>Hent land og valuta fra VB</b> nederst i rammen Til system leser tabellene Land (Ctry) og Valuta (Cur) i Visma Business-databasen og skriver alle kodene til <font name="Mono" size="9">land.csv</font> og <font name="Mono" size="9">valuta.csv</font>. Koden fra kildesystemet er ISO-koden (for eksempel NO og NOK), og verdien er nummeret i Visma Business. Koder som ikke finnes i Visma Business, for eksempel den tomme koden, beholdes. Databasen endres ikke, og de gamle filene lagres som .bak. Aktivitetsvinduet viser hvilke numre som er endret.')]
    s += [boks('Rette i filen og importere den', 'Fordi feltene fra kilden har sine egne kolonner, kan du rette verdiene i feilfilen i Excel, lagre den og bruke den som importfil for steget med Fil/SQL (kapittel 6). Bare radene i filen importeres. Sett steget tilbake til SQL etterpå.')]

    s += H1('11  Tilpasse mapping')
    s += [P('Hvert steg er en JSON-fil i mappen <i>mapping</i>. Knappene lages automatisk fra filene. Etter en endring trykker du <b>Last mapping på nytt</b> og <b>Valider mapping</b>.')]
    s += [H2('Se og endre mapping i vinduet')]
    s += [P('Knappen <b>Se/Endre mapping</b> til høyre for hver stegknapp åpner mappingen for steget i et eget vindu. Du trenger ikke åpne JSON-filen.')]
    s += [bilde('mapping'), Spacer(1, 3 * mm)]
    s += [liste([
        '<b>Navn i Visma Business</b>: feltnavnet slik brukerne ser det i Visma Business, på språket som er valgt i Konverteringsfabrikken (for eksempel Kundenr for CustNo). Kolonnen fylles ut av programmet og kan ikke endres. Navnene ligger i <font name="Mono" size="9">konfig\\vb_feltnavn.csv</font> og er hentet fra Visma Business-dokumentasjonen. Står den tom, er feltet ikke med i listen ennå.',
        '<b>Visma Business</b>: feltet (SQL-navnet) i måltabellen, for eksempel Nm eller CustNo.',
        '<b>Kildekolonnen</b> (overskriften er navnet på Fra system, for eksempel M3): kolonnen i kildesystemet som verdien hentes fra, for eksempel OKCUNM i M3. Henter steget fra fil (Fil/SQL uten kryss), heter kolonnen <b>Importfil</b> med filnavnet, og navnet må være en overskrift i filen. Skriv <font name="Mono" size="9">#max</font> for fortløpende nummer fra høyeste eksisterende.',
        '<b>Flere felt til ett tekstfelt</b>: skriv feltene med # mellom, for eksempel <font name="Mono" size="9">OKCUA1#OKCUA2</font>. Verdiene slås sammen med ett mellomrom, og tomme felt hoppes over. Det er bare lov til tekstfelt i Visma Business; til tall og datoer stoppes det ved lagring, i Valider mapping og før kjøring.',
        '<b>Henter steget fra flere filer</b> (kapittel 6), har hver fil sin egen kolonne: Importfil 1 (hovedfilen), Importfil 2 og så videre. Fyll ut bare én Importfil-kolonne per linje.',
        '<b>Fast verdi</b>: en verdi som skrives til feltet på alle rader, i stedet for verdien fra kildekolonnen, for eksempel 1. Den brukes som den er, uten transformasjon, så skriv den slik den skal stå i Visma Business. Kildefeltet og transformasjonen blir grå og tas vare på, så de brukes igjen hvis du tømmer Fast verdi.',
        '<b>Transformasjon</b>: hvordan verdien behandles på veien, for eksempel <font name="Mono" size="9">trim|lookup:land</font>. Tom betyr at verdien kopieres som den er. Se tabellen under.',
        '<b>Alle feltene i måltabellen</b> står i mappingen. Linjer uten kildefelt og fast verdi er grå: det er felt i Visma Business som ikke er mappet, og de importeres ikke. Fyll inn et felt i kilden eller en fast verdi for å ta feltet med.',
        'Nederst står det alltid fem ledige linjer for nye felt. Fylles de, kommer det nye ledige linjer.',
        'Tøm alle feltene på en linje, eller merk linjen og trykk Delete, for å fjerne mappingen av feltet.',
        'Under tabellen står spørringen mot kildesystemet (KildeSql). Nye kildekolonner legges inn i SELECT automatisk når du lagrer, med riktig tabellforkortelse (for eksempel m.IDCUA3) når spørringen har flere tabeller. Kolonnen må finnes i en av tabellene i spørringen. Et felt fra en annen tabell i kildesystemet krever en JOIN, som må skrives for hånd. Programmet varsler om kolonner det ikke kan plassere sikkert, og om kolonner som mangler i importfilen.',
        'Trykk <b>Lagre</b>. Mappingen lagres i mapping-filen for steget og brukes med en gang. Kjør <b>Valider mapping</b> etterpå.'
    ])]
    s += [H2('Eksempel: legge til et felt')]
    s += [P('Kunden vil ha med adresselinje 3 på kundene. Slik gjør du det:')]
    s += [liste([
        'Trykk <b>Se/Endre mapping</b> på steget Importer kunder.',
        'Skriv Visma Business-feltet i en ledig linje nederst, og kildekolonnen ved siden av (i M3 for eksempel OKCUA3). Kolonnen Navn i Visma Business viser feltnavnet, så du ser at du har valgt riktig felt.',
        'Skriv <font name="Mono" size="9">trim</font> i Transformasjon for å fjerne mellomrom.',
        'Trykk <b>Lagre</b>. Kildekolonnen legges inn i spørringen automatisk.',
        'Trykk <b>Valider mapping</b>, og deretter <b>Forhåndsvis</b> for å se at verdiene kommer med.',
    ], True)]
    s += [boks('Råd', 'Endre mappingen i testfirmaet først, og ta vare på mapping-filene som ble brukt i produksjon. Arkiver gjerne versjonen med Push til GitHub, så endringene er dokumentert.')]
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
        ['KildeSql', 'SQL mot kildesystemet (eksempelet over er kundesteget fra M3). {M3} byttes med skjemaet i Fra system, og @CONO, @DIVI og @FROMYEAR med firma, divisjon og fra-år fra innstillingene.'],
        ['MaalTabell, Nokkel', 'Tabellen i Visma Business, og kolonnene som identifiserer en rad'],
        ['Modus', 'hoppOverEksisterende (standard), insert, eller erstatt: alle rader i måltabellen slettes før importen (i samme transaksjon, så prøvekjøring og feil ruller slettingen tilbake). Med erstatt sier bekreftelsen før skarp kjøring at alle eksisterende rader slettes.'],
        ['HoppOverManglendeKolonner', 'true = ved import fra fil hoppes felt over når kolonnen ikke står i filen (med advarsel), i stedet for at steget stopper. Se kapittel 6.'],
        ['KunHvisTom', 'true = steget kjøres bare mot en tom tabell'],
        ['Aktiv', 'false = knappen vises grå og hoppes over i Kjør alle. Settes enklest med avkrysningsboksen foran steget i vinduet.'],
        ['Oversettelser', 'Knapp, Gruppe, Beskrivelse og Merknad på svensk, dansk og engelsk (sv, da, en). Mangler en oversettelse, vises den norske teksten. Nye steg skal ha alle fire språk.'],
        ['Kolonner', 'Maal (VB-kolonne), og enten Kilde (kildekolonne, flere med #), Konstant (Fast verdi) eller Sekvens ("max" = fortsett fra høyeste). Transform er valgfri. En linje med bare Maal er et felt som ikke er mappet.'],
    ], [24, 76])
    s += [CondPageBreak(70 * mm), H2('Transformasjoner')]
    s += tabell(['Transform', 'Virkning'], [
        ['trim, upper, lower', 'Tekstbehandling'],
        ['int, long, decimal', 'Gjør om til tall. Tom verdi blir 0.'],
        ['date, year, month', 'Dato som tall yyyymmdd, eller år eller måned fra en slik dato'],
        ['negate, abs, positiv', 'Snur fortegn, gir absoluttverdi, eller gjør negative tall om til 0 (brukes til sum debet)'],
        ['left:N, right:N, siffer', 'De første eller siste N tegnene, eller bare sifrene'],
        ['default:X, nullhvistom', 'Erstatter tom verdi med X, eller med NULL'],
        ['bool01', 'Gjør ja/nei om til 1 eller 0: 1, J, Y, true og X (store eller små bokstaver) gir 1, og alt annet, også blank, gir 0 (for eksempel resultatkonto merket med x i Excel)'],
        ['lookup:NAVN', 'Slår opp i kodemapping\\NAVN.csv. Raden * er standardverdi. Uten treff (og uten *-rad) blir verdien 999, og aktivitetsvinduet viser en advarsel med verdiene som manglet (kapittel 10).'],
        ['vboppslag:TABELL.KOLONNE.VERDI', 'Slår opp i en tabell i Visma Business under kjøringen, for eksempel vboppslag:Cur.ISO.CurNo (ISO-kode → valutanummer). Blank gir tom verdi, og en ukjent kode gir feil på raden. Bare for Visma Business.'],
        ['lookupellersamme:NAVN', 'Som lookup, men beholder verdien hvis den ikke finnes i filen'],
        ['nummer:SERIE', 'Gjør nøkler med bokstaver fra kilden om til heltall via et nummerkart'],
    ], [28, 72])
    s += [H2('Kodemapping og nummerserier')]
    s += [P('Kodemapping-filene er CSV-filer med to kolonner skilt med semikolon: verdien i kildesystemet og verdien i Visma Business. Første linje er overskrift, og linjer som starter med # er kommentarer.')]
    s += [P('Nummerseriene oversetter nøkler fra kildesystemet til heltall. Rene tall under seriens startverdi beholdes. For kunder beholdes alle kundenumre fra kilden som er rene tall, også over startverdien, så kundene får samme nummer i Visma Business som i kildesystemet (fra 1.69). Andre verdier får nytt nummer fra startverdien. Kartet lagres i <font name="Mono" size="9">kodemapping\\nummerkart_SERIE.csv</font> etter skarp kjøring, så ordre og reskontro får samme nummer som kunden. Slett nummerkartene hvis du gjenoppretter Visma Business-databasen fra backup.')]

    s += [CondPageBreak(90 * mm), H2('Fri Data Import: valgfri tabell med eget SQL-skript')]
    s += [P('Med knappen <b>Fri Data Import</b> (mellom Stopp og Vis feilfil) importerer du til en hvilken som helst tabell i Visma Business, utenom mapping-filene. Bruk den for data som ikke har et eget steg, for eksempel priser, e-postadresser eller en ekstra tabell fra kunden. Kan du ikke SQL-skript, spør Claude.')]
    s += [bilde('dataimport', 125 * mm), Spacer(1, 3 * mm)]
    s += [liste(['<b>Tabell i Visma Business</b> øverst til venstre: nedtrekkslisten viser alle tabellene i Visma Business-databasen, lest hver gang vinduet åpnes. Skriv for å søke. Ved siden av står antall felt, hvor mange som er påkrevde, og hvor mange rader tabellen har nå (oransje hvis den ikke er tom). <b>Lag SELECT-mal</b> lager et skript med alle feltene, påkrevde felt først.',
                 '<b>SQL-skript for importen</b> under tabellen. Datakilden heter <font name="Mono" size="9">#Kilde</font> i skriptet. Starter skriptet med SELECT eller WITH, skrives radene til tabellen, og kolonnenavnene må hete som feltene i tabellen (bruk AS). Verdiene kontrolleres som i importstegene, påkrevde felt som mangler får 0, tom tekst eller 1900-01-01, og rader med feil går til en feilfil. Tomt skript skriver #Kilde rett inn; kolonner som ikke finnes i tabellen, hoppes da over og står i aktivitetsvinduet. Andre skript (INSERT, UPDATE, MERGE …) kjøres som de er i Visma Business-databasen.',
                 '<b>Datakilde</b> øverst til høyre: en <b>fil</b> (CSV eller Excel, alle kolonner som tekst), eller en <b>database på samme server (SQL)</b>. Vinduet åpnes med database (SQL) som datakilde. Velger du database, kommer det en nedtrekksliste med tabellene i den databasen og et eget skriptfelt for <b>utlesingen</b> (SELECT) under, ved siden av importskriptet. Med fil går importskriptet over hele bredden. Når du velger en tabell, fylles utlesingen ut med kolonnene. Tom utlesing leser hele tabellen. Resultatet blir #Kilde, med kolonnetypene fra databasen.'])]
    s += [boks('Bare filer', 'Bruker Fra system bare filer (for eksempel <b>M3 (fil)</b>), er fil eneste datakilde: valget «Database på samme server (SQL)» og databaselisten vises ikke, og fil er valgt når vinduet åpnes. Importskriptet går da over hele bredden.')]
    s += [P('Vinduet legger seg øverst, kant i kant med hovedvinduet, og har litt mørkere bakgrunn, så det er lett å skille fra hovedvinduet. Alt skrives i én transaksjon. <b>Prøvekjøring</b> i vinduet ruller tilbake til slutt, akkurat som for stegene. Følg med i aktivitetsvinduet; <b>Stopp</b> i hovedvinduet avbryter og ruller tilbake. <b>Forhåndsvis</b> viser de første 200 radene med feil merket, uten å skrive noe. Valgene huskes til neste gang. Eksempel på importskript fra en kundetabell:')]
    s += [kode('SELECT\n    k.Kundenr  AS CustNo,\n    k.Kundenr  AS ActNo,\n    k.Navn     AS Nm,\n    k.Postnr   AS PNo\nFROM #Kilde k')]
    s += [boks('Husk', 'Ta backup før skarp kjøring. Fri Data Import skriver direkte i tabellen, utenom stegene, nummerkartene og avstemmingen. I skriptet byttes {VB} med Visma Business-databasen og {KILDE} med kildedatabasen, og @CONO, @DIVI og @FROMYEAR fylles inn fra Tilkobling og utvalg.', ORANSJE, RODLYS)]

    s += [PageBreak()] + H1('12  Arkivere en testet versjon på GitHub')
    s += [P('Når en versjon av programmet er testet, arkiveres den i GitHub-repoet med knappen <b>Push til GitHub</b>. Da finnes hver godkjente versjon med versjonsnummer og beskrivelse, og den kan hentes fram igjen senere.', 'lead')]
    s += [H2('Før første gang')]
    s += [avkrysning([
        '<b>Git for Windows</b> er installert på migreringsserveren (git-scm.com/download/win). Standardvalgene i installasjonen er riktige. Mangler Git, tilbyr programmet å åpne nedlastingssiden.',
        '<b>Repoet finnes på GitHub:</b> <font name="Mono" size="9">github.com/ExsitecWithFlisekompaniet/konverteringsfabrikken2</font>, opprettet som Private og helt tomt, altså uten README, .gitignore eller lisens.',
        '<b>Du har tilgang</b> til repoet med en GitHub-bruker.',
    ])]
    s += [H2('Slik gjør du det')]
    s += [liste([
        'Test versjonen: kjør enhetstestene (<font name="Mono" size="9">tests\\kjor_tester.bat</font>), <b>Valider mapping</b> og prøvekjøring mot et testfirma.',
        'Trykk knappen <b>Pushet til GitHub</b> rett etter versjonsnummeret øverst i vinduet (med rødt «Ikke» foran når versjonen ikke er pushet).',
        'Skriv navnet ditt i <b>Utført av</b>. Feltet må fylles ut. Navnet står i commit-meldingen og versjonsmerket på GitHub, for eksempel «v1.103 (Kari): …», så det synes hvem som har laget versjonen også når flere bruker samme GitHub-bruker.',
        'Kontroller at versjonsnummeret er det samme som øverst i vinduet, for eksempel v1.0.',
        'Skriv kort hva som er endret og hvordan det er testet.',
        'Kryss av for <b>Denne versjonen er testet</b>. Knappen i vinduet kan ikke trykkes før dette er gjort.',
        'Trykk <b>Push til GitHub</b> i vinduet. Loggen viser hvert steg, og til slutt en melding om at versjonen er sendt.',
    ], True)]
    s += [bilde('pushdialog', 92 * mm), Spacer(1, 3 * mm)]
    s += [P('Versjonsnummeret i vinduet er programmets eget og kan ikke endres i vinduet. Det økes med én desimal for hver ny versjon som legges ut (1.0, 1.1, 1.2 …). Hovedversjonen (1 → 2) økes bare etter beslutning. Etter 1.9 kommer 1.10, og etter 1.99 kommer 1.100. Etter push forsvinner det røde «Ikke» på knappen. Endres koden etterpå, kommer «Ikke» tilbake til neste versjon er pushet. Hold musen over knappen for å se statusen med ord.')]
    s += [H2('Første gang')]
    s += [liste([
        'Programmappen gjøres til et Git-repo og kobles til GitHub-adressen.',
        'Vinduet spør i tillegg etter navn og e-post. De står som forfatter av versjonen på GitHub.',
        'GitHub åpner et påloggingsvindu. Logg inn med GitHub-brukeren. Windows husker innloggingen, så du slipper dette neste gang.',
    ])]
    s += [boks('Kundedata', 'Loggfiler, feilfiler, innstillinger.json (med servernavn og kryptert passord), nummerkart og exe-filen sendes aldri til GitHub. De er utelatt i filen .gitignore, og programmet stopper i tillegg hvis noen av dem likevel kommer med.', ORANSJE, RODLYS)]
    s += [P('Hver versjon blir én commit med et versjonsmerke (tag) på GitHub. Under <i>Tags</i> på repoets side ser du alle arkiverte versjoner. Programmet ser aldri GitHub-passordet. Innloggingen håndteres av Git Credential Manager, som følger med Git for Windows.')]

    s += [CondPageBreak(90 * mm), H2('Gi en kollega tilgang og klone programmet')]
    s += [P('Skal en kollega bruke eller videreutvikle programmet, gir du tilgang til repoet på GitHub, og kollegaen henter (kloner) det til sin egen maskin. Ikke gi bort din egen programmappe: den inneholder logger og innstillinger, og koblingen i mappen har ditt navn og din e-post som forfatter.')]
    s += [P('<b>Gi tilgang</b> (gjøres av deg på github.com):')]
    s += [liste([
        'Åpne repoet <font name="Mono" size="9">github.com/ExsitecWithFlisekompaniet/konverteringsfabrikken2</font> og velg <b>Settings</b>.',
        'Velg <b>Collaborators and teams</b> (eller <b>Collaborators</b>) og <b>Add people</b>. Søk opp kollegaens GitHub-brukernavn eller e-post.',
        'Velg rolle: <b>Read</b> hvis kollegaen bare skal bruke programmet (kan klone, men ikke pushe), eller <b>Write</b> hvis kollegaen skal utvikle videre og pushe nye versjoner.',
        'Kollegaen får en e-post med invitasjonen og må godta den før kloningen virker.',
    ], True)]
    s += [P('<b>Klone</b> (gjøres av kollegaen på sin maskin):')]
    s += [liste([
        'Installer Git for Windows (git-scm.com/download/win).',
        'Åpne ledeteksten og kjør kommandoen under. Første gang åpnes et påloggingsvindu: logg inn med <b>din egen</b> GitHub-bruker.',
    ], True)]
    s += [kode('git clone https://github.com/ExsitecWithFlisekompaniet/konverteringsfabrikken2.git C:\\Exsitec\\Konverteringsfabrikken')]
    s += [liste([
        'Dobbeltklikk <font name="Mono" size="9">build.bat</font> i mappen for å lage <font name="Mono" size="9">Konverteringsfabrikken.exe</font>. Exe-filen ligger ikke på GitHub.',
        'Dobbeltklikk <font name="Mono" size="9">lag_snarvei.bat</font> for å få en snarvei på skrivebordet.',
        'Start programmet og fyll inn egne innstillinger. Første gang brukes eksempelinnstillingene, fordi innstillinger.json ikke følger med.',
    ], True, start=3)]
    s += [P('Logger, innstillinger, nummerkart og GitHub-innloggingen følger ikke med. Første gang kollegaen trykker <b>Push til GitHub</b>, spør programmet etter kollegaens navn og e-post, så nye versjoner får riktig forfatter.')]
    s += [boks('Hente nye versjoner', 'Når en ny versjon er pushet, henter kollegaen den med <font name="Mono" size="9">git pull</font> i programmappen og kjører <font name="Mono" size="9">build.bat</font> på nytt. Lukk programmet først, ellers kan ikke exe-filen erstattes.')]

    s += [PageBreak()] + H1('13  Feilsøking')
    s += [P('Start alltid med aktivitetsvinduet: det viser hva som skjedde, med klokkeslett. Feil per rad står i feilfilen for steget (kapittel 10). Finner du ikke meldingen i tabellen under, kopier linjene fra aktivitetsvinduet og lim dem inn til Claude, eller send dem til den som utvikler programmet.')]
    s += tabell(['Melding eller symptom', 'Årsak', 'Tiltak'], [
        ['Tilkoblingen feiler', 'Feil instans, databasenavn, SQL-login eller passord, eller SQL-pålogging er ikke slått på', 'Test samme login i SQL Server Management Studio. SQL Server må tillate SQL Server-pålogging (mixed mode).'],
        ['Det lagrede SQL-passordet kunne ikke leses', 'Passordet er lagret av en annen Windows-bruker eller på en annen maskin', 'Skriv inn passordet og trykk Lagre innstillinger i rammen der passordet står'],
        ['Måltabellen finnes ikke', 'Feil tabellnavn i mappingen, eller feil database', 'Sjekk tabellnavnet og at tilkoblingen går til firmadatabasen'],
        ['Kolonnen … finnes ikke i …', 'Mappingen bruker et kolonnenavn som ikke finnes i Visma Business', 'Rett Maal i mapping-filen'],
        ['Kildekolonnen … finnes ikke i …-spørringen', 'Kilde er ikke med i SELECT, eller kolonnen heter noe annet i kildesystemet', 'Rett KildeSql eller Kilde'],
        ['N rader har verdier som ikke finnes i kodemapping …, og fikk 999', 'Koden fra kilden mangler i CSV-filen. Feltet får 999.', 'Legg til kodene i filen og kjør steget på nytt (kapittel 10). 999 må finnes i måltabellen hvis feltet er et oppslag.'],
        ['Flere felt med # kan bare mappes til tekstfelt i Visma Business','Flere felt med # er mappet til et felt som ikke er tekst', 'Map bare ett felt, eller velg et tekstfelt i Visma Business'],
        ['Verdien … finnes ikke i Cur.ISO i Visma Business', 'vboppslag fant ikke koden i tabellen i Visma Business', 'Legg koden inn i Visma Business, eller rett verdien i kilden'],
        ['… er ikke et heltall', 'Et desimaltall skal til en heltallskolonne', 'Sjekk mappingen. Bruk int bare for verdier uten desimaler.'],
        ['Tekst kuttet til N tegn', 'Teksten fra kilden er lengre enn kolonnen i Visma Business', 'Bare en advarsel. Kontroller om det er akseptabelt.'],
        ['… har allerede N rader', 'Hovedbok eller reskontro er importert fra før', 'Gjenopprett backup og slett nummerkartene før ny kjøring'],
        ['Backupen kunne ikke skrives til …', 'Backupmappen finnes ikke på SQL-serveren, eller SQL Server-tjenesten har ikke skrivetilgang', 'Velg en annen BackupMappe i innstillinger.json, eller la den stå tom for SQL Servers standardmappe'],
        ['Backupen er tatt av en database med andre datafiler', 'Backupen kommer fra en annen database, og filene må flyttes ved gjenoppretting', 'Gjenopprett med SQL Server Management Studio og velg nye filplasseringer'],
        ['Tidsavbrudd', 'Svært store tabeller', 'Øk KommandoTimeoutSek i innstillinger.json'],
        ['Git for Windows er ikke installert', 'Push til GitHub finner ikke git.exe', 'Installer Git for Windows og start programmet på nytt'],
        ['GitHub har endringer som ikke finnes her', 'Repoet på GitHub ble opprettet med README eller andre filer', 'Lag repoet på nytt uten filer, eller be utvikler hente endringene ned'],
        ['Fant ikke repoet på GitHub', 'Feil adresse, repoet er ikke opprettet, eller brukeren har ikke tilgang', 'Sjekk adressen og logg inn med riktig GitHub-bruker'],
        ['git clone: Repository not found', 'Kollegaen har ikke tilgang, eller har ikke godtatt invitasjonen', 'Gi tilgang under Settings på GitHub, og be kollegaen godta invitasjonen i e-posten'],
        ['Versjonen finnes allerede på GitHub', 'Versjonen er pushet før, og koden er endret etterpå', 'Øk versjonsnummeret (ny programversjon), bygg programmet og push på nytt'],
        ['Filen … mangler kolonnene …', 'Overskriftene i filen heter ikke som kildekolonnene i mappingen', 'Gi kolonnene i filen samme navn som Kilde i mapping-filen'],
        ['Ingen fil er valgt for «…»', 'Steget skal hente fra fil, men ingen fil er valgt', 'Når Fra system bare bruker filer: trykk Velg fil i stegraden. Ellers: fjern og sett krysset Fil/SQL.'],
        ['Finner ikke filen …', 'Filen er flyttet eller slettet etter at den ble valgt', 'Kryss av for Fil/SQL og fjern krysset igjen for å velge filen på nytt'],
        ['Rad N i … har flere kolonner enn overskriftsraden', 'Raden har et skilletegn for mye, ofte et semikolon i en tekst uten anførselstegn', 'Rett raden i filen, eller sett teksten i anførselstegn. Steget er rullet tilbake.'],
        ['Kunne ikke lese … Er den åpen i Excel?', 'Filen er låst av et annet program', 'Lagre og lukk filen i Excel og prøv igjen'],
        ['Ugyldig dato', 'Datoen fra kilden er ikke gyldig (i M3 et yyyymmdd-tall)', 'Se raden i feilfilen og rett i kildesystemet, eller filtrer bort raden i KildeSql'],
    ], [27, 35, 38], fet_forste=True)

    s += H1('14  Sjekkliste før go-live')
    s += [avkrysning([
        'Testmigrering er gjennomført i et testfirma og godkjent av kunden.',
        'Valider mapping melder ingen feil.',
        'Det er tatt backup av den tomme produksjonsdatabasen, og det er kjent hvordan den gjenopprettes med Gjenopprett VB-databasen.',
        'Alle steg er kjørt skarpt uten feil, eller feilfilene er gjennomgått og godkjent.',
        'Avstemmingen viser OK på alle kontrollpunkter, og er eksportert til CSV.',
        'Regnskapssaldoer og lagersaldoer er regenerert i Visma Business.',
        'Saldobalanse per år og åpne poster stemmer mot kildesystemet.',
        'Loggfil, feilfiler og avstemming er arkivert i prosjektet.',
        'Programversjonen som ble brukt, er arkivert på GitHub med Push til GitHub.',
        'Kunden har godkjent migreringen skriftlig.',
    ])]

    s += [PageBreak()] + H1('15  Råd og beste praksis')
    s += [P('Rådene under bygger på erfaring fra migreringer. De gjør jobben tryggere og gjør det lettere å dokumentere resultatet.', 'lead')]
    s += [H2('Før migreringen')]
    s += [liste([
        '<b>Planlegg med to testmigreringer.</b> Den første finner feil i mapping og kodemapping. Den andre bekrefter at alt går feilfritt med ferske data, og viser hvor lang tid produksjonskjøringen tar.',
        '<b>Rydd i kildesystemet før uttrekket.</b> Kunder og artikler som ikke er i bruk, ordre som aldri blir levert, og feil i koder er lettere å rette i kildesystemet enn etterpå.',
        '<b>Fyll ut kodemappingen grundig.</b> Bruk Forhåndsvis på alle steg tidlig. Kolonnen _Feil viser koder som mangler, før noe er kjørt.',
    ])]
    s += [H2('Under migreringen')]
    s += [liste([
        '<b>Én person kjører.</b> La bare én person kjøre programmet mot databasen om gangen, og hold brukerne ute av Visma Business mens importen pågår.',
        '<b>Backup før hvert skarpe steg som er vanskelig å gjøre om.</b> Hovedbok og reskontro kan bare kjøres mot tomme tabeller. Med backup kan du gå tilbake og kjøre på nytt.',
        '<b>Les aktivitetsvinduet.</b> Advarsler om kuttet tekst og manglende koder kommer der, også når steget ellers går bra.',
        '<b>Ikke slett nummerkartene</b> midt i en migrering. Ordre og reskontro trenger dem for å finne riktige kunde- og leverandørnumre. Slett dem bare sammen med en gjenoppretting til tom database.',
    ])]
    s += [H2('Etter migreringen')]
    s += [liste([
        '<b>Regenerer saldoene</b> før kunden ser på tallene (kapittel 9). Uten regenerering viser Visma Business feil saldoer.',
        '<b>Avstem og eksporter.</b> Lagre avstemmingen som CSV, sammen med loggfilen og feilfilene, i prosjektmappen.',
        '<b>Få skriftlig godkjenning</b> fra kunden før kildesystemet stenges.',
        '<b>Arkiver programversjonen</b> med Push til GitHub, så det er kjent hvilken versjon og hvilken mapping som ble brukt.',
    ])]
    s += [boks('Sikkerhet', 'Logg, feilfiler og innstillinger inneholder kundedata og servernavn. De skal ligge på migreringsserveren eller i kundens prosjektmappe, ikke sendes på e-post eller lastes opp andre steder. Passordet lagres kryptert og vises aldri.', ORANSJE, RODLYS)]

    s += [PageBreak()] + H1('16  Lage tjenesteapp for Visma NXT')
    s += [P('Konverteringsfabrikken logger på Visma Business NXT som en <b>tjenesteapp</b>: en app uten bruker, som logger inn med klient-ID og klienthemmelighet (client credentials). Kapittelet viser hvordan du lager appen og gir den tilgang til kundens firma. Det gjøres tre steder: i Visma Developer Portal, i Business NXT og i Konverteringsfabrikken.', 'lead')]
    s += [boks('Regn med ventetid', 'Visma må godkjenne både appen og integrasjonen mot Business NXT. Start derfor tidlig, gjerne samtidig som du avklarer resten av migreringen med kunden.')]
    s += [H2('Dette trenger du')]
    s += tabell(['Hva', 'Hvorfor'], [
        ['Visma.net-bruker med tilgang til Visma Developer Portal', 'For å registrere appen og lage klienthemmeligheten'],
        ['Rollene <b>Application access</b> og <b>System supervisor</b> i Visma.net Admin', 'For å legge til appen som bruker i Business NXT'],
        ['Firma-ID til firmaet i Business NXT', 'Programmet bruker den for å velge firma. Se steg 6.'],
        ['Nett fra migreringsserveren til <font name="Mono" size="9">connect.visma.com</font> og <font name="Mono" size="9">business.visma.net</font> (HTTPS, port 443)', 'Programmet henter token og snakker med Business NXT over nett'],
    ], [50, 50])

    s += [H2('Steg 1: Registrer appen i Visma Developer Portal')]
    s += [liste([
        'Logg inn på <font name="Mono" size="9">https://oauth.developers.visma.com</font>.',
        'Velg <b>My Applications</b> i menyen, og trykk <b>Add applications</b>.',
        'Velg applikasjonstypen <b>Service</b>.',
        'Fyll inn navn, en unik klient-ID (client identifier) og en beskrivelse, for eksempel «Konverteringsfabrikken – migrering til Visma NXT».',
        'Trykk <b>Save as draft</b> og deretter <b>Send for approval</b>. Appen står som <b>Pending approval</b> til Visma har godkjent den.',
    ], True)]
    s += [boks('Klient-ID: maks 24 tegn', 'Klient-ID-en blir brukernavnet til appen i Business NXT, og brukernavn kan ha høyst 24 tegn. Bruk bare bokstaver, tall og understrek, for eksempel <font name="Mono" size="9">kf_kundenavn</font>. I Konverteringsfabrikken fylles klient-ID-en inn i feltet <b>ISV-bruker</b>.', ORANSJE, RODLYS)]

    s += [H2('Steg 2: Lag klienthemmeligheten')]
    s += [liste([
        'Åpne appen under <b>My Applications</b>, og velg fanen <b>Credentials</b>.',
        'Lag en ny hemmelighet (client secret).',
        'Kopier hemmeligheten med en gang. <b>Den vises bare én gang.</b>',
        'Ta vare på den på et trygt sted, for eksempel i et passordhvelv. Ikke send den på e-post.',
    ], True)]
    s += [boks('Mistet hemmeligheten?', 'Lag en ny under Credentials, slett den gamle, og skriv den nye inn i Konverteringsfabrikken (steg 7).')]

    s += [H2('Steg 3: Legg til integrasjonen mot Business NXT')]
    s += [P('Når appen er godkjent:')]
    s += [liste([
        'Åpne appen under <b>My Applications</b>, gå til <b>Integrations</b>, og trykk <b>New integration</b>.',
        'Søk opp og velg <b>Business NXT GraphQL Service API</b>, og trykk <b>Continue</b>.',
        'Velg scope <font name="Mono" size="9">business-graphql-service-api:access-group-based</font> (lese og skrive), og trykk <b>Continue</b>. Ikke velg varianten som slutter på <font name="Mono" size="9">-readonly</font>: programmet skal skrive data, og det ber om scopet uten readonly.',
        'Se over valgene, og trykk <b>Confirm Integration</b>.',
        'Vent til Visma har godkjent integrasjonen. Den er aktiv først da.',
    ], True)]

    s += [H2('Steg 4: Legg til appen som bruker i Business NXT')]
    s += [P('Dette gjøres i kundens Business NXT, av en bruker med rollene Application access og System supervisor. Brukeren er ikke en Visma.net-bruker og koster ingen lisens. Den kobler bare klient-ID-en til en bruker i Business NXT.')]
    s += [liste([
        'Lag et nytt oppsett (layout), og legg til tabellen <b>User</b>.',
        'Vis kolonnen <b>Connect Application</b>. Den er skjult som standard.',
        'Legg til en ny bruker med <b>nøyaktig samme navn som klient-ID-en</b>.',
        'Kryss av for <b>Connect application</b>, og lagre.',
    ], True)]

    s += [H2('Steg 5: Gi appen tilgang til firmaet')]
    s += [liste([
        'Bruk samme oppsett eller et nytt, og legg til tabellen <b>Connect Application Access</b>.',
        'Legg til en rad med brukeren fra steg 4, og velg firmaet appen skal ha tilgang til.',
        'Velg tilgangsgruppen som bestemmer hva appen får lese og skrive i firmaet.',
        'Lagre. Skal appen bruke flere firma, legger du til én rad per firma.',
    ], True)]
    s += [boks('Tilgangsgruppe', 'Importen skal skrive kontoplan, kunder, leverandører, artikler, ordre og bilag. Tilgangsgruppen må derfor gi skrivetilgang til disse tabellene. I et testfirma er det enklest å bruke en gruppe med full tilgang.')]

    s += [H2('Steg 6: Finn firma-ID')]
    s += [P('Firma-ID er Visma.net-ID-en til firmaet (Visma.net company ID), et tall som for eksempel 9112233. Det er <b>ikke</b> firmanummeret i Business NXT (1, 2, 3 …). Spør den som administrerer kundens Visma.net hvis du er usikker.')]
    s += [P('Med appen ferdig kan du også hente listen over firmaene appen har tilgang til, med spørringen under (for eksempel i Postman). Kundenummeret er <b>Visma.net Customer ID</b>, som står i Visma.net Admin (<font name="Mono" size="9">https://adm.visma.net</font>) på fanen <b>Configuration</b>.')]
    s += [kode('{\n  availableCompanies(customerNo: 12345678) {\n    items { name vismaNetCompanyId }\n  }\n}')]

    s += [H2('Steg 7: Fyll inn og test i Konverteringsfabrikken')]
    s += [liste([
        'Åpne fanen <b>Tilkobling og utvalg</b>, og velg <b>Visma NXT</b> under Til system.',
        'Fyll inn <b>Firma-ID</b>, <b>ISV-bruker</b> (klient-ID-en fra steg 1) og <b>Klienthemmelighet</b>.',
        'Trykk <b>Test tilkobling</b> nederst i rammen Til system. OK viser antall kontoer i kontoplanen.',
        'Trykk <b>Lagre innstillinger</b> i samme ramme.',
    ], True)]

    s += [H2('Når testen feiler')]
    s += tabell(['Melding eller symptom', 'Mulig årsak', 'Tiltak'], [
        ['Token avvises: <font name="Mono" size="9">invalid_client</font> eller 401', 'Feil ISV-bruker (klient-ID) eller hemmelighet, eller hemmeligheten er slettet', 'Kontroller klient-ID-en. Lag en ny hemmelighet (steg 2).'],
        ['Token avvises: <font name="Mono" size="9">invalid_scope</font> eller <font name="Mono" size="9">unauthorized_client</font>', 'Integrasjonen mangler eller er ikke godkjent ennå', 'Sjekk Integrations i Developer Portal (steg 3).'],
        ['Token hentes, men Business NXT svarer med feil om tilgang eller firma', 'Brukeren mangler, Connect application er ikke krysset av, navnet er stavet ulikt klient-ID-en, eller firmaet mangler i Connect Application Access', 'Gå gjennom steg 4 og 5.'],
        ['Firmaet finnes ikke', 'Firmanummeret er brukt i stedet for Visma.net-ID-en', 'Bruk Visma.net company ID (steg 6).'],
        ['Tidsavbrudd eller ingen kontakt', 'Migreringsserveren når ikke Visma over nett', 'Be kundens IT åpne for HTTPS til connect.visma.com og business.visma.net.'],
    ], [30, 38, 32])
    s += [boks('Kilde', 'Stegene bygger på Vismas dokumentasjon for Business NXT API (docs.vismasoftware.no/businessnxtapi, avsnittet Authentication → Service), november 2026. Menynavnene i Developer Portal og Business NXT er på engelsk og kan endres av Visma.')]

    return s
