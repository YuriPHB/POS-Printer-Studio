@echo off
setlocal
cd /d "%~dp0"
title YuriPHB Print 58P - Instalador
powershell.exe -NoProfile -ExecutionPolicy Bypass -File "%~dp0Install.ps1"
if errorlevel 1 echo Instalacao nao concluida. Confira o erro acima.
pause
