# Estado actual de Sikua Rutas

Revisión: 2026-10-04. Fuente: archivos, build local y evidencia de la interfaz.

## Estado operativo comprobado

**PARCIALMENTE IMPLEMENTADO:** los módulos backend de Comunidades, Segmentos y Rutas están implementados y probados contra PostgreSQL/PostGIS. El frontend tiene layout e Inicio responsive; carga comunidades activas, consulta rutas por origen y destino y presenta resultados debajo de la búsqueda en la misma página. Cada resultado muestra resumen, recorrido vertical y condición actual por tramo; el tiempo estimado se identifica como pendiente. Cada tramo puede expandirse dentro del recorrido para mostrar distancia, tipo de camino, dificultad, condición actual y fecha de última verificación con valores destacados y etiquetas; también incluye medios, características y observaciones en texto simple. CRUD y búsqueda exacta de rutas están disponibles en backend; D-022 protege la desactivación de segmentos usados por rutas activas. Consulta y escritura no requieren autenticación (D-029).

- `backend/SikuaRutas.sln`: solución con `src/SikuaRutas.Api` y `tests/SikuaRutas.IntegrationTests`.
- `frontend/`: Vite 8, React 19, TypeScript 6, Tailwind CSS 4 y Lucide React. Organización inicial por `app`, `features/comunidades`, `features/rutas` y `shared`. Vite reenvía `/api` al perfil HTTPS local `https://localhost:7175` con `secure: false` para el certificado de desarrollo.
- `docs/DESIGN_SPEC.md`: especificación visual responsive entregada para el frontend. Es referencia de experiencia, no código fuente.
- .NET 10; SDK 10.0.401 fijado en `backend/global.json` con latestPatch.
- `Program.cs`: controladores registrados, health checks, OpenAPI en Development y redirección HTTPS.
- Comunidades, Segmentos y Rutas tienen controladores, contratos, entidades, servicios y configuración EF Core. La API incluye CRUD HTTP para los tres módulos y búsqueda direccional exacta de rutas.
- Configuración local, perfiles HTTP/HTTPS, archivo de peticiones `.http`, `.gitignore` e instrucciones en `backend/README.md`.
- Permanecen AGENTS raíz y nueve documentos en `docs`, incluyendo la especificación visual del frontend.
- Existen integración EF Core/Npgsql/NetTopologySuite y cuatro migraciones: habilitar PostGIS, crear comunidad, crear segmento y crear ruta con su relación ordenada. Búsqueda, recorrido y detalle expandido de segmento están implementados en frontend; faltan administración, autenticación, datos GIS y CI. Hay 61 casos xUnit de integración: 8 del servicio y 53 HTTP.
- Se encontraron archivos locales `.vs` del IDE; se preservaron y están excluidos por `.gitignore`. No se inicializó Git.

## Decisiones vigentes y grado de definición

- D-001–D-008: rutas manuales, dominio en español, Comunidad/Segmento/Ruta, valores simples, reutilización, distancia derivada, separación entre distancia y geometría, web mobile-first.
- D-009–D-013: React/TypeScript/Tailwind, Leaflet/OpenStreetMap, ASP.NET Core Web API y PostgreSQL/PostGIS constan como propuestas aceptadas para la arquitectura inicial; el monolito modular (D-012) está aceptado. ASP.NET Core ya está integrado conforme a D-028; se concretó el scaffold React + TypeScript + Tailwind; persistencia de Comunidad implementada con EF Core/Npgsql.
- D-014: confirmada el 2026-10-01; `medios_transporte` y `caracteristicas` se guardan como PostgreSQL `text[]`. Los catálogos son valores iniciales editables desde appsettings.json conforme a D-023/RF-024.
- D-015–D-016 y D-018–D-019: geometría opcional, eliminación lógica, continuidad de rutas y offline fuera del MVP inicial.
- D-029 reemplaza D-017/D-026: implementar consulta y escritura sin autenticación ni permisos. Su incorporación se evaluará al final; RF-019 queda diferido.
- D-020–D-025: segmentos bidireccionales, sentido en RutaSegmento, un segmento activo por par no ordenado, desactivación protegida, valores configurables, QGIS → GeoJSON → PostGIS y demo con conexión.
- D-026–D-027: autenticación/permisos e infraestructura definitiva pendientes.
- D-031–D-032: estructura frontend por funcionalidades más elementos compartidos; select personalizable mediante mejora progresiva con fallback nativo.
- D-033: mientras se completa la experiencia inicial, los resultados y el recorrido se muestran en Inicio sin navegación a una página separada.

PWA, offline, fotografías, historial, auditoría por usuario e importaciones adicionales son trabajo futuro. Routing automático y navegación GPS no forman parte del MVP.

## Inconsistencias encontradas y tratamiento

Las funcionalidades backend de Comunidad, Segmento y Ruta están implementadas. El frontend está parcialmente implementado. Algunas frases históricas del backlog y revisiones anteriores que describían la búsqueda como pendiente quedaron desactualizadas y se actualizan en esta revisión.

| Discrepancia | Evidencia aplicable / tratamiento |
| --- | --- |
| RF-006 dice que falta definir la desactivación; TASKS C enumera alternativas. | RF-023, RN-023 y D-022 ya obligan a bloquear si existen rutas activas. Los textos anteriores están desactualizados. |
| TASKS B, D, E y H mantienen preguntas ya respondidas y la tarea 12 propone evaluar el flujo GIS desde cero. | D-020, D-021, D-024 y D-025 resuelven sentido, unicidad, flujo inicial y prioridad offline. La nota de vigencia de TASKS evita tratarlas como bloqueos actuales. |
| TASKS usa origen/destino para Segmento; ARCHITECTURE usa A/B. Las primeras listas de RutaSegmento omiten `sentido`. | D-020 y RF-021 exigen extremos neutrales para Segmento y dirección por uso. Aplican también a continuidad, pruebas y selección de segmentos en ambos sentidos. |
| ARCHITECTURE usaba A/B también en Ruta, mientras TASKS y la consulta describían origen/destino. RF-007 mezclaba terminología. | Resuelto por decisión confirmada D-030: Ruta usa origen/destino direccionales; búsqueda exacta y principalidad por pareja ordenada. Segmento sigue usando extremos neutrales y sentido dentro de RutaSegmento. |
| D-018, RN-009/RN-010, RF-007/RF-008 y ejemplos de AGENTS/ARCHITECTURE hablan de origen/destino del segmento sin explicar el sentido. | Interpretarlos como extremos de recorrido según RutaSegmento, conforme a D-020; la redacción necesita consolidación antes del módulo Rutas. |
| ARCHITECTURE compara A/B «en lugar de» A/B y muestra un nombre visual direccional de Segmento. | Hay un error editorial y un ejemplo anterior al modelo bidireccional; no usarlos como contrato implementado. |
| PROJECT_CONTEXT incluye importación GIS entre extensiones futuras. | RF-025 y D-024 ya incluyen GeoJSON de QGIS en el MVP; KML/KMZ y edición avanzada siguen siendo futuros. |
| D-014 y D-017/RF-019 tenían estados que debían confirmarse o revisarse. | D-014 se confirmó para `text[]` el 2026-10-01; D-017/RF-019 quedó resuelto por D-029. Mantener visibles decisiones y vigencias futuras. |
| CURRENT_STATE y TASKS describían el frontend como scaffold sin funcionalidad; también ARCHITECTURE describía el proxy HTTP. | El código actual carga comunidades activas y busca rutas con el proxy HTTPS local. Esta revisión actualiza esos documentos; queda pendiente validar todas las variantes visuales y los detalles ampliados de tramos. |
| DESIGN_SPEC presenta el detalle de ruta como pantalla, pero la implementación actual conserva formulario y resultados en Inicio. | Por decisión D-033, esta primera versión mantiene el resultado inline en Inicio; se conserva el diseño del recorrido y el trabajo pendiente de detalle de tramo. No se incorpora router todavía. |
| DESIGN_SPEC menciona administración para personas autorizadas, pero actualmente no existe autenticación. | D-029 prevalece para el alcance actual: la administración tendrá separación visual/funcional, sin control de acceso hasta decidir autenticación al final. |

Los textos originales se conservan en esta revisión; la tabla y la nota del backlog hacen explícitas las discrepancias. La consolidación de redacción queda pendiente, sin inventar requisitos ni reemplazar decisiones.

## Verificaciones realizadas

- FRONTEND (2026-10-04): `npm run build` completó TypeScript y Vite correctamente con búsqueda y resultados de rutas. Inicio consulta comunidades activas; `useBuscarRutas` llama a `GET /api/rutas/buscar?origen={id}&destino={id}` y contempla carga, error y lista vacía. Los resultados permanecen en Inicio (D-033). Cada ruta muestra distancia, placeholder de tiempo, segmentos/comunidades y línea vertical con distancia, tipo de camino, medios y `condicionActual` por tramo. El detalle por tramo muestra valores destacados con etiquetas, y medios, características y observaciones. El usuario confirmó la compilación y revisión visual, incluida la búsqueda con ruta principal, alternativas y sin resultados en móvil y escritorio. No hay prueba automatizada frontend ni evidencia de revisión en múltiples navegadores.

- Restore completado. Build final: 0 errores y 1 advertencia NU1900 al no poder consultar datos de vulnerabilidades en api.nuget.org. La auditoría queda pendiente de repetir con conexión disponible.
- SDK seleccionado desde backend: 10.0.401. Se actualizó global.json porque 10.0.201 dejó de estar instalado. Build --no-restore ejecutado correctamente: 0 errores, 1 advertencia NU1903 para Microsoft.OpenApi 2.0.0 (GHSA-v5pm-xwqc-g5wc), pendiente de corregir. Las comprobaciones HTTP siguientes corresponden al incremento inicial; no se repitieron para este ajuste de SDK.
- PRUEBA DE ARRANQUE Y HTTP EJECUTADA: perfil http; GET `/health` devolvió 200 Healthy; GET `/openapi/v1.json` devolvió 200 con JSON OpenAPI 3.1.1.
- El primer intento HTTP falló por falta de permisos del proveedor Windows EventLog. Se deshabilitó ese proveedor únicamente en appsettings.Development.json; se reconstruyó y las peticiones HTTP pasaron. Los logs de consola permanecen.
- Verificación TLS directa anterior: las peticiones directas a Kestrel en 7175 fallaron incluso con SkipCertificateCheck y no se confirmó su causa. Después, Vite se configuró como proxy HTTPS con `secure: false`; la evidencia visual del usuario muestra comunidades cargadas desde la API a través del frontend. La confianza del certificado fuera de este proxy no ha sido verificada.
- El perfil HTTP puede advertir que falta el puerto HTTPS para redirección. Es un perfil local de desarrollo, no configuración de despliegue.
- PRUEBA AUTOMATIZADA EJECUTADA: dotnet test del proyecto SikuaRutas.IntegrationTests: 8 aprobadas, 0 fallidas. Creación/persistencia, normalización, opcionales, fechas UTC, nombre obligatorio y rollback verificado. No se cambió el servicio. Se alineó EF Core Relational 10.0.12 en las pruebas tras un conflicto CS1705. Permanece NU1903 de Microsoft.OpenApi 2.0.0. La restauración requirió acceso fuera del sandbox por restricciones de red.

- PRUEBA HTTP EJECUTADA (2026-09-30): suite completa con 32 aprobadas, 0 fallidas. POST válido devuelve 201 y persiste; ocho entradas inválidas devuelven 400 con ValidationProblemDetails sin insertar. WebApplicationFactory ejecuta el pipeline real con PostgreSQL y transacción externa revertida por caso. No valida TLS real. El primer intento falló por falta de configuración espacial en la conexión externa de pruebas; se corrigió con NpgsqlDataSourceBuilder.UseNetTopologySuite, sin cambios en código de aplicación. Se agregaron nueve comprobaciones HTTP de CRUD. La ampliación verifica creación con punto y SRID 4326, rechazo de coordenadas incompletas o fuera de rango, edición, límites permitidos y limpieza de ubicación. NU1903 de Microsoft.OpenApi 2.0.0 sigue pendiente.

## Punto exacto de reanudación

Comunidades ya implementa POST y GET /api/comunidades/{id}, GET /api/comunidades, PUT /api/comunidades/{id} y DELETE lógico. Prueba final de integración de Comunidad: 32 aprobadas, 0 fallidas (2026-09-30). GET inexistente/PUT inexistente/DELETE inexistente devuelven 404; listado incluye registros activos e inactivos ordenados por nombre; PUT normaliza textos, conserva estado activo y devuelve 400 sin cambiar ante nombre vacío; DELETE devuelve 204, conserva la fila, marca Activa false y es idempotente; POST devuelve Location consultable. Coordenadas opcionales se validan como par, dentro de longitud [-180, 180] y latitud [-90, 90], se persisten como Point SRID 4326 y se devuelven en el contrato HTTP. PUT reemplaza la ubicación y permite limpiarla omitiendo las coordenadas. En frontend, `obtenerComunidades` consulta la colección, filtra inactivas y `useComunidades` expone estados cargando/error/datos; los selectores de Inicio consumen ese hook. Las pruebas backend se ejecutaron con dotnet test estándar. La comparación de fecha admite tolerancia de un microsegundo por precisión de PostgreSQL.

Pruebas reproducibles y requisitos locales: `../backend/tests/SikuaRutas.IntegrationTests/README.md`. No se requirió una migración nueva: la columna espacial ya existía. La advertencia NU1903 de Microsoft.OpenApi 2.0.0 sigue sin resolverse.

Segmentos: GET de colección e id, POST, PUT y DELETE lógico; D-022 bloquea DELETE si una ruta activa utiliza el segmento. Tiene 16 casos HTTP. Persistencia normaliza los extremos por id ascendente y una restricción única parcial impide duplicados activos aun con solicitudes simultáneas. Valida comunidades existentes/activas, extremos distintos, distancia positiva, tipo de camino, al menos un medio de transporte y LineString GeoJSON con coordenadas WGS84 válidas. D-014 fue confirmada: el esquema usa `text[]`. RF-024/D-023 tiene listas centralizadas y editables en `appsettings.json`; la API valida los valores configurados, cuyos valores actuales son placeholders del backlog. La geometría no verifica que sus extremos coincidan espacialmente con ubicaciones de comunidades. La geometría todavía no verifica que sus extremos coincidan con ubicaciones de comunidades; queda RF-026 pendiente de precisión/tolerancia.

Las migraciones de Segmentos y Rutas están aplicadas en `sikua_rutas_dev`; la última es `20261001013834_AgregarRutasYRelacionRutaSegmento`. D-030 fija rutas direccionales y búsqueda exacta. El servicio valida continuidad, sentidos, orden, comunidades/segmentos activos, y deriva distancia total. D-022 informa ids de rutas activas que bloquean desactivar un segmento. La búsqueda devuelve solo rutas activas en orden exacto y prioriza la ruta principal. Suite final: 61 aprobadas, 0 fallidas (2026-10-01). El usuario confirmó que los estados de búsqueda (ruta principal, alternativas y sin resultados) funcionan en móvil y escritorio, y que la interfaz incluye recorrido y detalle expandible por tramo en Inicio. Siguiente incremento del backlog: implementar la consulta de detalle de comunidad según RF-015 y la tarea 10 de `TASKS.md`. RF-026 sigue pendiente. También siguen pendientes autenticación y despliegue; la advertencia NU1903 y las versiones flotantes de paquetes requieren su propio incremento.




