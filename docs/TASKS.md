# TASKS.md

## Estado verificado y vigencia — 2026-10-04

El backend tiene CRUD de Comunidad, Segmento y Ruta; búsqueda direccional exacta y 61 pruebas aprobadas. El frontend consulta comunidades y rutas desde Inicio; muestra resultados con un resumen y línea de recorrido, con condición actual por tramo y tiempo estimado pendiente. Ver [CURRENT_STATE.md](CURRENT_STATE.md) para el inventario y punto exacto de reanudación.

- La estructura `/docs` y los documentos canónicos ya existen; la especificación visual está en `DESIGN_SPEC.md`. Backend, configuración local, frontend y `.gitignore` están creados. El frontend compila; la búsqueda y presentación básica de rutas ya están implementadas. D-033 conserva por ahora los resultados dentro de Inicio.
- El backend de las tareas 1–7 está implementado; 61 pruebas pasan. D-014 confirmó `text[]`, RF-024 valida catálogos configurables, D-022 protege segmentos usados por rutas, y el módulo de rutas usa origen/destino direccional según D-030. El detalle ampliado de segmento ya está implementado en frontend; quedan pendientes RF-026, administración y otras pantallas. Consulta y escritura siguen sin autenticación conforme a D-029.
- Los apartados B, C, D, E y H de «BLOQUEADO / PENDIENTE DE VALIDAR» conservan preguntas antiguas. Quedaron resueltas en su alcance inicial por D-020–D-025 y la actualización al final de este documento: bidireccionalidad, unicidad por par, desactivación protegida, flujo QGIS/GeoJSON y demo con conexión. No deben reabrirse como bloqueos del MVP. El alcance del mapa offline sigue pendiente.
- La tarea 12 deberá implementar el flujo aceptado QGIS → GeoJSON por segmento (RF-025/RF-026, D-024); KML/KMZ y dibujo avanzado son futuros, no alternativas pendientes de selección para el MVP.
- Al abordar las tareas 3, 5 y 6, aplicar D-020: extremos A/B para Segmento y sentido en RutaSegmento; continuidad y selección deben considerar ambos sentidos. Las listas de campos antiguas de este backlog no son un esquema definitivo. La nomenclatura direccional de Ruta se consolidó en D-030: origen/destino exactos; el sentido del segmento permanece por tramo.
- Autenticación, despliegue y valores definitivos siguen pendientes con el alcance indicado por D-023, D-026 y D-027.

Esta nota explicita la vigencia de los apartados históricos sin presentar decisiones documentadas como funcionalidades implementadas.

## Propósito

Este documento organiza el trabajo pendiente de Sikua Rutas como backlog operativo de alto nivel.

No reemplaza `REQUIREMENTS.md` ni `DECISIONS.md`. Su función es indicar qué trabajo debe realizarse primero, qué viene después y qué asuntos todavía requieren validación.

Los estados principales son:

```text
AHORA
SIGUIENTE
DESPUÉS
BLOQUEADO / PENDIENTE DE VALIDAR
HECHO RECIENTEMENTE
```

---

# AHORA

## 1. Crear la estructura inicial del repositorio

- Crear solución del backend en ASP.NET Core Web API.
- Crear proyecto frontend con React + TypeScript.
- Crear estructura base para documentación en `/docs`.
- Incluir los documentos canónicos:
  - `PROJECT_CONTEXT.md`
  - `REQUIREMENTS.md`
  - `ARCHITECTURE.md`
  - `DECISIONS.md`
  - `AGENTS.md`
  - `TASKS.md`
- Definir configuración inicial de desarrollo.
- Preparar `.gitignore`.
- Preparar archivo de variables de entorno de ejemplo si es necesario.

## 2. Preparar PostgreSQL + PostGIS

- Crear base de datos de desarrollo.
- Habilitar extensión PostGIS.
- Definir estrategia de migraciones.
- Validar conexión desde el backend.
- Documentar configuración local mínima.

## 3. Implementar modelo de persistencia inicial

Crear las estructuras:

### `comunidad`

Campos esperados:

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

### `segmento`

Campos esperados:

```text
id_segmento
id_comunidad_origen
id_comunidad_destino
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

### `ruta`

Campos esperados:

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

### `ruta_segmento`

Campos esperados:

```text
id_ruta
id_segmento
orden
```

## 4. Implementar módulo de Comunidades

Backend (implementado y probado; 61 pruebas de integración aprobadas en toda la solución):

- crear comunidad;
- listar comunidades;
- obtener comunidad por id;
- editar comunidad;
- desactivar comunidad;
- validar nombre obligatorio;
- soportar ubicación opcional mediante longitud y latitud; validar ambas juntas y sus rangos geográficos.

Frontend (pendiente):

- listado de comunidades;
- formulario de creación;
- formulario de edición;
- estado activo/inactivo;
- experiencia responsive.

Pruebas:

- creación válida;
- rechazo de nombre vacío;
- edición;
- desactivación;
- consulta por id.

## 5. Implementar módulo de Segmentos

Estado backend: CRUD implementado y verificado; 61 pruebas totales (16 casos HTTP de Segmentos). D-014 confirmó `text[]`; RF-024 usa catálogos configurables; D-022 protege la desactivación de segmentos usados por rutas activas. Pendiente validar alineación espacial RF-026. El frontend sigue pendiente.

Backend:

- crear segmento;
- listar segmentos;
- obtener segmento por id;
- editar segmento;
- desactivar segmento.

Validaciones implementadas en el CRUD base:

```text
comunidad_a != comunidad_b
distancia_km > 0
medios_transporte.length >= 1
comunidades existentes y activas
par no ordenado único entre segmentos activos
LineString GeoJSON válido si se proporciona
```

Además:

- origen y destino deben existir;
- origen y destino deben estar activos al crear el segmento.

Frontend:

- listado;
- formulario de creación;
- formulario de edición;
- selección de origen y destino;
- captura de distancia;
- tipo de camino;
- selección múltiple de medios de transporte;
- dificultad;
- condición;
- características;
- observaciones;
- fecha de última verificación.

Pruebas:

- creación válida;
- rechazo de origen igual a destino;
- rechazo de distancia inválida;
- rechazo sin medios de transporte;
- edición;
- desactivación.

---

# SIGUIENTE

## 6. Implementar módulo de Rutas

Estado backend: CRUD, composición y sentido por tramo implementados; 13 casos HTTP de Ruta y 61 pruebas totales aprobadas. D-030 define origen/destino direccional y búsqueda exacta. Pendiente frontend.

- crear ruta;
- listar rutas;
- obtener ruta por id;
- editar ruta;
- desactivar ruta;
- marcar ruta como principal;
- asociar segmentos;
- ordenar segmentos.

Validaciones obligatorias:

```text
origen(ruta) != destino(ruta)
segmentos.length >= 1
origen(primer segmento) == origen(ruta)
destino(segmento N) == origen(segmento N+1)
destino(último segmento) == destino(ruta)
```

También validar:

- no repetir orden dentro de la misma ruta;
- no repetir un segmento dentro de la misma ruta en el MVP;
- solo una ruta principal activa por combinación origen-destino.

Frontend:

- listado de rutas;
- creación de ruta por pasos;
- selección de origen y destino;
- selección manual de segmentos;
- ordenamiento;
- revisión antes de guardar;
- edición.

UX:

- después de agregar un segmento, priorizar segmentos cuyo origen coincida con el destino actual;
- no calcular automáticamente la ruta.

Pruebas:

- ruta válida;
- ruta discontinua;
- origen incorrecto;
- destino incorrecto;
- orden duplicado;
- distancia total derivada;
- ruta principal.

## 7. Implementar consulta principal de rutas

Backend y frontend de búsqueda exacta implementados. Inicio carga comunidades activas, consulta origen/destino y muestra carga, error, ausencia de resultados y rutas devueltas. D-030 requiere respetar el sentido exacto. D-033 mantiene los resultados en Inicio. El usuario confirmó la revisión visual de una ruta principal, rutas alternativas y ausencia de resultados en móvil y escritorio.

Frontend mobile-first:

- selector de comunidad de origen;
- selector de comunidad de destino;
- botón de búsqueda;
- estados de carga;
- mensaje cuando no existe ruta registrada.
- Validación manual confirmada por el usuario: principal, alternativas y búsqueda sin resultados en móvil y escritorio.

Backend:

```text
GET /api/rutas/buscar?origen={id}&destino={id}
```

Respuesta:

- ruta principal;
- rutas alternativas si existen;
- segmentos en orden;
- comunidades relacionadas;
- distancia total;
- información operativa de cada segmento.

## 8. Implementar detalle de ruta

Estado parcial: Inicio presenta encabezado de recorrido, distancia total, tiempo pendiente, cantidad de tramos/comunidades y línea de comunidades con distancia, tipo de camino, medios y condición por tramo. Cada tramo incluye detalle expandible con valores destacados, etiquetas, separadores, medios, características y observaciones en texto simple. D-033 mantiene esta vista inline. El usuario confirmó compilación, revisión visual del detalle y búsqueda principal/alternativas/sin resultados en móvil y escritorio.

Mostrar:

- origen;
- destino;
- nombre personalizado;
- distancia total;
- cantidad de segmentos;
- comunidades intermedias;
- segmentos en orden;
- distancia por segmento;
- tipo de camino;
- medios de transporte;
- dificultad;
- condición;
- características;
- observaciones relevantes.

La experiencia debe priorizar legibilidad en móvil.

## 9. Implementar detalle de segmento

Implementado en frontend: cada tramo se expande en la línea del recorrido para presentar sus datos en tarjetas y etiquetas, manteniéndose dentro de Inicio conforme a D-033.

Mostrar:

- origen;
- destino;
- distancia;
- tipo de camino;
- medios de transporte;
- dificultad;
- condición actual;
- características;
- observaciones;
- fecha de última verificación.

## 10. Implementar detalle de comunidad

Mostrar:

- nombre;
- nombre alternativo;
- descripción;
- observaciones;
- ubicación si existe;
- rutas relacionadas;
- segmentos relacionados.

---

# DESPUÉS

## 11. Integrar mapas

Frontend:

- instalar e integrar Leaflet;
- utilizar OpenStreetMap como base cartográfica;
- representar comunidades con ubicación;
- representar segmentos con geometría;
- representar todos los segmentos de una ruta;
- resaltar la ruta seleccionada;
- permitir abrir detalle desde elementos cartográficos cuando sea útil.

Backend:

- exponer geometrías en GeoJSON o formato equivalente;
- verificar manejo correcto de SRID 4326.

Pruebas:

- segmento con geometría;
- segmento sin geometría;
- comunidad con ubicación;
- comunidad sin ubicación;
- ruta parcialmente georreferenciada.

## 12. Incorporar captura/importación de geometrías

Definir el flujo definitivo para obtener geometrías.

Opciones que deben evaluarse:

- importación desde GeoJSON;
- importación desde KML/KMZ;
- geometrías exportadas desde QGIS;
- dibujo manual en la aplicación;
- carga desde datos GPS.

No implementar una opción definitiva antes de validar cuál es el flujo real de trabajo del TCU.

## 13. Evaluar usuarios, autenticación y permisos al final

D-029: su incorporación no está confirmada. Durante la implementación, consulta y escritura funcionan sin autenticación ni permisos. Al final decidir si se necesitan usuarios y, en ese caso, definir mecanismo y alcance antes de implementarlos. Esta evaluación no bloquea los módulos actuales.

## 14. Mejorar panel administrativo

Crear panel con acceso a:

- comunidades;
- segmentos;
- rutas.

Incluir:

- búsquedas;
- filtros;
- conteos;
- estados activo/inactivo;
- acciones rápidas.

## 15. Afinar responsive y UX mobile-first

Validar:

- navegación inferior o alternativa equivalente;
- formularios cómodos en móvil;
- controles táctiles;
- legibilidad;
- tamaños de botones;
- tarjetas de segmentos;
- visualización de rutas largas;
- uso del mapa en pantallas pequeñas.

## 16. Preparar despliegue inicial

Definir:

- hosting del frontend;
- hosting del backend;
- PostgreSQL/PostGIS;
- variables de entorno;
- HTTPS;
- secretos;
- CORS;
- logs básicos;
- estrategia de backups.

No elegir infraestructura más compleja de la necesaria.

---

# MÁS ADELANTE

## 17. PWA

Evaluar e implementar:

- instalación desde navegador;
- manifest;
- service worker;
- cache de recursos estáticos.

## 18. Consulta offline

Diseñar una estrategia para disponer sin conexión de:

- comunidades;
- rutas;
- segmentos;
- información operativa relevante.

Evaluar si también es viable cachear mapas o capas específicas respetando las condiciones del proveedor cartográfico.

## 19. Fotografías

Evaluar asociación de fotografías con:

- segmentos;
- comunidades;
- cruces de río;
- puentes;
- puntos importantes.

Definir almacenamiento de archivos separado de la base de datos.

## 20. Historial de condiciones

Evaluar si la condición de un segmento debe dejar de ser únicamente un valor actual y pasar a registrar historial.

Posible necesidad futura:

```text
Segmento
└── HistorialCondicion
```

No crear esta entidad antes de validar la necesidad.

## 21. Auditoría por usuario

Evaluar:

- creado por;
- actualizado por;
- quién verificó;
- historial de modificaciones.

## 22. Importación masiva

Si existe información GIS o tabular consolidada, evaluar importación masiva desde:

- CSV;
- GeoJSON;
- KML/KMZ;
- archivos generados en QGIS.

## 23. Mejoras de información territorial

Evaluar, según necesidad real:

- puntos de referencia;
- escuelas;
- liceos;
- puentes;
- ríos;
- entradas;
- zonas de señal;
- otros elementos útiles.

No ampliar el modelo hasta tener casos de uso confirmados.

---

# BLOQUEADO / PENDIENTE DE VALIDAR

## A. Valores controlados definitivos — NO BLOQUEA EL MVP

Las listas definitivas aún no están disponibles.

Se utilizarán placeholders centralizados y modificables para:

### Tipos de camino

Ejemplos preliminares:

- Carretera.
- Lastre.
- Tierra.
- Sendero.
- Otro.

### Medios de transporte

Ejemplos preliminares:

- Vehículo.
- 4x4.
- Moto.
- Caballo.
- A pie.

### Dificultad

Ejemplos preliminares:

- Baja.
- Media.
- Alta.

### Condición

Ejemplos preliminares:

- Buena.
- Regular.
- Mala.
- No transitable.

### Características

Ejemplos preliminares:

- Cruce de río.
- Puente.
- Pendiente pronunciada.
- Zona de barro.
- Sin señal telefónica.

Estas listas no deben tratarse todavía como definitivas.

## B. Flujo real para obtener geometrías

Pendiente decidir de dónde vendrán las geometrías de los segmentos.

Se requiere validar el flujo operativo real:

```text
QGIS
KML/KMZ
GeoJSON
GPS
dibujo manual
otro
```

## C. Comportamiento al desactivar un segmento usado por una ruta — RESUELTO (D-022)

Se impide desactivar un segmento utilizado por una ruta activa y la API identifica las rutas que bloquean la operación.

Opciones históricas (resueltas, no pendientes):

- impedir la desactivación;
- permitirla y marcar las rutas como incompletas;
- desactivar las rutas relacionadas;
- solicitar confirmación y acción explícita.

No asumir una opción hasta tomar una decisión.

## D. Duplicidad de segmentos

Debe definirse si se permiten dos segmentos distintos entre las mismas comunidades.

Ejemplo:

```text
Kabébata → Shikabali
vía río

Kabébata → Shikabali
vía montaña
```

Si este caso existe realmente, será necesario definir un identificador o nombre de referencia adicional.

## E. Sentido de los segmentos — RESUELTO (D-020)

Un segmento puede recorrerse en ambos sentidos; cada `RutaSegmento` registra el sentido del tramo. La ruta completa es direccional según D-030. La pregunta histórica era si un segmento:

```text
A → B
```

puede asumirse utilizable también como:

```text
B → A
```

o si la dirección puede cambiar:

- dificultad;
- accesibilidad;
- distancia operacional;
- tiempo;
- condiciones.

Hasta validarlo, no asumir bidireccionalidad automática.

## F. Autenticación

Pendiente seleccionar mecanismo concreto para administración.

## G. Infraestructura de despliegue

Pendiente definir dónde se desplegarán:

- frontend;
- backend;
- PostgreSQL/PostGIS.

## H. Offline

Pendiente validar el grado real de conectividad durante las giras para determinar prioridad y alcance del modo offline.

---

# HECHO RECIENTEMENTE

- Definido el propósito inicial de Sikua Rutas.
- Definido el alcance del MVP.
- Confirmado que las rutas ya existen y se registrarán manualmente.
- Descartado el routing automático como responsabilidad inicial.
- Definidas tres entidades principales:
  - Comunidad;
  - Segmento;
  - Ruta.
- Definida `RutaSegmento` como relación ordenada.
- Establecido que el dominio utilizará nombres en español.
- Establecido que medios de transporte no serán una entidad independiente.
- Aplicado el mismo criterio a tipo de camino y características.
- Definidos campos obligatorios, opcionales y derivados.
- Definidos casos de uso principales.
- Definidas pantallas mínimas del MVP.
- Definida arquitectura técnica inicial.
- Propuesto React + TypeScript + Tailwind para frontend.
- Propuesto ASP.NET Core Web API para backend.
- Propuesto PostgreSQL + PostGIS para persistencia.
- Propuesto Leaflet + OpenStreetMap para mapas.
- Definido backend como monolito modular.
- Definido modelo físico inicial.
- Definida eliminación lógica.
- Definida distancia total como dato derivado.
- Definida geometría como opcional inicialmente.
- Creada la fuente de verdad inicial:
  - `PROJECT_CONTEXT.md`
  - `REQUIREMENTS.md`
  - `ARCHITECTURE.md`
  - `DECISIONS.md`
  - `AGENTS.md`
  - `TASKS.md`

# ACTUALIZACIÓN DE PUNTOS PENDIENTES

## Resueltos

### Valores controlados

No bloquean el MVP.

Se utilizarán placeholders modificables hasta contar con valores definitivos.

### Desactivación de segmentos

Resuelto:

```text
No se puede desactivar un segmento utilizado por una ruta activa.
```

### Segmentos duplicados

Resuelto para el MVP:

```text
Solo un segmento activo por par de comunidades.
```

### Dirección

Resuelto:

```text
Los segmentos son bidireccionales.
```

La dirección de recorrido se almacena en la relación Ruta-Segmento.

### Geometrías

Resuelto:

```text
QGIS → GeoJSON → Sikua Rutas → PostGIS
```

Cada geometría corresponde a un segmento.

### Offline

Resuelto en cuanto a prioridad:

- prioridad futura: muy alta;
- demo inicial: requiere conexión;
- implementación offline: posterior al MVP.

## Continúan pendientes

### Autenticación y permisos

Se definirá en una etapa avanzada de implementación.

### Infraestructura de despliegue

Pendiente de decisión.








