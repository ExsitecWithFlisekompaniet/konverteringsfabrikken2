#!/bin/sh
# Lager skjermbildene til brukerveiledningene på alle fire språk (Linux med mono, xvfb og ImageMagick).
# Kjøres fra programmappen:  sh docs/brukerveiledning/lag_skjermbilder.sh
# Resultat: docs/brukerveiledning/bilder/vindu_merket_<språk>.png, prosjekt_<språk>.png, tilkobling_merket_, pushdialog_, gjenopprett_, mapping_, feilvindu_, dataimport_, tilkobling_nxt_, import_nxt_, tilkobling_m3fil_, import_m3fil_ og logo_<språk>.png
set -e
A=/usr/lib/mono/4.8-api
R="-nostdlib -lib:$A -r:$A/mscorlib.dll -r:$A/System.dll -r:$A/System.Xml.dll -r:$A/System.Windows.Forms.dll -r:$A/System.Drawing.dll -r:$A/System.Data.dll -r:$A/System.Data.DataSetExtensions.dll -r:$A/System.Web.Extensions.dll -r:$A/System.Core.dll -r:$A/System.Security.dll -r:$A/System.IO.Compression.dll"
TMP=$(mktemp -d)
mcs -langversion:5 -target:winexe -main:Skjermbilder -out:$TMP/skjermbilder.exe $R src/*.cs docs/brukerveiledning/Skjermbilder.cs
# Eksempelmappe: alle steg aktive unntatt innkjøpsordre, og kundene hentes fra en fil, så Fil/SQL vises begge veier
mkdir -p $TMP/rot && cp -r mapping kodemapping konfig fonter $TMP/rot/
python3 - "$TMP/rot" <<'PY'
import json, glob, sys
rot = sys.argv[1]
d = json.load(open(rot + '/konfig/innstillinger.eksempel.json', encoding='utf-8-sig'))
d['Sprak'] = 'no'
d['StegKilder'] = [{'Steg': 'kunder', 'BrukSql': False, 'Fil': 'C:\\Exsitec\\Data\\kunder.xlsx'}]
json.dump(d, open(rot + '/konfig/innstillinger.json', 'w', encoding='utf-8'), indent=2)
for f in glob.glob(rot + '/mapping/[01]*.json'):
    m = json.load(open(f, encoding='utf-8')); m['Aktiv'] = m['Id'] != 'innkjopsordre'
    json.dump(m, open(f, 'w', encoding='utf-8'), ensure_ascii=False, indent=2)
PY
# Fra 1.73: eksempelprosjekter, og hovedvinduet åpner «Eksempelkunde AS» (kopi av eksempelmappen)
for P in "Eksempelkunde AS" "Testfirma Demo" "Flisekompaniet test"; do mkdir -p "$TMP/rot/Prosjekter/$P/Kundefiler" "$TMP/rot/Prosjekter/$P/logg"; done
cp -r $TMP/rot/mapping $TMP/rot/kodemapping $TMP/rot/konfig "$TMP/rot/Prosjekter/Eksempelkunde AS/"
printf 'Eksempelkunde AS' > $TMP/rot/konfig/sist_prosjekt.txt
xvfb-run -s "-screen 0 1700x1000x24" mono $TMP/skjermbilder.exe $TMP/rot $TMP/raa
python3 docs/brukerveiledning/merk_skjermbilder.py $TMP/raa
rm -rf $TMP
