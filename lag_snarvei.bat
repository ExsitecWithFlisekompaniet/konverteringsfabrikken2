@echo off
rem Lager en snarvei til Konverteringsfabrikken.exe paa skrivebordet, med Exsitec-ikonet.
rem Kjor filen fra mappen der programmet ligger (dobbeltklikk). Krever ikke administrator.
setlocal
set "KF_MAPPE=%~dp0"
if not exist "%KF_MAPPE%Konverteringsfabrikken.exe" (echo Fant ikke Konverteringsfabrikken.exe i %KF_MAPPE% & pause & exit /b 1)
powershell -NoProfile -ExecutionPolicy Bypass -Command ^
  "$m = $env:KF_MAPPE.TrimEnd('\');" ^
  "$lnk = Join-Path ([Environment]::GetFolderPath('Desktop')) 'Konverteringsfabrikken.lnk';" ^
  "$s = (New-Object -ComObject WScript.Shell).CreateShortcut($lnk);" ^
  "$s.TargetPath = Join-Path $m 'Konverteringsfabrikken.exe';" ^
  "$s.WorkingDirectory = $m;" ^
  "$s.IconLocation = (Join-Path $m 'ikon\Konverteringsfabrikken.ico') + ',0';" ^
  "$s.Description = 'Konverteringsfabrikken - Infor M3 til Visma Business';" ^
  "$s.Save();" ^
  "Write-Host ('Snarvei laget: ' + $lnk)"
if errorlevel 1 (echo. & echo Kunne ikke lage snarveien. & pause & exit /b 1)
pause
