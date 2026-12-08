# Preguntas de entrevista

> Material del instructor: incluye respuestas.

## Básicas

### 1. ¿Qué diferencia hay entre una clase y un objeto?

*C#*

- **Respuesta esperada:** La clase es el molde; el objeto, lo creado con él.
- **Explicación:** Con una clase `Employee` creas muchos empleados.
- **Error frecuente:** Creer que la clase guarda los datos de cada uno.

### 2. ¿Qué hace `?` en `string?`?

*C#*

- **Respuesta esperada:** Indica que el valor puede ser `null`.
- **Explicación:** El compilador avisa si lo usas sin revisar.
- **Ejemplo:** `string? search`
- **Error frecuente:** Pensar que evita los `null` al ejecutar.

### 3. ¿SDK y Runtime son lo mismo?

*.NET*

- **Respuesta esperada:** No. El SDK crea y compila; el Runtime solo ejecuta.
- **Explicación:** Un servidor puede tener solo el Runtime.
- **Error frecuente:** Instalar el Runtime e intentar `dotnet build`.

### 4. ¿Qué es NuGet?

*.NET*

- **Respuesta esperada:** El gestor de paquetes de .NET.
- **Explicación:** Los paquetes se listan en el `.csproj`.
- **Ejemplo:** `dotnet add package Dapper`
- **Error frecuente:** Subir `bin` y `obj` a Git.

### 5. ¿Qué hace un controller?

*ASP.NET Core*

- **Respuesta esperada:** Recibe la petición HTTP y devuelve la respuesta.
- **Explicación:** Las reglas van en el service.
- **Error frecuente:** Poner SQL y reglas en el controller.

### 6. ¿Qué hace `[ApiController]`?

*ASP.NET Core*

- **Respuesta esperada:** Activa comportamientos de API, como el 400 automático si el modelo no es válido.
- **Explicación:** Evita revisar `ModelState` en cada método.
- **Error frecuente:** Creer que sin él no hay API.

### 7. ¿Qué diferencia hay entre GET, POST, PUT y DELETE?

*REST*

- **Respuesta esperada:** Leer, crear, reemplazar y borrar.
- **Explicación:** GET no debe cambiar datos.
- **Error frecuente:** Borrar con GET.

### 8. ¿Cuándo respondes 200, 201 y 204?

*REST*

- **Respuesta esperada:** Éxito con datos, creado, y éxito sin contenido.
- **Explicación:** 201 suele llevar la cabecera `Location`.
- **Error frecuente:** Responder 200 aunque haya fallado.

### 9. ¿Qué es una Primary Key?

*SQL Server*

- **Respuesta esperada:** La columna que identifica cada fila de forma única.
- **Explicación:** No acepta nulos ni repetidos.
- **Error frecuente:** Usar el correo, que puede cambiar.

### 10. ¿INNER JOIN o LEFT JOIN?

*SQL Server*

- **Respuesta esperada:** INNER trae coincidencias; LEFT trae todo lo de la izquierda.
- **Explicación:** Lo que falta a la derecha llega como NULL.
- **Ejemplo:** Departamentos sin empleados: LEFT
- **Error frecuente:** Filtrar la tabla derecha en WHERE y convertirlo en INNER.

### 11. ¿Cómo se modela muchos a muchos?

*Relaciones*

- **Respuesta esperada:** Con una tabla intermedia y dos llaves foráneas.
- **Explicación:** `OrderItems` une pedidos y productos.
- **Error frecuente:** Guardar ids separados por comas.

## Intermedias

### 12. ¿Qué es y para qué sirve?

*Dependency Injection*

- **Respuesta esperada:** La clase pide lo que necesita y el framework se lo da.
- **Explicación:** Facilita pruebas y cambios.
- **Ejemplo:** `AddScoped<EmployeesService>()`
- **Error frecuente:** Crear todo con `new` dentro de la clase.

### 13. ¿Transient, Scoped o Singleton?

*Dependency Injection*

- **Respuesta esperada:** Uno por solicitud de servicio, uno por petición HTTP, uno para toda la app.
- **Explicación:** DbContext es Scoped.
- **Error frecuente:** Meter un DbContext en un Singleton.

### 14. ¿Qué gana una API con async/await?

*Asíncrona*

- **Respuesta esperada:** Libera el hilo mientras espera; atiende a más personas.
- **Explicación:** No hace más rápida cada consulta.
- **Error frecuente:** Creer que crea un hilo nuevo.

### 15. ¿Por qué evitar `.Result`?

*Asíncrona*

- **Respuesta esperada:** Bloquea el hilo y puede agotar los disponibles.
- **Explicación:** Usa `await` en toda la cadena.
- **Error frecuente:** Mezclar código síncrono y asíncrono.

### 16. ¿IQueryable o List?

*EF Core*

- **Respuesta esperada:** IQueryable es una consulta sin ejecutar; List ya está en memoria.
- **Explicación:** Filtra antes de `ToListAsync`.
- **Error frecuente:** Filtrar después de traer toda la tabla.

### 17. ¿Qué hace AsNoTracking?

*EF Core*

- **Respuesta esperada:** Lee sin vigilar cambios; gasta menos memoria.
- **Explicación:** Si proyectas a DTO no hace falta.
- **Ejemplo:** `db.Employees.AsNoTracking()`
- **Error frecuente:** Usarlo y esperar que SaveChanges guarde.

### 18. ¿Qué es el problema N+1?

*EF Core*

- **Respuesta esperada:** Una consulta para la lista y otra por cada fila.
- **Explicación:** Se evita con `Include` o un `Select` a DTO.
- **Error frecuente:** No revisar el SQL generado.

### 19. ¿Cuándo elegir Dapper en vez de EF Core?

*Dapper*

- **Respuesta esperada:** Cuando quieres control total del SQL, como en reportes.
- **Explicación:** Pueden convivir.
- **Error frecuente:** Elegir solo por velocidad sin medir.

### 20. ¿Dónde se valida?

*Validaciones*

- **Respuesta esperada:** En la API siempre; en la pantalla por comodidad; en la base como última defensa.
- **Explicación:** La pantalla se puede saltar.
- **Error frecuente:** Validar solo en JavaScript.

### 21. ¿400, 404 o 409?

*Validaciones*

- **Respuesta esperada:** Dato inválido, no existe, choca con el estado actual.
- **Explicación:** Correo repetido: 409.
- **Error frecuente:** Responder 500 a todo.

### 22. ¿WHERE o HAVING?

*SQL Server*

- **Respuesta esperada:** WHERE filtra filas; HAVING filtra grupos.
- **Explicación:** HAVING va después de GROUP BY.
- **Ejemplo:** `HAVING SUM(Total) > 1000`
- **Error frecuente:** Usar SUM en WHERE.

### 23. ¿Cómo evitas la inyección SQL?

*Seguridad*

- **Respuesta esperada:** Con parámetros, siempre.
- **Explicación:** El valor nunca se ejecuta como código.
- **Ejemplo:** `WHERE Id = @id`
- **Error frecuente:** Confiar en quitar comillas.

### 24. ¿Dónde guardas la cadena de conexión?

*Seguridad*

- **Respuesta esperada:** En variables de entorno, User Secrets o un almacén de secretos.
- **Explicación:** Nunca en Git.
- **Error frecuente:** Borrarla en otro commit y pensar que desapareció.

### 25. La API responde 500. ¿Qué haces?

*Debugging*

- **Respuesta esperada:** Leo el log, ubico mi línea, reproduzco y pongo un breakpoint.
- **Explicación:** La excepción interna suele decir la causa.
- **Error frecuente:** Cambiar cosas al azar.

## Avanzadas

### 26. ¿Qué significa ACID?

*Transacciones*

- **Respuesta esperada:** Atomicidad, consistencia, aislamiento y durabilidad.
- **Explicación:** O todo o nada, y lo confirmado no se pierde.
- **Error frecuente:** Creer que una transacción evita todas las condiciones de carrera.

### 27. ¿Cómo evitas vender dos veces la última pieza?

*Transacciones*

- **Respuesta esperada:** Con un UPDATE que revisa y descuenta a la vez.
- **Explicación:** Si cambia 0 filas, no alcanzó.
- **Ejemplo:** `UPDATE ... WHERE Stock >= @q`
- **Error frecuente:** SELECT, luego IF, luego UPDATE.

### 28. ¿Qué es un deadlock?

*Transacciones*

- **Respuesta esperada:** Dos transacciones que se esperan mutuamente; SQL Server cancela una.
- **Explicación:** Se reduce tocando las filas siempre en el mismo orden.
- **Error frecuente:** Resolverlo solo subiendo el timeout.

### 29. ¿Cómo mejoras una consulta lenta?

*SQL Server*

- **Respuesta esperada:** Reviso el plan de ejecución, los índices y cuántas filas lee.
- **Explicación:** Primero se mide.
- **Error frecuente:** Indexar todas las columnas.

### 30. ¿Importa el orden del middleware?

*ASP.NET Core*

- **Respuesta esperada:** Sí. Cada petición lo recorre en ese orden.
- **Explicación:** El manejo de errores va al principio.
- **Ejemplo:** `UseExceptionHandler` antes de `UseCors`
- **Error frecuente:** Ponerlo al final y perder errores.

### 31. ¿CORS protege mi API?

*Seguridad*

- **Respuesta esperada:** No por sí solo. Limita qué páginas leen respuestas en un navegador.
- **Explicación:** curl lo ignora; necesitas autenticación y autorización.
- **Error frecuente:** Usarlo como control de acceso.

## Simulación de entrevista: 60 minutos

Se usa el ejercicio 02, Inventario.

1. Genera el paquete: `./scripts/package-student.sh exam` o `./scripts/package-student.ps1 exam`. Lleva pantalla, base, Starter, contrato, requerimientos y criterios. No lleva soluciones, pistas ni respuestas.
2. Pide que lo instalen y enciendan **antes** de la entrevista.

| Minutos | Actividad |
|---|---|
| 0 a 5 | Leer el escenario y hacer preguntas |
| 5 a 45 | Programar, en orden, los TODO 1, 2, 3 y 7 |
| 45 a 55 | Demostrar en la pantalla y explicar |
| 55 a 60 | Dos preguntas de esta lista |

Califica con la [rúbrica](rubric.md), solo sobre los TODO pedidos.

> Una solución publicada en un repositorio público no se puede ocultar de verdad: cualquiera puede buscarla. Para evaluar en serio, cambia reglas o datos, o mantén las soluciones en un repositorio privado.
