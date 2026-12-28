@echo off
rem Builds FishingVillage.exe with the C# compiler that comes with Windows.
cd /d "%~dp0"
"%WINDIR%\Microsoft.NET\Framework64\v4.0.30319\csc.exe" /nologo /optimize /target:winexe /out:FishingVillage.exe Data.cs Game.cs Draw.cs Sound.cs Program.cs
if errorlevel 1 pause
