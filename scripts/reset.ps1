# Uso: ./scripts/reset.ps1 01|02|03|04|all [-Yes]    Borra y recrea los datos. Se pierden tus cambios.
param(
    [Parameter(Mandatory)][ValidateSet('01', '02', '03', '04', 'all')][string]$Exercise,
    [switch]$Yes
)
Set-Location (Join-Path $PSScriptRoot '..')
if (-not $Yes -and (Read-Host "Se borrarán los datos de '$Exercise'. ¿Continuar? (s/N)") -ne 's') { exit 1 }
docker compose run --rm db-init reset $Exercise
