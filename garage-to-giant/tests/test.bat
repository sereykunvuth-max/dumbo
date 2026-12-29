@echo off
rem Runs the tests. The screenshots end up in the folder named at the end.
cd /d "%~dp0"
set OUT=%TEMP%\GarageToGiantTest
if not exist "%OUT%" mkdir "%OUT%"
"%WINDIR%\Microsoft.NET\Framework64\v4.0.30319\csc.exe" /nologo /optimize /main:GarageToGiant.PlayTest /out:"%OUT%\PlayTest.exe" ..\Data.cs ..\Pixels.cs ..\Game.cs ..\State.cs ..\Save.cs ..\OldSaves.cs ..\Homes.cs ..\Guide.cs ..\Items.cs ..\Testing.cs ..\World.cs ..\Menus.cs ..\Art.cs ..\Draw.cs ..\Making.cs ..\Computer.cs ..\Town.cs ..\TownArt.cs ..\Rooms.cs ..\Volt.cs ..\Cafe.cs ..\Hall.cs ..\Bank.cs ..\Hud.cs ..\Faces.cs ..\People.cs ..\Daily.cs ..\Phone.cs ..\Map.cs ..\Growth.cs ..\GrowthArt.cs ..\Rival.cs ..\Sound.cs ..\Program.cs PlayTest.cs CafeTest.cs HallTest.cs BankTest.cs BaseTest.cs GuideTest.cs
if errorlevel 1 exit /b 1
"%OUT%\PlayTest.exe" "%OUT%"
set RESULT=%ERRORLEVEL%
echo Screenshots: %OUT%
exit /b %RESULT%
