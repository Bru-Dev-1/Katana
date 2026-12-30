$ErrorActionPreference = 'Stop'
$csc = "$env:WINDIR\Microsoft.NET\Framework64\v4.0.30319\csc.exe"

$nuevo = "$PSScriptRoot\Katana.nuevo.exe"

# el exe no se puede pisar si está en marcha
if (Get-Process Katana -ErrorAction SilentlyContinue | Where-Object Path -eq "$PSScriptRoot\Katana.exe") { throw 'Cierra Katana desde la bandeja antes de compilar' }

# metadatos de WinRT, para la pantalla de bloqueo
$winmd = 'Foundation', 'Storage', 'Media', 'Graphics', 'System' | ForEach-Object { "/r:$env:WINDIR\System32\WinMetadata\Windows.$_.winmd" }

& $csc $winmd /nologo /target:winexe /optimize+ /platform:x64 /codepage:65001 `
    /r:System.Windows.Forms.dll /r:System.Drawing.dll /r:System.Runtime.dll `
    "/resource:$PSScriptRoot\matrix.frag,matrix.frag" "/win32manifest:$PSScriptRoot\app.manifest" `
    "/out:$nuevo" "$PSScriptRoot\Katana.cs" "$PSScriptRoot\Video.cs" "$PSScriptRoot\Bloqueo.cs"
if ($LASTEXITCODE) { throw 'No compila' }

$p = Start-Process $nuevo -ArgumentList '/test', "`"$PSScriptRoot\prueba.png`"" -PassThru -Wait
if ($p.ExitCode) { throw 'Compila, pero no dibuja bien' }
Move-Item $nuevo "$PSScriptRoot\Katana.exe" -Force
Copy-Item "$PSScriptRoot\Katana.exe" "$PSScriptRoot\Katana.scr"
'OK'
