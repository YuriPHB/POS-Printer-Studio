$ErrorActionPreference='Stop'
$dest=Join-Path $env:LOCALAPPDATA 'Programs\YuriPHB\ThermalPrintUltimate2'
$temp=Join-Path $env:TEMP ('yuriphb-build-'+[Guid]::NewGuid().ToString('N'))
try {
    $build=Join-Path $PSScriptRoot 'Build.ps1'
    $p=Start-Process (Join-Path $PSHOME 'powershell.exe') -ArgumentList ('-NoProfile -ExecutionPolicy Bypass -File "'+$build+'" -OutputDir "'+$temp+'"') -Wait -PassThru -NoNewWindow
    if($p.ExitCode -ne 0){throw 'Não foi possível gerar o executável.'}
    $exe=Join-Path $temp 'ThermalPrintUltimate.exe'
    $report=Join-Path $temp 'autoteste.txt'
    $test=Start-Process -FilePath $exe -ArgumentList ('--self-test "'+$report+'"') -Wait -PassThru
    if(Test-Path -LiteralPath $report){Get-Content -LiteralPath $report}
    if($test.ExitCode -ne 0){throw 'Os autotestes falharam. A instalação foi interrompida.'}
    $null=New-Item -ItemType Directory -Path $dest -Force
    foreach($name in @('ThermalPrintUltimate.exe','Driver.ps1','RenderPdf.ps1','LEIA-ME.txt','Uninstall.ps1','autoteste.txt','ThermalPrintUltimate.ico')){Copy-Item -LiteralPath (Join-Path $temp $name) -Destination (Join-Path $dest $name) -Force}
    $shell=New-Object -ComObject WScript.Shell
    $menu=Join-Path ([Environment]::GetFolderPath('Programs')) 'YuriPHB'
    $null=New-Item -ItemType Directory -Path $menu -Force
    foreach($folder in @($menu,[Environment]::GetFolderPath('Desktop'))){
        $link=$shell.CreateShortcut((Join-Path $folder 'YuriPHB POS Printer Studio.lnk'))
        $link.TargetPath=Join-Path $dest 'ThermalPrintUltimate.exe';$link.WorkingDirectory=$dest;$link.Description='POS Printer Studio 1.0.0';$link.IconLocation=(Join-Path $dest 'ThermalPrintUltimate.ico')+',0';$link.Save()
    }
    $un=$shell.CreateShortcut((Join-Path $menu 'Desinstalar POS Printer Studio.lnk'))
    $un.TargetPath=Join-Path $PSHOME 'powershell.exe'
    $un.Arguments='-NoProfile -ExecutionPolicy Bypass -File "'+(Join-Path $dest 'Uninstall.ps1')+'"';$un.WorkingDirectory=$env:USERPROFILE;$un.Save()
    # Remove apenas atalhos antigos que apontam para este mesmo executável.
    foreach($folder in @($menu,[Environment]::GetFolderPath('Desktop'))){
        $old=Join-Path $folder 'YuriPHB Thermal Ultimate 2.lnk'
        if(Test-Path -LiteralPath $old){$prior=$shell.CreateShortcut($old);if($prior.TargetPath -eq (Join-Path $dest 'ThermalPrintUltimate.exe')){Remove-Item -LiteralPath $old -Force -ErrorAction SilentlyContinue}}
    }
    Write-Host 'Instalação concluída. Perfis e filas existentes foram preservados.' -ForegroundColor Green
    exit 0
}catch{Write-Host ('ERRO: '+$_.Exception.Message) -ForegroundColor Red;exit 1}
finally{if(Test-Path -LiteralPath $temp){Remove-Item -LiteralPath $temp -Recurse -Force -ErrorAction SilentlyContinue}}
