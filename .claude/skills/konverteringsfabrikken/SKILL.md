---
name: konverteringsfabrikken
description: Oppstart og avslutning av en arbeidsøkt på Konverteringsfabrikken (M3 → Visma Business / Visma NXT). Bruk når noen starter en økt, spør hvor prosjektet står, eller skal avslutte og pushe. Gjelder alle som jobber på serveren, uansett Claude-konto.
---

# Konverteringsfabrikken – arbeidsøkt

All prosjektkunnskap står i `CLAUDE.md` i prosjektmappen `C:\Exsitec\Konverteringsfabrikken`. Claude leser den automatisk når økten er åpnet med den mappen. Denne skillen er bare rutinen rundt.

Tre personer jobber på samme server med den felles Windows-brukeren `konsulent`, hver med sin egen Claude-konto. Alle pusher til `https://github.com/ExsitecWithFlisekompaniet/konverteringsfabrikken2` med samme GitHub-bruker. Bare én kan være logget inn på serveren om gangen.

## Oppstart

1. Spør hvem du jobber med i dag (fornavn), hvis det ikke er sagt. Navnet brukes i versjonshistorikken og i feltet «Utført av» ved push.
2. Sjekk Git-status med `"C:\Program Files\Git\cmd\git.exe" status -sb` og `git log --oneline -3`.
   - Står det endringer som ikke er pushet fra forrige person, si det før noe annet: hvilke filer, og hvilken versjon `src\Versjon.cs` har. Spør om de skal pushes først.
3. Gi en kort oppsummering på norsk, maks 5 linjer: gjeldende versjon (`src\Versjon.cs`), siste endring (øverste linjer i versjonshistorikken i `CLAUDE.md`), og de neste stegene fra «Status og videre arbeid».
4. Spør hva personen vil jobbe med.

## Under arbeidet

- Følg reglene i `CLAUDE.md`: C# 5, ingen NuGet, fire språk, versjonsregelen (øk desimalen ved hver endring som er bedt om, med en linje i versjonshistorikken).
- Skriv navnet på personen i versjonshistorikken, for eksempel «1.99 (02.12.2026, Kari): …».
- Ikke les eller vis `konfig\innstillinger.json`, `logg\` eller `kodemapping\nummerkart_*.csv` uten at det trengs. Passord skal aldri gjengis.
- Bygg med `build.bat` og test med `tests\kjor_tester.bat` (eller kompiler testene og kjør `.\test.exe ".."` direkte hvis batch-filen ikke finner test.exe).

## Avslutning

1. Oppdater `CLAUDE.md`: versjonshistorikken, «Status og videre arbeid» og nye fakta eller beslutninger. Neste person – og neste Claude-konto – vet bare det som står der.
2. Bygg exe-filen og kjør testene.
3. Be personen trykke **Push til GitHub** i programmet, med navnet sitt i «Utført av». Da står det aldri halvferdige endringer igjen til neste person.
4. Minn om å logge ut av Claude-appen før serveren overlates til neste.
