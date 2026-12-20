param(
 [Parameter(Mandatory=$true)][string]$InputFile,
 [Parameter(Mandatory=$true)][string]$OutputFile,
 [ValidateRange(1,500)][int]$Page=1,
 [ValidateSet(384,432,512,576,640,832)][int]$Width=384
)
$ErrorActionPreference='Stop'
try {
    Add-Type -AssemblyName System.Runtime.WindowsRuntime
    $null=[Windows.Storage.StorageFile,Windows.Storage,ContentType=WindowsRuntime]
    $null=[Windows.Data.Pdf.PdfDocument,Windows.Data.Pdf,ContentType=WindowsRuntime]
    $null=[Windows.Data.Pdf.PdfPageRenderOptions,Windows.Data.Pdf,ContentType=WindowsRuntime]
    $null=[Windows.Storage.Streams.InMemoryRandomAccessStream,Windows.Storage.Streams,ContentType=WindowsRuntime]
    $null=[Windows.Graphics.Imaging.BitmapEncoder,Windows.Graphics.Imaging,ContentType=WindowsRuntime]
    $asTaskGeneric=[System.WindowsRuntimeSystemExtensions].GetMethods() | Where-Object { $_.Name -eq 'AsTask' -and $_.IsGenericMethodDefinition -and $_.GetGenericArguments().Count -eq 1 -and $_.GetParameters().Count -eq 1 -and $_.GetParameters()[0].ParameterType.Name -eq 'IAsyncOperation`1' } | Select-Object -First 1
    $asTaskAction=[System.WindowsRuntimeSystemExtensions].GetMethods() | Where-Object { $_.Name -eq 'AsTask' -and -not $_.IsGenericMethod -and $_.GetParameters().Count -eq 1 -and $_.GetParameters()[0].ParameterType.Name -eq 'IAsyncAction' } | Select-Object -First 1
    if(-not $asTaskAction -or -not $asTaskGeneric){throw 'Ponte Windows Runtime indisponível.'}
    function Await-Operation($op,[type]$t){
        $task=$asTaskGeneric.MakeGenericMethod($t).Invoke($null,@($op))
        $task.GetAwaiter().GetResult()
    }
    $full=[IO.Path]::GetFullPath($InputFile)
    if((Get-Item -LiteralPath $full).Length -gt 30MB){throw 'PDF maior que 30 MB.'}
    $file=Await-Operation ([Windows.Storage.StorageFile]::GetFileFromPathAsync($full)) ([Windows.Storage.StorageFile])
    $pdf=Await-Operation ([Windows.Data.Pdf.PdfDocument]::LoadFromFileAsync($file)) ([Windows.Data.Pdf.PdfDocument])
    if($Page -gt $pdf.PageCount){throw "O PDF tem apenas $($pdf.PageCount) páginas."}
    $p=$pdf.GetPage([uint32]($Page-1))
    $stream=New-Object Windows.Storage.Streams.InMemoryRandomAccessStream
    try {
        $options=New-Object Windows.Data.Pdf.PdfPageRenderOptions
        $options.DestinationWidth=[uint32]$Width
        $options.BitmapEncoderId=[Windows.Graphics.Imaging.BitmapEncoder]::PngEncoderId
        if($p.Size.Width -le 0 -or ($p.Size.Height*$Width/$p.Size.Width) -gt 12000){throw 'Página PDF grande demais para o papel térmico.'}
        $task=$asTaskAction.Invoke($null,@($p.RenderToStreamAsync($stream,$options)))
        $task.GetAwaiter().GetResult()
        $stream.Seek(0)
        $reader=[System.IO.WindowsRuntimeStreamExtensions]::AsStreamForRead($stream)
        try { $out=[IO.File]::Create($OutputFile);try{$reader.CopyTo($out)}finally{$out.Dispose()} }finally{$reader.Dispose()}
    } finally {$p.Dispose();$stream.Dispose()}
    exit 0
} catch { Write-Error $_.Exception.Message -ErrorAction Continue;exit 1 }
