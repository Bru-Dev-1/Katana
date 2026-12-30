param([ValidateRange(1, 600)][int]$Minutos = 5, [switch]$Quitar)
$ErrorActionPreference = 'Stop'

Add-Type -Namespace K -Name Spi -MemberDefinition '[DllImport("user32", SetLastError = true)] public static extern bool SystemParametersInfo(int a, int v, IntPtr p, int f);'
function Set-Spi($accion, $valor) {
    if (-not [K.Spi]::SystemParametersInfo($accion, $valor, [IntPtr]::Zero, 3)) { throw "SystemParametersInfo $accion ha fallado" }
}

$clave = 'HKCU:\Control Panel\Desktop'
if (-not $Quitar -and -not (Test-Path "$PSScriptRoot\Katana.scr")) { throw 'Falta Katana.scr, ejecuta antes compilar.ps1' }
if ($Quitar) {
    Remove-ItemProperty $clave -Name 'SCRNSAVE.EXE' -ErrorAction SilentlyContinue
    'Quitado'
    return
}

Set-ItemProperty $clave -Name 'SCRNSAVE.EXE' -Value "$PSScriptRoot\Katana.scr"
Set-Spi 15 ($Minutos * 60)
# pedir contraseña al volver
Set-Spi 119 1
Set-Spi 17 1
Get-ItemProperty $clave | Select-Object SCRNSAVE.EXE, ScreenSaveActive, ScreenSaveTimeOut, ScreenSaverIsSecure | Format-List
