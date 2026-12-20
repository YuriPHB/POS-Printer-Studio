param([string]$OutputDir=(Join-Path $PSScriptRoot 'bin'))
$ErrorActionPreference='Stop'
try {
    $candidates=@("$env:WINDIR\Microsoft.NET\Framework64\v4.0.30319\csc.exe","$env:WINDIR\Microsoft.NET\Framework\v4.0.30319\csc.exe")
    $csc=$candidates|Where-Object{Test-Path -LiteralPath $_ -PathType Leaf}|Select-Object -First 1
    if(-not $csc){throw 'Compilador .NET Framework não encontrado. Use Windows 10/11 com .NET Framework 4.8 habilitado.'}
    $null=New-Item -ItemType Directory -Path $OutputDir -Force
    $out=Join-Path $OutputDir 'ThermalPrintUltimate.exe'
    $sources=@(Get-ChildItem -LiteralPath (Join-Path $PSScriptRoot 'src') -Filter '*.cs' | ForEach-Object FullName)
    if($sources.Count -ne 4){throw 'Extraia todos os quatro arquivos .cs do ZIP.'}
    $flags=@('/nologo','/target:winexe','/platform:anycpu','/langversion:5','/optimize+','/codepage:65001',"/out:$out",("/win32icon:"+(Join-Path $PSScriptRoot 'ThermalPrintUltimate.ico')),("/win32manifest:"+(Join-Path $PSScriptRoot 'app.manifest')),'/reference:System.dll','/reference:System.Core.dll','/reference:System.Drawing.dll','/reference:System.Windows.Forms.dll','/reference:System.Management.dll','/reference:System.Xml.dll')
    & $csc @flags @sources
    if($LASTEXITCODE -ne 0 -or -not(Test-Path -LiteralPath $out)){throw 'Falha de compilação. Confira a mensagem acima.'}
    foreach($name in @('Driver.ps1','RenderPdf.ps1','LEIA-ME.txt','Uninstall.ps1','ThermalPrintUltimate.ico')){
        Copy-Item -LiteralPath (Join-Path $PSScriptRoot $name) -Destination (Join-Path $OutputDir $name) -Force
    }
    Write-Host "EXE gerado localmente em $out" -ForegroundColor Green
    exit 0
} catch { Write-Host ('ERRO: '+$_.Exception.Message) -ForegroundColor Red;exit 1 }
