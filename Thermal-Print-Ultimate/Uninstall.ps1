$ErrorActionPreference='Stop'
$dest=Join-Path $env:LOCALAPPDATA 'Programs\YuriPHB\ThermalPrintUltimate2'
if((Read-Host 'Feche POS Printer Studio. Remover aplicativo 1.0.0 e atalhos? (S/N)') -notmatch '^[sS]$'){exit 0}
try{
    $menu=Join-Path ([Environment]::GetFolderPath('Programs')) 'YuriPHB'
    $desktop=[Environment]::GetFolderPath('Desktop')
    foreach($p in @((Join-Path $menu 'YuriPHB POS Printer Studio.lnk'),(Join-Path $menu 'Desinstalar POS Printer Studio.lnk'),(Join-Path $desktop 'YuriPHB POS Printer Studio.lnk'))){if(Test-Path -LiteralPath $p){Remove-Item -LiteralPath $p -Force}}
    foreach($file in @('ThermalPrintUltimate.exe','Driver.ps1','RenderPdf.ps1','LEIA-ME.txt','Uninstall.ps1','autoteste.txt','ThermalPrintUltimate.ico')){
        $p=Join-Path $dest $file;if(Test-Path -LiteralPath $p){Remove-Item -LiteralPath $p -Force}
    }
    if((Test-Path -LiteralPath $dest) -and -not(Get-ChildItem -LiteralPath $dest -Force|Select-Object -First 1)){Remove-Item -LiteralPath $dest}
    Write-Host 'POS Printer Studio removido. Filas e perfis preservados.'
}catch{Write-Host ('ERRO: '+$_.Exception.Message) -ForegroundColor Red}
Read-Host 'ENTER para fechar'|Out-Null
