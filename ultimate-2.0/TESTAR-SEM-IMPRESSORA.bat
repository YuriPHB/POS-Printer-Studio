@echo off
setlocal
cd /d "%~dp0"
powershell.exe -NoProfile -ExecutionPolicy Bypass -File "%~dp0Build.ps1"
if errorlevel 1 (
 pause
 exit /b 1
)
start "" /wait "%~dp0bin\ThermalPrintUltimate.exe" --self-test "%~dp0bin\autoteste.txt"
set rc=%errorlevel%
if exist "%~dp0bin\autoteste.txt" type "%~dp0bin\autoteste.txt"
echo Resultado do autoteste: %rc%
pause
exit /b %rc%
