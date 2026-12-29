@echo off
rem Starts the game with the test menu on F1. It has its own save, so your real company is safe.
cd /d "%~dp0"
if not exist GarageToGiant.exe call "%~dp0build.bat"
start "" "%~dp0GarageToGiant.exe" test
