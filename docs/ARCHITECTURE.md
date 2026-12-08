# ARCHITECTURE.md

## Estado

Este documento describe la arquitectura de Sikua Rutas y distingue el diseño pendiente de las capacidades existentes.

Implementado: backend ASP.NET Core .NET 10, PostgreSQL/PostGIS con EF Core, y módulos Comunidad, Segmento y Ruta en un monolito modular. Rutas incluyen composición ordenada por segmentos, sentido por tramo y búsqueda direccional exacta (D-030). El frontend React + TypeScript + Tailwind con Vite tiene layout, búsqueda por comunidades y presentación del recorrido en Inicio. D-033 mantiene los resultados inline mientras se completa la experiencia; el detalle expandido de segmento está pendiente. `/health` verifica el proceso; OpenAPI se expone solo en Development. Ver `../backend/README.md`, `../frontend/` y `CURRENT_STATE.md` para el estado comprobado.

La arquitectura deberá mantenerse simple y proporcional al alcance del proyecto.

## Principio arquitectónico

La solución se divide en tres responsabilidades principales:

1. **Frontend** — experiencia de usuario, consulta, administración y visualización de mapas.
2. **Backend** — reglas de negocio, validaciones, autenticación y exposición de API.
3. **Persistencia** — almacenamiento de comunidades, segmentos, rutas y geometrías.

## Arquitectura de alto nivel

```text
Usuario
  │
  │ HTTPS
  ▼
Frontend Web / PWA
React + TypeScript
  │
  │ REST / JSON
  ▼
ASP.NET Core Web API
  │
  ▼
PostgreSQL + PostGIS
```

## Frontend

### Tecnologías

- React 19 y TypeScript 6.
- Vite 8 para desarrollo y compilación.
- Tailwind CSS 4.
- Lucide React para iconografía.
- Leaflet para mapas.
- OpenStreetMap como base cartográfica inicial.
- Diseño responsive.
- Enfoque mobile-first.
- Posibilidad de evolucionar a PWA.

La aplicación vive en `frontend/` y organiza el código por funcionalidades y recursos compartidos, conforme a D-031. En desarrollo, Vite reenvía `/api/*` a `https://localhost:7175`, el perfil HTTPS local del backend, aceptando su certificado de desarrollo mediante `secure: false`. Inicio carga comunidades activas, busca rutas en el sentido exacto solicitado y muestra la lista y el recorrido vertical en la misma página (D-033). Los selectores usan `appearance: base-select` como mejora progresiva cuando el navegador lo admite y conservan el control estándar como fallback (D-032). El detalle ampliado de los segmentos sigue pendiente.

Estructura actual relevante:

```text
src/
├── app/                         # composición de la aplicación
├── features/
│   ├── comunidades/{api,hooks,types}
│   └── rutas/pages
├── shared/
│   ├── components/layout
│   ├── services/api             # cliente HTTP y errores comunes
│   └── styles                   # tokens, estilos globales y Tailwind
└── main.tsx
```

Los estilos de página y componentes se mantienen en CSS Modules junto a la funcionalidad o componente; Tailwind está configurado globalmente para utilidades cuando sean convenientes.

### Responsabilidades

El frontend deberá:

- permitir seleccionar origen y destino;
- consultar rutas;
- mostrar el detalle de una ruta;
- mostrar segmentos y comunidades intermedias;
- visualizar rutas en mapa;
- mostrar detalle de segmentos;
- mostrar detalle de comunidades;
- ofrecer pantallas administrativas;
- validar de forma preventiva los formularios;
- facilitar la construcción manual de rutas.

Las validaciones del frontend no sustituyen las validaciones del backend.

## Backend

### Tecnología propuesta

**ASP.NET Core Web API**

### Estilo arquitectónico

**Monolito modular.**

No se utilizarán microservicios para el MVP.

Los módulos principales serán:

```text
API
├── Comunidades
├── Segmentos
├── Rutas
└── Autenticación
```

### Responsabilidades

El backend deberá:

- aplicar reglas de negocio;
- validar comunidades;
- validar segmentos;
- validar rutas;
- garantizar la continuidad de los segmentos de una ruta;
- calcular datos derivados;
- exponer operaciones CRUD;
- recuperar rutas por origen y destino;
- controlar acceso administrativo;
- convertir o exponer geometrías en un formato adecuado para el frontend;
- mantener separación entre lógica de negocio y persistencia.

## Persistencia

### Tecnología propuesta

- PostgreSQL.
- PostGIS para datos geográficos.

### Entidades persistidas principales

- `comunidad`
- `segmento`
- `ruta`
- `ruta_segmento`

`ruta_segmento` representa la relación ordenada entre rutas y segmentos y no se considera una entidad principal del dominio.

## Modelo físico inicial

### comunidad

```text
id_comunidad
nombre
nombre_alternativo
descripcion
ubicacion
observaciones
activa
fecha_creacion
fecha_actualizacion
```

`ubicacion` utilizará inicialmente:

```text
geometry(Point, 4326)
```

y podrá ser nula.

### segmento

```text
id_segmento
id_comunidad_a
id_comunidad_b
distancia_km
tipo_camino
medios_transporte[]
dificultad
condicion_actual
caracteristicas[]
observaciones
fecha_ultima_verificacion
geometria
activo
fecha_creacion
fecha_actualizacion
```

`geometria` utilizará inicialmente:

```text
geometry(LineString, 4326)
```

y podrá ser nula.

### ruta

```text
id_ruta
id_comunidad_origen
id_comunidad_destino
nombre_personalizado
descripcion
observaciones
es_principal
activa
fecha_creacion
fecha_actualizacion
```

### ruta_segmento

```text
id_ruta
id_segmento
orden
```

Restricciones esperadas:

- una posición `orden` no puede repetirse dentro de la misma ruta;
- un segmento no debe repetirse dentro de una misma ruta en el MVP;
- `orden` debe ser mayor que cero.

## Valores controlados

Los siguientes conceptos **no son entidades del dominio**:

- tipo de camino;
- medio de transporte;
- dificultad;
- condición;
- característica del segmento.

Se manejarán como valores controlados.

Ejemplos iniciales, sujetos a validación con el conocimiento real del TCU:

### Tipo de camino

- Carretera.
- Lastre.
- Tierra.
- Sendero.
- Otro.

### Medio de transporte

- Vehículo.
- 4x4.
- Moto.
- Caballo.
- A pie.

### Dificultad

- Baja.
- Media.
- Alta.

### Condición

- Buena.
- Regular.
- Mala.
- No transitable.

### Características

Ejemplos:

- Cruce de río.
- Puente.
- Pendiente pronunciada.
- Zona de barro.
- Sin señal telefónica.

Estas listas no se consideran definitivas.

## Almacenamiento de colecciones simples

Para el modelo inicial se propone utilizar arreglos de texto de PostgreSQL para:

```text
medios_transporte
caracteristicas
```

Ejemplo conceptual:

```text
["Moto", "Caballo", "A pie"]
```

No se utilizarán entidades independientes mientras estos conceptos no necesiten información o comportamiento propios.

## Datos geográficos

### Comunidad

Se representa como un punto geográfico.

```text
geometry(Point, 4326)
```

### Segmento

Se representa como una línea geográfica.

```text
geometry(LineString, 4326)
```

La geometría tiene como finalidad principal representar el recorrido sobre el mapa.

La distancia operativa registrada en `distancia_km` no se sustituirá automáticamente por la longitud calculada desde la geometría.

## Visualización de mapas

Flujo conceptual:

```text
PostGIS
   ↓
Backend
   ↓
GeoJSON
   ↓
Leaflet
   ↓
Mapa
```

El mapa no realiza routing.

Su responsabilidad es representar comunidades y segmentos previamente registrados.

## Consulta de rutas

El flujo principal será:

```text
Origen + Destino
      ↓
Backend busca ruta registrada
      ↓
Recupera ruta_segmento
      ↓
Ordena segmentos
      ↓
Carga detalle de segmentos
      ↓
Calcula valores derivados
      ↓
Devuelve resultado
```

No se ejecutará un algoritmo de búsqueda de rutas.

## Reglas de continuidad

Al crear o editar una ruta, el backend debe comprobar:

```text
destino(segmento N) == origen(segmento N+1)
```

Además:

```text
origen(primer segmento) == origen(ruta)
```

y:

```text
destino(último segmento) == destino(ruta)
```

El frontend deberá ayudar al usuario mostrando preferentemente segmentos que continúen desde el último punto seleccionado.

## Datos derivados

No deberán persistirse cuando puedan obtenerse de forma confiable desde los datos fuente.

Ejemplos:

### Nombre visual del segmento

```text
comunidad_origen.nombre + " → " + comunidad_destino.nombre
```

### Nombre visual de una ruta

```text
comunidad_origen.nombre + " → " + comunidad_destino.nombre
```

Puede existir además un `nombre_personalizado` opcional para diferenciar alternativas.

### Distancia total

```text
SUM(segmento.distancia_km)
```

## Acceso

### Consulta

La consulta de rutas podrá ser pública en el MVP.

### Administración

La creación y modificación de:

- comunidades;
- segmentos;
- rutas;

se implementará sin autenticación ni permisos por ahora, conforme a D-029.

Al final se decidirá si se incorpora autenticación y, en ese caso, su mecanismo.

## Eliminación lógica

Las entidades principales utilizarán estado activo/inactivo.

No se eliminarán físicamente registros durante el flujo normal de administración.

Esto evita romper relaciones existentes entre comunidades, segmentos y rutas.

## Auditoría mínima

Las entidades principales almacenarán:

- `fecha_creacion`;
- `fecha_actualizacion`.

El historial completo de cambios y el registro de usuario responsable quedan fuera del MVP.

## API inicial propuesta

### Comunidades

```text
GET    /api/comunidades
GET    /api/comunidades/{id}
POST   /api/comunidades
PUT    /api/comunidades/{id}
DELETE /api/comunidades/{id}
```

`DELETE` deberá implementar desactivación lógica.

### Segmentos

```text
GET    /api/segmentos
GET    /api/segmentos/{id}
POST   /api/segmentos
PUT    /api/segmentos/{id}
DELETE /api/segmentos/{id}
```

### Rutas

```text
GET    /api/rutas
GET    /api/rutas/{id}
POST   /api/rutas
PUT    /api/rutas/{id}
DELETE /api/rutas/{id}
```

### Búsqueda

```text
GET /api/rutas/buscar?origen={id}&destino={id}
```

## PWA y funcionamiento offline

La aplicación deberá diseñarse de forma que pueda evolucionar hacia PWA.

El funcionamiento offline no es requisito obligatorio del primer MVP.

Se considera una extensión de alto valor debido al contexto territorial y a la posibilidad de conectividad limitada durante las giras.

## Simplicidad tecnológica

Para el MVP no se utilizarán salvo necesidad futura demostrada:

- microservicios;
- Kafka;
- Kubernetes;
- CQRS;
- event sourcing;
- GraphQL;
- Redis;
- motores de routing;
- infraestructura distribuida compleja.

## Segmentos bidireccionales

El modelo de persistencia debe reflejar que un segmento no tiene una dirección intrínseca. La ruta, en cambio, tiene dirección explícita de origen a destino (D-030).

Se utilizarán nombres neutrales para sus extremos:

```text
id_comunidad_a
id_comunidad_b
```

La orientación de uso se determina dentro de la ruta mediante `ruta_segmento.sentido`.

### ruta_segmento

La relación entre ruta y segmento deberá almacenar el sentido de recorrido.

Modelo conceptual:

```text
ruta_segmento
-------------
id_ruta
id_segmento
orden
sentido
```

Valores conceptuales posibles:

```text
A_B
B_A
```

La implementación concreta del campo `sentido` podrá ajustarse, pero debe permitir reconstruir correctamente el recorrido.

## Restricción de unicidad entre comunidades

Para el MVP solo podrá existir un segmento activo por par de comunidades.

La restricción debe ser independiente del orden de los extremos.

Conceptualmente:

```text
A ↔ B == B ↔ A
```

La implementación puede resolverse en backend y/o mediante una restricción normalizada en base de datos.

## Desactivación de segmentos relacionados

El backend debe impedir desactivar un segmento cuando exista al menos una ruta activa que lo utilice.

El sistema deberá informar qué rutas activas bloquean la operación.

## Valores controlados configurables

Los valores de:

```text
tipo_camino
medios_transporte
dificultad
condicion_actual
caracteristicas
```

no deben implementarse como ENUM rígidos de PostgreSQL.

Se manejarán como valores simples y configurables desde una fuente centralizada de la aplicación.

Mientras sigan siendo conceptos simples:

```text
tipo_camino          text
medios_transporte    text[]
dificultad           text
condicion_actual     text
caracteristicas      text[]
```

Las listas iniciales son placeholders y deben poder cambiar.

## Flujo de geometrías

El flujo inicial aceptado será:

```text
Datos GIS existentes
        ↓
       QGIS
        ↓
preparación / edición
        ↓
     GeoJSON
        ↓
   Sikua Rutas
        ↓
PostgreSQL + PostGIS
```

### Responsabilidad de QGIS

QGIS se utilizará para:

- preparar geometrías;
- limpiar trazados;
- dividir rutas completas en segmentos;
- revisar coordenadas;
- exportar GeoJSON.

### Responsabilidad de Sikua Rutas

Sikua Rutas deberá:

- recibir la geometría de un segmento;
- validar que sea un GeoJSON compatible;
- aceptar inicialmente geometrías `LineString`;
- guardar la geometría en PostGIS;
- mostrarla posteriormente con Leaflet.

La edición cartográfica avanzada dentro de la aplicación queda fuera del MVP.

La importación directa de KML/KMZ queda como mejora futura.

## Offline

La primera demo web requerirá conexión.

El funcionamiento offline es una prioridad futura alta, por lo que:

- la arquitectura frontend deberá poder evolucionar hacia PWA;
- no se deberá acoplar la consulta a procesos que requieran conectividad permanente innecesariamente;
- una futura estrategia podrá almacenar localmente comunidades, segmentos y rutas.

El alcance exacto del mapa offline se definirá posteriormente.

## Autenticación

La existencia de autenticación administrativa se evaluará al final. Actualmente consulta y escritura se implementan sin autenticación ni permisos (D-029).

No implementar una solución compleja de identidad hasta contar con especificaciones suficientes.

## Despliegue

La infraestructura final continúa pendiente.

No fijar proveedor cloud, hosting o topología de despliegue hasta tomar una decisión explícita.


## Persistencia y pruebas implementadas

Comunidad y Segmento utilizan SikuaRutasDbContext con EF Core 10, Npgsql y NetTopologySuite, configuraciones separadas y migraciones en Infraestructura/Persistencia/Migraciones. ComunidadServicio implementa creación y edición con ubicación opcional; SegmentoServicio implementa CRUD, arreglos text[] y geometría LineString opcional; ComunidadesController expone GET colección/id, POST (201), PUT (200) y DELETE lógico (204); inexistentes devuelven 404 y errores de validación 400. Sin autenticación según D-029. El listado contiene activas e inactivas ordenadas por nombre. La ubicación se recibe como longitud/latitud, se valida y persiste como Point SRID 4326; se devuelve en esos mismos campos. Segmento normaliza los ids de sus comunidades en orden ascendente, protege unicidad activa mediante índice único parcial y recibe geometría GeoJSON LineString validada en SRID 4326. Las colecciones se almacenan como `text[]` (D-014, aceptada 2026-10-01); sus valores se validan contra listas centrales y editables de `appsettings.json` (RF-024). Sus extremos no se comparan aún con los puntos de las comunidades. El borrado lógico de segmento consulta RutaSegmento e impide la operación cuando alguna ruta activa lo utiliza (D-022). La solución incluye pruebas xUnit contra PostgreSQL local con rollback por caso. Consultar CURRENT_STATE.md para resultados y límites.




