# DECISIONS.md

# Registro de decisiones

Este documento contiene decisiones de dominio, producto y arquitectura aceptadas para Sikua Rutas.

Las decisiones no deben modificarse silenciosamente. Si una decisión cambia, deberá registrarse una nueva entrada y marcar la anterior como reemplazada o modificada.

---

## D-001 — Las rutas serán definidas manualmente

**Estado:** Aceptada

### Contexto

Las rutas utilizadas dentro del territorio ya son conocidas por las personas que trabajan en la zona.

El objetivo de la aplicación no es descubrir automáticamente caminos ni determinar cuál es matemáticamente el mejor recorrido.

### Decisión

Las rutas se crearán manualmente mediante la selección y ordenamiento de segmentos previamente registrados.

### Consecuencias

- No se requiere implementar Dijkstra, A*, shortest path u otros algoritmos de routing en el MVP.
- El conocimiento local es la fuente principal para definir recorridos.
- El sistema sí debe validar que la secuencia de segmentos sea coherente.
- Pueden existir varias rutas conocidas entre el mismo origen y destino.
- Una ruta puede marcarse como principal.

---

## D-002 — El dominio se nombrará en español

**Estado:** Aceptada

### Decisión

Las entidades, propiedades, conceptos y nombres principales del dominio se manejarán en español.

Ejemplos:

```text
Comunidad
Segmento
Ruta
```

en lugar de:

```text
Community
Segment
Route
```

### Consecuencias

- El código de dominio deberá mantener nombres en español.
- La base de datos utilizará nombres en español.
- La documentación utilizará terminología consistente en español.

---

## D-003 — El dominio principal tendrá tres entidades

**Estado:** Aceptada

### Decisión

Las entidades principales serán:

- `Comunidad`;
- `Segmento`;
- `Ruta`.

`RutaSegmento` se utilizará como relación técnica para mantener el orden de segmentos de una ruta.

### Consecuencias

El diseño debe evitar crear entidades adicionales sin necesidad real.

---

## D-004 — Tipo de camino, transporte y características no serán entidades de dominio

**Estado:** Aceptada

### Contexto

Actualmente estos conceptos únicamente necesitan representar valores descriptivos simples.

No se requiere registrar propiedades independientes de cada medio de transporte, tipo de camino o característica.

### Decisión

Los siguientes conceptos se manejarán como valores controlados:

- tipo de camino;
- medio de transporte;
- dificultad;
- condición;
- características del segmento.

### Consecuencias

No se crearán entidades como:

```text
TipoTransporte
TipoCamino
Caracteristica
```

mientras no exista información o comportamiento propio que lo justifique.

Si esa necesidad aparece posteriormente, la decisión podrá reconsiderarse.

---

## D-005 — Un segmento puede pertenecer a múltiples rutas

**Estado:** Aceptada

### Decisión

La información de un camino se registrará una sola vez como `Segmento`.

El mismo segmento podrá formar parte de diferentes rutas.

### Consecuencias

- Se evita duplicar información.
- Una actualización de un segmento se refleja en todas las rutas que lo utilizan.
- La relación Ruta-Segmento será muchos-a-muchos con orden.

---

## D-006 — La distancia total de una ruta será derivada

**Estado:** Aceptada

### Decisión

La distancia total de una ruta no se almacenará manualmente.

Se calculará como:

```text
SUM(distancia_km de sus segmentos)
```

### Consecuencias

Una modificación en la distancia de un segmento se refleja automáticamente en las rutas que lo contienen.

---

## D-007 — La distancia registrada y la geometría son conceptos distintos

**Estado:** Aceptada

### Contexto

La geometría de un segmento puede ser aproximada, incompleta o provenir de fuentes GIS que no coincidan exactamente con la distancia operativa conocida.

### Decisión

`distancia_km` será el valor operativo registrado para el segmento.

La geometría será utilizada principalmente para representación cartográfica.

No se sustituirá automáticamente `distancia_km` por una distancia calculada desde la geometría.

---

## D-008 — Se utilizará una arquitectura web mobile-first

**Estado:** Aceptada

### Decisión

La aplicación será una aplicación web responsive diseñada primero para dispositivos móviles.

Se propone evolucionarla hacia PWA sin requerir inicialmente una aplicación móvil nativa.

### Consecuencias

- La UX principal se diseñará para pantallas pequeñas.
- La consulta será prioritaria frente a la administración.
- La arquitectura deberá permitir una futura estrategia offline.

---

## D-009 — Frontend React + TypeScript

**Estado:** Propuesta aceptada para la arquitectura inicial

### Decisión

El frontend se desarrollará inicialmente con:

- React;
- TypeScript;
- Tailwind CSS.

### Consecuencias

La decisión podrá reconsiderarse antes de iniciar implementación si existe una restricción institucional o técnica no conocida actualmente.

---

## D-010 — Leaflet + OpenStreetMap para visualización inicial

**Estado:** Propuesta aceptada para la arquitectura inicial

### Decisión

La visualización cartográfica utilizará inicialmente:

- Leaflet;
- OpenStreetMap como mapa base.

### Consecuencias

Leaflet mostrará geometrías existentes. No será responsable de calcular rutas.

---

## D-011 — ASP.NET Core Web API para backend

**Estado:** Propuesta aceptada para la arquitectura inicial

### Decisión

El backend utilizará ASP.NET Core Web API.

### Consecuencias

- Las reglas de negocio vivirán en el backend.
- La API expondrá operaciones REST.
- El frontend no será la única capa responsable de validar información.

---

## D-012 — Backend como monolito modular

**Estado:** Aceptada

### Decisión

El backend se implementará como un monolito modular.

### Consecuencias

No se utilizarán microservicios para el MVP.

Los módulos iniciales serán:

- Comunidades;
- Segmentos;
- Rutas;
- Autenticación.

---

## D-013 — PostgreSQL + PostGIS para persistencia

**Estado:** Propuesta aceptada para la arquitectura inicial

### Decisión

La persistencia utilizará:

- PostgreSQL;
- PostGIS para coordenadas y geometrías.

### Consecuencias

- Comunidad podrá almacenar `Point`.
- Segmento podrá almacenar `LineString`.
- El backend podrá exponer geometrías en GeoJSON.

---

## D-014 — Medios de transporte y características se almacenarán como colecciones simples

**Estado:** Aceptada (confirmada 2026-10-01)

### Decisión

Mientras sus necesidades continúen siendo simples:

```text
medios_transporte
caracteristicas
```

se almacenarán como colecciones de valores y no como entidades independientes.

En PostgreSQL se utilizará `text[]`. La decisión fue confirmada para el modelo Segmento del MVP el 2026-10-01.

### Consecuencias

Esta decisión deberá revisarse si estos conceptos adquieren metadatos o relaciones propias.

---

## D-015 — La geometría será opcional inicialmente

**Estado:** Aceptada

### Decisión

Será posible registrar una comunidad o segmento aunque todavía no se disponga de su información geográfica completa.

### Consecuencias

- `Comunidad.ubicacion` podrá ser nula.
- `Segmento.geometria` podrá ser nula.
- La falta de geometría no impedirá preservar información territorial útil.
- Solo los segmentos con geometría podrán representarse completamente en el mapa.

---

## D-016 — Eliminación lógica para entidades principales

**Estado:** Aceptada

### Decisión

`Comunidad`, `Segmento` y `Ruta` utilizarán estados activo/inactivo.

El flujo normal de administración no eliminará físicamente los registros.

### Consecuencias

Se preservan relaciones históricas y se reduce el riesgo de romper rutas existentes.

---

## D-017 — Consulta pública y administración protegida

**Estado:** Reemplazada por D-029 (se conserva el texto como antecedente).

### Decisión

En el MVP:

- consultar rutas no requerirá necesariamente autenticación;
- crear o modificar información requerirá acceso administrativo.

### Consecuencias

El mecanismo exacto de autenticación queda pendiente para la implementación.

---

## D-018 — La aplicación validará estructuralmente las rutas

**Estado:** Aceptada

### Decisión

Aunque la ruta sea definida manualmente, el sistema debe validar:

```text
origen(primer segmento) == origen(ruta)
destino(segmento N) == origen(segmento N+1)
destino(último segmento) == destino(ruta)
```

### Consecuencias

El conocimiento de la ruta sigue siendo humano, mientras que el sistema evita configuraciones incoherentes.

---

## D-019 — El funcionamiento offline queda fuera del MVP inicial

**Estado:** Aceptada

### Decisión

La consulta offline se considera una extensión de alto valor, pero no un requisito obligatorio de la primera versión.

### Consecuencias

La arquitectura debe evitar decisiones que hagan innecesariamente difícil incorporar offline posteriormente.

---

## D-020 — Los segmentos serán bidireccionales

**Estado:** Aceptada

### Contexto

Para el producto inicial, el camino entre dos comunidades se considera el mismo independientemente del sentido de recorrido.

### Decisión

Un segmento representará:

```text
Comunidad A ↔ Comunidad B
```

y no se duplicará como `A → B` y `B → A`.

La dirección de uso se representará cuando el segmento forme parte de una ruta.

### Consecuencias

- El modelo de `Segmento` utilizará extremos neutrales (`comunidad_a`, `comunidad_b`).
- `RutaSegmento` deberá conservar el sentido en el que se recorre el segmento.
- Las validaciones de continuidad deberán considerar dicho sentido.

---

## D-021 — Solo un segmento por par de comunidades en el MVP

**Estado:** Aceptada

### Decisión

No se permitirá más de un segmento activo para el mismo par de comunidades durante el MVP.

La combinación será independiente del orden:

```text
A ↔ B == B ↔ A
```

### Consecuencias

- No se requiere un nombre de referencia para diferenciar múltiples caminos entre las mismas comunidades.
- Si en el futuro aparece ese caso real, esta decisión deberá revisarse.

---

## D-022 — No se podrá desactivar un segmento utilizado por una ruta activa

**Estado:** Aceptada

### Decisión

La operación de desactivación de un segmento debe rechazarse si el segmento pertenece a una o más rutas activas.

### Consecuencias

- El backend deberá consultar dependencias antes de desactivar.
- El usuario deberá modificar o desactivar primero las rutas relacionadas.
- No se dejarán rutas activas apuntando a segmentos inactivos.

---

## D-023 — Los valores controlados serán placeholders modificables

**Estado:** Aceptada

### Contexto

Todavía no existen listas definitivas para tipos de camino, medios de transporte, dificultad, condición y características.

### Decisión

Se utilizarán valores iniciales de referencia, pero la implementación deberá permitir modificarlos posteriormente.

No se utilizarán ENUM rígidos de PostgreSQL para estos valores.

### Consecuencias

- Las opciones deberán centralizarse.
- Los formularios no deberán dispersar listas hardcodeadas en múltiples componentes.
- Los valores actuales no se consideran definitivos.

---

## D-024 — QGIS + GeoJSON será el flujo inicial de geometrías

**Estado:** Aceptada

### Decisión

QGIS será la herramienta inicial de preparación y edición de geometrías.

GeoJSON será el formato de intercambio inicial con Sikua Rutas.

Cada segmento podrá almacenar opcionalmente una geometría:

```text
geometry(LineString, 4326)
```

### Consecuencias

- Una ruta completa deberá dividirse en QGIS en segmentos coherentes con el dominio.
- La aplicación no necesita un editor GIS avanzado en el MVP.
- La importación directa de KML/KMZ y el dibujo manual en mapa quedan para mejoras posteriores.

---

## D-025 — Offline tiene prioridad futura alta, pero no forma parte de la demo inicial

**Estado:** Aceptada

### Contexto

La mayor parte del trayecto puede carecer de conexión.

### Decisión

La demo y primera versión web requerirán conexión.

El modo offline tendrá prioridad alta después del MVP inicial.

### Consecuencias

- La arquitectura deberá poder evolucionar hacia PWA/offline.
- No se implementará todavía almacenamiento offline completo.
- El alcance de mapas offline se definirá más adelante.

---

## D-026 — Autenticación y permisos quedan pendientes

**Estado:** Reemplazada por D-029 (se conserva el texto como antecedente).

### Decisión

No se seleccionará todavía un mecanismo definitivo de autenticación o autorización.

Se resolverá en una etapa posterior de implementación cuando existan especificaciones suficientes.

### Consecuencias

- La arquitectura debe conservar una frontera clara entre consulta y administración.
- No se debe sobre-diseñar identidad o roles en esta etapa.

---

## D-027 — Infraestructura de despliegue pendiente

**Estado:** Aceptada

### Decisión

No se selecciona todavía proveedor o infraestructura definitiva de despliegue.

### Consecuencias

La aplicación deberá evitar dependencias innecesarias de un proveedor específico mientras esta decisión siga abierta.

---

## D-028 — Estructura inicial ejecutable del backend

**Estado:** Aceptada

**Fecha:** 2026-09-27

### Decisión

Se concreta D-011/D-012 con ASP.NET Core sobre .NET 10, SDK 10.0.201 con rollForward latestPatch, una solución `backend/SikuaRutas.sln` y un proyecto `SikuaRutas.Api` con controladores. La organización inicial utiliza módulos dentro del proyecto y una carpeta de infraestructura para persistencia. Esta estructura fue autorizada para el incremento de creación del backend.

### Consecuencias

Las carpetas reservadas no representan módulos implementados. La separación inicial es organizativa dentro de un ensamblado. Se incorporan health checks del proceso y OpenAPI en Development. No se seleccionan ORM, autenticación ni despliegue; PostgreSQL/PostGIS sigue pendiente de integración. No reemplaza las decisiones de dominio existentes.

### Actualización operativa de D-028 — SDK instalado

Se actualiza la versión fijada del SDK de 10.0.201 a 10.0.401 porque la anterior ya no está instalada en el entorno. Se conserva latestPatch y el framework net10.0. Compilación por CLI verificada; carga en Visual Studio pendiente de reintentar. La versión inicial indicada arriba se conserva como antecedente.


---

## D-029 — Continuar sin usuarios, autenticación ni permisos

**Estado:** Aceptada

### Contexto

La instrucción explícita del responsable cambia la premisa anterior de RF-019: aún no está confirmado que exista autenticación en el producto final.

### Decisión

Continuar la implementación de consulta y escritura sin usuarios, autenticación ni permisos. Al final se evaluará si se incorporan y cómo. Sustituye D-017 y D-026; no selecciona ningún mecanismo de identidad.

### Consecuencias

- Los endpoints de creación, edición y desactivación pueden implementarse sin exigir sesión o permisos.
- Se mantiene la separación funcional entre consulta y administración de RF-018.
- La evaluación final de identidad queda en el backlog y no bloquea incrementos actuales.
- Esta decisión no implica que los endpoints ya estén implementados ni probados.


---

## D-030 — Las rutas son direccionales y la consulta compara el sentido exacto

**Estado:** Aceptada (confirmada 2026-10-01)

### Decisión

Una ruta tiene comunidad de origen y comunidad de destino; la consulta busca únicamente rutas registradas en ese mismo sentido. Una ruta registrada de A a B no aparece al buscar B a A. Los segmentos sí pueden recorrerse en ambos sentidos, y `ruta_segmento.sentido` registra la orientación usada por cada tramo.

### Consecuencias

- El contrato HTTP y la tabla `ruta` usan `comunidad_origen` y `comunidad_destino`.
- La unicidad de ruta principal se aplica a la pareja ordenada origen-destino.
- No se infiere ni genera una ruta inversa automáticamente.


---

## D-031 — Organización frontend por funcionalidades y recursos compartidos

**Estado:** Aceptada

**Fecha:** 2026-10-02

### Decisión

El frontend React se organiza por funcionalidades bajo `src/features/` y mantiene bajo `src/shared/` los componentes y servicios reutilizables. `src/app/` compone la aplicación y sus proveedores o navegación cuando se incorporen. Las carpetas concretas se adaptan a las necesidades reales del proyecto; no se crean módulos vacíos por anticipado.

### Consecuencias

- Tipos, API, hooks, componentes y páginas específicos pertenecen a su funcionalidad.
- Layout, cliente HTTP, errores comunes, tokens y estilos globales pertenecen a `shared`.
- Los CSS Modules permanecen junto a las páginas y componentes que estilizan; Tailwind queda disponible para utilidades cuando convenga.
- La separación no justifica capas o abstracciones sin uso actual.


---

## D-032 — Personalizar los selectores nativos como mejora progresiva

**Estado:** Aceptada

**Fecha:** 2026-10-02

### Decisión

Los selectores de comunidades conservarán el elemento nativo `<select>`. Se aplicará `appearance: base-select` y estilos de picker/opciones únicamente en navegadores que lo soporten; en los demás se mantiene el selector nativo con estilos base legibles.

### Consecuencias

- La lista permanece asociada al campo y no se implementa como un menú independiente.
- Se preservan el comportamiento y la semántica nativos de selección.
- El diseño personalizado depende del soporte del navegador y requiere validación cruzada antes de considerar cerrada la revisión visual.


---

## D-033 — Mantener los resultados de búsqueda dentro de Inicio en la primera versión

**Estado:** Aceptada para la implementación actual

**Fecha:** 2026-10-04

### Decisión

La búsqueda, lista de rutas y recorrido resultante permanecerán dentro de la página Inicio por ahora. No se agrega navegación a una página independiente de resultados o detalle en este incremento.

### Consecuencias

- Se conserva el flujo formulario → resultados inline.
- El resumen visual y el recorrido pueden seguir componentes separados dentro de la funcionalidad Rutas.
- El detalle ampliado de un segmento podrá abrirse inline desde su tramo.
- Una navegación separada podrá reconsiderarse después sin cambiar el contrato backend de búsqueda.
