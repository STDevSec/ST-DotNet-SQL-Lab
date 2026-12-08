#!/usr/bin/env bash
# Uso: scripts/reset.sh 01|02|03|04|all    Borra y recrea los datos. Se pierden tus cambios.
set -euo pipefail
cd "$(dirname "$0")/.."
[[ "${1:-}" =~ ^(01|02|03|04|all)$ ]] || { echo "Uso: scripts/reset.sh 01|02|03|04|all" >&2; exit 1; }
if [[ "${2:-}" != --yes ]]; then
  read -rp "Se borrarán los datos de '$1'. ¿Continuar? (s/N) " answer
  [[ "$answer" == [sS] ]] || exit 1
fi
docker compose run --rm db-init reset "$1"
