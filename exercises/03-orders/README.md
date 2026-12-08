# Ejercicio 03: Pedidos

**Nivel:** Avanzado · **Tiempo estimado:** 2 a 3 horas

## Escenario

Una distribuidora vendió dos veces la última olla. Cada pedido debe descontar stock de forma segura.

![Pantalla de Pedidos](../../docs/images/03-orders.png)

## Objetivos

- Escribir SQL con parámetros usando Dapper
- Usar transacciones con COMMIT y ROLLBACK
- Resolver dos compras al mismo tiempo

## Arquitectura

```mermaid
flowchart LR
    P[Pantalla] -->|HTTP| C[Controller] --> S[Service] -->|Dapper| D[(SQL Server)]
```

## Base de datos

```mermaid
erDiagram
    Customers ||--o{ Orders : hace
    Orders ||--|{ OrderItems : contiene
    Products ||--o{ OrderItems : aparece
    Customers { int Id PK
        nvarchar Name
        nvarchar Email UK }
    Products { int Id PK
        nvarchar Name UK
        decimal Price
        int Stock }
    Orders { int Id PK
        int CustomerId FK
        varchar Status
        decimal Total
        datetime2 CreatedAt }
    OrderItems { int OrderId PK
        int ProductId PK
        int Quantity
        decimal UnitPrice }
```

| Tabla | Para qué sirve |
|---|---|
| Customers | Clientes |
| Products | Productos con precio y stock |
| Orders | Pedidos, su estado y su total |
| OrderItems | Renglones; une pedidos con productos (muchos a muchos) |

## Requerimientos funcionales

- Listar productos y pedidos
- Ver el detalle de un pedido
- Crear un pedido y descontar stock
- Cancelar un pedido y regresar el stock una sola vez

## Requerimientos técnicos

- Respeta el [contrato de API](API-CONTRACT.md).
- Usa Dapper con métodos asíncronos (`async`/`await`).
- Los controllers solo hablan HTTP; las reglas y los datos van en el service.
- Los errores esperados se lanzan con `ApiException`.

## Cómo ejecutarlo

Desde la raíz del repositorio, con `docker compose up -d` ya listo:

```bash
./scripts/run.sh 03            # Linux
./scripts/run.sh 03 starter watch   # recarga al guardar
```

```powershell
./scripts/run.ps1 03           # Windows
./scripts/run.ps1 03 -Watch    # recarga al guardar
```

- Pantalla: <http://localhost:8080/03-orders/>
- Swagger: <http://localhost:5003/swagger>

## Actividades

Trabaja en la carpeta `starter`. Cada TODO está en el service y en el controller. Conforme los completes, la pantalla cobra vida.

1. TODO 1: Listar productos
2. TODO 2: Listar pedidos
3. TODO 3: Ver un pedido
4. TODO 4: Crear un pedido
5. TODO 5: Cancelar un pedido

## Criterios de aceptación

- [ ] El pedido 1 suma $233.50
- [ ] Crear un pedido baja el stock en pantalla
- [ ] Si un producto no alcanza, no se guarda nada
- [ ] Con una sola olla y 10 compradores a la vez, solo uno lo logra
- [ ] Cancelar dos veces responde 409 y no duplica stock

## Casos de prueba

| Petición | Resultado esperado |
|---|---|
| `GET /api/orders/1` | 200 con 2 renglones y total 233.50 |
| Pedido sin renglones | 400 |
| Pedido con el mismo producto dos veces | 400 |
| Arroz 1 + Olla 50 | 409; el stock de arroz no cambia |
| Cancelar dos veces | 200 y luego 409 |

## Pistas

Intenta 10 minutos antes de abrir la siguiente.

<details><summary>Nivel 1: la idea</summary>

- Un pedido son varios cambios que deben verse como uno solo.
- "Revisar y luego descontar" son dos pasos. ¿Cabe en uno?
- El precio lo decide la base, no el navegador.

</details>

<details><summary>Nivel 2: la herramienta</summary>

- Abre la conexión, inicia la transacción y pásala en **cada** llamada de Dapper.
- `UPDATE ... OUTPUT INSERTED.Price WHERE Stock >= @Quantity` no devuelve nada si no alcanza.
- Recorre los productos siempre por `ProductId` para evitar bloqueos mutuos (deadlocks).

</details>

<details><summary>Nivel 3: pseudocódigo</summary>

```text
abrir conexión y transacción
si el cliente no existe → 400
insertar pedido con total 0 y obtener su Id
por cada renglón, ordenado por producto:
    descontar stock si alcanza, y obtener el precio
    si no hubo precio: ¿existe el producto? no → 400, sí → 409
    insertar renglón
actualizar el total con la suma de renglones
confirmar
```

</details>

## Preguntas de entrevista

- ¿Qué significa ACID?
- ¿Qué es un deadlock y cómo se reduce el riesgo?
- ¿Cómo evita Dapper la inyección SQL?

## Errores frecuentes

- No pasar la transacción a una consulta: `InvalidOperationException`.
- Armar SQL pegando texto: abre la puerta a inyección SQL.
- Confiar en el total que manda el navegador.
