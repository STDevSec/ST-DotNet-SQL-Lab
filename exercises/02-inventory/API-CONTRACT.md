# Contrato de API: 02-inventory

Base: `http://localhost:5002`. JSON en camelCase. Los importes son números con 2 decimales y las horas son UTC.

| Método | Ruta | Éxito |
|---|---|---|
| GET | `/api/categories` | 200 |
| GET | `/api/products` | 200 |
| GET | `/api/products/{id}` | 200 |
| POST | `/api/products` | 201 |
| PUT | `/api/products/{id}` | 200 |
| DELETE | `/api/products/{id}` | 204 |
| GET | `/api/products/{id}/movements` | 200 |
| POST | `/api/products/{id}/movements` | 201 |
| GET | `/api/health` | 200 |

## GET /api/categories

Lista las categorías por nombre. Ya está resuelto.

**Parámetros:** Ninguno.

**Respuesta 200:**

```json
[
  {
    "id": 1,
    "name": "Papelería"
  }
]
```

**Errores:** —.

```bash
curl -X GET 'http://localhost:5002/api/categories'
```

## GET /api/products

Lista productos por SKU, en páginas.

**Parámetros:** Query: `search` (SKU o nombre), `categoryId`, `lowStock` (`true` = stock menor o igual al mínimo), `page` (1) y `pageSize` (10, máximo 50).

**Respuesta 200:**

```json
{
  "items": [
    {
      "id": 11,
      "sku": "PAP-001",
      "name": "Cuaderno profesional",
      "categoryId": 1,
      "categoryName": "Papelería",
      "price": 48.0,
      "stock": 120,
      "minStock": 30,
      "isLowStock": false
    }
  ],
  "page": 1,
  "pageSize": 10,
  "totalItems": 14,
  "totalPages": 2
}
```

**Errores:** 400 página o tamaño fuera de rango.

```bash
curl -X GET 'http://localhost:5002/api/products?search=pap&lowStock=true&page=1&pageSize=5'
```

## GET /api/products/{id}

Trae un producto.

**Parámetros:** Path: `id`, entero.

**Respuesta 200:**

```json
{
  "id": 11,
  "sku": "PAP-001",
  "name": "Cuaderno profesional",
  "categoryId": 1,
  "categoryName": "Papelería",
  "price": 48.0,
  "stock": 120,
  "minStock": 30,
  "isLowStock": false
}
```

**Errores:** 404 si no existe.

```bash
curl -X GET 'http://localhost:5002/api/products/1'
```

## POST /api/products

Crea un producto con stock 0. Incluye la cabecera `Location`.

**Parámetros:** Ninguno.

**Cuerpo:**

```json
{
  "sku": "PAP-010",
  "name": "Regla de 30 cm",
  "categoryId": 1,
  "price": 12.5,
  "minStock": 10
}
```

**Respuesta 201:**

```json
{
  "id": 15,
  "sku": "PAP-010",
  "name": "Regla de 30 cm",
  "categoryId": 1,
  "price": 12.5,
  "minStock": 10,
  "categoryName": "Papelería",
  "stock": 0,
  "isLowStock": true
}
```

**Errores:** 400 datos inválidos o categoría inexistente · 409 SKU repetido.

```bash
curl -X POST 'http://localhost:5002/api/products' \
  -H 'Content-Type: application/json' \
  -d '{"sku": "PAP-010", "name": "Regla de 30 cm", "categoryId": 1, "price": 12.5, "minStock": 10}'
```

## PUT /api/products/{id}

Cambia los datos. El stock no se toca.

**Parámetros:** Path: `id`, entero.

**Cuerpo:**

```json
{
  "sku": "PAP-010",
  "name": "Regla de 30 cm",
  "categoryId": 1,
  "price": 12.5,
  "minStock": 10
}
```

**Respuesta 200:**

```json
{
  "id": 1,
  "sku": "PAP-010",
  "name": "Regla de 30 cm",
  "categoryId": 1,
  "price": 12.5,
  "minStock": 10,
  "categoryName": "Papelería",
  "stock": 120,
  "isLowStock": false
}
```

**Errores:** 400 · 404 · 409, igual que al crear.

```bash
curl -X PUT 'http://localhost:5002/api/products/1' \
  -H 'Content-Type: application/json' \
  -d '{"sku": "PAP-010", "name": "Regla de 30 cm", "categoryId": 1, "price": 12.5, "minStock": 10}'
```

## DELETE /api/products/{id}

Elimina un producto sin movimientos.

**Parámetros:** Path: `id`, entero.

**Respuesta 204:** sin contenido.

**Errores:** 404 no existe · 409 tiene movimientos.

```bash
curl -X DELETE 'http://localhost:5002/api/products/15'
```

## GET /api/products/{id}/movements

Historial, el más reciente primero.

**Parámetros:** Path: `id`, entero.

**Respuesta 200:**

```json
[
  {
    "id": 15,
    "productId": 11,
    "type": "OUT",
    "quantity": 5,
    "reason": "Venta de mostrador",
    "createdAt": "2026-01-10T18:30:00Z"
  }
]
```

**Errores:** 404 si el producto no existe.

```bash
curl -X GET 'http://localhost:5002/api/products/1/movements'
```

## POST /api/products/{id}/movements

Registra una entrada (`IN`) o salida (`OUT`) y ajusta el stock.

**Parámetros:** Path: `id`, entero.

**Cuerpo:**

```json
{
  "type": "OUT",
  "quantity": 5,
  "reason": "Venta de mostrador"
}
```

**Respuesta 201:**

```json
{
  "movement": {
    "id": 15,
    "productId": 11,
    "type": "OUT",
    "quantity": 5,
    "reason": "Venta de mostrador",
    "createdAt": "2026-01-10T18:30:00Z"
  },
  "newStock": 115
}
```

**Errores:** 400 datos inválidos · 404 no existe · 409 stock insuficiente.

```bash
curl -X POST 'http://localhost:5002/api/products/1/movements' \
  -H 'Content-Type: application/json' \
  -d '{"type": "OUT", "quantity": 5, "reason": "Venta de mostrador"}'
```

## Validaciones

| Campo | Regla |
|---|---|
| `sku` | De 3 a 20 letras, números o guiones; único; se guarda en mayúsculas |
| `name` | Obligatorio, máximo 120 caracteres |
| `categoryId` | Debe existir |
| `price` | De 0.01 a 9,999,999 |
| `minStock` | De 0 a 100,000 |
| `type` | `IN` u `OUT` |
| `quantity` | De 1 a 100,000 |
| `reason` | Obligatorio, máximo 200 caracteres |

## Errores

Todos los errores usan `application/problem+json`. El `traceId` cambia en cada petición.

**400 con errores por campo** (`ValidationProblemDetails`):

```json
{
  "title": "One or more validation errors occurred.",
  "status": 400,
  "errors": {
    "Quantity": [
      "La cantidad va de 1 a 100,000."
    ]
  }
}
```

**400, 404 o 409 por una regla del negocio** (`ProblemDetails`, con el motivo en `detail`):

```json
{
  "title": "Conflict",
  "status": 409,
  "detail": "No hay stock suficiente."
}
```

**501:** el endpoint todavía no está programado. **500:** error inesperado; revisa la terminal del backend.

> En Windows PowerShell usa `curl.exe` y cuida las comillas del JSON, o ejecuta `requests.http` desde tu editor.
