@echo off
setlocal
cd /d "%~dp0"
title YuriPHB POS Printer Studio - Instalador
powershell.exe -NoProfile -ExecutionPolicy Bypass -File "%~dp0Install.ps1"
if errorlevel 1 echo Instalacao interrompida. Veja a mensagem acima.
pause
