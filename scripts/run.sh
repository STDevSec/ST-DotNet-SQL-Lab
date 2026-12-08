#!/usr/bin/env bash
# Uso: scripts/run.sh 01 [starter|solution] [watch]
# Lee .env, arma la cadena de conexión y ejecuta el backend.
set -euo pipefail
cd "$(dirname "$0")/.."
case "${1:-}" in
  01) dir=01-employees; db=EmployeesDB; user=employees_app ;;
  02) dir=02-inventory; db=InventoryDB; user=inventory_app ;;
  03) dir=03-orders;    db=OrdersDB;    user=orders_app ;;
  04) dir=04-reports;   db=ReportsDB;   user=reports_app ;;
  *) echo "Uso: scripts/run.sh 01|02|03|04 [starter|solution] [watch]" >&2; exit 1 ;;
esac
[[ -f .env ]] || { echo "Falta .env. Ejecuta scripts/setup.sh" >&2; exit 1; }
set -a; source <(tr -d '\r' < .env); set +a
export ConnectionStrings__Default="Server=localhost,${MSSQL_PORT:-1433};Database=$db;User Id=$user;Password=$LAB_APP_PASSWORD;TrustServerCertificate=True"
export Cors__AllowedOrigins__0="http://localhost:${WEB_PORT:-8080}" Cors__AllowedOrigins__1="http://127.0.0.1:${WEB_PORT:-8080}"
unset MSSQL_SA_PASSWORD
cd "exercises/$dir/${2:-starter}"
if [[ "${3:-}" == watch ]]; then exec dotnet watch run; else exec dotnet run; fi
