# Contrato de API: 04-reports

Base: `http://localhost:5004`. JSON en camelCase. Los importes son números con 2 decimales y las horas son UTC.

| Método | Ruta | Éxito |
|---|---|---|
| GET | `/api/regions` | 200 |
| GET | `/api/reports/summary` | 200 |
| GET | `/api/reports/monthly-sales` | 200 |
| GET | `/api/reports/top-products` | 200 |
| GET | `/api/reports/sales-by-region` | 200 |
| GET | `/api/reports/sales` | 200 |
| GET | `/api/health` | 200 |

## GET /api/regions

Lista las regiones por nombre. Ya está resuelto.

**Parámetros:** Ninguno.

**Respuesta 200:**

```json
[
  {
    "id": 2,
    "name": "Centro"
  }
]
```

**Errores:** —.

```bash
curl -X GET 'http://localhost:5004/api/regions'
```

## GET /api/reports/summary

Totales del periodo. Sin ventas, todo en 0.

**Parámetros:** Query: `from` y `to` (AAAA-MM-DD, incluyen ambos días) y `regionId`; todos opcionales.

**Respuesta 200:**

```json
{
  "totalRevenue": 125000.0,
  "totalUnits": 160,
  "salesCount": 52,
  "averageTicket": 2403.85
}
```

**Errores:** 400 fechas invertidas.

```bash
curl -X GET 'http://localhost:5004/api/reports/summary?from=2025-03-01&to=2025-05-31'
```

## GET /api/reports/monthly-sales

Ventas por mes, en orden. Los meses sin ventas no aparecen.

**Parámetros:** Query: `from` y `to` (AAAA-MM-DD, incluyen ambos días) y `regionId`; todos opcionales.

**Respuesta 200:**

```json
[
  {
    "month": "2025-01",
    "revenue": 98000.0,
    "units": 130
  }
]
```

**Errores:** 400 fechas invertidas.

```bash
curl -X GET 'http://localhost:5004/api/reports/monthly-sales?regionId=2'
```

## GET /api/reports/top-products

Productos con más ingresos.

**Parámetros:** Query: `top` (5, de 1 a 20); `from` y `to` (AAAA-MM-DD, incluyen ambos días) y `regionId`; todos opcionales.

**Respuesta 200:**

```json
[
  {
    "productId": 1,
    "productName": "Cafetera",
    "revenue": 98000.0,
    "units": 78
  }
]
```

**Errores:** 400 `top` fuera de rango o fechas invertidas.

```bash
curl -X GET 'http://localhost:5004/api/reports/top-products?top=3'
```

## GET /api/reports/sales-by-region

Ventas por región, de mayor a menor ingreso.

**Parámetros:** Query: `from` y `to` (AAAA-MM-DD, incluyen ambos días) y `regionId`; todos opcionales.

**Respuesta 200:**

```json
[
  {
    "regionId": 2,
    "regionName": "Centro",
    "revenue": 98000.0,
    "units": 130
  }
]
```

**Errores:** 400 fechas invertidas.

```bash
curl -X GET 'http://localhost:5004/api/reports/sales-by-region'
```

## GET /api/reports/sales

Detalle de ventas, la más reciente primero, en páginas.

**Parámetros:** Query: `page` (1), `pageSize` (10, máximo 50); `from` y `to` (AAAA-MM-DD, incluyen ambos días) y `regionId`; todos opcionales.

**Respuesta 200:**

```json
{
  "items": [
    {
      "id": 10,
      "saleDate": "2025-12-31",
      "productName": "Ventilador",
      "regionName": "Occidente",
      "quantity": 2,
      "total": 1560.0
    }
  ],
  "page": 1,
  "pageSize": 10,
  "totalItems": 1200,
  "totalPages": 120
}
```

**Errores:** 400 página, tamaño o fechas inválidas.

```bash
curl -X GET 'http://localhost:5004/api/reports/sales?page=1&pageSize=5'
```

## Validaciones

| Parámetro | Regla |
|---|---|
| `from`, `to` | Fechas AAAA-MM-DD; `from` no puede ser posterior a `to` |
| `regionId` | Entero; una región sin ventas devuelve listas vacías |
| `top` | De 1 a 20 |
| `page` | Desde 1 |
| `pageSize` | De 1 a 50 |

## Errores

Todos los errores usan `application/problem+json`. El `traceId` cambia en cada petición.

**400 con errores por campo** (`ValidationProblemDetails`):

```json
{
  "title": "One or more validation errors occurred.",
  "status": 400,
  "errors": {
    "From": [
      "La fecha inicial no puede ser posterior a la final."
    ]
  }
}
```

**501:** el endpoint todavía no está programado. **500:** error inesperado; revisa la terminal del backend.

> En Windows PowerShell usa `curl.exe` y cuida las comillas del JSON, o ejecuta `requests.http` desde tu editor.
