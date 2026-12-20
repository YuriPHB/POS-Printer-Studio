param([Parameter(Mandatory=$true)][ValidatePattern('^COM[1-9][0-9]{0,3}$')][string]$Port)
$ErrorActionPreference='Stop'
$name = 'YuriPHB Print 58P (' + $Port + ')'
try {
    Write-Host "Configurando fila: $name" -ForegroundColor Cyan
    if ($Port -notin [System.IO.Ports.SerialPort]::GetPortNames()) { throw "A porta $Port não aparece no Windows. Confira o pareamento Bluetooth." }
    Import-Module PrintManagement
    if ((Get-Service Spooler).Status -ne 'Running') { throw 'O spooler está parado. Abra Serviços e confira a configuração antes de tentar novamente.' }
    $driver = Get-PrinterDriver | Where-Object { $_.Name -match '^(Generic\s*/\s*Text Only|Genérico\s*/\s*Somente Texto|Generic\s*-\s*Text Only)$' } | Select-Object -First 1
    if (-not $driver) {
        foreach ($candidate in @('Generic / Text Only','Genérico / Somente Texto')) {
            try { Add-PrinterDriver -Name $candidate -ErrorAction Stop } catch { Write-Host "Driver $candidate indisponível neste Windows." }
            $driver = Get-PrinterDriver | Where-Object Name -eq $candidate | Select-Object -First 1
            if ($driver) { break }
        }
    }
    if (-not $driver) { throw 'Driver genérico não está no sistema. No assistente Adicionar impressora, selecione Generic / Text Only (Genérico / Somente Texto) ou obtenha o driver oficial do fabricante. Use o modo COM direto enquanto isso.' }
    $portName = $Port + ':'
    $existing = Get-Printer -Name $name -ErrorAction SilentlyContinue
    if ($existing) {
        if ($existing.PortName -ne $portName -or $existing.DriverName -ne $driver.Name) { throw 'Já existe uma fila com este nome e outra configuração. Nenhuma alteração foi feita nela.' }
        Write-Host 'Fila já configurada; nenhuma alteração necessária.'
    } else {
        if (-not (Get-PrinterPort -Name $portName -ErrorAction SilentlyContinue)) {
            Add-PrinterPort -Name $portName
        }
        Add-Printer -Name $name -DriverName $driver.Name -PortName $portName
        $check = Get-Printer -Name $name
        if ($check.PortName -ne $portName -or $check.DriverName -ne $driver.Name) { throw 'Não foi possível verificar a configuração da fila.' }
        Write-Host 'Fila criada. Teste a impressão RAW pelo painel.' -ForegroundColor Green
    }
    Write-Host 'Volte ao painel, atualize as filas e selecione a nova impressora.'
    Write-Host 'A fila usa driver de texto; não é um driver gráfico específico de 58 mm.'
} catch {
    Write-Host ("ERRO: " + $_.Exception.Message) -ForegroundColor Red
    Write-Host 'Nenhuma impressora existente é removida por este assistente.'
}
Read-Host 'Pressione ENTER para fechar' | Out-Null
