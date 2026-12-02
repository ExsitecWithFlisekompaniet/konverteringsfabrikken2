# Konverteringsfabrikken – M3 til Visma Business

Windows-program som kobler seg på M3-databasen (SQL Server) og en tom Visma Business-database. Det flytter én firmaklient med kontoplan, kunder, leverandører, lager, artikler, åpne ordre, full hovedbokshistorikk og reskontro. Hver del har sin egen knapp.

> **Status:** Tabell- og kolonnenavnene i Visma Business er kontrollert mot Visma Business-dokumentasjonen på doc.visma.net, versjon 18.00 og 20.00. Det samme gjelder ordretypene: OrdTp 1 = Normalordre, og TrTp 1 = Salg og 6 = Innkjøp.
>
> Dette er fortsatt ikke kontrollert mot en ekte database:
>
> - **M3-kolonnenavnene og statusgrensene for åpne ordre.** Sjekk dem med **Valider mapping** og statusfordelingen hos kunden.
> - **Kodeverdiene i `kodemapping\`**, som valuta-, land-, enhet-, mva- og betalingsnumre. Sammenlign med tabellene i kundens Visma Business-base.

## Kom i gang

1. Kopier hele mappen til migreringsserveren, for eksempel `C:\Exsitec\Konverteringsfabrikken`.
2. Start `Konverteringsfabrikken.exe`. Programmet krever .NET Framework 4.8, som er standard på Windows Server. Vil du bygge selv, dobbeltklikker du `build.bat`. Det trengs verken Visual Studio eller internett. Programmet har samme design som Visma Business NXT, med skriften Inter fra mappen `fonter\` (lastes av programmet, trenger ikke installeres; lisens SIL OFL 1.1 i `fonter\LISENS_Inter.txt`).
3. Dobbeltklikk `lag_snarvei.bat` for å få en snarvei med Exsitec-ikonet på skrivebordet. Kjør den på nytt hvis mappen flyttes.
4. Vinduet har to faner: **Tilkobling og utvalg** (tilkobling og verktøyknapper) og **Import** (stegene, prøvekjøring og aktivitetsvinduet). Tilkobling og utvalg har to rammer (fra 1.57): **Fra system** og **Til system**, hver med en nedtrekksliste **System** og sin egen pålogging. I Fra system velges M3 (foreløpig det eneste valget): fyll inn SQL-instansen, SQL-login (standard `sa`), passord, M3-databasen, M3-skjema (vanligvis `MVXJDTA`), firma (CONO), divisjon (DIVI) og fra hvilket år hovedboken skal hentes. I Til system velges Visma Business (SQL-instans, SQL-login, passord og VB-database) eller Visma NXT (se under). M3 og Visma Business kan ligge på hver sin SQL Server. Passordene vises skjult og lagres kryptert med Windows DPAPI for Windows-brukeren som er logget på. De kan ikke leses av andre brukere eller på andre maskiner. Hver ramme har sine egne knapper **Test tilkobling** og **Lagre innstillinger** (fra 1.58), som bare gjelder den rammen: test og lagre Fra system og Til system hver for seg. Innstillinger fra før 1.57, der M3 og Visma Business delte instans og login, leses inn automatisk: Fra system får de samme verdiene.

## Prosjekter (fra 1.73)

Hver kunde eller migrering er et prosjekt med sin egen mappe, `Prosjekter\<navn>\`, i programmappen. Mappen har `konfig\innstillinger.json` (tilkoblinger og krypterte passord), `mapping\`, `kodemapping\` (også nummerkartene), `logg\` og undermappen `Kundefiler\`. Alt programmet lagrer, havner i prosjektet som er åpent, så et prosjekt påvirker aldri et annet.

- **Prosjektvalget** kommer først når programmet starter: **Velg prosjekt** (nedtrekksliste + Åpne), **Nytt prosjekt** (navn, avkrysningsboksen **Kopier fra eksisterende** med en nedtrekksliste, og Opprett) og **Slett prosjekt** (nedtrekksliste + Slett, med advarsel; hele mappen slettes, også kundefilene).
- **Nytt prosjekt uten kopi** lages fra malen i programmappen: `mapping\`, `kodemapping\` (uten nummerkart) og `konfig\innstillinger.eksempel.json`.
- **Kopi** tar innstillingene, mappingen og kodemappingen fra det valgte prosjektet, men ikke nummerkart, logg eller kundefiler, og alle steg settes til SQL.
- **Første gang** (oppsettet fra før 1.73 ligger i programmappen): innstillingene, nummerkartene og loggen flyttes automatisk inn i prosjektet **Flisekompaniet**, sammen med en kopi av mappingen og kodemappingen, og prosjektvalget viser det som valgt.
- **Import fra fil:** filvelgeren starter alltid i `Kundefiler\` i prosjektet. Legg kundens filer der.
- **Backup (fra 1.75):** hvert prosjekt har `Backup\`. Når SQL Server kjører på samme maskin, lagrer **Ta backup av VB-databasen** der, og **Gjenopprett VB-databasen** åpner der. Programmet gir SQL Server-tjenesten skrivetilgang til mappen. Med SQL Server på en annen maskin brukes `BackupMappe` på SQL-serveren som før.
- **Bytt prosjekt** øverst i hovedvinduet viser prosjektvalget igjen. Prosjektnavnet står i tittellinjen.
- `Prosjekter\` og `konfig\sist_prosjekt.txt` sendes aldri til GitHub.

## Visma NXT som Til system (fra 1.57)

Velg **Visma NXT** under Til system for å koble til et firma i Visma Business NXT. NXT har ingen SQL-tilgang, så programmet bruker GraphQL-API-et (`https://business.visma.net/api/graphql-service`) og logger på som tjenesteapp (client credentials) i Visma Connect (`https://connect.visma.com/connect/token`, scope `business-graphql-service-api:access-group-based`).

| Felt | Innhold |
|---|---|
| Firma-ID | Visma.net company ID for firmaet, brukes i `useCompany(no: …)` |
| ISV-bruker | Klient-ID-en til tjenesteappen fra Visma Developer Portal (samme navn som brukeren i Business NXT) |
| Klienthemmelighet | Fra samme sted. Lagres kryptert med DPAPI |

Tjenesteappen må ha integrasjonen *Business NXT GraphQL Service API* (godkjent av Visma), og i Business NXT må klient-ID-en være bruker med «Connect application» og ha tilgang til firmaet i tabellen *Connect Application Access*. **Test tilkobling** i Til system henter token og leser første konto i kontoplanen; OK viser antall kontoer. Hvordan tjenesteappen lages i Visma Developer Portal og gis tilgang i Business NXT, steg for steg, står i kapittel 16 i brukerveiledningen (fra 1.59).

**Import til NXT (fra 1.63).** Når Til system er Visma NXT, viser fanen Import stegene som har `NxtTabell` i mapping-filen – fra 1.64 alle 13: kontoplan (`GeneralLedgerAccount`), kunder og leverandører (`Associate`), lagre (`Warehouse`), artikler (`Product`), lagerbeholdning, kunde- og innkjøpsordre (`Order`, `OrderLine`), hovedbok (`GeneralLedgerTransaction`) og reskontro (`CustomerTransaction`, `SupplierTransaction`). `NxtTabell` kan ha alternativer skilt med `|`; finnes ingen av dem, lister feilmeldingen lignende tabeller i NXT. Ordrenummeret tildeles av NXT: nummeret lagres i `kodemapping\nummerkart_nxt_<serie>.csv`, og ordrelinjene kobles til hodet med det (`nxtnummer:`). Databasetriggere, backup, gjenoppretting, avstemming og Fri Data Import er skjult. Mappingen er den samme som for Visma Business: programmet slår opp feltnavnene i NXT med `useModel` (SQL-navn → identifier) og introspeksjon av `<Tabell>_Input`, og skriver med `<tabell>_create` i porsjoner på 100 rader (`onError: FAIL_ROW`, så én feil stopper bare sin egen rad). Rader som finnes fra før (samme nøkkel), hoppes over. **Prøvekjøring sender ingenting**, fordi NXT ikke kan rulle tilbake: den kontrollerer bare radene. Hovedbok og reskontro skrives rett i transaksjonstabellene, som for Visma Business, og bare mot tom tabell. **Slett i NXT** (fra 1.65, rød knapp i stegraden) sletter radene som siste skarpe kjøring av steget laget: primærnøklene (fra `primaryKeys` i `useModel`) huskes i `logg\nxt_siste_<steg>.json` og slettes med `<tabell>_delete(filter: …)`; slettede ordre fjernes fra `nummerkart_nxt_*.csv`.

## Språk

Programmet finnes på **norsk, svensk, dansk og engelsk**. Velg språk i nedtrekkslisten øverst til høyre i vinduet. Hele programmet bytter språk med en gang: menyer, knapper, verktøytips, dialoger, meldinger, aktivitetsvinduet, loggfilen og feilmeldinger, og navnene på stegene og avstemmingskontrollene. Det du har fylt inn, beholdes. Valget lagres i `konfig\innstillinger.json` (`Sprak`), og programmet starter med språket som var valgt sist.

For utviklere: all tekst går gjennom `Sprak.T("norsk tekst")`, og oversettelsene ligger i `src\SprakTekster.cs`. Mapping-filene har `Oversettelser` for `sv`, `da` og `en`. Brukerveiledningene lages fra `docs\brukerveiledning\innhold_<språk>.py`. Alle språk skal oppdateres ved hver ny versjon; testene stopper hvis en tekst mangler. Se `CLAUDE.md`.

## Arbeidsflyt

| # | Handling | Hvorfor |
|---|---|---|
| 1 | **Ta backup av VB-databasen** | Gir et tilbakefallspunkt. Backupen skrives av SQL Server til mappen fra `BackupMappe` på SQL-serveren. Mappen opprettes hvis den mangler. Står `BackupMappe` tom, brukes SQL Servers standard backupmappe. |
| 2 | **Test tilkoblinger** | Sjekker begge databasene og teller kundene i valgt firma. |
| 3 | **Valider mapping** | Sjekker at alle M3- og Visma Business-kolonner finnes, og at kodemapping-filene er på plass. |
| 4 | **Forhåndsvis** på hvert steg | Viser de første 200 radene slik de blir i Visma Business, med feil markert. Ingenting skrives. |
| 5 | Kjør stegene med **Prøvekjøring** på | Alt skrives og rulles så tilbake. Gir antall rader og feil uten å endre noe. |
| 6 | Slå av prøvekjøring og kjør stegene i rekkefølge | Kunder og leverandører må kjøres skarpt før ordre og reskontro, så nummerkartene finnes. |
| 7 | **Avstem M3 mot Visma Business** | Sammenligner antall og summer per år og per konto. Avvik markeres rødt. Steg som er importert fra fil, avstemmes mot filen. |
| 8 | Regenerer saldoene i Visma Business | Transaksjonene skrives direkte i tabellene, så saldotabellene (AcBal, CustCurBal, SupCurBal) er tomme. Kjør **Regenerer regnskapssaldoer** (behandling 196, krever systemadministrator) fra første importerte år og periode, og **Regenerer lagersaldoer** (behandling 244). Avstem deretter saldobalansen per år i Visma Business. |

Hvert steg kjøres i én databasetransaksjon. Feiler noe, eller trykker du **Stopp**, rulles hele steget tilbake. Rader med feil i enkeltverdier hoppes over og skrives til `logg\feil_<steg>_<tid>.csv`, med mindre steget har `"StoppVedFeil": true`.

Feilfilen har kolonnene Rad, Nøkkel, Feil og Felt (mapping-linjen som feilet, for eksempel `OKCSCD → CountryNo`), og deretter hele kilderaden med ett felt per M3-kolonne. Den kan derfor åpnes ryddig i Excel, rettes og brukes som importfil med **Fil/SQL**. Når et steg har feil, er statusen i stegraden understreket: klikk på den for å åpne **feilvinduet**, som grupperer feilene etter årsak (flest rader først), foreslår hva du kan gjøre, og viser radene for årsaken du klikker på. Knappen **Vis feilfil** åpner en hvilken som helst feilfil fra `logg\`, også fra eldre versjoner.

Hovedbok og reskontro har `"KunHvisTom": true`. De nekter å kjøre hvis måltabellen allerede har rader, så historikken ikke kan importeres to ganger. Grunndata og ordre hopper over rader som finnes fra før, så de kan kjøres flere ganger.

## Se og endre mapping i vinduet

Til høyre for hver stegknapp står knappen **Se/Endre mapping**. Den åpner et vindu med én linje per felt og fire kolonner:

- **Navn i Visma Business** er feltnavnet slik brukerne ser det i Visma Business, på språket som er valgt i programmet (for eksempel «Kundenr» for `CustNo`). Kolonnen fylles ut av programmet fra `konfig\vb_feltnavn.csv` (Tabell;Felt;no;sv;da;en, hentet fra Visma Business 20.00-dokumentasjonen) og kan ikke redigeres. Felt som ikke står i filen, får tom celle. Filen kan utvides med flere felt.
- **Visma Business** er feltet i måltabellen (SQL-navnet, for eksempel `Nm`).
- **M3** er kolonnen i M3 som verdien hentes fra, for eksempel `OKCUNM`. Henter steget fra fil, heter kolonnen **Importfil (filnavn)**, og navnet må være en overskrift i filen. `=verdi` gir en fast verdi (`Konstant`), og `#max` eller `#tall` gir fortløpende nummer (`Sekvens`).
- **Transformasjon** er kjeden av transformasjoner, for eksempel `trim|lookup:land`. Se under. Tom betyr at verdien kopieres som den er.

Alle feltene kan redigeres. Nederst står det alltid fem ledige linjer for nye felt. En tømt linje fjernes ved lagring. Under tabellen står `KildeSql`, som også kan redigeres. Nye M3-kolonner legges inn i SELECT automatisk ved lagring, rett før `FROM`. Har spørringen flere tabeller, får kolonnen forkortelsen til tabellen der de andre kolonnene har samme forstavelse (for eksempel `m.IDCUA3`), og henter spørringen fra en indre spørring (`t.*`), legges kolonnen inn der. Kolonnen må finnes i en av tabellene i spørringen. Et felt fra en annen M3-tabell krever en `JOIN` som skrives for hånd. Programmet varsler om kolonner det ikke kan plassere sikkert, kolonner som mangler i importfilen, og nøkkelfelt som ikke er mappet.

**Lagre** skriver `Kolonner` og `KildeSql` til mapping-filen for steget. Resten av filen (oversettelser, merknader og nøkkel) beholdes uendret, og steget bruker den nye mappingen med en gang. Kjør **Valider mapping** etterpå.

## Hente data fra fil i stedet for M3

Foran hver stegknapp står to avkrysningsbokser. Den første slår steget av og på. Den andre, **Fil/SQL**, velger hvor steget henter data fra:

- **Avkrysset (standard):** M3 med `KildeSql` fra mapping-filen.
- **Uten kryss:** en CSV- eller Excel-fil. Når krysset fjernes, åpnes et filvindu med forrige fil for steget valgt. Avbryter du, står steget fortsatt på M3. Statusfeltet viser filnavnet.

Valget og filen lagres i `konfig\innstillinger.json` (`StegKilder`) og huskes. Filen huskes også når du krysser av for SQL igjen.

Krav til filen:

- **Overskrifter:** Første rad er overskrifter som heter som M3-kolonnene i mappingen (`OKCUNO`, `OKCUNM` …). Mapping, transformasjoner og kodemapping brukes uendret.
- **CSV:** Semikolon, komma eller tabulator oppdages automatisk. UTF-8 eller ANSI.
- **Excel:** `.xlsx`, `.xlsm` og `.xlsb` (Excel binær arbeidsbok, vanlig for store eksporter), første ark. Programmet ser på innholdet i filen, ikke bare filendelsen, så en Excel-fil blir aldri lest som CSV. Det gamle `.xls`-formatet og passordbeskyttede filer støttes ikke: lagre dem som `.xlsx`, `.xlsb` eller CSV uten passord.
- **Store filer:** Filen leses rad for rad, så også svært store uttrekk (for eksempel hele hovedboken som CSV) går fint uten å fylle minnet.
- **Utvalg:** Hele filen importeres i filens rekkefølge. Filteret i `KildeSql` (firma, divisjon, år, status) og `Sortering` gjelder ikke.

**Avstemming:** For steg som er importert fra fil, avstemmes Visma Business mot filen i stedet for M3. Hver kontroll i `mapping\avstemming.json` har `Steg` (importsteget), `FilVerdi` (`antall` eller en kolonne med transformasjoner, for eksempel `EGACAM|decimal|positiv`) og eventuelt `FilNokkel` (for eksempel `EGACDT|year`), som tilsvarer `KildeSql` mot M3. Resultatvinduet viser kilden i kolonnen **Kilde**. Mangler en kontroll `FilVerdi` når steget er importert fra fil, står det **IKKE KONTROLLERT**.

**Forhåndsvis**, **Valider mapping** og prøvekjøring virker som for M3. Valideringen sjekker at filen finnes og har alle kolonnene.

## Fri Data Import: valgfri tabell med eget SQL-skript

Knappen **Fri Data Import** står mellom **Stopp** og **Vis feilfil**. Den importerer til en hvilken som helst tabell i Visma Business, utenom mapping-filene, for data som ikke har et eget steg. Kan du ikke SQL-skript, spør Claude.

- **Tabell i Visma Business** (øverst til venstre): nedtrekkslisten viser alle tabellene i Visma Business-databasen, lest hver gang vinduet åpnes. Ved siden av står antall felt, påkrevde felt og rader i tabellen nå. **Lag SELECT-mal** lager et skript med alle feltene, påkrevde felt først.
- **SQL-skript for importen** (under tabellen): datakilden heter `#Kilde`. SELECT eller WITH: radene skrives til tabellen, og kolonnenavnene må hete som feltene (bruk `AS`). Verdiene kontrolleres som i stegene, påkrevde felt som mangler får 0, tom tekst eller 1900-01-01, og rader med feil går til `logg\feil_dataimport_<tabell>_<tid>.csv`. Tomt skript skriver `#Kilde` rett inn; kolonner som ikke finnes i tabellen, hoppes da over og står i aktivitetsvinduet. Andre skript (INSERT, UPDATE, MERGE …) kjøres som de er i Visma Business-databasen.
- **Datakilde** (øverst til høyre, database (SQL) er valgt når vinduet åpnes): en fil (CSV, .xlsx eller .xlsb; alle kolonner tekst) eller en database på samme server (SQL). Med database vises en nedtrekksliste med tabellene i den databasen og et eget skriptfelt for utlesingen (SELECT) under, ved siden av importskriptet. Med fil går importskriptet over hele bredden. Velger du en tabell, fylles utlesingen ut med kolonnene; tom utlesing leser hele tabellen. Resultatet blir `#Kilde` med kolonnetypene fra databasen.

Alt skrives i én transaksjon; **Prøvekjøring** ruller tilbake. **Stopp** i hovedvinduet avbryter. **Forhåndsvis** viser de første 200 radene med feil merket. `{VB}` byttes med Visma Business-databasen, `{KILDE}` med kildedatabasen, og `@CONO`, `@DIVI` og `@FROMYEAR` fylles inn. Valgene huskes i `konfig\innstillinger.json` (`DataImport`).

## Arkivere en testet versjon på GitHub

Knappen **Push til GitHub** ved siden av **Brukerveiledning (PDF)** sender programmet til GitHub-repoet `https://github.com/ExsitecWithFlisekompaniet/konverteringsfabrikken2`.

1. Versjonen er programmets eget nummer, som vises øverst i vinduet (`src\Versjon.cs`). Programmet spør etter hvem som har gjort endringene (**Utført av**, fra 1.99) og en kort beskrivelse av hva som er endret og testet. Navnet settes inn i versjonshistorikken, for eksempel «v1.99 (Kari): …», fordi alle på serveren pusher med samme GitHub-bruker.
2. Du må krysse av for at versjonen er testet før knappen kan trykkes.
3. Programmet lagrer endringene som én commit, merker den med versjonen (git-tag) og sender begge til GitHub.

Etter versjonsnummeret øverst i vinduet står det om versjonen er pushet til GitHub. Versjonsnummeret økes med én desimal for hver versjon som legges ut (1.0 → 1.1), og hovedversjonen bare etter beslutning.

Første gang gjøres programmappen til et Git-repo og kobles til GitHub. Git spør da etter navn og e-post, som blir stående som forfatter. GitHub åpner et påloggingsvindu, og innloggingen huskes av Windows etterpå. Programmet ser aldri passord eller token.

Krav: Git for Windows må være installert (`https://git-scm.com/download/win`). Repoet på GitHub må finnes og være tomt første gang, altså uten README.

Logg, `konfig\innstillinger.json`, nummerkart og exe-filen sendes aldri. De står i `.gitignore`, og programmet stopper i tillegg hvis noen av dem likevel er med.

### Gi en kollega tilgang

Gi ikke bort din egen programmappe: den har logger, innstillinger og din Git-kobling med ditt navn og din e-post. Gjør heller slik:

1. **Gi tilgang:** På GitHub åpner du repoet, velger **Settings** og **Collaborators and teams** (eller **Collaborators**), og **Add people**. Velg **Read** for bare bruk, eller **Write** for å pushe nye versjoner. Kollegaen godtar invitasjonen i e-posten.
2. **Klone:** Kollegaen installerer Git for Windows og kjører
   ```
   git clone https://github.com/ExsitecWithFlisekompaniet/konverteringsfabrikken2.git C:\Exsitec\Konverteringsfabrikken
   ```
   og logger inn med sin egen GitHub-bruker.
3. **Bygge:** Kollegaen kjører `build.bat` (exe-filen ligger ikke på GitHub) og `lag_snarvei.bat`, og fyller inn egne innstillinger.

Nye versjoner hentes med `git pull` i mappen, og deretter `build.bat` på nytt.

## Arbeidsrutine på serveren (flere personer, fra 1.99)

Tre personer jobber på samme server i `C:\Exsitec\Konverteringsfabrikken`, alle med den felles Windows-brukeren `konsulent`. Alle pusher til `konverteringsfabrikken2` med samme GitHub-bruker (ExsitecWithFlisekompaniet). Serveren tillater bare én pålogging for `konsulent` om gangen, så dere jobber etter tur.

Hver person har sin egen Claude-konto. Claude husker prosjektet gjennom `CLAUDE.md` i mappen, ikke gjennom kontoen, så alle får samme utgangspunkt.

1. **Logg inn** på serveren som `konsulent`. Åpne Claude-appen, og logg inn med **din egen** Claude-konto (logg ut den forrige hvis den fortsatt er innlogget).
2. **Start en økt med prosjektmappen:** I Claude-appen velger du fanen **Code**, ny økt, og velger mappen `C:\Exsitec\Konverteringsfabrikken`. Da leser Claude `CLAUDE.md` automatisk. Skriv for eksempel «start økt, jeg er Kari»; prosjekt-skillen `konverteringsfabrikken` (`.claude\skills\`) viser versjonen, siste endring, neste steg og om forrige person har noe som ikke er pushet.
3. **Jobb** som vanlig. Claude øker versjonsnummeret og skriver i versjonshistorikken for hver endring.
4. **Avslutt:** Be Claude oppdatere `CLAUDE.md` med status. Bygg, test, og trykk **Push til GitHub** med navnet ditt i **Utført av**. La aldri endringer stå igjen uten push.
5. **Logg ut av Claude-appen** før du logger av serveren.

`CLAUDE.local.md` er ikke personlig på denne serveren, fordi alle bruker samme mappe og Windows-bruker. Personlige ting hører hjemme i din egen Claude-konto.

## Gjenopprette VB-databasen

Knappen **Gjenopprett VB-databasen** åpner et filvindu i backupmappen. Velg en `.bak`-fil, kontroller hva som overskrives, og bekreft ved å skrive databasenavnet. Som standard tas det backup av nåværende database først. Alle tilkoblinger mot databasen kobles fra (`SINGLE_USER WITH ROLLBACK IMMEDIATE`), og databasen overskrives (`RESTORE … WITH REPLACE`).

## Mapper

| Mappe | Innhold |
|---|---|
| `Prosjekter\<navn>\` | Ett prosjekt (fra 1.73): egne `konfig\`, `mapping\`, `kodemapping\`, `logg\` og `Kundefiler\`. Mappene under i programmappen er malen for nye prosjekter. |
| `konfig\innstillinger.json` | SQL-instans, M3- og VB-database, SQL-login og kryptert passord, firma, divisjon, fra-år, batchstørrelse, nummerserier, og kilde (M3 eller fil) per steg |
| `mapping\NN_*.json` | Ett steg per fil. Rekkefølgen styres av `Rekkefolge`. Knappene lages automatisk. |
| `mapping\avstemming.json` | Avstemmingskontrollene |
| `kodemapping\*.csv` | Oversettelse av koder, med M3-verdi og Visma Business-verdi skilt med semikolon, og nummerkart |
| `ikon\` | Programikonet (`Konverteringsfabrikken.ico`), en PNG i 1024 px og `lag_ikon.py` som lager ikonet |
| `logg\` | Logg per økt og feilfiler |
| `src\` | Kildekode (C# 5, .NET Framework 4.8) |
| `CLAUDE.md` | Utviklernotater: arkitektur, regler, fakta om Visma Business og M3, status og videre arbeid. Les denne før programmet endres. |
| `tests\`, `docs\` | Enhetstester (`kjor_tester.bat`), Visma Business-skjema fra dokumentasjonen og kildene til brukerveiledningen |
| `Utviklerveiledning.pdf` | Hvordan prosjektet videreutvikles på andre maskiner og av kollegaer, sammen med Claude |
| `Brukerveiledning.pdf`, `Brukerveiledning_sv.pdf`, `_da.pdf`, `_en.pdf` | Brukerveiledningen på norsk, svensk, dansk og engelsk. Knappen **Brukerveiledning (PDF)** åpner den på valgt språk. |

## Mapping-format

```json
{
  "Id": "kunder",
  "Rekkefolge": 20,
  "Gruppe": "Kunder og leverandører",
  "Knapp": "Importer kunder",
  "KildeSql": "SELECT OKCUNO, OKCUNM FROM {M3}OCUSMA WHERE OKCONO = @CONO",
  "Sortering": "OKCUNO",
  "MaalTabell": "Actor",
  "Nokkel": ["CustNo"],
  "Modus": "hoppOverEksisterende",
  "Kolonner": [
    { "Maal": "ActNo",  "Sekvens": "max" },
    { "Maal": "CustNo", "Kilde": "OKCUNO", "Transform": "trim|nummer:kunde" },
    { "Maal": "Nm",     "Kilde": "OKCUNM", "Transform": "trim" },
    { "Maal": "OrdTp",  "Konstant": "1" }
  ]
}
```

- **`KildeSql`**: vanlig SQL mot M3. `{M3}` erstattes med skjemaet. `@CONO`, `@DIVI` og `@FROMYEAR` fylles inn fra innstillingene. Bruk `Sortering` i stedet for `ORDER BY`.
- **`Aktiv`**: `true` eller `false`. Settes også med avkrysningsboksen foran steget i vinduet. Deaktiverte steg vises grå og hoppes over i **Kjør alle aktive steg**.
- **`Modus`**: `hoppOverEksisterende` hopper over rader der `Nokkel` finnes i Visma Business. `insert` skriver alt.
- **Påkrevde kolonner** i Visma Business som ikke er mappet, og som mangler standardverdi, får 0 eller tom tekst. Valideringen lister hvilke kolonner det gjelder.
- **Tekst** som er lengre enn kolonnen, kuttes med en advarsel i loggen. Tall med desimaler til en heltallskolonne gir feil på raden.

### Transformasjoner

Transformasjoner kjedes med `|` og brukes fra venstre mot høyre.

| Transform | Virkning |
|---|---|
| `trim`, `upper`, `lower` | Tekstbehandling |
| `int`, `long`, `decimal` | Tall. Tom verdi blir 0. Desimaltall med komma godtas. |
| `negate`, `abs`, `positiv` | Snu fortegn, absoluttverdi, eller negative tall blir 0 (sum debet) |
| `date` | Kontrollerer tall på formen yyyymmdd. Både M3 og Visma Business lagrer datoer slik. 0 blir 0. |
| `year`, `month` | År eller måned fra dato |
| `left:N`, `right:N` | De første eller siste N tegnene |
| `siffer` | Beholder bare sifrene, for eksempel NO987654321MVA → 987654321 |
| `default:X`, `nullhvistom` | Erstatter tom verdi med X, eller med NULL |
| `bool01` | J, Y, 1 eller true blir 1, ellers 0 |
| `lookup:NAVN` | Slår opp i `kodemapping\NAVN.csv`. Raden `*` er standardverdi. Uten treff blir det feil på raden. |
| `lookupellersamme:NAVN` | Som `lookup`, men beholder verdien hvis den ikke finnes i filen |
| `nummer:SERIE` | Gjør M3-nøkler om til heltall. Se nummerserier under. |

### Nummerserier

**Informasjonsrad i importfilen (fra 1.71):** står M3-kolonnenavnene ikke i første rad, men i en av de neste fem, hoppes radene over dem over (for eksempel en tittel fra M3). Aktivitetsvinduet viser hvilken rad som er brukt som overskrifter.

**Land og valuta fra Visma Business (fra 1.70):** knappen **Hent land og valuta fra VB** i rammen Til system leser tabellene `Ctry` og `Cur` i VB-databasen og skriver alle ISO-kodene med VB-nummeret til `kodemapping\land.csv` og `valuta.csv`. Koder som ikke finnes i VB, beholdes. Databasen endres ikke, og de gamle filene lagres som `.bak`.

M3-nøkler kan inneholde bokstaver, mens Visma Business bruker heltall. `nummer:SERIE` beholder rene tall under seriens `Start`, og gir andre verdier nytt nummer fra `Start`. **Kunder (fra 1.69):** med `"BeholdAlleTall": true` – standard for serien `kunde` – beholdes alle M3-numre som er rene tall, også over `Start` (f.eks. 20040778); bare nøkler med bokstaver får nytt nummer. Har `nummerkart_kunde.csv` fra en tidligere kjøring gitt M3-numre andre numre, varsler programmet: slett filen og gjenopprett databasen før ny kjøring. Kartet lagres i `kodemapping\nummerkart_kunde.csv` etter skarp kjøring. Ordre og reskontro bruker samme kart og får derfor samme kundenummer.

Kunde- og leverandørnumre må ligge innenfor seriene i Visma Business-tabellen Kontonr-serie (AcInt). Ellers må kontotype oppgis ved bilagsføring. Sett `Start` for seriene `kunde` og `leverandor` inne i riktig intervall.

Med `"BeholdTall": false` får alle verdier nytt nummer. Innkjøpsordre bruker dette for ikke å kollidere med kundeordre i samme tabell.

Slett nummerkartfilene hvis Visma Business-databasen gjenopprettes fra backup og alt skal kjøres på nytt.

## Viktige regler fra Visma Business-dokumentasjonen

- **Hovedbok og reskontro:** AcTr, CustTr og SupTr har nøkkelen journalnr og linjenr (`JNo`, `EntNo`). Fabrikken lager `JNo` = (år % 100) × 10 000 000 + M3-journalnr, og `EntNo` = M3-journallinje. Samme M3-journal får dermed samme `JNo` i alle tre tabellene.
- **Beløp:** `AcTr.AcAm` er bokført beløp eksklusiv mva, med debet positiv og kredit negativ. `EntAm` er registrert beløp. M3 fører mva på egne linjer, så begge settes til M3-beløpet. Regnskapsår (`AcYr`) settes fra valuteringsdato, som Visma Business selv gjør.
- **Reskontro:** CustTr og SupTr har restbeløp (`RAm`, `RCurAm`) og status (`St`: 1 åpen, 2 delvis åpen, 4 utlignet). Restbeløpet per faktura beregnes fra summen av alle M3-linjer med samme kunde og fakturanummer. Det legges på fakturaens første linje.
- **Ordrelinjer:** `NoInvoAb` («Antall») er det som gjenstår å levere, og `NoOrg` er opprinnelig antall.
- **Priser:** Prod har ingen priskolonner. Salgspriser ligger i PrDcMat (pris- og rabattmatrisen), og kostpris i StcBal (`PhCstPr`).
- **Valuta, land, enhet, mva og betalingsbetingelser:** Alle er heltall i Visma Business. Visma anbefaler ISO-numeriske koder for valuta og land, for eksempel NOK = 578 og NO = 578. Det må likevel sjekkes i kundens base.
- **Kontrollkolonner:** Alle tabeller har kontrollkolonner for opprettet og endret, og låsestatus (`CreDt`, `ChDt`, `LckSt` og flere). De får 0 ved import.

## Kjente begrensninger

- **Priser og kostpris:** Prislister (PrDcMat) og kostpris (StcBal.PhCstPr) er ikke med.
- **Utlikning i reskontro:** Utlikningen er tilnærmet. Linjer med samme fakturanummer regnes som én post. Kontroller de åpne postene mot M3.
- **Aktører som er både kunde og leverandør:** De blir to aktører.
- **Ordrerabatter og tekstlinjer:** Rabatter (M3 OBDIA1–6 → Dc1P) og tekstlinjer er ikke med.
- **Hovedboken:** Dimensjon 2 og 3 i M3 legges i R1 og R2. Flere dimensjoner kan legges til på samme måte.
- **Regnskapsperiode:** Periode settes lik måned. Har kunden avvikende regnskapsår eller periode 0/13, må `AcPr` justeres.
