@echo off
rem Builds GarageToGiant.exe with the C# compiler that comes with Windows.
cd /d "%~dp0"
"%WINDIR%\Microsoft.NET\Framework64\v4.0.30319\csc.exe" /nologo /optimize /target:winexe /out:GarageToGiant.exe Data.cs Pixels.cs Game.cs State.cs Save.cs OldSaves.cs Homes.cs Guide.cs Items.cs Testing.cs World.cs Menus.cs Art.cs Draw.cs Making.cs Computer.cs Town.cs TownArt.cs Rooms.cs Volt.cs Cafe.cs Hall.cs Bank.cs Hud.cs Faces.cs People.cs Daily.cs Phone.cs Map.cs Growth.cs GrowthArt.cs Rival.cs Sound.cs Program.cs
if errorlevel 1 pause
