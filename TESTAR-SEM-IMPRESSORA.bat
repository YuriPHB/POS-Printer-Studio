@echo off
setlocal
cd /d "%~dp0"
title YuriPHB Print 58P - Autoteste
powershell.exe -NoProfile -ExecutionPolicy Bypass -File "%~dp0SelfTest.ps1"
pause
