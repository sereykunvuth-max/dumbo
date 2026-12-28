@echo off
rem Builds ShadowHarvest.exe with the C# compiler that comes with Windows.
cd /d "%~dp0"
"%WINDIR%\Microsoft.NET\Framework64\v4.0.30319\csc.exe" /nologo /optimize /target:winexe /out:ShadowHarvest.exe Game.cs Program.cs
if errorlevel 1 pause
