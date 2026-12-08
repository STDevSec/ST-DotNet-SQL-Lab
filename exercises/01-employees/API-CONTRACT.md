# Contrato de API: 01-employees

Base: `http://localhost:5001`. JSON en camelCase. Los importes son números con 2 decimales y las horas son UTC.

| Método | Ruta | Éxito |
|---|---|---|
| GET | `/api/departments` | 200 |
| GET | `/api/employees` | 200 |
| GET | `/api/employees/{id}` | 200 |
| POST | `/api/employees` | 201 |
| PUT | `/api/employees/{id}` | 200 |
| DELETE | `/api/employees/{id}` | 204 |
| GET | `/api/health` | 200 |

## GET /api/departments

Lista los departamentos por nombre. Ya está resuelto.

**Parámetros:** Ninguno.

**Respuesta 200:**

```json
[
  {
    "id": 3,
    "name": "Tecnología"
  }
]
```

**Errores:** —.

```bash
curl -X GET 'http://localhost:5001/api/departments'
```

## GET /api/employees

Lista empleados por apellido y nombre.

**Parámetros:** Query: `search` (nombre, apellido o correo) y `departmentId`; ambos opcionales.

**Respuesta 200:**

```json
[
  {
    "id": 3,
    "firstName": "Elena",
    "lastName": "Vega",
    "email": "elena.vega@example.com",
    "departmentId": 3,
    "departmentName": "Tecnología",
    "salary": 31500.0,
    "hireDate": "2019-09-02",
    "isActive": true
  }
]
```

**Errores:** 400 si `departmentId` no es un número.

```bash
curl -X GET 'http://localhost:5001/api/employees?search=elena&departmentId=3'
```

## GET /api/employees/{id}

Trae un empleado.

**Parámetros:** Path: `id`, entero.

**Respuesta 200:**

```json
{
  "id": 3,
  "firstName": "Elena",
  "lastName": "Vega",
  "email": "elena.vega@example.com",
  "departmentId": 3,
  "departmentName": "Tecnología",
  "salary": 31500.0,
  "hireDate": "2019-09-02",
  "isActive": true
}
```

**Errores:** 404 si no existe.

```bash
curl -X GET 'http://localhost:5001/api/employees/3'
```

## POST /api/employees

Crea un empleado. Incluye la cabecera `Location`.

**Parámetros:** Ninguno.

**Cuerpo:**

```json
{
  "firstName": "Sofía",
  "lastName": "Luna",
  "email": "sofia.luna@example.com",
  "departmentId": 2,
  "salary": 15000,
  "hireDate": "2025-01-15",
  "isActive": true
}
```

**Respuesta 201:**

```json
{
  "firstName": "Sofía",
  "lastName": "Luna",
  "email": "sofia.luna@example.com",
  "departmentId": 2,
  "salary": 15000,
  "hireDate": "2025-01-15",
  "isActive": true,
  "id": 9,
  "departmentName": "Ventas"
}
```

**Errores:** 400 datos inválidos o departamento inexistente · 409 correo repetido.

```bash
curl -X POST 'http://localhost:5001/api/employees' \
  -H 'Content-Type: application/json' \
  -d '{"firstName": "Sofía", "lastName": "Luna", "email": "sofia.luna@example.com", "departmentId": 2, "salary": 15000, "hireDate": "2025-01-15", "isActive": true}'
```

## PUT /api/employees/{id}

Reemplaza los datos de un empleado.

**Parámetros:** Path: `id`, entero.

**Cuerpo:**

```json
{
  "firstName": "Sofía",
  "lastName": "Luna",
  "email": "sofia.luna@example.com",
  "departmentId": 2,
  "salary": 15000,
  "hireDate": "2025-01-15",
  "isActive": true
}
```

**Respuesta 200:**

```json
{
  "firstName": "Sofía",
  "lastName": "Luna",
  "email": "sofia.luna@example.com",
  "departmentId": 2,
  "salary": 15000,
  "hireDate": "2025-01-15",
  "isActive": true,
  "id": 3,
  "departmentName": "Ventas"
}
```

**Errores:** 400 · 404 · 409, igual que al crear.

```bash
curl -X PUT 'http://localhost:5001/api/employees/3' \
  -H 'Content-Type: application/json' \
  -d '{"firstName": "Sofía", "lastName": "Luna", "email": "sofia.luna@example.com", "departmentId": 2, "salary": 15000, "hireDate": "2025-01-15", "isActive": true}'
```

## DELETE /api/employees/{id}

Elimina un empleado.

**Parámetros:** Path: `id`, entero.

**Respuesta 204:** sin contenido.

**Errores:** 404 si no existe.

```bash
curl -X DELETE 'http://localhost:5001/api/employees/3'
```

## Validaciones

| Campo | Regla |
|---|---|
| `firstName`, `lastName` | Obligatorio, máximo 60 caracteres |
| `email` | Obligatorio, formato de correo, máximo 120, único |
| `departmentId` | Debe existir |
| `salary` | De 0.01 a 9,999,999 |
| `hireDate` | Obligatorio, AAAA-MM-DD |
| `isActive` | Opcional; si falta, `true` |

## Errores

Todos los errores usan `application/problem+json`. El `traceId` cambia en cada petición.

**400 con errores por campo** (`ValidationProblemDetails`):

```json
{
  "title": "One or more validation errors occurred.",
  "status": 400,
  "errors": {
    "Email": [
      "El correo no es válido."
    ]
  }
}
```

**400, 404 o 409 por una regla del negocio** (`ProblemDetails`, con el motivo en `detail`):

```json
{
  "title": "Conflict",
  "status": 409,
  "detail": "Ya existe un empleado con ese correo."
}
```

**501:** el endpoint todavía no está programado. **500:** error inesperado; revisa la terminal del backend.

> En Windows PowerShell usa `curl.exe` y cuida las comillas del JSON, o ejecuta `requests.http` desde tu editor.
