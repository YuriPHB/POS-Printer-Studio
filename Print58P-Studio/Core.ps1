# YuriPHB Print 58P - funções de impressão
Set-StrictMode -Version 2.0
function New-ReceiptBytes {
    param([string]$Text, [string]$EncodingName = 'ASCII', [int]$Page = 2, [int]$Lines = 3)
    if ($Text.Length -gt 16000) { throw 'Texto excede 16.000 caracteres.' }
    if ($Page -lt 0 -or $Page -gt 255 -or $Lines -lt 0 -or $Lines -gt 8) { throw 'Configuração ESC/POS inválida.' }
    $encoding = switch ($EncodingName) {
        'ASCII' { [Text.Encoding]::ASCII }
        'CP850' { [Text.Encoding]::GetEncoding(850) }
        'CP860' { [Text.Encoding]::GetEncoding(860) }
        'CP1252' { [Text.Encoding]::GetEncoding(1252) }
        default { throw 'Codificação desconhecida.' }
    }
    # Não permitir caracteres de controle arbitrários na mensagem.
    $clean = ($Text -replace '\r\n?', "`n") -replace '[\x00-\x08\x0B-\x1F\x7F]', ''
    $buffer = New-Object 'System.Collections.Generic.List[byte]'
    $buffer.AddRange([byte[]](27,64))
    if ($EncodingName -ne 'ASCII') { $buffer.AddRange([byte[]](27,116,$Page)) }
    $buffer.AddRange($encoding.GetBytes($clean))
    $buffer.Add(10)
    for ($i=0; $i -lt $Lines; $i++) { $buffer.Add(10) }
    return ,($buffer.ToArray())
}
function Send-SerialBytes {
    param([string]$Port, [int]$Baud, [byte[]]$Bytes)
    if ($Port -notmatch '^COM[1-9][0-9]{0,3}$') { throw 'Selecione uma porta COM de saída válida.' }
    if ($Baud -notin @(9600,19200,38400,57600,115200)) { throw 'Velocidade inválida.' }
    $serial = New-Object System.IO.Ports.SerialPort($Port,$Baud,'None',8,'One')
    $serial.Handshake = [System.IO.Ports.Handshake]::None
    $serial.WriteTimeout = 6000
    $serial.ReadTimeout = 2000
    try {
        $serial.Open()
        $serial.Write($Bytes,0,$Bytes.Length)
        # Aguarda uma pequena quantidade de tempo para o transporte.
        $limit=(Get-Date).AddSeconds(10)
        while ($serial.BytesToWrite -gt 0 -and (Get-Date) -lt $limit) { Start-Sleep -Milliseconds 100 }
        if ($serial.BytesToWrite -gt 0) { throw 'O buffer serial não esvaziou. Pode ter ocorrido impressão parcial.' }
        Start-Sleep -Milliseconds 500
    } finally {
        $serial.Dispose()
    }
}
function Send-RawBytes {
    param([string]$Printer,[byte[]]$Bytes)
    if (-not ('YuriPHB.RawPrint' -as [type])) {
        Add-Type -Language CSharp -TypeDefinition @'
using System;
using System.ComponentModel;
using System.Runtime.InteropServices;
namespace YuriPHB {
    public static class RawPrint {
        [StructLayout(LayoutKind.Sequential, CharSet=CharSet.Unicode)]
        public class Doc { public string pDocName; public string pOutputFile; public string pDatatype; }
        [DllImport("winspool.drv", EntryPoint="OpenPrinterW", SetLastError=true, CharSet=CharSet.Unicode)]
        static extern bool OpenPrinter(string name, out IntPtr printer, IntPtr defaults);
        [DllImport("winspool.drv", EntryPoint="StartDocPrinterW", SetLastError=true, CharSet=CharSet.Unicode)]
        static extern uint StartDocPrinter(IntPtr printer, uint level, [In] Doc doc);
        [DllImport("winspool.drv", SetLastError=true)] static extern bool StartPagePrinter(IntPtr printer);
        [DllImport("winspool.drv", SetLastError=true)] static extern bool WritePrinter(IntPtr printer, byte[] data, uint size, out uint written);
        [DllImport("winspool.drv", SetLastError=true)] static extern bool EndPagePrinter(IntPtr printer);
        [DllImport("winspool.drv", SetLastError=true)] static extern bool EndDocPrinter(IntPtr printer);
        [DllImport("winspool.drv", SetLastError=true)] static extern bool AbortPrinter(IntPtr printer);
        [DllImport("winspool.drv", SetLastError=true)] static extern bool ClosePrinter(IntPtr printer);
        static void Check(bool result) { if (!result) throw new Win32Exception(Marshal.GetLastWin32Error()); }
        public static uint Send(string name, byte[] data) {
            IntPtr h; Check(OpenPrinter(name,out h,IntPtr.Zero));
            bool started = false;
            try {
                uint job = StartDocPrinter(h,1,new Doc { pDocName="YuriPHB - ESC/POS", pDatatype="RAW" });
                Check(job != 0); started = true;
                Check(StartPagePrinter(h));
                uint count;
                Check(WritePrinter(h,data,(uint)data.Length,out count));
                if(count != data.Length) throw new InvalidOperationException("Envio parcial ao spooler.");
                Check(EndPagePrinter(h));
                Check(EndDocPrinter(h)); started = false;
                return job;
            } finally {
                if(started) AbortPrinter(h);
                ClosePrinter(h);
            }
        }
    }
}
'@
    }
    return [YuriPHB.RawPrint]::Send($Printer,$Bytes)
}
