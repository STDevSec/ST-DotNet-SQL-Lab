#!/usr/bin/env bash
# Uso: init.sh              crea lo que falte (se puede repetir sin duplicar datos)
#      init.sh reset 02     borra y vuelve a crear la base de un ejercicio
#      init.sh reset all    borra y vuelve a crear las cuatro
set -euo pipefail

# ejercicio | base de datos | usuario de la aplicación
LABS=(
  "01-employees|EmployeesDB|employees_app"
  "02-inventory|InventoryDB|inventory_app"
  "03-orders|OrdersDB|orders_app"
  "04-reports|ReportsDB|reports_app"
)

sql() { /opt/mssql-tools18/bin/sqlcmd -C -b -I "$@"; }

action="${1:-init}"
target="${2:-}"
if [[ "$action" == reset && ! "$target" =~ ^(01|02|03|04|all)$ ]]; then
  echo "Indica qué reiniciar: 01, 02, 03, 04 o all" >&2
  exit 1
fi

for lab in "${LABS[@]}"; do
  IFS='|' read -r folder db user <<<"$lab"
  if [[ "$action" == reset ]]; then
    [[ "$target" == all || "$folder" == "$target"-* ]] || continue
    echo "Borrando $db"
    sql -Q "IF DB_ID('$db') IS NOT NULL BEGIN ALTER DATABASE [$db] SET SINGLE_USER WITH ROLLBACK IMMEDIATE; DROP DATABASE [$db]; END"
  fi
  echo "Preparando $db"
  sql -Q "IF DB_ID('$db') IS NULL CREATE DATABASE [$db]"
  sql -d "$db" -i "/db/$folder/schema.sql"
  sql -d "$db" -i "/db/$folder/seed.sql"
  # LAB_APP_PASSWORD llega como variable de entorno; sqlcmd la lee como $(LAB_APP_PASSWORD)
  DB_USER="$user" sql -d "$db" -i /db/app-user.sql
  DB_USER="$user" sql -d "$db" -i "/db/$folder/grants.sql"
done
echo "Listo."
