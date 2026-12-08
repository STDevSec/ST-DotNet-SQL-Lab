# Laboratorio de .NET y SQL Server

Las pantallas y las bases de datos ya están listas. Tú programas el backend.

1. Instala las herramientas: [Windows](docs/setup-windows.md) o [Linux](docs/setup-linux.md).
2. Crea tu `.env`: `./scripts/setup.sh` (Linux) o `./scripts/setup.ps1` (Windows).
3. Enciende la base y las pantallas: `docker compose up -d`.
4. Ejecuta tu backend. Ejemplo con el ejercicio 02: `./scripts/run.sh 02` o `./scripts/run.ps1 02`.
5. Abre <http://localhost:8080> y entra al ejercicio.

En la carpeta `exercises/` está cada ejercicio con sus instrucciones (`README.md`) y su contrato (`API-CONTRACT.md`). ¿Algo falla? Revisa [solución de problemas](docs/troubleshooting.md).
