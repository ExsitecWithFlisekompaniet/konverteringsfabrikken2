namespace Konverteringsfabrikken
{
    /// <summary>
    /// Oversettelsene: L(norsk, svensk, dansk, engelsk). Den norske teksten er nøkkelen som brukes i koden med T("…").
    /// Ny tekst i programmet = ny linje her på alle fire språk, med de samme {0}-plassholderne. Testene stopper ellers.
    /// </summary>
    public static partial class Sprak
    {
        private static void LeggInnTekster()
        {
            // ---------------------------------------------------------------- hovedvinduet
            L("Konverteringsfabrikken {0} startet. Loggfil: {1}", "Konverteringsfabrikken {0} startad. Loggfil: {1}", "Konverteringsfabrikken {0} startet. Logfil: {1}", "Konverteringsfabrikken {0} started. Log file: {1}");
            L("Det lagrede SQL-passordet kunne ikke leses. Det er lagret av en annen Windows-bruker eller på en annen maskin. Skriv inn passordet på nytt og lagre.",
              "Det sparade SQL-lösenordet kunde inte läsas. Det har sparats av en annan Windows-användare eller på en annan dator. Skriv in lösenordet igen och spara.",
              "Den gemte SQL-adgangskode kunne ikke læses. Den er gemt af en anden Windows-bruger eller på en anden maskine. Indtast adgangskoden igen, og gem.",
              "The saved SQL password could not be read. It was saved by another Windows user or on another computer. Enter the password again and save.");
            L("pushet til GitHub", "pushad till GitHub", "pushet til GitHub", "pushed to GitHub");
            L("endret etter push – ikke på GitHub", "ändrad efter push – inte på GitHub", "ændret efter push – ikke på GitHub", "changed after push – not on GitHub");
            L("ikke pushet til GitHub", "inte pushad till GitHub", "ikke pushet til GitHub", "not pushed to GitHub");
            L("Konverteringsfabrikken {0} – M3 til Visma Business", "Konverteringsfabrikken {0} – M3 till Visma Business", "Konverteringsfabrikken {0} – M3 til Visma Business", "Konverteringsfabrikken {0} – M3 to Visma Business");
            L("versjon {0}", "version {0}", "version {0}", "version {0}");
            L("regnskap, reskontro, lager og ordre", "redovisning, reskontra, lager och order", "regnskab, debitorer/kreditorer, lager og ordrer", "accounting, ledgers, inventory and orders");
            L("Språk", "Språk", "Sprog", "Language");
            L("Velg språk for hele programmet. Valget huskes til neste gang.", "Välj språk för hela programmet. Valet sparas till nästa gång.", "Vælg sprog for hele programmet. Valget huskes til næste gang.", "Choose the language for the whole program. The choice is remembered next time.");
            L("Tilkobling og utvalg", "Anslutning och urval", "Forbindelse og udvalg", "Connection and selection");
            L("SQL-instans", "SQL-instans", "SQL-instans", "SQL instance");
            L("SQL-login", "SQL-inloggning", "SQL-login", "SQL login");
            L("Passord", "Lösenord", "Adgangskode", "Password");
            L("Felles for M3 og Visma Business", "Gemensamt för M3 och Visma Business", "Fælles for M3 og Visma Business", "Shared by M3 and Visma Business");
            L("M3-database", "M3-databas", "M3-database", "M3 database");
            L("M3-skjema", "M3-schema", "M3-skema", "M3 schema");
            L("VB-database", "VB-databas", "VB-database", "VB database");
            L("Firma (CONO)", "Företag (CONO)", "Firma (CONO)", "Company (CONO)");
            L("Divisjon (DIVI)", "Division (DIVI)", "Division (DIVI)", "Division (DIVI)");
            L("Hovedbok fra år", "Huvudbok från år", "Finans fra år", "General ledger from year");
            L("SQL Server-instansen der både M3- og Visma Business-databasen ligger, f.eks. SERVER eller SERVER\\INSTANS",
              "SQL Server-instansen där både M3- och Visma Business-databasen ligger, t.ex. SERVER eller SERVER\\INSTANS",
              "SQL Server-instansen hvor både M3- og Visma Business-databasen ligger, f.eks. SERVER eller SERVER\\INSTANS",
              "The SQL Server instance holding both the M3 and the Visma Business database, e.g. SERVER or SERVER\\INSTANCE");
            L("Firmadatabasen i Visma Business, f.eks. F0001", "Företagsdatabasen i Visma Business, t.ex. F0001", "Firmadatabasen i Visma Business, f.eks. F0001", "The company database in Visma Business, e.g. F0001");
            L("SQL Server-login (SQL-pålogging). Brukes mot både M3 og Visma Business.", "SQL Server-inloggning (SQL-autentisering). Används mot både M3 och Visma Business.", "SQL Server-login (SQL-godkendelse). Bruges mod både M3 og Visma Business.", "SQL Server login (SQL authentication). Used for both M3 and Visma Business.");
            L("Lagres kryptert (Windows DPAPI) for innlogget Windows-bruker. Logger du på som en annen bruker, må passordet skrives inn på nytt.",
              "Sparas krypterat (Windows DPAPI) för inloggad Windows-användare. Loggar du in som en annan användare måste lösenordet skrivas in igen.",
              "Gemmes krypteret (Windows DPAPI) for den indloggede Windows-bruger. Logger du på som en anden bruger, skal adgangskoden indtastes igen.",
              "Stored encrypted (Windows DPAPI) for the signed-in Windows user. If you sign in as another user, the password must be entered again.");
            L("Test tilkoblinger", "Testa anslutningar", "Test forbindelser", "Test connections");
            L("Lagre innstillinger", "Spara inställningar", "Gem indstillinger", "Save settings");
            L("Innstillinger lagret", "Inställningar sparade", "Indstillinger gemt", "Settings saved");
            L("Valider mapping", "Validera mappning", "Valider mapping", "Validate mapping");
            L("Last mapping på nytt", "Läs in mappning igen", "Indlæs mapping igen", "Reload mapping");
            L("Ta backup av VB-databasen", "Säkerhetskopiera VB-databasen", "Tag backup af VB-databasen", "Back up the VB database");
            L("Gjenopprett VB-databasen", "Återställ VB-databasen", "Gendan VB-databasen", "Restore the VB database");
            L("Prøvekjøring – alt rulles tilbake etter kjøring", "Testkörning – allt rullas tillbaka efter körning", "Prøvekørsel – alt rulles tilbage efter kørsel", "Trial run – everything is rolled back afterwards");
            L("Kjør databasetriggere i Visma Business under import", "Kör databastriggers i Visma Business vid import", "Kør databasetriggere i Visma Business under import", "Run database triggers in Visma Business during import");
            L("Brukerveiledning (PDF)", "Användarhandbok (PDF)", "Brugervejledning (PDF)", "User guide (PDF)");
            L("Push til GitHub", "Pusha till GitHub", "Push til GitHub", "Push to GitHub");
            L("Arkiverer en testet versjon av programmet i GitHub-repoet: commit, versjonsmerke og push.\nLogg, innstillinger og nummerkart sendes aldri.",
              "Arkiverar en testad version av programmet i GitHub-repot: commit, versionstagg och push.\nLogg, inställningar och nummerkartor skickas aldrig.",
              "Arkiverer en testet version af programmet i GitHub-repoet: commit, versionsmærke og push.\nLog, indstillinger og nummertabeller sendes aldrig.",
              "Archives a tested version of the program in the GitHub repository: commit, version tag and push.\nLogs, settings and number maps are never sent.");
            L("Importsteg", "Importsteg", "Importtrin", "Import steps");
            L("Kjør alle aktive steg", "Kör alla aktiva steg", "Kør alle aktive trin", "Run all active steps");
            L("Avstem M3 mot Visma Business", "Stäm av M3 mot Visma Business", "Afstem M3 mod Visma Business", "Reconcile M3 with Visma Business");
            L("Stopp", "Stoppa", "Stop", "Stop");
            L("Stopp forespurt …", "Stopp begärt …", "Stop anmodet …", "Stop requested …");
            L("Aktivitetsvinduet. Kopier inn feil og mangler herfra og inn til Claude for videre utvikling.",
              "Aktivitetsfönstret. Kopiera fel och brister härifrån till Claude för vidareutveckling.",
              "Aktivitetsvinduet. Kopiér fejl og mangler herfra og ind til Claude til videre udvikling.",
              "Activity window. Copy errors and gaps from here to Claude for further development.");
            L("Klar", "Klar", "Klar", "Ready");
            L("SKARP KJØRING – data lagres i Visma Business", "SKARP KÖRNING – data sparas i Visma Business", "SKARP KØRSEL – data gemmes i Visma Business", "LIVE RUN – data is saved in Visma Business");
            L("Kunne ikke lagre språkvalget i innstillinger.json: {0}", "Kunde inte spara språkvalet i innstillinger.json: {0}", "Kunne ikke gemme sprogvalget i innstillinger.json: {0}", "Could not save the language choice in innstillinger.json: {0}");
            L("Språket er endret til norsk.", "Språket är ändrat till svenska.", "Sproget er ændret til dansk.", "The language is now English.");
            L("Finner ikke {0}. Åpner den norske brukerveiledningen.", "Hittar inte {0}. Öppnar den norska användarhandboken.", "Kan ikke finde {0}. Åbner den norske brugervejledning.", "Cannot find {0}. Opening the Norwegian user guide.");
            L("Finner ikke {0}", "Hittar inte {0}", "Kan ikke finde {0}", "Cannot find {0}");
            L("Brukerveiledning", "Användarhandbok", "Brugervejledning", "User guide");
            L("Kunne ikke åpne brukerveiledningen: {0}", "Kunde inte öppna användarhandboken: {0}", "Kunne ikke åbne brugervejledningen: {0}", "Could not open the user guide: {0}");
            L("Git for Windows er ikke installert på denne maskinen. Det trengs for å sende programmet til GitHub.\n\nVil du åpne nedlastingssiden?",
              "Git for Windows är inte installerat på den här datorn. Det behövs för att skicka programmet till GitHub.\n\nVill du öppna nedladdningssidan?",
              "Git for Windows er ikke installeret på denne maskine. Det skal bruges for at sende programmet til GitHub.\n\nVil du åbne downloadsiden?",
              "Git for Windows is not installed on this computer. It is needed to send the program to GitHub.\n\nDo you want to open the download page?");
            L("Leser Git-status", "Läser Git-status", "Læser Git-status", "Reading Git status");
            L("Sender til GitHub", "Skickar till GitHub", "Sender til GitHub", "Sending to GitHub");
            L("{0} er arkivert på GitHub: {1}/releases/tag/{0}", "{0} är arkiverad på GitHub: {1}/releases/tag/{0}", "{0} er arkiveret på GitHub: {1}/releases/tag/{0}", "{0} is archived on GitHub: {1}/releases/tag/{0}");
            L("{0} er sendt til GitHub.\n\n{1}", "{0} är skickad till GitHub.\n\n{1}", "{0} er sendt til GitHub.\n\n{1}", "{0} has been sent to GitHub.\n\n{1}");
            L("Sendingen til GitHub feilet. Se loggen for detaljer.", "Sändningen till GitHub misslyckades. Se loggen för detaljer.", "Afsendelsen til GitHub mislykkedes. Se loggen for detaljer.", "Sending to GitHub failed. See the log for details.");
            L("Lastet {0} steg og {1} avstemmingskontroller fra mapping-mappen", "Läste in {0} steg och {1} avstämningskontroller från mapping-mappen", "Indlæste {0} trin og {1} afstemningskontroller fra mapping-mappen", "Loaded {0} steps and {1} reconciliation checks from the mapping folder");
            L("Øvrig", "Övrigt", "Øvrigt", "Other");
            L("Fil/SQL", "Fil/SQL", "Fil/SQL", "File/SQL");
            L("Aktiv/Deaktivert", "Aktiv/Inaktiv", "Aktiv/Deaktiveret", "Active/Inactive");
            L("Forhåndsvis", "Förhandsgranska", "Vis eksempel", "Preview");
            L("Kryss av for at steget skal være med i «Kjør alle aktive steg». Lagres i mapping\\{0}.",
              "Kryssa i för att steget ska ingå i ”Kör alla aktiva steg”. Sparas i mapping\\{0}.",
              "Sæt kryds, hvis trinnet skal være med i »Kør alle aktive trin«. Gemmes i mapping\\{0}.",
              "Tick to include the step in “Run all active steps”. Saved in mapping\\{0}.");
            L("deaktivert", "inaktiverad", "deaktiveret", "disabled");
            L("fil: {0}", "fil: {0}", "fil: {0}", "file: {0}");
            L("ikke valgt", "inte vald", "ikke valgt", "not selected");
            L("Kilde: fil {0}", "Källa: fil {0}", "Kilde: fil {0}", "Source: file {0}");
            L("(ikke valgt)", "(inte vald)", "(ikke valgt)", "(not selected)");
            L("Kilde: M3 (SQL)", "Källa: M3 (SQL)", "Kilde: M3 (SQL)", "Source: M3 (SQL)");
            L("Fil/SQL: avkrysset henter steget data fra M3 med SQL. Uten kryss hentes data fra en CSV- eller Excel-fil,\nder overskriftene heter som M3-kolonnene i mappingen. Valget og filen huskes i konfig\\innstillinger.json.",
              "Fil/SQL: ikryssad hämtar steget data från M3 med SQL. Utan kryss hämtas data från en CSV- eller Excel-fil,\ndär rubrikerna heter som M3-kolumnerna i mappningen. Valet och filen sparas i konfig\\innstillinger.json.",
              "Fil/SQL: med kryds henter trinnet data fra M3 med SQL. Uden kryds hentes data fra en CSV- eller Excel-fil,\nhvor overskrifterne hedder som M3-kolonnerne i mappingen. Valget og filen huskes i konfig\\innstillinger.json.",
              "File/SQL: ticked, the step reads data from M3 with SQL. Unticked, it reads a CSV or Excel file\nwhose headers are named like the M3 columns in the mapping. The choice and the file are remembered in konfig\\innstillinger.json.");
            L("{0}\n\nMål: {1}\nFil: mapping\\{2}\n{3}", "{0}\n\nMål: {1}\nFil: mapping\\{2}\n{3}", "{0}\n\nMål: {1}\nFil: mapping\\{2}\n{3}", "{0}\n\nTarget: {1}\nFile: mapping\\{2}\n{3}");
            L("Merk: {0}", "Obs: {0}", "Bemærk: {0}", "Note: {0}");
            L("Velg fil for «{0}» (overskrifter som M3-kolonnene)", "Välj fil för ”{0}” (rubriker som M3-kolumnerna)", "Vælg fil til »{0}« (overskrifter som M3-kolonnerne)", "Choose a file for “{0}” (headers like the M3 columns)");
            L("«{0}»: ingen fil valgt, steget henter fortsatt fra M3.", "”{0}”: ingen fil vald, steget hämtar fortfarande från M3.", "»{0}«: ingen fil valgt, trinnet henter stadig fra M3.", "“{0}”: no file selected, the step still reads from M3.");
            L("«{0}» henter fra M3 med SQL (lagret i konfig\\innstillinger.json)", "”{0}” hämtar från M3 med SQL (sparat i konfig\\innstillinger.json)", "»{0}« henter fra M3 med SQL (gemt i konfig\\innstillinger.json)", "“{0}” reads from M3 with SQL (saved in konfig\\innstillinger.json)");
            L("«{0}» henter fra filen {1} (lagret i konfig\\innstillinger.json)", "”{0}” hämtar från filen {1} (sparat i konfig\\innstillinger.json)", "»{0}« henter fra filen {1} (gemt i konfig\\innstillinger.json)", "“{0}” reads from the file {1} (saved in konfig\\innstillinger.json)");
            L("Kunne ikke lagre kilden for «{0}» i innstillinger.json: {1}", "Kunde inte spara källan för ”{0}” i innstillinger.json: {1}", "Kunne ikke gemme kilden for »{0}« i innstillinger.json: {1}", "Could not save the source for “{0}” in innstillinger.json: {1}");
            L("«{0}» er aktivert (lagret i mapping\\{1})", "”{0}” är aktiverad (sparat i mapping\\{1})", "»{0}« er aktiveret (gemt i mapping\\{1})", "“{0}” is enabled (saved in mapping\\{1})");
            L("«{0}» er deaktivert (lagret i mapping\\{1})", "”{0}” är inaktiverad (sparat i mapping\\{1})", "»{0}« er deaktiveret (gemt i mapping\\{1})", "“{0}” is disabled (saved in mapping\\{1})");
            L("Kunne ikke lagre «{0}» i {1}: {2}", "Kunde inte spara ”{0}” i {1}: {2}", "Kunne ikke gemme »{0}« i {1}: {2}", "Could not save “{0}” in {1}: {2}");
            L("Stoppet av bruker. Steget ble rullet tilbake.", "Stoppat av användaren. Steget rullades tillbaka.", "Stoppet af brugeren. Trinnet blev rullet tilbage.", "Stopped by the user. The step was rolled back.");
            L("Stoppet", "Stoppad", "Stoppet", "Stopped");
            L("Feil – se logg", "Fel – se logg", "Fejl – se log", "Error – see log");
            L("{0} på {1}", "{0} på {1}", "{0} på {1}", "{0} on {1}");
            L("{0} skrives til Visma Business-databasen «{1}».\n\nHar du tatt backup? Fortsette?",
              "{0} skrivs till Visma Business-databasen ”{1}”.\n\nHar du tagit en säkerhetskopia? Fortsätta?",
              "{0} skrives til Visma Business-databasen »{1}«.\n\nHar du taget backup? Fortsæt?",
              "{0} will be written to the Visma Business database “{1}”.\n\nHave you taken a backup? Continue?");
            L("Skarp kjøring", "Skarp körning", "Skarp kørsel", "Live run");
            L("{0} er deaktivert. Kryss av for steget for å aktivere det.", "{0} är inaktiverad. Kryssa i steget för att aktivera det.", "{0} er deaktiveret. Sæt kryds ved trinnet for at aktivere det.", "{0} is disabled. Tick the step to enable it.");
            L("{0}: {1:N0} rader lest", "{0}: {1:N0} rader lästa", "{0}: {1:N0} rækker læst", "{0}: {1:N0} rows read");
            L("«{0}»: {1}", "”{0}”: {1}", "»{0}«: {1}", "“{0}”: {1}");
            L("Ingen steg er aktive. Kryss av for stegene som skal kjøres.", "Inga steg är aktiva. Kryssa i de steg som ska köras.", "Ingen trin er aktive. Sæt kryds ved de trin, der skal køres.", "No steps are enabled. Tick the steps to run.");
            L("Alle {0} aktive steg", "Alla {0} aktiva steg", "Alle {0} aktive trin", "All {0} active steps");
            L("Kjører alle steg", "Kör alla steg", "Kører alle trin", "Running all steps");
            L("Merk: i prøvekjøring rulles hvert steg tilbake, så steg som slår opp i tidligere steg kan melde feil.",
              "Obs: vid testkörning rullas varje steg tillbaka, så steg som slår upp i tidigare steg kan rapportera fel.",
              "Bemærk: ved prøvekørsel rulles hvert trin tilbage, så trin, der slår op i tidligere trin, kan melde fejl.",
              "Note: in a trial run each step is rolled back, so steps that look up earlier steps may report errors.");
            L("Alle steg er kjørt.", "Alla steg är körda.", "Alle trin er kørt.", "All steps have run.");
            L("kjører …", "kör …", "kører …", "running …");
            L("stoppet", "stoppad", "stoppet", "stopped");
            L("feilet", "misslyckades", "mislykkedes", "failed");
            L("Prøve: {0:N0} skrevet", "Test: {0:N0} skrivna", "Prøve: {0:N0} skrevet", "Trial: {0:N0} written");
            L("{0:N0} skrevet", "{0:N0} skrivna", "{0:N0} skrevet", "{0:N0} written");
            L("{0:N0} feil", "{0:N0} fel", "{0:N0} fejl", "{0:N0} errors");
            L("Forhåndsviser {0}", "Förhandsgranskar {0}", "Viser eksempel på {0}", "Previewing {0}");
            L("filen {0}", "filen {0}", "filen {0}", "the file {0}");
            L("Forhåndsvisning – {0} → {1}", "Förhandsgranskning – {0} → {1}", "Eksempel – {0} → {1}", "Preview – {0} → {1}");
            L("De første {0} radene fra {2}, slik de blir i Visma Business. {1} rader har merknader i kolonnen _Feil. Ingenting er skrevet.",
              "De första {0} raderna från {2}, så som de blir i Visma Business. {1} rader har anmärkningar i kolumnen _Fel. Inget har skrivits.",
              "De første {0} rækker fra {2}, som de bliver i Visma Business. {1} rækker har bemærkninger i kolonnen _Fejl. Intet er skrevet.",
              "The first {0} rows from {2}, as they will be in Visma Business. {1} rows have remarks in the _Error column. Nothing has been written.");
            L("Tester tilkoblinger", "Testar anslutningar", "Tester forbindelser", "Testing connections");
            L("Validerer mapping", "Validerar mappning", "Validerer mapping", "Validating mapping");
            L("Validerer mapping mot M3 og Visma Business …", "Validerar mappning mot M3 och Visma Business …", "Validerer mapping mod M3 og Visma Business …", "Validating mapping against M3 and Visma Business …");
            L("Alle steg er validert uten feil.", "Alla steg är validerade utan fel.", "Alle trin er valideret uden fejl.", "All steps validated without errors.");
            L("Validering fant {0} feil. Rett mapping-filene og trykk «Last mapping på nytt».", "Valideringen hittade {0} fel. Rätta mapping-filerna och klicka på ”Läs in mappning igen”.", "Valideringen fandt {0} fejl. Ret mapping-filerne, og tryk på »Indlæs mapping igen«.", "Validation found {0} errors. Fix the mapping files and click “Reload mapping”.");
            L("Avstemmer", "Stämmer av", "Afstemmer", "Reconciling");
            L("Differanse = Visma Business − kilden. Kilden er M3, eller filen når steget er importert fra fil (kolonnen Kilde). Kontrollene ligger i mapping\\avstemming.json.",
              "Differens = Visma Business − källan. Källan är M3, eller filen när steget är importerat från fil (kolumnen Källa). Kontrollerna finns i mapping\\avstemming.json.",
              "Difference = Visma Business − kilden. Kilden er M3, eller filen når trinnet er importeret fra fil (kolonnen Kilde). Kontrollerne ligger i mapping\\avstemming.json.",
              "Difference = Visma Business − source. The source is M3, or the file when the step was imported from a file (column Source). The checks are in mapping\\avstemming.json.");
            L("Tar backup", "Säkerhetskopierar", "Tager backup", "Backing up");
            L("Tar backup av Visma Business-databasen …", "Säkerhetskopierar Visma Business-databasen …", "Tager backup af Visma Business-databasen …", "Backing up the Visma Business database …");
            L("Backup lagret på SQL-serveren: {0}", "Säkerhetskopia sparad på SQL-servern: {0}", "Backup gemt på SQL-serveren: {0}", "Backup saved on the SQL server: {0}");
            L("VB-database er ikke fylt inn.", "VB-databas är inte ifylld.", "VB-database er ikke udfyldt.", "VB database is not filled in.");
            L("Finner backupmappen", "Hittar backupmappen", "Finder backupmappen", "Finding the backup folder");
            L("Velg backup som skal gjenopprettes over {0}", "Välj säkerhetskopia som ska återställas över {0}", "Vælg backup, der skal gendannes over {0}", "Choose the backup to restore over {0}");
            L("SQL Server-backup (*.bak)|*.bak|Alle filer (*.*)|*.*", "SQL Server-säkerhetskopia (*.bak)|*.bak|Alla filer (*.*)|*.*", "SQL Server-backup (*.bak)|*.bak|Alle filer (*.*)|*.*", "SQL Server backup (*.bak)|*.bak|All files (*.*)|*.*");
            L("Leser backupfilen", "Läser säkerhetskopian", "Læser backupfilen", "Reading the backup file");
            L("Gjenoppretting avbrutt.", "Återställning avbruten.", "Gendannelse afbrudt.", "Restore cancelled.");
            L("Gjenoppretter {0}", "Återställer {0}", "Gendanner {0}", "Restoring {0}");
            L("Tar backup av nåværende database før gjenoppretting …", "Säkerhetskopierar nuvarande databas före återställning …", "Tager backup af den nuværende database før gendannelse …", "Backing up the current database before restoring …");
            L("Gjenoppretter {0} fra {1} (tatt {2:dd.MM.yyyy HH:mm:ss}) …", "Återställer {0} från {1} (tagen {2:dd.MM.yyyy HH:mm:ss}) …", "Gendanner {0} fra {1} (taget {2:dd.MM.yyyy HH:mm:ss}) …", "Restoring {0} from {1} (taken {2:dd.MM.yyyy HH:mm:ss}) …");
            L("{0} er gjenopprettet fra {1}.", "{0} är återställd från {1}.", "{0} er gendannet fra {1}.", "{0} has been restored from {1}.");

            // ---------------------------------------------------------------- dialogene
            L("Databasen «{0}» på {1} overskrives med innholdet i backupen. Alle tilkoblinger mot databasen kobles fra, og arbeid som ikke er lagret i Visma Business går tapt.",
              "Databasen ”{0}” på {1} skrivs över med innehållet i säkerhetskopian. Alla anslutningar mot databasen kopplas från, och arbete som inte är sparat i Visma Business går förlorat.",
              "Databasen »{0}« på {1} overskrives med indholdet af backuppen. Alle forbindelser til databasen afbrydes, og arbejde, der ikke er gemt i Visma Business, går tabt.",
              "The database “{0}” on {1} will be overwritten with the contents of the backup. All connections to the database are closed, and work not saved in Visma Business is lost.");
            L("Backupfil", "Säkerhetskopia", "Backupfil", "Backup file");
            L("Tatt", "Tagen", "Taget", "Taken");
            L("ukjent", "okänd", "ukendt", "unknown");
            L("Tatt av database", "Tagen av databas", "Taget af database", "Taken from database");
            L("Overskriver", "Skriver över", "Overskriver", "Overwrites");
            L("Backupen er tatt av en annen database ({0}).", "Säkerhetskopian är tagen av en annan databas ({0}).", "Backuppen er taget af en anden database ({0}).", "The backup was taken from another database ({0}).");
            L("Filen inneholder {0} backuper. Den første gjenopprettes.", "Filen innehåller {0} säkerhetskopior. Den första återställs.", "Filen indeholder {0} backupper. Den første gendannes.", "The file contains {0} backups. The first one is restored.");
            L("SQL Server kjører på en annen maskin. Stien til filen må finnes på SQL-serveren.", "SQL Server körs på en annan dator. Sökvägen till filen måste finnas på SQL-servern.", "SQL Server kører på en anden maskine. Stien til filen skal findes på SQL-serveren.", "SQL Server runs on another computer. The file path must exist on the SQL server.");
            L("Ta backup av nåværende database først", "Säkerhetskopiera nuvarande databas först", "Tag backup af den nuværende database først", "Back up the current database first");
            L("Skriv databasenavnet «{0}» for å bekrefte:", "Skriv databasnamnet ”{0}” för att bekräfta:", "Skriv databasenavnet »{0}« for at bekræfte:", "Type the database name “{0}” to confirm:");
            L("Avbryt", "Avbryt", "Annullér", "Cancel");
            L("Gjenopprett", "Återställ", "Gendan", "Restore");
            L("Første gang: programmappen gjøres til et Git-repo og kobles til GitHub. Repoet på GitHub må finnes og være tomt.",
              "Första gången: programmappen görs till ett Git-repo och kopplas till GitHub. Repot på GitHub måste finnas och vara tomt.",
              "Første gang: programmappen gøres til et Git-repo og forbindes med GitHub. Repoet på GitHub skal findes og være tomt.",
              "First time: the program folder becomes a Git repository and is connected to GitHub. The repository on GitHub must exist and be empty.");
            L("Gren: {0}   ·   Siste versjon: {1}   ·   {2} endrede filer", "Gren: {0}   ·   Senaste version: {1}   ·   {2} ändrade filer", "Gren: {0}   ·   Seneste version: {1}   ·   {2} ændrede filer", "Branch: {0}   ·   Latest version: {1}   ·   {2} changed files");
            L("ingen", "ingen", "ingen", "none");
            L("GitHub-repo", "GitHub-repo", "GitHub-repo", "GitHub repository");
            L("Versjon", "Version", "Version", "Version");
            L("Programmets versjonsnummer, slik det vises øverst i vinduet. Endres i src\\Versjon.cs.", "Programmets versionsnummer, så som det visas överst i fönstret. Ändras i src\\Versjon.cs.", "Programmets versionsnummer, som det vises øverst i vinduet. Ændres i src\\Versjon.cs.", "The program's version number, as shown at the top of the window. Changed in src\\Versjon.cs.");
            L("Hva er endret og testet", "Vad är ändrat och testat", "Hvad er ændret og testet", "What was changed and tested");
            L("Ditt navn", "Ditt namn", "Dit navn", "Your name");
            L("Din e-post", "Din e-post", "Din e-mail", "Your e-mail");
            L("Denne versjonen er testet (enhetstester, Valider mapping og prøvekjøring)", "Den här versionen är testad (enhetstester, Validera mappning och testkörning)", "Denne version er testet (enhedstest, Valider mapping og prøvekørsel)", "This version has been tested (unit tests, Validate mapping and trial run)");
            L("Logg, innstillinger, nummerkart og exe-filen sendes ikke.", "Logg, inställningar, nummerkartor och exe-filen skickas inte.", "Log, indstillinger, nummertabeller og exe-filen sendes ikke.", "Logs, settings, number maps and the exe file are not sent.");
            L("Fyll inn navn og en gyldig e-postadresse. De står som forfatter av versjonen på GitHub.", "Fyll i namn och en giltig e-postadress. De står som författare av versionen på GitHub.", "Udfyld navn og en gyldig e-mailadresse. De står som forfatter af versionen på GitHub.", "Enter a name and a valid e-mail address. They are shown as the author of the version on GitHub.");
            L("Eksporter CSV", "Exportera CSV", "Eksportér CSV", "Export CSV");
            L("eksport", "export", "eksport", "export");

            // ---------------------------------------------------------------- logg og feilfil
            L("INFO", "INFO", "INFO", "INFO");
            L("ADVAR", "VARN", "ADVAR", "WARN");
            L("FEIL", "FEL", "FEJL", "ERROR");
            L("Nokkel;Feil;Kilderad", "Nyckel;Fel;Källrad", "Nøgle;Fejl;Kilderække", "Key;Error;Source row");

            // ---------------------------------------------------------------- innstillinger og mapping
            L("SQL-instans er ikke fylt inn.", "SQL-instans är inte ifylld.", "SQL-instans er ikke udfyldt.", "SQL instance is not filled in.");
            L("Database for {0} er ikke fylt inn.", "Databas för {0} är inte ifylld.", "Database for {0} er ikke udfyldt.", "Database for {0} is not filled in.");
            L("SQL-login er ikke fylt inn.", "SQL-inloggning är inte ifylld.", "SQL-login er ikke udfyldt.", "SQL login is not filled in.");
            L("Finner ikke mappen {0}", "Hittar inte mappen {0}", "Kan ikke finde mappen {0}", "Cannot find the folder {0}");
            L("{0}: ugyldig JSON ({1})", "{0}: ogiltig JSON ({1})", "{0}: ugyldig JSON ({1})", "{0}: invalid JSON ({1})");
            L("{0} er ikke en gyldig mapping-fil.", "{0} är inte en giltig mapping-fil.", "{0} er ikke en gyldig mapping-fil.", "{0} is not a valid mapping file.");

            // ---------------------------------------------------------------- motoren
            L("lest {0:N0}, skrevet {1:N0}, hoppet over {2:N0}, feil {3:N0} ({4:mm\\:ss})", "lästa {0:N0}, skrivna {1:N0}, överhoppade {2:N0}, fel {3:N0} ({4:mm\\:ss})", "læst {0:N0}, skrevet {1:N0}, sprunget over {2:N0}, fejl {3:N0} ({4:mm\\:ss})", "read {0:N0}, written {1:N0}, skipped {2:N0}, errors {3:N0} ({4:mm\\:ss})");
            L("PRØVEKJØRING, rullet tilbake", "TESTKÖRNING, tillbakarullad", "PRØVEKØRSEL, rullet tilbage", "TRIAL RUN, rolled back");
            L("(ingen fil valgt)", "(ingen fil vald)", "(ingen fil valgt)", "(no file selected)");
            L("M3: database {0}, {1:N0} kunder i firma {2}", "M3: databas {0}, {1:N0} kunder i företag {2}", "M3: database {0}, {1:N0} kunder i firma {2}", "M3: database {0}, {1:N0} customers in company {2}");
            L("Visma Business: database {0}", "Visma Business: databas {0}", "Visma Business: database {0}", "Visma Business: database {0}");
            L("{0}: {1} er ikke et heltall", "{0}: {1} är inte ett heltal", "{0}: {1} er ikke et heltal", "{0}: {1} is not a whole number");
            L("Starter «{0}» → {1}", "Startar ”{0}” → {1}", "Starter »{0}« → {1}", "Starting “{0}” → {1}");
            L("prøvekjøring", "testkörning", "prøvekørsel", "trial run");
            L("fra fil {0}", "från fil {0}", "fra fil {0}", "from file {0}");
            L("Måltabellen finnes ikke i Visma Business: {0}", "Måltabellen finns inte i Visma Business: {0}", "Måltabellen findes ikke i Visma Business: {0}", "The target table does not exist in Visma Business: {0}");
            L("Kolonnen {0} finnes ikke i {1}", "Kolumnen {0} finns inte i {1}", "Kolonnen {0} findes ikke i {1}", "The column {0} does not exist in {1}");
            L("{0} har allerede {1:N0} rader. Steget kjøres bare mot en tom tabell, for å hindre dobbel import. Gjenopprett backup for å kjøre på nytt.",
              "{0} har redan {1:N0} rader. Steget körs bara mot en tom tabell, för att förhindra dubbel import. Återställ säkerhetskopian för att köra igen.",
              "{0} har allerede {1:N0} rækker. Trinnet køres kun mod en tom tabel for at undgå dobbelt import. Gendan backup for at køre igen.",
              "{0} already has {1:N0} rows. The step only runs against an empty table, to prevent a double import. Restore the backup to run it again.");
            L("{0:N0} rader finnes fra før i {1}", "{0:N0} rader finns redan i {1}", "{0:N0} rækker findes allerede i {1}", "{0:N0} rows already exist in {1}");
            L("Leser fra filen {0} rad for rad", "Läser från filen {0} rad för rad", "Læser fra filen {0} række for række", "Reading from the file {0} row by row");
            L("Filen {0} mangler kolonnene {1}. Overskriftene i filen må hete som M3-kolonnene i mapping\\{2}.",
              "Filen {0} saknar kolumnerna {1}. Rubrikerna i filen måste heta som M3-kolumnerna i mapping\\{2}.",
              "Filen {0} mangler kolonnerne {1}. Overskrifterne i filen skal hedde som M3-kolonnerne i mapping\\{2}.",
              "The file {0} is missing the columns {1}. The headers in the file must be named like the M3 columns in mapping\\{2}.");
            L("Kildekolonnen {0} finnes ikke i M3-spørringen", "Källkolumnen {0} finns inte i M3-frågan", "Kildekolonnen {0} findes ikke i M3-forespørgslen", "The source column {0} is not in the M3 query");
            L("Tekst kuttet til {0} tegn i {1} (første gang: rad {2})", "Text kortad till {0} tecken i {1} (första gången: rad {2})", "Tekst afkortet til {0} tegn i {1} (første gang: række {2})", "Text truncated to {0} characters in {1} (first time: row {2})");
            L("Stoppet ved første feil: {0}", "Stoppade vid första felet: {0}", "Stoppet ved første fejl: {0}", "Stopped at the first error: {0}");
            L("«{0}» ble rullet tilbake. Ingenting er lagret.", "”{0}” rullades tillbaka. Inget har sparats.", "»{0}« blev rullet tilbage. Intet er gemt.", "“{0}” was rolled back. Nothing has been saved.");
            L("Rader med feil: {0}", "Rader med fel: {0}", "Rækker med fejl: {0}", "Rows with errors: {0}");
            L("_Feil", "_Fel", "_Fejl", "_Error");
            L("_Kilde", "_Källa", "_Kilde", "_Source");
            L("(sekvens)", "(sekvens)", "(sekvens)", "(sequence)");
            L("{0} kuttet", "{0} kortad", "{0} afkortet", "{0} truncated");
            L("{0} finnes ikke i VB", "{0} finns inte i VB", "{0} findes ikke i VB", "{0} does not exist in VB");
            L("måltabellen {0} finnes ikke", "måltabellen {0} finns inte", "måltabellen {0} findes ikke", "the target table {0} does not exist");
            L("VB-kolonne mangler: {0}", "VB-kolumn saknas: {0}", "VB-kolonne mangler: {0}", "VB column missing: {0}");
            L("nøkkelkolonne mangler: {0}", "nyckelkolumn saknas: {0}", "nøglekolonne mangler: {0}", "key column missing: {0}");
            L("{0}: {1} påkrevde kolonner uten mapping får 0/tom tekst ({2})", "{0}: {1} obligatoriska kolumner utan mappning får 0/tom text ({2})", "{0}: {1} obligatoriske kolonner uden mapping får 0/tom tekst ({2})", "{0}: {1} required columns without mapping get 0/empty text ({2})");
            L("{0}: leser fra filen {1}", "{0}: läser från filen {1}", "{0}: læser fra filen {1}", "{0}: reading from the file {1}");
            L("kolonne mangler i filen {0}: {1}", "kolumn saknas i filen {0}: {1}", "kolonne mangler i filen {0}: {1}", "column missing in the file {0}: {1}");
            L("M3-kolonne mangler i spørringen: {0}", "M3-kolumn saknas i frågan: {0}", "M3-kolonne mangler i forespørgslen: {0}", "M3 column missing in the query: {0}");
            L("filen kan ikke leses: {0}", "filen kan inte läsas: {0}", "filen kan ikke læses: {0}", "the file cannot be read: {0}");
            L("M3-spørringen feiler: {0}", "M3-frågan misslyckas: {0}", "M3-forespørgslen fejler: {0}", "the M3 query fails: {0}");
            L("{0} ({1}): mapping OK", "{0} ({1}): mappning OK", "{0} ({1}): mapping OK", "{0} ({1}): mapping OK");
            L("steget «{0}» importeres fra fil, men kontrollen mangler FilVerdi i avstemming.json", "steget ”{0}” importeras från fil, men kontrollen saknar FilVerdi i avstemming.json", "trinnet »{0}« importeres fra fil, men kontrollen mangler FilVerdi i avstemming.json", "the step “{0}” is imported from a file, but the check has no FilVerdi in avstemming.json");
            L("kolonnen {0} mangler i filen", "kolumnen {0} saknas i filen", "kolonnen {0} mangler i filen", "the column {0} is missing in the file");
            L("Avstemming «{0}»: avstemmes mot fil, OK", "Avstämning ”{0}”: stäms av mot fil, OK", "Afstemning »{0}«: afstemmes mod fil, OK", "Reconciliation “{0}”: reconciled against file, OK");
            L("Avstemming «{0}»: {1}", "Avstämning ”{0}”: {1}", "Afstemning »{0}«: {1}", "Reconciliation “{0}”: {1}");
            L("Kontroll", "Kontroll", "Kontrol", "Check");
            L("Kilde", "Källa", "Kilde", "Source");
            L("Nøkkel", "Nyckel", "Nøgle", "Key");
            L("M3 / fil", "M3 / fil", "M3 / fil", "M3 / file");
            L("Differanse", "Differens", "Difference", "Difference");
            L("Status", "Status", "Status", "Status");
            L("IKKE KONTROLLERT: steget «{0}» er importert fra fil, men kontrollen mangler FilVerdi i avstemming.json",
              "INTE KONTROLLERAD: steget ”{0}” är importerat från fil, men kontrollen saknar FilVerdi i avstemming.json",
              "IKKE KONTROLLERET: trinnet »{0}« er importeret fra fil, men kontrollen mangler FilVerdi i avstemming.json",
              "NOT CHECKED: the step “{0}” was imported from a file, but the check has no FilVerdi in avstemming.json");
            L("{0}: avstemmes mot filen {1}", "{0}: stäms av mot filen {1}", "{0}: afstemmes mod filen {1}", "{0}: reconciled against the file {1}");
            L("(total)", "(totalt)", "(total)", "(total)");
            L("AVVIK", "AVVIKELSE", "AFVIGELSE", "DIFFERENCE");
            L("FEIL: {0}", "FEL: {0}", "FEJL: {0}", "ERROR: {0}");
            L("Avstemming: alle {0} kontrollpunkter stemmer", "Avstämning: alla {0} kontrollpunkter stämmer", "Afstemning: alle {0} kontrolpunkter stemmer", "Reconciliation: all {0} check points match");
            L("Avstemming: {0} av {1} kontrollpunkter har avvik", "Avstämning: {0} av {1} kontrollpunkter har avvikelser", "Afstemning: {0} af {1} kontrolpunkter har afvigelser", "Reconciliation: {0} of {1} check points differ");
            L("{0} kontroller er avstemt mot fil i stedet for M3 (se kolonnen Kilde)", "{0} kontroller är avstämda mot fil i stället för M3 (se kolumnen Källa)", "{0} kontroller er afstemt mod fil i stedet for M3 (se kolonnen Kilde)", "{0} checks were reconciled against a file instead of M3 (see the Source column)");
            L("rad {0} i {1}: {2}", "rad {0} i {1}: {2}", "række {0} i {1}: {2}", "row {0} in {1}: {2}");
            L("BackupMappe er ikke satt i innstillinger.json, og SQL Servers standard backupmappe ble ikke funnet.", "BackupMappe är inte angiven i innstillinger.json, och SQL Servers standardmapp för säkerhetskopior hittades inte.", "BackupMappe er ikke angivet i innstillinger.json, og SQL Servers standard backupmappe blev ikke fundet.", "BackupMappe is not set in innstillinger.json, and SQL Server's default backup folder was not found.");
            L("Bruker SQL Servers standard backupmappe: {0}", "Använder SQL Servers standardmapp för säkerhetskopior: {0}", "Bruger SQL Servers standard backupmappe: {0}", "Using SQL Server's default backup folder: {0}");
            L("Kunne ikke opprette backupmappen {0} på SQL-serveren: {1}", "Kunde inte skapa backupmappen {0} på SQL-servern: {1}", "Kunne ikke oprette backupmappen {0} på SQL-serveren: {1}", "Could not create the backup folder {0} on the SQL server: {1}");
            L("Backupen kunne ikke skrives til {0}. Mappen ligger på SQL-serveren ({1}), ikke nødvendigvis på denne maskinen, og SQL Server-tjenesten må ha skrivetilgang til den. Velg en annen BackupMappe i innstillinger.json, eller la den stå tom for å bruke SQL Servers standard backupmappe. SQL Server sa: {2}",
              "Säkerhetskopian kunde inte skrivas till {0}. Mappen ligger på SQL-servern ({1}), inte nödvändigtvis på den här datorn, och SQL Server-tjänsten måste ha skrivrätt till den. Välj en annan BackupMappe i innstillinger.json, eller lämna den tom för att använda SQL Servers standardmapp. SQL Server sa: {2}",
              "Backuppen kunne ikke skrives til {0}. Mappen ligger på SQL-serveren ({1}), ikke nødvendigvis på denne maskine, og SQL Server-tjenesten skal have skriveadgang til den. Vælg en anden BackupMappe i innstillinger.json, eller lad den stå tom for at bruge SQL Servers standard backupmappe. SQL Server sagde: {2}",
              "The backup could not be written to {0}. The folder is on the SQL server ({1}), not necessarily on this computer, and the SQL Server service must have write access to it. Choose another BackupMappe in innstillinger.json, or leave it empty to use SQL Server's default backup folder. SQL Server said: {2}");
            L("Fant ingen backup i filen {0}", "Hittade ingen säkerhetskopia i filen {0}", "Fandt ingen backup i filen {0}", "No backup found in the file {0}");
            L("Ingen backupfil er valgt.", "Ingen säkerhetskopia är vald.", "Ingen backupfil er valgt.", "No backup file selected.");
            L("Filen inneholder ikke en full databasebackup, og kan ikke gjenopprettes alene.", "Filen innehåller inte en fullständig databaskopia och kan inte återställas ensam.", "Filen indeholder ikke en fuld databasebackup og kan ikke gendannes alene.", "The file does not contain a full database backup and cannot be restored on its own.");
            L("Kobler fra {0} aktive tilkoblinger mot {1}", "Kopplar från {0} aktiva anslutningar mot {1}", "Afbryder {0} aktive forbindelser til {1}", "Closing {0} active connections to {1}");
            L("Gjenoppretter {0} fra {1} …", "Återställer {0} från {1} …", "Gendanner {0} fra {1} …", "Restoring {0} from {1} …");
            L("Backupen er tatt av en database med andre datafiler, og kan ikke legges over {0} uten å flytte filene (WITH MOVE). Gjenopprett den med SQL Server Management Studio. SQL Server sa: {1}",
              "Säkerhetskopian är tagen av en databas med andra datafiler och kan inte läggas över {0} utan att filerna flyttas (WITH MOVE). Återställ den med SQL Server Management Studio. SQL Server sa: {1}",
              "Backuppen er taget af en database med andre datafiler og kan ikke lægges over {0} uden at flytte filerne (WITH MOVE). Gendan den med SQL Server Management Studio. SQL Server sagde: {1}",
              "The backup was taken from a database with other data files and cannot be restored over {0} without moving the files (WITH MOVE). Restore it with SQL Server Management Studio. SQL Server said: {1}");
            L("Kunne ikke sette databasen tilbake til flerbruker: {0}", "Kunde inte återställa databasen till fleranvändarläge: {0}", "Kunne ikke sætte databasen tilbage til flerbrugertilstand: {0}", "Could not set the database back to multi-user: {0}");

            // ---------------------------------------------------------------- fil som kilde
            L("CSV eller Excel (*.csv;*.txt;*.xlsx)|*.csv;*.txt;*.xlsx|CSV (*.csv;*.txt)|*.csv;*.txt|Excel (*.xlsx)|*.xlsx|Alle filer (*.*)|*.*",
              "CSV eller Excel (*.csv;*.txt;*.xlsx)|*.csv;*.txt;*.xlsx|CSV (*.csv;*.txt)|*.csv;*.txt|Excel (*.xlsx)|*.xlsx|Alla filer (*.*)|*.*",
              "CSV eller Excel (*.csv;*.txt;*.xlsx)|*.csv;*.txt;*.xlsx|CSV (*.csv;*.txt)|*.csv;*.txt|Excel (*.xlsx)|*.xlsx|Alle filer (*.*)|*.*",
              "CSV or Excel (*.csv;*.txt;*.xlsx)|*.csv;*.txt;*.xlsx|CSV (*.csv;*.txt)|*.csv;*.txt|Excel (*.xlsx)|*.xlsx|All files (*.*)|*.*");
            L("Ingen fil er valgt.", "Ingen fil är vald.", "Ingen fil er valgt.", "No file selected.");
            L("Finner ikke filen {0}. Kryss av for SQL og fjern krysset igjen for å velge filen på nytt.", "Hittar inte filen {0}. Kryssa i SQL och ta bort krysset igen för att välja filen på nytt.", "Kan ikke finde filen {0}. Sæt kryds ved SQL, og fjern krydset igen for at vælge filen på ny.", "Cannot find the file {0}. Tick SQL and untick it again to choose the file again.");
            L("Det gamle Excel-formatet .xls støttes ikke. Lagre filen som .xlsx eller CSV.", "Det gamla Excel-formatet .xls stöds inte. Spara filen som .xlsx eller CSV.", "Det gamle Excel-format .xls understøttes ikke. Gem filen som .xlsx eller CSV.", "The old Excel format .xls is not supported. Save the file as .xlsx or CSV.");
            L("Kunne ikke lese {0}. Er den åpen i Excel? {1}", "Kunde inte läsa {0}. Är den öppen i Excel? {1}", "Kunne ikke læse {0}. Er den åben i Excel? {1}", "Could not read {0}. Is it open in Excel? {1}");
            L("{0} er tom. Første rad skal være overskrifter med M3-kolonnenavnene.", "{0} är tom. Första raden ska vara rubriker med M3-kolumnnamnen.", "{0} er tom. Første række skal være overskrifter med M3-kolonnenavnene.", "{0} is empty. The first row must be headers with the M3 column names.");
            L("Kolonnen «{0}» finnes to ganger i overskriftsraden i {1}.", "Kolumnen ”{0}” finns två gånger i rubrikraden i {1}.", "Kolonnen »{0}« findes to gange i overskriftsrækken i {1}.", "The column “{0}” appears twice in the header row of {1}.");
            L("Rad {0} i {1} har flere kolonner ({2}) enn overskriftsraden ({3}).", "Rad {0} i {1} har fler kolumner ({2}) än rubrikraden ({3}).", "Række {0} i {1} har flere kolonner ({2}) end overskriftsrækken ({3}).", "Row {0} in {1} has more columns ({2}) than the header row ({3}).");
            L("Kolonnen {0} finnes ikke i {1}.", "Kolumnen {0} finns inte i {1}.", "Kolonnen {0} findes ikke i {1}.", "The column {0} does not exist in {1}.");
            L("Ingen rad er lest.", "Ingen rad är läst.", "Ingen række er læst.", "No row has been read.");
            L("{0}: anførselstegn som ikke er lukket, fra rad {1}.", "{0}: citattecken som inte är stängt, från rad {1}.", "{0}: anførselstegn, der ikke er lukket, fra række {1}.", "{0}: unclosed quotation mark, from row {1}.");
            L("{0} er ikke en gyldig .xlsx-fil.", "{0} är inte en giltig .xlsx-fil.", "{0} er ikke en gyldig .xlsx-fil.", "{0} is not a valid .xlsx file.");
            L("Finner ikke arket {0} i {1}.", "Hittar inte bladet {0} i {1}.", "Kan ikke finde arket {0} i {1}.", "Cannot find the sheet {0} in {1}.");
            L("Filen mangler xl/workbook.xml og er ikke en gyldig .xlsx-fil.", "Filen saknar xl/workbook.xml och är inte en giltig .xlsx-fil.", "Filen mangler xl/workbook.xml og er ikke en gyldig .xlsx-fil.", "The file has no xl/workbook.xml and is not a valid .xlsx file.");
            L("Excel-filen har ingen ark.", "Excel-filen har inga blad.", "Excel-filen har ingen ark.", "The Excel file has no sheets.");

            // ---------------------------------------------------------------- mappingvinduet (Se/Endre mapping)
            L("Se/Endre mapping", "Visa/ändra mappning", "Se/ret mapping", "View/edit mapping");
            L("Vis og endre hvilke felt i Visma Business som hentes fra hvilke felt i M3 eller importfilen. Lagres i mapping\\{0}.",
              "Visa och ändra vilka fält i Visma Business som hämtas från vilka fält i M3 eller importfilen. Sparas i mapping\\{0}.",
              "Se og ret hvilke felter i Visma Business der hentes fra hvilke felter i M3 eller importfilen. Gemmes i mapping\\{0}.",
              "View and edit which Visma Business fields are taken from which fields in M3 or the import file. Saved in mapping\\{0}.");
            L("Se/Endre mapping – {0}", "Visa/ändra mappning – {0}", "Se/ret mapping – {0}", "View/edit mapping – {0}");
            L("M3 (SQL)", "M3 (SQL)", "M3 (SQL)", "M3 (SQL)");
            L("Mål: tabellen {0} i Visma Business   ·   Kilde: {1}   ·   Lagres i mapping\\{2}",
              "Mål: tabellen {0} i Visma Business   ·   Källa: {1}   ·   Sparas i mapping\\{2}",
              "Mål: tabellen {0} i Visma Business   ·   Kilde: {1}   ·   Gemmes i mapping\\{2}",
              "Target: the table {0} in Visma Business   ·   Source: {1}   ·   Saved in mapping\\{2}");
            L("Importfil ({0})", "Importfil ({0})", "Importfil ({0})", "Import file ({0})");
            L("Navn i Visma Business", "Namn i Visma Business", "Navn i Visma Business", "Name in Visma Business");
            L("Transformasjon", "Transformation", "Transformation", "Transformation");
            L("M3-kolonnen: kolonnenavnet i M3 eller importfilen, =verdi for en fast verdi, eller #max / #tall for fortløpende nummer. Tøm en linje (eller merk den og trykk Delete) for å fjerne mappingen.\nTransformasjon: behandling av verdien, kjedet med |, f.eks. trim|lookup:land. Tom = verdien kopieres som den er. Kontroller med Valider mapping etter lagring.",
              "M3-kolumnen: kolumnnamnet i M3 eller importfilen, =värde för ett fast värde, eller #max / #tal för löpande nummer. Töm en rad (eller markera den och tryck Delete) för att ta bort mappningen.\nTransformation: behandling av värdet, kedjad med |, t.ex. trim|lookup:land. Tom = värdet kopieras som det är. Kontrollera med Validera mappning efter att du sparat.",
              "M3-kolonnen: kolonnenavnet i M3 eller importfilen, =værdi for en fast værdi, eller #max / #tal for fortløbende nummer. Tøm en linje (eller markér den, og tryk Delete) for at fjerne mappingen.\nTransformation: behandling af værdien, kædet med |, f.eks. trim|lookup:land. Tom = værdien kopieres, som den er. Kontrollér med Valider mapping, når du har gemt.",
              "M3 column: the column name in M3 or the import file, =value for a fixed value, or #max / #number for sequential numbers. Clear a line (or select it and press Delete) to remove the mapping.\nTransformation: processing of the value, chained with |, e.g. trim|lookup:land. Empty = the value is copied as is. Check with Validate mapping after saving.");
            L("M3-spørring (KildeSql) – brukes ikke når steget henter fra fil", "M3-fråga (KildeSql) – används inte när steget hämtar från fil", "M3-forespørgsel (KildeSql) – bruges ikke, når trinnet henter fra fil", "M3 query (KildeSql) – not used when the step reads from a file");
            L("Lagre", "Spara", "Gem", "Save");
            L("Mappingen er ikke lagret:", "Mappningen är inte sparad:", "Mappingen er ikke gemt:", "The mapping has not been saved:");
            L("Lagre likevel?", "Spara ändå?", "Gem alligevel?", "Save anyway?");
            L("Kunne ikke lagre mapping\\{0}: {1}", "Kunde inte spara mapping\\{0}: {1}", "Kunne ikke gemme mapping\\{0}: {1}", "Could not save mapping\\{0}: {1}");
            L("Mappingen for «{0}» er lagret i mapping\\{1} ({2} felt).", "Mappningen för ”{0}” är sparad i mapping\\{1} ({2} fält).", "Mappingen for »{0}« er gemt i mapping\\{1} ({2} felter).", "The mapping for “{0}” is saved in mapping\\{1} ({2} fields).");
            L("Linje {0}: feltet i Visma Business mangler.", "Rad {0}: fältet i Visma Business saknas.", "Linje {0}: feltet i Visma Business mangler.", "Line {0}: the Visma Business field is missing.");
            L("Linje {0}: «{1}» er mappet mer enn én gang.", "Rad {0}: ”{1}” är mappat mer än en gång.", "Linje {0}: »{1}« er mappet mere end én gang.", "Line {0}: “{1}” is mapped more than once.");
            L("Linje {0}: «{1}» er ikke en gyldig sekvens. Skriv #max eller et heltall, f.eks. #1000.", "Rad {0}: ”{1}” är inte en giltig sekvens. Skriv #max eller ett heltal, t.ex. #1000.", "Linje {0}: »{1}« er ikke en gyldig sekvens. Skriv #max eller et heltal, f.eks. #1000.", "Line {0}: “{1}” is not a valid sequence. Enter #max or a whole number, e.g. #1000.");
            L("Linje {0}: «{1}» mangler felt i M3-kolonnen (kolonnenavn, =fast verdi eller #max).", "Rad {0}: ”{1}” saknar fält i M3-kolumnen (kolumnnamn, =fast värde eller #max).", "Linje {0}: »{1}« mangler felt i M3-kolonnen (kolonnenavn, =fast værdi eller #max).", "Line {0}: “{1}” has no field in the M3 column (column name, =fixed value or #max).");
            L("Mappingen må ha minst én linje.", "Mappningen måste ha minst en rad.", "Mappingen skal have mindst én linje.", "The mapping must have at least one line.");
            L("Disse kolonnene finnes ikke i importfilen: {0}", "Dessa kolumner finns inte i importfilen: {0}", "Disse kolonner findes ikke i importfilen: {0}", "These columns do not exist in the import file: {0}");
            L("Nøkkelfeltet er ikke mappet: {0}", "Nyckelfältet är inte mappat: {0}", "Nøglefeltet er ikke mappet: {0}", "The key field is not mapped: {0}");
            L("M3-spørring (KildeSql) – nye M3-kolonner legges inn i SELECT automatisk ved lagring", "M3-fråga (KildeSql) – nya M3-kolumner läggs in i SELECT automatiskt när du sparar", "M3-forespørgsel (KildeSql) – nye M3-kolonner indsættes automatisk i SELECT, når du gemmer", "M3 query (KildeSql) – new M3 columns are added to the SELECT automatically when you save");
            L("Disse kolonnene kunne ikke legges inn i M3-spørringen (KildeSql) automatisk og må legges til i SELECT for hånd: {0}", "Dessa kolumner kunde inte läggas in i M3-frågan (KildeSql) automatiskt och måste läggas till i SELECT för hand: {0}", "Disse kolonner kunne ikke indsættes automatisk i M3-forespørgslen (KildeSql) og skal tilføjes i SELECT manuelt: {0}", "These columns could not be added to the M3 query (KildeSql) automatically and must be added to the SELECT by hand: {0}");
            L("Lagt inn i SELECT i M3-spørringen: {0}", "Inlagt i SELECT i M3-frågan: {0}", "Indsat i SELECT i M3-forespørgslen: {0}", "Added to the SELECT in the M3 query: {0}");

            // ---------------------------------------------------------------- transformasjoner
            L("Ukjent transformasjon: {0}", "Okänd transformation: {0}", "Ukendt transformation: {0}", "Unknown transformation: {0}");
            L("Ugyldig dato: {0}", "Ogiltigt datum: {0}", "Ugyldig dato: {0}", "Invalid date: {0}");
            L("lookup mangler navn", "lookup saknar namn", "lookup mangler navn", "lookup has no name");
            L("Verdien '{0}' finnes ikke i kodemapping {1}.csv", "Värdet '{0}' finns inte i kodmappning {1}.csv", "Værdien '{0}' findes ikke i kodemapping {1}.csv", "The value '{0}' is not in code mapping {1}.csv");
            L("Finner ikke kodemapping {0}", "Hittar inte kodmappning {0}", "Kan ikke finde kodemapping {0}", "Cannot find code mapping {0}");

            // ---------------------------------------------------------------- GitHub
            L("Adressen til GitHub-repoet er tom.", "Adressen till GitHub-repot är tom.", "Adressen til GitHub-repoet er tom.", "The GitHub repository address is empty.");
            L("Adressen skal ikke inneholde brukernavn, passord eller token. Innloggingen skjer i nettleseren første gang.", "Adressen ska inte innehålla användarnamn, lösenord eller token. Inloggningen sker i webbläsaren första gången.", "Adressen må ikke indeholde brugernavn, adgangskode eller token. Login sker i browseren første gang.", "The address must not contain a user name, password or token. You sign in in the browser the first time.");
            L("{0} feilet: {1}", "{0} misslyckades: {1}", "{0} mislykkedes: {1}", "{0} failed: {1}");
            L("Godkjenner mappen for Git (safe.directory): {0}", "Godkänner mappen för Git (safe.directory): {0}", "Godkender mappen for Git (safe.directory): {0}", "Approving the folder for Git (safe.directory): {0}");
            L("Versjonen må ha formen v1.0 eller v1.0.1.", "Versionen måste ha formen v1.0 eller v1.0.1.", "Versionen skal have formen v1.0 eller v1.0.1.", "The version must have the form v1.0 or v1.0.1.");
            L("Skriv en kort beskrivelse av hva som er endret og testet.", "Skriv en kort beskrivning av vad som är ändrat och testat.", "Skriv en kort beskrivelse af, hvad der er ændret og testet.", "Write a short description of what was changed and tested.");
            L("Arkiverer {0} på GitHub ({1}) …", "Arkiverar {0} på GitHub ({1}) …", "Arkiverer {0} på GitHub ({1}) …", "Archiving {0} on GitHub ({1}) …");
            L("Oppretter Git-repo i programmappen", "Skapar Git-repo i programmappen", "Opretter Git-repo i programmappen", "Creating a Git repository in the program folder");
            L("Opprette repo", "Skapa repo", "Oprette repo", "Create repository");
            L("Sette hovedgren", "Ange huvudgren", "Angive hovedgren", "Set main branch");
            L(".gitignore mangler i programmappen. Den holder logg, innstillinger og nummerkart utenfor GitHub. Legg den tilbake før du pusher.", ".gitignore saknas i programmappen. Den håller logg, inställningar och nummerkartor utanför GitHub. Lägg tillbaka den innan du pushar.", ".gitignore mangler i programmappen. Den holder log, indstillinger og nummertabeller uden for GitHub. Læg den tilbage, før du pusher.", ".gitignore is missing in the program folder. It keeps logs, settings and number maps out of GitHub. Put it back before pushing.");
            L("Fyll inn navn og e-post. De står som forfatter av versjonen på GitHub.", "Fyll i namn och e-post. De står som författare av versionen på GitHub.", "Udfyld navn og e-mail. De står som forfatter af versionen på GitHub.", "Enter a name and e-mail. They are shown as the author of the version on GitHub.");
            L("Sette navn", "Ange namn", "Angive navn", "Set name");
            L("Sette e-post", "Ange e-post", "Angive e-mail", "Set e-mail");
            L("Koble til GitHub", "Koppla till GitHub", "Forbinde til GitHub", "Connect to GitHub");
            L("Bytter GitHub-adresse fra {0}", "Byter GitHub-adress från {0}", "Skifter GitHub-adresse fra {0}", "Changing the GitHub address from {0}");
            L("Bytte GitHub-adresse", "Byta GitHub-adress", "Skifte GitHub-adresse", "Change GitHub address");
            L("{0} er allerede merket lokalt. Prøver å sende den på nytt.", "{0} är redan taggad lokalt. Försöker skicka den igen.", "{0} er allerede mærket lokalt. Prøver at sende den igen.", "{0} is already tagged locally. Trying to send it again.");
            L("Versjonen {0} finnes allerede på GitHub. Øk versjonsnummeret i src\\Versjon.cs og bygg programmet på nytt.", "Versionen {0} finns redan på GitHub. Öka versionsnumret i src\\Versjon.cs och bygg programmet igen.", "Versionen {0} findes allerede på GitHub. Øg versionsnummeret i src\\Versjon.cs, og byg programmet igen.", "The version {0} already exists on GitHub. Increase the version number in src\\Versjon.cs and build the program again.");
            L("{0} er aldri sendt til GitHub. Flytter versjonsmerket til den nye koden.", "{0} har aldrig skickats till GitHub. Flyttar versionstaggen till den nya koden.", "{0} er aldrig sendt til GitHub. Flytter versionsmærket til den nye kode.", "{0} was never sent to GitHub. Moving the version tag to the new code.");
            L("Fjerne lokalt versjonsmerke", "Ta bort lokal versionstagg", "Fjerne lokalt versionsmærke", "Remove local version tag");
            L("Legge til filer", "Lägga till filer", "Tilføje filer", "Add files");
            L("Stoppet: disse filene skal ikke til GitHub (kan inneholde kundedata eller servernavn): {0}. Sjekk .gitignore.", "Stoppat: de här filerna ska inte till GitHub (kan innehålla kunddata eller servernamn): {0}. Kontrollera .gitignore.", "Stoppet: disse filer må ikke til GitHub (kan indeholde kundedata eller servernavne): {0}. Tjek .gitignore.", "Stopped: these files must not go to GitHub (they may contain customer data or server names): {0}. Check .gitignore.");
            L("{0} filer endret", "{0} filer ändrade", "{0} filer ændret", "{0} files changed");
            L("Ingen filer er endret siden forrige versjon. Merker den samme koden med ny versjon.", "Inga filer har ändrats sedan förra versionen. Taggar samma kod med ny version.", "Ingen filer er ændret siden forrige version. Mærker den samme kode med ny version.", "No files changed since the previous version. Tagging the same code with a new version.");
            L("Sender til GitHub. Første gang åpnes et påloggingsvindu fra GitHub – logg inn der.", "Skickar till GitHub. Första gången öppnas ett inloggningsfönster från GitHub – logga in där.", "Sender til GitHub. Første gang åbnes et loginvindue fra GitHub – log ind der.", "Sending to GitHub. The first time, a GitHub sign-in window opens – sign in there.");
            L("Grenen {0} og versjonen {1} er sendt", "Grenen {0} och versionen {1} är skickade", "Grenen {0} og versionen {1} er sendt", "The branch {0} and the version {1} have been sent");
            L("GitHub har endringer som ikke finnes her (for eksempel en README laget på GitHub). Repoet på GitHub må være tomt første gang, eller endringene må hentes ned først. Git sa: {0}",
              "GitHub har ändringar som inte finns här (till exempel en README skapad på GitHub). Repot på GitHub måste vara tomt första gången, eller så måste ändringarna hämtas först. Git sa: {0}",
              "GitHub har ændringer, der ikke findes her (for eksempel en README lavet på GitHub). Repoet på GitHub skal være tomt første gang, eller ændringerne skal hentes ned først. Git sagde: {0}",
              "GitHub has changes that are not here (for example a README created on GitHub). The repository on GitHub must be empty the first time, or the changes must be fetched first. Git said: {0}");
            L("Fant ikke repoet på GitHub. Sjekk adressen, at repoet er opprettet, og at du er logget inn med en bruker som har tilgang. Git sa: {0}",
              "Hittade inte repot på GitHub. Kontrollera adressen, att repot är skapat och att du är inloggad med en användare som har åtkomst. Git sa: {0}",
              "Fandt ikke repoet på GitHub. Tjek adressen, at repoet er oprettet, og at du er logget ind med en bruger, der har adgang. Git sagde: {0}",
              "The repository was not found on GitHub. Check the address, that the repository exists, and that you are signed in with a user who has access. Git said: {0}");
            L("Innloggingen mot GitHub feilet eller ble avbrutt. Trykk knappen på nytt og logg inn i vinduet som åpnes. Git sa: {0}",
              "Inloggningen mot GitHub misslyckades eller avbröts. Klicka på knappen igen och logga in i fönstret som öppnas. Git sa: {0}",
              "Login på GitHub mislykkedes eller blev afbrudt. Tryk på knappen igen, og log ind i vinduet, der åbnes. Git sagde: {0}",
              "Signing in to GitHub failed or was cancelled. Click the button again and sign in in the window that opens. Git said: {0}");
            L("Push til GitHub feilet: {0}", "Push till GitHub misslyckades: {0}", "Push til GitHub mislykkedes: {0}", "Push to GitHub failed: {0}");

            // ---------------------------------------------------------------- TV-skjermen

            // Feilvinduet og feilfilen (1.33)
            L("Rad;Nøkkel;Feil;Felt", "Rad;Nyckel;Fel;Fält", "Række;Nøgle;Fejl;Felt", "Row;Key;Error;Field");
            L("{0} er ikke en feilfil fra Konverteringsfabrikken.", "{0} är inte en felfil från Konverteringsfabrikken.", "{0} er ikke en fejlfil fra Konverteringsfabrikken.", "{0} is not an error file from Konverteringsfabrikken.");
            L("Rad", "Rad", "Række", "Row");
            L("Feil", "Fel", "Fejl", "Error");
            L("Felt", "Fält", "Felt", "Field");
            L("Legg til {0} i kodemapping\\{1}.csv med verdien i Visma Business.", "Lägg till {0} i kodmappning\\{1}.csv med värdet i Visma Business.", "Tilføj {0} i kodemapping\\{1}.csv med værdien i Visma Business.", "Add {0} to code mapping\\{1}.csv with the value in Visma Business.");
            L("(tom verdi)", "(tomt värde)", "(tom værdi)", "(empty value)");
            L("Sjekk verdien i kilden og transformasjonen for {0} i Se/Endre mapping.", "Kontrollera värdet i källan och transformationen för {0} i Visa/ändra mappning.", "Kontrollér værdien i kilden og transformationen for {0} i Se/ret mapping.", "Check the value in the source and the transformation for {0} in View/edit mapping.");
            L("Rett kilden eller mappingen, og kjør steget på nytt.", "Rätta källan eller mappningen och kör steget igen.", "Ret kilden eller mappingen, og kør trinnet igen.", "Correct the source or the mapping, and run the step again.");
            L("{0:N0} rader feilet, med {1:N0} ulike årsaker. Klikk på en årsak for å se radene.", "{0:N0} rader misslyckades, med {1:N0} olika orsaker. Klicka på en orsak för att se raderna.", "{0:N0} rækker fejlede, med {1:N0} forskellige årsager. Klik på en årsag for at se rækkerne.", "{0:N0} rows failed, with {1:N0} different causes. Click a cause to see the rows.");
            L("Vis alle rader", "Visa alla rader", "Vis alle rækker", "Show all rows");
            L("Åpne i Excel", "Öppna i Excel", "Åbn i Excel", "Open in Excel");
            L("Åpner feilfilen. Filen er fra før versjon 1.33 og har hele kilderaden i én kolonne.", "Öppnar felfilen. Filen är från före version 1.33 och har hela källraden i en kolumn.", "Åbner fejlfilen. Filen er fra før version 1.33 og har hele kilderækken i én kolonne.", "Opens the error file. The file is from before version 1.33 and has the whole source row in one column.");
            L("Åpner feilfilen. Kolonnene etter Felt heter som M3-kolonnene, så filen kan rettes og brukes som importfil med Fil/SQL.", "Öppnar felfilen. Kolumnerna efter Fält heter som M3-kolumnerna, så filen kan rättas och användas som importfil med Fil/SQL.", "Åbner fejlfilen. Kolonnerne efter Felt hedder som M3-kolonnerne, så filen kan rettes og bruges som importfil med Fil/SQL.", "Opens the error file. The columns after Field are named like the M3 columns, so the file can be corrected and used as an import file with File/SQL.");
            L("Antall rader", "Antal rader", "Antal rækker", "Rows");
            L("Felt (M3 → Visma Business)", "Fält (M3 → Visma Business)", "Felt (M3 → Visma Business)", "Field (M3 → Visma Business)");
            L("Hva du kan gjøre", "Vad du kan göra", "Hvad du kan gøre", "What you can do");
            L("Årsaker – flest rader først", "Orsaker – flest rader först", "Årsager – flest rækker først", "Causes – most rows first");
            L("Alle {0:N0} rader som feilet", "Alla {0:N0} rader som misslyckades", "Alle {0:N0} rækker, der fejlede", "All {0:N0} rows that failed");
            L("{0:N0} rader: {1}", "{0:N0} rader: {1}", "{0:N0} rækker: {1}", "{0:N0} rows: {1}");
            L("Vis feilfil", "Visa felfil", "Vis fejlfil", "Show error file");
            L("Åpne en feilfil fra logg-mappen og se radene som feilet, gruppert etter årsak.", "Öppna en felfil från loggmappen och se raderna som misslyckades, grupperade efter orsak.", "Åbn en fejlfil fra logmappen og se rækkerne, der fejlede, grupperet efter årsag.", "Open an error file from the log folder and see the rows that failed, grouped by cause.");
            L("Når steget har feil: klikk her for å se radene som feilet, gruppert etter årsak.", "När steget har fel: klicka här för att se raderna som misslyckades, grupperade efter orsak.", "Når trinnet har fejl: klik her for at se rækkerne, der fejlede, grupperet efter årsag.", "When the step has errors: click here to see the rows that failed, grouped by cause.");
            L("Klikk på «{0}» i stegraden for å se feilene gruppert etter årsak.", "Klicka på «{0}» i stegraden för att se felen grupperade efter orsak.", "Klik på «{0}» i trinrækken for at se fejlene grupperet efter årsag.", "Click «{0}» in the step row to see the errors grouped by cause.");
            L("Feilfiler (feil_*.csv)|feil_*.csv|CSV (*.csv)|*.csv|Alle filer (*.*)|*.*", "Felfiler (feil_*.csv)|feil_*.csv|CSV (*.csv)|*.csv|Alla filer (*.*)|*.*", "Fejlfiler (feil_*.csv)|feil_*.csv|CSV (*.csv)|*.csv|Alle filer (*.*)|*.*", "Error files (feil_*.csv)|feil_*.csv|CSV (*.csv)|*.csv|All files (*.*)|*.*");
            L("Feil – {0}", "Fel – {0}", "Fejl – {0}", "Errors – {0}");
            L("Feil – {0} – {1}", "Fel – {0} – {1}", "Fejl – {0} – {1}", "Errors – {0} – {1}");
            L("Viser {0}: {1:N0} rader, {2:N0} årsaker", "Visar {0}: {1:N0} rader, {2:N0} orsaker", "Viser {0}: {1:N0} rækker, {2:N0} årsager", "Showing {0}: {1:N0} rows, {2:N0} causes");
            L("Kunne ikke vise feilfilen {0}: {1}", "Kunde inte visa felfilen {0}: {1}", "Kunne ikke vise fejlfilen {0}: {1}", "Could not show the error file {0}: {1}");

            // Visma NXT-design (1.34)
            L("Aktivitetsvinduet", "Aktivitetsfönstret", "Aktivitetsvinduet", "Activity window");
            L("Kopier inn feil og mangler herfra og inn til Claude for videre utvikling.", "Kopiera fel och brister härifrån till Claude för vidareutveckling.", "Kopiér fejl og mangler herfra og ind til Claude til videre udvikling.", "Copy errors and gaps from here into Claude for further development.");

            // Faner (1.37)
            L("Import", "Import", "Import", "Import");

            // 1.40
            L("Kjør databasetriggere", "Kör databastriggers", "Kør databasetriggere", "Run database triggers");

            // Verktøytips på alle knapper og felt (1.49)
            L("Navnet på M3-databasen på SQL Server, f.eks. M3BE. Spør kundens IT hvis du ikke kjenner navnet.",
              "Namnet på M3-databasen på SQL Server, t.ex. M3BE. Fråga kundens IT om du inte känner till namnet.",
              "Navnet på M3-databasen på SQL Server, f.eks. M3BE. Spørg kundens IT, hvis du ikke kender navnet.",
              "The name of the M3 database on SQL Server, e.g. M3BE. Ask the customer's IT if you do not know the name.");
            L("Skjemaet M3-tabellene ligger i. Standard er MVXJDTA.",
              "Schemat som M3-tabellerna ligger i. Standard är MVXJDTA.",
              "Skemaet, som M3-tabellerne ligger i. Standard er MVXJDTA.",
              "The schema the M3 tables are in. The default is MVXJDTA.");
            L("Firmanummeret (CONO) i M3 som skal flyttes, f.eks. 100.",
              "Företagsnumret (CONO) i M3 som ska flyttas, t.ex. 100.",
              "Firmanummeret (CONO) i M3, der skal flyttes, f.eks. 100.",
              "The M3 company number (CONO) to migrate, e.g. 100.");
            L("Divisjonen (DIVI) i M3 som skal flyttes, tre tegn. Har firmaet flere divisjoner, avklar med kunden hvilken som skal flyttes.",
              "Divisionen (DIVI) i M3 som ska flyttas, tre tecken. Har företaget flera divisioner, stäm av med kunden vilken som ska flyttas.",
              "Divisionen (DIVI) i M3, der skal flyttes, tre tegn. Har firmaet flere divisioner, så afklar med kunden, hvilken der skal flyttes.",
              "The M3 division (DIVI) to migrate, three characters. If the company has several divisions, agree with the customer which one to migrate.");
            L("Hovedbokstransaksjoner hentes fra og med 1. januar dette året. Eldre år blir ikke med. Avklar med kunden og revisor hvor mye historikk som trengs.",
              "Huvudbokstransaktioner hämtas från och med 1 januari detta år. Äldre år följer inte med. Stäm av med kunden och revisorn hur mycket historik som behövs.",
              "Finansposteringer hentes fra og med 1. januar dette år. Ældre år kommer ikke med. Afklar med kunden og revisor, hvor meget historik der er brug for.",
              "General ledger transactions are fetched from 1 January of this year. Earlier years are not included. Agree with the customer and the auditor how much history is needed.");
            L("Kobler til M3 og Visma Business med feltene over og viser resultatet i aktivitetsvinduet. Endrer ingenting. Gjør dette hver gang tilkoblingen er endret.",
              "Ansluter till M3 och Visma Business med fälten ovan och visar resultatet i aktivitetsfönstret. Ändrar ingenting. Gör detta varje gång anslutningen har ändrats.",
              "Forbinder til M3 og Visma Business med felterne ovenfor og viser resultatet i aktivitetsvinduet. Ændrer intet. Gør dette, hver gang forbindelsen er ændret.",
              "Connects to M3 and Visma Business with the fields above and shows the result in the activity window. Changes nothing. Do this every time the connection has changed.");
            L("Lagrer feltene over i konfig\\innstillinger.json, så de er fylt inn neste gang. Passordet lagres kryptert.",
              "Sparar fälten ovan i konfig\\innstillinger.json, så att de är ifyllda nästa gång. Lösenordet sparas krypterat.",
              "Gemmer felterne ovenfor i konfig\\innstillinger.json, så de er udfyldt næste gang. Adgangskoden gemmes krypteret.",
              "Saves the fields above in konfig\\innstillinger.json so they are filled in next time. The password is stored encrypted.");
            L("Avkrysset: stegene kjøres helt, men alt rulles tilbake til slutt, så ingenting lagres i Visma Business. Bruk dette til resultatet er riktig.\nUten kryss lagres dataene (skarp kjøring). Ta backup først.",
              "Ikryssad: stegen körs helt, men allt rullas tillbaka till sist, så ingenting sparas i Visma Business. Använd detta tills resultatet är rätt.\nUtan kryss sparas data (skarp körning). Ta backup först.",
              "Med kryds: trinnene køres helt, men alt rulles tilbage til sidst, så intet gemmes i Visma Business. Brug dette, indtil resultatet er rigtigt.\nUden kryds gemmes dataene (skarp kørsel). Tag backup først.",
              "Ticked: the steps run in full, but everything is rolled back at the end, so nothing is saved in Visma Business. Use this until the result is correct.\nUnticked: the data is saved (live run). Take a backup first.");
            L("Åpner brukerveiledningen (PDF) på valgt språk.",
              "Öppnar användarhandledningen (PDF) på valt språk.",
              "Åbner brugervejledningen (PDF) på det valgte sprog.",
              "Opens the user guide (PDF) in the selected language.");
            L("Sjekker alle mapping-filene mot databasene: at tabeller og kolonner finnes i M3 og Visma Business, og at importfilene har riktige kolonner. Endrer ingenting.\nKjør dette før første prøvekjøring og etter hver endring i mappingen.",
              "Kontrollerar alla mappningsfiler mot databaserna: att tabeller och kolumner finns i M3 och Visma Business, och att importfilerna har rätt kolumner. Ändrar ingenting.\nKör detta före första testkörningen och efter varje ändring i mappningen.",
              "Kontrollerer alle mappingfiler mod databaserne: at tabeller og kolonner findes i M3 og Visma Business, og at importfilerne har de rigtige kolonner. Ændrer intet.\nKør dette før første prøvekørsel og efter hver ændring i mappingen.",
              "Checks all mapping files against the databases: that tables and columns exist in M3 and Visma Business, and that the import files have the right columns. Changes nothing.\nRun this before the first trial run and after every change to the mapping.");
            L("Leser mapping-filene i mappen mapping på nytt. Bruk dette etter at du har endret en mapping-fil utenfor programmet.",
              "Läser in mappningsfilerna i mappen mapping igen. Använd detta efter att du har ändrat en mappningsfil utanför programmet.",
              "Indlæser mappingfilerne i mappen mapping igen. Brug dette, når du har ændret en mappingfil uden for programmet.",
              "Reads the mapping files in the mapping folder again. Use this after changing a mapping file outside the program.");
            L("Tar full backup av Visma Business-databasen til backupmappen på SQL-serveren. Gjør dette før hver skarp kjøring, så du kan gå tilbake.",
              "Tar full backup av Visma Business-databasen till backupmappen på SQL-servern. Gör detta före varje skarp körning, så att du kan gå tillbaka.",
              "Tager fuld backup af Visma Business-databasen til backupmappen på SQL-serveren. Gør dette før hver skarp kørsel, så du kan gå tilbage.",
              "Takes a full backup of the Visma Business database to the backup folder on the SQL server. Do this before every live run so you can go back.");
            L("Setter Visma Business-databasen tilbake til en tidligere backup. Alt som er gjort etter backupen, forsvinner. Du må bekrefte med databasenavnet.",
              "Återställer Visma Business-databasen till en tidigare backup. Allt som har gjorts efter backupen försvinner. Du måste bekräfta med databasnamnet.",
              "Sætter Visma Business-databasen tilbage til en tidligere backup. Alt, hvad der er gjort efter backuppen, forsvinder. Du skal bekræfte med databasenavnet.",
              "Restores the Visma Business database to an earlier backup. Everything done after the backup is lost. You must confirm with the database name.");
            L("Kjører alle avkryssede (aktive) steg ovenfra og ned. Følger valget Prøvekjøring. Ved skarp kjøring spør programmet først.",
              "Kör alla ikryssade (aktiva) steg uppifrån och ned. Följer valet Testkörning. Vid skarp körning frågar programmet först.",
              "Kører alle trin med kryds (aktive) oppefra og ned. Følger valget Prøvekørsel. Ved skarp kørsel spørger programmet først.",
              "Runs all ticked (active) steps from top to bottom. Follows the Trial run choice. For a live run the program asks first.");
            L("Sammenligner antall og summer i M3 (eller importfilen) med det som ligger i Visma Business, og viser avvikene. Endrer ingenting.",
              "Jämför antal och summor i M3 (eller importfilen) med det som finns i Visma Business, och visar avvikelserna. Ändrar ingenting.",
              "Sammenligner antal og summer i M3 (eller importfilen) med det, der ligger i Visma Business, og viser afvigelserne. Ændrer intet.",
              "Compares counts and totals in M3 (or the import file) with what is in Visma Business, and shows the differences. Changes nothing.");
            L("Stopper kjøringen. Steget som pågår, rulles tilbake. Knappen kan bare brukes mens noe kjører.",
              "Stoppar körningen. Steget som pågår rullas tillbaka. Knappen kan bara användas medan något körs.",
              "Stopper kørslen. Trinnet, der er i gang, rulles tilbage. Knappen kan kun bruges, mens noget kører.",
              "Stops the run. The step in progress is rolled back. The button can only be used while something is running.");
            L("Tilkobling og utvalg: databaser, pålogging, firma og divisjon.\nImport: stegene, kjøring, avstemming og backup.",
              "Anslutning och urval: databaser, inloggning, företag och division.\nImport: stegen, körning, avstämning och backup.",
              "Forbindelse og udvalg: databaser, login, firma og division.\nImport: trinnene, kørsel, afstemning og backup.",
              "Connection and selection: databases, login, company and division.\nImport: the steps, running, reconciliation and backup.");
            L("Viser de første radene slik de blir i Visma Business, etter transformasjonene. Endrer ingenting.",
              "Visar de första raderna så som de blir i Visma Business, efter transformationerna. Ändrar ingenting.",
              "Viser de første rækker, som de bliver i Visma Business, efter transformationerne. Ændrer intet.",
              "Shows the first rows as they will be in Visma Business, after the transformations. Changes nothing.");
            L("Om denne versjonen av programmet er arkivert på GitHub. Se Push til GitHub.",
              "Om den här versionen av programmet är arkiverad på GitHub. Se Pusha till GitHub.",
              "Om denne version af programmet er arkiveret på GitHub. Se Push til GitHub.",
              "Whether this version of the program is archived on GitHub. See Push to GitHub.");
            L("Anbefalt. Tar backup av databasen slik den er nå, før den overskrives, så du kan angre.",
              "Rekommenderas. Tar backup av databasen som den är nu, innan den skrivs över, så att du kan ångra.",
              "Anbefalet. Tager backup af databasen, som den er nu, før den overskrives, så du kan fortryde.",
              "Recommended. Backs up the database as it is now, before it is overwritten, so you can undo.");
            L("Skriv navnet på databasen for å bekrefte at du vil overskrive den. Knappen Gjenopprett kan ikke trykkes før navnet stemmer.",
              "Skriv namnet på databasen för att bekräfta att du vill skriva över den. Knappen Återställ kan inte tryckas förrän namnet stämmer.",
              "Skriv navnet på databasen for at bekræfte, at du vil overskrive den. Knappen Gendan kan ikke trykkes, før navnet passer.",
              "Type the database name to confirm that you want to overwrite it. The Restore button cannot be pressed until the name matches.");
            L("Lukker uten å endre noe.",
              "Stänger utan att ändra något.",
              "Lukker uden at ændre noget.",
              "Closes without changing anything.");
            L("Overskriver databasen med valgt backup. Kan bare angres med en ny gjenoppretting.",
              "Skriver över databasen med vald backup. Kan bara ångras med en ny återställning.",
              "Overskriver databasen med den valgte backup. Kan kun fortrydes med en ny gendannelse.",
              "Overwrites the database with the selected backup. Can only be undone with another restore.");
            L("Adressen til GitHub-repoet versjonen sendes til.",
              "Adressen till GitHub-repot som versionen skickas till.",
              "Adressen til GitHub-repoet, som versionen sendes til.",
              "The address of the GitHub repository the version is sent to.");
            L("Skriv kort hva som er endret og hvordan det er testet. Teksten blir med i versjonshistorikken på GitHub.",
              "Skriv kort vad som har ändrats och hur det har testats. Texten följer med i versionshistoriken på GitHub.",
              "Skriv kort, hvad der er ændret, og hvordan det er testet. Teksten kommer med i versionshistorikken på GitHub.",
              "Write briefly what has changed and how it was tested. The text goes into the version history on GitHub.");
            L("Navnet ditt, slik det skal stå som forfatter på GitHub.",
              "Ditt namn, så som det ska stå som författare på GitHub.",
              "Dit navn, som det skal stå som forfatter på GitHub.",
              "Your name, as it should appear as author on GitHub.");
            L("E-postadressen din, slik den skal stå som forfatter på GitHub.",
              "Din e-postadress, så som den ska stå som författare på GitHub.",
              "Din e-mailadresse, som den skal stå som forfatter på GitHub.",
              "Your email address, as it should appear as author on GitHub.");
            L("Bekreft at versjonen er testet. Knappen Push til GitHub kan ikke trykkes før dette er krysset av.",
              "Bekräfta att versionen är testad. Knappen Pusha till GitHub kan inte tryckas förrän detta är ikryssat.",
              "Bekræft, at versionen er testet. Knappen Push til GitHub kan ikke trykkes, før der er sat kryds her.",
              "Confirm that the version has been tested. The Push to GitHub button cannot be pressed until this is ticked.");
            L("Sender versjonen til GitHub: commit, versjonsmerke og push.",
              "Skickar versionen till GitHub: commit, versionsmärke och push.",
              "Sender versionen til GitHub: commit, versionsmærke og push.",
              "Sends the version to GitHub: commit, version tag and push.");
            L("Lagrer tabellen som en CSV-fil som kan åpnes i Excel.",
              "Sparar tabellen som en CSV-fil som kan öppnas i Excel.",
              "Gemmer tabellen som en CSV-fil, der kan åbnes i Excel.",
              "Saves the table as a CSV file that can be opened in Excel.");
            L("Fjerner filteret og viser alle radene i feilfilen.",
              "Tar bort filtret och visar alla rader i felfilen.",
              "Fjerner filteret og viser alle rækker i fejlfilen.",
              "Removes the filter and shows all rows in the error file.");
            L("Lukker uten å lagre endringene.",
              "Stänger utan att spara ändringarna.",
              "Lukker uden at gemme ændringerne.",
              "Closes without saving the changes.");
            L("Kontrollerer og lagrer mappingen i mapping-filen. Steget bruker den nye mappingen med en gang.",
              "Kontrollerar och sparar mappningen i mappningsfilen. Steget använder den nya mappningen direkt.",
              "Kontrollerer og gemmer mappingen i mappingfilen. Trinnet bruger den nye mapping med det samme.",
              "Checks and saves the mapping in the mapping file. The step uses the new mapping straight away.");
            L("SQL-spørringen som henter dataene fra M3. Kolonnene i mappingen må være med i SELECT; nye kolonner legges inn automatisk ved lagring.",
              "SQL-frågan som hämtar data från M3. Kolumnerna i mappningen måste finnas med i SELECT; nya kolumner läggs in automatiskt när du sparar.",
              "SQL-forespørgslen, der henter dataene fra M3. Kolonnerne i mappingen skal være med i SELECT; nye kolonner tilføjes automatisk, når der gemmes.",
              "The SQL query that fetches the data from M3. The mapped columns must be in the SELECT; new columns are added automatically when you save.");
            L("Feltnavnet slik det vises i Visma Business. Fylles ut automatisk.",
              "Fältnamnet så som det visas i Visma Business. Fylls i automatiskt.",
              "Feltnavnet, som det vises i Visma Business. Udfyldes automatisk.",
              "The field name as shown in Visma Business. Filled in automatically.");
            L("Kolonnen i Visma Business-tabellen (SQL-navn), f.eks. CustNo.",
              "Kolumnen i Visma Business-tabellen (SQL-namn), t.ex. CustNo.",
              "Kolonnen i Visma Business-tabellen (SQL-navn), f.eks. CustNo.",
              "The column in the Visma Business table (SQL name), e.g. CustNo.");
            L("Kolonnen i M3 eller importfilen, =verdi for en fast verdi, eller #max / #tall for fortløpende nummer.",
              "Kolumnen i M3 eller importfilen, =värde för ett fast värde, eller #max / #tal för löpnummer.",
              "Kolonnen i M3 eller importfilen, =værdi for en fast værdi, eller #max / #tal for fortløbende nummer.",
              "The column in M3 or the import file, =value for a fixed value, or #max / #number for a running number.");
            L("Behandling av verdien, kjedet med |, f.eks. trim|lookup:land. Tom = verdien kopieres som den er.",
              "Behandling av värdet, kedjat med |, t.ex. trim|lookup:land. Tomt = värdet kopieras som det är.",
              "Behandling af værdien, kædet med |, f.eks. trim|lookup:land. Tom = værdien kopieres, som den er.",
              "Processing of the value, chained with |, e.g. trim|lookup:land. Empty = the value is copied as it is.");
        }
    }
}
