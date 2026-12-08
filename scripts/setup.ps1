# Crea .env con contraseñas aleatorias. No toca un .env existente.
$ErrorActionPreference = 'Stop'
Set-Location (Join-Path $PSScriptRoot '..')
if (Test-Path .env) { Write-Host '.env ya existe; no se modificó.'; exit 0 }
function New-Pass {
    $bytes = New-Object byte[] 12
    $rng = [Security.Cryptography.RandomNumberGenerator]::Create()
    $rng.GetBytes($bytes)
    'Lab_' + (-join ($bytes | ForEach-Object { $_.ToString('x2') })) + '_9a'
}
$sa = New-Pass; $app = New-Pass
$text = (Get-Content .env.example -Encoding UTF8) `
    -replace '^MSSQL_SA_PASSWORD=.*', "MSSQL_SA_PASSWORD=$sa" `
    -replace '^LAB_APP_PASSWORD=.*', "LAB_APP_PASSWORD=$app"
# Sin BOM, para que Docker Compose lo lea bien también desde Windows PowerShell 5.1
[IO.File]::WriteAllLines((Join-Path (Get-Location) '.env'), $text)
Write-Host '.env creado. Siguiente paso: docker compose up -d'
