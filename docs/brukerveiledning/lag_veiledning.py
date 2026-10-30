"""Lager brukerveiledningene på norsk, svensk, dansk og engelsk.

    python docs\\brukerveiledning\\lag_veiledning.py              alle fire, i programmappen
    python docs\\brukerveiledning\\lag_veiledning.py sv           bare svensk, i programmappen
    python docs\\brukerveiledning\\lag_veiledning.py no UT.pdf    bare norsk, til UT.pdf

Filnavnene er de samme som programmet åpner (Sprak.VeiledningFil): Brukerveiledning.pdf (norsk),
Brukerveiledning_sv.pdf, Brukerveiledning_da.pdf og Brukerveiledning_en.pdf.
Innholdet ligger i innhold_<språk>.py, skjermbildene i bilder\\ (lages med lag_skjermbilder.sh).
Alle fire skal oppdateres ved hver nye versjon."""
import os, sys, datetime, importlib
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import veiledning_felles as f
from veiledning_felles import *

SPRAK = ['no', 'sv', 'da', 'en']
ROT = os.path.abspath(os.path.join(HER, '..', '..'))


def filnavn(kode):
    return 'Brukerveiledning.pdf' if kode == 'no' else 'Brukerveiledning_%s.pdf' % kode


def bygg(kode, ut, modulnavn=None):
    """modulnavn: et annet innholdsmodul enn innhold_<kode>, for eksempel innhold_plattform (lag_plattform.py)."""
    f.SPRAK = kode
    modul = importlib.import_module(modulnavn or 'innhold_' + kode)
    R = modul.RAMME
    dato = datetime.date.today().strftime('%d.%m.%Y')

    def forside(c, doc):
        c.saveState()
        c.drawImage(os.path.join(HER, 'image1.jpeg'), 0, 0, W, H)
        c.drawImage(os.path.join(HER, 'image2.png'), MARG, H - 38 * mm, 50 * mm, 50 * mm * 240 / 1400, mask='auto')
        c.setFillColor(colors.HexColor('#D8CFFF')); c.setFont('Poppins', 8.5)
        c.drawString(MARG, H - 118 * mm, R['omslag'])
        c.setFillColor(colors.white); c.setFont('Poppins-Light', 34)
        c.drawString(MARG, H - 133 * mm, 'Konverteringsfabrikken')
        c.setFillColor(colors.HexColor('#E9E4FF')); c.setFont('Poppins-Light', 12.5)
        c.drawString(MARG, H - 143 * mm, R['undertittel'])
        y = 62 * mm
        for etikett, verdi in [(R['versjon'], VERSJON), (R['dato'], dato), (R['av'], 'Exsitec AS')]:
            c.setFillColor(colors.HexColor('#D8CFFF')); c.setFont('Poppins', 7.5); c.drawString(MARG, y, etikett)
            c.setFillColor(colors.white); c.setFont('Poppins', 9.5); c.drawString(MARG + c.stringWidth(etikett, 'Poppins', 7.5) + 6, y, verdi)
            y -= 6 * mm
        c.setFillColor(colors.HexColor('#D8CFFF')); c.setFont('Poppins-Light', 8.5); c.drawString(MARG, 30 * mm, 'Making IT work together')
        c.restoreState()

    def innside(c, doc):
        c.saveState()
        c.drawImage(os.path.join(HER, 'image67.png'), MARG, H - 15 * mm, 28 * mm, 28 * mm * 240 / 1400, mask='auto')
        tekst2 = R['topp']
        c.setFont('Poppins', 7.5); c.setFillColor(GRAA)
        w2 = c.stringWidth(tekst2, 'Poppins', 7.5)
        c.drawRightString(W - MARG, H - 13.6 * mm, tekst2)
        c.setFillColor(MORK); c.setFont('Poppins-Medium', 7.5)
        c.drawRightString(W - MARG - w2 - 4 * mm, H - 13.6 * mm, 'Konverteringsfabrikken   |')
        c.drawImage(os.path.join(HER, 'image68.png'), MARG, H - 17.5 * mm, W - 2 * MARG, 1.2)
        c.setStrokeColor(LINJE); c.setLineWidth(0.5); c.line(MARG, 15 * mm, W - MARG, 15 * mm)
        c.setFont('Poppins', 7.5); c.setFillColor(GRAA)
        c.drawString(MARG, 10.5 * mm, R['bunn'] % VERSJON)
        c.drawRightString(W - MARG, 10.5 * mm, R['side'] % doc.page)
        c.restoreState()

    doc = BaseDocTemplate(ut, pagesize=A4, title=R['tittel'], author='Exsitec AS', subject=R['emne'],
                          leftMargin=MARG, rightMargin=MARG, topMargin=24 * mm, bottomMargin=22 * mm)
    ramme = Frame(MARG, 22 * mm, W - 2 * MARG, H - 46 * mm, id='f', leftPadding=0, rightPadding=0, topPadding=0, bottomPadding=0)
    doc.addPageTemplates([PageTemplate('forside', frames=[Frame(0, 0, W, H)], onPage=forside),
                          PageTemplate('innhold', frames=[ramme], onPage=innside)])
    doc.build([NextPageTemplate('innhold'), PageBreak()] + modul.innhold())
    print('ok', ut)


if __name__ == '__main__':
    if len(sys.argv) > 1 and sys.argv[1] in SPRAK:
        kode = sys.argv[1]
        bygg(kode, sys.argv[2] if len(sys.argv) > 2 else os.path.join(ROT, filnavn(kode)))
    elif len(sys.argv) > 1:
        # Gammel bruk: lag_veiledning.py UT.pdf gir den norske
        bygg('no', sys.argv[1])
    else:
        for kode in SPRAK:
            bygg(kode, os.path.join(ROT, filnavn(kode)))
