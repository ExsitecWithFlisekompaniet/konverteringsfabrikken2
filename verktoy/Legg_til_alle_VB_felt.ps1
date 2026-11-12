<#
  Legger alle feltene i maaltabellen i Visma Business inn i mapping-filene, som linjer uten kilde
  ("ikke mappet": bare "Maal"), og legger feltnavnene paa fire spraak inn i konfig\vb_feltnavn.csv.

  Fra 1.83. Brukes hver gang det lages en ny importknapp (regel i CLAUDE.md), og kan kjoeres paa nytt:
  felt som alt staar i mapping-filen eller i vb_feltnavn.csv, roeres ikke.

  - Feltene (SQL-navn, i tabellens rekkefoelge) leses fra sys.columns i VB-databasen (Windows-paalogging).
  - Navnene leses fra installasjonen av Visma Business: Model Data\Visma.BusinessModel.xml gir TextTag per
    kolonne, og Nor/Swe/Den/Eng.Int\<spraak>prog_new.txt gir teksten (noekkel = TextTag som 16 heksadesimale sifre).
    "&" (hurtigtast) og "^" (orddeling) fjernes.
  - Kontrollkolonnene (Tabell * i vb_feltnavn.csv, pluss ChSm) tas ikke med i mappingen.

  Eksempel:
    powershell -ExecutionPolicy Bypass -File verktoy\Legg_til_alle_VB_felt.ps1 -Mapper "Prosjekter\MAL\mapping","Prosjekter\Flisekompaniet\mapping"
#>
param(
    [string[]]$Mapper = @(),
    [string]$Instans = "localhost",
    [string]$Database = "F0001",
    [string]$VbMappe = "C:\Program Files (x86)\Visma\Business",
    [string]$Rot = (Split-Path -Parent (Split-Path -Parent $MyInvocation.MyCommand.Path))
)
$ErrorActionPreference = "Stop"
# Med -File kommer listen som én tekst: del paa komma
$Mapper = @($Mapper | ForEach-Object { $_ -split "," } | ForEach-Object { $_.Trim() } | Where-Object { $_ -ne "" })
$utf8 = New-Object System.Text.UTF8Encoding($false)
$ansi = [System.Text.Encoding]::GetEncoding(1252)

# --- Tekster per spraak -------------------------------------------------------------------------
function Les-Tekster([string]$fil) {
    $d = @{}
    foreach ($l in [System.IO.File]::ReadAllLines($fil, $ansi)) {
        if ($l.Length -gt 17 -and $l[16] -eq ' ' -and $l -match '^[0-9A-F]{16} ') {
            $t = $l.Substring(17).Replace("&&", "\u0001").Replace("&", "").Replace("\u0001", "&").Replace("^", "").Replace(";", ",").Trim()
            if (-not $d.ContainsKey($l.Substring(0, 16))) { $d[$l.Substring(0, 16)] = $t }
        }
    }
    return $d
}
$tekster = @(
    (Les-Tekster (Join-Path $VbMappe "Nor.Int\norprog_new.txt")),
    (Les-Tekster (Join-Path $VbMappe "Swe.Int\sweprog_new.txt")),
    (Les-Tekster (Join-Path $VbMappe "Den.Int\denprog_new.txt")),
    (Les-Tekster (Join-Path $VbMappe "Eng.Int\engprog_new.txt")))

# --- Datamodellen: tabell (SqlName) -> kolonne (SqlName) -> TextTag ------------------------------
$tabellNr = @{}
$kolTekst = @{}
$xr = [System.Xml.XmlReader]::Create((Join-Path $VbMappe "Model Data\Visma.BusinessModel.xml"))
while ($xr.Read()) {
    if ($xr.NodeType -ne [System.Xml.XmlNodeType]::Element) { continue }
    if ($xr.Name -eq "Table" -and $xr.GetAttribute("SqlName")) { $tabellNr[$xr.GetAttribute("SqlName")] = $xr.GetAttribute("TableNo") }
    elseif ($xr.Name -eq "Column" -and $xr.GetAttribute("SqlName") -and $xr.GetAttribute("TextTag")) {
        $kolTekst[$xr.GetAttribute("TableNo") + "|" + $xr.GetAttribute("SqlName")] = [int]$xr.GetAttribute("TextTag")
    }
}
$xr.Close()

function Navn([string]$tabell, [string]$felt) {
    # R1-R12 (organisasjonsenhetene) har ingen fast tekst i installasjonen; navnene settes per firma
    if ($felt -match '^R(\d{1,2})$') { $n = $Matches[1]; return @("Ansvarsenhet $n", "Koddel $n", "Ansvarsenhed $n", "Organisational unit $n") }
    # Nummeret i tabellene R1-R12 er "@ nr." i installasjonen (@ = navnet paa ansvarsenheten i firmaet); ellers ville det blitt "1 nr." (1.88)
    if ($felt -eq "RNo" -and $tabell -match '^R\d{1,2}$') { return @("Ansvarsenhetsnr", "Koddelsnr", "Ansvarsenhedsnr.", "Org. unit no.") }
    $nr = $tabellNr[$tabell]
    if (-not $nr) { return $null }
    $tag = $kolTekst[$nr + "|" + $felt]
    if ($tag -eq $null) { return $null }
    $h = "{0:X16}" -f $tag
    $navn = @($tekster | ForEach-Object { if ($_.ContainsKey($h)) { $_[$h] } else { "" } })
    # "@" byttes ut av Visma Business: nummeret i feltnavnet (Gr2 -> "Gr. 2", Gr -> "Gr. 1"), og for InpR<n> ansvarsenheten
    $n = if ($felt -match '(\d+)') { $Matches[1] } else { "1" }
    $enhet = @("Ansvarsenhet $n", "Koddel $n", "Ansvarsenhed $n", "Organisational unit $n")
    for ($i = 0; $i -lt $navn.Length; $i++) {
        if ($felt -match '^InpR\d+$') { $navn[$i] = $navn[$i].Replace("@", $enhet[$i]) } else { $navn[$i] = $navn[$i].Replace("@", $n) }
    }
    return $navn
}

# --- Felt i VB-databasen -------------------------------------------------------------------------
$cs = "Data Source=$Instans;Initial Catalog=$Database;Integrated Security=True"
function Felt([string]$tabell) {
    $con = New-Object System.Data.SqlClient.SqlConnection($cs)
    $con.Open()
    try {
        $cmd = $con.CreateCommand()
        $cmd.CommandText = "SELECT c.name FROM sys.columns c WHERE c.object_id = OBJECT_ID(@t) AND c.is_computed = 0 ORDER BY c.column_id"
        [void]$cmd.Parameters.AddWithValue("@t", "dbo." + $tabell)
        $r = $cmd.ExecuteReader()
        $liste = New-Object System.Collections.Generic.List[string]
        while ($r.Read()) { $liste.Add($r.GetString(0)) }
        $r.Close()
        return $liste
    } finally { $con.Close() }
}

# --- vb_feltnavn.csv ------------------------------------------------------------------------------
$csv = Join-Path $Rot "konfig\vb_feltnavn.csv"
$csvTekst = [System.IO.File]::ReadAllText($csv, $utf8)
$nl = if ($csvTekst.Contains("`r`n")) { "`r`n" } else { "`n" }
$kjente = New-Object System.Collections.Generic.HashSet[string]([StringComparer]::OrdinalIgnoreCase)
$kontroll = New-Object System.Collections.Generic.HashSet[string]([StringComparer]::OrdinalIgnoreCase)
[void]$kontroll.Add("ChSm")
foreach ($l in $csvTekst -split "`r?`n") {
    if ($l.StartsWith("#") -or $l.Trim() -eq "") { continue }
    $d = $l.Split(';')
    if ($d.Length -lt 2) { continue }
    [void]$kjente.Add($d[0].Trim() + "|" + $d[1].Trim())
    if ($d[0].Trim() -eq "*") { [void]$kontroll.Add($d[1].Trim()) }
}
$nyeNavn = New-Object System.Text.StringBuilder
$utenNavn = New-Object System.Collections.Generic.List[string]

# --- Mapping-filene -------------------------------------------------------------------------------
$feltCache = @{}
foreach ($mappe in $Mapper) {
    $m = if ([System.IO.Path]::IsPathRooted($mappe)) { $mappe } else { Join-Path $Rot $mappe }
    foreach ($fil in Get-ChildItem $m -Filter "*.json" | Sort-Object Name) {
        $tekst = [System.IO.File]::ReadAllText($fil.FullName, $utf8)
        if ($tekst.Contains('"Kontroller"')) { continue }
        $j = $tekst | ConvertFrom-Json
        $tabell = $j.MaalTabell
        if (-not $tabell) { continue }
        if (-not $feltCache.ContainsKey($tabell)) { $feltCache[$tabell] = Felt $tabell }
        $alle = $feltCache[$tabell]
        if ($alle.Count -eq 0) { Write-Host ("{0}: finner ikke tabellen {1} i {2}" -f $fil.Name, $tabell, $Database); continue }
        $har = New-Object System.Collections.Generic.HashSet[string]([StringComparer]::OrdinalIgnoreCase)
        foreach ($k in $j.Kolonner) { [void]$har.Add($k.Maal) }
        $lf = if ($tekst.Contains("`r`n")) { "`r`n" } else { "`n" }
        $sb = New-Object System.Text.StringBuilder
        $antall = 0
        foreach ($f in $alle) {
            if (-not $kontroll.Contains($f) -and -not $har.Contains($f)) {
                [void]$sb.Append("," + $lf + "    {" + $lf + "      `"Maal`": `"" + $f + "`"" + $lf + "    }")
                $antall++
            }
            # Feltnavnet (ogsaa for felt som alt er mappet)
            if (-not $kontroll.Contains($f) -and -not $kjente.Contains($tabell + "|" + $f)) {
                $n = Navn $tabell $f
                if ($n -eq $null) { $utenNavn.Add($tabell + "." + $f) }
                else { [void]$nyeNavn.Append($tabell + ";" + $f + ";" + ($n -join ";") + $nl) }
                [void]$kjente.Add($tabell + "|" + $f)
            }
        }
        if ($antall -gt 0) {
            $i = $tekst.IndexOf('"Kolonner": [')
            $slutt = $tekst.IndexOf($lf + "  ]", $i)
            if ($i -lt 0 -or $slutt -lt 0) { throw ($fil.Name + ": finner ikke slutten av Kolonner") }
            $tekst = $tekst.Insert($slutt, $sb.ToString())
            [System.IO.File]::WriteAllText($fil.FullName, $tekst, $utf8)
        }
        Write-Host ("{0} ({1}): {2} felt lagt til, {3} felt i tabellen" -f $fil.FullName.Substring($Rot.Length + 1), $tabell, $antall, $alle.Count)
    }
}

if ($nyeNavn.Length -gt 0) {
    if (-not $csvTekst.EndsWith($nl)) { $csvTekst += $nl }
    [System.IO.File]::WriteAllText($csv, $csvTekst + $nyeNavn.ToString(), $utf8)
    Write-Host ("vb_feltnavn.csv: {0} nye feltnavn" -f ($nyeNavn.ToString() -split "`n").Length)
}
if ($utenNavn.Count -gt 0) { Write-Host ("Uten navn i Visma Business-installasjonen: " + ($utenNavn -join ", ")) }
