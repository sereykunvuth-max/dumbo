@echo off
rem Runs the tests. The screenshots end up in the folder named at the end.
cd /d "%~dp0"
set OUT=%TEMP%\FishingVillageTest
if not exist "%OUT%" mkdir "%OUT%"
"%WINDIR%\Microsoft.NET\Framework64\v4.0.30319\csc.exe" /nologo /optimize /out:"%OUT%\PlayTest.exe" ..\Data.cs ..\Game.cs ..\Draw.cs PlayTest.cs
if errorlevel 1 exit /b 1
"%OUT%\PlayTest.exe" "%OUT%"
set RESULT=%ERRORLEVEL%
echo Screenshots: %OUT%
exit /b %RESULT%
