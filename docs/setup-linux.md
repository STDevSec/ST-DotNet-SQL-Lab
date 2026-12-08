# Instalación en Linux

La referencia es Ubuntu 24.04. En otra distribución cambia el instalador (`dnf`, `pacman`, `zypper`); lo demás es igual.

**Necesitas:** procesador x86-64. Mínimo 4 GB de RAM, 2 núcleos y 10 GB libres; recomendado 8 GB, 4 núcleos y 20 GB. SQL Server pide al menos 2 GB de RAM.

## 1. Instala las herramientas

```bash
sudo apt update
sudo apt install -y git dotnet-sdk-10.0
```

Si `dotnet-sdk-10.0` no aparece, sigue la [guía oficial de .NET para tu distribución](https://learn.microsoft.com/dotnet/core/install/linux).

**Docker Engine y Compose:** sigue la [guía oficial para Ubuntu](https://docs.docker.com/engine/install/ubuntu/); incluye `docker-compose-plugin`. Para usar Docker sin `sudo`:

```bash
sudo usermod -aG docker "$USER"     # cierra sesión y vuelve a entrar
```

> El grupo `docker` equivale a permisos de administrador. Úsalo solo en tu propio equipo.

**Editor y cliente SQL:** [VS Code](https://code.visualstudio.com/docs/setup/linux) y [DBeaver](https://dbeaver.io/download/). En Ubuntu también: `sudo snap install code --classic` y `sudo snap install dbeaver-ce`.

## 2. Comprueba

```bash
git --version
dotnet --version          # debe empezar con 10
docker compose version
uname -m                  # debe decir x86_64
```

## 3. Enciende el laboratorio

```bash
git clone https://github.com/STDevSec/ST-DotNet-SQL-Lab.git
cd ST-DotNet-SQL-Lab
./scripts/setup.sh
docker compose up -d
docker compose ps -a      # db-init debe decir "Exited (0)"
./scripts/run.sh 01
```

Abre <http://localhost:8080/01-employees/>.

## Bash y PowerShell

| Tarea | Bash | PowerShell |
|---|---|---|
| Crear variable de entorno | `export X="valor"` | `$env:X = "valor"` |
| Leerla | `echo "$X"` | `$env:X` |
| Continuar en otra línea | `\` | `` ` `` |
| Ejecutar script | `./scripts/run.sh 01` | `./scripts/run.ps1 01` |
| curl | `curl` | `curl.exe` |

## Equipos ARM

SQL Server 2022 solo tiene imagen oficial para x86-64. Usa un SQL Server en otro equipo; ve [arquitectura de CPU](troubleshooting.md#arquitectura-de-cpu).

¿Algo falla? Revisa [solución de problemas](troubleshooting.md).
