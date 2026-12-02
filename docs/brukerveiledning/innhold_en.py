"""The user guide in English. Translated from innhold_no.py: when the Norwegian text changes, change this file to match."""
from veiledning_felles import *

# Texts on the cover, at the top and at the bottom of each page
RAMME = {
    'omslag': 'U S E R   G U I D E',
    'undertittel': 'Migrating a company from M3 to Visma Business',
    'versjon': 'VERSION', 'dato': 'DATE', 'av': 'PREPARED BY',
    'topp': 'User guide',
    'bunn': 'Konverteringsfabrikken – user guide v%s',
    'side': 'Page %d',
    'tittel': 'Konverteringsfabrikken – user guide',
    'emne': 'Migration from M3 to Visma Business',
}


def innhold():
    s = []
    s += [P('Contents', 'h1'), Linje(), Spacer(1, 4 * mm)]
    kap = ['About Konverteringsfabrikken', 'Before you start', 'Installing and starting', 'The window', 'Settings',
           'Workflow step by step', 'Trial run and live run', 'Reconciliation', 'After the import in Visma Business',
           'Log and error files', 'Customising the mapping', 'Archiving a tested version on GitHub', 'Troubleshooting', 'Checklist before go-live',
           'Advice and best practice', 'Creating a service app for Visma NXT']
    s += [P('<font name="Poppins-Medium" color="#5112AD">%d</font>&nbsp;&nbsp;&nbsp;%s' % (i + 1, k), 'lead') for i, k in enumerate(kap)]
    s += [Spacer(1, 6 * mm), boks('Important', 'Always back up the Visma Business database before a live run, and run the whole process in a test company before production. The program writes directly to the database.', ORANSJE, RODLYS)]

    s += [PageBreak()] + H1('1  About Konverteringsfabrikken')
    s += [P('Konverteringsfabrikken moves one company from M3 to an empty Visma Business database. The program reads directly from the M3 database on SQL Server and writes directly to the Visma Business tables. Each part of the migration has its own button, so you can run, check and repeat one part at a time.', 'lead')]
    s += [H2('What is moved')]
    s += tabell(['Button', 'From M3', 'To Visma Business', 'Note'], [
        ['Import chart of accounts', 'FCHACC', 'Ac (General ledger account)', 'Account type and income statement flag are derived from the account number'],
        ['Import customers', 'OCUSMA', 'Actor (customer no.)', 'All customers, regardless of status'],
        ['Import suppliers', 'CIDMAS, CIDVEN, CIDADR', 'Actor (supplier no.)', 'Address type 1'],
        ['Import warehouses', 'MITWHL', 'Stc (Warehouse)', 'Warehouse codes get warehouse numbers 1, 2, 3 …'],
        ['Import products', 'MITMAS', 'Prod', 'Without prices'],
        ['Import stock balances', 'MITBAL', 'StcBal', 'Physical stock per warehouse'],
        ['Import sales orders (header)', 'OOHEAD', 'Ord (TrTp 1 Sales)', 'Open orders'],
        ['Import sales order lines', 'OOLINE', 'OrdLn', 'Remaining quantity in “Antall”'],
        ['Import purchase orders (header)', 'MPHEAD', 'Ord (TrTp 6 Purchase)', 'Open purchases, own number series'],
        ['Import purchase order lines', 'MPLINE', 'OrdLn', 'Remaining quantity in “Antall”'],
        ['Import general ledger transactions', 'FGLEDG', 'AcTr', 'Full history from the selected year'],
        ['Import customer ledger', 'FSLEDG', 'CustTr', 'With remaining amount and status'],
        ['Import supplier ledger', 'FPLEDG', 'SupTr', 'With remaining amount and status'],
    ], [30, 20, 22, 30])
    s += [H2('How the program works')]
    s += [P('It is useful to know the four building blocks before you start. This makes it easier to understand what happens, and where to make corrections when something does not match.')]
    s += tabell(['Building block', 'What it is', 'Where it is'], [
        ['Step', 'One part of the migration, for example customers. Each step has its own button and runs on its own, so you can check and repeat one part at a time.', 'mapping\\*.json, one file per step'],
        ['Mapping', 'Which field in Visma Business gets its value from which field in M3, and how the value is processed on the way (transformation).', 'In the step file, and in the View/edit mapping window'],
        ['Code mapping', 'Translation of codes that differ between the two systems, for example country code NO in M3 to country number 578 in Visma Business.', 'kodemapping\\*.csv'],
        ['Number map', 'Translation of M3 keys with letters into whole numbers in Visma Business, for example customer K1001 to 900001. Created during a live run and used by later steps.', 'kodemapping\\nummerkart_*.csv'],
    ], [18, 56, 26])
    s += [P('Each step reads the rows from M3 (or from a file), processes each value according to the mapping, and writes all the rows to Visma Business in one operation. If something goes wrong along the way, the whole step is rolled back, so the database is never left half-finished.')]
    s += [boks('Advice', 'Read chapter 6 (the workflow) before the first run, and follow the order given there. Most problems in a migration happen because steps are run in the wrong order, or because the code mapping has not been filled in.')]
    s += [H2('What is not moved')]
    s += [liste(['Prices and cost prices. Sales prices are in the Visma Business table PrDcMat, and the cost price is in StcBal.',
                 'Discounts and text lines on orders.',
                 'Exact matching in the ledgers. Lines with the same customer or supplier and invoice number count as one item.',
                 'Users, permissions, forms, documents and integrations.'])]
    s += [P('What is not moved must be set up manually in Visma Business or moved in another way. Agree with the customer in advance who will do it, and when.')]

    s += H1('2  Before you start')
    s += [P('This must be in place before the first run:')]
    s += [avkrysning([
        '<b>Server:</b> Windows with .NET Framework 4.8 (standard on Windows Server 2016 and later).',
        '<b>Database access:</b> Read access to the M3 database, and write access to the Visma Business company database. Taking a backup requires the backup permission.',
        '<b>Empty company database:</b> The company has been created in Visma Business, and the database has no transactions.',
        '<b>Basic setup in Visma Business:</b> Currencies, countries, units, tax codes, payment terms and accounting periods are set up.',
        '<b>Kontonr-serie (AcInt):</b> The ranges for customers and suppliers are set, and the number series in the settings are within them.',
        '<b>Code mapping:</b> The files in the <i>kodemapping</i> folder are filled in, so M3 codes are translated to the numbers in Visma Business.',
        '<b>Backup:</b> There is a backup of the empty Visma Business database.',
        '<b>Decisions:</b> You have agreed with the customer which division to use, and from which year to take the general ledger.',
    ])]
    s += [H2('Questions to agree with the customer')]
    s += [P('Settle these questions before you start. The answers decide the settings and which steps to include, and they are easier to get in place early than in the middle of a migration.')]
    s += tabell(['Question', 'Why it matters'], [
        ['Which company (CONO) and which division (DIVI) are to be moved?', 'Only data for the selected company and division is read. The wrong choice gives wrong data or no data.'],
        ['How many years of general ledger history are needed?', 'More years mean a longer run time and a larger database. The auditor often has a requirement for how much must be available.'],
        ['What is the cut-over date, and when does entry stop in M3?', 'Anything entered in M3 after the last extract is not included. Agree on a date when M3 is frozen.'],
        ['Are open orders and purchases to be moved?', 'If they are not, turn the steps off with Active/Inactive.'],
        ['Which codes are used in M3 (countries, currencies, units, payment terms, tax codes)?', 'All codes in use must be in the code mapping. Otherwise the rows fail.'],
        ['Who approves the result on the customer\'s side?', 'The reconciliation and the check in Visma Business should be done together with someone who knows the figures.'],
    ], [42, 58])
    s += [boks('Time needed', 'Master data and orders usually take minutes. The general ledger can take a long time if there are many years and millions of postings. Do a trial run of the general ledger in the test company, and use the time it takes to plan the production run.')]

    s += [PageBreak()] + H1('3  Installing and starting')
    s += [liste(['Unzip the zip file to a folder on the migration server, for example <font name="Mono" size="9">C:\\Exsitec\\Konverteringsfabrikken</font>.',
                 'Start <b>Konverteringsfabrikken.exe</b>.',
                 'If the program does not start, build it yourself: double-click <b>build.bat</b>. It uses the compiler that comes with Windows, and needs neither Visual Studio nor internet access.'], True)]
    s += [H2('The first time you start')]
    s += [liste([
        'First you see the <b>project selection</b> (see below). Enter a name under <b>New project</b>, for example the customer name, and click <b>Create</b>.',
        'The program opens on the <b>Connection and selection</b> tab, because the connection has not been filled in yet.',
        'Fill in the fields (chapter 5). Hold the mouse over a field to see an explanation.',
        'Click <b>Test connection</b> in the From system frame and in the To system frame. The activity window should show OK for both M3 and Visma Business (or Visma NXT).',
        'Click <b>Save settings</b> in both frames. Next time, the program opens directly on the Import tab.',
        'Double-click <font name="Mono" size="9">lag_snarvei.bat</font> if you want a shortcut on the desktop.',
    ], True)]
    s += [H2('The folders')]
    s += tabell(['Folder or file', 'Contents'], [
        ['Prosjekter\\<name>\\', 'One folder per project, with konfig, mapping, kodemapping, logg and Kundefiler as below. Everything the program saves goes into the open project.'],
        ['Prosjekter\\<name>\\Kundefiler\\', 'Put the customer\'s import files (CSV and Excel) here. The file picker always starts in this folder when importing from file.'],
        ['Prosjekter\\<name>\\Backup\\', 'Backups of the Visma Business database for the project (when SQL Server runs on this computer)'],
        ['mapping\\, kodemapping\\ and konfig\\innstillinger.eksempel.json in the program folder', 'The template new projects are created from'],
        ['konfig\\innstillinger.json', 'From system and To system, SQL instances, databases, SQL logins and encrypted passwords, Visma NXT connection, company, division, from year, batch size, timeout and number series'],
        ['mapping\\', 'One file per step (button), and avstemming.json with the checks'],
        ['kodemapping\\', 'Code translation (M3;Visma Business) and the number maps created during runs'],
        ['logg\\', 'A log for each session, and CSV files with rows that failed'],
        ['src\\', 'Source code'],
        ['Brukerveiledning.pdf, Brukerveiledning_sv.pdf, _da.pdf, _en.pdf', 'This document in Norwegian, Swedish, Danish and English. The User guide (PDF) button in the program opens it in the selected language.'],
    ], [32, 68])

    s += [H2('Projects')]
    s += [P('Each customer or migration is a <b>project</b>. A project has its own folder, <font name="Mono" size="9">Prosjekter\\&lt;name&gt;</font> in the program folder, with its own settings (connections and passwords), mapping, code mapping, number maps, log and the subfolder <b>Kundefiler</b> (customer files). What you do in one project never affects the others.')]
    s += [P('When the program starts, the project selection comes first:')]
    s += [liste([
        '<b>Choose project</b>: choose a project in the list and click <b>Open</b> (or press Enter). The project you opened last is selected.',
        '<b>New project</b>: enter the name and click <b>Create</b>. Without a tick in <b>Copy from existing</b>, the project is created from the template in the program folder. With a tick, you choose a project in the list that appears, and the settings, mapping and code mapping are copied from it. Number maps, log and customer files are not copied, and all steps read from SQL until you choose files in the new project.',
        '<b>Delete project</b>: choose the project and click <b>Delete</b>. You get a warning with the folder and the number of files. If you answer Yes, the whole project folder is deleted, including the customer files. This cannot be undone.',
        '<b>Switch project</b> (22) at the top of the main window closes the project and shows the project selection again. The project name is shown in the title bar and below the program name.',
    ])]
    s += [bilde('prosjekt'), Spacer(1, 3 * mm)]
    s += [boks('First time with projects', 'If you used the program before version 1.73, your setup (settings, mapping, code mapping, number maps and log) is moved automatically into the project <b>Flisekompaniet</b> the first time the program starts. The mapping and code mapping in the program folder stay as the template for new projects.')]

    s += [H2('Customer logo')]
    s += [P('The customer\'s logo (23) is shown in the middle of the top bar, so you can always see which customer you are working on. If the project has no logo, a dashed frame with the text <b>Customer logo here</b> is shown. Click the frame or the logo to fetch or change it:')]
    s += [liste([
        'Enter the address of the customer\'s website (for example www.flisekompaniet.no) or of the logo image itself, and click <b>Fetch logo</b>. The logo is shown in the window before you save.',
        'Or click <b>Choose image file …</b> and choose a PNG, JPG, GIF or BMP file from the computer.',
        'Click <b>Save</b>. The logo is saved in the project (<font name="Mono" size="9">konfig\\logo.png</font>) and applies to that project only. New projects, including copies, start without a logo. <b>Remove logo</b> deletes it, and the frame is shown again.',
    ], True)]
    s += [bilde('logo', 95 * mm), Spacer(1, 3 * mm)]
    s += [boks('SVG logos', 'The program cannot show SVG images. If the website only has the logo as SVG, you get a message about it. Save the logo as PNG (for example with a screenshot) and use <b>Choose image file …</b>.')]

    s += [PageBreak()] + H1('4  The window')
    s += [P('The program looks like Visma Business NXT: a light grey background, white panels, white buttons with a grey border that turn peach when you point at them, main buttons in a muted blue-green (petrol) and the Inter font. The font is in the fonter folder and is used without being installed. Buttons that cannot be used, and inactive steps, are light grey.')]
    s += [P('The window has two tabs (17). On the <b>Connection and selection</b> tab you fill in the connection and use the toolbar buttons (2 and 3), with its own activity window below. The <b>Import</b> tab has the steps, the trial run and the activity window. The Connection and selection tab has two frames: <b>From system</b> (2) and <b>To system</b> (20). The program opens on Import when both are filled in, otherwise on Connection and selection. The window opens with the same size and position as when you last closed the program.')]
    s += [boks('Tooltips', 'Hold the mouse over a button, a checkbox or a field, and an explanation of what it does appears. This applies to all buttons and fields in the program, including those that are grey because they cannot be used right now, and the buttons in the dialogs. Over a step button you also see the description, target table and where the data is read from.')]
    s += [bilde('tilkobling_merket'), Spacer(1, 3 * mm)]
    s += [bilde('vindu_merket'), Spacer(1, 4 * mm)]
    s += tabell(['No.', 'Part', 'Function'], [
        ['1', 'Version and GitHub status', 'The program\'s version number, and whether this exact version has been pushed to GitHub: “pushed to GitHub”, “not pushed to GitHub” or “changed after push”.'],
        ['2', 'From system', 'The system to convert from (M3 or M3 (file)), with its own SQL instance, SQL login and password, M3 database and schema, company (CONO), division (DIVI) and first year for the general ledger. With M3 (file), everything is read from files, and the SQL fields are hidden (chapter 5).'],
        ['3', 'Buttons in From system', 'Test connection and Save settings for M3. Save settings saves only the fields in From system.'],
        ['4', 'Trial run', 'When ticked, everything is rolled back after the run. When unticked, data is saved, and the text turns red.'],
        ['5', 'Database triggers', 'Whether the triggers in the Visma Business database run during the import. Off by default.'],
        ['6', 'User guide (PDF)', 'Opens this document in the selected language.'],
        ['7', 'Push to GitHub', 'Archives a tested version of the program in the GitHub repository. See chapter 12.'],
        ['8', 'Quote of the day', 'A new quote from a well-known person each time the program starts. The quotes are in konfig\\sitater.txt, and you can add your own.'],
        ['9', 'Step buttons', 'After the Import steps heading the status is shown: Ready, or the step that is running and how many rows have been read. One button per part, grouped and in order. The groups alternate between a white and a light grey background. The Active/Inactive checkbox on the far left turns the step on and off: only ticked steps run with Run all active steps. Hold the mouse over a button to see its description, target table and source.'],
        ['10', 'Preview', 'Shows the first 200 rows as they will be in Visma Business. Nothing is written.'],
        ['11', 'Status', 'The result of the last run: number written and errors. Blue means trial run, green means saved, orange means errors and red means the step failed. If the step has errors, the text is underlined: click it to see the errors grouped by cause (chapter 10).'],
        ['12', 'Run all, Reconcile, Stop, Free Data Import and Show error file', 'Runs all active steps in order, compares M3 with Visma Business, stops the current run, imports into any table with your own SQL script (chapter 11), or opens an error file from the logg folder (chapter 10).'],
        ['13', 'Activity window', 'Everything that happens, with timestamps. The same is written to a file in the logg folder. Copy errors and gaps from here and paste them into Claude when something needs fixing.'],
        ['14', 'Language', 'Chooses the language for the whole program: Norwegian, Swedish, Danish or English. See below.'],
        ['15', 'File/SQL', 'When ticked, the step reads data from M3 with SQL. When unticked, it reads data from a CSV or Excel file. See chapter 6. With From system M3 (file), the <b>Choose file</b> button is shown here instead.'],
        ['16', 'View/edit mapping', 'Opens the mapping for the step: which Visma Business fields are taken from which fields in M3 or the import file. Everything can be edited and saved. See chapter 11.'],
        ['17', 'Tabs', 'Switches between Connection and selection (2, 3, 20 and 21) and Import (the rest). Each tab keeps what you have done there. The activity window is on both tabs and shows the same.'],
        ['18', 'Backup and restore', 'Back up the VB database and Restore the VB database. See chapter 7.'],
        ['19', 'Validate mapping and Reload mapping', 'Checks the mapping files against the databases, or reads them in again after a change. See chapter 11.'],
        ['20', 'To system', 'The system to convert to: Visma Business (SQL instance, SQL login, password and VB database) or Visma NXT (company ID and service app). See chapter 5.'],
        ['21', 'Buttons in To system', 'Test connection and Save settings for Visma Business or Visma NXT. Save settings saves only the fields in To system. For Visma Business, Get countries and currencies from VB is also here.'],
        ['22', 'Switch project', 'Closes the project and shows the project selection, where you can open, create or delete projects. See chapter 3.'],
        ['23', 'Customer logo', 'The customer\'s logo in the middle of the top bar. Without a logo, the frame “Customer logo here” is shown. Click to fetch the logo from the customer\'s website or choose an image file. The logo applies to the project only. See chapter 3.'],
    ], [6, 22, 72])
    s += [H2('Choosing the language')]
    s += [P('Choose the language at the top right of the window: <b>Norsk</b>, <b>Svenska</b>, <b>Dansk</b> or <b>English</b>. The whole program changes language at once: buttons, fields, tooltips, dialogs, messages, the activity window and error messages. The names of the steps and the reconciliation checks change too.')]
    s += [liste([
        'What you have filled in, the trial run choice and the status of the steps are kept when you change language.',
        'Lines already in the activity window stay in the language they were written in. New lines come in the new language.',
        'The language is saved in <font name="Mono" size="9">konfig\\innstillinger.json</font>, and the program starts in the language that was selected last.',
        'The <b>User guide (PDF)</b> button opens the user guide in the selected language.',
    ])]

    s += H1('5  Settings')
    s += [P('The <b>Connection and selection</b> tab has two frames. <b>From system</b> is the system you convert from, and <b>To system</b> is the system you convert to. Each frame has a <b>System</b> drop-down list and its own sign-in, so M3 can be on a different SQL Server than Visma Business. At the bottom of each frame are the <b>Test connection</b> and <b>Save settings</b> buttons, which apply only to that frame. Fill in the fields, test, and save each frame separately. The settings are saved in <font name="Mono" size="9">konfig\\innstillinger.json</font>.')]
    s += [H2('From system: M3')]
    s += [P('Choose <b>M3</b> in the System drop-down when data is to be read from the M3 database with SQL (or from a file for individual steps with File/SQL). Choose <b>M3 (file)</b> when all steps are to be read from files, see the next section.')]
    s += tabell(['Field', 'Explanation', 'Example'], [
        ['SQL instance', 'The SQL Server instance holding the M3 database', 'M3SRV or SERVER\\INSTANCE'],
        ['SQL login', 'SQL Server login for the M3 database', 'sa'],
        ['Password', 'The password for the SQL login. It is hidden, and stored encrypted for the signed-in Windows user.', '–'],
        ['M3 database', 'The database with the M3 tables', 'M3BE'],
        ['M3 schema', 'The schema the M3 tables are in', 'MVXJDTA'],
        ['Company (CONO)', 'M3 company number', '100'],
        ['Division (DIVI)', 'M3 division for accounting and orders', 'AAA'],
        ['General ledger from year', 'First year read for the general ledger and the customer and supplier ledgers', '2015'],
    ], [24, 40, 36])
    s += [H2('From system: M3 (file) – file import only')]
    s += [P('If you have no access to the M3 database but receive extracts from the customer as files, choose <b>M3 (file)</b> in the System drop-down under From system. The choice takes effect at once; click <b>Save settings</b> in the frame to remember it. It is saved in the project\'s settings and applies to that project only, so other projects can still read from M3 with SQL.')]
    s += [bilde('tilkobling_m3fil'), Spacer(1, 3 * mm)]
    s += [liste([
        'The SQL fields (SQL instance, SQL login, password, M3 database, M3 schema, company, division and general ledger from year) and the <b>Test connection</b> button in From system are hidden. Instead, the text “All steps are read from files (CSV or Excel) with M3 column names as headers. There is no SQL connection to M3.” is shown.',
        'On the Import tab, each step row has the <b>Choose file</b> button instead of the File/SQL checkbox. The file dialog starts in <b>Kundefiler</b> in the project. The file name, or “file: not selected”, is shown on the right of the row.',
        'If you run or preview a step that has no file, the program stops with the message “No file is chosen for "…". Click "Choose file" in the step row.”',
        'The files must meet the same requirements as with File/SQL (chapter 6): the headers must be named like the M3 columns in the mapping.',
        '<b>Free Data Import</b> only has a file as its data source (chapter 11).',
        'The reconciliation compares with the files. Checks that do not belong to a step show NOT CHECKED (chapter 8).',
    ])]
    s += [bilde('import_m3fil'), Spacer(1, 3 * mm)]
    s += [boks('Back to M3', 'Choose M3 in the drop-down and save, and the SQL fields, Test connection and File/SQL come back. The fields you filled in before are kept.')]
    s += [H2('To system: Visma Business')]
    s += tabell(['Field', 'Explanation', 'Example'], [
        ['SQL instance', 'The SQL Server instance holding the Visma Business database', 'localhost or SERVER\\INSTANCE'],
        ['SQL login', 'SQL Server login for the Visma Business database', 'sa'],
        ['Password', 'The password for the SQL login. It is hidden, and stored encrypted for the signed-in Windows user.', '–'],
        ['VB database', 'The empty company database in Visma Business', 'F0001'],
    ], [24, 40, 36])
    s += [boks('Upgraded from an older version', 'Before version 1.57, M3 and Visma Business used the same SQL instance, login and password. The first time you start the new version, the From system gets the same values as the To system, so everything works as before. Change them if M3 is on a different server.')]
    s += [H2('To system: Visma NXT')]
    s += [P('Choose <b>Visma NXT</b> in the drop-down list under To system. The fields are then replaced by the connection to a company in Visma Business NXT. NXT has no SQL access: the program connects to the GraphQL API and signs in as a <b>service app</b> (client credentials) in Visma Connect.')]
    s += [bilde('tilkobling_nxt'), Spacer(1, 3 * mm)]
    s += tabell(['Field', 'Explanation', 'Example'], [
        ['Company ID', 'The Visma.net ID of the company in Business NXT. Shown in Visma.net Admin and in Business NXT.', '9112233'],
        ['ISV user', 'The client ID of the service app from the Visma Developer Portal. Same name as the user in Business NXT.', 'isv_kf'],
        ['Client secret', 'The secret of the service app. It is hidden, and stored encrypted for the signed-in Windows user.', '–'],
    ], [24, 52, 24])
    s += [liste([
        'Register the service app in the Visma Developer Portal, create a client ID and client secret under Credentials, and add the <b>Business NXT GraphQL Service API</b> integration. Visma must approve it. See chapter 16 for the full procedure.',
        'In Business NXT, the client ID is added as a user with “Connect application”, and the user is given access to the company in the <b>Connect Application Access</b> table.',
        'Fill in the fields, click <b>Test connection</b> and then <b>Save settings</b> in the To system frame. The test gets a token from Visma Connect and reads the chart of accounts in the company. OK shows the number of accounts.',
    ], True)]
    s += [H2('Import to Visma NXT')]
    s += [P('When To system is Visma NXT, the Import tab shows the same steps as for Visma Business: chart of accounts, customers, suppliers, warehouses, products, stock, customer and purchase orders with lines, general ledger and subledgers. A green line at the top shows the company ID. The buttons for database triggers, backup, restore, reconciliation and Free Data Import exist only for Visma Business and are hidden.')]
    s += [liste([
        '<b>The same mapping as for Visma Business.</b> The program looks up the field names in NXT itself (the NXT data model links the SQL names, e.g. CustNo, to the API fields, e.g. customerNo). Columns that do not exist in NXT, or that NXT assigns itself (the associate number), are not sent and are listed in the activity window.',
        '<b>Validate mapping</b> shows which fields are sent to NXT for each step, and whether the source columns exist. Run it first.',
        '<b>Preview</b> shows the rows as they will be sent to NXT, with the NXT field names.',
        '<b>A trial run sends nothing.</b> NXT cannot roll back, so the trial run reads and checks all rows (code mapping, numbers and keys) and shows how many would have been sent. Errors go to the error file as usual.',
        '<b>A live run</b> sends the rows in batches of 100. Rows that NXT rejects are written to the error file with the message from NXT. The others are saved. Rows that already exist (same account, customer, supplier or product number) are skipped, so the step can be run again once the errors are fixed.',
        '<b>Order numbers are assigned by NXT.</b> Run the order headers before the order lines. The number NXT gives each order is saved in <font name="Mono" size="9">kodemapping\\nummerkart_nxt_kundeordre.csv</font> (and <font name="Mono" size="9">_innkjop</font>), and the lines are linked to the right order with it. Orders in the file were sent before and are skipped.',
        '<b>General ledger and subledgers</b> are written directly into the transaction tables in NXT, as in Visma Business, and only when the table is empty. Regenerate the balances in NXT afterwards (chapter 9).',
        '<b>Delete in NXT</b> (red button on the step row) deletes the rows that the last live run of the step created – nothing else. The program remembers the primary key of every row it creates (<font name="Mono" size="9">logg\\nxt_siste_&lt;steg&gt;.json</font>), and a new live run replaces the list. You must confirm before anything is deleted, and with Trial run only the count is shown. Delete in the reverse order of the import: lines before headers, subledgers and general ledger before customers and the chart of accounts. Deleted orders are removed from the number map so they can be imported again.',
    ])]
    s += [boks('Important', 'NXT has no rollback: whatever has been sent stays there – even if you stop the run. What the last live run of a step created can be deleted again with “Delete in NXT”. Do a trial run first, and preferably run against a test company before the production company.', ORANSJE, RODLYS)]
    s += [bilde('import_nxt'), Spacer(1, 3 * mm)]
    s += [boks('Password', 'The passwords and the client secret are stored encrypted with Windows (DPAPI) and can only be read by the same Windows user on the same computer. If you sign in as another user, you must enter them again.')]
    s += [H2('How to find the values')]
    s += [P('If you do not know what to fill in, you can find it yourself in SQL Server Management Studio, or ask the customer\'s IT department.')]
    s += [liste([
        '<b>SQL instance:</b> The name you sign in with in Management Studio. If SQL Server is installed on the same computer, <font name="Mono" size="9">localhost</font> is often enough.',
        '<b>The databases:</b> Listed under Databases in Management Studio. The company database in Visma Business is usually named F followed by the company number, for example F0001.',
        '<b>Company and division:</b> Run the query below against the M3 database. It shows which companies and divisions have customers.',
    ])]
    s += [kode('SELECT OKCONO, OKDIVI, COUNT(*) AS Antall FROM MVXJDTA.OCUSMA GROUP BY OKCONO, OKDIVI')]
    s += [boks('Advice on signing in', 'The From system and the To system each have their own SQL login. The sa login always works, but separate logins for the migration are tidier: M3 needs only read access, Visma Business needs write access, and sysadmin if you are going to back up and restore from the program. Only save the settings in a frame when Test connection in that frame shows OK.')]
    s += [H2('Settings that are only in the file')]
    s += tabell(['Setting', 'Explanation'], [
        ['Batchstorrelse', 'Number of rows written at a time. Default 5000.'],
        ['KommandoTimeoutSek', 'How long a query may run before it is stopped. Default 3600 seconds. Increase it for very large general ledgers.'],
        ['BackupMappe', 'The folder on the SQL server where backups are saved when SQL Server does not run on this computer (otherwise the Backup folder in the project is used). It is created automatically if it is missing. Leave it empty to use SQL Server\'s default backup folder.'],
        ['Nummerserier', 'Start numbers for new customer, supplier, warehouse and order numbers. See chapter 11.'],
        ['StegKilder', 'Whether each step reads from M3 or from a file, and which file. Set with the File/SQL checkbox in the window, or with the Choose file button when From system is M3 (file). See chapters 5 and 6.'],
        ['Sprak', 'The language the program uses: no, sv, da or en. Set with the language choice at the top right of the window.'],
    ], [28, 72])

    s += [PageBreak()] + H1('6  Workflow step by step')
    s += [P('Follow this order. Do the whole process in a test company first, and repeat it in production when the test is approved.', 'lead')]
    s += [liste([
        '<b>Back up the VB database.</b> This gives you a point to go back to.',
        '<b>Test connection</b> in From system and in To system. The log should show OK for both M3 and Visma Business, and the number of customers in the company.',
        '<b>Validate mapping.</b> The program checks that all tables and columns exist in both databases, and that the code mapping files are in place. Fix everything reported as ERROR, and click <b>Reload mapping</b>.',
        '<b>Preview</b> each step. Look through the _Error column and check that the values look right.',
        '<b>Trial run</b> each step with Trial run ticked. You get the number of rows and errors without anything being saved.',
        '<b>Run live in order.</b> Untick Trial run and run the steps from top to bottom, or use <b>Run all active steps</b>. Confirm when the program asks.',
        '<b>Reconcile M3 with Visma Business.</b> All check points should show OK. See chapter 8.',
        '<b>Regenerate balances in Visma Business.</b> See chapter 9.',
        '<b>Check in Visma Business.</b> Check the trial balance per year, open items, orders and stock, and get the customer to approve.',
    ], True)]
    s += [H2('What to look for at each stage')]
    s += tabell(['Stage', 'Good result', 'If not'], [
        ['Test connection', 'OK for M3 with the number of customers in the company, and OK for Visma Business', 'Check the instance, database, login and password. If the number of customers is 0, the company (CONO) is wrong.'],
        ['Validate mapping', 'No lines with ERROR. Warnings (WARN) should be read, but do not stop anything.', 'Fix the mapping file or the code mapping, click Reload mapping and validate again.'],
        ['Preview', 'The values look right, and the _Error column is empty', 'Read the error in _Error. It says which field and which value is the problem.'],
        ['Trial run', 'The status shows the number written and 0 errors, in blue', 'Click the status to see the errors grouped by cause (chapter 10). Fix them, and do another trial run.'],
        ['Live run', 'The same number as the trial run, now in green', 'If there are errors, the rest of the step is saved. Fix the cause and run the step again; rows that already exist are skipped.'],
        ['Reconciliation', 'OK on all check points', 'See chapter 8 for common causes of differences.'],
    ], [18, 38, 44])
    s += [boks('Advice', 'Take one step at a time the first time: preview, do a trial run and look at the result before you continue. When all steps run without errors in a trial run, you can use Run all active steps. Feel free to copy error messages from the activity window into Claude if you get stuck.')]
    s += [H2('Recommended path from test to production')]
    s += tabell(['When', 'What', 'Where'], [
        ['1–3 weeks before', 'Full test migration: all steps, reconciliation and checking together with the customer. Fix the mapping and code mapping until everything runs without errors.', 'Test company'],
        ['A few days before', 'A new test migration with fresh data, to catch new codes and new customers. Note how long each part takes.', 'Test company'],
        ['Cut-over day', 'M3 is frozen. Back up the empty production database, run all steps live, reconcile and regenerate the balances.', 'Production'],
        ['Afterwards', 'The customer checks and approves. The log, error files and reconciliation are archived.', 'Production'],
    ], [18, 64, 18])
    s += [H2('Choosing which steps to run')]
    s += [P('There is a checkbox, <b>Active/Inactive</b>, in front of each step button. Untick steps that should not be included for this customer, for example purchase orders. The step turns grey and is skipped in <b>Run all active steps</b>. The choice is saved in the mapping file for the step and remembered next time.')]
    s += [H2('Reading data from a file instead of M3')]
    s += [P('The <b>File/SQL</b> checkbox in front of each step button chooses where the step reads data from. When ticked (default), M3 is read with SQL. When unticked, a CSV or Excel file is read, for example an extract the customer has made, or a file corrected by hand.')]
    s += [liste([
        'Untick <b>File/SQL</b>. A file window opens.',
        'Choose the file (.csv, .txt, .xlsx or .xlsb). The previous file for the step is already selected.',
        'The status field on the right shows the file name. The choice and the file are saved in <font name="Mono" size="9">konfig\\innstillinger.json</font> and remembered next time.',
        'Tick it again to go back to M3. The file is remembered, so it is suggested if you untick it again. This is also how you change to another file.',
    ], True)]
    s += tabell(['File requirements', 'Explanation'], [
        ['Headers', 'The first row is headers, and they must be named like the M3 columns in the mapping file for the step (for example OKCUNO, OKCUNM). Upper and lower case do not matter. Extra columns are ignored. If the first row is information (for example a title from M3), it is skipped, and the headers are taken from the row below. The activity window shows which row is used.'],
        ['CSV', 'Semicolon, comma or tab, detected automatically. Text with separators or line breaks is put in quotation marks. UTF-8 or ANSI (Windows-1252), as Excel saves it.'],
        ['Excel', '.xlsx, .xlsm and .xlsb (Excel binary workbook, common for large exports). The first sheet is read. Formulas give the value last calculated in Excel. The program looks at the file content, not just the file extension. The old .xls format and password-protected files are not supported: save them as .xlsx, .xlsb or CSV without a password.'],
        ['Values', 'Read as text and go through the same transformations and code mappings as data from M3. Dates must be numbers in the form yyyymmdd, as in M3.'],
        ['Large files', 'The file is read row by row, so even very large extracts, for example the whole general ledger, can be imported. Excel has a limit of just over 1 million rows per sheet; use CSV for larger extracts.'],
        ['Reconciliation', 'Reconcile M3 with Visma Business compares with the file for steps imported from a file. See chapter 8.'],
        ['Selection', 'The whole file is imported. The filter in KildeSql (company, division, year, status) does not apply, and the rows are read in the order of the file.'],
    ], [22, 78])
    s += [boks('Close the file in Excel', 'If the file is open in Excel, it may be locked. Save and close it before you preview or run the step. Preview, Validate mapping and trial run work the same way as with M3.')]
    s += [boks('The order matters', 'Customers and suppliers must be run live before orders and the customer and supplier ledgers. Warehouses must be run live before stock balances and order lines. This is because later steps use the number maps created in the first steps.')]
    s += [boks('Files only: M3 (file)', 'If From system is set to <b>M3 (file)</b> (chapter 5), there is no File/SQL. Each step row then has the <b>Choose file</b> button, and all steps are read from files. If a step has no file, you get the message “No file is chosen for "…". Click "Choose file" in the step row.”')]

    s += H1('7  Trial run and live run')
    s += [liste([
        '<b>One transaction per step.</b> Each step runs in one database transaction. If something fails, or you click <b>Stop</b>, the whole step is rolled back and nothing is saved.',
        '<b>Trial run</b> writes everything and rolls back at the end. The number maps are not saved.',
        '<b>Live run</b> asks you to confirm and shows which database is written to.',
        '<b>Rows with errors</b> are skipped and written to a CSV file in the logg folder. The rest of the step is saved. The status shows the number of errors in orange. Click it to see the errors (chapter 10).',
        '<b>Master data and orders</b> skip rows that already exist, for example the same customer number. You can run them again to include rows that failed.',
        '<b>General ledger and customer and supplier ledgers</b> only run when the target table is empty. This prevents a double import of history. If they must be run again, restore the backup and delete the number maps.',
    ])]

    s += [H2('When to use what')]
    s += [liste([
        '<b>Trial run</b> is what you use while you are fixing errors and want to see the result. It can be run as many times as you like, even in the production database, because nothing is saved.',
        '<b>Live run</b> is what you use when the trial run is free of errors. Take a backup just before. The Trial run text turns red when it is unticked, as a reminder that data is now being saved.',
        '<b>Database triggers</b> are normally left off. The import is much faster without them, and Visma Business builds the balances when you regenerate them afterwards (chapter 9).',
    ])]
    s += [boks('Advice', 'Take a backup before each live step that is hard to undo, especially the general ledger and the customer and supplier ledgers. Note which backup file was taken before which step, so it is easy to choose the right file if you need to go back.')]
    s += [boks('Backups in the project', 'Each project has the folder <font name="Mono" size="9">Backup</font>. When SQL Server runs on the same computer as the program, <b>Back up the VB database</b> saves the backup there, and <b>Restore the VB database</b> opens the file window there. The program gives the SQL Server service write access to the folder. If SQL Server is on another computer, BackupMappe on the SQL server is used as before, and the activity window says so.')]
    s += [H2('Restoring the VB database from a backup')]
    s += [P('With <b>Restore the VB database</b> you set the Visma Business database back to an earlier backup, for example the empty database before a live run that must be redone.')]
    s += [liste([
        'Click <b>Restore the VB database</b>. A file window opens in the backup folder.',
        'Choose the backup file. The name shows the database, date and time, for example <font name="Mono" size="9">F0001_20261025___095756.bak</font>.',
        'In the confirmation window, check when the backup was taken, which database it was taken from, and which database will be overwritten.',
        'Leave <b>Back up the current database first</b> ticked if you want to be able to undo.',
        'Type the database name to confirm, and click <b>Restore</b>.',
    ], True)]
    s += [bilde('gjenopprett', 100 * mm), Spacer(1, 3 * mm)]
    s += [boks('Overwrites the database', 'Everyone connected to the database, including users in Visma Business, is disconnected at once, and unsaved work is rolled back. The whole database is replaced with the contents of the backup. Agree on the time with the customer if the database is in use.', ORANSJE, RODLYS)]

    s += [PageBreak()] + H1('8  Reconciliation')
    s += [P('Click <b>Reconcile M3 with Visma Business</b>. A window shows each check point with the source (M3 or file), the value in the source, the value in Visma Business and the difference (Visma Business minus the source). The status is OK when the difference is within the tolerance, and DIFFERENCE otherwise. Click <b>Export CSV</b> to attach the result to the migration documentation.')]
    s += tabell(['Check', 'What is compared'], [
        ['Number of customers, suppliers and products', 'Number in M3 against number in Visma Business'],
        ['Stock balances', 'Total quantity in stock'],
        ['General ledger per year', 'Number of postings and total debit per financial year'],
        ['General ledger per account', 'Balance per account for the whole imported period'],
        ['Customer ledger and supplier ledger', 'Balance, and total open items for customers'],
        ['Open order lines', 'Total remaining quantity for sales orders and purchases'],
    ], [38, 62])
    s += [H2('Reconciliation against a file')]
    s += [P('If a step was imported from a file (File/SQL unticked), the checks for that step are reconciled against the file instead of M3. The <b>Source</b> column shows “M3” or the file name. The program totals the file in the same way as the query in M3, for example the number of rows, total amount per year or balance per account. Which column in the file is used is set in <font name="Mono" size="9">mapping\\avstemming.json</font> (Steg, FilVerdi and FilNokkel).')]
    s += [P('If it says <b>NOT CHECKED</b>, the step was imported from a file, but the check does not know which column in the file to total. Add FilVerdi for the check. <b>Validate mapping</b> also checks that the columns used by the reconciliation exist in the file.')]
    s += [H2('When the reconciliation shows DIFFERENCE')]
    s += [P('A difference means that the figures do not match between the source and Visma Business. Find the cause before you continue. These are the most common causes:')]
    s += tabell(['Difference', 'Common cause', 'What to do'], [
        ['Fewer rows in Visma Business', 'Rows failed and are in the error file, or the step has not been run live', 'Look at the status and the error file for the step. Fix the cause and run the step again.'],
        ['More rows in Visma Business', 'Data was already in the database, for example from an earlier run', 'Restore the backup of the empty database and run again.'],
        ['Total per year does not match', 'The from year has been changed, or postings were entered in M3 after the extract', 'Check General ledger from year, and whether M3 was frozen.'],
        ['Balance per account does not match', 'Accounts have been merged or translated in the code mapping', 'Check whether this is intended. Document the explanation if the difference is correct.'],
        ['NOT CHECKED', 'The step was imported from a file, and the check is missing FilVerdi', 'See the section above.'],
        ['NOT CHECKED (M3 (file))', 'From system is M3 (file), and the check does not belong to a step (Steg is missing in avstemming.json)', 'Add Steg and FilVerdi for the check, or disregard it.'],
    ], [24, 40, 36])
    s += [boks('Auditor', 'The reconciliation, the log file and any error files are the evidence that the migration is complete and correct. Keep them together with the customer\'s approval.')]

    s += H1('9  After the import in Visma Business')
    s += [P('Konverteringsfabrikken writes the transactions directly to the tables. The balance tables in Visma Business (AcBal, CustCurBal and SupCurBal) are therefore not built automatically. Do this in Visma Business:')]
    s += [liste([
        'Run <b>Regenerate accounting balances</b> (process 196) from the first imported year and period. The process requires a system administrator.',
        'Run <b>Regenerate stock balances</b> (process 244).',
        'Print the trial balance per year, and compare it with M3.',
        'Check open items in the customer and supplier ledgers against M3 at the cut-over date.',
        'Spot-check some orders and products together with the customer.',
    ], True)]

    s += [PageBreak()] + H1('10  Log and error files')
    s += [P('Each session gets a log file in the <i>logg</i> folder named KF_date_time.log. Rows that fail are written to feil_step_date_time.csv.')]
    s += [H2('Viewing the errors in the program')]
    s += [P('When a step has errors, the status to the right of the step button is underlined, for example “134,458 written, 38 errors”. Click it to open the error window. With the <b>Show error file</b> button you can open any error file from the logg folder, including from earlier runs and from versions before 1.33.')]
    s += [bilde('feilvindu'), Spacer(1, 3 * mm)]
    s += [liste([
        '<b>Causes</b> (top): one line per error, with the most rows first. Many identical errors thus become a short list. The <b>Field</b> column shows the mapping line that failed (M3 field → Visma Business field), and <b>What you can do</b> suggests an action. If a code is missing from the code mapping, it says which value and which file.',
        '<b>Rows</b> (bottom): the rows that failed, with row number, key, error and field, followed by all the fields from the source in separate columns. The mapped fields come first.',
        'Click a cause to see only the rows with that cause. <b>Show all rows</b> shows all of them again.',
        '<b>Open in Excel</b> opens the error file.',
    ])]
    s += [H2('The error file')]
    s += [P('The error file is a CSV file with semicolon as separator. It has these columns (the first four headers are in the language that was selected):')]
    s += tabell(['Column', 'Contents'], [
        ['Row', 'The row number in the source (the M3 query or the import file)'],
        ['Key', 'The key of the row, for example the customer number. If the row fails before the key in Visma Business has been made, the M3 field and value are shown, for example OKCUNO=10023.'],
        ['Error', 'What was wrong, for example a code missing from the code mapping'],
        ['Field', 'The mapping line that failed, for example OKCSCD → CountryNo'],
        ['M3 columns', 'One column per field in the source, with the M3 name as header'],
    ], [20, 80])
    s += [P('Fix the cause, either in the code mapping or in M3. Then run the step again. For master data and orders, rows that are already saved are skipped.')]
    s += [H2('Example: missing country codes')]
    s += [P('The most common error is a code missing from the code mapping. This is how to fix it:')]
    s += [liste([
        'Click the status for the step, for example “134,458 written, 38 errors”. The error window shows the causes, for example that the value IT is not in land.csv.',
        'Open <font name="Mono" size="9">kodemapping\\land.csv</font> in Notepad or Excel.',
        'Add one line for each missing code, with the M3 code and the country number in Visma Business, for example <font name="Mono" size="9">IT;380</font>. Check that the numbers exist in Visma Business (the country table, Ctry).',
        'Save the file, and close it if it is open in Excel.',
        'Run the step again as a trial run, and then live. Rows that are already saved are skipped, so only the 38 rows that failed are included.',
    ], True)]
    s += [boks('Countries and currencies from Visma Business', 'The <b>Get countries and currencies from VB</b> button at the bottom of the To system frame reads the Country (Ctry) and Currency (Cur) tables in the Visma Business database and writes all the codes to <font name="Mono" size="9">land.csv</font> and <font name="Mono" size="9">valuta.csv</font>. The M3 code is the ISO code (for example NO and NOK), and the value is the number in Visma Business. Codes that are not in Visma Business, such as the empty code, are kept. The database is not changed, and the old files are saved as .bak. The activity window shows which numbers have changed.')]
    s += [boks('Correcting the file and importing it', 'Because the M3 fields have their own columns, you can correct the values in the error file in Excel, save it and use it as the import file for the step with File/SQL (chapter 6). Only the rows in the file are imported. Set the step back to SQL afterwards.')]

    s += H1('11  Customising the mapping')
    s += [P('Each step is a JSON file in the <i>mapping</i> folder. The buttons are created automatically from the files. After a change, click <b>Reload mapping</b> and <b>Validate mapping</b>.')]
    s += [H2('Viewing and editing the mapping in the window')]
    s += [P('The <b>View/edit mapping</b> button to the right of each step button opens the mapping for the step in a separate window. You do not need to open the JSON file.')]
    s += [bilde('mapping'), Spacer(1, 3 * mm)]
    s += [liste([
        '<b>Name in Visma Business</b>: the field name as users see it in Visma Business, in the language selected in Konverteringsfabrikken (for example Cust. no. for CustNo). The program fills in this column, and it cannot be edited. The names are in <font name="Mono" size="9">konfig\\vb_feltnavn.csv</font> and come from the Visma Business documentation. If it is empty, the field is not in the list yet.',
        '<b>Visma Business</b>: the field (SQL name) in the target table, for example Nm or CustNo.',
        '<b>M3</b>: the M3 column the value is taken from, for example OKCUNM. If the step reads from a file (File/SQL unticked), the column is called <b>Import file</b> with the file name, and the name must be a heading in the file. Enter <font name="Mono" size="9">=value</font> for a fixed value (for example =1) or <font name="Mono" size="9">#max</font> for sequential numbers from the highest existing one.',
        '<b>Transformation</b>: how the value is processed on the way, for example <font name="Mono" size="9">trim|lookup:land</font>. Empty means the value is copied as is. See the table below.',
        'There are always five empty lines at the bottom for new fields. When they are filled, new empty lines appear.',
        'Clear all fields on a line, or select the line and press Delete, to remove the mapping of the field.',
        'Below the table is the M3 query (KildeSql). New M3 columns are added to the SELECT automatically when you save, with the right table prefix (for example m.IDCUA3) when the query has several tables. The column must exist in one of the tables in the query. A field from another M3 table needs a JOIN, which must be written by hand. The program warns you about columns it cannot place safely and about columns missing from the import file.',
        'Click <b>Save</b>. The mapping is saved in the mapping file for the step and used straight away. Run <b>Validate mapping</b> afterwards.'
    ])]
    s += [H2('Example: adding a field')]
    s += [P('The customer wants address line 3 included on the customers. This is how to do it:')]
    s += [liste([
        'Click <b>View/edit mapping</b> on the Import customers step.',
        'Enter the Visma Business field on a free line at the bottom, and the M3 column next to it. The Name in Visma Business column shows the field name, so you can see that you have chosen the right field.',
        'Enter <font name="Mono" size="9">trim</font> in Transformation to remove spaces.',
        'Click <b>Save</b>. The M3 column is added to the query automatically.',
        'Click <b>Validate mapping</b>, and then <b>Preview</b> to check that the values are included.',
    ], True)]
    s += [boks('Advice', 'Change the mapping in the test company first, and keep the mapping files that were used in production. Feel free to archive the version with Push to GitHub, so the changes are documented.')]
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
    s += tabell(['Field', 'Meaning'], [
        ['KildeSql', 'SQL against M3. {M3} is replaced with the schema. @CONO, @DIVI and @FROMYEAR are filled in from the settings.'],
        ['MaalTabell, Nokkel', 'The table in Visma Business, and the columns that identify a row'],
        ['Modus', 'hoppOverEksisterende (default) or insert'],
        ['KunHvisTom', 'true = the step only runs against an empty table'],
        ['Aktiv', 'false = the button is grey and skipped in Run all. Easiest to set with the checkbox in front of the step in the window.'],
        ['Oversettelser', 'Knapp, Gruppe, Beskrivelse and Merknad in Swedish, Danish and English (sv, da, en). If a translation is missing, the Norwegian text is shown. New steps must have all four languages.'],
        ['Kolonner', 'Maal (VB column), and either Kilde (M3 column), Konstant or Sekvens ("max" = continue from the highest). Transform is optional.'],
    ], [24, 76])
    s += [CondPageBreak(70 * mm), H2('Transformations')]
    s += tabell(['Transform', 'Effect'], [
        ['trim, upper, lower', 'Text handling'],
        ['int, long, decimal', 'Converts to a number. An empty value becomes 0.'],
        ['date, year, month', 'Date as the number yyyymmdd, or the year or month from such a date'],
        ['negate, abs, positiv', 'Reverses the sign, gives the absolute value, or turns negative numbers into 0 (used for total debit)'],
        ['left:N, right:N, siffer', 'The first or last N characters, or only the digits'],
        ['default:X, nullhvistom', 'Replaces an empty value with X, or with NULL'],
        ['lookup:NAVN', 'Looks up in kodemapping\\NAVN.csv. The row * is the default value. With no match, the row gets an error.'],
        ['lookupellersamme:NAVN', 'Like lookup, but keeps the value if it is not in the file'],
        ['nummer:SERIE', 'Turns M3 keys with letters into whole numbers via a number map'],
    ], [28, 72])
    s += [H2('Code mapping and number series')]
    s += [P('The code mapping files are CSV files with two columns separated by a semicolon: the M3 value and the Visma Business value. The first line is a header, and lines starting with # are comments.')]
    s += [P('The number series translate M3 keys into whole numbers. Plain numbers below the start value of the series are kept. For customers, all M3 customer numbers that are plain numbers are kept, also above the start value, so customers get the same number in Visma Business as in M3 (from 1.69). Other values get a new number from the start value. The map is saved in <font name="Mono" size="9">kodemapping\\nummerkart_SERIE.csv</font> after a live run, so orders and ledger entries get the same number as the customer. Delete the number maps if you restore the Visma Business database from a backup.')]

    s += [CondPageBreak(90 * mm), H2('Free Data Import: any table with your own SQL script')]
    s += [P('With the <b>Free Data Import</b> button (between Stop and Show error file) you import into any table in Visma Business, outside the mapping files. Use it for data that has no step of its own, such as prices, e-mail addresses or an extra table from the customer. Don’t know SQL scripts? Ask Claude.')]
    s += [bilde('dataimport', 125 * mm), Spacer(1, 3 * mm)]
    s += [liste(['<b>Table in Visma Business</b> at the top left: the drop-down lists all the tables in the Visma Business database, read every time the window opens. Type to search. Next to it you see the number of fields, how many are required, and how many rows the table has now (orange if it is not empty). <b>Create SELECT template</b> creates a script with all the fields, required fields first.',
                 '<b>SQL script for the import</b> below the table. The data source is called <font name="Mono" size="9">#Kilde</font> in the script. If the script starts with SELECT or WITH, the rows are written to the table, and the column names must match the fields in the table (use AS). The values are checked as in the import steps, missing required fields get 0, empty text or 1900-01-01, and rows with errors go to an error file. An empty script writes #Kilde straight in; columns that do not exist in the table are then skipped and listed in the activity window. Other scripts (INSERT, UPDATE, MERGE …) run as they are in the Visma Business database.',
                 '<b>Data source</b> at the top right: a <b>file</b> (CSV or Excel, all columns as text), or a <b>database on the same server (SQL)</b>. The window opens with a database (SQL) as the data source. If you choose a database, a drop-down with the tables in that database appears, with its own script box for the <b>read-out</b> (SELECT) below it, next to the import script. With a file, the import script uses the full width. Selecting a table fills in the read-out with its columns. An empty read-out reads the whole table. The result becomes #Kilde, with the column types from the database.'])]
    s += [boks('M3 (file)', 'If From system is <b>M3 (file)</b>, a file is the only data source: the choice “Database on the same server (SQL)” and the database list are not shown, and file is selected when the window opens. The import script then uses the full width.')]
    s += [P('The window opens at the top, edge to edge with the main window, with a slightly darker background so it stands out from the main window. Everything is written in one transaction. <b>Trial run</b> in the window rolls back at the end, just as for the steps. Follow it in the activity window; <b>Stop</b> in the main window cancels and rolls back. <b>Preview</b> shows the first 200 rows with errors marked, without writing anything. The choices are remembered for next time. Example of an import script from a customer table:')]
    s += [kode('SELECT\n    k.Kundenr  AS CustNo,\n    k.Kundenr  AS ActNo,\n    k.Navn     AS Nm,\n    k.Postnr   AS PNo\nFROM #Kilde k')]
    s += [boks('Remember', 'Take a backup before a live run. Free Data Import writes directly to the table, outside the steps, the number maps and the reconciliation. In the script {VB} is replaced with the Visma Business database and {KILDE} with the source database, and @CONO, @DIVI and @FROMYEAR are filled in from Connection and selection.', ORANSJE, RODLYS)]

    s += [PageBreak()] + H1('12  Archiving a tested version on GitHub')
    s += [P('When a version of the program has been tested, it is archived in the GitHub repository with the <b>Push to GitHub</b> button. Every approved version is then kept with its version number and description, and can be retrieved later.', 'lead')]
    s += [H2('Before the first time')]
    s += [avkrysning([
        '<b>Git for Windows</b> is installed on the migration server (git-scm.com/download/win). The default choices in the installation are correct. If Git is missing, the program offers to open the download page.',
        '<b>The repository exists on GitHub:</b> <font name="Mono" size="9">github.com/ExsitecWithFlisekompaniet/konverteringsfabrikken2</font>, created as Private and completely empty, that is without a README, .gitignore or licence.',
        '<b>You have access</b> to the repository with a GitHub user.',
    ])]
    s += [H2('How to do it')]
    s += [liste([
        'Test the version: run the unit tests (<font name="Mono" size="9">tests\\kjor_tester.bat</font>), <b>Validate mapping</b> and a trial run against a test company.',
        'Click <b>Push to GitHub</b>.',
        'Check that the version number is the same as at the top of the window, for example v1.0.',
        'Write briefly what was changed and how it was tested.',
        'Tick <b>This version has been tested</b>. The button in the window cannot be clicked until you have done this.',
        'Click <b>Push to GitHub</b> in the window. The log shows each step, and finally a message that the version has been sent.',
    ], True)]
    s += [bilde('pushdialog', 92 * mm), Spacer(1, 3 * mm)]
    s += [P('The version number in the window is the program\'s own and cannot be changed in the window. It goes up by one decimal for each new version released (1.0, 1.1, 1.2 …). The main version (1 → 2) is only increased after a decision. After a push, the top of the window shows <b>pushed to GitHub</b>. If the code is changed afterwards, it shows <b>changed after push</b> until the next version is pushed.')]
    s += [H2('The first time')]
    s += [liste([
        'The program folder is made into a Git repository and connected to the GitHub address.',
        'The window also asks for your name and e-mail. They are shown as the author of the version on GitHub.',
        'GitHub opens a sign-in window. Sign in with the GitHub user. Windows remembers the sign-in, so you do not have to do this next time.',
    ])]
    s += [boks('Customer data', 'Log files, error files, innstillinger.json (with server names and the encrypted password), number maps and the exe file are never sent to GitHub. They are excluded in the .gitignore file, and the program also stops if any of them are included anyway.', ORANSJE, RODLYS)]
    s += [P('Each version becomes one commit with a version tag on GitHub. Under <i>Tags</i> on the repository page you can see all archived versions. The program never sees the GitHub password. The sign-in is handled by Git Credential Manager, which comes with Git for Windows.')]

    s += [CondPageBreak(90 * mm), H2('Giving a colleague access and cloning the program')]
    s += [P('If a colleague is to use or develop the program, give them access to the repository on GitHub, and the colleague fetches (clones) it to their own computer. Do not hand over your own program folder: it contains logs and settings, and the Git setup in the folder has your name and e-mail as the author.')]
    s += [P('<b>Give access</b> (done by you on github.com):')]
    s += [liste([
        'Open the repository <font name="Mono" size="9">github.com/ExsitecWithFlisekompaniet/konverteringsfabrikken2</font> and choose <b>Settings</b>.',
        'Choose <b>Collaborators and teams</b> (or <b>Collaborators</b>) and <b>Add people</b>. Search for the colleague\'s GitHub user name or e-mail.',
        'Choose a role: <b>Read</b> if the colleague will only use the program (can clone, but not push), or <b>Write</b> if the colleague will develop it further and push new versions.',
        'The colleague gets an e-mail with the invitation and must accept it before cloning works.',
    ], True)]
    s += [P('<b>Clone</b> (done by the colleague on their computer):')]
    s += [liste([
        'Install Git for Windows (git-scm.com/download/win).',
        'Open the command prompt and run the command below. The first time, a sign-in window opens: sign in with <b>your own</b> GitHub user.',
    ], True)]
    s += [kode('git clone https://github.com/ExsitecWithFlisekompaniet/konverteringsfabrikken2.git C:\\Exsitec\\Konverteringsfabrikken')]
    s += [liste([
        'Double-click <font name="Mono" size="9">build.bat</font> in the folder to create <font name="Mono" size="9">Konverteringsfabrikken.exe</font>. The exe file is not on GitHub.',
        'Double-click <font name="Mono" size="9">lag_snarvei.bat</font> to get a shortcut on the desktop.',
        'Start the program and fill in your own settings. The first time, the example settings are used, because innstillinger.json is not included.',
    ], True, start=3)]
    s += [P('Logs, settings, number maps and the GitHub sign-in are not included. The first time the colleague clicks <b>Push to GitHub</b>, the program asks for the colleague\'s name and e-mail, so new versions get the right author.')]
    s += [boks('Getting new versions', 'When a new version has been pushed, the colleague fetches it with <font name="Mono" size="9">git pull</font> in the program folder and runs <font name="Mono" size="9">build.bat</font> again. Close the program first, or the exe file cannot be replaced.')]

    s += [PageBreak()] + H1('13  Troubleshooting')
    s += [P('Always start with the activity window: it shows what happened, with timestamps. Errors per row are in the error file for the step (chapter 10). If you cannot find the message in the table below, copy the lines from the activity window and paste them into Claude, or send them to the person who develops the program.')]
    s += tabell(['Message or symptom', 'Cause', 'Action'], [
        ['The connection fails', 'Wrong instance, database name, SQL login or password, or SQL Server authentication is not turned on', 'Test the same login in SQL Server Management Studio. SQL Server must allow SQL Server authentication (mixed mode).'],
        ['The saved SQL password could not be read', 'The password was saved by another Windows user or on another computer', 'Enter the password and click Save settings in the frame where the password is'],
        ['The target table does not exist', 'Wrong table name in the mapping, or wrong database', 'Check the table name and that the connection goes to the company database'],
        ['The column … does not exist in …', 'The mapping uses a column name that does not exist in Visma Business', 'Fix Maal in the mapping file'],
        ['The source column … is not in the M3 query', 'Kilde is not in the SELECT, or the M3 column has another name', 'Fix KildeSql or Kilde'],
        ['The value … is not in code mapping …', 'The M3 code is missing from the CSV file', 'Add the code to the file and run the step again'],
        ['… is not a whole number', 'A decimal number is going to a whole-number column', 'Check the mapping. Only use int for values without decimals.'],
        ['Text truncated to N characters', 'The M3 text is longer than the column in Visma Business', 'Only a warning. Check whether it is acceptable.'],
        ['… already has N rows', 'The general ledger or a customer or supplier ledger has already been imported', 'Restore the backup and delete the number maps before running again'],
        ['The backup could not be written to …', 'The backup folder does not exist on the SQL server, or the SQL Server service has no write access', 'Choose another BackupMappe in innstillinger.json, or leave it empty for SQL Server\'s default folder'],
        ['The backup was taken from a database with other data files', 'The backup comes from another database, and the files must be moved when restoring', 'Restore with SQL Server Management Studio and choose new file locations'],
        ['Timeout', 'Very large tables', 'Increase KommandoTimeoutSek in innstillinger.json'],
        ['Git for Windows is not installed', 'Push to GitHub cannot find git.exe', 'Install Git for Windows and restart the program'],
        ['GitHub has changes that are not here', 'The repository on GitHub was created with a README or other files', 'Create the repository again without files, or ask a developer to fetch the changes'],
        ['The repository was not found on GitHub', 'Wrong address, the repository has not been created, or the user has no access', 'Check the address and sign in with the right GitHub user'],
        ['git clone: Repository not found', 'The colleague has no access, or has not accepted the invitation', 'Give access under Settings on GitHub, and ask the colleague to accept the invitation in the e-mail'],
        ['The version … already exists on GitHub', 'The version was pushed before, and the code has changed since', 'Increase the version number (new program version), build the program and push again'],
        ['The file … is missing the columns …', 'The headers in the file are not named like the M3 columns in the mapping', 'Give the columns in the file the same names as Kilde in the mapping file'],
        ['No file is chosen for "…"', 'The step is to read from a file, but no file is chosen', 'With From system M3 (file): click Choose file in the step row. With M3: clear and tick File/SQL.'],
        ['Cannot find the file …', 'The file was moved or deleted after it was chosen', 'Tick File/SQL and untick it again to choose the file again'],
        ['Row N in … has more columns than the header row', 'The row has one separator too many, often a semicolon in a text without quotation marks', 'Fix the row in the file, or put the text in quotation marks. The step has been rolled back.'],
        ['Could not read … Is it open in Excel?', 'The file is locked by another program', 'Save and close the file in Excel and try again'],
        ['Invalid date', 'The M3 date is not a valid yyyymmdd number', 'See Source row in the error file and fix it in M3, or filter out the row in KildeSql'],
    ], [27, 35, 38], fet_forste=True)

    s += H1('14  Checklist before go-live')
    s += [avkrysning([
        'A test migration has been done in a test company and approved by the customer.',
        'Validate mapping reports no errors.',
        'A backup has been taken of the empty production database, and you know how to restore it with Restore the VB database.',
        'All steps have been run live without errors, or the error files have been reviewed and approved.',
        'The reconciliation shows OK for all check points, and has been exported to CSV.',
        'Accounting balances and stock balances have been regenerated in Visma Business.',
        'The trial balance per year and the open items match M3.',
        'The log file, error files and reconciliation are archived in the project.',
        'The program version used is archived on GitHub with Push to GitHub.',
        'The customer has approved the migration in writing.',
    ])]

    s += [PageBreak()] + H1('15  Advice and best practice')
    s += [P('The advice below is based on experience from migrations. It makes the work safer and makes it easier to document the result.', 'lead')]
    s += [H2('Before the migration')]
    s += [liste([
        '<b>Plan for two test migrations.</b> The first finds errors in the mapping and code mapping. The second confirms that everything runs without errors with fresh data, and shows how long the production run takes.',
        '<b>Clean up M3 before the extract.</b> Customers and products that are not in use, orders that will never be delivered, and errors in codes are easier to fix in M3 than afterwards.',
        '<b>Fill in the code mapping thoroughly.</b> Use Preview on all steps early. The _Error column shows missing codes before anything has been run.',
    ])]
    s += [H2('During the migration')]
    s += [liste([
        '<b>One person runs the program.</b> Only let one person run the program against the database at a time, and keep users out of Visma Business while the import is in progress.',
        '<b>Back up before each live step that is hard to undo.</b> The general ledger and the customer and supplier ledgers can only be run against empty tables. With a backup you can go back and run again.',
        '<b>Read the activity window.</b> Warnings about truncated text and missing codes appear there, even when the step otherwise goes well.',
        '<b>Do not delete the number maps</b> in the middle of a migration. Orders and the customer and supplier ledgers need them to find the right customer and supplier numbers. Only delete them together with a restore to an empty database.',
    ])]
    s += [H2('After the migration')]
    s += [liste([
        '<b>Regenerate the balances</b> before the customer looks at the figures (chapter 9). Without regeneration, Visma Business shows wrong balances.',
        '<b>Reconcile and export.</b> Save the reconciliation as CSV, together with the log file and the error files, in the project folder.',
        '<b>Get written approval</b> from the customer before M3 is shut down.',
        '<b>Archive the program version</b> with Push to GitHub, so it is known which version and which mapping were used.',
    ])]
    s += [boks('Security', 'The log, error files and settings contain customer data and server names. They must be kept on the migration server or in the customer\'s project folder, not sent by e-mail or uploaded anywhere else. The password is stored encrypted and is never shown.', ORANSJE, RODLYS)]

    s += [PageBreak()] + H1('16  Creating a service app for Visma NXT')
    s += [P('Konverteringsfabrikken signs in to Visma Business NXT as a <b>service app</b>: an app without a user, which signs in with a client ID and client secret (client credentials). This chapter shows how to create the app and give it access to the customer’s company. It is done in three places: in the Visma Developer Portal, in Business NXT and in Konverteringsfabrikken.', 'lead')]
    s += [boks('Allow for waiting time', 'Visma must approve both the app and the integration with Business NXT. Start early, ideally while you agree the rest of the migration with the customer.')]
    s += [H2('What you need')]
    s += tabell(['What', 'Why'], [
        ['A Visma.net user with access to the Visma Developer Portal', 'To register the app and create the client secret'],
        ['The roles <b>Application access</b> and <b>System supervisor</b> in Visma.net Admin', 'To add the app as a user in Business NXT'],
        ['The company ID of the company in Business NXT', 'The program uses it to select the company. See step 6.'],
        ['Network access from the migration server to <font name="Mono" size="9">connect.visma.com</font> and <font name="Mono" size="9">business.visma.net</font> (HTTPS, port 443)', 'The program fetches a token and talks to Business NXT over the network'],
    ], [50, 50])

    s += [H2('Step 1: Register the app in the Visma Developer Portal')]
    s += [liste([
        'Sign in at <font name="Mono" size="9">https://oauth.developers.visma.com</font>.',
        'Select <b>My Applications</b> in the menu, and click <b>Add applications</b>.',
        'Select the application type <b>Service</b>.',
        'Enter a name, a unique client identifier and a description, for example “Konverteringsfabrikken – migration from M3”.',
        'Click <b>Save as draft</b> and then <b>Send for approval</b>. The app shows <b>Pending approval</b> until Visma has approved it.',
    ], True)]
    s += [boks('Client ID: at most 24 characters', 'The client ID becomes the app’s user name in Business NXT, and user names can have at most 24 characters. Use only letters, digits and underscores, for example <font name="Mono" size="9">kf_customername</font>. In Konverteringsfabrikken, the client ID goes in the <b>ISV user</b> field.', ORANSJE, RODLYS)]

    s += [H2('Step 2: Create the client secret')]
    s += [liste([
        'Open the app under <b>My Applications</b>, and select the <b>Credentials</b> tab.',
        'Create a new secret (client secret).',
        'Copy the secret straight away. <b>It is shown only once.</b>',
        'Keep it somewhere safe, for example in a password vault. Do not send it by email.',
    ], True)]
    s += [boks('Lost the secret?', 'Create a new one under Credentials, delete the old one, and enter the new one in Konverteringsfabrikken (step 7).')]

    s += [H2('Step 3: Add the integration with Business NXT')]
    s += [P('When the app has been approved:')]
    s += [liste([
        'Open the app under <b>My Applications</b>, go to <b>Integrations</b>, and click <b>New integration</b>.',
        'Search for and select <b>Business NXT GraphQL Service API</b>, and click <b>Continue</b>.',
        'Select the scope <font name="Mono" size="9">business-graphql-service-api:access-group-based</font> (read and write), and click <b>Continue</b>. Do not select the variant ending in <font name="Mono" size="9">-readonly</font>: the program writes data, and it requests the scope without readonly.',
        'Review your choices, and click <b>Confirm Integration</b>.',
        'Wait until Visma has approved the integration. Only then is it active.',
    ], True)]

    s += [H2('Step 4: Add the app as a user in Business NXT')]
    s += [P('This is done in the customer’s Business NXT, by a user with the roles Application access and System supervisor. The user is not a Visma.net user and needs no licence. It only links the client ID to a user in Business NXT.')]
    s += [liste([
        'Create a new layout, and add the <b>User</b> table.',
        'Show the <b>Connect Application</b> column. It is hidden by default.',
        'Add a new user with <b>exactly the same name as the client ID</b>.',
        'Tick <b>Connect application</b>, and save.',
    ], True)]

    s += [H2('Step 5: Give the app access to the company')]
    s += [liste([
        'Use the same layout or a new one, and add the <b>Connect Application Access</b> table.',
        'Add a row with the user from step 4, and select the company the app should have access to.',
        'Select the access group that decides what the app may read and write in the company.',
        'Save. If the app is to use several companies, add one row per company.',
    ], True)]
    s += [boks('Access group', 'The import writes the chart of accounts, customers, suppliers, products, orders and vouchers. The access group must therefore give write access to these tables. In a test company, the simplest choice is a group with full access.')]

    s += [H2('Step 6: Find the company ID')]
    s += [P('The company ID is the company’s Visma.net ID (Visma.net company ID), a number such as 9112233. It is <b>not</b> the company number in Business NXT (1, 2, 3 …). If you are unsure, ask whoever administers the customer’s Visma.net.')]
    s += [P('Once the app is ready, you can also fetch the list of companies the app has access to with the query below (for example in Postman). The customer number is the <b>Visma.net Customer ID</b>, found in Visma.net Admin (<font name="Mono" size="9">https://adm.visma.net</font>) on the <b>Configuration</b> tab.')]
    s += [kode('{\n  availableCompanies(customerNo: 12345678) {\n    items { name vismaNetCompanyId }\n  }\n}')]

    s += [H2('Step 7: Fill in and test in Konverteringsfabrikken')]
    s += [liste([
        'Open the <b>Connection and selection</b> tab, and select <b>Visma NXT</b> under To system.',
        'Fill in <b>Company ID</b>, <b>ISV user</b> (the client ID from step 1) and <b>Client secret</b>.',
        'Click <b>Test connection</b> at the bottom of the To system frame. OK shows the number of accounts in the chart of accounts.',
        'Click <b>Save settings</b> in the same frame.',
    ], True)]

    s += [H2('When the test fails')]
    s += tabell(['Message or symptom', 'Possible cause', 'What to do'], [
        ['Token rejected: <font name="Mono" size="9">invalid_client</font> or 401', 'Wrong ISV user (client ID) or secret, or the secret has been deleted', 'Check the client ID. Create a new secret (step 2).'],
        ['Token rejected: <font name="Mono" size="9">invalid_scope</font> or <font name="Mono" size="9">unauthorized_client</font>', 'The integration is missing or not approved yet', 'Check Integrations in the Developer Portal (step 3).'],
        ['Token is fetched, but Business NXT answers with an error about access or company', 'The user is missing, Connect application is not ticked, the name is spelled differently from the client ID, or the company is missing in Connect Application Access', 'Go through steps 4 and 5.'],
        ['The company does not exist', 'The company number was used instead of the Visma.net ID', 'Use the Visma.net company ID (step 6).'],
        ['Timeout or no contact', 'The migration server cannot reach Visma over the network', 'Ask the customer’s IT to allow HTTPS to connect.visma.com and business.visma.net.'],
    ], [30, 38, 32])
    s += [boks('Source', 'The steps are based on Visma’s documentation for the Business NXT API (docs.vismasoftware.no/businessnxtapi, section Authentication → Service), November 2026. The menu names in the Developer Portal and Business NXT are in English and may be changed by Visma.')]

    return s
