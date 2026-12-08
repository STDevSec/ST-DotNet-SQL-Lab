# Contrato de API: 03-orders

Base: `http://localhost:5003`. JSON en camelCase. Los importes son números con 2 decimales y las horas son UTC.

| Método | Ruta | Éxito |
|---|---|---|
| GET | `/api/customers` | 200 |
| GET | `/api/products` | 200 |
| GET | `/api/orders` | 200 |
| GET | `/api/orders/{id}` | 200 |
| POST | `/api/orders` | 201 |
| POST | `/api/orders/{id}/cancel` | 200 |
| GET | `/api/health` | 200 |

## GET /api/customers

Lista los clientes por nombre. Ya está resuelto.

**Parámetros:** Ninguno.

**Respuesta 200:**

```json
[
  {
    "id": 1,
    "name": "Fonda Doña Lupita",
    "email": "lupita@example.com"
  }
]
```

**Errores:** —.

```bash
curl -X GET 'http://localhost:5003/api/customers'
```

## GET /api/products

Lista los productos por nombre, con su stock.

**Parámetros:** Ninguno.

**Respuesta 200:**

```json
[
  {
    "id": 1,
    "name": "Arroz 1 kg",
    "price": 32.0,
    "stock": 80
  }
]
```

**Errores:** —.

```bash
curl -X GET 'http://localhost:5003/api/products'
```

## GET /api/orders

Lista pedidos, el más reciente primero.

**Parámetros:** Query: `status`, opcional: `CONFIRMED` o `CANCELLED`.

**Respuesta 200:**

```json
[
  {
    "id": 1,
    "customerId": 1,
    "customerName": "Fonda Doña Lupita",
    "status": "CONFIRMED",
    "total": 233.5,
    "createdAt": "2025-02-10T15:30:00"
  }
]
```

**Errores:** 400 estado desconocido.

```bash
curl -X GET 'http://localhost:5003/api/orders?status=CONFIRMED'
```

## GET /api/orders/{id}

Trae un pedido con sus renglones.

**Parámetros:** Path: `id`, entero.

**Respuesta 200:**

```json
{
  "id": 1,
  "customerId": 1,
  "customerName": "Fonda Doña Lupita",
  "status": "CONFIRMED",
  "total": 233.5,
  "createdAt": "2025-02-10T15:30:00",
  "items": [
    {
      "productId": 1,
      "productName": "Arroz 1 kg",
      "quantity": 6,
      "unitPrice": 32.0,
      "subtotal": 192.0
    },
    {
      "productId": 2,
      "productName": "Frijol 1 kg",
      "quantity": 1,
      "unitPrice": 41.5,
      "subtotal": 41.5
    }
  ]
}
```

**Errores:** 404 si no existe.

```bash
curl -X GET 'http://localhost:5003/api/orders/1'
```

## POST /api/orders

Crea el pedido y descuenta el stock en una sola transacción. El precio sale de la base, no del cliente.

**Parámetros:** Ninguno.

**Cuerpo:**

```json
{
  "customerId": 1,
  "items": [
    {
      "productId": 1,
      "quantity": 6
    },
    {
      "productId": 2,
      "quantity": 1
    }
  ]
}
```

**Respuesta 201:**

```json
{
  "id": 1,
  "customerId": 1,
  "customerName": "Fonda Doña Lupita",
  "status": "CONFIRMED",
  "total": 233.5,
  "createdAt": "2025-02-10T15:30:00",
  "items": [
    {
      "productId": 1,
      "productName": "Arroz 1 kg",
      "quantity": 6,
      "unitPrice": 32.0,
      "subtotal": 192.0
    },
    {
      "productId": 2,
      "productName": "Frijol 1 kg",
      "quantity": 1,
      "unitPrice": 41.5,
      "subtotal": 41.5
    }
  ]
}
```

**Errores:** 400 datos inválidos, cliente o producto inexistente · 409 stock insuficiente. Si falla, no se guarda nada.

```bash
curl -X POST 'http://localhost:5003/api/orders' \
  -H 'Content-Type: application/json' \
  -d '{"customerId": 1, "items": [{"productId": 1, "quantity": 6}, {"productId": 2, "quantity": 1}]}'
```

## POST /api/orders/{id}/cancel

Cancela el pedido y regresa el stock en una sola transacción.

**Parámetros:** Path: `id`, entero. Sin cuerpo.

**Respuesta 200:**

```json
{
  "id": 1,
  "customerId": 1,
  "customerName": "Fonda Doña Lupita",
  "status": "CANCELLED",
  "total": 233.5,
  "createdAt": "2025-02-10T15:30:00",
  "items": [
    {
      "productId": 1,
      "productName": "Arroz 1 kg",
      "quantity": 6,
      "unitPrice": 32.0,
      "subtotal": 192.0
    },
    {
      "productId": 2,
      "productName": "Frijol 1 kg",
      "quantity": 1,
      "unitPrice": 41.5,
      "subtotal": 41.5
    }
  ]
}
```

**Errores:** 404 no existe · 409 ya estaba cancelado.

```bash
curl -X POST 'http://localhost:5003/api/orders/1/cancel'
```

## Validaciones

| Campo | Regla |
|---|---|
| `customerId` | Debe existir |
| `items` | De 1 a 50 renglones, sin productos repetidos |
| `items[].productId` | Debe existir |
| `items[].quantity` | De 1 a 1,000 |

## Errores

Todos los errores usan `application/problem+json`. El `traceId` cambia en cada petición.

**400 con errores por campo** (`ValidationProblemDetails`):

```json
{
  "title": "One or more validation errors occurred.",
  "status": 400,
  "errors": {
    "Items": [
      "Agrega al menos un producto."
    ]
  }
}
```

**400, 404 o 409 por una regla del negocio** (`ProblemDetails`, con el motivo en `detail`):

```json
{
  "title": "Conflict",
  "status": 409,
  "detail": "No hay stock suficiente de Olla de 20 L."
}
```

**501:** el endpoint todavía no está programado. **500:** error inesperado; revisa la terminal del backend.

> En Windows PowerShell usa `curl.exe` y cuida las comillas del JSON, o ejecuta `requests.http` desde tu editor.
