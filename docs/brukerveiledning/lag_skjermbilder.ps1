# Lager skjermbildene til brukerveiledningene på alle fire språk på Windows (fra 1.103; lag_skjermbilder.sh gjør det samme i Linux med mono).
# Kjøres fra programmappen:  powershell -ExecutionPolicy Bypass -File docs\brukerveiledning\lag_skjermbilder.ps1
# Krever Python med Pillow (python i PATH, eller Python 3.12 installert for brukeren). Vinduer åpnes og lukkes på skjermen
# i et par minutter mens bildene tas; ikke klikk i dem.
# Resultat: docs\brukerveiledning\bilder\vindu_merket_<språk>.png, tilkobling_merket_, prosjekt_, pushdialog_, gjenopprett_, mapping_,
# feilvindu_, dataimport_, tilkobling_nxt_, import_nxt_, tilkobling_m3fil_, import_m3fil_ og logo_<språk>.png
$ErrorActionPreference = 'Stop'
$rot = (Get-Location).Path
if (-not (Test-Path (Join-Path $rot 'src\Versjon.cs'))) { throw 'Kjør skriptet fra programmappen (der src\ ligger).' }

$py = (Get-Command python -ErrorAction SilentlyContinue | Where-Object { $_.Source -notmatch 'WindowsApps' } | Select-Object -First 1).Source
if (-not $py) { $py = Join-Path $env:LOCALAPPDATA 'Programs\Python\Python312\python.exe' }
if (-not (Test-Path $py)) { throw 'Fant ikke Python. Installer med: winget install Python.Python.3.12 --scope user' }

$csc = Join-Path $env:WINDIR 'Microsoft.NET\Framework64\v4.0.30319\csc.exe'
if (-not (Test-Path $csc)) { $csc = Join-Path $env:WINDIR 'Microsoft.NET\Framework\v4.0.30319\csc.exe' }

$tmp = Join-Path $env:TEMP ('kf_skjermbilder_' + [guid]::NewGuid().ToString('N'))
New-Item -ItemType Directory $tmp | Out-Null
try {
    $exe = Join-Path $tmp 'skjermbilder.exe'
    $kilder = @(Get-ChildItem (Join-Path $rot 'src\*.cs') | ForEach-Object { $_.FullName }) + (Join-Path $rot 'docs\brukerveiledning\Skjermbilder.cs')
    & $csc /nologo /target:exe /main:Skjermbilder "/out:$exe" /r:System.Windows.Forms.dll /r:System.Drawing.dll /r:System.Data.dll /r:System.Data.DataSetExtensions.dll /r:System.Web.Extensions.dll /r:System.Core.dll /r:System.Security.dll /r:System.Xml.dll /r:System.IO.Compression.dll $kilder
    if ($LASTEXITCODE -ne 0) { throw 'Kompilering av Skjermbilder.cs feilet' }

    # Eksempelmappe: malen i programmappen, uten prosjekter, ekte innstillinger eller logg
    $eks = Join-Path $tmp 'rot'
    New-Item -ItemType Directory (Join-Path $eks 'konfig') | Out-Null
    Copy-Item (Join-Path $rot 'mapping') $eks -Recurse
    Copy-Item (Join-Path $rot 'fonter') $eks -Recurse
    New-Item -ItemType Directory (Join-Path $eks 'kodemapping') | Out-Null
    Get-ChildItem (Join-Path $rot 'kodemapping\*.csv') | Where-Object { $_.Name -notlike 'nummerkart_*' } | Copy-Item -Destination (Join-Path $eks 'kodemapping')
    foreach ($f in 'innstillinger.eksempel.json', 'sitater.txt', 'vb_feltnavn.csv') { Copy-Item (Join-Path $rot "konfig\$f") (Join-Path $eks 'konfig') }

    $forbered = Join-Path $tmp 'forbered.py'
    @'
import json, glob, os, shutil, sys
rot = sys.argv[1]
d = json.load(open(rot + '/konfig/innstillinger.eksempel.json', encoding='utf-8-sig'))
d['Sprak'] = 'no'
d['StegKilder'] = [{'Steg': 'kunder', 'BrukSql': False, 'Fil': 'C:\\Exsitec\\Data\\kunder.xlsx'}]
json.dump(d, open(rot + '/konfig/innstillinger.json', 'w', encoding='utf-8'), indent=2)
for f in glob.glob(rot + '/mapping/[01]*.json'):
    m = json.load(open(f, encoding='utf-8-sig')); m['Aktiv'] = m['Id'] != 'innkjopsordre'
    json.dump(m, open(f, 'w', encoding='utf-8'), ensure_ascii=False, indent=2)
# Eksempelprosjekter (fra 1.73); hovedvinduet åpner «Eksempelkunde AS»
for p in ('Eksempelkunde AS', 'Testfirma Demo', 'Flisekompaniet test', 'MAL'):
    os.makedirs(os.path.join(rot, 'Prosjekter', p, 'Kundefiler'), exist_ok=True)
    os.makedirs(os.path.join(rot, 'Prosjekter', p, 'logg'), exist_ok=True)
for m in ('mapping', 'kodemapping', 'konfig'):
    shutil.copytree(os.path.join(rot, m), os.path.join(rot, 'Prosjekter', 'Eksempelkunde AS', m))
# Fra 1.85: malprosjektet MAL uten Fra system, så prosjektvalget viser raden Fra system, og et eget Fra system i biblioteket
mal = os.path.join(rot, 'Prosjekter', 'MAL')
shutil.copytree(os.path.join(rot, 'mapping'), os.path.join(mal, 'mapping'))
os.makedirs(os.path.join(mal, 'konfig'), exist_ok=True)
json.dump({'FraSystem': 'INGEN', 'Sprak': 'no'}, open(os.path.join(mal, 'konfig', 'innstillinger.json'), 'w', encoding='utf-8'), indent=2)
eget = os.path.join(rot, 'FraSystemer', 'Visma Global')
os.makedirs(os.path.join(eget, 'mapping'), exist_ok=True)
os.makedirs(os.path.join(eget, 'kodemapping'), exist_ok=True)
json.dump({'Id': 'Visma Global', 'Navn': 'Visma Global', 'Type': 'FIL'}, open(os.path.join(eget, 'system.json'), 'w', encoding='utf-8'), indent=2)
open(os.path.join(rot, 'konfig', 'sist_prosjekt.txt'), 'w', encoding='utf-8').write('Eksempelkunde AS')
# Fra 1.105: et prosjekt med eget Fra system (On Property, SQL eller fil per steg) til bildene tilkobling_eget_ og import_eget_
op = os.path.join(rot, 'Prosjekter', 'Eksempel On Property')
for m in ('mapping', 'kodemapping'):
    shutil.copytree(os.path.join(rot, m), os.path.join(op, m))
for m in ('konfig', 'Kundefiler', 'logg'):
    os.makedirs(os.path.join(op, m), exist_ok=True)
e = dict(d)
e.update({'FraSystem': 'On Property', 'FraSystemNavn': 'On Property', 'FraSystemType': 'SQL', 'M3SqlInstans': 'ONPROPSRV',
          'M3SqlLogin': 'kf_les', 'M3Database': 'OnProperty', 'M3Skjema': 'dbo', 'StegKilder': []})
json.dump(e, open(os.path.join(op, 'konfig', 'innstillinger.json'), 'w', encoding='utf-8'), indent=2)
eget = os.path.join(rot, 'FraSystemer', 'On Property')
os.makedirs(os.path.join(eget, 'mapping'), exist_ok=True)
os.makedirs(os.path.join(eget, 'kodemapping'), exist_ok=True)
json.dump({'Id': 'On Property', 'Navn': 'On Property', 'Type': 'SQL'}, open(os.path.join(eget, 'system.json'), 'w', encoding='utf-8'), indent=2)
'@ | Set-Content -Encoding UTF8 $forbered
    & $py -I $forbered $eks
    if ($LASTEXITCODE -ne 0) { throw 'Forberedelsen av eksempelmappen feilet' }

    $raa = Join-Path $tmp 'raa'
    & $exe $eks $raa
    if ($LASTEXITCODE -eq 2) { throw 'MANGLER VERKTØYTIPS (se utskriften over)' }
    if ($LASTEXITCODE -ne 0) { throw "Skjermbilder.exe stoppet med kode $LASTEXITCODE" }
    & $py (Join-Path $rot 'docs\brukerveiledning\merk_skjermbilder.py') $raa
    if ($LASTEXITCODE -ne 0) { throw 'merk_skjermbilder.py feilet' }
}
finally {
    Remove-Item $tmp -Recurse -Force -ErrorAction SilentlyContinue
}
