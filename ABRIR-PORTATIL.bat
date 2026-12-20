@echo off
setlocal
cd /d "%~dp0"
title YuriPHB Print 58P Studio
powershell.exe -NoProfile -STA -ExecutionPolicy Bypass -File "%~dp0App.ps1"
if errorlevel 1 pause
