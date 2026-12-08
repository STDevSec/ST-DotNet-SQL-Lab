# Ejercicio 02: Inventario

**Nivel:** Intermedio · **Tiempo estimado:** 90 a 120 minutos

## Escenario

Una papelería no sabe qué le queda. Necesita ver qué se está acabando y registrar cada entrada y salida.

![Pantalla de Inventario](../../docs/images/02-inventory.png)

## Objetivos

- Combinar filtros opcionales
- Paginar en la base de datos
- Mantener juntos el stock y su historial con una transacción

## Arquitectura

```mermaid
flowchart LR
    P[Pantalla] -->|HTTP| C[Controller] --> S[Service] -->|EF Core| D[(SQL Server)]
```

## Base de datos

```mermaid
erDiagram
    Categories ||--o{ Products : agrupa
    Products ||--o{ StockMovements : registra
    Categories { int Id PK
        nvarchar Name UK }
    Products { int Id PK
        nvarchar Sku UK
        nvarchar Name
        int CategoryId FK
        decimal Price
        int Stock
        int MinStock }
    StockMovements { int Id PK
        int ProductId FK
        varchar Type
        int Quantity
        nvarchar Reason
        datetime2 CreatedAt }
```

| Tabla | Para qué sirve |
|---|---|
| Categories | Tipos de producto |
| Products | Catálogo con stock actual y mínimo |
| StockMovements | Historial de entradas (IN) y salidas (OUT) |

## Requerimientos funcionales

- Buscar por SKU, nombre, categoría y stock bajo
- Mostrar los productos en páginas
- Crear, editar y eliminar productos
- Registrar entradas y salidas sin dejar stock negativo

## Requerimientos técnicos

- Respeta el [contrato de API](API-CONTRACT.md).
- Usa EF Core con métodos asíncronos (`async`/`await`).
- Los controllers solo hablan HTTP; las reglas y los datos van en el service.
- Los errores esperados se lanzan con `ApiException`.

## Cómo ejecutarlo

Desde la raíz del repositorio, con `docker compose up -d` ya listo:

```bash
./scripts/run.sh 02            # Linux
./scripts/run.sh 02 starter watch   # recarga al guardar
```

```powershell
./scripts/run.ps1 02           # Windows
./scripts/run.ps1 02 -Watch    # recarga al guardar
```

- Pantalla: <http://localhost:8080/02-inventory/>
- Swagger: <http://localhost:5002/swagger>

## Actividades

Trabaja en la carpeta `starter`. Cada TODO está en el service y en el controller. Conforme los completes, la pantalla cobra vida.

1. TODO 1: Listar con filtros y páginas
2. TODO 2: Ver uno
3. TODO 3: Crear
4. TODO 4: Editar
5. TODO 5: Eliminar
6. TODO 6: Ver movimientos
7. TODO 7: Registrar movimiento

## Criterios de aceptación

- [ ] Hay 14 productos en 2 páginas de 8
- [ ] "Solo stock bajo" deja 5 productos
- [ ] Un producto nuevo empieza con stock 0
- [ ] Una salida mayor al stock responde 409 y no deja rastro
- [ ] No se puede eliminar un producto con movimientos

## Casos de prueba

| Petición | Resultado esperado |
|---|---|
| `GET /api/products?lowStock=true` | 200 con 5 productos |
| `GET /api/products?page=0` | 400 |
| `POST` con un SKU existente | 409 |
| Salida de 1 pieza de `COM-004` (stock 0) | 409, sin movimiento nuevo |
| `DELETE` de un producto con historial | 409 |

## Pistas

Intenta 10 minutos antes de abrir la siguiente.

<details><summary>Nivel 1: la idea</summary>

- Para paginar necesitas dos datos: los de esta página y el total.
- El stock y el movimiento cambian juntos o no cambian.
- Si lees el stock y después lo actualizas, otra persona puede colarse en medio.

</details>

<details><summary>Nivel 2: la herramienta</summary>

- `Skip((page - 1) * pageSize).Take(pageSize)`, siempre después de `OrderBy`.
- `db.Database.BeginTransactionAsync()` y, al final, `CommitAsync()`.
- `ExecuteUpdateAsync` revisa y cambia en una sola instrucción, y devuelve cuántas filas cambió.

</details>

<details><summary>Nivel 3: pseudocódigo</summary>

```text
abrir transacción
cambio = +cantidad si es IN, -cantidad si es OUT
filas = actualizar Stock += cambio donde Id = id y Stock + cambio >= 0
si filas = 0: ¿existe el producto? no → 404, sí → 409
guardar el movimiento
confirmar la transacción
```

</details>

## Preguntas de entrevista

- ¿Qué pasa si paginas sin `OrderBy`?
- ¿Qué es una condición de carrera?
- ¿Para qué sirve el CHECK de stock si la API ya valida?

## Errores frecuentes

- Contar después de `Take`: el total sale mal.
- Olvidar `CommitAsync`: todo se deshace.
- Permitir que `PUT` cambie el stock: el historial deja de cuadrar.
