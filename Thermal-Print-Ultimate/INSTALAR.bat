@echo off
setlocal
cd /d "%~dp0"
title YuriPHB Thermal Ultimate 2 - Instalador
powershell.exe -NoProfile -ExecutionPolicy Bypass -File "%~dp0Install.ps1"
if errorlevel 1 echo Instalacao interrompida. Veja a mensagem acima.
pause
