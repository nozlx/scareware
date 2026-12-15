@echo off
rem Baut Scareware.exe mit dem Compiler, der bei Windows schon dabei ist.
cd /d "%~dp0"
"%WINDIR%\Microsoft.NET\Framework64\v4.0.30319\csc.exe" /nologo /codepage:65001 /optimize+ /target:winexe /out:Scareware.exe Scareware.cs Show.cs AppFlood.cs FakeExplorer.cs
if errorlevel 1 (echo Fehler beim Bauen. & exit /b 1)
echo Fertig: Scareware.exe
