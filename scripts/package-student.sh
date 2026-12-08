#!/usr/bin/env bash
# Uso: scripts/package-student.sh          paquete del curso (sin soluciones ni material del instructor)
#      scripts/package-student.sh exam     paquete de entrevista: solo el ejercicio 02, sin pistas
set -euo pipefail
cd "$(dirname "$0")/.."
kind="${1:-course}"
[[ "$kind" =~ ^(course|exam)$ ]] || { echo "Uso: scripts/package-student.sh [course|exam]" >&2; exit 1; }
out="dist/st-dotnet-sql-lab-$kind"
rm -rf "$out" "$out.tar.gz"
mkdir -p "$out/exercises" "$out/docs"
cp -r db frontend docker-compose.yml .env.example .gitignore .gitattributes LICENSE "$out/"
mkdir "$out/scripts"
cp scripts/{setup,run,reset}.{sh,ps1} "$out/scripts/"
for dir in exercises/*/; do
  name="$(basename "$dir")"
  [[ "$kind" == exam && "$name" != 02-inventory ]] && continue
  mkdir "$out/exercises/$name"
  cp -r "$dir/starter" "$dir/API-CONTRACT.md" "$dir/requests.http" "$out/exercises/$name/"
  if [[ "$kind" == exam ]]; then sed '/^## Pistas/,$d' "$dir/README.md"; else cat "$dir/README.md"; fi > "$out/exercises/$name/README.md"
  rm -rf "$out/exercises/$name/starter/"{bin,obj}
done
cp docs/{setup-windows,setup-linux,troubleshooting,dotnet-cli}.md "$out/docs/"
cp -r docs/images docs/database-clients "$out/docs/"
if [[ "$kind" == course ]]; then
  cp docs/{dotnet-fundamentals,sql-fundamentals}.md "$out/docs/"
  cp -r Starters.slnx .vscode "$out/"
fi
cp docs/student-readme.md "$out/README.md"
tar -czf "$out.tar.gz" -C dist "$(basename "$out")"
echo "Listo: $out.tar.gz"
