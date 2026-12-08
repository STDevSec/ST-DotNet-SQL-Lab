# Solución de problemas

Primero revisa tres cosas: `docker compose ps -a`, la terminal del backend y la consola del navegador (F12).

## Docker

### Docker no está ejecutándose

- **Síntoma:** `Cannot connect to the Docker daemon`.
- **Causa probable:** Docker está apagado.
- **Diagnóstico:** `docker info`.
- **Solución:** Abre Docker Desktop; en Linux, `sudo systemctl start docker`.
- **Verifica:** `docker info` muestra datos del servidor.

### Docker Compose no está instalado

- **Síntoma:** `docker: 'compose' is not a docker command`.
- **Causa probable:** Falta el plugin.
- **Diagnóstico:** `docker compose version`.
- **Solución:** Instala `docker-compose-plugin` o actualiza Docker Desktop.
- **Verifica:** El comando muestra una versión 2 o mayor.

### Problemas de memoria

- **Síntoma:** El contenedor se reinicia o sale con código 137.
- **Causa probable:** Menos de 2 GB libres.
- **Diagnóstico:** `docker stats --no-stream`.
- **Solución:** Cierra programas o dale más memoria a Docker Desktop/WSL.
- **Verifica:** `docker compose ps` dice `healthy`.

### Arquitectura de CPU

- **Síntoma:** `exec format error` o `no matching manifest`.
- **Causa probable:** Equipo ARM; la imagen es x86-64.
- **Diagnóstico:** `uname -m` o `docker info --format '{{.Architecture}}'`.
- **Solución:** Usa un SQL Server en un equipo x86-64, accesible por VPN o túnel SSH. Ejecuta ahí este `docker compose` y reenvía el puerto: `ssh -L 1433:localhost:1433 usuario@equipo`. Copia su `.env`. No publiques el 1433 en internet.
- **Verifica:** `sqlcmd` conecta a `localhost,1433`.

## SQL Server

### SQL Server no inicia

- **Síntoma:** `sqlserver` aparece `unhealthy` o `Exited`.
- **Causa probable:** Contraseña débil, poca memoria o volumen dañado.
- **Diagnóstico:** `docker compose logs sqlserver`.
- **Solución:** Corrige lo que indique el log y repite `docker compose up -d`.
- **Verifica:** `docker compose ps` dice `healthy`.

### Contraseña que no cumple los requisitos

- **Síntoma:** `Password validation failed`.
- **Causa probable:** Es corta o simple.
- **Diagnóstico:** `docker compose logs sqlserver`.
- **Solución:** Borra `.env`, ejecuta `scripts/setup` y, solo si la base nunca arrancó, `docker compose down -v`.
- **Verifica:** El log ya no muestra el error.

### Puerto 1433 ocupado

- **Síntoma:** `port is already allocated`.
- **Causa probable:** Otro SQL Server usa el puerto.
- **Diagnóstico:** `ss -ltn` o `netstat -ano`, y busca 1433.
- **Solución:** Cambia `MSSQL_PORT=14330` en `.env` y repite `docker compose up -d`. Haz lo mismo con `WEB_PORT` si el ocupado es el 8080.
- **Verifica:** `docker compose ps` muestra el puerto nuevo.

### Login failed for user (autenticación)

- **Síntoma:** `Login failed for user 'employees_app'`.
- **Causa probable:** La contraseña no coincide con `.env`.
- **Diagnóstico:** Compara la de tu conexión con `LAB_APP_PASSWORD`.
- **Solución:** Usa `scripts/run`. Si cambiaste `LAB_APP_PASSWORD`, ejecuta `docker compose up -d db-init`. La de `sa` se fija al crear el volumen: cambiarla en `.env` no la actualiza.
- **Verifica:** `/api/health` dice `connected`.

### Error de certificado

- **Síntoma:** `The certificate chain was issued by an authority that is not trusted`.
- **Causa probable:** El certificado local es autofirmado.
- **Diagnóstico:** Revisa tu cadena de conexión.
- **Solución:** Agrega `TrustServerCertificate=True` (`-C` en sqlcmd). Solo en este laboratorio.
- **Verifica:** La conexión abre.

### Error de conexión TCP o Connection refused

- **Síntoma:** `A network-related or instance-specific error` / `Connection refused`.
- **Causa probable:** SQL Server apagado o puerto incorrecto.
- **Diagnóstico:** `docker compose ps`.
- **Solución:** `docker compose up -d`. El puerto va con coma: `localhost,1433`.
- **Verifica:** `/api/health` dice `connected`.

### Timeout

- **Síntoma:** `Connection Timeout Expired`.
- **Causa probable:** SQL Server sigue arrancando o el equipo está saturado.
- **Diagnóstico:** `docker stats --no-stream`.
- **Solución:** Espera a que diga `healthy` y reintenta.
- **Verifica:** La consulta responde.

### Base de datos inexistente

- **Síntoma:** `Cannot open database`.
- **Causa probable:** `db-init` no terminó.
- **Diagnóstico:** `docker compose logs db-init`.
- **Solución:** `docker compose up -d db-init`.
- **Verifica:** El log termina en `Listo.`.

## API y pantalla

### SDK de .NET incompatible

- **Síntoma:** `NETSDK1045`.
- **Causa probable:** Tu SDK es anterior a .NET 10.
- **Diagnóstico:** `dotnet --list-sdks`.
- **Solución:** Instala el SDK 10.
- **Verifica:** `dotnet --version` empieza con 10.

### Error durante dotnet restore

- **Síntoma:** `NU1301: Unable to load the service index`.
- **Causa probable:** Sin internet, proxy o fuente mal configurada.
- **Diagnóstico:** `dotnet nuget list source`.
- **Solución:** Revisa tu red y que exista `https://api.nuget.org/v3/index.json`.
- **Verifica:** `dotnet restore` termina sin errores.

### Frontend sin datos

- **Síntoma:** "Backend desconectado".
- **Causa probable:** La API está apagada o en otro puerto.
- **Diagnóstico:** Abre `http://localhost:5001/api/health`.
- **Solución:** Enciende el backend de **ese** ejercicio. Los puertos están en `frontend/shared/config.js`.
- **Verifica:** El indicador dice "Datos disponibles".

### Problemas con CORS

- **Síntoma:** La consola dice `blocked by CORS policy`.
- **Causa probable:** Abriste la pantalla desde otra dirección.
- **Diagnóstico:** F12 → Consola.
- **Solución:** Entra por `http://localhost:8080`. Si cambiaste `WEB_PORT`, usa `scripts/run`.
- **Verifica:** La consola ya no muestra el error.

### HTTP 400

- **Síntoma:** `One or more validation errors occurred`.
- **Causa probable:** Un dato no cumple las reglas.
- **Diagnóstico:** Lee `errors` o `detail` en la respuesta.
- **Solución:** Corrige el dato según `API-CONTRACT.md`.
- **Verifica:** Responde 200 o 201.

### HTTP 404

- **Síntoma:** `Not Found`.
- **Causa probable:** El registro no existe o la ruta está mal escrita.
- **Diagnóstico:** Compara la URL con Swagger.
- **Solución:** Corrige el id o la ruta.
- **Verifica:** Responde 200.

### HTTP 409

- **Síntoma:** `Conflict`.
- **Causa probable:** Dato repetido, stock insuficiente o pedido ya cancelado.
- **Diagnóstico:** Lee `detail`.
- **Solución:** Es una regla del negocio, no una falla: cambia el dato.
- **Verifica:** Responde 200 o 201.

### HTTP 500

- **Síntoma:** `An error occurred while processing your request`.
- **Causa probable:** Excepción no controlada.
- **Diagnóstico:** Lee la terminal del backend, desde la primera línea del error.
- **Solución:** Corrige la línea indicada; usa un breakpoint.
- **Verifica:** Responde lo que dice el contrato.

### HTTP 501

- **Síntoma:** "Endpoint pendiente de implementar".
- **Causa probable:** Todavía hay un TODO ahí.
- **Diagnóstico:** Busca el número de TODO en `starter`.
- **Solución:** Prográmalo en el service **y** en el controller.
- **Verifica:** El indicador cambia.

## Empezar de cero

```bash
./scripts/reset.sh 01     # recrea un ejercicio
./scripts/reset.sh all    # recrea los cuatro
docker compose down       # apaga; conserva los datos
docker compose down -v    # apaga y BORRA todos los datos
```

> `down -v` elimina el volumen de Docker. No se puede deshacer.
