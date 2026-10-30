"""Dokumentet «Språk og plattform»: teknisk løsning for Konverteringsfabrikken. Bare på norsk.
Bygges med lag_plattform.py. Oppdateres når plattform, byggemåte eller krav til server endres."""
from veiledning_felles import *

RAMME = {
    'omslag': 'S P R Å K   O G   P L A T T F O R M',
    'undertittel': 'Teknisk løsning, kompilering og krav til server',
    'versjon': 'VERSJON', 'dato': 'DATO', 'av': 'UTARBEIDET AV',
    'topp': 'Språk og plattform',
    'bunn': 'Konverteringsfabrikken – språk og plattform v%s',
    'side': 'Side %d',
    'tittel': 'Konverteringsfabrikken – språk og plattform',
    'emne': 'Teknisk løsning, kompilering, krav til server, fordeler og ulemper',
}


def M(t):
    return '<font name="Mono" size="9">%s</font>' % t


def innhold():
    s = []
    s += [P('Innhold', 'h1'), Linje(), Spacer(1, 4 * mm)]
    kap = ['Språk og plattform', 'Kompilering', 'Krav på serveren', 'Fordeler', 'Ulemper', 'Mulig vei videre']
    s += [P('<font name="Poppins-Medium" color="#5112AD">%d</font>&nbsp;&nbsp;&nbsp;%s' % (i + 1, k), 'lead') for i, k in enumerate(kap)]
    s += [Spacer(1, 6 * mm), boks('Kort fortalt', 'Konverteringsfabrikken er ett Windows-program (én exe-fil) skrevet i C# for .NET Framework 4.8, uten tredjepartsbiblioteker. '
                                  'Det kan bygges med kompilatoren som følger med Windows, og kjøres ved å kopiere mappen til serveren. '
                                  'Det fagspesifikke ligger i datafiler (JSON og CSV), ikke i koden.')]

    s += [PageBreak()] + H1('1  Språk og plattform')
    s += [P('Konverteringsfabrikken er et Windows-program skrevet i <b>C#</b>. Det bruker <b>WinForms</b> til vinduene og kjører på '
            '<b>.NET Framework 4.8</b>, rammeverket som følger med Windows.', 'lead')]
    s += [P('Koden holdes bevisst på <b>C# 5</b>, en eldre språkversjon. Grunnen er at kompilatoren som er innebygd i Windows, bare forstår C# 5. '
            'Nyere syntaks, som %s og %s, er derfor ikke lov, mens %s brukes.' % (M('$"tekst {x}"'), M('?.'), M('async/await')))]
    s += [P('Programmet bruker ingen tredjepartsbiblioteker (NuGet), bare det som er innebygd i .NET Framework:')]
    s += tabell(['Behov', 'Løsning'], [
        ['Lese M3 og skrive til Visma Business', 'System.Data.SqlClient, og SqlBulkCopy for rask innlasting i én transaksjon per steg'],
        ['JSON (mapping og innstillinger)', 'JavaScriptSerializer (System.Web.Extensions)'],
        ['Kryptere SQL-passordet', 'Windows DPAPI (ProtectedData), knyttet til Windows-brukeren'],
        ['Lese Excel (.xlsx)', 'ZipArchive og XmlReader, slik at Excel ikke trenger å være installert'],
        ['Lese CSV', 'Egen leser, rad for rad, med automatisk skilletegn og tegnsett'],
        ['Design', 'Egentegnede kontroller i Business NXT-stil og skriften Inter fra mappen fonter'],
    ], [32, 68])
    s += [H2('Datafilene')]
    s += [P('Det fagspesifikke ligger i datafiler og ikke i koden. Nye felt og tabeller legges derfor vanligvis inn uten å kompilere på nytt.')]
    s += tabell(['Fil', 'Innhold'], [
        ['mapping\\*.json', 'Ett importsteg per fil: SQL mot M3, måltabell i Visma Business og kolonnene med transformasjoner'],
        ['mapping\\avstemming.json', 'Avstemmingskontrollene mellom M3 og Visma Business'],
        ['kodemapping\\*.csv', 'Oversetting av koder fra M3 til Visma Business, og nummerkartene som lages under kjøring'],
        ['konfig\\innstillinger.json', 'Tilkobling, nummerserier, kilde per steg, språk og vindusstørrelse. Passordet er kryptert.'],
    ], [32, 68])

    s += H1('2  Kompilering')
    s += [H2('På Windows')]
    s += [P('%s kaller %s, som ligger i %s. Resultatet er én fil, %s. '
            'Dette fungerer på migreringsserveren uten Visual Studio og uten internett. Testene kjøres med %s.'
            % (M('build.bat'), M('csc.exe'), M('C:\\Windows\\Microsoft.NET\\Framework64\\v4.0.30319\\'), M('Konverteringsfabrikken.exe'), M('tests\\kjor_tester.bat')))]
    s += [CondPageBreak(45 * mm), H2('Utvikling med Claude')]
    s += [P('Claude bygger i Linux med Mono. Der må det bygges mot referansefilene for .NET 4.8 (%s), ellers kan programmet krasje på Windows. '
            'Det skjedde én gang med %s. Etter hver bygging sjekkes det at exe-filen ikke inneholder slike kall. '
            'Kompilatoren kjøres med %s, så syntaks som Windows-kompilatoren ikke forstår, blir stoppet med en gang.'
            % (M('4.8-api'), M('TrimEnd'), M('-langversion:5')))]
    s += [kode('A=/usr/lib/mono/4.8-api\n'
               'mcs -langversion:5 -target:winexe -out:Konverteringsfabrikken.exe -nostdlib -lib:$A -r:... src/*.cs\n'
               'mcs -langversion:5 -main:Test -out:test.exe ... src/*.cs tests/Test.cs && mono test.exe .')]
    s += [boks('Enhetstester', 'Testene krever ingen database. De dekker blant annet innlesing av alle JSON-filer, transformasjoner, nummerkart, '
                               'import fra CSV og Excel, feilfilen, avstemming mot fil, Se/Endre mapping, oversettelsene og designet.')]

    s += H1('3  Krav på serveren')
    s += [avkrysning([
        '<b>Windows med .NET Framework 4.8.</b> Windows 10/11 og Windows Server 2022 har det innebygd. Windows Server 2016 og 2019 må ha 4.8 installert, med en gratis pakke fra Microsoft. Det er ofte allerede gjort.',
        '<b>Tilgang til SQL Server-instansen</b> der M3- og Visma Business-databasene ligger. Programmet bruker én felles SQL-pålogging, som standard sa.',
        '<b>Rettigheter:</b> Backup, gjenoppretting og oppretting av backupmappen (xp_create_subdir) krever sysadmin. Selve importen krever skrivetilgang til VB-databasen og lesetilgang til M3.',
        '<b>Git for Windows</b> trengs bare for knappen Push til GitHub.',
        '<b>Ingen installasjon:</b> Ingen internett og ingen Excel trengs. Du kopierer mappen og starter exe-filen.',
    ])]
    s += [Spacer(1, 3 * mm)]
    s += [boks('SQL Server', 'Visma Business 20.00 støtter SQL Server 2017, 2019 og 2022. Express har en grense på 10 GB per database, og full hovedbokshistorikk kan overstige det.', ORANSJE, RODLYS)]

    s += H1('4  Fordeler')
    s += [liste([
        '<b>Enkel utrulling.</b> Én exe-fil og noen mapper, uten installasjonsprogram eller pakker å laste ned. Det passer godt på lukkede kundeservere.',
        '<b>Kan bygges på stedet.</b> build.bat fungerer med det Windows har innebygd, så en feil kan rettes og bygges direkte på migreringsserveren.',
        '<b>Rask og trygg dataflyt.</b> SqlBulkCopy med én transaksjon per steg gir høy fart, og prøvekjøringer rulles helt tilbake.',
        '<b>Lite å vedlikeholde.</b> Uten tredjepartsbiblioteker er det ingen avhengigheter som må oppdateres eller sikkerhetsvurderes.',
        '<b>Fagkunnskapen ligger i datafiler.</b> Mapping og kodeverdier kan endres uten programmering, og kan versjoneres i Git.',
        '<b>Passordet er godt beskyttet.</b> DPAPI krypterer det for Windows-brukeren, så innstillingsfilen kan ikke brukes på en annen maskin.',
    ])]

    s += H1('5  Ulemper')
    s += [liste([
        '<b>Gammel teknologi.</b> .NET Framework 4.8 og WinForms vedlikeholdes, men videreutvikles ikke. C# 5 gjør koden litt mer ordrik enn moderne C#.',
        '<b>Bare Windows.</b> Programmet kjører ikke på Mac, Linux eller som webløsning.',
        '<b>Selvbygd design.</b> NXT-utseendet er tegnet i kode og ikke hentet fra Vismas egne komponenter. Det må justeres for hånd, og høy DPI-skalering kan gi små avvik.',
        '<b>Egne lesere for JSON og Excel.</b> Det gir litt mer kode å teste enn om vi hadde brukt ferdige biblioteker.',
        '<b>Avhengig av SQL-tilgang med høye rettigheter.</b> Backup og gjenoppretting krever sysadmin, noe ikke alle kunder gir.',
        '<b>Bygget i Linux, ikke testet på Windows ennå.</b> Det meste av versjon 1.33–%s (design, faner, feilvindu, vindusstørrelse) er ikke kjørt på Windows. Enhetstestene dekker logikken, men ikke alt i skjermbildet.' % VERSJON,
    ])]

    s += H1('6  Mulig vei videre')
    s += [P('Hvis programmet en gang skal videreutvikles mer, er det mest naturlige neste steget å flytte til moderne .NET (8 eller nyere) med samme WinForms-kode.')]
    s += tabell(['', 'I dag: .NET Framework 4.8', 'Alternativ: .NET 8 eller nyere'], [
        ['Språkversjon', 'C# 5', 'Nyeste C#'],
        ['Bygging', 'csc.exe i Windows, uten internett', 'Krever .NET SDK på byggemaskinen'],
        ['På serveren', 'Ingenting å installere (4.8 finnes)', '.NET-runtime må installeres, eller pakkes med programmet (større filer)'],
        ['Høy DPI og ytelse', 'Grunnleggende', 'Bedre'],
        ['Videreutvikling fra Microsoft', 'Bare vedlikehold', 'Aktivt utviklet'],
    ], [22, 36, 42])
    return s
