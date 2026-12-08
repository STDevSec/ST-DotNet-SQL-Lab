# Rúbrica (100 puntos)

Se evalúa lo que funciona de verdad contra SQL Server. **Que compile no da puntos.**

| Criterio | Puntos | Completo | Parcial | Insuficiente |
|---|---:|---|---|---|
| Configuración y conexión con SQL Server | 15 | 15: conecta con el usuario de la app y sin secretos en el código | 8: conecta con ayuda o usando `sa` | 0: no conecta |
| Consultas y acceso a datos | 20 | 20: filtra, une y pagina en la base, con parámetros | 10: datos correctos, pero filtra en memoria | 0: datos incorrectos o SQL pegado con texto |
| Implementación de endpoints | 25 | 25: todos cumplen el contrato | Proporcional a los que cumplen | 0: ninguno responde |
| Integración con el frontend | 15 | 15: todas las acciones de la pantalla funcionan | 8: lista datos, pero fallan algunas acciones | 0: la pantalla no muestra datos |
| Validaciones y manejo de errores | 10 | 10: 400, 404 y 409 con mensajes claros | 5: solo algunos casos | 0: todo termina en 500 |
| Organización y calidad del código | 10 | 10: capas claras, buenos nombres, sin repetir | 5: funciona, pero está mezclado | 0: difícil de seguir |
| Explicación de la solución | 5 | 5: explica qué hizo y por qué | 3: explica qué, no por qué | 0: no puede explicarlo |
| **Total** | **100** | | | |

| Puntos | Nivel |
|---|---|
| 90 a 100 | Sobresaliente |
| 75 a 89 | Competente |
| 60 a 74 | En desarrollo |
| 0 a 59 | Necesita apoyo |
