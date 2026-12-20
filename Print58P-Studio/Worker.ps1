param([Parameter(Mandatory=$true)][string]$Request)
$ErrorActionPreference='Stop'
$result = "$Request.result"
try {
    . (Join-Path $PSScriptRoot 'Core.ps1')
    $r = Get-Content -LiteralPath $Request -Raw -Encoding UTF8 | ConvertFrom-Json
    [byte[]]$payload = New-ReceiptBytes -Text $r.text -EncodingName $r.encoding -Page ([int]$r.page) -Lines ([int]$r.lines)
    if ($r.mode -eq 'COM') {
        Send-SerialBytes -Port $r.target -Baud ([int]$r.baud) -Bytes $payload
        $message = "Enviado à porta $($r.target): $($payload.Length) bytes. Confirme no papel."
    } elseif ($r.mode -eq 'RAW') {
        $job = Send-RawBytes -Printer $r.target -Bytes $payload
        $message = "Trabalho $job aceito pelo spooler. Confirme no papel."
    } else { throw 'Modo inválido.' }
    @{ ok=$true; message=$message } | ConvertTo-Json -Compress | Set-Content -LiteralPath $result -Encoding UTF8
    exit 0
} catch {
    @{ ok=$false; message=$_.Exception.Message } | ConvertTo-Json -Compress | Set-Content -LiteralPath $result -Encoding UTF8
    exit 1
}
