#!/usr/bin/env bash
# Crea .env con contraseñas aleatorias. No toca un .env existente.
set -euo pipefail
cd "$(dirname "$0")/.."
if [[ -f .env ]]; then echo ".env ya existe; no se modificó."; exit 0; fi
pass() { printf 'Lab_%s_9a' "$(od -An -N12 -tx1 /dev/urandom | tr -d ' \n')"; }
umask 077
sed -e "s/^MSSQL_SA_PASSWORD=.*/MSSQL_SA_PASSWORD=$(pass)/" \
    -e "s/^LAB_APP_PASSWORD=.*/LAB_APP_PASSWORD=$(pass)/" .env.example > .env
echo ".env creado. Siguiente paso: docker compose up -d"
