$ErrorActionPreference='Stop'
$script:count=0
function Assert-Test([bool]$Condition,[string]$Message){
    if(-not $Condition){throw "FALHOU: $Message"}
    $script:count++
    Write-Host "OK: $Message" -ForegroundColor Green
}
try {
    foreach($file in @('App.ps1','Worker.ps1','Core.ps1','Driver.ps1','SelfTest.ps1','Uninstall.ps1')){
        $tokens=$null;$errors=$null
        $null=[System.Management.Automation.Language.Parser]::ParseFile((Join-Path $PSScriptRoot $file),[ref]$tokens,[ref]$errors)
        Assert-Test ($errors.Count -eq 0) "Sintaxe: $file"
    }
    . (Join-Path $PSScriptRoot 'Core.ps1')
    $b=New-ReceiptBytes -Text "ABC" -EncodingName ASCII -Lines 2
    Assert-Test (($b -join ',') -eq '27,64,65,66,67,10,10,10') 'Inicialização ESC/POS, texto ASCII e avanço'
    $b=New-ReceiptBytes -Text "ç" -EncodingName CP850 -Page 2 -Lines 0
    Assert-Test (($b -join ',') -eq '27,64,27,116,2,135,10') 'Tabela CP850 e cedilha'
    $b=New-ReceiptBytes -Text ("X"+[char]27+"Y") -EncodingName ASCII -Lines 0
    Assert-Test (($b -join ',') -eq '27,64,88,89,10') 'Remoção de comandos de controle do texto'
    $rejected=$false
    try{New-ReceiptBytes -Text 'X' -Page 256 | Out-Null}catch{$rejected=$true}
    Assert-Test $rejected 'Tabela inválida recusada'
    $rejected=$false
    try{New-ReceiptBytes -Text ('X'*16001) | Out-Null}catch{$rejected=$true}
    Assert-Test $rejected 'Tamanho excessivo recusado'
    Write-Host "$script:count testes aprovados. Nenhuma impressão enviada."
    exit 0
} catch { Write-Host $_.Exception.Message -ForegroundColor Red; exit 1 }
