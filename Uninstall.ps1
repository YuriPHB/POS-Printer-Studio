$ErrorActionPreference='Stop'
$dest=Join-Path $env:LOCALAPPDATA 'Programs\YuriPHB\Print58P'
$answer=Read-Host 'Feche o painel Print 58P. Remover aplicativo e atalhos? (S/N)'
if($answer -notmatch '^[sS]$'){exit 0}
try {
    $start=Join-Path ([Environment]::GetFolderPath('Programs')) 'YuriPHB'
    $desktop=[Environment]::GetFolderPath('Desktop')
    foreach($link in @((Join-Path $start 'YuriPHB Print 58P.lnk'),(Join-Path $start 'Desinstalar Print 58P.lnk'),(Join-Path $desktop 'YuriPHB Print 58P.lnk'))){
        if(Test-Path -LiteralPath $link){Remove-Item -LiteralPath $link -Force}
    }
    foreach($file in @('App.ps1','Core.ps1','Worker.ps1','Driver.ps1','Uninstall.ps1','SelfTest.ps1','ABRIR-PORTATIL.bat','TESTAR-SEM-IMPRESSORA.bat','LEIA-ME.txt')){
        $p=Join-Path $dest $file
        if(Test-Path -LiteralPath $p){Remove-Item -LiteralPath $p -Force}
    }
    if((Test-Path -LiteralPath $dest) -and -not (Get-ChildItem -LiteralPath $dest -Force | Select-Object -First 1)){Remove-Item -LiteralPath $dest}
    Write-Host 'Aplicativo removido. As filas do Windows, o pareamento, perfil e diagnóstico foram preservados.'
} catch { Write-Host ('ERRO: '+$_.Exception.Message) -ForegroundColor Red }
Read-Host 'ENTER para fechar' | Out-Null
