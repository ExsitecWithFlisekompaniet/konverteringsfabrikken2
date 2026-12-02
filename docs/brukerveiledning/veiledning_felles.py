"""Felles oppsett for brukerveiledningene: fonter, farger, stiler og byggeklosser (P, H1, H2, boks, tabell, liste, avkrysning, kode, bilde).
Innholdet per språk ligger i innhold_no.py, innhold_sv.py, innhold_da.py og innhold_en.py. PDF-ene lages med lag_veiledning.py."""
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

# Versjonsnummeret leses fra programmet (src\\Versjon.cs), så veiledningen alltid har samme versjon som programmet
import re as _re
VERSJON = _re.search(r'Nummer\s*=\s*"([^"]+)"', open(os.path.join(HER, '..', '..', 'src', 'Versjon.cs'), encoding='utf-8').read()).group(1)

# Fontene finnes på Linux i /usr/share/fonts, og på Windows i fonter\ ved siden av dette skriptet (Poppins og Carlito, OFL,
# lastet ned fra Google Fonts i 1.103) eller i C:\Windows\Fonts (Segoe UI Symbol for ☐ og Consolas for kode, i stedet for
# DejaVu Sans og Liberation Mono). Den første filen som finnes, brukes.
_STEDER = ['/usr/share/fonts/truetype/google-fonts/', '/usr/share/fonts/truetype/crosextra/',
           '/usr/share/fonts/truetype/dejavu/', '/usr/share/fonts/truetype/liberation/',
           os.path.join(HER, 'fonter') + os.sep, os.path.join(os.environ.get('WINDIR', 'C:\\Windows'), 'Fonts') + os.sep]

def _font(navn, *filer):
    for f in filer:
        for sted in _STEDER:
            if os.path.exists(sted + f):
                pdfmetrics.registerFont(TTFont(navn, sted + f))
                return
    raise IOError('Fant ikke fonten %s (%s). Se fonter\\ i docs\\brukerveiledning.' % (navn, ', '.join(filer)))

_font('Poppins', 'Poppins-Regular.ttf')
_font('Poppins-Light', 'Poppins-Light.ttf')
_font('Poppins-Medium', 'Poppins-Medium.ttf')
_font('Poppins-Bold', 'Poppins-Bold.ttf')
_font('Carlito', 'Carlito-Regular.ttf')
_font('Carlito-Bold', 'Carlito-Bold.ttf')
_font('Carlito-Italic', 'Carlito-Italic.ttf')
_font('DejaVu', 'DejaVuSans.ttf', 'seguisym.ttf')
_font('Mono', 'LiberationMono-Regular.ttf', 'consola.ttf')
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

def liste(punkter, nummerert=False, start=1):
    items = [ListItem(P(p), leftIndent=14) for p in punkter]
    if nummerert:
        return ListFlowable(items, bulletType='1', start=start, bulletFontName='Poppins-Medium', bulletFontSize=9.5, bulletColor=LILLA, leftIndent=16, spaceAfter=2 * mm)
    return ListFlowable(items, bulletType='bullet', start='•', bulletColor=FIOLETT, bulletFontSize=10, leftIndent=14, spaceAfter=2 * mm)

def avkrysning(punkter):
    rader = [[Paragraph('<font name="DejaVu" size="12" color="#7B4CE8">☐</font>', st['celle']), P(p, 'celle')] for p in punkter]
    t = Table(rader, colWidths=[9 * mm, W - 2 * MARG - 9 * mm])
    t.setStyle(TableStyle([('VALIGN', (0, 0), (-1, -1), 'TOP'), ('LINEBELOW', (0, 0), (-1, -1), 0.4, LINJE),
                           ('TOPPADDING', (0, 0), (-1, -1), 4), ('BOTTOMPADDING', (0, 0), (-1, -1), 5)]))
    return t

def kode(t): return Paragraph(t.replace('&', '&amp;').replace('<', '&lt;').replace('>', '&gt;').replace('\n', '<br/>').replace('  ', '&nbsp;&nbsp;'), st['kode'])

# Språket som bygges nå (settes av lag_veiledning.py). Skjermbildene ligger i bilder\ med språkkode i navnet.
SPRAK = 'no'
BILDER = os.path.join(HER, 'bilder')

def bilde(navn, bredde=None):
    """Skjermbilde på valgt språk, for eksempel bilde('pushdialog', 92 * mm) gir bilder/pushdialog_sv.png for svensk.
    Høyden regnes ut fra bildets størrelse. Uten bredde fylles hele tekstbredden."""
    from reportlab.lib.utils import ImageReader
    fil = os.path.join(BILDER, '%s_%s.png' % (navn, SPRAK))
    b, h = ImageReader(fil).getSize()
    bredde = bredde or (W - 2 * MARG)
    return Image(fil, width=bredde, height=bredde * h / b)
