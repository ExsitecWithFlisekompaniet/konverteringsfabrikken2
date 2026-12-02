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
            // Fra 1.100: knappen i topplinjen er «Ikke» + «Pushet til GitHub»; «Ikke» er rødt før push og usynlig etter
            L("Ikke", "Inte", "Ikke", "Not");
            L("Pushet til GitHub", "Pushad till GitHub", "Pushet til GitHub", "Pushed to GitHub");
            L("Denne versjonen er pushet til GitHub.", "Den här versionen är pushad till GitHub.", "Denne version er pushet til GitHub.", "This version is pushed to GitHub.");
            L("Koden er endret etter push. Endringene er ikke på GitHub.", "Koden är ändrad efter push. Ändringarna finns inte på GitHub.", "Koden er ændret efter push. Ændringerne er ikke på GitHub.", "The code has changed after push. The changes are not on GitHub.");
            L("Denne versjonen er ikke pushet til GitHub.", "Den här versionen är inte pushad till GitHub.", "Denne version er ikke pushet til GitHub.", "This version is not pushed to GitHub.");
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
            // Fra 1.77: Fra system «M3 (fil)» – bare filimport
            L("M3 (fil)", "M3 (fil)", "M3 (fil)", "M3 (file)");
            L("Systemet det konverteres fra. M3 henter data med SQL eller fra fil per steg. M3 (fil) henter alle steg fra filer (CSV eller Excel) i Kundefiler, uten SQL mot M3. Valget gjelder bare dette prosjektet.",
              "Systemet som konverteras från. M3 hämtar data med SQL eller från fil per steg. M3 (fil) hämtar alla steg från filer (CSV eller Excel) i Kundefiler, utan SQL mot M3. Valet gäller bara detta projekt.",
              "Systemet der konverteres fra. M3 henter data med SQL eller fra fil pr. trin. M3 (fil) henter alle trin fra filer (CSV eller Excel) i Kundefiler, uden SQL mod M3. Valget gælder kun dette projekt.",
              "The system to convert from. M3 reads data with SQL or from a file per step. M3 (file) reads all steps from files (CSV or Excel) in Kundefiler, without SQL against M3. The choice applies to this project only.");
            L("Alle steg hentes fra filer (CSV eller Excel) med M3-kolonnenavn som overskrifter. Det kobles ikke til M3 med SQL.\nVelg filen for hvert steg med «Velg fil» på Import-fanen. Filvelgeren starter i Kundefiler i prosjektet.",
              "Alla steg hämtas från filer (CSV eller Excel) med M3-kolumnnamn som rubriker. Ingen SQL-anslutning till M3 görs.\nVälj filen för varje steg med ”Välj fil” på fliken Import. Filväljaren börjar i Kundefiler i projektet.",
              "Alle trin hentes fra filer (CSV eller Excel) med M3-kolonnenavne som overskrifter. Der oprettes ikke forbindelse til M3 med SQL.\nVælg filen for hvert trin med »Vælg fil« på fanen Import. Filvælgeren starter i Kundefiler i projektet.",
              "All steps are read from files (CSV or Excel) with M3 column names as headers. There is no SQL connection to M3.\nChoose the file for each step with \"Choose file\" on the Import tab. The file dialog starts in Kundefiler in the project.");
            L("Velg fil", "Välj fil", "Vælg fil", "Choose file");
            L("Velg filen (CSV eller Excel) steget skal hente data fra. Overskriftene må hete som M3-kolonnene i mappingen. Filen huskes i konfig\\innstillinger.json.",
              "Välj filen (CSV eller Excel) som steget ska hämta data från. Rubrikerna måste heta som M3-kolumnerna i mappningen. Filen sparas i konfig\\innstillinger.json.",
              "Vælg filen (CSV eller Excel), som trinnet skal hente data fra. Overskrifterne skal hedde som M3-kolonnerne i mappingen. Filen huskes i konfig\\innstillinger.json.",
              "Choose the file (CSV or Excel) the step reads data from. The headers must be named like the M3 columns in the mapping. The file is remembered in konfig\\innstillinger.json.");
            L("Fra system er M3 (fil): det hentes bare fra filer, ikke fra M3 med SQL.",
              "Från system är M3 (fil): det hämtas bara från filer, inte från M3 med SQL.",
              "Fra system er M3 (fil): der hentes kun fra filer, ikke fra M3 med SQL.",
              "From system is M3 (file): data is read from files only, not from M3 with SQL.");
            L("Ingen fil er valgt for «{0}». Trykk «Velg fil» i stegraden.",
              "Ingen fil är vald för ”{0}”. Klicka på ”Välj fil” i stegraden.",
              "Der er ikke valgt nogen fil for »{0}«. Klik på »Vælg fil« i trinrækken.",
              "No file is chosen for \"{0}\". Click \"Choose file\" in the step row.");
            L("Ingen fil er valgt for «{0}». Fjern og sett krysset Fil/SQL for å velge fil.",
              "Ingen fil är vald för ”{0}”. Ta bort och sätt krysset Fil/SQL för att välja fil.",
              "Der er ikke valgt nogen fil for »{0}«. Fjern og sæt krydset Fil/SQL for at vælge fil.",
              "No file is chosen for \"{0}\". Clear and tick File/SQL to choose a file.");
            L("M3 (fil): alle steg hentes fra filer. Ingen SQL-tilkobling å teste.",
              "M3 (fil): alla steg hämtas från filer. Ingen SQL-anslutning att testa.",
              "M3 (fil): alle trin hentes fra filer. Ingen SQL-forbindelse at teste.",
              "M3 (file): all steps are read from files. No SQL connection to test.");
            L("fil", "fil", "fil", "file");
            // Fra 1.80: Fri Data Import med Fra system «M3 (fil)»
            L("Fra system er M3 (fil): datakilden i Fri Data Import må være en fil.",
              "Från system är M3 (fil): datakällan i Fri dataimport måste vara en fil.",
              "Fra system er M3 (fil): datakilden i Fri dataimport skal være en fil.",
              "From system is M3 (file): the data source in Free Data Import must be a file.");
            L("Fra system er M3 (fil), så datakilden er alltid en fil (CSV eller Excel). I importskriptet heter filen #Kilde, med overskriftene som kolonnenavn.",
              "Från system är M3 (fil), så datakällan är alltid en fil (CSV eller Excel). I importskriptet heter filen #Kilde, med rubrikerna som kolumnnamn.",
              "Fra system er M3 (fil), så datakilden er altid en fil (CSV eller Excel). I importscriptet hedder filen #Kilde, med overskrifterne som kolonnenavne.",
              "From system is M3 (file), so the data source is always a file (CSV or Excel). In the import script the file is called #Kilde, with the headers as column names.");
            L("Fri Data Import: {0:N0} tabeller i {1}. Datakilden er fil (Fra system er M3 (fil)).",
              "Fri dataimport: {0:N0} tabeller i {1}. Datakällan är fil (Från system är M3 (fil)).",
              "Fri dataimport: {0:N0} tabeller i {1}. Datakilden er fil (Fra system er M3 (fil)).",
              "Free Data Import: {0:N0} tables in {1}. The data source is a file (From system is M3 (file)).");
            L("IKKE KONTROLLERT: Fra system er M3 (fil), og kontrollen har ikke noe steg i avstemming.json",
              "INTE KONTROLLERAD: Från system är M3 (fil), och kontrollen har inget steg i avstemming.json",
              "IKKE KONTROLLERET: Fra system er M3 (fil), og kontrollen har intet trin i avstemming.json",
              "NOT CHECKED: From system is M3 (file), and the check has no step in avstemming.json");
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
            L("Backup lagret: {0}", "Säkerhetskopia sparad: {0}", "Backup gemt: {0}", "Backup saved: {0}");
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
            L("Filen {0} mangler kolonnene {1}. De hoppes over, og feltene får 0 eller tom tekst.",
              "Filen {0} saknar kolumnerna {1}. De hoppas över, och fälten får 0 eller tom text.",
              "Filen {0} mangler kolonnerne {1}. De springes over, og felterne får 0 eller tom tekst.",
              "The file {0} is missing the columns {1}. They are skipped, and the fields get 0 or empty text.");
            L("Erstatt hele tabellen: {0:N0} rader i {1} er slettet før importen",
              "Ersätt hela tabellen: {0:N0} rader i {1} har raderats före importen",
              "Erstat hele tabellen: {0:N0} rækker i {1} er slettet før importen",
              "Replace the whole table: {0:N0} rows in {1} were deleted before the import");
            L("«Erstatt hele tabellen» gjelder bare Visma Business. I Visma NXT slettes ingenting, og rader som finnes fra før, hoppes over.",
              "«Ersätt hela tabellen» gäller bara Visma Business. I Visma NXT raderas ingenting, och rader som redan finns hoppas över.",
              "«Erstat hele tabellen» gælder kun Visma Business. I Visma NXT slettes intet, og rækker, der findes i forvejen, springes over.",
              "“Replace the whole table” only applies to Visma Business. In Visma NXT nothing is deleted, and rows that already exist are skipped.");
            L("vboppslag må skrives som vboppslag:TABELL.KOLONNE.VERDI, f.eks. vboppslag:Cur.ISO.CurNo",
              "vboppslag måste skrivas som vboppslag:TABELL.KOLUMN.VÄRDE, t.ex. vboppslag:Cur.ISO.CurNo",
              "vboppslag skal skrives som vboppslag:TABEL.KOLONNE.VÆRDI, f.eks. vboppslag:Cur.ISO.CurNo",
              "vboppslag must be written as vboppslag:TABLE.COLUMN.VALUE, e.g. vboppslag:Cur.ISO.CurNo");
            L("vboppslag krever tilkobling til Visma Business-databasen",
              "vboppslag kräver anslutning till Visma Business-databasen",
              "vboppslag kræver forbindelse til Visma Business-databasen",
              "vboppslag requires a connection to the Visma Business database");
            L("Verdien '{0}' finnes ikke i {1}.{2} i Visma Business",
              "Värdet '{0}' finns inte i {1}.{2} i Visma Business",
              "Værdien '{0}' findes ikke i {1}.{2} i Visma Business",
              "The value '{0}' does not exist in {1}.{2} in Visma Business");
            L("Oppslag i Visma Business: {0} verdier fra {1} ({2} → {3})",
              "Uppslag i Visma Business: {0} värden från {1} ({2} → {3})",
              "Opslag i Visma Business: {0} værdier fra {1} ({2} → {3})",
              "Lookup in Visma Business: {0} values from {1} ({2} → {3})");
            L("ALLE eksisterende rader slettes før importen: {0}",
              "ALLA befintliga rader raderas före importen: {0}",
              "ALLE eksisterende rækker slettes før importen: {0}",
              "ALL existing rows are deleted before the import: {0}");
            L("Kildekolonnen {0} finnes ikke i M3-spørringen","Källkolumnen {0} finns inte i M3-frågan", "Kildekolonnen {0} findes ikke i M3-forespørgslen", "The source column {0} is not in the M3 query");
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
            L("CSV eller Excel (*.csv;*.txt;*.xlsx;*.xlsb)|*.csv;*.txt;*.xlsx;*.xlsm;*.xlsb|CSV (*.csv;*.txt)|*.csv;*.txt|Excel (*.xlsx;*.xlsb)|*.xlsx;*.xlsm;*.xlsb|Alle filer (*.*)|*.*",
              "CSV eller Excel (*.csv;*.txt;*.xlsx;*.xlsb)|*.csv;*.txt;*.xlsx;*.xlsm;*.xlsb|CSV (*.csv;*.txt)|*.csv;*.txt|Excel (*.xlsx;*.xlsb)|*.xlsx;*.xlsm;*.xlsb|Alla filer (*.*)|*.*",
              "CSV eller Excel (*.csv;*.txt;*.xlsx;*.xlsb)|*.csv;*.txt;*.xlsx;*.xlsm;*.xlsb|CSV (*.csv;*.txt)|*.csv;*.txt|Excel (*.xlsx;*.xlsb)|*.xlsx;*.xlsm;*.xlsb|Alle filer (*.*)|*.*",
              "CSV or Excel (*.csv;*.txt;*.xlsx;*.xlsb)|*.csv;*.txt;*.xlsx;*.xlsm;*.xlsb|CSV (*.csv;*.txt)|*.csv;*.txt|Excel (*.xlsx;*.xlsb)|*.xlsx;*.xlsm;*.xlsb|All files (*.*)|*.*");
            L("{0} er en Excel-fil i det gamle formatet .xls, eller den er passordbeskyttet. Lagre den som .xlsx, .xlsb eller CSV uten passord.",
              "{0} är en Excel-fil i det gamla formatet .xls, eller så är den lösenordsskyddad. Spara den som .xlsx, .xlsb eller CSV utan lösenord.",
              "{0} er en Excel-fil i det gamle format .xls, eller den er adgangskodebeskyttet. Gem den som .xlsx, .xlsb eller CSV uden adgangskode.",
              "{0} is an Excel file in the old .xls format, or it is password protected. Save it as .xlsx, .xlsb or CSV without a password.");
            L("{0} er ikke en gyldig .xlsb-fil.", "{0} är inte en giltig .xlsb-fil.", "{0} er ikke en gyldig .xlsb-fil.", "{0} is not a valid .xlsb file.");
            L("Filen mangler xl/workbook.bin og er ikke en gyldig .xlsb-fil.", "Filen saknar xl/workbook.bin och är inte en giltig .xlsb-fil.", "Filen mangler xl/workbook.bin og er ikke en gyldig .xlsb-fil.", "The file has no xl/workbook.bin and is not a valid .xlsb file.");
            L("{0} slutter midt i en post etter rad {1}. Filen er skadet eller ikke ferdig lagret.",
              "{0} slutar mitt i en post efter rad {1}. Filen är skadad eller inte färdigsparad.",
              "{0} slutter midt i en post efter række {1}. Filen er beskadiget eller ikke færdiggemt.",
              "{0} ends in the middle of a record after row {1}. The file is damaged or was not fully saved.");
            L("Ingen fil er valgt.", "Ingen fil är vald.", "Ingen fil er valgt.", "No file selected.");
            L("Finner ikke filen {0}. Kryss av for SQL og fjern krysset igjen for å velge filen på nytt.", "Hittar inte filen {0}. Kryssa i SQL och ta bort krysset igen för att välja filen på nytt.", "Kan ikke finde filen {0}. Sæt kryds ved SQL, og fjern krydset igen for at vælge filen på ny.", "Cannot find the file {0}. Tick SQL and untick it again to choose the file again.");
            L("Kunne ikke lese {0}. Er den åpen i Excel? {1}", "Kunde inte läsa {0}. Är den öppen i Excel? {1}", "Kunne ikke læse {0}. Er den åben i Excel? {1}", "Could not read {0}. Is it open in Excel? {1}");
            L("{0} er tom. Første rad skal være overskrifter med M3-kolonnenavnene.", "{0} är tom. Första raden ska vara rubriker med M3-kolumnnamnen.", "{0} er tom. Første række skal være overskrifter med M3-kolonnenavnene.", "{0} is empty. The first row must be headers with the M3 column names.");
            L("Kolonnen «{0}» finnes to ganger i overskriftsraden i {1}.", "Kolumnen ”{0}” finns två gånger i rubrikraden i {1}.", "Kolonnen »{0}« findes to gange i overskriftsrækken i {1}.", "The column “{0}” appears twice in the header row of {1}.");
            L("Rad {0} i {1} har flere kolonner ({2}) enn overskriftsraden ({3}).", "Rad {0} i {1} har fler kolumner ({2}) än rubrikraden ({3}).", "Række {0} i {1} har flere kolonner ({2}) end overskriftsrækken ({3}).", "Row {0} in {1} has more columns ({2}) than the header row ({3}).");
            L("{0}: kolonne {1} har verdier (første i rad {2}), men ingen overskrift. Kolonnen leses ikke.",
              "{0}: kolumn {1} har värden (första på rad {2}), men ingen rubrik. Kolumnen läses inte.",
              "{0}: kolonne {1} har værdier (første i række {2}), men ingen overskrift. Kolonnen læses ikke.",
              "{0}: column {1} has values (first in row {2}) but no header. The column is not read.");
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
            L("{0:N0} rader har verdier som ikke finnes i kodemapping {1}.csv, og fikk {2}: {3}",
              "{0:N0} rader har värden som inte finns i kodmappning {1}.csv och fick {2}: {3}",
              "{0:N0} rækker har værdier, der ikke findes i kodemapping {1}.csv, og fik {2}: {3}",
              "{0:N0} rows have values that are not in code mapping {1}.csv and got {2}: {3}");
            L("Finner ikke kodemapping {0}","Hittar inte kodmappning {0}", "Kan ikke finde kodemapping {0}", "Cannot find code mapping {0}");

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
            L("Tar full backup av Visma Business-databasen til mappen Backup i prosjektet (når SQL Server kjører på denne maskinen). Gjør dette før hver skarp kjøring, så du kan gå tilbake.",
              "Tar en fullständig säkerhetskopia av Visma Business-databasen till mappen Backup i projektet (när SQL Server körs på den här datorn). Gör detta före varje skarp körning, så att du kan gå tillbaka.",
              "Tager fuld backup af Visma Business-databasen til mappen Backup i projektet (når SQL Server kører på denne maskine). Gør dette før hver skarp kørsel, så du kan gå tilbage.",
              "Takes a full backup of the Visma Business database to the Backup folder in the project (when SQL Server runs on this computer). Do this before every live run so you can go back.");
            L("Setter Visma Business-databasen tilbake til en tidligere backup fra mappen Backup i prosjektet. Alt som er gjort etter backupen, forsvinner. Du må bekrefte med databasenavnet.",
              "Återställer Visma Business-databasen till en tidigare säkerhetskopia från mappen Backup i projektet. Allt som gjorts efter säkerhetskopian försvinner. Du måste bekräfta med databasnamnet.",
              "Sætter Visma Business-databasen tilbage til en tidligere backup fra mappen Backup i projektet. Alt, hvad der er gjort efter backuppen, forsvinder. Du skal bekræfte med databasenavnet.",
              "Restores the Visma Business database to an earlier backup from the Backup folder in the project. Everything done after the backup is lost. You must confirm with the database name.");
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
            L("Utført av",
              "Utfört av",
              "Udført af",
              "Done by");
            L("Navnet på den som har gjort endringene. Alle pusher med samme GitHub-bruker, så navnet settes inn i versjonshistorikken, for eksempel «v1.99 (Kari): …».",
              "Namnet på den som har gjort ändringarna. Alla pushar med samma GitHub-användare, så namnet läggs in i versionshistoriken, till exempel «v1.99 (Kari): …».",
              "Navnet på den, der har lavet ændringerne. Alle pusher med den samme GitHub-bruger, så navnet sættes ind i versionshistorikken, for eksempel «v1.99 (Kari): …».",
              "The name of the person who made the changes. Everyone pushes with the same GitHub user, so the name is added to the version history, for example «v1.99 (Kari): …».");
            L("Skriv hvem som har gjort endringene.",
              "Skriv vem som har gjort ändringarna.",
              "Skriv, hvem der har lavet ændringerne.",
              "Enter who made the changes.");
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
            // Fri Data Import (1.51)
            L("Fri Data Import",
              "Fri dataimport",
              "Fri dataimport",
              "Free Data Import");
            L("Importer til en valgfri tabell i Visma Business med ditt eget SQL-skript, fra en fil eller en database på samme server. Utenom mapping-filene.",
              "Importera till valfri tabell i Visma Business med ditt eget SQL-skript, från en fil eller en databas på samma server. Utanför mappningsfilerna.",
              "Importér til en valgfri tabel i Visma Business med dit eget SQL-script, fra en fil eller en database på samme server. Uden om mapping-filerne.",
              "Import into any table in Visma Business with your own SQL script, from a file or a database on the same server. Outside the mapping files.");
            L("Leser tabellene i Visma Business",
              "Läser tabellerna i Visma Business",
              "Læser tabellerne i Visma Business",
              "Reading the tables in Visma Business");
            L("Fri Data Import: {0:N0} tabeller i {1}, {2:N0} databaser på serveren",
              "Fri dataimport: {0:N0} tabeller i {1}, {2:N0} databaser på servern",
              "Fri dataimport: {0:N0} tabeller i {1}, {2:N0} databaser på serveren",
              "Free Data Import: {0:N0} tables in {1}, {2:N0} databases on the server");
            L("Kunne ikke lagre valgene for Fri Data Import: {0}",
              "Kunde inte spara valen för fri dataimport: {0}",
              "Kunne ikke gemme valgene for fri dataimport: {0}",
              "Could not save the choices for Free Data Import: {0}");
            L("Forhåndsviser Fri Data Import til {0}",
              "Förhandsgranskar fri dataimport till {0}",
              "Forhåndsviser fri dataimport til {0}",
              "Previewing Free Data Import to {0}");
            L("databasen {0}",
              "databasen {0}",
              "databasen {0}",
              "the database {0}");
            L("Forhåndsvisning – Fri Data Import → {0}",
              "Förhandsgranskning – fri dataimport → {0}",
              "Forhåndsvisning – fri dataimport → {0}",
              "Preview – Free Data Import → {0}");
            L("Fri Data Import skriver til tabellen {0} i Visma Business-databasen «{1}».\n\nHar du tatt backup? Fortsette?",
              "Fri dataimport skriver till tabellen {0} i Visma Business-databasen «{1}».\n\nHar du tagit backup? Fortsätta?",
              "Fri dataimport skriver til tabellen {0} i Visma Business-databasen »{1}«.\n\nHar du taget backup? Fortsæt?",
              "Free Data Import writes to the table {0} in the Visma Business database “{1}”.\n\nHave you taken a backup? Continue?");
            L("Fri Data Import til {0}",
              "Fri dataimport till {0}",
              "Fri dataimport til {0}",
              "Free Data Import to {0}");
            L("Fri Data Import: {0:N0} rader lest",
              "Fri dataimport: {0:N0} rader lästa",
              "Fri dataimport: {0:N0} rækker læst",
              "Free Data Import: {0:N0} rows read");
            L("Trykk «Vis feilfil» for å se feilene gruppert etter årsak.",
              "Tryck på «Visa felfil» för att se felen grupperade efter orsak.",
              "Tryk på »Vis fejlfil« for at se fejlene grupperet efter årsag.",
              "Press “Show error file” to see the errors grouped by cause.");
            L("Skriptet bruker {0}, men ingen database er valgt som datakilde.",
              "Skriptet använder {0}, men ingen databas är vald som datakälla.",
              "Scriptet bruger {0}, men ingen database er valgt som datakilde.",
              "The script uses {0}, but no database is selected as data source.");
            L("Fri Data Import til {0}. Slett feltene du ikke trenger, og bytt NULL med kolonnen eller uttrykket fra kilden.",
              "Fri dataimport till {0}. Ta bort fälten du inte behöver och ersätt NULL med kolumnen eller uttrycket från källan.",
              "Fri dataimport til {0}. Slet de felter, du ikke skal bruge, og erstat NULL med kolonnen eller udtrykket fra kilden.",
              "Free Data Import to {0}. Delete the fields you do not need, and replace NULL with the column or expression from the source.");
            L("Påkrevde felt står først. De får 0, tom tekst eller 1900-01-01 hvis de ikke er med.",
              "Obligatoriska fält står först. De får 0, tom text eller 1900-01-01 om de inte är med.",
              "Obligatoriske felter står først. De får 0, tom tekst eller 1900-01-01, hvis de ikke er med.",
              "Required fields come first. They get 0, empty text or 1900-01-01 if they are left out.");
            L("påkrevd",
              "obligatoriskt",
              "obligatorisk",
              "required");
            L("Velg tabellen i Visma Business som dataene skal importeres til.",
              "Välj tabellen i Visma Business som data ska importeras till.",
              "Vælg tabellen i Visma Business, som data skal importeres til.",
              "Select the table in Visma Business to import the data into.");
            L("Velg filen som er datakilde.",
              "Välj filen som är datakälla.",
              "Vælg filen, der er datakilde.",
              "Choose the file used as data source.");
            L("Velg databasen som er datakilde.",
              "Välj databasen som är datakälla.",
              "Vælg databasen, der er datakilde.",
              "Select the database used as data source.");
            L("Velg en tabell i kildedatabasen, eller skriv utlesingsskriptet.",
              "Välj en tabell i källdatabasen, eller skriv utläsningsskriptet.",
              "Vælg en tabel i kildedatabasen, eller skriv udlæsningsscriptet.",
              "Select a table in the source database, or write the read-out script.");
            L("Kolonne {0} i utlesingen har ikke navn. Gi den et navn med AS.",
              "Kolumn {0} i utläsningen saknar namn. Ge den ett namn med AS.",
              "Kolonne {0} i udlæsningen har intet navn. Giv den et navn med AS.",
              "Column {0} in the read-out has no name. Give it a name with AS.");
            L("Disse kolonnene står mer enn én gang i resultatet: {0}",
              "Dessa kolumner finns mer än en gång i resultatet: {0}",
              "Disse kolonner står mere end én gang i resultatet: {0}",
              "These columns appear more than once in the result: {0}");
            L("{0:N0} rader fra {1} er lagt i {2}",
              "{0:N0} rader från {1} har lagts i {2}",
              "{0:N0} rækker fra {1} er lagt i {2}",
              "{0:N0} rows from {1} were loaded into {2}");
            L("(uten navn, kolonne {0})",
              "(utan namn, kolumn {0})",
              "(uden navn, kolonne {0})",
              "(no name, column {0})");
            L("Disse kolonnene finnes ikke i {0}: {1}. Kolonnenavnene i resultatet må hete som feltene i tabellen (bruk AS).",
              "Dessa kolumner finns inte i {0}: {1}. Kolumnnamnen i resultatet måste heta som fälten i tabellen (använd AS).",
              "Disse kolonner findes ikke i {0}: {1}. Kolonnenavnene i resultatet skal hedde som felterne i tabellen (brug AS).",
              "These columns do not exist in {0}: {1}. The column names in the result must match the fields in the table (use AS).");
            L("Disse feltene i {0} kan ikke skrives (identitet, beregnet eller tidsstempel): {1}",
              "Dessa fält i {0} kan inte skrivas (identitet, beräknat eller tidsstämpel): {1}",
              "Disse felter i {0} kan ikke skrives (identitet, beregnet eller tidsstempel): {1}",
              "These fields in {0} cannot be written (identity, computed or timestamp): {1}");
            L("Starter «{0}» fra {1}",
              "Startar «{0}» från {1}",
              "Starter »{0}« fra {1}",
              "Starting “{0}” from {1}");
            L("Tabellen {0} finnes ikke i Visma Business-databasen.",
              "Tabellen {0} finns inte i Visma Business-databasen.",
              "Tabellen {0} findes ikke i Visma Business-databasen.",
              "The table {0} does not exist in the Visma Business database.");
            L("Skriptet er kjørt i Visma Business-databasen: {0:N0} rader endret",
              "Skriptet har körts i Visma Business-databasen: {0:N0} rader ändrade",
              "Scriptet er kørt i Visma Business-databasen: {0:N0} rækker ændret",
              "The script has run in the Visma Business database: {0:N0} rows changed");
            L("Påkrevde felt som ikke er med, får 0, tom tekst eller 1900-01-01: {0}",
              "Obligatoriska fält som inte är med får 0, tom text eller 1900-01-01: {0}",
              "Obligatoriske felter, der ikke er med, får 0, tom tekst eller 1900-01-01: {0}",
              "Required fields that are not included get 0, empty text or 1900-01-01: {0}");
            L("Forhåndsvisning virker bare for skript som starter med SELECT eller WITH. Bruk prøvekjøring for andre skript.",
              "Förhandsgranskning fungerar bara för skript som börjar med SELECT eller WITH. Använd testkörning för andra skript.",
              "Forhåndsvisning virker kun for scripts, der starter med SELECT eller WITH. Brug prøvekørsel til andre scripts.",
              "Preview only works for scripts that start with SELECT or WITH. Use a trial run for other scripts.");
            L("{0}: kuttet til {1} tegn",
              "{0}: kortad till {1} tecken",
              "{0}: forkortet til {1} tegn",
              "{0}: cut to {1} characters");
            L("Tabell i Visma Business",
              "Tabell i Visma Business",
              "Tabel i Visma Business",
              "Table in Visma Business");
            L("Lag SELECT-mal",
              "Skapa SELECT-mall",
              "Lav SELECT-skabelon",
              "Create SELECT template");
            L("{0} tabeller lest fra Visma Business-databasen nå. Skriv for å søke.",
              "{0} tabeller lästa från Visma Business-databasen nu. Skriv för att söka.",
              "{0} tabeller læst fra Visma Business-databasen nu. Skriv for at søge.",
              "{0} tables read from the Visma Business database just now. Type to search.");
            L("Tabellen i Visma Business som dataene skal skrives til. Listen leses fra databasen hver gang vinduet åpnes. Skriv for å søke, f.eks. Actor eller Prod.",
              "Tabellen i Visma Business som data ska skrivas till. Listan läses från databasen varje gång fönstret öppnas. Skriv för att söka, t.ex. Actor eller Prod.",
              "Tabellen i Visma Business, som data skal skrives til. Listen læses fra databasen, hver gang vinduet åbnes. Skriv for at søge, f.eks. Actor eller Prod.",
              "The table in Visma Business the data is written to. The list is read from the database every time the window opens. Type to search, e.g. Actor or Prod.");
            L("Lager en SELECT fra #Kilde med alle feltene i tabellen (påkrevde felt først, med type og navn i Visma Business). Erstatter teksten i importskriptet etter at du har bekreftet.",
              "Skapar en SELECT från #Kilde med alla fält i tabellen (obligatoriska fält först, med typ och namn i Visma Business). Ersätter texten i importskriptet efter att du bekräftat.",
              "Laver en SELECT fra #Kilde med alle felter i tabellen (obligatoriske felter først, med type og navn i Visma Business). Erstatter teksten i importscriptet, når du har bekræftet.",
              "Creates a SELECT from #Kilde with all the fields in the table (required fields first, with type and name in Visma Business). Replaces the text in the import script after you confirm.");
            L("SQL-skript for importen",
              "SQL-skript för importen",
              "SQL-script til importen",
              "SQL script for the import");
            L("Kan du ikke SQL-skript, spør Claude",
              "Kan du inte SQL-skript, fråga Claude",
              "Kan du ikke SQL-script, så spørg Claude",
              "Don't know SQL scripts? Ask Claude");
            L("Datakilden (filen eller utlesingen fra databasen) heter #Kilde i skriptet. SELECT eller WITH: radene skrives til tabellen, og kolonnenavnene må hete som feltene (bruk AS). Tomt skript: #Kilde skrives rett inn. Andre skript (INSERT, UPDATE …) kjøres som de er i Visma Business-databasen.",
              "Datakällan (filen eller utläsningen från databasen) heter #Kilde i skriptet. SELECT eller WITH: raderna skrivs till tabellen, och kolumnnamnen måste heta som fälten (använd AS). Tomt skript: #Kilde skrivs in direkt. Andra skript (INSERT, UPDATE …) körs som de är i Visma Business-databasen.",
              "Datakilden (filen eller udlæsningen fra databasen) hedder #Kilde i scriptet. SELECT eller WITH: rækkerne skrives til tabellen, og kolonnenavnene skal hedde som felterne (brug AS). Tomt script: #Kilde skrives direkte ind. Andre scripts (INSERT, UPDATE …) køres, som de er, i Visma Business-databasen.",
              "The data source (the file or the read-out from the database) is called #Kilde in the script. SELECT or WITH: the rows are written to the table, and the column names must match the fields (use AS). Empty script: #Kilde is written straight in. Other scripts (INSERT, UPDATE …) run as they are in the Visma Business database.");
            L("Importskriptet leser fra #Kilde og skriver til tabellen. Alt kjøres i én transaksjon i Visma Business, og prøvekjøring ruller tilbake.\n@CONO, @DIVI og @FROMYEAR fylles inn fra Tilkobling og utvalg. {0} = Visma Business-databasen, {1} = kildedatabasen.",
              "Importskriptet läser från #Kilde och skriver till tabellen. Allt körs i en transaktion i Visma Business, och testkörning rullar tillbaka.\n@CONO, @DIVI och @FROMYEAR fylls i från Anslutning och urval. {0} = Visma Business-databasen, {1} = källdatabasen.",
              "Importscriptet læser fra #Kilde og skriver til tabellen. Alt køres i én transaktion i Visma Business, og prøvekørsel ruller tilbage.\n@CONO, @DIVI og @FROMYEAR udfyldes fra Forbindelse og udvalg. {0} = Visma Business-databasen, {1} = kildedatabasen.",
              "The import script reads from #Kilde and writes to the table. Everything runs in one transaction in Visma Business, and a trial run rolls back.\n@CONO, @DIVI and @FROMYEAR are filled in from Connection and selection. {0} = the Visma Business database, {1} = the source database.");
            L("Datakilde",
              "Datakälla",
              "Datakilde",
              "Data source");
            L("Fil (CSV eller Excel)",
              "Fil (CSV eller Excel)",
              "Fil (CSV eller Excel)",
              "File (CSV or Excel)");
            L("Database på samme server (SQL)",
              "Databas på samma server (SQL)",
              "Database på samme server (SQL)",
              "Database on the same server (SQL)");
            L("Velg fil …",
              "Välj fil …",
              "Vælg fil …",
              "Choose file …");
            L("Tabell i kildedatabasen",
              "Tabell i källdatabasen",
              "Tabel i kildedatabasen",
              "Table in the source database");
            L("Dataene hentes fra en CSV- eller Excel-fil (.csv, .txt, .xlsx, .xlsb). I importskriptet heter filen #Kilde, med overskriftene som kolonnenavn.",
              "Data hämtas från en CSV- eller Excel-fil (.csv, .txt, .xlsx, .xlsb). I importskriptet heter filen #Kilde, med rubrikerna som kolumnnamn.",
              "Data hentes fra en CSV- eller Excel-fil (.csv, .txt, .xlsx, .xlsb). I importscriptet hedder filen #Kilde, med overskrifterne som kolonnenavne.",
              "The data is read from a CSV or Excel file (.csv, .txt, .xlsx, .xlsb). In the import script the file is called #Kilde, with the headings as column names.");
            L("Dataene leses ut fra en annen database på samme SQL Server, med samme pålogging: velg tabellen, eller skriv et eget utlesingsskript. Resultatet heter #Kilde i importskriptet.",
              "Data läses ut från en annan databas på samma SQL Server, med samma inloggning: välj tabellen, eller skriv ett eget utläsningsskript. Resultatet heter #Kilde i importskriptet.",
              "Data læses ud fra en anden database på samme SQL Server, med samme login: vælg tabellen, eller skriv et eget udlæsningsscript. Resultatet hedder #Kilde i importscriptet.",
              "The data is read out of another database on the same SQL Server, with the same login: select the table, or write your own read-out script. The result is called #Kilde in the import script.");
            L("Filen som er datakilde. Første rad er overskrifter.",
              "Filen som är datakälla. Första raden är rubriker.",
              "Filen, der er datakilde. Første række er overskrifter.",
              "The file used as data source. The first row holds the headings.");
            L("Databasen på samme SQL Server som dataene leses ut fra. Listen viser databasene innloggingen har tilgang til.",
              "Databasen på samma SQL Server som data läses ut från. Listan visar de databaser inloggningen har åtkomst till.",
              "Databasen på samme SQL Server, som data læses ud fra. Listen viser de databaser, login'et har adgang til.",
              "The database on the same SQL Server that the data is read out of. The list shows the databases the login has access to.");
            L("Tabellene og visningene i kildedatabasen, lest når databasen velges. Velger du en tabell, fylles utlesingsskriptet ut med kolonnene.",
              "Tabellerna och vyerna i källdatabasen, lästa när databasen väljs. Väljer du en tabell fylls utläsningsskriptet i med kolumnerna.",
              "Tabellerne og visningerne i kildedatabasen, læst når databasen vælges. Vælger du en tabel, udfyldes udlæsningsscriptet med kolonnerne.",
              "The tables and views in the source database, read when the database is selected. Selecting a table fills in the read-out script with its columns.");
            L("SELECT-skriptet som leser dataene ut av kildedatabasen. Det kjøres i den databasen, og resultatet heter #Kilde i importskriptet. Tomt = hele tabellen som er valgt over.",
              "SELECT-skriptet som läser ut data ur källdatabasen. Det körs i den databasen, och resultatet heter #Kilde i importskriptet. Tomt = hela tabellen som är vald ovan.",
              "SELECT-scriptet, der læser data ud af kildedatabasen. Det køres i den database, og resultatet hedder #Kilde i importscriptet. Tomt = hele tabellen, der er valgt ovenfor.",
              "The SELECT script that reads the data out of the source database. It runs in that database, and the result is called #Kilde in the import script. Empty = the whole table selected above.");
            L("Kjør import",
              "Kör import",
              "Kør import",
              "Run import");
            L("Lukk",
              "Stäng",
              "Luk",
              "Close");
            L("Avkrysset: importen kjøres helt, men alt rulles tilbake til slutt, så ingenting lagres. Uten kryss lagres dataene i Visma Business (ta backup først).",
              "Markerad: importen körs helt, men allt rullas tillbaka till slut, så ingenting sparas. Utan markering sparas data i Visma Business (ta backup först).",
              "Markeret: importen køres helt, men alt rulles tilbage til sidst, så intet gemmes. Uden markering gemmes data i Visma Business (tag backup først).",
              "Checked: the import runs in full, but everything is rolled back at the end, so nothing is saved. Unchecked, the data is saved in Visma Business (take a backup first).");
            L("Viser de første 200 radene importskriptet gir, med feil merket. Ingenting skrives. Virker når importskriptet er tomt eller starter med SELECT eller WITH.",
              "Visar de första 200 raderna importskriptet ger, med fel markerade. Ingenting skrivs. Fungerar när importskriptet är tomt eller börjar med SELECT eller WITH.",
              "Viser de første 200 rækker, importscriptet giver, med fejl markeret. Intet skrives. Virker, når importscriptet er tomt eller starter med SELECT eller WITH.",
              "Shows the first 200 rows the import script returns, with errors marked. Nothing is written. Works when the import script is empty or starts with SELECT or WITH.");
            L("Kjører importen til den valgte tabellen. Følg med i aktivitetsvinduet i hovedvinduet; Stopp der avbryter og ruller tilbake. Valgene huskes til neste gang.",
              "Kör importen till den valda tabellen. Följ med i aktivitetsfönstret i huvudfönstret; Stoppa där avbryter och rullar tillbaka. Valen sparas till nästa gång.",
              "Kører importen til den valgte tabel. Følg med i aktivitetsvinduet i hovedvinduet; Stop dér afbryder og ruller tilbage. Valgene huskes til næste gang.",
              "Runs the import into the selected table. Follow it in the activity window in the main window; Stop there cancels and rolls back. The choices are remembered for next time.");
            L("Lukker vinduet. Valgene er lagret fra siste kjøring eller forhåndsvisning.",
              "Stänger fönstret. Valen sparades vid senaste körning eller förhandsgranskning.",
              "Lukker vinduet. Valgene blev gemt ved sidste kørsel eller forhåndsvisning.",
              "Closes the window. The choices were saved at the last run or preview.");
            L("Erstatte utlesingsskriptet med en SELECT fra {0}?",
              "Ersätta utläsningsskriptet med en SELECT från {0}?",
              "Erstat udlæsningsscriptet med en SELECT fra {0}?",
              "Replace the read-out script with a SELECT from {0}?");
            L("Finnes ikke i Visma Business-databasen",
              "Finns inte i Visma Business-databasen",
              "Findes ikke i Visma Business-databasen",
              "Does not exist in the Visma Business database");
            L("{0:N0} felt, {1:N0} påkrevde · {2:N0} rader i tabellen nå",
              "{0:N0} fält, {1:N0} obligatoriska · {2:N0} rader i tabellen nu",
              "{0:N0} felter, {1:N0} obligatoriske · {2:N0} rækker i tabellen nu",
              "{0:N0} fields, {1:N0} required · {2:N0} rows in the table now");
            L("Erstatte skriptet med en mal for {0}?",
              "Ersätta skriptet med en mall för {0}?",
              "Erstat scriptet med en skabelon for {0}?",
              "Replace the script with a template for {0}?");
            L("Velg fil for Fri Data Import",
              "Välj fil för fri dataimport",
              "Vælg fil til fri dataimport",
              "Choose file for Free Data Import");
            // Fri Data Import, nytt oppsett (1.52)
            L("Utlesing fra kildedatabasen (SELECT)",
              "Utläsning från källdatabasen (SELECT)",
              "Udlæsning fra kildedatabasen (SELECT)",
              "Read-out from the source database (SELECT)");
            L("Kjøres i kildedatabasen. Resultatet heter #Kilde i importskriptet. Tomt skript leser hele tabellen som er valgt under Datakilde.",
              "Körs i källdatabasen. Resultatet heter #Kilde i importskriptet. Tomt skript läser hela tabellen som är vald under Datakälla.",
              "Køres i kildedatabasen. Resultatet hedder #Kilde i importscriptet. Tomt script læser hele tabellen, der er valgt under Datakilde.",
              "Runs in the source database. The result is called #Kilde in the import script. An empty script reads the whole table selected under Data source.");
            // Statusfeltet etter Importsteg (1.55)
            L("Hva programmet gjør nå: Klar, eller steget som kjører og hvor mange rader som er lest.",
              "Vad programmet gör nu: Klar, eller steget som körs och hur många rader som har lästs.",
              "Hvad programmet gør nu: Klar, eller trinnet der køres, og hvor mange rækker der er læst.",
              "What the program is doing now: Ready, or the step that is running and how many rows have been read.");
            // Fri Data Import: kolonner som hoppes over og forslag til tabell (1.56)
            L("og {0} til",
              "och {0} till",
              "og {0} mere",
              "and {0} more");
            L("Kolonnene passer best til tabellen {0} ({1} av {2} kolonner). Er det riktig tabell?",
              "Kolumnerna passar bäst till tabellen {0} ({1} av {2} kolumner). Är det rätt tabell?",
              "Kolonnerne passer bedst til tabellen {0} ({1} af {2} kolonner). Er det den rigtige tabel?",
              "The columns best match the table {0} ({1} of {2} columns). Is that the right table?");
            L("Ingen av kolonnene i datakilden finnes i {0}.",
              "Ingen av kolumnerna i datakällan finns i {0}.",
              "Ingen af kolonnerne i datakilden findes i {0}.",
              "None of the columns in the data source exist in {0}.");
            L("{0} kolonner i datakilden finnes ikke i {1} (eller kan ikke skrives) og er hoppet over: {2}",
              "{0} kolumner i datakällan finns inte i {1} (eller kan inte skrivas) och har hoppats över: {2}",
              "{0} kolonner i datakilden findes ikke i {1} (eller kan ikke skrives) og er sprunget over: {2}",
              "{0} columns in the data source do not exist in {1} (or cannot be written) and were skipped: {2}");
            // ---------------------------------------------------------------- Fra system / Til system og Visma NXT (fra 1.57)
            L("Den lagrede klienthemmeligheten for Visma NXT kunne ikke leses. Skriv den inn på nytt og lagre.",
              "Den sparade klienthemligheten för Visma NXT kunde inte läsas. Skriv in den igen och spara.",
              "Den gemte klienthemmelighed for Visma NXT kunne ikke læses. Indtast den igen, og gem.",
              "The saved client secret for Visma NXT could not be read. Enter it again and save.");
            L("Fra system",
              "Från system",
              "Fra system",
              "From system");
            L("Til system",
              "Till system",
              "Til system",
              "To system");
            L("Systemet det konverteres fra. Foreløpig kan bare M3 velges.",
              "Systemet som konverteras från. För närvarande kan bara M3 väljas.",
              "Systemet, der konverteres fra. Indtil videre kan kun M3 vælges.",
              "The system to convert from. For now, only M3 can be selected.");
            L("System",
              "System",
              "System",
              "System");
            L("SQL Server-instansen der M3-databasen ligger, f.eks. SERVER eller SERVER\\INSTANS. Kan være en annen server enn Visma Business.",
              "SQL Server-instansen där M3-databasen finns, t.ex. SERVER eller SERVER\\INSTANS. Kan vara en annan server än Visma Business.",
              "SQL Server-instansen, hvor M3-databasen ligger, f.eks. SERVER eller SERVER\\INSTANS. Kan være en anden server end Visma Business.",
              "The SQL Server instance where the M3 database is, e.g. SERVER or SERVER\\INSTANCE. Can be a different server than Visma Business.");
            L("SQL Server-login (SQL-pålogging) mot M3-databasen.",
              "SQL Server-inloggning (SQL-autentisering) mot M3-databasen.",
              "SQL Server-login (SQL-godkendelse) til M3-databasen.",
              "SQL Server login (SQL authentication) for the M3 database.");
            L("Passordet til SQL-login mot M3. Lagres kryptert (Windows DPAPI) for innlogget Windows-bruker.",
              "Lösenordet till SQL-inloggningen mot M3. Sparas krypterat (Windows DPAPI) för inloggad Windows-användare.",
              "Adgangskoden til SQL-login til M3. Gemmes krypteret (Windows DPAPI) for den indloggede Windows-bruger.",
              "The password for the SQL login to M3. Saved encrypted (Windows DPAPI) for the signed-in Windows user.");
            L("Systemet det konverteres til: Visma Business (firmadatabase på SQL Server) eller Visma NXT (firma i skyen, via API).",
              "Systemet som konverteras till: Visma Business (företagsdatabas på SQL Server) eller Visma NXT (företag i molnet, via API).",
              "Systemet, der konverteres til: Visma Business (firmadatabase på SQL Server) eller Visma NXT (firma i skyen, via API).",
              "The system to convert to: Visma Business (company database on SQL Server) or Visma NXT (company in the cloud, via API).");
            L("SQL Server-instansen der Visma Business-databasen ligger, f.eks. SERVER eller SERVER\\INSTANS",
              "SQL Server-instansen där Visma Business-databasen finns, t.ex. SERVER eller SERVER\\INSTANS",
              "SQL Server-instansen, hvor Visma Business-databasen ligger, f.eks. SERVER eller SERVER\\INSTANS",
              "The SQL Server instance where the Visma Business database is, e.g. SERVER or SERVER\\INSTANCE");
            L("SQL Server-login (SQL-pålogging) mot Visma Business-databasen.",
              "SQL Server-inloggning (SQL-autentisering) mot Visma Business-databasen.",
              "SQL Server-login (SQL-godkendelse) til Visma Business-databasen.",
              "SQL Server login (SQL authentication) for the Visma Business database.");
            L("Firma-ID",
              "Företags-ID",
              "Firma-ID",
              "Company ID");
            L("ISV-bruker",
              "ISV-användare",
              "ISV-bruger",
              "ISV user");
            L("Klienthemmelighet",
              "Klienthemlighet",
              "Klienthemmelighed",
              "Client secret");
            L("Pålogging som tjenesteapp (client credentials) fra Visma Developer Portal. Appen må ha tilgang til firmaet i Business NXT (Connect Application Access).\nImport til Visma NXT kommer i en senere versjon. Nå kan tilkoblingen lagres og testes.",
              "Inloggning som tjänsteapp (client credentials) från Visma Developer Portal. Appen måste ha åtkomst till företaget i Business NXT (Connect Application Access).\nImport till Visma NXT kommer i en senare version. Nu kan anslutningen sparas och testas.",
              "Login som serviceapp (client credentials) fra Visma Developer Portal. Appen skal have adgang til firmaet i Business NXT (Connect Application Access).\nImport til Visma NXT kommer i en senere version. Nu kan forbindelsen gemmes og testes.",
              "Sign-in as a service app (client credentials) from the Visma Developer Portal. The app must have access to the company in Business NXT (Connect Application Access).\nImport to Visma NXT will come in a later version. For now, the connection can be saved and tested.");
            L("Firma-ID i Visma NXT (Visma.net company ID), f.eks. 9112233. Står i Visma.net Admin og i Business NXT under firmaet.",
              "Företags-ID i Visma NXT (Visma.net company ID), t.ex. 9112233. Finns i Visma.net Admin och i Business NXT under företaget.",
              "Firma-ID i Visma NXT (Visma.net company ID), f.eks. 9112233. Står i Visma.net Admin og i Business NXT under firmaet.",
              "Company ID in Visma NXT (Visma.net company ID), e.g. 9112233. Shown in Visma.net Admin and in Business NXT under the company.");
            L("ISV-brukeren: klient-ID-en til tjenesteappen fra Visma Developer Portal. Samme navn som brukeren med Connect application i Business NXT.",
              "ISV-användaren: tjänsteappens klient-ID från Visma Developer Portal. Samma namn som användaren med Connect application i Business NXT.",
              "ISV-brugeren: serviceappens klient-ID fra Visma Developer Portal. Samme navn som brugeren med Connect application i Business NXT.",
              "The ISV user: the client ID of the service app from the Visma Developer Portal. Same name as the user with Connect application in Business NXT.");
            L("Klienthemmeligheten til tjenesteappen. Vises bare én gang når den lages i Visma Developer Portal. Lagres kryptert (Windows DPAPI) for innlogget Windows-bruker.",
              "Klienthemligheten för tjänsteappen. Visas bara en gång när den skapas i Visma Developer Portal. Sparas krypterad (Windows DPAPI) för inloggad Windows-användare.",
              "Klienthemmeligheden til serviceappen. Vises kun én gang, når den oprettes i Visma Developer Portal. Gemmes krypteret (Windows DPAPI) for den indloggede Windows-bruger.",
              "The client secret of the service app. Shown only once when it is created in the Visma Developer Portal. Saved encrypted (Windows DPAPI) for the signed-in Windows user.");
            L("Kobler til Fra system og Til system med feltene over og viser resultatet i aktivitetsvinduet. Endrer ingenting. Gjør dette hver gang tilkoblingen er endret.",
              "Ansluter till Från system och Till system med fälten ovan och visar resultatet i aktivitetsfönstret. Ändrar ingenting. Gör detta varje gång anslutningen har ändrats.",
              "Forbinder til Fra system og Til system med felterne ovenfor og viser resultatet i aktivitetsvinduet. Ændrer intet. Gør dette, hver gang forbindelsen er ændret.",
              "Connects to the From system and To system with the fields above and shows the result in the activity window. Changes nothing. Do this every time the connection is changed.");
            L("Lagrer feltene over i konfig\\innstillinger.json, så de er fylt inn neste gang. Passord og klienthemmelighet lagres kryptert.",
              "Sparar fälten ovan i konfig\\innstillinger.json, så att de är ifyllda nästa gång. Lösenord och klienthemlighet sparas krypterade.",
              "Gemmer felterne ovenfor i konfig\\innstillinger.json, så de er udfyldt næste gang. Adgangskoder og klienthemmelighed gemmes krypteret.",
              "Saves the fields above in konfig\\innstillinger.json so they are filled in next time. Passwords and the client secret are saved encrypted.");
            L("Til system er Visma NXT. Import til Visma NXT kommer i en senere versjon, så stegene kan ikke kjøres ennå. Velg Visma Business under Tilkobling og utvalg for å importere til en VB-database.",
              "Till system är Visma NXT. Import till Visma NXT kommer i en senare version, så stegen kan inte köras än. Välj Visma Business under Anslutning och urval för att importera till en VB-databas.",
              "Til system er Visma NXT. Import til Visma NXT kommer i en senere version, så trinnene kan ikke køres endnu. Vælg Visma Business under Forbindelse og udvalg for at importere til en VB-database.",
              "To system is Visma NXT. Import to Visma NXT will come in a later version, so the steps cannot be run yet. Choose Visma Business under Connection and selection to import into a VB database.");
            L("Bytt Til system på fanen Tilkobling og utvalg.",
              "Byt Till system på fliken Anslutning och urval.",
              "Skift Til system på fanen Forbindelse og udvalg.",
              "Change the To system on the Connection and selection tab.");
            L("Konverteringsfabrikken {0} – {1} til {2}",
              "Konverteringsfabrikken {0} – {1} till {2}",
              "Konverteringsfabrikken {0} – {1} til {2}",
              "Konverteringsfabrikken {0} – {1} to {2}");
            L("{0}: Til system er Visma NXT. Import til Visma NXT kommer i en senere versjon. Velg Visma Business under Tilkobling og utvalg.",
              "{0}: Till system är Visma NXT. Import till Visma NXT kommer i en senare version. Välj Visma Business under Anslutning och urval.",
              "{0}: Til system er Visma NXT. Import til Visma NXT kommer i en senere version. Vælg Visma Business under Forbindelse og udvalg.",
              "{0}: To system is Visma NXT. Import to Visma NXT will come in a later version. Choose Visma Business under Connection and selection.");
            L("SQL-instans for {0} er ikke fylt inn.",
              "SQL-instans för {0} är inte ifylld.",
              "SQL-instans for {0} er ikke udfyldt.",
              "SQL instance for {0} is not filled in.");
            L("SQL-login for {0} er ikke fylt inn.",
              "SQL-inloggning för {0} är inte ifylld.",
              "SQL-login for {0} er ikke udfyldt.",
              "SQL login for {0} is not filled in.");
            L("Firma-ID for Visma NXT er ikke fylt inn.",
              "Företags-ID för Visma NXT är inte ifyllt.",
              "Firma-ID for Visma NXT er ikke udfyldt.",
              "Company ID for Visma NXT is not filled in.");
            L("Firma-ID for Visma NXT skal være et tall, f.eks. 9112233. Den står i Visma.net Admin eller i Business NXT.",
              "Företags-ID för Visma NXT ska vara ett tal, t.ex. 9112233. Det finns i Visma.net Admin eller i Business NXT.",
              "Firma-ID for Visma NXT skal være et tal, f.eks. 9112233. Det står i Visma.net Admin eller i Business NXT.",
              "Company ID for Visma NXT must be a number, e.g. 9112233. It is shown in Visma.net Admin or in Business NXT.");
            L("ISV-bruker for Visma NXT er ikke fylt inn.",
              "ISV-användare för Visma NXT är inte ifylld.",
              "ISV-bruger for Visma NXT er ikke udfyldt.",
              "ISV user for Visma NXT is not filled in.");
            L("Klienthemmelighet for Visma NXT er ikke fylt inn.",
              "Klienthemlighet för Visma NXT är inte ifylld.",
              "Klienthemmelighed for Visma NXT er ikke udfyldt.",
              "Client secret for Visma NXT is not filled in.");
            L("Visma NXT: uventet svar fra API-et: {0}",
              "Visma NXT: oväntat svar från API:et: {0}",
              "Visma NXT: uventet svar fra API'et: {0}",
              "Visma NXT: unexpected response from the API: {0}");
            L("Visma NXT: tomt svar fra API-et.",
              "Visma NXT: tomt svar från API:et.",
              "Visma NXT: tomt svar fra API'et.",
              "Visma NXT: empty response from the API.");
            L("Visma NXT: firma-ID {0}, {1:N0} kontoer i kontoplanen",
              "Visma NXT: företags-ID {0}, {1:N0} konton i kontoplanen",
              "Visma NXT: firma-ID {0}, {1:N0} konti i kontoplanen",
              "Visma NXT: company ID {0}, {1:N0} accounts in the chart of accounts");
            L("Fikk ikke tilgang til firmaet. Sjekk at tjenesteappen er lagt inn i Connect Application Access for firmaet.",
              "Fick inte åtkomst till företaget. Kontrollera att tjänsteappen har lagts in i Connect Application Access för företaget.",
              "Fik ikke adgang til firmaet. Kontrollér, at serviceappen er tilføjet i Connect Application Access for firmaet.",
              "Could not access the company. Check that the service app has been added to Connect Application Access for the company.");
            L("Visma NXT: firma-ID {0}: {1}",
              "Visma NXT: företags-ID {0}: {1}",
              "Visma NXT: firma-ID {0}: {1}",
              "Visma NXT: company ID {0}: {1}");
            L("sjekk ISV-bruker og klienthemmelighet",
              "kontrollera ISV-användare och klienthemlighet",
              "kontrollér ISV-bruger og klienthemmelighed",
              "check the ISV user and client secret");
            L("Visma NXT: fikk ikke token fra Visma Connect (HTTP {0}): {1}",
              "Visma NXT: fick ingen token från Visma Connect (HTTP {0}): {1}",
              "Visma NXT: fik ikke token fra Visma Connect (HTTP {0}): {1}",
              "Visma NXT: could not get a token from Visma Connect (HTTP {0}): {1}");
            L("Visma NXT: API-et avviste tilgangen (HTTP {0}). Sjekk at tjenesteappen er godkjent for Business NXT GraphQL Service API.",
              "Visma NXT: API:et nekade åtkomst (HTTP {0}). Kontrollera att tjänsteappen är godkänd för Business NXT GraphQL Service API.",
              "Visma NXT: API'et afviste adgangen (HTTP {0}). Kontrollér, at serviceappen er godkendt til Business NXT GraphQL Service API.",
              "Visma NXT: the API refused access (HTTP {0}). Check that the service app is approved for the Business NXT GraphQL Service API.");
            L("Visma NXT: API-et svarte HTTP {0}.",
              "Visma NXT: API:et svarade HTTP {0}.",
              "Visma NXT: API'et svarede HTTP {0}.",
              "Visma NXT: the API returned HTTP {0}.");
            L("Visma NXT: får ikke kontakt med {0}: {1}",
              "Visma NXT: får ingen kontakt med {0}: {1}",
              "Visma NXT: kan ikke få forbindelse til {0}: {1}",
              "Visma NXT: cannot reach {0}: {1}");
            // ---------------------------------------------------------------- egne knapper i Fra system og Til system (fra 1.58)
            L("Test tilkobling",
              "Testa anslutning",
              "Test forbindelse",
              "Test connection");
            L("Kobler til M3 med feltene i Fra system og viser resultatet i aktivitetsvinduet. Endrer ingenting.",
              "Ansluter till M3 med fälten i Från system och visar resultatet i aktivitetsfönstret. Ändrar ingenting.",
              "Forbinder til M3 med felterne i Fra system og viser resultatet i aktivitetsvinduet. Ændrer intet.",
              "Connects to M3 with the fields in From system and shows the result in the activity window. Changes nothing.");
            L("Innstillingene for Fra system er lagret",
              "Inställningarna för Från system har sparats",
              "Indstillingerne for Fra system er gemt",
              "The From system settings have been saved");
            L("Lagrer bare feltene i Fra system i konfig\\innstillinger.json. Passordet lagres kryptert. Til system endres ikke.",
              "Sparar bara fälten i Från system i konfig\\innstillinger.json. Lösenordet sparas krypterat. Till system ändras inte.",
              "Gemmer kun felterne i Fra system i konfig\\innstillinger.json. Adgangskoden gemmes krypteret. Til system ændres ikke.",
              "Saves only the fields in From system in konfig\\innstillinger.json. The password is saved encrypted. To system is not changed.");
            L("Kobler til Visma Business (SQL) eller Visma NXT (API) med feltene i Til system og viser resultatet i aktivitetsvinduet. Endrer ingenting.",
              "Ansluter till Visma Business (SQL) eller Visma NXT (API) med fälten i Till system och visar resultatet i aktivitetsfönstret. Ändrar ingenting.",
              "Forbinder til Visma Business (SQL) eller Visma NXT (API) med felterne i Til system og viser resultatet i aktivitetsvinduet. Ændrer intet.",
              "Connects to Visma Business (SQL) or Visma NXT (API) with the fields in To system and shows the result in the activity window. Changes nothing.");
            L("Innstillingene for Til system er lagret",
              "Inställningarna för Till system har sparats",
              "Indstillingerne for Til system er gemt",
              "The To system settings have been saved");
            L("Lagrer bare feltene i Til system i konfig\\innstillinger.json. Passord og klienthemmelighet lagres kryptert. Fra system endres ikke.",
              "Sparar bara fälten i Till system i konfig\\innstillinger.json. Lösenord och klienthemlighet sparas krypterade. Från system ändras inte.",
              "Gemmer kun felterne i Til system i konfig\\innstillinger.json. Adgangskode og klienthemmelighed gemmes krypteret. Fra system ændres ikke.",
              "Saves only the fields in To system in konfig\\innstillinger.json. The password and client secret are saved encrypted. From system is not changed.");
            L("Tester tilkoblingen til Fra system",
              "Testar anslutningen till Från system",
              "Tester forbindelsen til Fra system",
              "Testing the connection to From system");
            L("Tester tilkoblingen til Til system",
              "Testar anslutningen till Till system",
              "Tester forbindelsen til Til system",
              "Testing the connection to To system");
            // Import til Visma NXT (fra 1.63)
            L("Til system velges på fanen Tilkobling og utvalg. Bare stegene som kan sendes til Visma NXT, vises.",
              "Till system väljs på fliken Anslutning och urval. Bara stegen som kan skickas till Visma NXT visas.",
              "Til system vælges på fanen Forbindelse og udvalg. Kun de trin, der kan sendes til Visma NXT, vises.",
              "To system is selected on the Connection and selection tab. Only the steps that can be sent to Visma NXT are shown.");
            L("Til system er Visma NXT (firma-ID {0}). Stegene under sendes til Visma NXT med API-et. Prøvekjøring kontrollerer radene uten å sende noe. Det siste en skarp kjøring laget, kan slettes med «Slett i NXT».",
              "Till system är Visma NXT (företags-ID {0}). Stegen nedan skickas till Visma NXT via API:et. Testkörning kontrollerar raderna utan att skicka något. Det som den senaste skarpa körningen skapade kan raderas med ”Radera i NXT”.",
              "Til system er Visma NXT (firma-ID {0}). Trinnene nedenfor sendes til Visma NXT via API'et. Prøvekørsel kontrollerer rækkerne uden at sende noget. Det, den seneste skarpe kørsel oprettede, kan slettes med »Slet i NXT«.",
              "To system is Visma NXT (company ID {0}). The steps below are sent to Visma NXT through the API. A trial run checks the rows without sending anything. What the last live run created can be deleted with “Delete in NXT”.");
            L("{0}: finnes bare for Visma Business. Til system er Visma NXT.",
              "{0}: finns bara för Visma Business. Till system är Visma NXT.",
              "{0}: findes kun for Visma Business. Til system er Visma NXT.",
              "{0}: only available for Visma Business. To system is Visma NXT.");
            L("Prøvekjøring – radene kontrolleres, ingenting sendes til Visma NXT",
              "Testkörning – raderna kontrolleras, inget skickas till Visma NXT",
              "Prøvekørsel – rækkerne kontrolleres, intet sendes til Visma NXT",
              "Trial run – the rows are checked, nothing is sent to Visma NXT");
            L("SKARP KJØRING – data sendes til Visma NXT",
              "SKARP KÖRNING – data skickas till Visma NXT",
              "SKARP KØRSEL – data sendes til Visma NXT",
              "LIVE RUN – data is sent to Visma NXT");
            L("Viser de første radene slik de sendes til Visma NXT, med feltnavnene i NXT, etter transformasjonene. Sender ingenting.",
              "Visar de första raderna så som de skickas till Visma NXT, med fältnamnen i NXT, efter transformationerna. Skickar ingenting.",
              "Viser de første rækker, som de sendes til Visma NXT, med feltnavnene i NXT, efter transformationerne. Sender intet.",
              "Shows the first rows as they will be sent to Visma NXT, with the NXT field names, after the transformations. Sends nothing.");
            L("Stoppet av bruker. Rader som alt er sendt til Visma NXT, er lagret der og kan slettes med «Slett i NXT».",
              "Stoppat av användaren. Rader som redan skickats till Visma NXT är sparade där och kan raderas med ”Radera i NXT”.",
              "Stoppet af brugeren. Rækker, der allerede er sendt til Visma NXT, er gemt der og kan slettes med »Slet i NXT«.",
              "Stopped by user. Rows already sent to Visma NXT are saved there and can be deleted with “Delete in NXT”.");
            L("{0} sendes til Visma NXT, firma-ID {1}.\n\nNXT har ingen tilbakerulling, men radene denne kjøringen lager, kan slettes igjen med knappen «Slett i NXT» i stegraden. Har du kjørt prøvekjøring først? Fortsette?",
              "{0} skickas till Visma NXT, företags-ID {1}.\n\nNXT har ingen återställning, men raderna som den här körningen skapar kan raderas igen med knappen ”Radera i NXT” på stegraden. Har du testkört först? Fortsätta?",
              "{0} sendes til Visma NXT, firma-ID {1}.\n\nNXT har ingen tilbagerulning, men rækkerne, som denne kørsel opretter, kan slettes igen med knappen »Slet i NXT« i trinrækken. Har du kørt prøvekørsel først? Fortsæt?",
              "{0} will be sent to Visma NXT, company ID {1}.\n\nNXT has no rollback, but the rows this run creates can be deleted again with the “Delete in NXT” button on the step row. Have you done a trial run first? Continue?");
            L("Forhåndsvisning – {0} → Visma NXT {1}",
              "Förhandsvisning – {0} → Visma NXT {1}",
              "Forhåndsvisning – {0} → Visma NXT {1}",
              "Preview – {0} → Visma NXT {1}");
            L("De første {0} radene fra {2}, slik de sendes til Visma NXT (kolonnene har feltnavnene i NXT). {1} rader har merknader i kolonnen _Feil. Ingenting er sendt.",
              "De första {0} raderna från {2}, så som de skickas till Visma NXT (kolumnerna har fältnamnen i NXT). {1} rader har anmärkningar i kolumnen _Fel. Inget har skickats.",
              "De første {0} rækker fra {2}, som de sendes til Visma NXT (kolonnerne har feltnavnene i NXT). {1} rækker har bemærkninger i kolonnen _Fejl. Intet er sendt.",
              "The first {0} rows from {2}, as they will be sent to Visma NXT (the columns have the NXT field names). {1} rows have notes in the _Error column. Nothing has been sent.");
            L("Validerer mapping mot M3 og Visma NXT …",
              "Validerar mappningen mot M3 och Visma NXT …",
              "Validerer mapping mod M3 og Visma NXT …",
              "Validating the mapping against M3 and Visma NXT …");
            L("PRØVEKJØRING, ingenting sendt til Visma NXT",
              "TESTKÖRNING, inget skickat till Visma NXT",
              "PRØVEKØRSEL, intet sendt til Visma NXT",
              "TRIAL RUN, nothing sent to Visma NXT");
            L("finnes ikke i {0} i Visma NXT",
              "finns inte i {0} i Visma NXT",
              "findes ikke i {0} i Visma NXT",
              "does not exist in {0} in Visma NXT");
            L("kan ikke skrives via API-et ({0} er ikke i {1})",
              "kan inte skrivas via API:et ({0} finns inte i {1})",
              "kan ikke skrives via API'et ({0} er ikke i {1})",
              "cannot be written through the API ({0} is not in {1})");
            L("«{0}» er ikke et tall ({1} er {2})",
              "”{0}” är inte ett tal ({1} är {2})",
              "»{0}« er ikke et tal ({1} er {2})",
              "“{0}” is not a number ({1} is {2})");
            L("{0} må være et heltall, fikk {1}",
              "{0} måste vara ett heltal, fick {1}",
              "{0} skal være et heltal, fik {1}",
              "{0} must be a whole number, got {1}");
            L("uventet svar fra Visma NXT: {0}",
              "oväntat svar från Visma NXT: {0}",
              "uventet svar fra Visma NXT: {0}",
              "unexpected response from Visma NXT: {0}");
            L("Visma NXT lagret ingen rader og ga ingen feilmelding.",
              "Visma NXT sparade inga rader och gav inget felmeddelande.",
              "Visma NXT gemte ingen rækker og gav ingen fejlmeddelelse.",
              "Visma NXT saved no rows and gave no error message.");
            L("Visma NXT lagret ingen rader.",
              "Visma NXT sparade inga rader.",
              "Visma NXT gemte ingen rækker.",
              "Visma NXT saved no rows.");
            L("Raden ble ikke lagret i Visma NXT.",
              "Raden sparades inte i Visma NXT.",
              "Rækken blev ikke gemt i Visma NXT.",
              "The row was not saved in Visma NXT.");
            L("Visma NXT: API-et svarte HTTP {0}: {1}",
              "Visma NXT: API:et svarade HTTP {0}: {1}",
              "Visma NXT: API'et svarede HTTP {0}: {1}",
              "Visma NXT: the API responded HTTP {0}: {1}");
            L("Visma NXT: kunne ikke lese tabellene i datamodellen: {0}",
              "Visma NXT: kunde inte läsa tabellerna i datamodellen: {0}",
              "Visma NXT: kunne ikke læse tabellerne i datamodellen: {0}",
              "Visma NXT: could not read the tables in the data model: {0}");
            L("Tabellen {0} finnes ikke i datamodellen i Visma NXT. Sjekk NxtTabell i mapping-filen.",
              "Tabellen {0} finns inte i datamodellen i Visma NXT. Kontrollera NxtTabell i mappningsfilen.",
              "Tabellen {0} findes ikke i datamodellen i Visma NXT. Tjek NxtTabell i mapping-filen.",
              "The table {0} does not exist in the Visma NXT data model. Check NxtTabell in the mapping file.");
            L("Visma NXT: kunne ikke lese kolonnene i {0}: {1}",
              "Visma NXT: kunde inte läsa kolumnerna i {0}: {1}",
              "Visma NXT: kunne ikke læse kolonnerne i {0}: {1}",
              "Visma NXT: could not read the columns in {0}: {1}");
            L("Visma NXT ga ikke feltlisten for {0}. Feltnavnene utledes fra datamodellen.",
              "Visma NXT gav inte fältlistan för {0}. Fältnamnen härleds från datamodellen.",
              "Visma NXT gav ikke feltlisten for {0}. Feltnavnene udledes af datamodellen.",
              "Visma NXT did not return the field list for {0}. The field names are derived from the data model.");
            L("Visma NXT ga ikke feltlisten for {0} ({1}). Feltnavnene utledes fra datamodellen.",
              "Visma NXT gav inte fältlistan för {0} ({1}). Fältnamnen härleds från datamodellen.",
              "Visma NXT gav ikke feltlisten for {0} ({1}). Feltnavnene udledes af datamodellen.",
              "Visma NXT did not return the field list for {0} ({1}). The field names are derived from the data model.");
            L("{0} (sekvens – NXT tildeler nummeret selv)",
              "{0} (sekvens – NXT tilldelar numret själv)",
              "{0} (sekvens – NXT tildeler selv nummeret)",
              "{0} (sequence – NXT assigns the number itself)");
            L("{0} (skrives allerede til {1})",
              "{0} (skrivs redan till {1})",
              "{0} (skrives allerede til {1})",
              "{0} (already written to {1})");
            L("Visma NXT: kunne ikke lese {0}: {1}",
              "Visma NXT: kunde inte läsa {0}: {1}",
              "Visma NXT: kunne ikke læse {0}: {1}",
              "Visma NXT: could not read {0}: {1}");
            L("«{0}» har ingen NxtTabell i mapping\\{1} og kan ikke kjøres mot Visma NXT ennå.",
              "”{0}” har ingen NxtTabell i mapping\\{1} och kan inte köras mot Visma NXT ännu.",
              "»{0}« har ingen NxtTabell i mapping\\{1} og kan ikke køres mod Visma NXT endnu.",
              "“{0}” has no NxtTabell in mapping\\{1} and cannot be run against Visma NXT yet.");
            L("Starter «{0}» → Visma NXT {1}, firma-ID {2}",
              "Startar ”{0}” → Visma NXT {1}, företags-ID {2}",
              "Starter »{0}« → Visma NXT {1}, firma-ID {2}",
              "Starting “{0}” → Visma NXT {1}, company ID {2}");
            L("prøvekjøring – ingenting sendes",
              "testkörning – inget skickas",
              "prøvekørsel – intet sendes",
              "trial run – nothing is sent");
            L("Ingen av kolonnene i «{0}» kan skrives til {1} i Visma NXT.",
              "Ingen av kolumnerna i ”{0}” kan skrivas till {1} i Visma NXT.",
              "Ingen af kolonnerne i »{0}« kan skrives til {1} i Visma NXT.",
              "None of the columns in “{0}” can be written to {1} in Visma NXT.");
            L("Sendes ikke til Visma NXT: {0}",
              "Skickas inte till Visma NXT: {0}",
              "Sendes ikke til Visma NXT: {0}",
              "Not sent to Visma NXT: {0}");
            L("Nøkkelen {0} sendes ikke til Visma NXT, så rader som finnes fra før blir ikke hoppet over.",
              "Nyckeln {0} skickas inte till Visma NXT, så rader som redan finns hoppas inte över.",
              "Nøglen {0} sendes ikke til Visma NXT, så rækker, der allerede findes, springes ikke over.",
              "The key {0} is not sent to Visma NXT, so rows that already exist are not skipped.");
            L("{0} har allerede {1:N0} rader. Steget kjøres bare mot en tom tabell, for å hindre dobbel import.",
              "{0} har redan {1:N0} rader. Steget körs bara mot en tom tabell, för att förhindra dubbel import.",
              "{0} har allerede {1:N0} rækker. Trinnet køres kun mod en tom tabel for at undgå dobbelt import.",
              "{0} already has {1:N0} rows. The step only runs against an empty table, to prevent a double import.");
            L("{0:N0} rader er allerede lagret i Visma NXT. De kan slettes med «Slett i NXT».",
              "{0:N0} rader är redan sparade i Visma NXT. De kan raderas med ”Radera i NXT”.",
              "{0:N0} rækker er allerede gemt i Visma NXT. De kan slettes med »Slet i NXT«.",
              "{0:N0} rows are already saved in Visma NXT. They can be deleted with “Delete in NXT”.");
            L("får ikke kontakt med Visma NXT: {0}",
              "får ingen kontakt med Visma NXT: {0}",
              "får ikke forbindelse til Visma NXT: {0}",
              "cannot reach Visma NXT: {0}");
            L("Visma NXT avviste rad {0}–{1}: {2}",
              "Visma NXT avvisade rad {0}–{1}: {2}",
              "Visma NXT afviste række {0}–{1}: {2}",
              "Visma NXT rejected rows {0}–{1}: {2}");
            L("{0} → {1}: {2} felt sendes ({3})",
              "{0} → {1}: {2} fält skickas ({3})",
              "{0} → {1}: {2} felter sendes ({3})",
              "{0} → {1}: {2} fields are sent ({3})");
            // Import til Visma NXT: ordre, lager og regnskap (fra 1.64)
            L("«{0}» finnes ikke i Visma NXT ennå (nummerkart_nxt_{1}.csv). Kjør steget som lager dem, først.",
              "”{0}” finns inte i Visma NXT ännu (nummerkart_nxt_{1}.csv). Kör steget som skapar dem först.",
              "»{0}« findes ikke i Visma NXT endnu (nummerkart_nxt_{1}.csv). Kør det trin, der opretter dem, først.",
              "“{0}” does not exist in Visma NXT yet (nummerkart_nxt_{1}.csv). Run the step that creates them first.");
            L("Lignende tabeller i NXT: {0}",
              "Liknande tabeller i NXT: {0}",
              "Lignende tabeller i NXT: {0}",
              "Similar tables in NXT: {0}");
            L("{0} (tildeles av NXT – lagres i nummerkart_nxt_{1}.csv)",
              "{0} (tilldelas av NXT – sparas i nummerkart_nxt_{1}.csv)",
              "{0} (tildeles af NXT – gemmes i nummerkart_nxt_{1}.csv)",
              "{0} (assigned by NXT – saved in nummerkart_nxt_{1}.csv)");
            L("{0} tildeles av Visma NXT. Rader som finnes i nummerkart_nxt_{1}.csv, er sendt før og hoppes over.",
              "{0} tilldelas av Visma NXT. Rader som finns i nummerkart_nxt_{1}.csv har skickats tidigare och hoppas över.",
              "{0} tildeles af Visma NXT. Rækker, der findes i nummerkart_nxt_{1}.csv, er sendt før og springes over.",
              "{0} is assigned by Visma NXT. Rows found in nummerkart_nxt_{1}.csv were sent before and are skipped.");
            L("nummer fra NXT",
              "nummer från NXT",
              "nummer fra NXT",
              "number from NXT");
            // Slett i NXT (fra 1.65)
            L("Slett i NXT",
              "Radera i NXT",
              "Slet i NXT",
              "Delete in NXT");
            L("Sletter i Visma NXT radene som siste skarpe kjøring av dette steget laget. Ingenting annet røres. Med Prøvekjøring vises bare hvor mange rader det gjelder.",
              "Raderar i Visma NXT de rader som den senaste skarpa körningen av detta steg skapade. Inget annat påverkas. Med Testkörning visas bara hur många rader det gäller.",
              "Sletter i Visma NXT de rækker, som den seneste skarpe kørsel af dette trin oprettede. Intet andet berøres. Med Prøvekørsel vises kun, hvor mange rækker det drejer sig om.",
              "Deletes in Visma NXT the rows that the last live run of this step created. Nothing else is touched. With Trial run, it only shows how many rows are affected.");
            L("«{0}» har ingen import til Visma NXT å slette.",
              "”{0}” har ingen import till Visma NXT att radera.",
              "»{0}« har ingen import til Visma NXT at slette.",
              "“{0}” has no import to Visma NXT to delete.");
            L("Slette {0:N0} rader i Visma NXT (firma-ID {1}, tabell {2}) som «{3}» laget {4:g}?\n\nDette kan ikke angres.",
              "Radera {0:N0} rader i Visma NXT (företags-ID {1}, tabell {2}) som ”{3}” skapade {4:g}?\n\nDetta kan inte ångras.",
              "Slette {0:N0} rækker i Visma NXT (firma-ID {1}, tabel {2}), som »{3}« oprettede {4:g}?\n\nDette kan ikke fortrydes.",
              "Delete {0:N0} rows in Visma NXT (company ID {1}, table {2}) that “{3}” created {4:g}?\n\nThis cannot be undone.");
            L("Sletter {0} i Visma NXT",
              "Raderar {0} i Visma NXT",
              "Sletter {0} i Visma NXT",
              "Deleting {0} in Visma NXT");
            L("{0:N0} rader er husket til «Slett i NXT» ({1}).",
              "{0:N0} rader har sparats för ”Radera i NXT” ({1}).",
              "{0:N0} rækker er gemt til »Slet i NXT« ({1}).",
              "{0:N0} rows are remembered for “Delete in NXT” ({1}).");
            L("Kunne ikke lagre listen over importerte rader: {0}",
              "Kunde inte spara listan över importerade rader: {0}",
              "Kunne ikke gemme listen over importerede rækker: {0}",
              "Could not save the list of imported rows: {0}");
            L("Siste import av «{0}» gikk til firma-ID {1}, men Til system er firma-ID {2}. Ingenting er slettet.",
              "Senaste importen av ”{0}” gick till företags-ID {1}, men Till system är företags-ID {2}. Inget har raderats.",
              "Seneste import af »{0}« gik til firma-ID {1}, men Til system er firma-ID {2}. Intet er slettet.",
              "The last import of “{0}” went to company ID {1}, but To system is company ID {2}. Nothing has been deleted.");
            L("Sletter siste import av «{0}» i Visma NXT {1}, firma-ID {2}: {3:N0} rader fra {4:g}",
              "Raderar senaste importen av ”{0}” i Visma NXT {1}, företags-ID {2}: {3:N0} rader från {4:g}",
              "Sletter seneste import af »{0}« i Visma NXT {1}, firma-ID {2}: {3:N0} rækker fra {4:g}",
              "Deleting the last import of “{0}” in Visma NXT {1}, company ID {2}: {3:N0} rows from {4:g}");
            L("prøvekjøring – ingenting slettes",
              "testkörning – inget raderas",
              "prøvekørsel – intet slettes",
              "trial run – nothing is deleted");
            L("«{0}»: {1:N0} rader ville blitt slettet i Visma NXT.",
              "”{0}”: {1:N0} rader skulle ha raderats i Visma NXT.",
              "»{0}«: {1:N0} rækker ville være blevet slettet i Visma NXT.",
              "“{0}”: {1:N0} rows would have been deleted in Visma NXT.");
            L("Visma NXT: {0}",
              "Visma NXT: {0}",
              "Visma NXT: {0}",
              "Visma NXT: {0}");
            L("«{0}»: {1:N0} rader slettet i Visma NXT, {2:N0} står igjen.",
              "”{0}”: {1:N0} rader raderade i Visma NXT, {2:N0} återstår.",
              "»{0}«: {1:N0} rækker slettet i Visma NXT, {2:N0} står tilbage.",
              "“{0}”: {1:N0} rows deleted in Visma NXT, {2:N0} remain.");
            // Fra 1.66
            L("Visma NXT: {0} er {1}. Verdiene gjøres om, og radene sendes på nytt.",
              "Visma NXT: {0} är {1}. Värdena konverteras och raderna skickas igen.",
              "Visma NXT: {0} er {1}. Værdierne konverteres, og rækkerne sendes igen.",
              "Visma NXT: {0} is {1}. The values are converted and the rows are sent again.");
            // Fra 1.69: kundenummeret fra M3 beholdes
            L("nummerkart_{0}.csv gir {1:N0} M3-numre et annet nummer fra en tidligere kjøring. Skal M3-numrene beholdes, må filen slettes (og databasen gjenopprettes fra backup) før ny kjøring.",
              "nummerkart_{0}.csv ger {1:N0} M3-nummer ett annat nummer från en tidigare körning. Om M3-numren ska behållas måste filen tas bort (och databasen återställas från säkerhetskopia) före ny körning.",
              "nummerkart_{0}.csv giver {1:N0} M3-numre et andet nummer fra en tidligere kørsel. Skal M3-numrene beholdes, skal filen slettes (og databasen gendannes fra backup) før ny kørsel.",
              "nummerkart_{0}.csv gives {1:N0} M3 numbers a different number from an earlier run. To keep the M3 numbers, delete the file (and restore the database from backup) before the next run.");
            // Fra 1.70: land og valuta fra Visma Business
            L("Hent land og valuta fra VB", "Hämta land och valuta från VB", "Hent lande og valuta fra VB", "Get countries and currencies from VB");
            L("Henter land og valuta fra Visma Business", "Hämtar land och valuta från Visma Business", "Henter lande og valuta fra Visma Business", "Getting countries and currencies from Visma Business");
            L("Leser tabellene Land (Ctry) og Valuta (Cur) i Visma Business-databasen og oppdaterer kodemapping\\land.csv og valuta.csv: M3-koden (ISO, f.eks. NO og NOK) får nummeret i Visma Business.\nDatabasen endres ikke. De gamle filene lagres som .bak.",
              "Läser tabellerna Land (Ctry) och Valuta (Cur) i Visma Business-databasen och uppdaterar kodmappning\\land.csv och valuta.csv: M3-koden (ISO, t.ex. NO och NOK) får numret i Visma Business.\nDatabasen ändras inte. De gamla filerna sparas som .bak.",
              "Læser tabellerne Land (Ctry) og Valuta (Cur) i Visma Business-databasen og opdaterer kodemapping\\land.csv og valuta.csv: M3-koden (ISO, f.eks. NO og NOK) får nummeret i Visma Business.\nDatabasen ændres ikke. De gamle filer gemmes som .bak.",
              "Reads the Country (Ctry) and Currency (Cur) tables in the Visma Business database and updates code mapping\\land.csv and valuta.csv: the M3 code (ISO, e.g. NO and NOK) gets the number in Visma Business.\nThe database is not changed. The old files are saved as .bak.");
            L("{0}: fant ingen kolonne med ISO-koder i dbo.{1}. Kolonnene er: {2}. Filen er ikke endret.",
              "{0}: hittade ingen kolumn med ISO-koder i dbo.{1}. Kolumnerna är: {2}. Filen har inte ändrats.",
              "{0}: fandt ingen kolonne med ISO-koder i dbo.{1}. Kolonnerne er: {2}. Filen er ikke ændret.",
              "{0}: found no column with ISO codes in dbo.{1}. The columns are: {2}. The file has not been changed.");
            L("{0}: dbo.{1} har ingen rader med ISO-kode. Filen er ikke endret.",
              "{0}: dbo.{1} har inga rader med ISO-kod. Filen har inte ändrats.",
              "{0}: dbo.{1} har ingen rækker med ISO-kode. Filen er ikke ændret.",
              "{0}: dbo.{1} has no rows with an ISO code. The file has not been changed.");
            L("{0}: {1:N0} koder fra dbo.{2} (ISO-kode i kolonnen {3}). {4:N0} nye, {5:N0} endret, {6:N0} uendret. Den gamle filen er lagret som {0}.bak.",
              "{0}: {1:N0} koder från dbo.{2} (ISO-kod i kolumnen {3}). {4:N0} nya, {5:N0} ändrade, {6:N0} oförändrade. Den gamla filen har sparats som {0}.bak.",
              "{0}: {1:N0} koder fra dbo.{2} (ISO-kode i kolonnen {3}). {4:N0} nye, {5:N0} ændret, {6:N0} uændret. Den gamle fil er gemt som {0}.bak.",
              "{0}: {1:N0} codes from dbo.{2} (ISO code in the column {3}). {4:N0} new, {5:N0} changed, {6:N0} unchanged. The old file has been saved as {0}.bak.");
            L("Endret: {0}", "Ändrad: {0}", "Ændret: {0}", "Changed: {0}");
            L("… og {0:N0} til", "… och {0:N0} till", "… og {0:N0} mere", "… and {0:N0} more");
            L("Finnes ikke i Visma Business, beholdt: {0}", "Finns inte i Visma Business, behållen: {0}", "Findes ikke i Visma Business, beholdt: {0}", "Not in Visma Business, kept: {0}");
            L("Samme ISO-kode på flere rader i dbo.{0}, laveste nummer er brukt: {1}", "Samma ISO-kod på flera rader i dbo.{0}, lägsta numret används: {1}", "Samme ISO-kode på flere rækker i dbo.{0}, laveste nummer er brugt: {1}", "The same ISO code on several rows in dbo.{0}, the lowest number is used: {1}");
            // Fra 1.71: informasjonsrad over overskriftene i importfilen
            L("{0}: overskriftene står i rad {1}. Radene over er informasjon og importeres ikke.",
              "{0}: rubrikerna står på rad {1}. Raderna ovanför är information och importeras inte.",
              "{0}: overskrifterne står i række {1}. Rækkerne ovenover er information og importeres ikke.",
              "{0}: the headings are in row {1}. The rows above are information and are not imported.");

            // ---------------------------------------------------------------- prosjekter (fra 1.73)
            L("Konverteringsfabrikken {0} – velg prosjekt",
              "Konverteringsfabrikken {0} – välj projekt",
              "Konverteringsfabrikken {0} – vælg projekt",
              "Konverteringsfabrikken {0} – choose project");
            L("Prosjekter",
              "Projekt",
              "Projekter",
              "Projects");
            L("Velg prosjekt",
              "Välj projekt",
              "Vælg projekt",
              "Choose project");
            L("Nytt prosjekt",
              "Nytt projekt",
              "Nyt projekt",
              "New project");
            L("Slett prosjekt",
              "Ta bort projekt",
              "Slet projekt",
              "Delete project");
            L("Åpne",
              "Öppna",
              "Åbn",
              "Open");
            L("Opprett",
              "Skapa",
              "Opret",
              "Create");
            L("Slett",
              "Ta bort",
              "Slet",
              "Delete");
            L("Avslutt",
              "Avsluta",
              "Afslut",
              "Exit");
            L("Kopier fra eksisterende",
              "Kopiera från befintligt",
              "Kopiér fra eksisterende",
              "Copy from existing");
            L("Bytt prosjekt",
              "Byt projekt",
              "Skift projekt",
              "Switch project");
            L("Prosjekt: {0}",
              "Projekt: {0}",
              "Projekt: {0}",
              "Project: {0}");
            L("Prosjekt: {0} ({1})",
              "Projekt: {0} ({1})",
              "Projekt: {0} ({1})",
              "Project: {0} ({1})");
            L("Det finnes ingen prosjekter ennå. Skriv inn et navn under Nytt prosjekt og trykk Opprett.",
              "Det finns inga projekt ännu. Skriv ett namn under Nytt projekt och tryck på Skapa.",
              "Der findes ingen projekter endnu. Skriv et navn under Nyt projekt, og tryk på Opret.",
              "There are no projects yet. Enter a name under New project and press Create.");
            L("Første gang: innstillingene, mappingen, kodemappingen, nummerkartene og loggen du har i programmappen i dag, flyttes inn i det første prosjektet du lager.",
              "Första gången: inställningarna, mappningen, kodmappningen, nummerkartorna och loggen du har i programmappen i dag flyttas in i det första projektet du skapar.",
              "Første gang: indstillingerne, mappingen, kodemappingen, nummerkortene og loggen, du har i programmappen i dag, flyttes ind i det første projekt, du opretter.",
              "First time: the settings, mapping, code mapping, number maps and log you have in the program folder today are moved into the first project you create.");
            L("Kryss av for å kopiere innstillinger, mapping og kodemapping fra et prosjekt som finnes. Uten kryss lages prosjektet fra malen i programmappen. Finnes prosjektet MAL, er det valgt på forhånd.",
              "Kryssa i för att kopiera inställningar, mappning och kodmappning från ett befintligt projekt. Utan kryss skapas projektet från mallen i programmappen. Finns projektet MAL är det förvalt.",
              "Sæt kryds for at kopiere indstillinger, mapping og kodemapping fra et eksisterende projekt. Uden kryds oprettes projektet ud fra skabelonen i programmappen. Findes projektet MAL, er det valgt på forhånd.",
              "Tick to copy settings, mapping and code mapping from an existing project. Without a tick, the project is created from the template in the program folder. If the project MAL exists, it is selected in advance.");
            L("Kunne ikke fjerne {0}: {1}",
              "Kunde inte ta bort {0}: {1}",
              "Kunne ikke fjerne {0}: {1}",
              "Could not remove {0}: {1}");
            L("Lager prosjektmappen med undermappen Kundefiler og åpner prosjektet.",
              "Skapar projektmappen med undermappen Kundefiler och öppnar projektet.",
              "Opretter projektmappen med undermappen Kundefiler og åbner projektet.",
              "Creates the project folder with the subfolder Kundefiler and opens the project.");
            L("Lukker programmet uten å åpne et prosjekt.",
              "Stänger programmet utan att öppna ett projekt.",
              "Lukker programmet uden at åbne et projekt.",
              "Closes the program without opening a project.");
            L("Navnet på det nye prosjektet, f.eks. kundenavnet. Navnet blir navnet på prosjektmappen.",
              "Namnet på det nya projektet, t.ex. kundnamnet. Namnet blir namnet på projektmappen.",
              "Navnet på det nye projekt, f.eks. kundenavnet. Navnet bliver navnet på projektmappen.",
              "The name of the new project, e.g. the customer name. The name becomes the name of the project folder.");
            L("Oppsettet fra programmappen (innstillinger, mapping, kodemapping, nummerkart og logg) er flyttet inn i prosjektet «{0}».",
              "Inställningarna från programmappen (inställningar, mappning, kodmappning, nummerkartor och logg) har flyttats in i projektet ”{0}”.",
              "Opsætningen fra programmappen (indstillinger, mapping, kodemapping, nummerkort og log) er flyttet ind i projektet »{0}«.",
              "The setup from the program folder (settings, mapping, code mapping, number maps and log) has been moved into the project “{0}”.");
            L("Prosjektene ligger i {0}. Hvert prosjekt har sin egen mappe med innstillinger, mapping, kodemapping, logg og undermappen {1}, der filvelgeren starter ved import fra fil.",
              "Projekten ligger i {0}. Varje projekt har sin egen mapp med inställningar, mappning, kodmappning, logg och undermappen {1}, där filväljaren startar vid import från fil.",
              "Projekterne ligger i {0}. Hvert projekt har sin egen mappe med indstillinger, mapping, kodemapping, log og undermappen {1}, hvor filvælgeren starter ved import fra fil.",
              "The projects are in {0}. Each project has its own folder with settings, mapping, code mapping, log and the subfolder {1}, where the file picker starts when importing from file.");
            L("Prosjektene som finnes. Hvert prosjekt har egne innstillinger, mapping, kodemapping, nummerkart, logg og kundefiler.",
              "Befintliga projekt. Varje projekt har egna inställningar, mappning, kodmappning, nummerkartor, logg och kundfiler.",
              "De eksisterende projekter. Hvert projekt har egne indstillinger, mapping, kodemapping, nummerkort, log og kundefiler.",
              "The existing projects. Each project has its own settings, mapping, code mapping, number maps, log and customer files.");
            L("Prosjektet kunne ikke lages: {0}",
              "Projektet kunde inte skapas: {0}",
              "Projektet kunne ikke oprettes: {0}",
              "The project could not be created: {0}");
            L("Prosjektet kunne ikke slettes helt: {0}",
              "Projektet kunde inte tas bort helt: {0}",
              "Projektet kunne ikke slettes helt: {0}",
              "The project could not be completely deleted: {0}");
            L("Prosjektet som innstillinger, mapping og kodemapping kopieres fra. Nummerkart, logg og kundefiler kopieres ikke.",
              "Projektet som inställningar, mappning och kodmappning kopieras från. Nummerkartor, logg och kundfiler kopieras inte.",
              "Projektet, som indstillinger, mapping og kodemapping kopieres fra. Nummerkort, log og kundefiler kopieres ikke.",
              "The project that settings, mapping and code mapping are copied from. Number maps, log and customer files are not copied.");
            L("Prosjektet som skal slettes.",
              "Projektet som ska tas bort.",
              "Projektet, der skal slettes.",
              "The project to delete.");
            L("Prosjektet «{0}» er laget fra malen i programmappen.",
              "Projektet ”{0}” har skapats från mallen i programmappen.",
              "Projektet »{0}« er oprettet ud fra skabelonen i programmappen.",
              "The project “{0}” has been created from the template in the program folder.");
            L("Prosjektet «{0}» er laget som kopi av «{1}» (innstillinger, mapping og kodemapping; ikke nummerkart, logg eller kundefiler).",
              "Projektet ”{0}” har skapats som kopia av ”{1}” (inställningar, mappning och kodmappning; inte nummerkartor, logg eller kundfiler).",
              "Projektet »{0}« er oprettet som kopi af »{1}« (indstillinger, mapping og kodemapping; ikke nummerkort, log eller kundefiler).",
              "The project “{0}” has been created as a copy of “{1}” (settings, mapping and code mapping; not number maps, log or customer files).");
            L("Prosjektet «{0}» er slettet.",
              "Projektet ”{0}” har tagits bort.",
              "Projektet »{0}« er slettet.",
              "The project “{0}” has been deleted.");
            L("Prosjektet «{0}» finnes allerede.",
              "Projektet ”{0}” finns redan.",
              "Projektet »{0}« findes allerede.",
              "The project “{0}” already exists.");
            L("Prosjektet «{0}» finnes ikke.",
              "Projektet ”{0}” finns inte.",
              "Projektet »{0}« findes ikke.",
              "The project “{0}” does not exist.");
            L("Prosjektnavnet kan ha høyst {0} tegn.",
              "Projektnamnet får ha högst {0} tecken.",
              "Projektnavnet må højst have {0} tegn.",
              "The project name can have at most {0} characters.");
            L("Prosjektnavnet kan ikke begynne eller slutte med punktum.",
              "Projektnamnet får inte börja eller sluta med punkt.",
              "Projektnavnet må ikke begynde eller slutte med punktum.",
              "The project name cannot start or end with a full stop.");
            L("Prosjektnavnet kan ikke inneholde disse tegnene: {0}",
              "Projektnamnet får inte innehålla dessa tecken: {0}",
              "Projektnavnet må ikke indeholde disse tegn: {0}",
              "The project name cannot contain these characters: {0}");
            L("Skriv inn et navn på prosjektet.",
              "Skriv ett namn på projektet.",
              "Skriv et navn på projektet.",
              "Enter a name for the project.");
            L("Slette prosjektet «{0}»?\n\nHele mappen {1} slettes, med {2} filer: innstillinger, mapping, kodemapping, nummerkart, logg og alle kundefiler.\n\nDette kan ikke angres.",
              "Ta bort projektet ”{0}”?\n\nHela mappen {1} tas bort, med {2} filer: inställningar, mappning, kodmappning, nummerkartor, logg och alla kundfiler.\n\nDetta kan inte ångras.",
              "Slette projektet »{0}«?\n\nHele mappen {1} slettes, med {2} filer: indstillinger, mapping, kodemapping, nummerkort, log og alle kundefiler.\n\nDette kan ikke fortrydes.",
              "Delete the project “{0}”?\n\nThe whole folder {1} is deleted, with {2} files: settings, mapping, code mapping, number maps, log and all customer files.\n\nThis cannot be undone.");
            L("Sletter hele prosjektmappen etter en advarsel: innstillinger, mapping, kodemapping, nummerkart, logg og kundefiler.",
              "Tar bort hela projektmappen efter en varning: inställningar, mappning, kodmappning, nummerkartor, logg och kundfiler.",
              "Sletter hele projektmappen efter en advarsel: indstillinger, mapping, kodemapping, nummerkort, log og kundefiler.",
              "Deletes the whole project folder after a warning: settings, mapping, code mapping, number maps, log and customer files.");
            L("Velg prosjektet det skal kopieres fra.",
              "Välj projektet som ska kopieras från.",
              "Vælg projektet, der skal kopieres fra.",
              "Choose the project to copy from.");
            L("Velg prosjektet som skal slettes.",
              "Välj projektet som ska tas bort.",
              "Vælg projektet, der skal slettes.",
              "Choose the project to delete.");
            L("«{0}» er et reservert navn i Windows og kan ikke brukes.",
              "”{0}” är ett reserverat namn i Windows och kan inte användas.",
              "»{0}« er et reserveret navn i Windows og kan ikke bruges.",
              "“{0}” is a reserved name in Windows and cannot be used.");
            L("Åpner det valgte prosjektet.",
              "Öppnar det valda projektet.",
              "Åbner det valgte projekt.",
              "Opens the selected project.");
            L("Lukker dette prosjektet og viser prosjektvalget, der du kan åpne, lage eller slette prosjekter.",
              "Stänger det här projektet och visar projektvalet, där du kan öppna, skapa eller ta bort projekt.",
              "Lukker dette projekt og viser projektvalget, hvor du kan åbne, oprette eller slette projekter.",
              "Closes this project and shows the project selection, where you can open, create or delete projects.");
            L("Vent til kjøringen er ferdig, eller trykk Stopp, før du bytter prosjekt.",
              "Vänta tills körningen är klar, eller tryck på Stopp, innan du byter projekt.",
              "Vent, til kørslen er færdig, eller tryk på Stop, før du skifter projekt.",
              "Wait until the run has finished, or press Stop, before you switch project.");

            // ---------------------------------------------------------------- backup per prosjekt (fra 1.75)
            L("Backupen lagres i prosjektets backup-mappe: {0}",
              "Säkerhetskopian sparas i projektets backupmapp: {0}",
              "Backuppen gemmes i projektets backupmappe: {0}",
              "The backup is saved in the project's backup folder: {0}");
            L("SQL-instansen {0} er på en annen maskin, så SQL Server kan ikke skrive til prosjektets backup-mappe. Backupen lagres i BackupMappe på SQL-serveren i stedet.",
              "SQL-instansen {0} finns på en annan dator, så SQL Server kan inte skriva till projektets backupmapp. Säkerhetskopian sparas i BackupMappe på SQL-servern i stället.",
              "SQL-instansen {0} er på en anden maskine, så SQL Server kan ikke skrive til projektets backupmappe. Backuppen gemmes i BackupMappe på SQL-serveren i stedet.",
              "The SQL instance {0} is on another computer, so SQL Server cannot write to the project's backup folder. The backup is saved in BackupMappe on the SQL server instead.");
            L("Fant ikke kontoen SQL Server-tjenesten kjører som: {0}",
              "Hittade inte kontot som SQL Server-tjänsten körs som: {0}",
              "Fandt ikke kontoen, som SQL Server-tjenesten kører som: {0}",
              "Could not find the account the SQL Server service runs as: {0}");
            L("Kunne ikke gi SQL Server-tjenesten ({0}) skrivetilgang til {1}: {2}",
              "Kunde inte ge SQL Server-tjänsten ({0}) skrivrätt till {1}: {2}",
              "Kunne ikke give SQL Server-tjenesten ({0}) skriveadgang til {1}: {2}",
              "Could not give the SQL Server service ({0}) write access to {1}: {2}");
            L("Backupen kunne ikke skrives til prosjektets backup-mappe {0}. SQL Server-tjenesten må ha skrivetilgang til mappen (se advarselen over hvis tilgangen ikke kunne gis automatisk). SQL Server sa: {1}",
              "Säkerhetskopian kunde inte skrivas till projektets backupmapp {0}. SQL Server-tjänsten måste ha skrivrätt till mappen (se varningen ovan om rätten inte kunde ges automatiskt). SQL Server sa: {1}",
              "Backuppen kunne ikke skrives til projektets backupmappe {0}. SQL Server-tjenesten skal have skriveadgang til mappen (se advarslen ovenfor, hvis adgangen ikke kunne gives automatisk). SQL Server sagde: {1}",
              "The backup could not be written to the project's backup folder {0}. The SQL Server service needs write access to the folder (see the warning above if access could not be granted automatically). SQL Server said: {1}");

            // ---------------------------------------------------------------- kundelogo (fra 1.82)
            L("Kundelogo her", "Kundlogotyp här", "Kundelogo her", "Customer logo here");
            L("Kundelogo", "Kundlogotyp", "Kundelogo", "Customer logo");
            L("Kundens logo. Klikk for å hente logoen fra kundens nettsted eller fra en bildefil. Logoen gjelder bare dette prosjektet.",
              "Kundens logotyp. Klicka för att hämta logotypen från kundens webbplats eller från en bildfil. Logotypen gäller bara detta projekt.",
              "Kundens logo. Klik for at hente logoet fra kundens websted eller fra en billedfil. Logoet gælder kun dette projekt.",
              "The customer's logo. Click to fetch the logo from the customer's website or from an image file. The logo applies to this project only.");
            L("Skriv adressen til kundens nettsted (for eksempel www.flisekompaniet.no) eller til selve logobildet, og trykk Hent logo. Logoen lagres i prosjektet og vises bare her.",
              "Skriv adressen till kundens webbplats (till exempel www.flisekompaniet.no) eller till själva logotypbilden och klicka på Hämta logotyp. Logotypen sparas i projektet och visas bara här.",
              "Skriv adressen på kundens websted (for eksempel www.flisekompaniet.no) eller på selve logobilledet, og klik på Hent logo. Logoet gemmes i projektet og vises kun her.",
              "Enter the address of the customer's website (for example www.flisekompaniet.no) or of the logo image itself, and click Fetch logo. The logo is saved in the project and shown only here.");
            L("Adresse (URL):", "Adress (URL):", "Adresse (URL):", "Address (URL):");
            L("Nettadressen til kundens nettsted eller til logobildet (PNG, JPG eller GIF).",
              "Webbadressen till kundens webbplats eller till logotypbilden (PNG, JPG eller GIF).",
              "Webadressen på kundens websted eller på logobilledet (PNG, JPG eller GIF).",
              "The web address of the customer's website or of the logo image (PNG, JPG or GIF).");
            L("Hent logo", "Hämta logotyp", "Hent logo", "Fetch logo");
            L("Henter logoen fra adressen og viser den under, før du lagrer.",
              "Hämtar logotypen från adressen och visar den nedan innan du sparar.",
              "Henter logoet fra adressen og viser det nedenfor, før du gemmer.",
              "Fetches the logo from the address and shows it below before you save.");
            L("Velg bildefil …", "Välj bildfil …", "Vælg billedfil …", "Choose image file …");
            L("Bruk en bildefil (PNG, JPG, GIF eller BMP) fra denne maskinen som logo.",
              "Använd en bildfil (PNG, JPG, GIF eller BMP) från den här datorn som logotyp.",
              "Brug en billedfil (PNG, JPG, GIF eller BMP) fra denne maskine som logo.",
              "Use an image file (PNG, JPG, GIF or BMP) from this computer as the logo.");
            L("Fjern logo", "Ta bort logotyp", "Fjern logo", "Remove logo");
            L("Fjerne logoen fra dette prosjektet?", "Ta bort logotypen från detta projekt?", "Fjerne logoet fra dette projekt?", "Remove the logo from this project?");
            L("Sletter logoen i prosjektet. Rammen «Kundelogo her» vises igjen.",
              "Tar bort logotypen i projektet. Ramen «Kundlogotyp här» visas igen.",
              "Sletter logoet i projektet. Rammen «Kundelogo her» vises igen.",
              "Deletes the logo in the project. The \"Customer logo here\" frame is shown again.");
            L("Lagrer logoen i prosjektet og viser den øverst i vinduet.",
              "Sparar logotypen i projektet och visar den högst upp i fönstret.",
              "Gemmer logoet i projektet og viser det øverst i vinduet.",
              "Saves the logo in the project and shows it at the top of the window.");
            L("Lukker uten å endre logoen.", "Stänger utan att ändra logotypen.", "Lukker uden at ændre logoet.", "Closes without changing the logo.");
            L("Henter …", "Hämtar …", "Henter …", "Fetching …");
            L("Logoen er hentet ({0} × {1} piksler). Trykk Lagre.", "Logotypen är hämtad ({0} × {1} pixlar). Klicka på Spara.", "Logoet er hentet ({0} × {1} pixels). Klik på Gem.", "The logo has been fetched ({0} × {1} pixels). Click Save.");
            L("Logoen er lest ({0} × {1} piksler). Trykk Lagre.", "Logotypen är läst ({0} × {1} pixlar). Klicka på Spara.", "Logoet er læst ({0} × {1} pixels). Klik på Gem.", "The logo has been read ({0} × {1} pixels). Click Save.");
            L("Bilder", "Bilder", "Billeder", "Images");
            L("Filen kan ikke leses som bilde.", "Filen kan inte läsas som en bild.", "Filen kan ikke læses som et billede.", "The file cannot be read as an image.");
            L("«{0}» er ikke en gyldig nettadresse.", "«{0}» är inte en giltig webbadress.", "«{0}» er ikke en gyldig webadresse.", "\"{0}\" is not a valid web address.");
            L("Kunne ikke hente {0}: {1}", "Kunde inte hämta {0}: {1}", "Kunne ikke hente {0}: {1}", "Could not fetch {0}: {1}");
            L("Filen er større enn 10 MB.", "Filen är större än 10 MB.", "Filen er større end 10 MB.", "The file is larger than 10 MB.");
            L("Logoen er en SVG-fil, som programmet ikke kan vise. Lagre den som PNG og bruk «Velg bildefil …».",
              "Logotypen är en SVG-fil, som programmet inte kan visa. Spara den som PNG och använd «Välj bildfil …».",
              "Logoet er en SVG-fil, som programmet ikke kan vise. Gem det som PNG, og brug «Vælg billedfil …».",
              "The logo is an SVG file, which the program cannot display. Save it as PNG and use \"Choose image file …\".");
            L("Logoen på {0} er en SVG-fil, som programmet ikke kan vise. Lagre den som PNG og bruk «Velg bildefil …», eller oppgi adressen til et PNG- eller JPG-bilde.",
              "Logotypen på {0} är en SVG-fil, som programmet inte kan visa. Spara den som PNG och använd «Välj bildfil …», eller ange adressen till en PNG- eller JPG-bild.",
              "Logoet på {0} er en SVG-fil, som programmet ikke kan vise. Gem det som PNG, og brug «Vælg billedfil …», eller angiv adressen på et PNG- eller JPG-billede.",
              "The logo on {0} is an SVG file, which the program cannot display. Save it as PNG and use \"Choose image file …\", or enter the address of a PNG or JPG image.");
            L("Fant ingen logo på {0}. Oppgi adressen til selve bildet (PNG, JPG eller GIF), eller bruk «Velg bildefil …».",
              "Hittade ingen logotyp på {0}. Ange adressen till själva bilden (PNG, JPG eller GIF), eller använd «Välj bildfil …».",
              "Fandt intet logo på {0}. Angiv adressen på selve billedet (PNG, JPG eller GIF), eller brug «Vælg billedfil …».",
              "No logo found on {0}. Enter the address of the image itself (PNG, JPG or GIF), or use \"Choose image file …\".");
            L("Kundelogoen er fjernet.", "Kundlogotypen är borttagen.", "Kundelogoet er fjernet.", "The customer logo has been removed.");
            L("Kundelogoen er lagret: {0}", "Kundlogotypen är sparad: {0}", "Kundelogoet er gemt: {0}", "The customer logo has been saved: {0}");
            L("Logoen kunne ikke lagres: {0}", "Logotypen kunde inte sparas: {0}", "Logoet kunne ikke gemmes: {0}", "The logo could not be saved: {0}");
            // 1.85: Fra system-biblioteket og malprosjektet
            L("bare fil", "bara fil", "kun fil", "file only");
            L("SQL eller fil", "SQL eller fil", "SQL eller fil", "SQL or file");
            L("Skriv inn et navn på Fra system.", "Skriv ett namn på Från system.", "Skriv et navn på Fra system.", "Enter a name for the source system.");
            L("Navnet kan ha høyst {0} tegn.", "Namnet får ha högst {0} tecken.", "Navnet må højst have {0} tegn.", "The name can have at most {0} characters.");
            L("Navnet «{0}» kan ikke brukes som mappenavn. Unngå tegnene \\ / : * ? \" < > | og punktum først eller sist.",
              "Namnet ”{0}” kan inte användas som mappnamn. Undvik tecknen \\ / : * ? \" < > | och punkt först eller sist.",
              "Navnet »{0}« kan ikke bruges som mappenavn. Undgå tegnene \\ / : * ? \" < > | og punktum først eller sidst.",
              "The name “{0}” cannot be used as a folder name. Avoid the characters \\ / : * ? \" < > | and a full stop at the start or end.");
            L("Navnet «{0}» er reservert. Velg et annet navn.", "Namnet ”{0}” är reserverat. Välj ett annat namn.", "Navnet »{0}« er reserveret. Vælg et andet navn.", "The name “{0}” is reserved. Choose another name.");
            L("Fra system «{0}» finnes allerede.", "Från system ”{0}” finns redan.", "Fra system »{0}« findes allerede.", "Source system “{0}” already exists.");
            L("Fra system «{0}» er lagt inn i prosjektet ({1} mappede linjer).", "Från system ”{0}” har lagts in i projektet ({1} mappade rader).", "Fra system »{0}« er lagt ind i projektet ({1} mappede linjer).", "Source system “{0}” has been added to the project ({1} mapped lines).");
            L("{0} er innebygd og lagres ikke herfra. Endringer i M3-mappingen gjøres i malen i programmappen.",
              "{0} är inbyggt och sparas inte härifrån. Ändringar i M3-mappningen görs i mallen i programmappen.",
              "{0} er indbygget og gemmes ikke herfra. Ændringer i M3-mappingen foretages i skabelonen i programmappen.",
              "{0} is built in and is not saved from here. Changes to the M3 mapping are made in the template in the program folder.");
            L("Fra system «{0}» er lagret i {1}: {2} steg og {3} mappede linjer, avstemmingen og kodemappingen.",
              "Från system ”{0}” har sparats i {1}: {2} steg och {3} mappade rader, avstämningen och kodmappningen.",
              "Fra system »{0}« er gemt i {1}: {2} trin og {3} mappede linjer, afstemningen og kodemappingen.",
              "Source system “{0}” has been saved in {1}: {2} steps and {3} mapped lines, the reconciliation and the code mapping.");
            L("Lagre som Fra system", "Spara som Från system", "Gem som Fra system", "Save as source system");
            L("Lagrer kildedelen av mappingen i dette prosjektet (kolonnene fra kildesystemet, spørringene, avstemmingen og kodemappingen) i Fra system i programmappen, så neste prosjekt fra MAL kan velge det. Gjelder bare egne Fra system, ikke M3.",
              "Sparar källdelen av mappningen i detta projekt (kolumnerna från källsystemet, frågorna, avstämningen och kodmappningen) i Från system i programmappen, så att nästa projekt från MAL kan välja det. Gäller bara egna Från system, inte M3.",
              "Gemmer kildedelen af mappingen i dette projekt (kolonnerne fra kildesystemet, forespørgslerne, afstemningen og kodemappingen) i Fra system i programmappen, så næste projekt fra MAL kan vælge det. Gælder kun egne Fra system, ikke M3.",
              "Saves the source part of the mapping in this project (the columns from the source system, the queries, the reconciliation and the code mapping) as a source system in the program folder, so the next project from MAL can select it. Only for your own source systems, not M3.");
            L("Dette er et malprosjekt uten Fra system. Mappingen har bare Visma Business-siden (alle feltene), og stegene kan ikke kjøres her.\nLag et nytt prosjekt med «Kopier fra eksisterende» og dette prosjektet, og velg Fra system der: M3, M3 (fil), et lagret system eller et nytt.",
              "Detta är ett mallprojekt utan Från system. Mappningen har bara Visma Business-sidan (alla fält), och stegen kan inte köras här.\nSkapa ett nytt projekt med ”Kopiera från befintligt” och detta projekt, och välj Från system där: M3, M3 (fil), ett sparat system eller ett nytt.",
              "Dette er et skabelonprojekt uden Fra system. Mappingen har kun Visma Business-siden (alle felter), og trinnene kan ikke køres her.\nOpret et nyt projekt med »Kopiér fra eksisterende« og dette projekt, og vælg Fra system der: M3, M3 (fil), et gemt system eller et nyt.",
              "This is a template project without a source system. The mapping only has the Visma Business side (all fields), and the steps cannot be run here.\nCreate a new project with “Copy from existing” and this project, and choose the source system there: M3, M3 (file), a saved system or a new one.");
            L("Alle steg hentes fra filer (CSV eller Excel) fra {0}. Kolonnene i filen må hete som i M3-kolonnen i Se/Endre mapping.\nVelg filen for hvert steg med «Velg fil» på Import-fanen. Filvelgeren starter i Kundefiler i prosjektet.",
              "Alla steg hämtas från filer (CSV eller Excel) från {0}. Kolumnerna i filen måste heta som i M3-kolumnen i Visa/Ändra mappning.\nVälj filen för varje steg med ”Välj fil” på fliken Import. Filväljaren startar i Kundfiler i projektet.",
              "Alle trin hentes fra filer (CSV eller Excel) fra {0}. Kolonnerne i filen skal hedde som i M3-kolonnen i Se/Ret mapping.\nVælg filen for hvert trin med »Vælg fil« på fanen Import. Filvælgeren starter i Kundefiler i projektet.",
              "All steps are read from files (CSV or Excel) from {0}. The columns in the file must be named as in the M3 column in View/Edit mapping.\nChoose the file for each step with “Choose file” on the Import tab. The file dialog starts in Kundefiler in the project.");
            L("Database", "Databas", "Database", "Database");
            L("Skjema", "Schema", "Skema", "Schema");
            L("Lagre som Fra system gjelder bare egne Fra system. Dette prosjektet har {0}.", "Spara som Från system gäller bara egna Från system. Detta projekt har {0}.", "Gem som Fra system gælder kun egne Fra system. Dette projekt har {0}.", "Save as source system only applies to your own source systems. This project has {0}.");
            L("Lagre kildedelen av mappingen i dette prosjektet som Fra system «{0}»?\n\nFilene i {1} overskrives: mappingen fra kildesystemet per steg, avstemmingen og kodemappingen. Neste prosjekt fra MAL som velger «{0}», får denne mappingen.",
              "Spara källdelen av mappningen i detta projekt som Från system ”{0}”?\n\nFilerna i {1} skrivs över: mappningen från källsystemet per steg, avstämningen och kodmappningen. Nästa projekt från MAL som väljer ”{0}” får denna mappning.",
              "Gem kildedelen af mappingen i dette projekt som Fra system »{0}«?\n\nFilerne i {1} overskrives: mappingen fra kildesystemet pr. trin, afstemningen og kodemappingen. Næste projekt fra MAL, der vælger »{0}«, får denne mapping.",
              "Save the source part of the mapping in this project as source system “{0}”?\n\nThe files in {1} will be overwritten: the mapping from the source system per step, the reconciliation and the code mapping. The next project from MAL that selects “{0}” will get this mapping.");
            L("Fra system kunne ikke lagres: {0}", "Från system kunde inte sparas: {0}", "Fra system kunne ikke gemmes: {0}", "The source system could not be saved: {0}");
            L("Ingen (mal)", "Inget (mall)", "Intet (skabelon)", "None (template)");
            L("Dette er et malprosjekt uten Fra system, så stegene kan ikke kjøres her. Lag et nytt prosjekt med «Kopier fra eksisterende» og dette prosjektet, og velg Fra system.",
              "Detta är ett mallprojekt utan Från system, så stegen kan inte köras här. Skapa ett nytt projekt med ”Kopiera från befintligt” och detta projekt, och välj Från system.",
              "Dette er et skabelonprojekt uden Fra system, så trinnene kan ikke køres her. Opret et nyt projekt med »Kopiér fra eksisterende« og dette projekt, og vælg Fra system.",
              "This is a template project without a source system, so the steps cannot be run here. Create a new project with “Copy from existing” and this project, and choose the source system.");
            L("Malprosjektet har ikke noe Fra system. Ingen tilkobling å teste.", "Mallprojektet har inget Från system. Ingen anslutning att testa.", "Skabelonprojektet har intet Fra system. Ingen forbindelse at teste.", "The template project has no source system. No connection to test.");
            L("{0}: alle steg hentes fra filer. Ingen SQL-tilkobling å teste.", "{0}: alla steg hämtas från filer. Ingen SQL-anslutning att testa.", "{0}: alle trin hentes fra filer. Ingen SQL-forbindelse at teste.", "{0}: all steps are read from files. No SQL connection to test.");
            L("{0}: database {1}", "{0}: databas {1}", "{0}: database {1}", "{0}: database {1}");
            L("IKKE KONTROLLERT: kontrollen har ingen KildeSql i avstemming.json for {0}", "INTE KONTROLLERAD: kontrollen har ingen KildeSql i avstemming.json för {0}", "IKKE KONTROLLERET: kontrollen har ingen KildeSql i avstemming.json for {0}", "NOT CHECKED: the check has no KildeSql in avstemming.json for {0}");
            L("Systemet det konverteres fra. Kildedelen av mappingen (kolonnene, spørringene, avstemmingen og kodemappingen) for systemet legges inn i det nye prosjektet. Velg «Nytt Fra system …» for et system som ikke finnes ennå: da fyller du inn kildene selv i Se/Endre mapping.",
              "Systemet som konverteras från. Källdelen av mappningen (kolumnerna, frågorna, avstämningen och kodmappningen) för systemet läggs in i det nya projektet. Välj ”Nytt Från system …” för ett system som inte finns ännu: då fyller du i källorna själv i Visa/Ändra mappning.",
              "Systemet der konverteres fra. Kildedelen af mappingen (kolonnerne, forespørgslerne, afstemningen og kodemappingen) for systemet lægges ind i det nye projekt. Vælg »Nyt Fra system …« for et system, der ikke findes endnu: så udfylder du selv kilderne i Se/Ret mapping.",
              "The system being converted from. The source part of the mapping (the columns, the queries, the reconciliation and the code mapping) for the system is added to the new project. Choose “New source system …” for a system that does not exist yet: you then fill in the sources yourself in View/Edit mapping.");
            L("Nytt Fra system …", "Nytt Från system …", "Nyt Fra system …", "New source system …");
            L("Nytt Fra system «{0}» er laget i {1}.", "Nytt Från system ”{0}” har skapats i {1}.", "Nyt Fra system »{0}« er oprettet i {1}.", "New source system “{0}” has been created in {1}.");
            L("Nytt Fra system", "Nytt Från system", "Nyt Fra system", "New source system");
            L("SQL eller fil per steg", "SQL eller fil per steg", "SQL eller fil pr. trin", "SQL or file per step");
            L("Bare fil (CSV eller Excel)", "Bara fil (CSV eller Excel)", "Kun fil (CSV eller Excel)", "File only (CSV or Excel)");
            L("Navn", "Namn", "Navn", "Name");
            L("Type", "Typ", "Type", "Type");
            L("Systemet lagres i programmappen under FraSystemer, så det kan velges i neste prosjekt. Prosjektet får mappingen fra malen uten kilder: fyll inn kolonnene fra systemet i Se/Endre mapping, og trykk «Lagre som Fra system» når mappingen er klar.",
              "Systemet sparas i programmappen under FraSystemer, så att det kan väljas i nästa projekt. Projektet får mappningen från mallen utan källor: fyll i kolumnerna från systemet i Visa/Ändra mappning och tryck på ”Spara som Från system” när mappningen är klar.",
              "Systemet gemmes i programmappen under FraSystemer, så det kan vælges i næste projekt. Projektet får mappingen fra skabelonen uden kilder: udfyld kolonnerne fra systemet i Se/Ret mapping, og tryk på »Gem som Fra system«, når mappingen er klar.",
              "The system is saved in the program folder under FraSystemer, so it can be selected in the next project. The project gets the mapping from the template without sources: fill in the columns from the system in View/Edit mapping, and press “Save as source system” when the mapping is ready.");
            L("Lag Fra system", "Skapa Från system", "Opret Fra system", "Create source system");
            L("Navnet på kildesystemet, f.eks. Visma Global eller SAP. Navnet blir navnet på mappen i FraSystemer.",
              "Namnet på källsystemet, t.ex. Visma Global eller SAP. Namnet blir namnet på mappen i FraSystemer.",
              "Navnet på kildesystemet, f.eks. Visma Global eller SAP. Navnet bliver navnet på mappen i FraSystemer.",
              "The name of the source system, e.g. Visma Global or SAP. The name becomes the name of the folder in FraSystemer.");
            L("SQL eller fil per steg: som M3, med egen SQL-tilkobling og spørringer, eller fil per steg. Bare fil: alle steg hentes fra filer i Kundefiler, uten SQL.",
              "SQL eller fil per steg: som M3, med egen SQL-anslutning och frågor, eller fil per steg. Bara fil: alla steg hämtas från filer i Kundfiler, utan SQL.",
              "SQL eller fil pr. trin: som M3, med egen SQL-forbindelse og forespørgsler, eller fil pr. trin. Kun fil: alle trin hentes fra filer i Kundefiler, uden SQL.",
              "SQL or file per step: like M3, with its own SQL connection and queries, or a file per step. File only: all steps are read from files in Kundefiler, without SQL.");
            L("Lager Fra system og deretter prosjektet.", "Skapar Från system och sedan projektet.", "Opretter Fra system og derefter projektet.", "Creates the source system and then the project.");
            L("Lukker uten å lage noe.", "Stänger utan att skapa något.", "Lukker uden at oprette noget.", "Closes without creating anything.");
            // 1.83: alle felt i måltabellen i mappingen
            L("Linjer uten M3-felt (grå) er felt i Visma Business som ikke er mappet. De importeres ikke.",
              "Rader utan M3-fält (grå) är fält i Visma Business som inte är mappade. De importeras inte.",
              "Linjer uden M3-felt (grå) er felter i Visma Business, der ikke er mappet. De importeres ikke.",
              "Lines without an M3 field (grey) are Visma Business fields that are not mapped. They are not imported.");
            // 1.94: kolonnen Fast verdi i Se/Endre mapping
            L("Fast verdi", "Fast värde", "Fast værdi", "Fixed value");
            L("M3-kolonnen: kolonnenavnet i M3 eller importfilen, eller #max / #tall for fortløpende nummer. Tøm en linje (eller merk den og trykk Delete) for å fjerne mappingen.\nFast verdi: skrives til feltet på alle rader i stedet for verdien fra M3-kolonnen, som den er, uten transformasjon. Tom = M3-kolonnen brukes.\nTransformasjon: behandling av verdien, kjedet med |, f.eks. trim|lookup:land. Tom = verdien kopieres som den er. Kontroller med Valider mapping etter lagring.",
              "M3-kolumnen: kolumnnamnet i M3 eller importfilen, eller #max / #tal för löpande nummer. Töm en rad (eller markera den och tryck Delete) för att ta bort mappningen.\nFast värde: skrivs till fältet på alla rader i stället för värdet från M3-kolumnen, som det är, utan transformation. Tomt = M3-kolumnen används.\nTransformation: behandling av värdet, kedjad med |, t.ex. trim|lookup:land. Tom = värdet kopieras som det är. Kontrollera med Validera mappning efter att du sparat.",
              "M3-kolonnen: kolonnenavnet i M3 eller importfilen, eller #max / #tal for fortløbende nummer. Tøm en linje (eller markér den, og tryk Delete) for at fjerne mappingen.\nFast værdi: skrives til feltet på alle rækker i stedet for værdien fra M3-kolonnen, som den er, uden transformation. Tom = M3-kolonnen bruges.\nTransformation: behandling af værdien, kædet med |, f.eks. trim|lookup:land. Tom = værdien kopieres, som den er. Kontrollér med Valider mapping, når du har gemt.",
              "M3 column: the column name in M3 or the import file, or #max / #number for sequential numbers. Clear a line (or select it and press Delete) to remove the mapping.\nFixed value: written to the field on every row instead of the value from the M3 column, as is, without transformation. Empty = the M3 column is used.\nTransformation: processing of the value, chained with |, e.g. trim|lookup:land. Empty = the value is copied as is. Check with Validate mapping after saving.");
            L("Linjer uten M3-felt og fast verdi (grå) er felt i Visma Business som ikke er mappet. De importeres ikke.",
              "Rader utan M3-fält och fast värde (grå) är fält i Visma Business som inte är mappade. De importeras inte.",
              "Linjer uden M3-felt og fast værdi (grå) er felter i Visma Business, der ikke er mappet. De importeres ikke.",
              "Lines without an M3 field or fixed value (grey) are Visma Business fields that are not mapped. They are not imported.");
            L("Kolonnen i M3 eller importfilen, flere med # mellom (bare til tekstfelt), eller #max / #tall for fortløpende nummer. Brukes ikke når Fast verdi er fylt ut.",
              "Kolumnen i M3 eller importfilen, flera med # emellan (bara till textfält), eller #max / #tal för löpnummer. Används inte när Fast värde är ifyllt.",
              "Kolonnen i M3 eller importfilen, flere med # imellem (kun til tekstfelter), eller #max / #tal for fortløbende nummer. Bruges ikke, når Fast værdi er udfyldt.",
              "The column in M3 or the import file, several with # between them (text fields only), or #max / #number for a running number. Not used when Fixed value is filled in.");
            L("Fast verdi som skrives til feltet i Visma Business på alle rader, i stedet for verdien fra M3-kolonnen. Verdien brukes som den er, uten transformasjon. Tom = M3-kolonnen brukes.",
              "Fast värde som skrivs till fältet i Visma Business på alla rader, i stället för värdet från M3-kolumnen. Värdet används som det är, utan transformation. Tomt = M3-kolumnen används.",
              "Fast værdi, der skrives til feltet i Visma Business på alle rækker i stedet for værdien fra M3-kolonnen. Værdien bruges, som den er, uden transformation. Tom = M3-kolonnen bruges.",
              "Fixed value written to the Visma Business field on every row, instead of the value from the M3 column. The value is used as is, without transformation. Empty = the M3 column is used.");
            L("Linje {0}: «{1}» mangler felt i M3-kolonnen (kolonnenavn eller #max) eller fast verdi.",
              "Rad {0}: ”{1}” saknar fält i M3-kolumnen (kolumnnamn eller #max) eller fast värde.",
              "Linje {0}: »{1}« mangler felt i M3-kolonnen (kolonnenavn eller #max) eller fast værdi.",
              "Line {0}: “{1}” has no field in the M3 column (column name or #max) or fixed value.");
            // 1.95: flere importfelt til ett tekstfelt med #
            L("Flere felt til ett tekstfelt: skriv feltene med # mellom, f.eks. OKCUA1#OKCUA2. Verdiene slås sammen med mellomrom, og tomme felt hoppes over.",
              "Flera fält till ett textfält: skriv fälten med # emellan, t.ex. OKCUA1#OKCUA2. Värdena slås ihop med mellanslag, och tomma fält hoppas över.",
              "Flere felter til ét tekstfelt: skriv felterne med # imellem, f.eks. OKCUA1#OKCUA2. Værdierne sættes sammen med mellemrum, og tomme felter springes over.",
              "Several fields into one text field: write the fields with # between them, e.g. OKCUA1#OKCUA2. The values are joined with a space, and empty fields are skipped.");
            L("Linje {0}: «{1}» har et tomt felt. Skriv feltene med # mellom, f.eks. OKCUA1#OKCUA2.",
              "Rad {0}: ”{1}” har ett tomt fält. Skriv fälten med # emellan, t.ex. OKCUA1#OKCUA2.",
              "Linje {0}: »{1}« har et tomt felt. Skriv felterne med # imellem, f.eks. OKCUA1#OKCUA2.",
              "Line {0}: “{1}” has an empty field. Write the fields with # between them, e.g. OKCUA1#OKCUA2.");
            L("Flere felt med # kan bare mappes til tekstfelt i Visma Business: {0}",
              "Flera fält med # kan bara mappas till textfält i Visma Business: {0}",
              "Flere felter med # kan kun mappes til tekstfelter i Visma Business: {0}",
              "Several fields with # can only be mapped to text fields in Visma Business: {0}");
            L("flere felt med # er bare lov til tekstfelt: {0}",
              "flera fält med # är bara tillåtet till textfält: {0}",
              "flere felter med # er kun tilladt til tekstfelter: {0}",
              "several fields with # are only allowed for text fields: {0}");
            // 1.96: flere importfiler koblet på en nøkkel
            L("Nøkkelen i hovedfilen {0} mangler. Velg filene på nytt og fyll inn nøkkelen.",
              "Nyckeln i huvudfilen {0} saknas. Välj filerna på nytt och fyll i nyckeln.",
              "Nøglen i hovedfilen {0} mangler. Vælg filerne igen, og udfyld nøglen.",
              "The key in the main file {0} is missing. Select the files again and fill in the key.");
            L("Nøkkelen i tilleggsfilen {0} mangler. Velg filene på nytt og fyll inn nøkkelen.",
              "Nyckeln i tilläggsfilen {0} saknas. Välj filerna på nytt och fyll i nyckeln.",
              "Nøglen i tillægsfilen {0} mangler. Vælg filerne igen, og udfyld nøglen.",
              "The key in the additional file {0} is missing. Select the files again and fill in the key.");
            L("Kolonnen {0} finnes ikke i {1}. Sjekk nøkkelen og filteret for filen.",
              "Kolumnen {0} finns inte i {1}. Kontrollera nyckeln och filtret för filen.",
              "Kolonnen {0} findes ikke i {1}. Kontrollér nøglen og filteret for filen.",
              "The column {0} does not exist in {1}. Check the key and the filter for the file.");
            L("Filteret «{0}» for {1} er ugyldig. Skriv KOLONNE=verdi, flere skilt med ;, f.eks. MUAUTY=1.",
              "Filtret ”{0}” för {1} är ogiltigt. Skriv KOLUMN=värde, flera åtskilda med ;, t.ex. MUAUTY=1.",
              "Filteret »{0}« for {1} er ugyldigt. Skriv KOLONNE=værdi, flere adskilt med ;, f.eks. MUAUTY=1.",
              "The filter “{0}” for {1} is invalid. Write COLUMN=value, several separated by ;, e.g. MUAUTY=1.");
            L("{0}: {1} rader lest, {2} passet filteret, {3} ulike nøkler i {4}. Første treff per nøkkel brukes.",
              "{0}: {1} rader lästa, {2} passade filtret, {3} olika nycklar i {4}. Första träffen per nyckel används.",
              "{0}: {1} rækker læst, {2} passede filteret, {3} forskellige nøgler i {4}. Første match pr. nøgle bruges.",
              "{0}: {1} rows read, {2} matched the filter, {3} different keys in {4}. The first match per key is used.");
            L("{0} rader i {1} hadde ikke treff i {2}. Feltene fra {2} er tomme for dem.",
              "{0} rader i {1} hade ingen träff i {2}. Fälten från {2} är tomma för dem.",
              "{0} rækker i {1} havde ingen match i {2}. Felterne fra {2} er tomme for dem.",
              "{0} rows in {1} had no match in {2}. The fields from {2} are empty for them.");
            L("Kolonnen {0} finnes ikke i filene.", "Kolumnen {0} finns inte i filerna.", "Kolonnen {0} findes ikke i filerne.", "The column {0} does not exist in the files.");
            L("Kobler {0} på nøkkelen {1}", "Kopplar {0} på nyckeln {1}", "Kobler {0} på nøglen {1}", "Joining {0} on the key {1}");
            L("Disse kolonnene finnes i flere filer, og verdien fra den første filen brukes: {0}",
              "Dessa kolumner finns i flera filer, och värdet från den första filen används: {0}",
              "Disse kolonner findes i flere filer, og værdien fra den første fil bruges: {0}",
              "These columns exist in several files, and the value from the first file is used: {0}");
            L("Linje {0}: «{1}» har felt i mer enn én Importfil-kolonne. Bruk bare én fil per linje.",
              "Rad {0}: ”{1}” har fält i mer än en Importfil-kolumn. Använd bara en fil per rad.",
              "Linje {0}: »{1}« har felter i mere end én Importfil-kolonne. Brug kun én fil pr. linje.",
              "Line {0}: “{1}” has fields in more than one Import file column. Use only one file per line.");
            L("Disse kolonnene finnes ikke i importfil {0} ({1}): {2}",
              "Dessa kolumner finns inte i importfil {0} ({1}): {2}",
              "Disse kolonner findes ikke i importfil {0} ({1}): {2}",
              "These columns do not exist in import file {0} ({1}): {2}");
            L("Importfil {0} ({1})", "Importfil {0} ({1})", "Importfil {0} ({1})", "Import file {0} ({1})");
            L("Kolonnen i denne importfilen. Fyll ut bare én Importfil-kolonne per linje. Filene kobles på nøkkelen som er valgt med Velg fil.",
              "Kolumnen i denna importfil. Fyll bara i en Importfil-kolumn per rad. Filerna kopplas på nyckeln som valts med Välj fil.",
              "Kolonnen i denne importfil. Udfyld kun én Importfil-kolonne pr. linje. Filerne kobles på nøglen, der er valgt med Vælg fil.",
              "The column in this import file. Fill in only one Import file column per line. The files are joined on the key chosen with Choose file.");
            L("Velg nøkkelen i hovedfilen {0}.", "Välj nyckeln i huvudfilen {0}.", "Vælg nøglen i hovedfilen {0}.", "Choose the key in the main file {0}.");
            L("Velg nøkkelen i {0}.", "Välj nyckeln i {0}.", "Vælg nøglen i {0}.", "Choose the key in {0}.");
            L("Flere filer – {0}", "Flera filer – {0}", "Flere filer – {0}", "Several files – {0}");
            L("Hovedfil", "Huvudfil", "Hovedfil", "Main file");
            L("hovedfil", "huvudfil", "hovedfil", "main file");
            L("Hver rad i hovedfilen blir én rad i Visma Business. Tilleggsfilene kobles på med nøkkelen: første rad med samme nøkkel (som passer filteret) brukes, og uten treff blir feltene fra filen tomme. Filteret skrives KOLONNE=verdi, flere skilt med ;, f.eks. MUAUTY=1.",
              "Varje rad i huvudfilen blir en rad i Visma Business. Tilläggsfilerna kopplas på med nyckeln: första raden med samma nyckel (som passar filtret) används, och utan träff blir fälten från filen tomma. Filtret skrivs KOLUMN=värde, flera åtskilda med ;, t.ex. MUAUTY=1.",
              "Hver række i hovedfilen bliver én række i Visma Business. Tillægsfilerne kobles på med nøglen: første række med samme nøgle (som passer filteret) bruges, og uden match bliver felterne fra filen tomme. Filteret skrives KOLONNE=værdi, flere adskilt med ;, f.eks. MUAUTY=1.",
              "Each row in the main file becomes one row in Visma Business. The additional files are joined on the key: the first row with the same key (that matches the filter) is used, and without a match the fields from the file are empty. The filter is written COLUMN=value, several separated by ;, e.g. MUAUTY=1.");
            L("Filen som styrer radene. Hver rad i den gir én rad til Visma Business. De andre filene er tilleggsfiler.",
              "Filen som styr raderna. Varje rad i den ger en rad till Visma Business. De andra filerna är tilläggsfiler.",
              "Filen, der styrer rækkerne. Hver række i den giver én række til Visma Business. De andre filer er tillægsfiler.",
              "The file that drives the rows. Each row in it gives one row to Visma Business. The other files are additional files.");
            L("Nøkkelkolonnen i denne filen, f.eks. MMITNO i MITMAS og MUITNO i MITAUN. Verdiene sammenlignes uten mellomrom foran og bak og uten hensyn til store og små bokstaver.",
              "Nyckelkolumnen i denna fil, t.ex. MMITNO i MITMAS och MUITNO i MITAUN. Värdena jämförs utan mellanslag före och efter och utan hänsyn till stora och små bokstäver.",
              "Nøglekolonnen i denne fil, f.eks. MMITNO i MITMAS og MUITNO i MITAUN. Værdierne sammenlignes uden mellemrum foran og bagved og uden hensyn til store og små bogstaver.",
              "The key column in this file, e.g. MMITNO in MITMAS and MUITNO in MITAUN. The values are compared without leading and trailing spaces and ignoring case.");
            L("Valgfritt filter for tilleggsfilen: KOLONNE=verdi, flere skilt med ; (alle må passe), f.eks. MUAUTY=1. Bare rader som passer, brukes.",
              "Valfritt filter för tilläggsfilen: KOLUMN=värde, flera åtskilda med ; (alla måste passa), t.ex. MUAUTY=1. Bara rader som passar används.",
              "Valgfrit filter for tillægsfilen: KOLONNE=værdi, flere adskilt med ; (alle skal passe), f.eks. MUAUTY=1. Kun rækker, der passer, bruges.",
              "Optional filter for the additional file: COLUMN=value, several separated by ; (all must match), e.g. MUAUTY=1. Only matching rows are used.");
            L("Bruk filene", "Använd filerna", "Brug filerne", "Use the files");
            L("Lagrer filene, nøklene og filtrene for steget i konfig\\innstillinger.json.",
              "Sparar filerna, nycklarna och filtren för steget i konfig\\innstillinger.json.",
              "Gemmer filerne, nøglerne og filtrene for trinnet i konfig\\innstillinger.json.",
              "Saves the files, keys and filters for the step in konfig\\innstillinger.json.");
            L("Lukker uten å endre filvalget.", "Stänger utan att ändra filvalet.", "Lukker uden at ændre filvalget.", "Closes without changing the file selection.");
            L("Fil", "Fil", "Fil", "File");
            L("Filter (tilleggsfiler)", "Filter (tilläggsfiler)", "Filter (tillægsfiler)", "Filter (additional files)");
            L("kan ikke leses", "kan inte läsas", "kan ikke læses", "cannot be read");
            L("Filvalget er ikke lagret:", "Filvalet är inte sparat:", "Filvalget er ikke gemt:", "The file selection has not been saved:");
            L("«{0}» henter fra hovedfilen {1} med nøkkelen {2}, og fra {3} (lagret i konfig\\innstillinger.json)",
              "”{0}” hämtar från huvudfilen {1} med nyckeln {2}, och från {3} (sparat i konfig\\innstillinger.json)",
              "»{0}« henter fra hovedfilen {1} med nøglen {2} og fra {3} (gemt i konfig\\innstillinger.json)",
              "“{0}” reads from the main file {1} with the key {2}, and from {3} (saved in konfig\\innstillinger.json)");
            L("Velg én eller flere filer for «{0}» (overskrifter som M3-kolonnene)",
              "Välj en eller flera filer för ”{0}” (rubriker som M3-kolumnerna)",
              "Vælg én eller flere filer til »{0}« (overskrifter som M3-kolonnerne)",
              "Select one or more files for “{0}” (headers as the M3 columns)");
            L("+ {0} til", "+ {0} till", "+ {0} til", "+ {0} more");
            L("Nøkkel: {0}", "Nyckel: {0}", "Nøgle: {0}", "Key: {0}");
            L("+ {0}, nøkkel {1}", "+ {0}, nyckel {1}", "+ {0}, nøgle {1}", "+ {0}, key {1}");
            L("filter {0}", "filter {0}", "filter {0}", "filter {0}");
            L("Velg flere filer for å koble dem på en nøkkel, f.eks. MITMAS og MITAUN på artikkelnummeret.",
              "Välj flera filer för att koppla dem på en nyckel, t.ex. MITMAS och MITAUN på artikelnumret.",
              "Vælg flere filer for at koble dem på en nøgle, f.eks. MITMAS og MITAUN på varenummeret.",
              "Select several files to join them on a key, e.g. MITMAS and MITAUN on the item number.");
            L("Kunne ikke lese feltypene i Visma Business, så flere felt med # er ikke kontrollert: {0}",
              "Kunde inte läsa fälttyperna i Visma Business, så flera fält med # är inte kontrollerade: {0}",
              "Kunne ikke læse felttyperne i Visma Business, så flere felter med # er ikke kontrolleret: {0}",
              "Could not read the field types in Visma Business, so several fields with # have not been checked: {0}");
        }
    }
}
