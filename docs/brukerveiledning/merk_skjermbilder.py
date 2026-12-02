"""Tegner nummermerkene (1–23) på skjermbildene av hovedvinduet (fanen Import og fanen Tilkobling og utvalg), ett per språk, ut fra plasseringene Skjermbilder.exe skrev.
    python merk_skjermbilder.py RÅMAPPE
Leser RÅMAPPE/vindu_<språk>.png og .json, og skriver bilder/vindu_merket_<språk>.png. Dialogbildene kopieres til bilder/."""
import json, os, shutil, sys
from PIL import Image, ImageDraw, ImageFont

HER = os.path.dirname(os.path.abspath(__file__))
RAA = sys.argv[1]
UT = os.path.join(HER, 'bilder')
os.makedirs(UT, exist_ok=True)
_POPPINS = [p for p in ('/usr/share/fonts/truetype/google-fonts/Poppins-Bold.ttf', os.path.join(HER, 'fonter', 'Poppins-Bold.ttf')) if os.path.exists(p)]
FONT = ImageFont.truetype(_POPPINS[0], 13)
ORANSJE = (232, 93, 4)


def plass(nr, x, y, b, h):
    """Hvor merket står i forhold til delen det peker på."""
    if nr in (2, 20): return x + b - 18, y + 14
    if nr in (8,): return x + b - 10, y + 10
    if nr in (9, 10, 16): return x + b - 6, y + 6
    if nr in (6, 18, 19): return x + b // 2, y - 9
    if nr == 1: return x - 8, y + h // 2   # versjonen: i mellomrommet etter tittelen (1.103)
    if nr in (22, 23): return x + b // 2, y + h + 9
    if nr in (4, 5): return x + b - 8, y - 6
    if nr == 11: return x + 40, y + h // 2
    if nr == 13: return x + b // 2, y + h // 2
    if nr == 14: return x + b - 10, y + h + 9
    if nr == 15: return x + 52, y + 1
    return x + b + 14, y + h // 2


def merk(navn, kode, ut):
    bilde = Image.open(os.path.join(RAA, '%s_%s.png' % (navn, kode))).convert('RGB')
    deler = json.load(open(os.path.join(RAA, '%s_%s.json' % (navn, kode)), encoding='utf-8-sig'))['deler']
    d = ImageDraw.Draw(bilde)
    for nr, (x, y, b, h) in sorted(deler.items(), key=lambda kv: int(kv[0])):
        cx, cy = plass(int(nr), x, y, b, h)
        cx = min(max(cx, 12), bilde.width - 12); cy = min(max(cy, 12), bilde.height - 12)
        r = 11
        d.ellipse([cx - r, cy - r, cx + r, cy + r], fill=ORANSJE, outline=(255, 255, 255), width=2)
        tw = d.textlength(nr, font=FONT)
        d.text((cx - tw / 2, cy - 9), nr, font=FONT, fill=(255, 255, 255))
    bilde.save(os.path.join(UT, ut % kode))


for kode in ('no', 'sv', 'da', 'en'):
    merk('vindu', kode, 'vindu_merket_%s.png')
    merk('tilkobling', kode, 'tilkobling_merket_%s.png')
    for navn in ('prosjekt', 'pushdialog', 'gjenopprett', 'mapping', 'feilvindu', 'dataimport', 'tilkobling_nxt', 'import_nxt', 'tilkobling_m3fil', 'import_m3fil', 'logo', 'tilkobling_eget', 'import_eget'):
        shutil.copy(os.path.join(RAA, '%s_%s.png' % (navn, kode)), os.path.join(UT, '%s_%s.png' % (navn, kode)))
    print('ok', kode)
