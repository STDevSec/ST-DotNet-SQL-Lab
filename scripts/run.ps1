# Uso: ./scripts/run.ps1 01 [starter|solution] [-Watch]
# Lee .env, arma la cadena de conexión y ejecuta el backend.
param(
    [Parameter(Mandatory)][ValidateSet('01', '02', '03', '04')][string]$Exercise,
    [ValidateSet('starter', 'solution')][string]$Mode = 'starter',
    [switch]$Watch
)
$ErrorActionPreference = 'Stop'
$root = (Resolve-Path (Join-Path $PSScriptRoot '..')).Path
if (-not (Test-Path "$root/.env")) { throw 'Falta .env. Ejecuta scripts/setup.ps1' }
$cfg = @{ MSSQL_PORT = '1433'; WEB_PORT = '8080' }
Get-Content "$root/.env" | Where-Object { $_ -match '^\s*[A-Z_]+=' } | ForEach-Object {
    $name, $value = $_ -split '=', 2
    $cfg[$name.Trim()] = $value.Trim()
}
$lab = @{
    '01' = @('01-employees', 'EmployeesDB', 'employees_app')
    '02' = @('02-inventory', 'InventoryDB', 'inventory_app')
    '03' = @('03-orders', 'OrdersDB', 'orders_app')
    '04' = @('04-reports', 'ReportsDB', 'reports_app')
}[$Exercise]
$env:ConnectionStrings__Default = "Server=localhost,$($cfg.MSSQL_PORT);Database=$($lab[1]);User Id=$($lab[2]);Password=$($cfg.LAB_APP_PASSWORD);TrustServerCertificate=True"
$env:Cors__AllowedOrigins__0 = "http://localhost:$($cfg.WEB_PORT)"
$env:Cors__AllowedOrigins__1 = "http://127.0.0.1:$($cfg.WEB_PORT)"
Push-Location "$root/exercises/$($lab[0])/$Mode"
try { if ($Watch) { dotnet watch run } else { dotnet run } } finally { Pop-Location }
