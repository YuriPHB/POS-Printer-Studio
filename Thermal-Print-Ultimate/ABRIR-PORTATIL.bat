@echo off
setlocal
cd /d "%~dp0"
title YuriPHB Thermal Ultimate 2 - Portatil
powershell.exe -NoProfile -ExecutionPolicy Bypass -File "%~dp0Build.ps1"
if errorlevel 1 (
 pause
 exit /b 1
)
start "" "%~dp0bin\ThermalPrintUltimate.exe"
