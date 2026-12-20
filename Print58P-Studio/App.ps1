$ErrorActionPreference='Stop'
Add-Type -AssemblyName System.Windows.Forms
Add-Type -AssemblyName System.Drawing
[Windows.Forms.Application]::EnableVisualStyles()
$script:job = $null
$script:request = $null
$script:deadline = $null
$script:configDir = Join-Path $env:LOCALAPPDATA 'YuriPHB-Print58P'
$script:logFile = Join-Path $script:configDir 'diagnostico.log'
$null = New-Item -ItemType Directory -Path $script:configDir -Force
$script:settingsFile = Join-Path $script:configDir 'config.json'
$script:cfg = $null
try { if (Test-Path -LiteralPath $script:settingsFile) { $script:cfg = Get-Content -Raw -LiteralPath $script:settingsFile -Encoding UTF8 | ConvertFrom-Json } } catch {}
$form = New-Object Windows.Forms.Form
$form.Text='YuriPHB | Print 58P Studio 1.0'
$form.ClientSize=New-Object Drawing.Size(860,700)
$form.MinimumSize=New-Object Drawing.Size(875,735)
$form.StartPosition='CenterScreen'
$form.AutoScaleMode='Dpi'
$form.BackColor=[Drawing.Color]::FromArgb(238,242,246)
$form.Font=New-Object Drawing.Font('Segoe UI',10)
$form.AutoScroll=$true
function New-Label($text,$x,$y,$w,$h) {
    $c=New-Object Windows.Forms.Label
    $c.Text=$text; $c.SetBounds($x,$y,$w,$h)
    $c.ForeColor=[Drawing.Color]::FromArgb(30,45,60)
    $form.Controls.Add($c); return $c
}
function New-Button($text,$x,$y,$w,$h) {
    $c=New-Object Windows.Forms.Button
    $c.Text=$text; $c.SetBounds($x,$y,$w,$h)
    $c.BackColor=[Drawing.Color]::White
    $form.Controls.Add($c); return $c
}
function New-Combo($x,$y,$w) {
    $c=New-Object Windows.Forms.ComboBox
    $c.SetBounds($x,$y,$w,28); $c.DropDownStyle='DropDownList'
    $form.Controls.Add($c); return $c
}
function Set-Items($combo,$values,$preferred) {
    $combo.Items.Clear()
    foreach($v in @($values)) { if ($null -ne $v -and "$v" -ne '') { $null=$combo.Items.Add([string]$v) } }
    if ($preferred -and $combo.Items.Contains([string]$preferred)) { $combo.SelectedItem=[string]$preferred }
    elseif($combo.Items.Count -eq 1) { $combo.SelectedIndex=0 }
}
$title=New-Label 'Print 58P Studio' 22 14 510 35
$title.Font=New-Object Drawing.Font('Segoe UI',21,[Drawing.FontStyle]::Bold)
$null=New-Label 'Bluetooth SPP / ESC-POS | Windows 10 e 11 | YuriPHB LAB' 24 53 740 24
$null=New-Label 'CONEXÃO E IMPRESSORA' 24 90 420 24
$refresh=New-Button 'Atualizar dispositivos' 24 118 170 32
$bluetooth=New-Button 'Bluetooth / COM' 200 118 170 32
$win=New-Button 'Impressoras do Windows' 376 118 220 32
$null=New-Label 'Porta COM de saída' 24 162 220 22
$port=New-Combo 24 186 220
$null=New-Label 'Velocidade (baud)' 260 162 180 22
$baud=New-Combo 260 186 140
Set-Items $baud @(9600,19200,38400,57600,115200) '9600'
$setup=New-Button 'Criar fila Windows (admin)' 422 184 255 32
$null=New-Label 'Fila de impressão instalada' 24 230 350 24
$queue=New-Combo 24 254 390
$default=New-Button 'Definir como padrão' 425 252 180 32
$openqueue=New-Button 'Abrir fila' 611 252 135 32
$defaultLabel=New-Label 'Padrão atual: consultando...' 24 287 595 24
$props=New-Button 'Preferências' 630 283 206 32
$null=New-Label 'TERMINAL DE IMPRESSÃO' 24 321 450 22
$null=New-Label 'Destino' 24 347 180 22
$mode=New-Combo 24 370 210
Set-Items $mode @('COM','RAW') 'COM'
$null=New-Label 'Codificação' 250 347 170 22
$encoding=New-Combo 250 370 155
Set-Items $encoding @('ASCII','CP850','CP860','CP1252') 'ASCII'
$null=New-Label 'Tabela ESC t (decimal)' 420 347 220 22
$page=New-Object Windows.Forms.NumericUpDown
$page.SetBounds(420,370,98,27);$page.Minimum=0;$page.Maximum=255;$page.Value=2
$form.Controls.Add($page)
$null=New-Label 'Avanço de linhas' 545 347 200 22
$lines=New-Object Windows.Forms.NumericUpDown
$lines.SetBounds(545,370,80,27);$lines.Minimum=0;$lines.Maximum=8;$lines.Value=3
$form.Controls.Add($lines)
$editor=New-Object Windows.Forms.TextBox
$editor.SetBounds(24,410,812,112)
$editor.Multiline=$true;$editor.ScrollBars='Both';$editor.WordWrap=$false;$editor.MaxLength=16000
$editor.Font=New-Object Drawing.Font('Consolas',11)
$editor.Text="YuriPHB LAB`r`nPRINT 58P - TESTE`r`n--------------------------------`r`n12345678901234567890123456789012`r`nBluetooth / ESC-POS`r`n--------------------------------"
$form.Controls.Add($editor)
$send=New-Button 'Imprimir texto' 24 532 160 37
$send.BackColor=[Drawing.Color]::FromArgb(0,98,132);$send.ForeColor=[Drawing.Color]::White;$send.FlatStyle='Flat'
$test=New-Button 'Teste ASCII' 192 532 130 37
$accent=New-Button 'Teste de acentos' 330 532 154 37
$save=New-Button 'Salvar perfil' 492 532 130 37
$report=New-Button 'Abrir diagnóstico' 630 532 206 37
$status=New-Object Windows.Forms.TextBox
$status.SetBounds(24,582,812,88);$status.Multiline=$true;$status.ReadOnly=$true;$status.ScrollBars='Vertical'
$form.Controls.Add($status)
function Log([string]$msg) {
    $line='['+(Get-Date -Format 'HH:mm:ss')+'] '+$msg
    $status.AppendText($line+"`r`n")
    try {
        if ((Test-Path -LiteralPath $script:logFile) -and (Get-Item -LiteralPath $script:logFile).Length -gt 1000000) { Remove-Item -LiteralPath $script:logFile -Force }
        Add-Content -LiteralPath $script:logFile -Value $line -Encoding UTF8
    } catch {}
}
function Show-Error([string]$msg) { Log "Erro: $msg"; [Windows.Forms.MessageBox]::Show($form,$msg,'Print 58P','OK','Warning') | Out-Null }
function Refresh-Devices {
    $previousPort=$port.SelectedItem
    $previousQueue=$queue.SelectedItem
    if (-not $previousPort -and $script:cfg) { $previousPort=$script:cfg.port }
    if (-not $previousQueue -and $script:cfg) { $previousQueue=$script:cfg.queue }
    $names=@([System.IO.Ports.SerialPort]::GetPortNames() | Sort-Object)
    Set-Items $port $names $previousPort
    try {
        $printers=@(Get-CimInstance Win32_Printer -OperationTimeoutSec 6 | Sort-Object Name)
        Set-Items $queue @($printers | ForEach-Object Name) $previousQueue
        $d=$printers | Where-Object Default | Select-Object -First 1
        $defaultLabel.Text='Padrão atual: '+$(if ($d) {$d.Name} else {'não definido'})
    } catch { Log ('Falha ao consultar filas: '+$_.Exception.Message) }
    Log ('Portas detectadas: '+$(if($names.Count){$names -join ', '}else{'nenhuma'})+'. Escolha a porta Bluetooth de SAÍDA.')
    try {
        $pnps=Get-CimInstance Win32_PnPEntity -Filter "PNPClass = 'Ports'" -OperationTimeoutSec 5
        foreach($p in $pnps){ if($p.Name){Log ([string]$p.Name)} }
    } catch {}
}
function Require-Port {
    if (-not $port.SelectedItem) { throw 'Selecione a porta COM de saída. Abra Bluetooth / COM caso não apareça.' }
    return [string]$port.SelectedItem
}
function Require-Queue {
    if (-not $queue.SelectedItem) { throw 'Selecione uma fila de impressão existente.' }
    return [string]$queue.SelectedItem
}
function Busy([bool]$active) {
    foreach($c in @($refresh,$bluetooth,$win,$setup,$default,$openqueue,$props,$send,$test,$accent,$save,$port,$queue,$mode,$baud,$encoding,$page,$lines,$editor)) { $c.Enabled=-not $active }
}
function Clear-Request {
    if ($script:request) {
        Remove-Item -LiteralPath $script:request,("$script:request.result") -Force -ErrorAction SilentlyContinue
        $script:request=$null
    }
}
function Start-Print([string]$message,[string]$code) {
    if ($script:job) { return }
    try {
        $kind=[string]$mode.SelectedItem
        $target=if($kind -eq 'COM'){Require-Port}else{Require-Queue}
        if ($kind -eq 'RAW' -and $target -notlike 'YuriPHB Print 58P (*') {
            $answer=[Windows.Forms.MessageBox]::Show($form,"Enviar comandos ESC/POS à fila '$target'? Use somente impressoras compatíveis.",'Confirmar destino','YesNo','Question')
            if ($answer -ne 'Yes') { return }
        }
        if ([string]::IsNullOrWhiteSpace($message)) { throw 'Digite o texto a imprimir.' }
        $script:request=Join-Path $script:configDir ('job-'+[Guid]::NewGuid().ToString('N')+'.json')
        @{mode=$kind; target=$target; baud=[int]$baud.SelectedItem; encoding=$code; page=[int]$page.Value; lines=[int]$lines.Value; text=$message} |
            ConvertTo-Json -Compress | Set-Content -LiteralPath $script:request -Encoding UTF8
        $worker=Join-Path $PSScriptRoot 'Worker.ps1'
        $argsLine='-NoProfile -ExecutionPolicy Bypass -File "'+$worker+'" -Request "'+$script:request+'"'
        $script:job=Start-Process -FilePath (Join-Path $PSHOME 'powershell.exe') -ArgumentList $argsLine -WindowStyle Hidden -PassThru
        $script:deadline=(Get-Date).AddSeconds(45)
        Busy $true
        Log "Enviando via $kind para $target. Aguarde..."
        $timer.Start()
    } catch { Clear-Request; Show-Error $_.Exception.Message }
}
$timer=New-Object Windows.Forms.Timer
$timer.Interval=300
$timer.Add_Tick({
    if (-not $script:job) { $timer.Stop(); return }
    if ($script:job.HasExited) {
        $timer.Stop()
        try {
            $r=Get-Content -LiteralPath "$script:request.result" -Raw -Encoding UTF8 | ConvertFrom-Json
            if($r.ok){Log $r.message}else{Show-Error $r.message}
        } catch { Show-Error 'O processo de impressão encerrou sem resultado. Confira a porta, a fila e o papel.' }
        $script:job.Dispose();$script:job=$null;Clear-Request;Busy $false
    } elseif ((Get-Date) -gt $script:deadline) {
        $timer.Stop()
        try { $script:job.Kill();$null=$script:job.WaitForExit(2000) } catch {}
        $script:job.Dispose();$script:job=$null;Clear-Request;Busy $false
        Show-Error 'Tempo limite excedido. Pode haver impressão parcial ou trabalho pendente na fila. Confira antes de tentar novamente.'
    }
})
$refresh.Add_Click({try{Refresh-Devices}catch{Show-Error $_.Exception.Message}})
$bluetooth.Add_Click({
    try { Start-Process 'ms-settings:bluetooth'; Start-Process control.exe -ArgumentList 'bthprops.cpl' } catch { Show-Error $_.Exception.Message }
    Log 'Em Configurações > Bluetooth > Mais configurações de Bluetooth > Portas COM, identifique a porta de saída da 58P.'
})
$win.Add_Click({try{Start-Process 'ms-settings:printers'}catch{Show-Error $_.Exception.Message}})
$setup.Add_Click({
    try {
        $p=Require-Port
        $confirm=[Windows.Forms.MessageBox]::Show($form,"Criar fila de texto na porta $p? Confirme que é a porta de SAÍDA da impressora. O Windows solicitará permissão administrativa.",'Criar fila','YesNo','Question')
        if($confirm -ne 'Yes'){return}
        $driverScript=Join-Path $PSScriptRoot 'Driver.ps1'
        Start-Process (Join-Path $PSHOME 'powershell.exe') -Verb RunAs -ArgumentList ('-NoProfile -ExecutionPolicy Bypass -File "'+$driverScript+'" -Port '+$p)
        Log 'Assistente iniciado. Depois de fechar a janela administrativa, clique em Atualizar dispositivos.'
    } catch { Show-Error $_.Exception.Message }
})
$default.Add_Click({
    try {
        $q=Require-Queue
        $p=Get-CimInstance Win32_Printer | Where-Object Name -eq $q | Select-Object -First 1
        if(-not $p){throw 'A fila não está mais instalada.'}
        $confirm=[Windows.Forms.MessageBox]::Show($form,"Definir '$q' como impressora padrão deste usuário?",'Impressora padrão','YesNo','Question')
        if($confirm -ne 'Yes'){return}
        $r=Invoke-CimMethod -InputObject $p -MethodName SetDefaultPrinter
        if($r.ReturnValue -ne 0){throw "Windows retornou código $($r.ReturnValue)."}
        Refresh-Devices
        if($defaultLabel.Text -eq ('Padrão atual: '+$q)){Log 'Impressora padrão confirmada.'}else{Log 'Abra as configurações e desative a opção de o Windows gerenciar a impressora padrão.'}
    } catch { Show-Error $_.Exception.Message }
})
$openqueue.Add_Click({
    try {
        $q=Require-Queue
        if($q.Contains('"')){throw 'Nome de fila inválido.'}
        Start-Process rundll32.exe -ArgumentList ('printui.dll,PrintUIEntry /o /n "'+$q+'"')
    }catch{Show-Error $_.Exception.Message}
})
$props.Add_Click({
    try {
        $q=Require-Queue
        if($q.Contains('"')){throw 'Nome de fila inválido.'}
        Start-Process rundll32.exe -ArgumentList ('printui.dll,PrintUIEntry /e /n "'+$q+'"')
    }catch{Show-Error $_.Exception.Message}
})
$send.Add_Click({Start-Print $editor.Text ([string]$encoding.SelectedItem)})
$test.Add_Click({
    $t="YuriPHB LAB`nPRINT 58P - TESTE ASCII`n--------------------------------`n12345678901234567890123456789012`n0123456789 ABCDEFG abcdefg`n"+(Get-Date -Format 'dd/MM/yyyy HH:mm')+"`n--------------------------------"
    Start-Print $t 'ASCII'
})
$accent.Add_Click({
    if($encoding.SelectedItem -eq 'ASCII'){Show-Error 'Selecione CP850, CP860 ou CP1252 e a tabela ESC t da sua impressora.';return}
    Start-Print "TESTE DE ACENTOS`nJoão, São Luís, Parnaíba`nAção, coração, segurança`ná é í ó ú ã õ ç Á É Ç" ([string]$encoding.SelectedItem)
})
$encoding.Add_SelectedIndexChanged({
    switch([string]$encoding.SelectedItem){'CP850'{$page.Value=2};'CP860'{$page.Value=3};'CP1252'{$page.Value=16}}
})
$save.Add_Click({
    try {
        @{port=[string]$port.SelectedItem;queue=[string]$queue.SelectedItem;mode=[string]$mode.SelectedItem;baud=[string]$baud.SelectedItem;encoding=[string]$encoding.SelectedItem;page=[int]$page.Value;lines=[int]$lines.Value} |
          ConvertTo-Json | Set-Content -LiteralPath $script:settingsFile -Encoding UTF8
        $script:cfg=Get-Content -LiteralPath $script:settingsFile -Raw -Encoding UTF8 | ConvertFrom-Json
        Log 'Perfil salvo para este usuário.'
    } catch { Show-Error $_.Exception.Message }
})
$report.Add_Click({try{Start-Process notepad.exe -ArgumentList ('"'+$script:logFile+'"')}catch{Show-Error $_.Exception.Message}})
$form.Add_FormClosing({
    param($sender,$eventArgs)
    if($script:job){$eventArgs.Cancel=$true;Show-Error 'Aguarde o término da operação antes de fechar.'}
})
if ($script:cfg) {
    try{
        foreach($pair in @(@($baud,$script:cfg.baud),@($mode,$script:cfg.mode),@($encoding,$script:cfg.encoding))){
            if($pair[0].Items.Contains([string]$pair[1])){$pair[0].SelectedItem=[string]$pair[1]}
        }
        $page.Value=[Math]::Max(0,[Math]::Min(255,[int]$script:cfg.page))
        $lines.Value=[Math]::Max(0,[Math]::Min(8,[int]$script:cfg.lines))
    }catch{}
}
$form.Add_Shown({Log 'Pronto. Pareie a impressora primeiro e selecione a COM de saída.';Refresh-Devices})
[void]$form.ShowDialog()
$timer.Dispose()
$form.Dispose()
