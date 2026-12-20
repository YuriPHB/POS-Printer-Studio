$ErrorActionPreference='Stop'
$dest=Join-Path $env:LOCALAPPDATA 'Programs\YuriPHB\Print58P'
$files=@('App.ps1','Core.ps1','Worker.ps1','Driver.ps1','Uninstall.ps1','SelfTest.ps1','ABRIR-PORTATIL.bat','TESTAR-SEM-IMPRESSORA.bat','LEIA-ME.txt')
try {
    foreach($f in $files){if(-not (Test-Path -LiteralPath (Join-Path $PSScriptRoot $f) -PathType Leaf)){throw "Arquivo ausente: $f. Extraia o ZIP completo."}}
    $null=New-Item -ItemType Directory -Path $dest -Force
    foreach($f in $files){Copy-Item -LiteralPath (Join-Path $PSScriptRoot $f) -Destination (Join-Path $dest $f) -Force}
    $shell=New-Object -ComObject WScript.Shell
    $start=Join-Path ([Environment]::GetFolderPath('Programs')) 'YuriPHB'
    $null=New-Item -ItemType Directory -Path $start -Force
    foreach($dir in @($start,[Environment]::GetFolderPath('Desktop'))) {
        $link=$shell.CreateShortcut((Join-Path $dir 'YuriPHB Print 58P.lnk'))
        $link.TargetPath=Join-Path $dest 'ABRIR-PORTATIL.bat'
        $link.WorkingDirectory=$dest
        $link.Description='Configuração e terminal ESC/POS para Print 58P'
        $link.IconLocation="$env:SystemRoot\System32\imageres.dll,24"
        $link.Save()
    }
    $un=$shell.CreateShortcut((Join-Path $start 'Desinstalar Print 58P.lnk'))
    $un.TargetPath=Join-Path $PSHOME 'powershell.exe'
    $un.Arguments='-NoProfile -ExecutionPolicy Bypass -File "'+(Join-Path $dest 'Uninstall.ps1')+'"'
    $un.WorkingDirectory=$env:USERPROFILE
    $un.Save()
    Write-Host 'Instalação concluída. Abra YuriPHB Print 58P na área de trabalho.' -ForegroundColor Green
    Write-Host 'Nenhuma fila de impressão ou driver foi alterado nesta instalação.'
    exit 0
} catch { Write-Host ("ERRO: "+$_.Exception.Message) -ForegroundColor Red; exit 1 }
