@echo off
rem Bygger Konverteringsfabrikken.exe med kompilatoren som folger med .NET Framework 4.8 i Windows.
rem Krever verken Visual Studio eller internett.
setlocal
cd /d "%~dp0"
set CSC=%WINDIR%\Microsoft.NET\Framework64\v4.0.30319\csc.exe
if not exist "%CSC%" set CSC=%WINDIR%\Microsoft.NET\Framework\v4.0.30319\csc.exe
if not exist "%CSC%" (echo Fant ikke csc.exe. Er .NET Framework 4.8 installert? & pause & exit /b 1)
"%CSC%" /nologo /target:winexe /optimize+ /out:Konverteringsfabrikken.exe /win32icon:ikon\Konverteringsfabrikken.ico /r:System.Windows.Forms.dll /r:System.Drawing.dll /r:System.Data.dll /r:System.Data.DataSetExtensions.dll /r:System.Web.Extensions.dll /r:System.Core.dll /r:System.Security.dll /r:System.Xml.dll /r:System.IO.Compression.dll src\*.cs
if errorlevel 1 (echo. & echo Bygging feilet. & pause & exit /b 1)
echo Ferdig: Konverteringsfabrikken.exe
pause
