$ErrorActionPreference = 'Stop'
$videos = "$PSScriptRoot\Videos"

Add-Type -AssemblyName System.Windows.Forms, System.Runtime.WindowsRuntime
Add-Type -Namespace K -Name Dpi -MemberDefinition '[DllImport("user32")] public static extern IntPtr SetThreadDpiAwarenessContext(IntPtr v);'
# sin esto devuelve la resolucion con el escalado aplicado
[void][K.Dpi]::SetThreadDpiAwarenessContext([IntPtr](-4))
$alturas = [Windows.Forms.Screen]::AllScreens.Bounds |
    ForEach-Object { [Math]::Max($_.Height, [Math]::Round($_.Width * 9 / 16)) } | Sort-Object -Unique

[void][Windows.Storage.StorageFile, Windows.Storage, ContentType = WindowsRuntime]
[void][Windows.Storage.StorageFolder, Windows.Storage, ContentType = WindowsRuntime]
[void][Windows.Media.Transcoding.MediaTranscoder, Windows.Media.Transcoding, ContentType = WindowsRuntime]
[void][Windows.Media.MediaProperties.MediaEncodingProfile, Windows.Media.MediaProperties, ContentType = WindowsRuntime]

$asTask = [System.WindowsRuntimeSystemExtensions].GetMethods() | Where-Object { $_.Name -eq 'AsTask' -and $_.GetParameters().Count -eq 1 }
function Wait-Op($op, $tipo, $clase = 'IAsyncOperation`1') {
    $m = $asTask | Where-Object { $_.GetParameters()[0].ParameterType.Name -eq $clase } | Select-Object -First 1
    $t = $m.MakeGenericMethod($tipo).Invoke($null, @($op))
    $t.Wait()
    if ($clase -eq 'IAsyncOperation`1') { $t.Result }
}

# de uno en uno; si hay otro en marcha se espera a que acabe
$turno = New-Object Threading.Mutex $false, 'KatanaConvertir'
try { [void]$turno.WaitOne() } catch { }

$lista = Get-ChildItem $videos -File -Recurse | Where-Object { $_.Extension -in '.mp4', '.m4v', '.mov', '.wmv' -and $_.Directory.Name -notmatch '^\d+p$' }
foreach ($f in $lista) {
    # una algo mayor ya sirve
    $hay = Get-ChildItem -LiteralPath $f.DirectoryName -Directory |
        Where-Object { $_.Name -match '^\d+p$' -and (Test-Path -LiteralPath "$($_.FullName)\$($f.BaseName).mp4") } |
        ForEach-Object { [int]$_.Name.TrimEnd('p') }
    $faltan = $alturas | Where-Object { $a = $_; -not ($hay | Where-Object { $_ -ge $a -and $_ -le $a * 1.6 }) }
    if (-not $faltan) { continue }
    if ((Get-Item $PSScriptRoot).PSDrive.Free -lt 2GB) { Write-Warning 'Queda poco disco, no convierto mas'; break }
    # uno que falle no para al resto
    try {
        $src = Wait-Op ([Windows.Storage.StorageFile]::GetFileFromPathAsync($f.FullName)) ([Windows.Storage.StorageFile])
        $info = Wait-Op ($src.Properties.GetVideoPropertiesAsync()) ([Windows.Storage.FileProperties.VideoProperties, Windows.Storage, ContentType = WindowsRuntime])
        $orig = Wait-Op ([Windows.Media.MediaProperties.MediaEncodingProfile]::CreateFromFileAsync($src)) ([Windows.Media.MediaProperties.MediaEncodingProfile])
        $fps = $orig.Video.FrameRate.Numerator / [Math]::Max(1, $orig.Video.FrameRate.Denominator)

        foreach ($alto in $faltan) {
            $dir = "$($f.DirectoryName)\${alto}p"
            # los de 60 fps tambien se pasan, a 30 gastan la mitad
            if ($info.Height -le $alto -and $fps -le 31) { continue }
            $h = [Math]::Min($alto, 2 * [Math]::Floor($info.Height / 2))
            New-Item -ItemType Directory -Force $dir | Out-Null

            $p = [Windows.Media.MediaProperties.MediaEncodingProfile]::CreateMp4('HD1080p')
            $p.Video.Height = $h
            $p.Video.Width = 2 * [Math]::Ceiling($info.Width * $h / $info.Height / 2)
            $p.Video.Bitrate = 20000000 * $h / 1080
            $p.Audio = $null

            # se escribe con otro nombre para no dejar un video a medias si se corta
            $carpeta = Wait-Op ([Windows.Storage.StorageFolder]::GetFolderFromPathAsync($dir)) ([Windows.Storage.StorageFolder])
            $dst = Wait-Op ($carpeta.CreateFileAsync("$($f.BaseName).tmp", 'ReplaceExisting')) ([Windows.Storage.StorageFile])
            $t = New-Object Windows.Media.Transcoding.MediaTranscoder
            $r = Wait-Op ($t.PrepareFileTranscodeAsync($src, $dst, $p)) ([Windows.Media.Transcoding.PrepareTranscodeResult])
            if (-not $r.CanTranscode) { Write-Warning "$($f.Name) ${alto}p: $($r.FailureReason)"; continue }
            Wait-Op ($r.TranscodeAsync()) ([double]) 'IAsyncActionWithProgress`1'
            Move-Item -LiteralPath "$dir\$($f.BaseName).tmp" "$dir\$($f.BaseName).mp4"
            "$($f.BaseName) ${alto}p"
        }
    }
    catch { Write-Warning "$($f.Name): $($_.Exception.GetBaseException().Message)" }
}

# a la papelera lo que se queda sin su video original, y fuera lo que quedo a medias
Add-Type -AssemblyName Microsoft.VisualBasic
$dirs = Get-ChildItem $videos -Directory -Recurse | Where-Object Name -match '^(\d+p|bloqueo)$'
foreach ($f in $dirs | ForEach-Object { Get-ChildItem -LiteralPath $_.FullName -File }) {
    $ext = if ($f.Directory.Name -eq 'bloqueo') { '.jpg' } else { '.mp4' }
    try {
        if ($f.Extension -eq '.tmp' -and $f.LastWriteTime -lt (Get-Date).AddHours(-1)) { Remove-Item -LiteralPath $f.FullName; continue }
        $originales = Get-ChildItem -LiteralPath $f.Directory.Parent.FullName -File | Where-Object Extension -in '.mp4', '.m4v', '.mov', '.wmv'
        if ($f.Extension -ne $ext -or $f.BaseName -in $originales.BaseName) { continue }
        [Microsoft.VisualBasic.FileIO.FileSystem]::DeleteFile($f.FullName, 'OnlyErrorDialogs', 'SendToRecycleBin')
        "Papelera: $($f.FullName)"
    }
    catch { Write-Warning "$($f.Name): $($_.Exception.Message)" }
}
