# Backend de Sikua Rutas

API ASP.NET Core con controladores, .NET 10 y SDK 10.0.401 (`global.json`, latestPatch).

Desde esta carpeta:

```powershell
dotnet restore SikuaRutas.sln
dotnet build SikuaRutas.sln --no-restore
dotnet run --project src/SikuaRutas.Api --no-build --launch-profile http
```

Consultar http://localhost:5112/health (200, Healthy) y http://localhost:5112/openapi/v1.json (solo Development). Detener con Ctrl+C.

Para HTTPS local:

```powershell
dotnet dev-certs https --trust
dotnet run --project src/SikuaRutas.Api --no-build --launch-profile https
```

El perfil HTTPS escucha en https://localhost:7175 y http://localhost:5112. Su respuesta HTTPS está pendiente de validar en este entorno; las pruebas TLS fallaron incluso omitiendo la comprobación del certificado. No se modificó el almacén de confianza. El perfil HTTP permite verificar el arranque local; puede advertir que no encuentra un puerto HTTPS de redirección.

## Estructura

- `Modulos/Comunidades/Controllers`: entrada/salida HTTP.
- `Modulos/Comunidades/Contratos`: DTO de solicitudes y respuestas.
- `Modulos/Comunidades/Dominio`: entidades y reglas propias.
- `Modulos/Comunidades/Servicios`: coordinación de casos de uso.
- `Modulos/Segmentos`: contratos, dominio, servicio y controlador del CRUD.
- `Modulos/Rutas`: contratos, dominio, servicio y controlador de rutas compuestas.
- `Infraestructura/Persistencia`: EF Core, configuraciones y migraciones PostgreSQL/PostGIS.

Las carpetas reservadas incluyen `.gitkeep`. Comunidad, Segmento y Ruta tienen entidad, contratos y servicios con persistencia EF Core y pruebas de integración. Los tres módulos ofrecen GET (lista y por id), POST, PUT y DELETE lógico, sin autenticación según D-029. Segmentos acepta opcionalmente una geometría GeoJSON LineString y valida sus valores controlados contra catálogos editables en `appsettings.json`. Rutas valida continuidad y sentido y permite búsqueda exacta origen-destino. `SikuaRutas.Api.http` incluye ejemplos de los endpoints de los tres módulos; reemplaza los ids de ejemplo por ids válidos antes de ejecutar escrituras. `/health` solo comprueba que el proceso responde. OpenAPI no incluye una interfaz Swagger.

En Development se deshabilita únicamente el proveedor Windows EventLog, que falló por permisos de escritura. Los logs de consola permanecen activos.

## Validación del incremento

- Restore completado y build con 0 errores, 1 advertencia NU1900: no se pudo consultar el índice de NuGet para auditar vulnerabilidades. Auditoría pendiente de repetir con conectividad.
- Peticiones HTTP ejecutadas: `/health` → 200 Healthy; `/openapi/v1.json` → 200 y JSON OpenAPI 3.1.1.
- La suite automatizada de integración valida Comunidades, Segmentos y Rutas contra PostgreSQL/PostGIS, incluido el bloqueo de desactivación de segmentos usados por rutas activas. La validación espacial entre extremos de geometría y ubicaciones comunitarias (RF-026) continúa pendiente. Para migrar la base local, ejecutar `dotnet ef database update --project src/SikuaRutas.Api --startup-project src/SikuaRutas.Api`.


## Pruebas disponibles

Comunidad, Segmento y Ruta tienen DTO, servicios, configuración EF Core y migraciones. Para ejecutar los 61 casos de integración, consultar [tests/SikuaRutas.IntegrationTests/README.md](tests/SikuaRutas.IntegrationTests/README.md).




