# Instalación en Windows

**Necesitas:** Windows 10 u 11 de 64 bits. Mínimo 8 GB de RAM, 2 núcleos y 10 GB libres; recomendado 16 GB, 4 núcleos y 20 GB. SQL Server pide al menos 2 GB de RAM.

## 1. Instala las herramientas

En PowerShell:

```powershell
winget install Git.Git
winget install Microsoft.DotNet.SDK.10
winget install Docker.DockerDesktop
winget install Microsoft.VisualStudioCode
winget install DBeaver.DBeaver.Community      # opcional
```

¿Prefieres instaladores? [Git](https://git-scm.com/downloads) · [.NET 10](https://dotnet.microsoft.com/download/dotnet/10.0) · [Docker Desktop](https://www.docker.com/products/docker-desktop/) · [VS Code](https://code.visualstudio.com/) · [DBeaver](https://dbeaver.io/download/) · [Visual Studio Community](https://visualstudio.microsoft.com/vs/community/) (opcional; marca "Desarrollo de ASP.NET y web").

**WSL2:** Docker Desktop lo usa para correr contenedores Linux. Si te lo pide, abre PowerShell como administrador, ejecuta `wsl --install` y reinicia.

**Licencia:** Docker Desktop es gratis para uso personal, educación y empresas pequeñas. Revisa sus condiciones si lo usarás en una empresa grande.

## 2. Comprueba

Cierra y abre PowerShell:

```powershell
git --version
dotnet --version          # debe empezar con 10
docker compose version
```

## 3. Enciende el laboratorio

```powershell
git clone https://github.com/STDevSec/ST-DotNet-SQL-Lab.git
cd ST-DotNet-SQL-Lab
Set-ExecutionPolicy -Scope Process Bypass     # permite los scripts solo en esta ventana
./scripts/setup.ps1
docker compose up -d
docker compose ps -a                          # db-init debe decir "Exited (0)"
./scripts/run.ps1 01
```

Abre <http://localhost:8080/01-employees/>.

## Variables de entorno en PowerShell

```powershell
$env:MI_VARIABLE = "valor"     # crear, solo en esta ventana
$env:MI_VARIABLE               # leer
```

## Equipos ARM (Snapdragon)

SQL Server 2022 solo tiene imagen oficial para x86-64. En ARM puede fallar o ser muy lento. Usa un SQL Server en otro equipo x86-64; ve [arquitectura de CPU](troubleshooting.md#arquitectura-de-cpu).

¿Algo falla? Revisa [solución de problemas](troubleshooting.md).
