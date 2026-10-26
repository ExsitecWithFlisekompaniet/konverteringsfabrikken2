@echo off
rem Kompilerer og kjorer enhetstestene. Krever ingen database.
setlocal
cd /d "%~dp0"
set CSC=%WINDIR%\Microsoft.NET\Framework64\v4.0.30319\csc.exe
if not exist "%CSC%" set CSC=%WINDIR%\Microsoft.NET\Framework\v4.0.30319\csc.exe
"%CSC%" /nologo /target:exe /main:Test /out:test.exe /r:System.Windows.Forms.dll /r:System.Drawing.dll /r:System.Data.dll /r:System.Data.DataSetExtensions.dll /r:System.Web.Extensions.dll /r:System.Core.dll /r:System.Security.dll /r:System.Xml.dll /r:System.IO.Compression.dll ..\src\*.cs Test.cs
if errorlevel 1 (echo Kompilering feilet & pause & exit /b 1)
test.exe ".."
del test.exe
pause
