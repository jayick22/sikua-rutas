# AGENTS.md

## Propósito

Este repositorio utiliza documentación viva como **fuente canónica de verdad** del proyecto Sikua Rutas.

Las conversaciones pueden ayudar a descubrir requisitos, decisiones o ideas, pero ningún agente debe asumir que el historial de chat constituye por sí mismo la verdad actual del proyecto.

Antes de implementar cambios, el agente debe consultar la documentación canónica relevante.

## Documentos canónicos

Revisar, según corresponda:

1. `PROJECT_CONTEXT.md`
2. `REQUIREMENTS.md`
3. `ARCHITECTURE.md`
4. `DECISIONS.md`
5. `DESIGN_SPEC.md` — referencia canónica para estructura visual, responsive, contenido y accesibilidad del frontend.

Responsabilidad de cada documento:

- `PROJECT_CONTEXT.md` — qué se está construyendo, para quién y por qué.
- `REQUIREMENTS.md` — comportamiento esperado, requisitos funcionales, reglas de negocio y restricciones no funcionales.
- `ARCHITECTURE.md` — cómo se estructura técnicamente el sistema y cuáles son sus límites.
- `DECISIONS.md` — decisiones de dominio, producto y arquitectura ya aceptadas.
- `DESIGN_SPEC.md` — experiencia visual aprobada para el frontend; no sustituye los requisitos funcionales ni las decisiones de dominio.

No duplicar innecesariamente la misma información entre documentos.

## Metodología de implementación

Toda implementación debe seguir el proceso definido en:

`docs/IMPLEMENTATION_WORKFLOW.md`

La implementación debe realizarse mediante incrementos pequeños,
verificables y documentados.

No se considera finalizada una tarea hasta completar, cuando corresponda:

1. implementación;
2. pruebas;
3. validación de criterios de aceptación;
4. actualización de documentación;
5. actualización del estado actual;
6. reporte de cierre.

## Principios fundamentales del proyecto

Los agentes deben preservar los siguientes principios salvo que exista una nueva decisión explícita que los reemplace.

### 1. Dominio en español

Los nombres principales del dominio deben mantenerse en español.

Ejemplos:

```text
Comunidad
Segmento
Ruta
```

Evitar introducir entidades como `Community`, `Segment` o `Route` cuando representen conceptos del dominio.

### 2. Rutas definidas manualmente

Las rutas ya son conocidas por las personas que trabajan en el territorio.

El sistema registra, administra, consulta y valida rutas. No debe introducir automáticamente algoritmos de routing como Dijkstra, A*, shortest path u optimización de rutas, salvo que una decisión posterior cambie expresamente este alcance.

### 3. Tres entidades principales de dominio

El núcleo del dominio es:

```text
Comunidad
Segmento
Ruta
```

`RutaSegmento` es una relación técnica para mantener la composición y orden de una ruta.

No crear nuevas entidades de dominio sin una necesidad real.

### 4. Valores simples no son entidades

Actualmente se manejan como valores controlados:

- tipo de camino;
- medio de transporte;
- dificultad;
- condición;
- características del segmento.

No deben convertirse en entidades independientes únicamente para almacenar un nombre.

Si en el futuro alguno de estos conceptos necesita propiedades, relaciones o comportamiento propios, se debe registrar una nueva decisión antes de cambiar el modelo.

### 5. El segmento es la unidad principal de conocimiento del recorrido

La mayor parte de la información operacional pertenece al segmento:

- distancia;
- tipo de camino;
- medios de transporte;
- dificultad;
- condición;
- características;
- observaciones;
- fecha de verificación;
- geometría.

Un segmento puede reutilizarse en múltiples rutas.

### 6. La ruta organiza segmentos existentes

Una ruta representa una secuencia ordenada de segmentos.

El sistema debe validar:

```text
origen(primer segmento) == origen(ruta)
destino(segmento N) == origen(segmento N+1)
destino(último segmento) == destino(ruta)
```

La selección de los segmentos sigue siendo manual.

### 7. Mobile-first

La experiencia principal debe diseñarse primero para teléfonos móviles.

La consulta de rutas tiene prioridad en la experiencia de usuario sobre las funciones administrativas.

### 8. La aplicación no intenta ser Google Maps

El propósito es ofrecer conocimiento especializado para el TC-645 y el territorio cabécar de Chirripó.

No ampliar silenciosamente el alcance hacia:

- navegación GPS;
- tráfico;
- instrucciones giro por giro;
- rutas óptimas;
- mapas generalistas;
- predicción automática de viaje.

## Arquitectura aceptada actualmente

La arquitectura inicial es:

```text
Frontend
React + TypeScript + Tailwind
        │
        │ REST / JSON
        ▼
Backend
ASP.NET Core Web API
        │
        ▼
PostgreSQL + PostGIS
```

Mapas:

```text
Leaflet + OpenStreetMap
```

Backend:

```text
Monolito modular
```

Módulos iniciales:

```text
Comunidades
Segmentos
Rutas
Autenticación
```

No introducir microservicios, mensajería, CQRS, event sourcing, Kubernetes u otra infraestructura compleja sin una necesidad concreta y una decisión documentada.

## Modelo de persistencia esperado

Las estructuras principales son:

```text
comunidad
segmento
ruta
ruta_segmento
```

### Comunidad

Puede almacenar una ubicación:

```text
geometry(Point, 4326)
```

La ubicación es opcional inicialmente.

### Segmento

Puede almacenar:

```text
geometry(LineString, 4326)
```

La geometría es opcional inicialmente.

La distancia operativa registrada en `distancia_km` y la longitud calculable desde la geometría son conceptos distintos.

### RutaSegmento

Debe preservar:

```text
id_ruta
id_segmento
orden
```

## Reglas de negocio que deben respetarse

Como mínimo:

- origen y destino de un segmento deben ser diferentes;
- la distancia debe ser mayor que cero;
- un segmento debe tener al menos un medio de transporte;
- una ruta debe contener al menos un segmento;
- los segmentos deben estar ordenados;
- los segmentos deben formar una cadena continua;
- un segmento puede reutilizarse en múltiples rutas;
- la distancia total de una ruta es derivada;
- puede existir más de una ruta entre el mismo origen y destino;
- solo una ruta activa debe ser principal para una misma combinación origen-destino;
- la geometría no es obligatoria para registrar conocimiento territorial útil;
- las entidades principales usan eliminación lógica.

## Antes de implementar

El agente debe:

1. leer los documentos canónicos relevantes;
2. identificar qué requisito o decisión respalda la tarea;
3. verificar que la implementación propuesta no contradiga decisiones aceptadas;
4. declarar cualquier supuesto significativo;
5. identificar dudas reales antes de inventar comportamiento;
6. mantener el alcance proporcional al MVP.

Si el código existente contradice la documentación:

1. identificar el conflicto;
2. revisar cuál fuente parece más reciente y confiable;
3. no cambiar silenciosamente una de las dos;
4. documentar la discrepancia;
5. pedir o proponer una resolución cuando sea necesario.

## Durante la implementación

Los agentes deben:

- utilizar nombres del dominio en español;
- mantener separación entre frontend, reglas de negocio y persistencia;
- ubicar las reglas de negocio en el backend;
- no depender únicamente de validaciones del frontend;
- evitar duplicar datos derivados;
- reutilizar segmentos existentes en lugar de duplicarlos;
- mantener el orden explícito de los segmentos de una ruta;
- evitar cambios arquitectónicos no solicitados;
- mantener el código tan simple como permita el requisito.

No presentar una capacidad propuesta como si ya estuviera implementada.

Cuando sea útil, distinguir explícitamente:

```text
Actual
Propuesto
Futuro
Fuera de alcance
```

## Validaciones esperadas

### Comunidad

Verificar como mínimo:

- nombre obligatorio;
- estado activo/inactivo;
- coordenadas opcionales.

### Segmento

Verificar como mínimo:

```text
origen != destino
distancia_km > 0
medios_transporte.length >= 1
```

### Ruta

Verificar como mínimo:

```text
origen != destino
segmentos.length >= 1
```

y continuidad completa:

```text
origen(primer segmento) == origen(ruta)
destino(segmento N) == origen(segmento N+1)
destino(último segmento) == destino(ruta)
```

## Mapas y datos geográficos

El mapa tiene una responsabilidad de visualización.

No debe utilizarse como excusa para introducir routing automático.

Flujo esperado:

```text
PostGIS
   ↓
Backend
   ↓
GeoJSON
   ↓
Leaflet
```

La aplicación debe poder seguir funcionando parcialmente aunque una comunidad o segmento todavía no tenga geometría registrada.

## Pruebas esperadas

Las pruebas deben cubrir al menos las reglas modificadas por cada tarea.

Ejemplos:

### Comunidades

- creación válida;
- nombre obligatorio;
- edición;
- desactivación.

### Segmentos

- creación válida;
- rechazo de origen igual a destino;
- rechazo de distancia menor o igual a cero;
- rechazo sin medios de transporte;
- edición sin romper rutas relacionadas;
- desactivación.

### Rutas

- creación con segmentos continuos;
- rechazo de segmentos discontinuos;
- validación de origen;
- validación de destino;
- orden de segmentos;
- cálculo de distancia total;
- reutilización de segmentos;
- ruta principal.

### API

Cuando corresponda:

- códigos HTTP correctos;
- validaciones;
- contratos de entrada/salida;
- manejo de recursos inexistentes.

No afirmar que una prueba pasó si no fue ejecutada.

## Actualización de documentación

Actualizar documentación únicamente cuando cambie la verdad del proyecto.

### PROJECT_CONTEXT.md

Modificar solo cuando cambien:

- propósito;
- alcance general;
- usuarios;
- problema;
- principios fundamentales;
- criterios de éxito.

### REQUIREMENTS.md

Actualizar cuando:

- aparezca un nuevo requisito;
- cambie una regla de negocio;
- un requisito sea eliminado o reemplazado;
- cambien flujos funcionales importantes.

### ARCHITECTURE.md

Actualizar cuando cambien:

- tecnologías;
- límites entre componentes;
- persistencia;
- contratos principales;
- estructura técnica;
- estrategia cartográfica;
- autenticación;
- despliegue relevante.

### DECISIONS.md

Agregar una entrada cuando exista una decisión significativa de dominio, arquitectura, persistencia, alcance, tecnología, seguridad o UX con impacto estructural.

No borrar silenciosamente decisiones anteriores.

Si una decisión cambia:

```text
Anterior: Reemplazada
Nueva: Aceptada
```

y explicar el motivo.

## Reconsideración de decisiones

Si una decisión aceptada parece incorrecta o perjudicial, el agente no debe ignorarla.

Debe indicar:

1. cuál es la decisión actual;
2. por qué podría ser necesario cambiarla;
3. cuál es la alternativa;
4. qué impacto tendría;
5. qué documentación debería actualizarse.

## Incertidumbre

Clasificar mentalmente la información nueva como:

```text
CONFIRMADO
PROPUESTO
DESCONOCIDO
CONFLICTIVO
FUERA_DE_ALCANCE
```

No convertir información incierta en verdad canónica.

Los valores exactos de:

```text
tipo_camino
medios_transporte
dificultad
condicion
caracteristicas
```

todavía pueden requerir validación con conocimiento real del TCU.

No inventar una lista definitiva.

## Funcionalidad futura

No implementar automáticamente funcionalidades marcadas como futuras.

Actualmente incluyen, entre otras:

- funcionamiento offline;
- fotografías;
- historial de condiciones;
- auditoría completa por usuario;
- aplicación móvil nativa;
- navegación GPS;
- cálculo automático de rutas.

Pueden diseñarse puntos de extensión razonables, pero sin aumentar innecesariamente el alcance del MVP.

## Formato recomendado para tareas de implementación

```md
# Implementation Brief

## Objetivo

## Contexto

## Requisitos relacionados

## Decisiones relacionadas

## Comportamiento actual

## Comportamiento deseado

## Restricciones

## Archivos relevantes

## Criterios de aceptación

## Pruebas

## Impacto en documentación

## Preguntas abiertas
```

## Reporte de finalización

Al terminar una implementación, informar:

```text
Implementado:
- ...

Archivos modificados:
- ...

Pruebas ejecutadas:
- ...

Documentación actualizada:
- ...

Decisiones nuevas:
- ...

Limitaciones conocidas:
- ...

Siguiente paso recomendado:
- ...
```

El reporte debe describir únicamente lo que realmente fue implementado y probado.

## Decisiones recientes que los agentes deben respetar

### Segmentos bidireccionales

Un segmento representa una conexión:

```text
A ↔ B
```

No crear dos registros separados para ambos sentidos.

La dirección pertenece a `RutaSegmento`.

### Unicidad por par de comunidades

En el MVP solo puede existir un segmento activo por par de comunidades.

No asumir soporte para múltiples caminos paralelos entre las mismas comunidades.

### Desactivación protegida

No desactivar un segmento si alguna ruta activa lo utiliza.

### Valores controlados

Las listas actuales son placeholders modificables.

No utilizar ENUM rígidos ni dispersar valores hardcodeados por toda la aplicación.

### Geometrías

Flujo aceptado:

```text
QGIS → GeoJSON → Sikua Rutas → PostGIS
```

Cada geometría debe corresponder a un segmento, no a una ruta completa con comunidades intermedias.

### Offline

La demo requiere conexión.

Offline es una prioridad futura alta, pero no debe implementarse antes de cerrar el MVP base.

### Autenticación y despliegue

Ambos siguen pendientes.

No seleccionar tecnologías definitivas sin una decisión explícita.

### Vigencia de autenticación — D-029

Implementar consulta y escritura sin usuarios, autenticación ni permisos por ahora. Su existencia y mecanismo se decidirán al final; no bloquear controladores administrativos por RF-019, cuyo estado fue actualizado. Se mantiene la separación funcional entre consulta y administración.

