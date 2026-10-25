"""Lager Utviklerveiledning.pdf. Bruker stil og hjelpefunksjoner fra lag_veiledning.py.
Kjør: python lag_utviklerveiledning.py Utviklerveiledning.pdf"""
import os, sys
HER = os.path.dirname(os.path.abspath(__file__))
_kilde = open(os.path.join(HER, 'lag_veiledning.py'), encoding='utf-8').read()
_ut = sys.argv[1]
sys.argv[1] = os.devnull  # hindrer at hjelpeskriptet bygger sin egen PDF
exec(_kilde[:_kilde.index('doc = BaseDocTemplate')])
UT = _ut

def forside(c, doc):
    c.saveState()
    c.drawImage(os.path.join(HER, 'image1.jpeg'), 0, 0, W, H)
    c.drawImage(os.path.join(HER, 'image2.png'), MARG, H - 38 * mm, 50 * mm, 50 * mm * 240 / 1400, mask='auto')
    c.setFillColor(colors.HexColor('#D8CFFF')); c.setFont('Poppins', 8.5)
    c.drawString(MARG, H - 118 * mm, 'U T V I K L E R V E I L E D N I N G')
    c.setFillColor(colors.white); c.setFont('Poppins-Light', 30)
    c.drawString(MARG, H - 132 * mm, 'Videreutvikle')
    c.drawString(MARG, H - 144 * mm, 'Konverteringsfabrikken')
    c.setFillColor(colors.HexColor('#E9E4FF')); c.setFont('Poppins-Light', 12)
    c.drawString(MARG, H - 155 * mm, 'Slik jobber du og kollegaene dine videre med programmet sammen med Claude')
    y = 62 * mm
    for etikett, verdi in [('VERSJON', '1.0'), ('DATO', '24.10.2026'), ('UTARBEIDET AV', 'Exsitec AS')]:
        c.setFillColor(colors.HexColor('#D8CFFF')); c.setFont('Poppins', 7.5); c.drawString(MARG, y, etikett)
        c.setFillColor(colors.white); c.setFont('Poppins', 9.5); c.drawString(MARG + c.stringWidth(etikett, 'Poppins', 7.5) + 6, y, verdi)
        y -= 6 * mm
    c.setFillColor(colors.HexColor('#D8CFFF')); c.setFont('Poppins-Light', 8.5); c.drawString(MARG, 30 * mm, 'Making IT work together')
    c.restoreState()

def innside(c, doc):
    c.saveState()
    c.drawImage(os.path.join(HER, 'image67.png'), MARG, H - 15 * mm, 28 * mm, 28 * mm * 240 / 1400, mask='auto')
    c.setFont('Poppins', 7.5); c.setFillColor(GRAA)
    w2 = c.stringWidth('Utviklerveiledning', 'Poppins', 7.5)
    c.drawRightString(W - MARG, H - 13.6 * mm, 'Utviklerveiledning')
    c.setFillColor(MORK); c.setFont('Poppins-Medium', 7.5)
    c.drawRightString(W - MARG - w2 - 4 * mm, H - 13.6 * mm, 'Konverteringsfabrikken   |')
    c.drawImage(os.path.join(HER, 'image68.png'), MARG, H - 17.5 * mm, W - 2 * MARG, 1.2)
    c.setStrokeColor(LINJE); c.setLineWidth(0.5); c.line(MARG, 15 * mm, W - MARG, 15 * mm)
    c.setFont('Poppins', 7.5); c.setFillColor(GRAA)
    c.drawString(MARG, 10.5 * mm, 'Konverteringsfabrikken – utviklerveiledning v1.0')
    c.drawRightString(W - MARG, 10.5 * mm, 'Side %d' % doc.page)
    c.restoreState()

doc = BaseDocTemplate(UT, pagesize=A4, title='Konverteringsfabrikken – utviklerveiledning', author='Exsitec AS',
                      subject='Videreutvikling sammen med Claude', leftMargin=MARG, rightMargin=MARG, topMargin=24 * mm, bottomMargin=22 * mm)
ramme = Frame(MARG, 22 * mm, W - 2 * MARG, H - 46 * mm, id='f', leftPadding=0, rightPadding=0, topPadding=0, bottomPadding=0)
doc.addPageTemplates([PageTemplate('forside', frames=[Frame(0, 0, W, H)], onPage=forside),
                      PageTemplate('innhold', frames=[ramme], onPage=innside)])

s = [NextPageTemplate('innhold'), PageBreak()]

# ------------------------------------------------------------------ innhold
s += [P('Innhold', 'h1'), Linje(), Spacer(1, 4 * mm)]
kap = ['Prinsippet: kunnskapen ligger i prosjektet', 'Velg arbeidsmåte', 'Oppsett A: GitHub og Claude Code (anbefalt)',
       'Oppsett B: Delt prosjekt i Claude', 'Oppsett C: Egen maskin med tilkoblet mappe', 'Slik jobber du hver gang',
       'Samarbeid med kollegaer', 'Ferdige forespørsler til Claude', 'Sikkerhet og kundedata', 'Sjekkliste']
s += [P('<font name="Poppins-Medium" color="#5112AD">%d</font>&nbsp;&nbsp;&nbsp;%s' % (i + 1, k), 'lead') for i, k in enumerate(kap)]
s += [Spacer(1, 6 * mm), boks('Kort fortalt', 'Legg prosjektet i et felles Git-repo hos Exsitec. Start hver ny økt med at Claude leser CLAUDE.md. Avslutt hver økt med at Claude oppdaterer CLAUDE.md. Da kan hvem som helst i teamet fortsette arbeidet på hvilken som helst maskin.')]

s += [PageBreak()] + H1('1  Prinsippet: kunnskapen ligger i prosjektet')
s += [P('Claude husker ikke tidligere samtaler. Hver ny økt starter blankt. Alt som skal videreføres, må derfor ligge i prosjektfilene, og ikke bare i en samtale. Konverteringsfabrikken er bygget for dette:', 'lead')]
s += tabell(['Fil eller mappe', 'Hva den husker for deg'], [
    ['CLAUDE.md', 'Utviklernotatene: arkitektur, tekniske regler (C# 5, ingen NuGet), fakta om Visma Business og M3, beslutninger, status og neste steg. Claude Code leser filen automatisk.'],
    ['README.md og Brukerveiledning.pdf', 'Hvordan programmet brukes'],
    ['src\\', 'Kildekoden'],
    ['mapping\\ og kodemapping\\', 'All fagkunnskap om hvilke M3-felt som går til hvilke Visma Business-felt'],
    ['docs\\vb_schema.json', 'SQL-navn og regler hentet fra Visma Business-dokumentasjonen, så det arbeidet ikke må gjøres på nytt'],
    ['tests\\', 'Enhetstester som viser om en endring har ødelagt noe'],
    ['docs\\brukerveiledning\\', 'Kildene til PDF-veiledningene, så de kan oppdateres sammen med programmet'],
], [30, 70])
s += [boks('Regelen', 'Det som ikke står i prosjektet, er glemt neste gang. Be derfor alltid Claude oppdatere CLAUDE.md når noe er avklart, endret eller besluttet.')]

s += H1('2  Velg arbeidsmåte')
s += [P('Det finnes tre måter å jobbe videre på. De kan kombineres. Felles for alle er at prosjektfilene er den eneste sannheten.')]
s += tabell(['', 'A: GitHub og Claude Code', 'B: Delt prosjekt i Claude', 'C: Egen maskin med mappe'], [
    ['Passer til', 'Videreutvikling av koden i team', 'Diskusjon, mapping, dokumentasjon og spørsmål', 'Én person som jobber alene'],
    ['Claude kan', 'Lese og endre filer, kjøre tester og lage en branch og pull request', 'Lese prosjektfilene og lage nye filer du laster ned', 'Lese og endre filer i mappen'],
    ['Deling', 'Alle med tilgang til repoet', 'Deles med kollegaer med tilgangsnivå', 'Bare den maskinen'],
    ['Krever', 'GitHub, Claude GitHub App, og en Claude-plass med Claude Code', 'Team- eller Enterprise-plan', 'Claude-appen på maskinen'],
    ['Historikk', 'Full, med Git', 'Ingen versjonering av filene', 'Bare hvis mappen er i Git'],
], [16, 28, 28, 28])
s += [P('<b>Anbefaling:</b> Bruk A som hovedløsning. Bruk i tillegg B for kollegaer som skal stille spørsmål om programmet eller jobbe med mapping, uten å endre koden.')]

s += [PageBreak()] + H1('3  Oppsett A: GitHub og Claude Code (anbefalt)')
s += [P('Dette gjøres én gang. Etterpå kan alle med tilgang åpne repoet i Claude Code, fra nettleseren på claude.ai/code, fra Claude-appen eller fra terminalen. Claude leser da CLAUDE.md automatisk.')]
s += [H2('Opprett repoet')]
s += [liste([
    'Opprett et <b>privat</b> repo, for eksempel <font name="Mono" size="9">konverteringsfabrikken</font>, i Exsitecs organisasjon på GitHub.',
    'Pakk ut zip-filen på din maskin, og legg innholdet i repoet. Med Git i et kommandovindu:',
], True)]
s += [kode('''cd C:\\Exsitec\\Konverteringsfabrikken
git init
git add .
git commit -m "Konverteringsfabrikken v1.0"
git branch -M main
git remote add origin https://github.com/<exsitec-org>/konverteringsfabrikken.git
git push -u origin main''')]
s += [P('Filen <font name="Mono" size="9">.gitignore</font> følger med. Den holder exe-fil, logger, nummerkart og den lokale innstillingsfilen utenfor repoet. Programmet bruker <font name="Mono" size="9">konfig\\innstillinger.eksempel.json</font> som mal når innstillingsfilen mangler.')]
s += [H2('Koble Claude til GitHub')]
s += [liste([
    'En eier (Owner) av Exsitecs Claude-organisasjon slår på GitHub-koblingen under <b>Organization settings &gt; Connectors</b>.',
    'Installer <b>Claude GitHub App</b> på repoet. En eier av GitHub-organisasjonen kan måtte godkjenne det.',
    'Hver utvikler går til <b>claude.ai/code</b>, logger inn og kobler til GitHub første gang. Første gang lager du også et skymiljø: behold standardvalgene.',
    'Gi kollegaene tilgang til repoet på GitHub, og sørg for at de har en Claude-plass som inkluderer Claude Code.',
], True)]
s += [boks('Slik fungerer en økt', 'Claude kloner repoet i et isolert skymiljø, gjør endringene, kjører testene og lager en egen branch. Du ser gjennom endringene, kommenterer direkte på linjene og oppretter en pull request når du er fornøyd. Ingenting går inn i main før det er godkjent.')]
s += [P('Programmet må bygges og testes på Windows, men skymiljøet kjører Linux. Be derfor Claude kompilere med mono og <font name="Mono" size="9">-langversion:5</font>, slik CLAUDE.md beskriver. Den endelige testen gjør du på migreringsserveren med <font name="Mono" size="9">build.bat</font> og <font name="Mono" size="9">tests\\kjor_tester.bat</font>.', 'liten')]

s += [PageBreak()] + H1('4  Oppsett B: Delt prosjekt i Claude')
s += [P('Et prosjekt i Claude samler filer og faste instruksjoner, og kan deles med kollegaer på Team- og Enterprise-planer. Hver kollega har sine egne samtaler i prosjektet, men alle bruker de samme filene og instruksjonene.')]
s += [liste([
    'Gå til <b>Projects</b> i Claude og opprett prosjektet «Konverteringsfabrikken».',
    'Legg til prosjektfilene under prosjektets kunnskap (<b>Project knowledge</b>). Velg <b>GitHub</b> og repoet fra oppsett A. Bruk <b>Sync now</b> når repoet er endret. Uten GitHub laster du opp CLAUDE.md, README.md, mappene src, mapping og kodemapping, og docs\\vb_schema.json.',
    'Lim inn instruksjonene under i prosjektets instruksjoner.',
    'Trykk <b>Share</b>, legg til kollegaer og velg <b>Can edit</b> (kan endre filer og instruksjoner) eller <b>Can view</b> (kan bruke prosjektet).',
], True)]
s += [H2('Prosjektinstruksjoner – lim inn')]
s += [kode('''Du hjelper Exsitec med å videreutvikle Konverteringsfabrikken, et C#-program
som migrerer en firmaklient fra Infor M3 til Visma Business.
Les alltid CLAUDE.md i prosjektkunnskapen før du svarer. Den beskriver
arkitektur, regler og fakta om Visma Business og M3.
Regler: C# 5 og .NET Framework 4.8, ingen NuGet-pakker, norsk tekst.
Fagendringer gjøres helst i mapping\\*.json og kodemapping\\*.csv, ikke i koden.
Lever endrede filer komplett, og si hvor i prosjektet de skal ligge.
Avslutt med forslag til oppdatering av CLAUDE.md når noe er nytt eller avklart.''')]
s += [boks('Husk', 'Filer Claude lager i et prosjekt, må lastes ned og legges inn i repoet manuelt. Samtaler i et delt prosjekt er private som standard. Del en samtale eksplisitt hvis en kollega skal se den.')]

s += H1('5  Oppsett C: Egen maskin med tilkoblet mappe')
s += [P('Slik er Konverteringsfabrikken laget. Du kobler en mappe på maskinen til Claude-appen, og Claude jobber direkte i filene der.')]
s += [liste([
    'Pakk ut zip-filen, eller hent repoet med <font name="Mono" size="9">git clone</font>, til for eksempel <font name="Mono" size="9">C:\\Exsitec\\Konverteringsfabrikken</font>.',
    'Start en ny oppgave i Claude-appen, og koble til mappen med <b>Add folder</b>.',
    'Be Claude lese CLAUDE.md før dere begynner.',
], True)]
s += [P('Ligger mappen i Git, deler du endringene med <font name="Mono" size="9">git commit</font> og <font name="Mono" size="9">git push</font> etterpå. Ellers finnes endringene bare på den maskinen.')]

s += [PageBreak()] + H1('6  Slik jobber du hver gang')
s += tabell(['Steg', 'Hva du gjør'], [
    ['1. Start', 'Åpne repoet i Claude Code, prosjektet i Claude eller den tilkoblede mappen. Hent siste versjon (git pull) hvis du jobber lokalt.'],
    ['2. Gi kontekst', 'Første melding: «Les CLAUDE.md.» Fortell hva som skal gjøres, og legg ved det Claude trenger: valideringsresultat, logg, feilfil, skjermbilde eller kundens krav.'],
    ['3. Jobb', 'La Claude gjøre endringen. Be om forklaring på det du er usikker på.'],
    ['4. Test', 'Claude kjører enhetstestene. Du kjører build.bat, tests\\kjor_tester.bat og Valider mapping mot testfirmaet på migreringsserveren.'],
    ['5. Dokumenter', '«Oppdater CLAUDE.md med det vi har avklart i dag.» Oppdater README og PDF-veiledningene hvis brukeropplevelsen er endret.'],
    ['6. Lagre', 'Gå gjennom endringene, og lag en pull request eller commit med en kort beskrivelse. Øk versjonsnummeret ved større endringer.'],
], [18, 82])
s += [boks('Gode vaner', 'Én endring per økt eller branch. Skriv hva som er avklart med kunden inn i CLAUDE.md, ikke bare i e-post. Legg gjerne ved hele feilmeldinger og loggutdrag. Claude jobber best med konkrete data.')]

s += H1('7  Samarbeid med kollegaer')
s += [liste([
    '<b>main er alltid kjørbar.</b> Alle endringer går via en branch og en pull request som en kollega ser gjennom.',
    '<b>Én branch per oppgave</b>, for eksempel <font name="Mono" size="9">priser-prdcmat</font> eller <font name="Mono" size="9">kunde-acme-mapping</font>.',
    '<b>Kundespesifikke tilpasninger:</b> Felles mapping ligger i main. Kundespesifikk kodemapping og innstillinger ligger i kundens prosjektmappe på migreringsserveren, ikke i repoet.',
    '<b>Nye erfaringer</b> fra en kundemigrering, som feil kolonnenavn, statusverdier eller Visma-regler, rettes i main og noteres i CLAUDE.md, så neste migrering får dem gratis.',
    '<b>Unngå konflikter:</b> Avtal hvem som jobber med hvilke filer. Mapping-filene er små og egner seg godt til parallelt arbeid.',
    '<b>Personlige notater</b> legges i CLAUDE.local.md. Den leses av Claude Code, men holdes utenfor Git.',
])]

s += [PageBreak()] + H1('8  Ferdige forespørsler til Claude')
s += [P('Kopier og tilpass. Start alltid med at Claude leser CLAUDE.md.')]
for tittel, tekst in [
    ('Fortsette der vi slapp', 'Les CLAUDE.md. Oppsummer status og foreslå hva vi bør gjøre nå.'),
    ('Rette valideringsfeil', 'Les CLAUDE.md. Her er resultatet av Valider mapping mot kundens M3 og Visma Business: <lim inn loggen>. Rett mapping-filene, kjør testene og oppdater CLAUDE.md med de bekreftede navnene.'),
    ('Nytt steg', 'Les CLAUDE.md. Lag et nytt steg som importerer salgspriser fra M3 OPRBAS/OPRICL til Visma Business PrDcMat. Sjekk feltnavn i docs/vb_schema.json og Visma-dokumentasjonen, legg til avstemming og oppdater brukerveiledningen.'),
    ('Feil i en kjøring', 'Les CLAUDE.md. Steget «Importer kundereskontro» ga disse feilene: <lim inn feilfil>. Finn årsaken og rett det.'),
    ('Ny versjon av Visma Business', 'Les CLAUDE.md. Kunden har Visma Business versjon X. Sjekk dokumentasjonen for endringer i tabellene vi bruker, og oppdater docs/vb_schema.json og mapping.'),
    ('Avslutte økten', 'Oppdater CLAUDE.md med det vi har gjort og avklart i dag, og hva som er neste steg.'),
]:
    s += [KeepTogether([P('<font name="Poppins-Medium" color="#5112AD">%s</font>' % tittel), kode(tekst)])]

s += H1('9  Sikkerhet og kundedata')
s += [liste([
    '<b>Ingen kundedata i repoet eller i Claude-prosjektet:</b> loggfiler, feilfiler og nummerkart kan inneholde kundedata. .gitignore holder dem utenfor Git.',
    '<b>Ingen passord i filer:</b> Bruk Windows-pålogging (Integrated Security) i tilkoblingsstrengene.',
    '<b>Anonymiser før deling:</b> Fjern navn og beløp fra logg og feilfiler før du limer dem inn hos Claude, når det er mulig. Ofte holder det med feilmeldingen og kolonnenavnene.',
    '<b>Følg Exsitecs retningslinjer</b> og kundens databehandleravtale for hva som kan deles med verktøy som Claude.',
    '<b>Repoet skal være privat</b>, og tilgangen gis bare til dem som trenger den.',
])]

s += H1('10  Sjekkliste')
s += [avkrysning([
    'Repoet er opprettet privat i Exsitecs GitHub-organisasjon, og koden er lastet opp.',
    'GitHub-koblingen er slått på i Claude, og Claude GitHub App er installert på repoet.',
    'Kollegaene har tilgang til repoet og en Claude-plass med Claude Code.',
    'Claude-prosjektet «Konverteringsfabrikken» er opprettet med instruksjoner og prosjektfiler, og delt med teamet.',
    'Alle vet at en økt starter med «Les CLAUDE.md» og avsluttes med en oppdatering av CLAUDE.md.',
    'Testmiljøet på migreringsserveren kan bygge (build.bat) og teste (kjor_tester.bat).',
])]
s += [Spacer(1, 6 * mm), P('Kilder: Claude Help Center – «Manage project visibility and sharing» og «Use the GitHub integration». Claude Code Docs – «How Claude remembers your project» og «Get started with Claude Code in the cloud». Funksjonene kan endre seg. Sjekk support.claude.com ved tvil.', 'liten')]

doc.build(s)
print('ok', UT)
