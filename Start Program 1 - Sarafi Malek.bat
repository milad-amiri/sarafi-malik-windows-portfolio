@echo off
cd /d "%~dp0"
powershell.exe -NoProfile -ExecutionPolicy Bypass -WindowStyle Hidden -File "%~dp0SuiteTools\BackupAllData.ps1" -Quiet
call "%~dp001_SarafiMalek\Run Sarafi Malek.bat"
