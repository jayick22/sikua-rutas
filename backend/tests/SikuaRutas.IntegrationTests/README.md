# Pruebas de integración

Desde `backend`:

```powershell
dotnet test tests/SikuaRutas.IntegrationTests/SikuaRutas.IntegrationTests.csproj --logger "console;verbosity=normal"
```

Requisitos: SDK de global.json, PostgreSQL local activo, base `sikua_rutas_dev` con sus migraciones aplicadas y `ConnectionStrings:SikuaRutas` en User Secrets del proyecto API. No es necesario ejecutar la API. No se imprime la conexión ni se copia la contraseña.

La suite rechaza otra base o un host distinto de localhost/127.0.0.1. No crea bases, aplica migraciones ni borra tablas. Cada caso usa una transacción sin commit; se revierte incluso si falla una aserción. La prueba de creación verifica además la ausencia del registro desde otro contexto después del rollback. Los valores consumidos de la secuencia de identificadores no se recuperan.

Cobertura: 1 creación con lectura desde PostgreSQL, estado activo, ubicación nula, fechas UTC y textos normalizados; 3 casos de opcionales nulos/vacíos; 4 casos de nombres inválidos sin escrituras. Además incluye 9 casos HTTP: creación válida 201 y 8 entradas inválidas 400 (nombre ausente, nulo, vacío, espacios, tipo incorrecto, JSON mal formado, cuerpo null y vacío). Incluye además pruebas de listado, edición válida e inválida, búsqueda/edición/desactivación de id inexistente y desactivación lógica con idempotencia. La cobertura espacial de Comunidad verifica SRID 4326 y reglas de coordenadas. Segmentos cubre creación y persistencia de campos/colecciones/LineString SRID 4326, validaciones, comunidades inactivas, duplicidad con extremos invertidos, consulta, edición, desactivación lógica e ids inexistentes. La suite comprueba el rechazo de valores no incluidos en los catálogos RF-024. Rutas cubre orden/sentido de tramos, cadena continua en ambas direcciones, distancia derivada, principal único, consulta exacta, edición lógica y bloqueo D-022. Sigue pendiente validar la coincidencia espacial entre extremos de línea y puntos de comunidad, frontend y TLS real.

Resultado ejecutado: 61 aprobadas, 0 fallidas (2026-10-01). El proyecto de pruebas referencia EF Core Relational 10.0.12 para coincidir con la API; EF Design tiene PrivateAssets y su versión no fluye al consumidor. Si se actualiza EF Core en la API, revisar esta referencia. Permanece la advertencia preexistente NU1903 de Microsoft.OpenApi 2.0.0.

Las pruebas HTTP usan WebApplicationFactory y el pipeline real de la API, con PostgreSQL local. Sustituyen únicamente el contexto por otro unido a una transacción externa compartida que se revierte al cerrar cada escenario; no requieren arrancar la API ni abrir puertos. La conexión externa configura NetTopologySuite también en NpgsqlDataSource. No se cambia la autenticación: actualmente no existe según D-029.



