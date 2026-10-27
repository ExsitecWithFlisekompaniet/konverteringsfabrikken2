# Konverteringsfabrikken – utviklernotater

Les denne filen først når du skal endre programmet. Den gjelder både for utviklere og for Claude, som leser `CLAUDE.md` automatisk. Brukerdokumentasjonen ligger i `README.md` og brukerveiledningene `Brukerveiledning.pdf` (norsk), `Brukerveiledning_sv.pdf`, `Brukerveiledning_da.pdf` og `Brukerveiledning_en.pdf`.

## Hva programmet gjør

Programmet er et Windows-program (WinForms) som migrerer én firmaklient fra M3 (SQL Server) til en tom Visma Business-firmadatabase.

- **Generell motor.** Motoren leser M3 med SQL og skriver til Visma Business med `SqlBulkCopy` inne i én transaksjon per steg. Hvert steg kan i stedet lese fra en CSV- eller Excel-fil (avkrysningsboksen **Fil/SQL**).
- **Alt fagspesifikt ligger i datafiler**, ikke i koden:
  - `mapping\*.json` har ett steg per fil, og hver fil blir én knapp.
  - `mapping\avstemming.json` har avstemmingskontrollene.
  - `kodemapping\*.csv` har kodeoversetting, og nummerkartene som lages under kjøring.
  - `konfig\innstillinger.json` har tilkoblinger, nummerserier og kilde per steg (`StegKilder`).
- **Hvor du endrer.** Nye felt og nye tabeller endres nesten alltid i mapping-filene, ikke i C#.

## Tekniske rammer – må holdes

- **Plattform:** .NET Framework 4.8, **C# 5**. Grunnen er at `build.bat` bruker `csc.exe` som følger med Windows, så programmet kan bygges på migreringsserveren uten Visual Studio eller internett.
  - Ikke bruk `$"..."`, `?.`, `nameof`, `out var`, tupler, auto-property-initialisering eller `=>`-metoder.
  - `async`/`await` er lov.
- **Ingen NuGet-pakker.** Bare rammeverkets egne biblioteker:
  - `System.Data.SqlClient` til databasene.
  - `JavaScriptSerializer` (System.Web.Extensions) til JSON.
  - `ProtectedData` (System.Security) til å kryptere SQL-passordet.
  - `ZipArchive` (System.IO.Compression) og `XmlReader` (System.Xml) til å lese .xlsx. Ikke OLE DB/ACE eller Excel Interop: de er ofte ikke installert på migreringsserveren.
- **Pålogging:** M3 og Visma Business ligger på samme SQL Server-instans (`SqlInstans`) og bruker SQL Server-pålogging med én felles login (`SqlLogin`, standard `sa`). Tilkoblingsstrengene bygges i `Innstillinger.M3Tilkobling()` og `VbTilkobling()` fra instansen og `M3Database`/`VbDatabase`. Passordet lagres som `SqlPassordKryptert`, kryptert med DPAPI (CurrentUser). Klarteksten (`SqlPassord`) finnes bare i minnet og skal aldri logges eller lagres. Eldre filer med `M3Tilkobling`/`VbTilkobling` eller `M3Instans`/`VbInstans` leses inn automatisk.
- **Språk i koden:** Navnene i koden og kommentarene er på norsk. Unngå æøå i `build.bat`.
- **Fire språk i programmet (fra 1.24):** Norsk, svensk, dansk og engelsk i alle menyer, dialoger, verktøytips, meldinger, aktivitetsvinduet, loggfilen og feilmeldinger. Se «Språk – regel» under.

## Kodeoversikt (`src\`)

| Fil | Innhold |
|---|---|
| `Program.cs` | Oppstart, og stier til `konfig`, `mapping`, `kodemapping` og `logg` (alle relativt til exe-filen) |
| `Modell.cs` | `Innstillinger` (med `StegKilder`/`StegKilde` og `LagreStegKilder`, som bare skriver om den nøkkelen i filen), `NummerSerie`, `StegDef`, `KolonneDef`, `AvstemDef` og `MappingLaster` (med `LagreKolonner`, som bare erstatter `Kolonner` og `KildeSql` i mapping-filen og skriver med `Json.Skriv`: innrykk på to mellomrom, uten `\u`-koder, BOM og linjeskift som før. En fil som lagres uendret, blir byte-identisk). Egenskapsnavnene er JSON-nøklene. |
| `Transformasjoner.cs` | Transform-kjeden (`trim|lookup:x|int` osv.), oppslag i kodemapping og `Nummerkart` (M3-nøkkel → heltall, lagres i CSV) |
| `FilKilde.cs` | Leser CSV og .xlsx **rad for rad**. `FilKilde.Apne` gir en `FilLeser` (egen `IDataReader`, alle kolonner tekst): `CsvLeser` (skilletegn `;` `,` eller tab finnes fra overskriftsraden, anførselstegn og linjeskift i felt, tegnsett: BOM, ellers UTF-8 hvis hele filen er gyldig UTF-8 – sjekket i biter – ellers Windows-1252) og `ExcelLeser` (første ark med `XmlReader` rett fra zip, bare delte tekster i minnet, flyttall rundet til 15 sifre). Første rad som ikke er tom er overskrifter. `FilKilde.Les` (til `DataTable`) brukes bare av testene. |
| `Motor.cs` | `ApneKilde` (M3 med SQL eller fil, gir en `IDataReader`), `KjorSteg` (lese, transformere, nøkkelsjekk, sekvenser, bulk-skriving, prøvekjøring = rollback), `Forhandsvis`, `Valider`, `Avstem`, `TaBackup`, `TestTilkoblinger`, typekonvertering (`TilMaal`) og skjemalesing fra `sys.columns` |
| `HovedVindu.cs` | Hele grensesnittet (stegraden: Aktiv, Fil/SQL, stegknapp, Se/Endre mapping, Forhåndsvis, status), bygget i kode uten designer. Språkvalget (nedtrekksliste øverst til høyre) kaller `ByttSprak`, som lagrer valget og bygger hele vinduet på nytt (felt, logg, prøvekjøring, blafring og stegstatus beholdes). `Tabellvindu` viser forhåndsvisning og avstemming; kolonneoverskriftene er `DataColumn.Caption` (oversatt), og kolonner med `ExtendedProperties["Status"]` fargelegges. |
| `MappingVindu.cs` | Vinduet **Se/Endre mapping** (fra 1.28). `MappingVindu` er en `DataGridView` med kolonnene Navn i Visma Business (fra 1.30, skrivebeskyttet, fra `VbFeltnavn`, oppdateres når `Maal` endres), Visma Business (`Maal`), M3/Importfil og Transformasjon, med `KildeSql` under. Det står alltid `LedigeLinjer` (5) tomme linjer nederst (`FyllLedige`). `MappingRedigering` har logikken uten grensesnitt, så den testes: `M3Tekst`/`Linjer` (Kilde, `=Konstant`, `#Sekvens`), `Bygg` (feil med linjenummer, tomme linjer hoppes over, `Merknad` beholdes fra originalen) `ManglerISql` (hele ord, så alias som `Konto` regnes som funnet), `LeggTilISelect` (fra 1.29: legger manglende kolonner inn før `FROM` på øverste nivå; `Dybde` hopper over tekst i '…', [ ] og kommentarer; flere tabeller → forkortelsen fra en annen kolonne i SELECT med samme to første bokstaver; `FROM (SELECT …) t` med `t.*` → inn i den indre spørringen; APPLY/underspørring, ukjent forstavelse eller ugyldig navn → ikke lagt inn) og `Advarsler` (kolonner som fortsatt mangler i KildeSql eller i importfilen, og nøkkelfelt som ikke er mappet). Lagring skjer med `MappingLaster.LagreKolonner`. |
| `VbFeltnavn.cs` | Feltnavn i Visma Business slik brukerne ser dem, per språk (fra 1.30). Leser `konfig\vb_feltnavn.csv` (`Tabell;Felt;no;sv;da;en`, tabell `*` = kontrollkolonnene). `Navn(tabell, felt)` gir navnet på valgt språk, norsk hvis oversettelsen mangler, tom tekst for ukjent felt. Filen dekker de 165 feltene i `docs\vb_20_kontroll.json` med SQL-navn, pluss OrdTp, TrTp, AcAm, EntNo og CustTr.St (alle felt i mapping-filene). Navnene er hentet fra feltlistene på tabellsidene på doc.visma.net 20.00 (nb-no, sv-se, da-dk, en-gb), koblet til SQL-navn via filnavnet på feltsiden (for eksempel `r_c_associate_customerno.html` → CustNo). Tabellsidene viser ikke SQL-navn, så flere felt krever ett oppslag på feltsiden per felt. |
| `GitHub.cs` | `GitArkiv`: finner git.exe, kjører git uten vindu, commit, versjonsmerke og push (knappen **Push til GitHub**). Stopper hvis logg, innstillinger, nummerkart eller exe er med. `PushDialog` ligger i `HovedVindu.cs`. |
| `Versjon.cs` | Programmets versjonsnummer (`Versjon.Nummer`). Brukes i vinduet, exe-filens egenskaper, versjonsmerket på GitHub og brukerveiledningen. |
| `Sitater.cs` | Dagens sitat: leser `konfig\sitater.txt` (`sitat|hvem`), velger tilfeldig og aldri samme to ganger på rad (forrige huskes i `logg\sist_sitat.txt`). Sitatene hentes ikke fra BrainyQuote på nett: migreringsserveren har ofte ikke internett, og BrainyQuote har ikke noe åpent API for automatisk henting. Listen er håndplukket med godt dokumenterte sitater; legg til flere i filen. |
| `TvSkjerm.cs` | Aktivitetsvinduet som 60-talls-TV. Tegner skapet selv (`OnPaint`) og legger loggens TextBox inne i skjermen. En `Timer` (70 ms) lager blafringen ved å endre bakgrunnsfargen. Teksten flyttes ikke og skifter ikke farge. `TekniskFeil` (samme fil) er bildet som legges over loggen hvert 30. sekund i 2,5 sekunder (`FeilHvert`, `FeilVarer`). Mens bildet blafrer, spilles `lyd\tv_lyd.wav` i sløyfe med `System.Media.SoundPlayer.PlayLooping` (`TvSkjerm.LydFil`); feil ved avspilling ignoreres, og lyden stoppes når blafringen slås av og når kontrollen fjernes. |
| `Tema.cs` | Retro-designet: farger, `RetroKnapp` (egentegnet knapp med stilene Vanlig, Hoved, Steg, StegAv, Fare), `RetroSkap` (lyslilla ramme med tittel, tegner i `OnPaintBackground` så gjennomsiktige barn arver den) og `RetroFelt` (mørk avrundet ramme rundt TextBox/NumericUpDown). |
| `Logg.cs` | Loggfil og hendelse til vinduet, og `FeilFil` som skriver CSV med rader som feilet |
| `Sprak.cs` | Språkene (`Koder` no/sv/da/en, `Navn`, `Kultur` for tallformat), `Sett`, `T(norsk, args)` som gir teksten på valgt språk (den norske teksten er nøkkelen), `Velg` for oversettelser i mapping-filene og `VeiledningFil` (filnavnet til brukerveiledningen per språk) |
| `SprakTekster.cs` | Alle oversettelsene: `L(norsk, svensk, dansk, engelsk)`. Ny tekst i koden = ny linje her. |

### Viktige oppførsler i motoren

- **Påkrevde kolonner:** VB-kolonner som er NOT NULL, mangler standardverdi og ikke er mappet, får 0, tom tekst eller 1900-01-01.
- **Modus:**
  - `hoppOverEksisterende` leser eksisterende nøkler fra måltabellen og hopper over dem.
  - `KunHvisTom` nekter å kjøre hvis måltabellen har rader. Det brukes for hovedbok og reskontro.
- **Feil per rad:** Raden skrives til `logg\feil_*.csv`, og kjøringen fortsetter, med mindre steget har `StoppVedFeil`.
- **Nummerkart:** Lagres bare ved skarp kjøring (`LagreNummerkart`), og forkastes ved prøvekjøring og feil.
- **Backup:** Filnavn `<database>_<yyyyMMdd>___<HHmmss>.bak` (tre understreker mellom dato og klokkeslett, f.eks. `F0001_20261025___095756.bak`), ett nytt filnavn per backup. Skrives av SQL Server-tjenesten, så `BackupMappe` er en sti på SQL-serveren. `TaBackup` oppretter mappen med `xp_create_subdir` (krever sysadmin). Tom `BackupMappe` gir `SERVERPROPERTY('InstanceDefaultBackupPath')`, eller registerverdien BackupDirectory på eldre SQL Server.
- **Gjenoppretting** (`Motor.Gjenopprett`): kjøres fra `master` (`Innstillinger.MasterTilkobling()`). `RESTORE HEADERONLY` leser filen først (database, tidspunkt, type, kontrollsum). Deretter `ALTER DATABASE … SET SINGLE_USER WITH ROLLBACK IMMEDIATE`, `RESTORE DATABASE … WITH REPLACE, RECOVERY` (+ `CHECKSUM` hvis backupen har det), og `SET MULTI_USER` i `finally`. `SqlConnection.ClearAllPools()` før og etter. Ikke støttet: `WITH MOVE` (backup fra database med andre datafiler) – da gis melding om å bruke Management Studio. Filvelgeren viser denne maskinens disk, så ved ekstern SQL-instans må stien finnes på SQL-serveren (`Motor.ErLokalInstans`). Nummerkartene røres ikke av gjenopprettingen. Brukerveiledningen sier at de slettes når alt skal kjøres på nytt.
- **Kilde Fil/SQL:** `Motor.ApneKilde(steg, topp)` åpner M3 (`KildeSql` + `Sortering`) eller filen fra `inn.Kilde(steg.Id)`. `topp` > 0 = forhåndsvisning, -1 = bare overskrifter (validering). Fra fil: alle rader i filens rekkefølge, uten filteret i `KildeSql`. Kolonnene i filen må hete som `Kilde` i mappingen (`ManglendeKolonner`). Steg uten oppføring i `StegKilder` bruker SQL. Filen leses rad for rad (fra 1.21), så minnebruken er lav uansett filstørrelse. En rad som ikke kan tolkes (flere kolonner enn overskriften, anførselstegn som ikke lukkes), stopper steget med radnummeret, og steget rulles tilbake.
- **Avstemming mot fil:** `Motor.Avstem` bruker filen for kontroller der `Steg` er importert fra fil (`inn.FraFil`). `AvstemFil` summerer filen rad for rad: `FilVerdi` = `antall` eller `KOLONNE|transformasjoner`, `FilNokkel` = valgfri nøkkel på samme form. Nøkler sammenlignes som tekst, slik `LesNokkelVerdi` gir dem fra VB (år og kontonummer som heltall). Mangler `FilVerdi`, blir status «IKKE KONTROLLERT» (teller som avvik), aldri stille sammenligning mot M3. M3-tilkoblingen åpnes bare hvis en kontroll trenger den. `Valider(steg, avstemming)` sjekker at filkolonnene finnes. Testen sjekker at alle kontroller har et kjent `Steg`, og at kolonnene i `FilVerdi`/`FilNokkel` er `Kilde` i stegets mapping – oppdater avstemming.json når mappingen endres.
- **Lagring av Fil/SQL:** `HovedVindu.SettKilde` spør etter fil når krysset fjernes (forrige fil foreslås, avbryt = tilbake til SQL) og kaller `LagreStegKilder`, så felt i vinduet som ikke er lagret, ikke skrives til filen.
- **Triggere:** Kjøres ikke som standard. Det er bulk-standard, og innstillingen `KjorTriggere` overstyrer.

## Bygge og teste

- **Bygge:** `build.bat` lager `Konverteringsfabrikken.exe` i rotmappen.
- **Ikon:** `ikon\Konverteringsfabrikken.ico` bygges inn i exe-filen (`/win32icon` i `build.bat`, `ApplicationIcon` i csproj), og vinduet henter det med `Icon.ExtractAssociatedIcon`. `lag_snarvei.bat` lager snarvei på skrivebordet. Ikonet lages med `python ikon\lag_ikon.py docs\brukerveiledning\image67.png ikon` (krever Pillow).
- **Teste:** `tests\kjor_tester.bat` kompilerer og kjører `tests\Test.cs`. Testene dekker:
  - innlesing av alle JSON-filer
  - transformasjoner
  - nummerkart
  - typekonvertering
  - GitHub-arkivering: versjonsnummer, GitHub-adresse og filer som aldri skal sendes
  - TV-lyden: `lyd\tv_lyd.wav` finnes og er PCM-WAV
  - språk: alle `T("…")` i koden finnes på fire språk med samme plassholdere, mapping og avstemming er oversatt, språkvalget lagres, og alle fire brukerveiledninger finnes
  - Se/Endre mapping: linjene som vises, feil og varsler før lagring, at lagring uten endring gir byte-identiske mapping-filer, at nye kolonner legges riktig inn i SELECT i alle typer spørringer i mapping-filene, og at alle felt i mapping-filene har feltnavn på fire språk
  - avstemming mot fil: alle kontroller har gyldig `Steg` og filkolonner, og `AvstemFil` (antall og summer per nøkkel, total, feil med radnummer)
  - import fra fil: CSV (skilletegn, anførselstegn, tegnsett, radnummer i feil, stor fil på 400 000 rader), .xlsx (lages i testen), valget Fil/SQL i innstillingene og `ApneKilde` fra fil

  De krever ingen database. Oppdater forventede antall i testen når steg eller kolonner endres. Testene krever ikke at alle steg er aktive, siden det er brukerens valg i vinduet.
- **Linux/mono:** Det fungerer også, men det **må** bygges mot referanseassemblyene for .NET Framework 4.8 (`/usr/lib/mono/4.8-api`). Bygges det mot Monos egen mscorlib, velger kompilatoren nyere overloads som `TrimEnd(char)` og `TrimEnd()`, som ikke finnes i .NET 4.8. Da krasjer programmet på Windows med `MissingMethodException` (skjedde 25.10.2026 i Push til GitHub).
  ```
  A=/usr/lib/mono/4.8-api
  R="-nostdlib -lib:$A -r:$A/mscorlib.dll -r:$A/System.dll -r:$A/System.Xml.dll -r:$A/System.Windows.Forms.dll -r:$A/System.Drawing.dll -r:$A/System.Data.dll -r:$A/System.Data.DataSetExtensions.dll -r:$A/System.Web.Extensions.dll -r:$A/System.Core.dll -r:$A/System.Security.dll -r:$A/System.IO.Compression.dll"
  mcs -langversion:5 -target:winexe -win32icon:ikon/Konverteringsfabrikken.ico -out:Konverteringsfabrikken.exe $R src/*.cs
  mcs -langversion:5 -main:Test -out:test.exe $R src/*.cs tests/Test.cs && mono test.exe .
  ```
  `-langversion:5` fanger opp syntaks som Windows-kompilatoren ikke forstår. Kontroller gjerne med `ikdasm Konverteringsfabrikken.exe | grep "TrimEnd(char)"`, som ikke skal gi treff.
- **Det som ikke er testet:** Motoren er ikke kjørt mot ekte M3- eller Visma Business-databaser per versjon 1.0. Første reelle test er **Valider mapping**, deretter **Forhåndsvis** og **Prøvekjøring** mot et testfirma.

## Fakta om Visma Business (kilde: doc.visma.net, versjon 18.00, kontrollert mot 20.00)

Hele datagrunnlaget ligger i `docs\vb_schema.json`, med SQL-navn per felt, regler og behandlinger. Alle 178 feltene (inkludert kontrollkolonnene) og 22 tabellene er kontrollert mot 20.00-dokumentasjonen (oktober 2026). Resultatet per felt ligger i `docs\vb_20_kontroll.json`. SQL-navn, tabellnumre, behandlingsnumre og verdilister er de samme som i 18.00.

- **Tabeller:**
  - Grunndata: `Ac` (hovedbokskonto), `Actor` (kunder og leverandører, nøkkel `ActNo`), `Prod`, `Stc` (lager), `StcBal` (nøkkel `ProdNo`+`StcNo`)
  - Ordre: `Ord`, `OrdLn` (nøkkel `OrdNo`+`LnNo`)
  - Transaksjoner: `AcTr`, `CustTr`, `SupTr`
  - Oppslag: `Cur`, `Ctry`, `PmtTrm`, `Unit`, `TxCd`
- **Transaksjonsnøkkel:** `AcTr`, `CustTr` og `SupTr` har nøkkelen `JNo` + `EntNo`. Fabrikken bruker `JNo` = (år % 100) × 10 000 000 + M3 `JRNO`, og `EntNo` = M3 `JSNO`.
- **AcTr:**
  - `AcAm` er bokført beløp, eksklusiv mva. Debet er positiv. Kolonnen heter **ikke** `Am`.
  - `EntAm` er registrert beløp, og `CurAm` er beløp i valuta.
  - `AcYr` og `AcPr` er regnskapsår og periode. Året settes fra valuteringsdato.
  - Kunde og leverandør heter `Cust` og `Sup` i AcTr.
- **CustTr og SupTr:** `Am`, `CurAm`, restbeløp `RAm` og `RCurAm`, og status `St` (1 åpen, 2 delvis, 3 utlignet for sent, 4 utlignet i tide).
- **Ord:**
  - `OrdTp` er ordretype: 1 Normalordre, 2 Direkte, 3 Kontant, 5 Tilbud, 6 Ubehandlet osv.
  - `TrTp` er transaksjonstype og avgjør salg eller innkjøp: 1 Salg, 6 Innkjøp.
- **OrdLn:** `NoInvoAb` («Antall») er restantall, `NoOrg` er opprinnelig antall, og `NoFin` er ferdigmeldt.
- **Prod:** Har ingen priser. Salgspriser ligger i `PrDcMat`, og kostpris i `StcBal.PhCstPr`.
- **Kontrollkolonner:** Alle tabeller har `ChDt`, `ChTm`, `ChUsr`, `CreDt`, `CreTm`, `CreUsr`, `ChPrc` og `LckSt`. I 20.00-dokumentasjonen står det også to tidsstempler av typen DateTime: `ChTs` (endret) og `CreTs` (opprettet, UTC-tid). Er de NOT NULL uten standardverdi i kundens base, får de 1900-01-01 av motoren. Sjekk dette med **Valider mapping**.
- **Tekstlengder i 20.00:** `InvoNo` (AcTr, CustTr, SupTr) og `AgRef` (CustTr, SupTr) er Tekst(40). Datagrunnlaget fra 18.00 sa Tekst(20). Motoren leser lengden fra `sys.columns`, så koden påvirkes ikke.
- **Nye felt i Actor som ikke er i bruk:** e-faktura (AutoInvoice endepunkt-ID, endepunkt-skjema (EAS), e-postadresse og operatørnr). «eBusiness behandling» er merket som utgått.
- **Nummerserier:** Kunde- og leverandørnumre bør ligge i seriene i `AcInt` (Kontonr-serie).
- **Saldoer:** Etter direkte import må saldoene bygges i Visma Business:
  - «Regenerer regnskapssaldoer» (behandling 196) bygger `AcBal`, `CustCurBal` og `SupCurBal`.
  - «Regenerer lagersaldoer» (behandling 244).
- **SQL Server (VB 20.00):** Støttet er SQL Server 2017, 2019 og 2022. Express anbefales bare til test og har en grense på 10 GB per database, og full hovedbokshistorikk kan overstige det.
- **Regel – ikke bruk `XACT_ABORT`:** Visma sier at `SET XACT_ABORT` forstyrrer transaksjonshåndteringen og kan gi inkonsistente data. Motoren bruker det ikke, og det skal ikke legges til.
- **Kryptert tilkobling:** VB 20.00 støtter SSL/TLS mellom klient og SQL Server, og Visma anbefaler å slå av TLS 1.0 og 1.1. `Encrypt=True` i tilkoblingsstrengen fungerer med `System.Data.SqlClient` på .NET 4.8. Streng kryptering (TDS 8) er ikke nevnt som krav.
- **Ikke bekreftet:** Hvilket valutanummer NOK har. Visma anbefaler ISO-numerisk, altså 578.
- **Oppslagstabeller:** Feltdokumentasjonen ligger på `https://doc.visma.net/userdoc/business/20.00/nb-no/products/business/auto/reference/r_c_<tabell>_<felt>.html`. Tabellisten ligger på `r_table_all_with_numbers.html`, og behandlingene på `r_processing_all_with_numbers.html`. Tabellsidene i 20.00 viser bare norske navn, så SQL-navnet må leses på hver enkelt feltside. Kontrollkolonnene står på en egen side per tabell (`r_c_<tabell>_controlcolumns.html`).

## Fakta om M3

- **Kolonnenavn:** Har to bokstaver foran feltnavnet, for eksempel `OKCUNO`, og firma er alltid `xxCONO`. Datoer er tall på formen yyyymmdd.
- **Tabeller i bruk:** `OCUSMA`, `CIDMAS`, `CIDVEN`, `CIDADR`, `MITMAS`, `MITBAL`, `MITWHL`, `OOHEAD`, `OOLINE`, `MPHEAD`, `MPLINE`, `FCHACC`, `FGLEDG`, `FSLEDG` og `FPLEDG`. Standard skjema er `MVXJDTA`.
- **Ikke bekreftet mot kundens base:**
  - kolonnenavnene i reskontro (`ESACAM`/`ESCUAM`, `ESJRNO`/`ESJSNO`)
  - statusgrensene for åpne ordre: kundeordre `< '77'`, innkjøp `< '75'`

## Språk – regel

- **All tekst brukeren ser, går gjennom `Sprak.T("norsk tekst", args)`** (i klassene finnes en kort `T(...)`). Den norske teksten er nøkkelen. Bruk plassholdere `{0}` i stedet for å skjøte sammen tekst, så rekkefølgen kan være ulik i språkene.
- **Ny eller endret tekst:** legg inn/endre linjen i `src\SprakTekster.cs` med alle fire språk. Endres den norske teksten, er det en ny nøkkel. Testen finner alle `T("…")` i `src\*.cs` (utenom kommentarlinjer) og stopper hvis en mangler eller har andre plassholdere.
- **Mapping:** hvert steg har `Oversettelser` med `sv`, `da` og `en` for `Knapp`, `Gruppe`, `Beskrivelse` og `Merknad`; hver avstemmingskontroll har `Oversettelser` med `Navn`. Nye steg og kontroller skal ha alle språk (testen sjekker).
- **Valgt språk** lagres som `Sprak` i `innstillinger.json` (`Innstillinger.LagreSprak` skriver bare den nøkkelen) og brukes ved neste oppstart. Tall formateres etter språket (`Sprak.Kultur`).
- **Brukerveiledningene** finnes på alle fire språk og skal oppdateres ved hver versjon: innholdet ligger i `docs\brukerveiledning\innhold_no.py`, `innhold_sv.py`, `innhold_da.py` og `innhold_en.py` (samme struktur), felles oppsett i `veiledning_felles.py`. Endres den norske, endres de tre andre likt. Skjermbildene per språk lages med `sh docs/brukerveiledning/lag_skjermbilder.sh` (Linux: mono, xvfb, ImageMagick, Pillow): `Skjermbilder.cs` åpner hovedvinduet, bytter gjennom språkene med språkvalget, tar bilde av vinduet og dialogene og skriver plasseringen av de nummererte delene; `merk_skjermbilder.py` tegner nummerene. PDF-ene lages med `python docs/brukerveiledning/lag_veiledning.py` (alle fire, i programmappen). Knappen **Brukerveiledning (PDF)** åpner filen for valgt språk, og den norske hvis den mangler.
- **Utviklerveiledningen** er bare på norsk.

## Versjonsnummer – regel

- **Ett sted:** `Versjon.Nummer` i `src\Versjon.cs`. Vises øverst i vinduet («versjon 1.0»), i vindustittelen og loggen, i exe-filens egenskaper, som tag på GitHub (`v1.0`) og på forsiden av brukerveiledningen (leses av `lag_veiledning.py`).
- **Ved hver endring Tom ber om:** øk desimalen med én (1.1 → 1.2 → 1.3 …) med en gang, også når forrige versjon ikke er pushet. Oppdater tekstene på alle fire språk, lag skjermbildene og alle fire brukerveiledninger på nytt, bygg exe-filen, og legg ny exe og PDF-ene i programmappen. Legg en linje i versjonshistorikken under.
- **Hovedversjonen** (1 → 2) økes bare når Tom sier fra.
- **Status etter versjonsnummeret:** «pushet til GitHub», «ikke pushet til GitHub» eller «endret etter push». Leses fra lokal Git uten nettverk: `git config kf.pushet` (settes etter vellykket push), at taggen finnes og peker på HEAD, og at arbeidskatalogen er ren.
- **Versjonshistorikk:**
  - 1.0 (25.10.2026): første versjon sendt til GitHub, med knappen Push til GitHub, versjonsnummer og GitHub-status i vinduet.
  - 1.1 (25.10.2026): «Infor» fjernet fra vindustittel, undertittel, snarvei, README og begge veiledningene. Backup: mappen opprettes av SQL Server (`xp_create_subdir`), tom `BackupMappe` gir SQL Servers standardmappe, og bedre feilmelding ved «Operating system error». Tre understreker mellom dato og klokkeslett i backupfilnavnet.
  - 1.2 (25.10.2026): «KF» fjernet fra backupfilnavnet (`F0001_20261025___095756.bak`).
  - 1.3 (25.10.2026): Ny knapp **Gjenopprett VB-databasen**: velg .bak i backupmappen, bekreft med databasenavnet, valgfri backup først, kobler fra alle tilkoblinger og overskriver databasen.
  - 1.4 (25.10.2026): Avkrysningsboks foran hvert steg slår steget av og på. Lagres som "Aktiv" i mapping-filen (`MappingLaster.SettAktiv`, endrer bare den verdien).
  - 1.5 (25.10.2026): Teksten «Aktivitetsvindu. Kopier inn feil og mangler herfra og til Claude.» over loggvinduet.
  - 1.6 (25.10.2026): Teksten over loggvinduet endret til «Aktivitetsvinduet. …».
  - 1.7 (25.10.2026): Teksten over loggvinduet: «Aktivitetsvinduet. Kopier inn feil og mangler herfra og inn til Claude for videre utvikling.»
  - 1.8 (25.10.2026): Dagens sitat etter Push til GitHub, nytt tilfeldig sitat ved hver oppstart fra `konfig\sitater.txt`.
  - 1.9 (25.10.2026): Dagens sitat i fet skrift, større (10 pt), og midtstilt i høyden på linjen.
  - 1.10 (25.10.2026): Den lilla linjen med prøvekjøring, knapper og sitat er høyere (60 px), så sitatet får plass til tre linjer. Etter 1.9 kommer 1.10, ikke 2.0 – hovedversjonen økes bare når Tom sier fra.
  - 1.11 (25.10.2026): Alt på den lilla linjen midtstilles i høyden ut fra faktisk høyde (`MidtstillValgLinje`), uten negative marger (som ikke virker likt på Windows).
  - 1.12 (25.10.2026): Dagens sitat høyrestilt mot høyre kant av vinduet.
  - 1.13 (25.10.2026): Aktivitetsvinduet har hvit bakgrunn og sort skrift.
  - 1.14 (25.10.2026): Aktivitetsvinduet har samme lyslilla bakgrunn som linjen med prøvekjøring og sitat (`LysLilla`), med sort skrift.
  - 1.15 (25.10.2026): Aktivitetsvinduet tegnet som en TV fra 1960-tallet (`TvSkjerm.cs`): treskap, avrundet svart-hvitt-skjerm, knapper, høyttalergitter og bein. Bildet blafrer svakt i bakgrunnen (bare skjermens bakgrunn endres ±2 nyanser, sjeldne små blaff på +6; teksten står stille og beholder fargen, så den er lett å lese). Klikk på KANAL-knappen slår blafringen av og på.
  - 1.16 (25.10.2026): TV-skapet har samme lyslilla farge som linjen over. Kraftigere blafring (±7 nyanser, hyppigere blaff på +12–22). Hvert 30. sekund blafrer et «Teknisk feil»-bilde inn i 2,5 sekunder (gråtonestriper, sirkel, snø; klikk fjerner det). KANAL-knappen slår alt av og på.
  - 1.17 (25.10.2026): Hele vinduet i samme retro-design som TV-en (`Tema.cs`): knapper som TV-knappene (`RetroKnapp`), rammer som TV-skapet (`RetroSkap`), innskrivingsfelt som små mørke skjermer (`RetroFelt`). Gjelder også dialogene.
  - 1.18 (25.10.2026): Hvit bakgrunn og sort tekst i aktivitetsvinduet og innskrivingsfeltene (`TvSkjerm.SkjermFarge`/`SkjermTekst`). Blafringen gjør skjermen mørkere og er kraftigere (0–15 nyanser hele tiden, blaff på 40–70).
  - 1.19 (25.10.2026): Blafring og Teknisk feil er av når programmet starter. KANAL-knappen slår dem på og av.
  - 1.20 (26.10.2026): Ny avkrysningsboks **Fil/SQL** foran hver stegknapp. Avkrysset henter steget fra M3 med SQL, uten kryss fra en CSV- eller Excel-fil (`FilKilde.cs`) med M3-kolonnenavn som overskrifter. Filvinduet åpnes når krysset fjernes, og valg og fil huskes i `innstillinger.json` (`StegKilder`). Forhåndsvis, Valider mapping og kjøring bruker valgt kilde. `System.IO.Compression.dll` og `System.Xml.dll` lagt til i `build.bat`, `kjor_tester.bat` og csproj.
  - 1.21 (26.10.2026): Filer leses rad for rad i stedet for inn i minnet (`FilLeser`, `CsvLeser`, `ExcelLeser`), så store filer går like greit som små. Testet med 400 000 rader. Avkrysningsboksene Aktiv og Fil/SQL har samme høyde som stegknappen med ruten midtstilt, så de står på linje.
  - 1.22 (26.10.2026): **Avstem M3 mot Visma Business** avstemmer mot filen for steg som er importert fra fil. Nye felt i `avstemming.json`: `Steg`, `FilVerdi`, `FilNokkel`, utfylt for alle 12 kontrollene. Ny kolonne **Kilde** i resultatet. Ny transformasjon `positiv` (negative tall blir 0). **Valider mapping** sjekker filkolonnene til avstemmingen.
  - 1.23 (26.10.2026): Brukerveiledningen (kap. 12) og README beskriver hvordan en kollega får tilgang til repoet på GitHub og kloner, bygger og oppdaterer programmet. Ingen endring i programkoden utover versjonsnummeret.
  - 1.25 (26.10.2026): TV-lyd: mens aktivitetsvinduet blafrer, spilles en kort, lavmælt lydsnutt med brum, sus og knitring i sløyfe (`lyd\tv_lyd.wav`, 5,7 s). Lyden er laget fra bunnen av med `lyd\lag_tv_lyd.py` (numpy) og er fri å bruke. Tom ønsket «We Three (My Echo, My Shadow and Me)» med The Ink Spots, men den er opphavsrettsbeskyttet og ble ikke brukt. Verktøytipset og alle fire brukerveiledninger er oppdatert.
  - 1.26 (26.10.2026): Knappen KANAL på TV-en heter nå DON'T TURN (`TvSkjerm.KnappTekst`, samme tekst på alle språk). Verktøytipset og alle fire brukerveiledninger er oppdatert.
  - 1.27 (26.10.2026): Volumknappen (VOLUM/VOLYM/LYD/VOLUME) er fjernet fra TV-en. Høyttalergitteret går nå opp til rett under DON'T TURN-knappen. Skjermbildene i alle fire brukerveiledninger er laget på nytt.
  - 1.30 (27.10.2026): Ny første kolonne **Navn i Visma Business** i Se/Endre mapping: feltnavnet slik brukerne ser det i Visma Business, på valgt språk (`VbFeltnavn.cs`, `konfig\vb_feltnavn.csv` med 165 felt på fire språk fra doc.visma.net 20.00). Brukerveiledningene (kap. 11) og README er oppdatert.
  - 1.29 (27.10.2026): Se/Endre mapping legger nye M3-kolonner inn i SELECT i KildeSql automatisk ved lagring (`MappingRedigering.LeggTilISelect`), med tabellforkortelse ved flere tabeller og inn i den indre spørringen for reskontro. Det som ikke kan plasseres sikkert, varsles som før. Logglinje «Lagt inn i SELECT …». Brukerveiledningene (kap. 11) og README er oppdatert.
  - 1.28 (27.10.2026): Ny knapp **Se/Endre mapping** til høyre for hver stegknapp (`MappingVindu.cs`). Vinduet viser Visma Business-felt, M3-felt (eller Importfil med filnavn når steget henter fra fil) og transformasjon. Alt kan redigeres, og det står alltid fem ledige linjer nederst. `KildeSql` kan også redigeres. Lagre skriver til mapping-filen (`MappingLaster.LagreKolonner`), og steget bruker den nye mappingen med en gang. Stegraden er 752 px bred (stegknappen 230 px, Forhåndsvis flyttet til høyre), og delelinjen står på 830 px. Nytt nummer 16 og nytt avsnitt i kapittel 11 i alle fire brukerveiledninger, og skjermbilde av vinduet (`bilder\mapping_<språk>.png`).
  - 1.24 (26.10.2026): **Fire språk** – norsk, svensk, dansk og engelsk. Nedtrekksliste for språk øverst til høyre på den lilla linjen; hele programmet (menyer, dialoger, verktøytips, meldinger, logg, feilmeldinger, stegnavn og avstemmingsnavn) bytter språk med en gang, og valget huskes i `innstillinger.json` (`Sprak`). Nye filer `Sprak.cs` og `SprakTekster.cs` (283 tekster), `Oversettelser` i alle mapping-filer. Brukerveiledningen finnes på fire språk (`Brukerveiledning.pdf`, `_sv`, `_da`, `_en`) med nye skjermbilder per språk (`Skjermbilder.cs`, `merk_skjermbilder.py`, `lag_skjermbilder.sh`), og knappen åpner riktig språk. `Motor.TestTilkoblinger` gir `Tilkoblingstest` (Ok, Tekst). Forhåndsvis-knappen er bredere, og Fil/SQL har fått eget nummer (15) i veiledningen.

## GitHub-arkivering

- **Repo:** `https://github.com/ExsitecWithFlisekompaniet/konverteringsfabrikken` (privat). Adressen er standardverdi i `GitArkiv.StandardRepo`. Selve koblingen ligger i Git (`remote.origin.url`), ikke i innstillingene.
- **Knappen Push til GitHub:** Versjonen i vinduet er `Versjon.Tag` og kan ikke endres der. `git init` første gang, `add -A`, commit og annotert tag med meldingen «vX.Y: beskrivelse», og push av gjeldende gren og taggen. Feiler pushen etter at taggen er laget, kan samme versjon sendes på nytt. Er koden endret etter en lokal tag som aldri kom til GitHub (sjekkes med `git ls-remote`), flyttes taggen. Finnes taggen på GitHub, stopper programmet og ber om høyere versjonsnummer.
- **Innlogging:** Git Credential Manager i Git for Windows åpner GitHub-pålogging i nettleseren. Ingen token lagres av programmet, og adresser med `@` avvises.
- **Overlevering:** Kolleger skal få tilgang i repoet (Read/Write) og klone, ikke få en kopi av programmappen: `.git\config` har brukerens navn og e-post (`user.name`/`user.email`, satt lokalt av `PushDialog`), og mappen har logg og innstillinger. GitHub-innloggingen ligger i Windows Legitimasjonsbehandling, ikke i mappen. Beskrevet i brukerveiledningen kap. 12 og README.
- **Mappe eid av annen bruker:** Ved «dubious ownership» legges akkurat programmappen til i `safe.directory` (global Git-konfig).
- **Testet:** I Linux/mono mot et lokalt bare-repo (oktober 2026): første push, ny versjon, nytt forsøk og stopp når `logg\` ikke var ignorert. Ikke testet mot GitHub eller på Windows ennå.

## Status og videre arbeid

Versjon 1.30 (27.10.2026). Siste versjon på GitHub er v1.22; 1.23–1.30 er ikke pushet. Navnekolonnen viser bare felt som står i `konfig\vb_feltnavn.csv`; nye felt (for eksempel Actor.Ad3 eller MailAd) må legges til der. Se/Endre mapping (med automatisk SELECT) er testet med enhetstester og i Linux/mono (redigering og lagring), men ikke på Windows ennå. TV-lyden er ikke hørt på Windows ennå. Import fra fil og språkbyttet er testet med enhetstester og i Linux/mono, men ikke på Windows eller med kundens filer. De gamle bildene `docs\brukerveiledning\vindu_merket.png`, `pushdialog.png` og `gjenopprett.png` brukes ikke lenger (nye ligger i `bilder\`) og kan slettes. Oversettelsene bør leses over av noen med svensk og dansk som morsmål, særlig Visma Business-begrepene (behandlingsnavn som «Regenerer regnskapssaldoer» og «Kontonr-serie»).

Neste steg, i prioritert rekkefølge:

1. Kjør **Valider mapping** mot kundens M3 og en tom VB-base, og rett mapping-filene.
2. Bekreft kodeverdiene i `kodemapping\` mot VB-tabellene `Cur`, `Ctry`, `Unit`, `TxCd` og `PmtTrm`.
3. Legg til nye steg:
   - priser til `PrDcMat`
   - kostpris til `StcBal.PhCstPr`
   - ordrerabatter til `OrdLn.Dc1P`
   - e-post fra M3 `CEMAIL` til `Actor.MailAd`
4. Gjør utlikningen i reskontro eksakt hvis tilnærmingen per fakturanummer ikke holder.

## Arbeidsmåte for videre utvikling

Den fullstendige beskrivelsen står i `Utviklerveiledning.pdf`, som lages med `docs\brukerveiledning\lag_utviklerveiledning.py`. Kort fortalt:

- **Repo:** Prosjektet ligger i et privat Git-repo hos Exsitec. Bruk GitHub hvis dere vil bruke Claude Code i skyen. `.gitignore` holder exe-filen, `logg\`, `kodemapping\nummerkart_*.csv`, `konfig\innstillinger.json` og `CLAUDE.local.md` utenfor.
- **Innstillinger:** `konfig\innstillinger.eksempel.json` er malen. Programmet bruker den automatisk når `innstillinger.json` mangler.
- **Hver økt:** Start med «Les CLAUDE.md». Avslutt med å oppdatere denne filen: nye fakta, beslutninger og status.
- **Endringer:** Én oppgave per branch og pull request. `main` skal alltid kunne bygges.
- **Kundedata:** Ingen kundedata eller passord skal ligge i repoet eller i Claude-prosjekter.
- **Brukerveiledningene:** Bygges på nytt med `python docs\brukerveiledning\lag_veiledning.py` (alle fire språk), etter `lag_skjermbilder.sh` hvis vinduet er endret. Utviklerveiledningen med `lag_utviklerveiledning.py`. Det krever Python med reportlab og fontene Poppins og Carlito. Fontstiene i skriptet er Linux-stier og må tilpasses på Windows.
