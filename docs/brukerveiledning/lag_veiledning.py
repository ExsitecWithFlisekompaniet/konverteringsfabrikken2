import os, sys
from reportlab.lib.pagesizes import A4
from reportlab.lib.units import mm
from reportlab.lib import colors
from reportlab.lib.styles import ParagraphStyle
from reportlab.lib.enums import TA_LEFT
from reportlab.pdfbase import pdfmetrics
from reportlab.pdfbase.ttfonts import TTFont
from reportlab.platypus import (BaseDocTemplate, PageTemplate, Frame, Paragraph, Spacer, Table, TableStyle,
                                Image, PageBreak, KeepTogether, NextPageTemplate, ListFlowable, ListItem, CondPageBreak)

HER = os.path.dirname(os.path.abspath(__file__))
UT = sys.argv[1]

# Versjonsnummeret leses fra programmet (src\\Versjon.cs), så veiledningen alltid har samme versjon som programmet
import re as _re
VERSJON = _re.search(r'Nummer\s*=\s*"([^"]+)"', open(os.path.join(HER, '..', '..', 'src', 'Versjon.cs'), encoding='utf-8').read()).group(1)

G = '/usr/share/fonts/truetype/google-fonts/'
C = '/usr/share/fonts/truetype/crosextra/'
pdfmetrics.registerFont(TTFont('Poppins', G + 'Poppins-Regular.ttf'))
pdfmetrics.registerFont(TTFont('Poppins-Light', G + 'Poppins-Light.ttf'))
pdfmetrics.registerFont(TTFont('Poppins-Medium', G + 'Poppins-Medium.ttf'))
pdfmetrics.registerFont(TTFont('Poppins-Bold', G + 'Poppins-Bold.ttf'))
pdfmetrics.registerFont(TTFont('Carlito', C + 'Carlito-Regular.ttf'))
pdfmetrics.registerFont(TTFont('Carlito-Bold', C + 'Carlito-Bold.ttf'))
pdfmetrics.registerFont(TTFont('Carlito-Italic', C + 'Carlito-Italic.ttf'))
pdfmetrics.registerFont(TTFont('DejaVu', '/usr/share/fonts/truetype/dejavu/DejaVuSans.ttf'))
pdfmetrics.registerFont(TTFont('Mono', '/usr/share/fonts/truetype/liberation/LiberationMono-Regular.ttf'))
from reportlab.pdfbase.pdfmetrics import registerFontFamily
registerFontFamily('Carlito', normal='Carlito', bold='Carlito-Bold', italic='Carlito-Italic', boldItalic='Carlito-Bold')

LILLA = colors.HexColor('#5112AD'); FIOLETT = colors.HexColor('#7B4CE8'); LYS = colors.HexColor('#EFEAFE')
LINJE = colors.HexColor('#D8CFFF'); MORK = colors.HexColor('#0E0E1E'); TEKST = colors.HexColor('#3A3A4A')
GRAA = colors.HexColor('#6B6B80'); ORANSJE = colors.HexColor('#E85D04'); RODLYS = colors.HexColor('#FFF1E8')

W, H = A4
MARG = 20 * mm

st = {
    'h1': ParagraphStyle('h1', fontName='Poppins-Light', fontSize=22, leading=28, textColor=MORK, spaceBefore=0, spaceAfter=2 * mm),
    'h2': ParagraphStyle('h2', fontName='Poppins', fontSize=13, leading=17, textColor=LILLA, spaceBefore=5 * mm, spaceAfter=2 * mm),
    'p': ParagraphStyle('p', fontName='Carlito', fontSize=10.5, leading=14.5, textColor=TEKST, spaceAfter=2.2 * mm),
    'lead': ParagraphStyle('lead', fontName='Carlito', fontSize=12, leading=16.5, textColor=MORK, spaceAfter=3 * mm),
    'celle': ParagraphStyle('celle', fontName='Carlito', fontSize=9.5, leading=12.5, textColor=TEKST),
    'cellefet': ParagraphStyle('cellefet', fontName='Carlito-Bold', fontSize=9.5, leading=12.5, textColor=MORK),
    'hode': ParagraphStyle('hode', fontName='Poppins', fontSize=8.5, leading=11, textColor=colors.white),
    'boks': ParagraphStyle('boks', fontName='Carlito', fontSize=10.5, leading=14.5, textColor=TEKST),
    'kode': ParagraphStyle('kode', fontName='Mono', fontSize=8.3, leading=11, textColor=LILLA, backColor=colors.HexColor('#F7F5FF'),
                           borderPadding=(5, 6, 5, 6), spaceBefore=1.5 * mm, spaceAfter=3.5 * mm, leftIndent=6, rightIndent=6),
    'liten': ParagraphStyle('liten', fontName='Carlito', fontSize=9, leading=12, textColor=GRAA),
}

def P(t, s='p'): return Paragraph(t, st[s])
def H1(t): return [CondPageBreak(60 * mm), P(t, 'h1'), Linje(), Spacer(1, 4 * mm)]
def H2(t): return P(t, 'h2')

class Linje(Table):
    def __init__(self):
        Table.__init__(self, [['']], colWidths=[W - 2 * MARG], rowHeights=[1])
        self.setStyle(TableStyle([('LINEBELOW', (0, 0), (-1, -1), 1.2, FIOLETT), ('BOTTOMPADDING', (0, 0), (-1, -1), 0)]))

def boks(tittel, tekst, farge=FIOLETT, bakgrunn=LYS):
    innhold = Paragraph('<font name="Poppins-Medium" color="%s">%s</font>&nbsp;&nbsp;%s' % (farge.hexval().replace('0x', '#'), tittel, tekst), st['boks'])
    t = Table([[innhold]], colWidths=[W - 2 * MARG])
    t.setStyle(TableStyle([('BACKGROUND', (0, 0), (-1, -1), bakgrunn), ('LINEBEFORE', (0, 0), (0, -1), 3, farge),
                           ('LEFTPADDING', (0, 0), (-1, -1), 10), ('RIGHTPADDING', (0, 0), (-1, -1), 10),
                           ('TOPPADDING', (0, 0), (-1, -1), 7), ('BOTTOMPADDING', (0, 0), (-1, -1), 8)]))
    return KeepTogether([Spacer(1, 1.5 * mm), t, Spacer(1, 3 * mm)])

def tabell(hode, rader, bredder, fet_forste=True):
    total = W - 2 * MARG
    cw = [total * b / sum(bredder) for b in bredder]
    data = [[Paragraph(h, st['hode']) for h in hode]]
    for r in rader:
        data.append([Paragraph(str(c), st['cellefet'] if (i == 0 and fet_forste) else st['celle']) for i, c in enumerate(r)])
    t = Table(data, colWidths=cw, repeatRows=1)
    stil = [('BACKGROUND', (0, 0), (-1, 0), LILLA), ('VALIGN', (0, 0), (-1, -1), 'TOP'),
            ('GRID', (0, 0), (-1, -1), 0.5, LINJE), ('TOPPADDING', (0, 0), (-1, -1), 4), ('BOTTOMPADDING', (0, 0), (-1, -1), 5),
            ('LEFTPADDING', (0, 0), (-1, -1), 6), ('RIGHTPADDING', (0, 0), (-1, -1), 6)]
    for i in range(2, len(data), 2): stil.append(('BACKGROUND', (0, i), (-1, i), colors.HexColor('#F7F5FF')))
    t.setStyle(TableStyle(stil))
    return [t, Spacer(1, 3.5 * mm)]

def liste(punkter, nummerert=False):
    items = [ListItem(P(p), leftIndent=14) for p in punkter]
    if nummerert:
        return ListFlowable(items, bulletType='1', bulletFontName='Poppins-Medium', bulletFontSize=9.5, bulletColor=LILLA, leftIndent=16, spaceAfter=2 * mm)
    return ListFlowable(items, bulletType='bullet', start='•', bulletColor=FIOLETT, bulletFontSize=10, leftIndent=14, spaceAfter=2 * mm)

def avkrysning(punkter):
    rader = [[Paragraph('<font name="DejaVu" size="12" color="#7B4CE8">☐</font>', st['celle']), P(p, 'celle')] for p in punkter]
    t = Table(rader, colWidths=[9 * mm, W - 2 * MARG - 9 * mm])
    t.setStyle(TableStyle([('VALIGN', (0, 0), (-1, -1), 'TOP'), ('LINEBELOW', (0, 0), (-1, -1), 0.4, LINJE),
                           ('TOPPADDING', (0, 0), (-1, -1), 4), ('BOTTOMPADDING', (0, 0), (-1, -1), 5)]))
    return t

def kode(t): return Paragraph(t.replace('&', '&amp;').replace('<', '&lt;').replace('>', '&gt;').replace('\n', '<br/>').replace('  ', '&nbsp;&nbsp;'), st['kode'])

# ------------------------------------------------------------------ sidemaler

def forside(c, doc):
    c.saveState()
    c.drawImage(os.path.join(HER, 'image1.jpeg'), 0, 0, W, H)
    c.drawImage(os.path.join(HER, 'image2.png'), MARG, H - 38 * mm, 50 * mm, 50 * mm * 240 / 1400, mask='auto')
    c.setFillColor(colors.HexColor('#D8CFFF')); c.setFont('Poppins', 8.5)
    c.drawString(MARG, H - 118 * mm, 'B R U K E R V E I L E D N I N G')
    c.setFillColor(colors.white); c.setFont('Poppins-Light', 34)
    c.drawString(MARG, H - 133 * mm, 'Konverteringsfabrikken')
    c.setFillColor(colors.HexColor('#E9E4FF')); c.setFont('Poppins-Light', 12.5)
    c.drawString(MARG, H - 143 * mm, 'Migrering av firmaklient fra M3 til Visma Business')
    y = 62 * mm
    for etikett, verdi in [('VERSJON', VERSJON), ('DATO', '25.10.2026'), ('UTARBEIDET AV', 'Exsitec AS')]:
        c.setFillColor(colors.HexColor('#D8CFFF')); c.setFont('Poppins', 7.5); c.drawString(MARG, y, etikett)
        c.setFillColor(colors.white); c.setFont('Poppins', 9.5); c.drawString(MARG + c.stringWidth(etikett, 'Poppins', 7.5) + 6, y, verdi)
        y -= 6 * mm
    c.setFillColor(colors.HexColor('#D8CFFF')); c.setFont('Poppins-Light', 8.5); c.drawString(MARG, 30 * mm, 'Making IT work together')
    c.restoreState()

def innside(c, doc):
    c.saveState()
    c.drawImage(os.path.join(HER, 'image67.png'), MARG, H - 15 * mm, 28 * mm, 28 * mm * 240 / 1400, mask='auto')
    c.setFont('Poppins-Medium', 7.5); c.setFillColor(MORK)
    tekst2 = 'Brukerveiledning'
    c.setFont('Poppins', 7.5); c.setFillColor(GRAA)
    w2 = c.stringWidth(tekst2, 'Poppins', 7.5)
    c.drawRightString(W - MARG, H - 13.6 * mm, tekst2)
    c.setFillColor(MORK); c.setFont('Poppins-Medium', 7.5)
    c.drawRightString(W - MARG - w2 - 4 * mm, H - 13.6 * mm, 'Konverteringsfabrikken   |')
    c.drawImage(os.path.join(HER, 'image68.png'), MARG, H - 17.5 * mm, W - 2 * MARG, 1.2)
    c.setStrokeColor(LINJE); c.setLineWidth(0.5); c.line(MARG, 15 * mm, W - MARG, 15 * mm)
    c.setFont('Poppins', 7.5); c.setFillColor(GRAA)
    c.drawString(MARG, 10.5 * mm, 'Konverteringsfabrikken – brukerveiledning v' + VERSJON)
    c.drawRightString(W - MARG, 10.5 * mm, 'Side %d' % doc.page)
    c.restoreState()

doc = BaseDocTemplate(UT, pagesize=A4, title='Konverteringsfabrikken – brukerveiledning', author='Exsitec AS',
                      subject='Migrering fra M3 til Visma Business', leftMargin=MARG, rightMargin=MARG, topMargin=24 * mm, bottomMargin=22 * mm)
ramme = Frame(MARG, 22 * mm, W - 2 * MARG, H - 46 * mm, id='f', leftPadding=0, rightPadding=0, topPadding=0, bottomPadding=0)
doc.addPageTemplates([PageTemplate('forside', frames=[Frame(0, 0, W, H)], onPage=forside),
                      PageTemplate('innhold', frames=[ramme], onPage=innside)])

s = [NextPageTemplate('innhold'), PageBreak()]

# ------------------------------------------------------------------ innhold
s += [P('Innhold', 'h1'), Linje(), Spacer(1, 4 * mm)]
kap = ['Om Konverteringsfabrikken', 'Før du starter', 'Installere og starte', 'Vinduet', 'Innstillinger',
       'Arbeidsflyt steg for steg', 'Prøvekjøring og skarp kjøring', 'Avstemming', 'Etter importen i Visma Business',
       'Logg og feilfiler', 'Tilpasse mapping', 'Arkivere en testet versjon på GitHub', 'Feilsøking', 'Sjekkliste før go-live']
s += [P('<font name="Poppins-Medium" color="#5112AD">%d</font>&nbsp;&nbsp;&nbsp;%s' % (i + 1, k), 'lead') for i, k in enumerate(kap)]
s += [Spacer(1, 6 * mm), boks('Viktig', 'Ta alltid backup av Visma Business-databasen før skarp kjøring, og kjør hele løpet i et testfirma før produksjon. Programmet skriver direkte i databasen.', ORANSJE, RODLYS)]

s += [PageBreak()] + H1('1  Om Konverteringsfabrikken')
s += [P('Konverteringsfabrikken flytter én firmaklient fra M3 til en tom Visma Business-database. Programmet leser direkte fra M3-databasen på SQL Server og skriver direkte i Visma Business-tabellene. Hver del av migreringen har sin egen knapp, så du kan kjøre, kontrollere og gjenta del for del.', 'lead')]
s += [H2('Hva som flyttes')]
s += tabell(['Knapp', 'Fra M3', 'Til Visma Business', 'Merknad'], [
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
s += [H2('Hva som ikke flyttes')]
s += [liste(['Priser og kostpriser. Salgspriser ligger i Visma Business-tabellen PrDcMat og kostpris i StcBal.',
             'Rabatter og tekstlinjer på ordre.',
             'Eksakt utlikning i reskontro. Linjer med samme kunde eller leverandør og fakturanummer regnes som én post.',
             'Brukere, rettigheter, formularer, dokumenter og integrasjoner.'])]

s += H1('2  Før du starter')
s += [P('Dette må være på plass før første kjøring:')]
s += [avkrysning([
    '<b>Server:</b> Windows med .NET Framework 4.8 (standard på Windows Server 2016 og nyere).',
    '<b>Databasetilgang:</b> Lesetilgang til M3-databasen, og skrivetilgang til Visma Business-firmadatabasen. Til backup kreves rettigheten til å ta backup.',
    '<b>Tom firmadatabase:</b> Firmaet er opprettet i Visma Business, og databasen har ingen transaksjoner.',
    '<b>Grunnoppsett i Visma Business:</b> Valuta, land, enheter, avgiftskoder, betalingsbetingelser og regnskapsperioder er satt opp.',
    '<b>Kontonr-serie (AcInt):</b> Intervallene for kunder og leverandører er satt, og nummerseriene i innstillingene ligger inne i dem.',
    '<b>Kodemapping:</b> Filene i mappen <i>kodemapping</i> er fylt ut, slik at M3-koder oversettes til numrene i Visma Business.',
    '<b>Backup:</b> Det finnes backup av den tomme Visma Business-databasen.',
    '<b>Avklaringer:</b> Det er avklart med kunden hvilken divisjon og fra hvilket år hovedboken skal hentes.',
])]

s += [PageBreak()] + H1('3  Installere og starte')
s += [liste(['Pakk ut zip-filen til en mappe på migreringsserveren, for eksempel <font name="Mono" size="9">C:\\Exsitec\\Konverteringsfabrikken</font>.',
             'Start <b>Konverteringsfabrikken.exe</b>.',
             'Starter ikke programmet, bygger du det selv: dobbeltklikk <b>build.bat</b>. Det bruker kompilatoren som følger med Windows, og krever verken Visual Studio eller internett.'], True)]
s += [H2('Mappene')]
s += tabell(['Mappe eller fil', 'Innhold'], [
    ['konfig\\innstillinger.json', 'SQL-instans, databaser, SQL-login og kryptert passord, firma, divisjon, fra-år, batchstørrelse, timeout og nummerserier'],
    ['mapping\\', 'Én fil per steg (knapp), og avstemming.json med kontrollene'],
    ['kodemapping\\', 'Oversetting av koder (M3;Visma Business) og nummerkartene som lages under kjøring'],
    ['logg\\', 'Logg for hver økt, og CSV-filer med rader som feilet'],
    ['src\\', 'Kildekode'],
    ['Brukerveiledning.pdf', 'Dette dokumentet. Åpnes med knappen Brukerveiledning (PDF) i programmet.'],
], [32, 68])

s += [PageBreak()] + H1('4  Vinduet')
img = Image(os.path.join(HER, 'vindu_merket.png'), width=W - 2 * MARG, height=(W - 2 * MARG) * 833 / 1272)
s += [img, Spacer(1, 4 * mm)]
s += tabell(['Nr', 'Del', 'Funksjon'], [
    ['1', 'Versjon og GitHub-status', 'Programmets versjonsnummer, og om akkurat denne versjonen er pushet til GitHub: «pushet til GitHub», «ikke pushet til GitHub» eller «endret etter push».'],
    ['2', 'Tilkobling og utvalg', 'SQL-instans, SQL-login og passord (felles for M3 og Visma Business), M3-database og -skjema, VB-database, firma (CONO), divisjon (DIVI) og første år for hovedboken.'],
    ['3', 'Verktøyknapper', 'Test tilkoblinger, Lagre innstillinger, Valider mapping, Last mapping på nytt, Ta backup av VB-databasen, Gjenopprett VB-databasen og Åpne mappe (åpner programmappen med logg, mapping og kodemapping).'],
    ['4', 'Prøvekjøring', 'Når den er krysset av, rulles alt tilbake etter kjøring. Uten kryss lagres data, og teksten blir rød.'],
    ['5', 'Databasetriggere', 'Om triggerne i Visma Business-databasen skal kjøres under import. Standard er av.'],
    ['6', 'Brukerveiledning (PDF)', 'Åpner dette dokumentet.'],
    ['7', 'Push til GitHub', 'Arkiverer en testet versjon av programmet i GitHub-repoet. Se kapittel 12.'],
    ['8', 'Dagens sitat', 'Et nytt sitat fra en kjent person hver gang programmet startes. Sitatene ligger i konfig\\sitater.txt, og du kan legge til egne.'],
    ['9', 'Stegknapper', 'Én knapp per del, gruppert og i rekkefølge. Den første avkrysningsboksen slår steget av og på: bare avkryssede steg kjøres med Kjør alle aktive steg. Den andre, Fil/SQL, velger om steget henter data fra M3 (avkrysset) eller fra en CSV- eller Excel-fil (uten kryss). Se kapittel 6. Hold musen over en knapp for å se beskrivelse, måltabell og kilde.'],
    ['10', 'Forhåndsvis', 'Viser de første 200 radene slik de blir i Visma Business. Ingenting skrives.'],
    ['11', 'Status', 'Resultatet av siste kjøring: antall skrevet og feil. Blått betyr prøvekjøring, grønt betyr lagret, oransje betyr feil og rødt betyr at steget feilet.'],
    ['12', 'Kjør alle, Avstem og Stopp', 'Kjører alle aktive steg i rekkefølge, sammenligner M3 med Visma Business, eller stopper pågående kjøring.'],
    ['13', 'Aktivitetsvinduet', 'Alt som skjer, med klokkeslett. Det samme skrives til en fil i mappen logg. Kopier feil og mangler herfra og lim dem inn til Claude når noe skal rettes. Vinduet ser ut som en TV fra 1960-tallet. Klikk på KANAL-knappen for å slå på blafring og et «Teknisk feil»-bilde omtrent hvert 30. sekund (klikk på bildet for å fjerne det), og klikk igjen for å slå det av. Det er av når programmet starter.'],
], [6, 22, 72])

s += H1('5  Innstillinger')
s += [P('Fyll inn feltene øverst i vinduet og trykk <b>Lagre innstillinger</b>. Innstillingene lagres i <font name="Mono" size="9">konfig\\innstillinger.json</font>.')]
s += tabell(['Felt', 'Forklaring', 'Eksempel'], [
    ['SQL-instans', 'SQL Server-instansen der både M3- og Visma Business-databasen ligger', 'localhost eller SERVER\\INSTANS'],
    ['SQL-login', 'SQL Server-pålogging som brukes mot begge databasene', 'sa'],
    ['Passord', 'Passordet til SQL-login. Vises skjult, og lagres kryptert for innlogget Windows-bruker.', '–'],
    ['M3-database', 'Databasen med M3-tabellene', 'M3BE'],
    ['VB-database', 'Den tomme firmadatabasen i Visma Business', 'F0001'],
    ['M3-skjema', 'Skjemaet M3-tabellene ligger i', 'MVXJDTA'],
    ['Firma (CONO)', 'M3-firmanummer', '100'],
    ['Divisjon (DIVI)', 'M3-divisjon for regnskap og ordre', 'AAA'],
    ['Hovedbok fra år', 'Første år som hentes for hovedbok og reskontro', '2015'],
], [24, 40, 36])
s += [boks('Passord', 'Passordet lagres kryptert med Windows (DPAPI) og kan bare leses av samme Windows-bruker på samme maskin. Logger du på som en annen bruker, må passordet skrives inn på nytt.')]
s += [H2('Innstillinger som bare finnes i filen')]
s += tabell(['Innstilling', 'Forklaring'], [
    ['Batchstorrelse', 'Antall rader som skrives om gangen. Standard 5000.'],
    ['KommandoTimeoutSek', 'Hvor lenge en spørring får kjøre før den avbrytes. Standard 3600 sekunder. Øk den for svært store hovedbøker.'],
    ['BackupMappe', 'Mappen på SQL-serveren der backup lagres. Den opprettes automatisk hvis den mangler. La den stå tom for å bruke SQL Servers standard backupmappe.'],
    ['Nummerserier', 'Startnummer for nye kunde-, leverandør-, lager- og ordrenumre. Se kapittel 11.'],
    ['StegKilder', 'Om hvert steg henter fra M3 eller fra fil, og hvilken fil. Settes med avkrysningsboksen Fil/SQL i vinduet. Se kapittel 6.'],
], [28, 72])

s += [PageBreak()] + H1('6  Arbeidsflyt steg for steg')
s += [P('Følg denne rekkefølgen. Gjør hele løpet i et testfirma først, og gjenta det i produksjon når testen er godkjent.', 'lead')]
s += [liste([
    '<b>Ta backup av VB-databasen.</b> Gir et punkt å gå tilbake til.',
    '<b>Test tilkoblinger.</b> Loggen skal vise OK for både M3 og Visma Business, og antall kunder i firmaet.',
    '<b>Valider mapping.</b> Programmet sjekker at alle tabeller og kolonner finnes i begge databasene, og at kodemapping-filene er på plass. Rett alt som meldes som FEIL, og trykk <b>Last mapping på nytt</b>.',
    '<b>Forhåndsvis</b> hvert steg. Se gjennom kolonnen _Feil og kontroller at verdiene ser riktige ut.',
    '<b>Prøvekjør</b> hvert steg med Prøvekjøring krysset av. Du får antall rader og feil uten at noe lagres.',
    '<b>Kjør skarpt i rekkefølge.</b> Fjern krysset for Prøvekjøring og kjør stegene ovenfra og ned, eller bruk <b>Kjør alle aktive steg</b>. Bekreft når programmet spør.',
    '<b>Avstem M3 mot Visma Business.</b> Alle kontrollpunkter skal vise OK. Se kapittel 8.',
    '<b>Regenerer saldoer i Visma Business.</b> Se kapittel 9.',
    '<b>Kontroller i Visma Business.</b> Kontroller saldobalanse per år, åpne poster, ordre og lager, og få kunden til å godkjenne.',
], True)]
s += [H2('Velge hvilke steg som kjøres')]
s += [P('Foran hver stegknapp er det en avkrysningsboks. Fjern krysset for steg som ikke skal være med for denne kunden, for eksempel innkjøpsordre. Steget blir grått og hoppes over i <b>Kjør alle aktive steg</b>. Valget lagres i mapping-filen for steget og huskes til neste gang.')]
s += [H2('Hente data fra fil i stedet for M3')]
s += [P('Avkrysningsboksen <b>Fil/SQL</b> foran hver stegknapp velger hvor steget henter data fra. Avkrysset (standard) leses M3 med SQL. Uten kryss leses en CSV- eller Excel-fil, for eksempel et uttrekk kunden har laget, eller en fil som er rettet for hånd.')]
s += [liste([
    'Fjern krysset for <b>Fil/SQL</b>. Et filvindu åpnes.',
    'Velg filen (.csv, .txt eller .xlsx). Forrige fil for steget er valgt på forhånd.',
    'Statusfeltet til høyre viser filnavnet. Valget og filen lagres i <font name="Mono" size="9">konfig\\innstillinger.json</font> og huskes til neste gang.',
    'Kryss av igjen for å gå tilbake til M3. Filen huskes, så den foreslås hvis du fjerner krysset på nytt. Slik bytter du også til en annen fil.',
], True)]
s += tabell(['Krav til filen', 'Forklaring'], [
    ['Overskrifter', 'Første rad er overskrifter, og de må hete som M3-kolonnene i mapping-filen for steget (for eksempel OKCUNO, OKCUNM). Store og små bokstaver spiller ingen rolle. Ekstra kolonner ignoreres.'],
    ['CSV', 'Semikolon, komma eller tabulator, oppdages automatisk. Tekst med skilletegn eller linjeskift settes i anførselstegn. UTF-8 eller ANSI (Windows-1252), som Excel lagrer.'],
    ['Excel', 'Bare .xlsx. Første ark leses. Formler gir verdien som sist ble beregnet i Excel. Lagre det gamle .xls-formatet som .xlsx.'],
    ['Verdier', 'Leses som tekst og går gjennom de samme transformasjonene og kodemappingene som data fra M3. Datoer skal være tall på formen yyyymmdd, som i M3.'],
    ['Store filer', 'Filen leses rad for rad, så også svært store uttrekk, for eksempel hele hovedboken, kan importeres. Excel har en grense på drøyt 1 million rader per ark; bruk CSV for større uttrekk.'],
    ['Avstemming', 'Avstem M3 mot Visma Business sammenligner med filen for steg som er importert fra fil. Se kapittel 8.'],
    ['Utvalg', 'Hele filen importeres. Filteret i KildeSql (firma, divisjon, år, status) gjelder ikke, og radene leses i filens rekkefølge.'],
], [22, 78])
s += [boks('Lukk filen i Excel', 'Er filen åpen i Excel, kan den være låst. Lagre og lukk den før du forhåndsviser eller kjører steget. Forhåndsvis, Valider mapping og prøvekjøring virker på samme måte som med M3.')]
s += [boks('Rekkefølgen betyr noe', 'Kunder og leverandører må kjøres skarpt før ordre og reskontro. Lagre må kjøres skarpt før lagerbeholdning og ordrelinjer. Grunnen er at senere steg bruker nummerkartene som lages i de første stegene.')]

s += H1('7  Prøvekjøring og skarp kjøring')
s += [liste([
    '<b>Én transaksjon per steg.</b> Hvert steg kjøres i én databasetransaksjon. Feiler noe, eller du trykker <b>Stopp</b>, rulles hele steget tilbake og ingenting er lagret.',
    '<b>Prøvekjøring</b> skriver alt og ruller tilbake til slutt. Nummerkartene lagres ikke.',
    '<b>Skarp kjøring</b> ber deg bekrefte og viser hvilken database som skrives til.',
    '<b>Rader med feil</b> hoppes over og skrives til en CSV-fil i mappen logg. Resten av steget lagres. Statusen viser antall feil i oransje.',
    '<b>Grunndata og ordre</b> hopper over rader som finnes fra før, for eksempel samme kundenummer. Du kan kjøre dem på nytt for å få med rader som feilet.',
    '<b>Hovedbok og reskontro</b> kjøres bare når måltabellen er tom. Det hindrer dobbel import av historikk. Må de kjøres på nytt, gjenoppretter du backup og sletter nummerkartene.',
])]

s += [H2('Gjenopprette VB-databasen fra backup')]
s += [P('Med <b>Gjenopprett VB-databasen</b> setter du Visma Business-databasen tilbake til en tidligere backup, for eksempel den tomme databasen før en skarp kjøring som må gjøres om.')]
s += [liste([
    'Trykk <b>Gjenopprett VB-databasen</b>. Et filvindu åpnes i backupmappen.',
    'Velg backupfilen. Navnet viser database, dato og klokkeslett, for eksempel <font name="Mono" size="9">F0001_20261025___095756.bak</font>.',
    'Kontroller i bekreftelsesvinduet når backupen er tatt, hvilken database den er tatt av, og hvilken database som overskrives.',
    'La <b>Ta backup av nåværende database først</b> stå avkrysset hvis du vil kunne angre.',
    'Skriv databasenavnet for å bekrefte, og trykk <b>Gjenopprett</b>.',
], True)]
s += [Image(os.path.join(HER, 'gjenopprett.png'), width=100 * mm, height=100 * mm * 345 / 580), Spacer(1, 3 * mm)]
s += [boks('Overskriver databasen', 'Alle som er koblet til databasen, også brukere i Visma Business, kobles fra med en gang, og arbeid som ikke er lagret rulles tilbake. Hele databasen erstattes med innholdet i backupen. Avtal tidspunktet med kunden hvis databasen er i bruk.', ORANSJE, RODLYS)]

s += [PageBreak()] + H1('8  Avstemming')
s += [P('Trykk <b>Avstem M3 mot Visma Business</b>. Et vindu viser hvert kontrollpunkt med kilden (M3 eller fil), verdien i kilden, verdien i Visma Business og differansen (Visma Business minus kilden). Status er OK når differansen er innenfor toleransen, og AVVIK ellers. Trykk <b>Eksporter CSV</b> for å legge resultatet ved migreringsdokumentasjonen.')]
s += tabell(['Kontroll', 'Hva sammenlignes'], [
    ['Antall kunder, leverandører og artikler', 'Antall i M3 mot antall i Visma Business'],
    ['Lagerbeholdning', 'Sum antall på lager'],
    ['Hovedbok per år', 'Antall posteringer og sum debet per regnskapsår'],
    ['Hovedbok per konto', 'Saldo per konto for hele den importerte perioden'],
    ['Kundereskontro og leverandørreskontro', 'Saldo, og sum åpne poster for kunder'],
    ['Åpne ordrelinjer', 'Sum restantall for kundeordre og innkjøp'],
], [38, 62])
s += [H2('Avstemming mot fil')]
s += [P('Er et steg importert fra fil (Fil/SQL uten kryss), avstemmes kontrollene for det steget mot filen i stedet for mot M3. Kolonnen <b>Kilde</b> viser «M3» eller filnavnet. Programmet summerer filen på samme måte som spørringen i M3, for eksempel antall rader, sum beløp per år eller saldo per konto. Hvilken kolonne i filen som brukes, står i <font name="Mono" size="9">mapping\\avstemming.json</font> (Steg, FilVerdi og FilNokkel).')]
s += [P('Står det <b>IKKE KONTROLLERT</b>, er steget importert fra fil, men kontrollen vet ikke hvilken kolonne i filen den skal summere. Legg til FilVerdi for kontrollen. <b>Valider mapping</b> sjekker også at kolonnene som avstemmingen bruker, finnes i filen.')]
s += [boks('Revisor', 'Avstemmingen, loggfilen og eventuelle feilfiler er dokumentasjonen på at migreringen er fullstendig og korrekt. Ta vare på dem sammen med kundens godkjenning.')]

s += H1('9  Etter importen i Visma Business')
s += [P('Konverteringsfabrikken skriver transaksjonene direkte i tabellene. Saldotabellene i Visma Business (AcBal, CustCurBal og SupCurBal) bygges derfor ikke automatisk. Gjør dette i Visma Business:')]
s += [liste([
    'Kjør <b>Regenerer regnskapssaldoer</b> (behandling 196) fra første importerte år og periode. Behandlingen krever systemadministrator.',
    'Kjør <b>Regenerer lagersaldoer</b> (behandling 244).',
    'Ta ut saldobalanse per år, og sammenlign med M3.',
    'Kontroller åpne poster i kunde- og leverandørreskontro mot M3 per overgangsdato.',
    'Kontroller noen ordre og artikler stikkprøvevis sammen med kunden.',
], True)]

s += [PageBreak()] + H1('10  Logg og feilfiler')
s += [P('Hver økt får en loggfil i mappen <i>logg</i> med navnet KF_dato_klokkeslett.log. Rader som feiler, skrives til feil_steg_dato_klokkeslett.csv. Filene åpnes i Excel og har disse kolonnene:')]
s += tabell(['Kolonne', 'Innhold'], [
    ['Nokkel', 'Nøkkelen til raden i Visma Business, for eksempel kundenummer'],
    ['Feil', 'Hva som var galt, for eksempel en kode som mangler i kodemappingen'],
    ['Kilderad', 'Alle verdiene fra M3-raden'],
], [20, 80])
s += [P('Rett årsaken, enten i kodemappingen eller i M3. Kjør deretter steget på nytt. For grunndata og ordre hoppes rader som allerede er lagret, over.')]

s += H1('11  Tilpasse mapping')
s += [P('Hvert steg er en JSON-fil i mappen <i>mapping</i>. Knappene lages automatisk fra filene. Etter en endring trykker du <b>Last mapping på nytt</b> og <b>Valider mapping</b>.')]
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
    ['KildeSql', 'SQL mot M3. {M3} byttes med skjemaet. @CONO, @DIVI og @FROMYEAR fylles inn fra innstillingene.'],
    ['MaalTabell, Nokkel', 'Tabellen i Visma Business, og kolonnene som identifiserer en rad'],
    ['Modus', 'hoppOverEksisterende (standard) eller insert'],
    ['KunHvisTom', 'true = steget kjøres bare mot en tom tabell'],
    ['Aktiv', 'false = knappen vises grå og hoppes over i Kjør alle. Settes enklest med avkrysningsboksen foran steget i vinduet.'],
    ['Kolonner', 'Maal (VB-kolonne), og enten Kilde (M3-kolonne), Konstant eller Sekvens ("max" = fortsett fra høyeste). Transform er valgfri.'],
], [24, 76])
s += [CondPageBreak(70 * mm), H2('Transformasjoner')]
s += tabell(['Transform', 'Virkning'], [
    ['trim, upper, lower', 'Tekstbehandling'],
    ['int, long, decimal', 'Gjør om til tall. Tom verdi blir 0.'],
    ['date, year, month', 'Dato som tall yyyymmdd, eller år eller måned fra en slik dato'],
    ['negate, abs, positiv', 'Snur fortegn, gir absoluttverdi, eller gjør negative tall om til 0 (brukes til sum debet)'],
    ['left:N, right:N, siffer', 'De første eller siste N tegnene, eller bare sifrene'],
    ['default:X, nullhvistom', 'Erstatter tom verdi med X, eller med NULL'],
    ['lookup:NAVN', 'Slår opp i kodemapping\\NAVN.csv. Raden * er standardverdi. Uten treff blir det feil på raden.'],
    ['lookupellersamme:NAVN', 'Som lookup, men beholder verdien hvis den ikke finnes i filen'],
    ['nummer:SERIE', 'Gjør M3-nøkler med bokstaver om til heltall via et nummerkart'],
], [28, 72])
s += [H2('Kodemapping og nummerserier')]
s += [P('Kodemapping-filene er CSV-filer med to kolonner skilt med semikolon: M3-verdi og Visma Business-verdi. Første linje er overskrift, og linjer som starter med # er kommentarer.')]
s += [P('Nummerseriene oversetter M3-nøkler til heltall. Rene tall under seriens startverdi beholdes. Andre verdier får nytt nummer fra startverdien. Kartet lagres i <font name="Mono" size="9">kodemapping\\nummerkart_SERIE.csv</font> etter skarp kjøring, så ordre og reskontro får samme nummer som kunden. Slett nummerkartene hvis du gjenoppretter Visma Business-databasen fra backup.')]

s += [PageBreak()] + H1('12  Arkivere en testet versjon på GitHub')
s += [P('Når en versjon av programmet er testet, arkiveres den i GitHub-repoet med knappen <b>Push til GitHub</b>. Da finnes hver godkjente versjon med versjonsnummer og beskrivelse, og den kan hentes fram igjen senere.', 'lead')]
s += [H2('Før første gang')]
s += [avkrysning([
    '<b>Git for Windows</b> er installert på migreringsserveren (git-scm.com/download/win). Standardvalgene i installasjonen er riktige. Mangler Git, tilbyr programmet å åpne nedlastingssiden.',
    '<b>Repoet finnes på GitHub:</b> <font name="Mono" size="9">github.com/ExsitecWithFlisekompaniet/konverteringsfabrikken</font>, opprettet som Private og helt tomt, altså uten README, .gitignore eller lisens.',
    '<b>Du har tilgang</b> til repoet med en GitHub-bruker.',
])]
s += [H2('Slik gjør du det')]
s += [liste([
    'Test versjonen: kjør enhetstestene (<font name="Mono" size="9">tests\\kjor_tester.bat</font>), <b>Valider mapping</b> og prøvekjøring mot et testfirma.',
    'Trykk <b>Push til GitHub</b>.',
    'Kontroller at versjonsnummeret er det samme som øverst i vinduet, for eksempel v1.0.',
    'Skriv kort hva som er endret og hvordan det er testet.',
    'Kryss av for <b>Denne versjonen er testet</b>. Knappen i vinduet kan ikke trykkes før dette er gjort.',
    'Trykk <b>Push til GitHub</b> i vinduet. Loggen viser hvert steg, og til slutt en melding om at versjonen er sendt.',
], True)]
s += [Image(os.path.join(HER, 'pushdialog.png'), width=92 * mm, height=92 * mm * 336 / 560), Spacer(1, 3 * mm)]
s += [P('Versjonsnummeret i vinduet er programmets eget og kan ikke endres i vinduet. Det økes med én desimal for hver ny versjon som legges ut (1.0, 1.1, 1.2 …). Hovedversjonen (1 → 2) økes bare etter beslutning. Etter push viser toppen av vinduet <b>pushet til GitHub</b>. Endres koden etterpå, vises <b>endret etter push</b> til neste versjon er pushet.')]
s += [H2('Første gang')]
s += [liste([
    'Programmappen gjøres til et Git-repo og kobles til GitHub-adressen.',
    'Vinduet spør i tillegg etter navn og e-post. De står som forfatter av versjonen på GitHub.',
    'GitHub åpner et påloggingsvindu. Logg inn med GitHub-brukeren. Windows husker innloggingen, så du slipper dette neste gang.',
])]
s += [boks('Kundedata', 'Loggfiler, feilfiler, innstillinger.json (med servernavn og kryptert passord), nummerkart og exe-filen sendes aldri til GitHub. De er utelatt i filen .gitignore, og programmet stopper i tillegg hvis noen av dem likevel kommer med.', ORANSJE, RODLYS)]
s += [P('Hver versjon blir én commit med et versjonsmerke (tag) på GitHub. Under <i>Tags</i> på repoets side ser du alle arkiverte versjoner. Programmet ser aldri GitHub-passordet. Innloggingen håndteres av Git Credential Manager, som følger med Git for Windows.')]

s += [PageBreak()] + H1('13  Feilsøking')
s += tabell(['Melding eller symptom', 'Årsak', 'Tiltak'], [
    ['Tilkoblingen feiler', 'Feil instans, databasenavn, SQL-login eller passord, eller SQL-pålogging er ikke slått på', 'Test samme login i SQL Server Management Studio. SQL Server må tillate SQL Server-pålogging (mixed mode).'],
    ['Det lagrede SQL-passordet kunne ikke leses', 'Passordet er lagret av en annen Windows-bruker eller på en annen maskin', 'Skriv inn passordet og trykk Lagre innstillinger'],
    ['Måltabellen finnes ikke', 'Feil tabellnavn i mappingen, eller feil database', 'Sjekk tabellnavnet og at tilkoblingen går til firmadatabasen'],
    ['Kolonnen … finnes ikke i …', 'Mappingen bruker et kolonnenavn som ikke finnes i Visma Business', 'Rett Maal i mapping-filen'],
    ['Kildekolonnen … finnes ikke i M3-spørringen', 'Kilde er ikke med i SELECT, eller M3-kolonnen heter noe annet', 'Rett KildeSql eller Kilde'],
    ['Verdien … finnes ikke i kodemapping …', 'M3-koden mangler i CSV-filen', 'Legg til koden i filen og kjør steget på nytt'],
    ['… er ikke et heltall', 'Et desimaltall skal til en heltallskolonne', 'Sjekk mappingen. Bruk int bare for verdier uten desimaler.'],
    ['Tekst kuttet til N tegn', 'M3-teksten er lengre enn kolonnen i Visma Business', 'Bare en advarsel. Kontroller om det er akseptabelt.'],
    ['… har allerede N rader', 'Hovedbok eller reskontro er importert fra før', 'Gjenopprett backup og slett nummerkartene før ny kjøring'],
    ['Backupen kunne ikke skrives til …', 'Backupmappen finnes ikke på SQL-serveren, eller SQL Server-tjenesten har ikke skrivetilgang', 'Velg en annen BackupMappe i innstillinger.json, eller la den stå tom for SQL Servers standardmappe'],
    ['Backupen er tatt av en database med andre datafiler', 'Backupen kommer fra en annen database, og filene må flyttes ved gjenoppretting', 'Gjenopprett med SQL Server Management Studio og velg nye filplasseringer'],
    ['Tidsavbrudd', 'Svært store tabeller', 'Øk KommandoTimeoutSek i innstillinger.json'],
    ['Git for Windows er ikke installert', 'Push til GitHub finner ikke git.exe', 'Installer Git for Windows og start programmet på nytt'],
    ['GitHub har endringer som ikke finnes her', 'Repoet på GitHub ble opprettet med README eller andre filer', 'Lag repoet på nytt uten filer, eller be utvikler hente endringene ned'],
    ['Fant ikke repoet på GitHub', 'Feil adresse, repoet er ikke opprettet, eller brukeren har ikke tilgang', 'Sjekk adressen og logg inn med riktig GitHub-bruker'],
    ['Versjonen finnes allerede på GitHub', 'Versjonen er pushet før, og koden er endret etterpå', 'Øk versjonsnummeret (ny programversjon), bygg programmet og push på nytt'],
    ['Filen … mangler kolonnene …', 'Overskriftene i filen heter ikke som M3-kolonnene i mappingen', 'Gi kolonnene i filen samme navn som Kilde i mapping-filen'],
    ['Finner ikke filen …', 'Filen er flyttet eller slettet etter at den ble valgt', 'Kryss av for Fil/SQL og fjern krysset igjen for å velge filen på nytt'],
    ['Rad N i … har flere kolonner enn overskriftsraden', 'Raden har et skilletegn for mye, ofte et semikolon i en tekst uten anførselstegn', 'Rett raden i filen, eller sett teksten i anførselstegn. Steget er rullet tilbake.'],
    ['Kunne ikke lese … Er den åpen i Excel?', 'Filen er låst av et annet program', 'Lagre og lukk filen i Excel og prøv igjen'],
    ['Ugyldig dato', 'M3-datoen er ikke et gyldig yyyymmdd-tall', 'Se Kilderad i feilfilen og rett i M3, eller filtrer bort raden i KildeSql'],
], [27, 35, 38], fet_forste=True)

s += H1('14  Sjekkliste før go-live')
s += [avkrysning([
    'Testmigrering er gjennomført i et testfirma og godkjent av kunden.',
    'Valider mapping melder ingen feil.',
    'Det er tatt backup av den tomme produksjonsdatabasen, og det er kjent hvordan den gjenopprettes med Gjenopprett VB-databasen.',
    'Alle steg er kjørt skarpt uten feil, eller feilfilene er gjennomgått og godkjent.',
    'Avstemmingen viser OK på alle kontrollpunkter, og er eksportert til CSV.',
    'Regnskapssaldoer og lagersaldoer er regenerert i Visma Business.',
    'Saldobalanse per år og åpne poster stemmer mot M3.',
    'Loggfil, feilfiler og avstemming er arkivert i prosjektet.',
    'Programversjonen som ble brukt, er arkivert på GitHub med Push til GitHub.',
    'Kunden har godkjent migreringen skriftlig.',
])]

doc.build(s)
print('ok', UT)
