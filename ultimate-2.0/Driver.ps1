param([Parameter(Mandatory=$true)][ValidatePattern('^(COM[1-9][0-9]{0,3}|USB[0-9]{3,4})$')][string]$Port)
$ErrorActionPreference='Stop'
try {
    Import-Module PrintManagement
    $name='YuriPHB Thermal Ultimate ('+$Port+')'
    if((Get-Service Spooler).Status -ne 'Running'){throw 'O spooler está parado. Abra Serviços do Windows para verificar; não alteramos serviços automaticamente.'}
    if($Port -like 'COM*'){
        if($Port -notin [IO.Ports.SerialPort]::GetPortNames()){throw 'Porta COM não encontrada. Verifique o pareamento e porta de saída.'}
        $pn=$Port+':'
    }else{
        $pn=$Port
        if(-not(Get-PrinterPort -Name $pn -ErrorAction SilentlyContinue)){throw 'Porta USB de impressão inexistente. Conecte a impressora e instale o driver oficial primeiro.'}
    }
    $driver=Get-PrinterDriver|Where-Object{$_.Name -match '^(Generic\s*/\s*Text Only|Genérico\s*/\s*Somente Texto|Genérico\s*/\s*Apenas Texto)$'}|Select-Object -First 1
    if(-not $driver){
        foreach($candidate in @('Generic / Text Only','Genérico / Somente Texto','Genérico / Apenas Texto')){
            try{Add-PrinterDriver -Name $candidate -ErrorAction Stop}catch{}
            $driver=Get-PrinterDriver|Where-Object Name -eq $candidate|Select-Object -First 1
            if($driver){break}
        }
    }
    if(-not $driver){throw 'Driver genérico indisponível. Instale o driver oficial do modelo ou use o modo COM/TCP direto. Não desative proteções do Windows.'}
    $existing=Get-Printer -Name $name -ErrorAction SilentlyContinue
    if($existing){
        if($existing.PortName -ne $pn -or $existing.DriverName -ne $driver.Name){throw 'Uma fila existente tem outra configuração. Nenhuma alteração foi feita nela.'}
        Write-Host 'A fila já está configurada.'
    }else{
        if(-not(Get-PrinterPort -Name $pn -ErrorAction SilentlyContinue)){Add-PrinterPort -Name $pn}
        Add-Printer -Name $name -DriverName $driver.Name -PortName $pn
        $check=Get-Printer -Name $name
        if($check.PortName -ne $pn -or $check.DriverName -ne $driver.Name){throw 'Não foi possível verificar a fila.'}
        Write-Host 'Fila de texto criada. Atualize os dispositivos no painel.' -ForegroundColor Green
    }
    Write-Host 'A fila não é um driver gráfico universal; teste pelo RAW.'
}catch{Write-Host ('ERRO: '+$_.Exception.Message) -ForegroundColor Red}
Read-Host 'ENTER para fechar'|Out-Null
