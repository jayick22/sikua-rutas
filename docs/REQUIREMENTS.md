# REQUIREMENTS.md

## Alcance

Este documento define los requisitos funcionales y no funcionales iniciales de Sikua Rutas.

Las funcionalidades aquí descritas corresponden al MVP salvo que se indique lo contrario.

# Requisitos funcionales

## RF-001 — Registrar comunidad

El sistema deberá permitir a una persona administradora registrar una comunidad.

### Datos

- nombre;
- nombre alternativo opcional;
- descripción opcional;
- ubicación opcional;
- observaciones opcionales.

### Validaciones

- el nombre es obligatorio;
- una comunidad deberá quedar activa por defecto;
- la ubicación no es obligatoria para crear el registro.

---

## RF-002 — Editar comunidad

El sistema deberá permitir modificar la información de una comunidad existente.

Las relaciones existentes con segmentos y rutas no deberán depender del texto del nombre.

---

## RF-003 — Desactivar comunidad

El sistema deberá permitir desactivar una comunidad sin eliminarla físicamente.

Las comunidades inactivas no deberán ofrecerse normalmente para crear nuevos segmentos o rutas.

---

## RF-004 — Registrar segmento

El sistema deberá permitir registrar un segmento entre dos comunidades.

### Datos obligatorios

- comunidad A;
- comunidad B;
- distancia en kilómetros;
- tipo de camino;
- al menos un medio de transporte.

### Datos opcionales

- dificultad;
- condición actual;
- características;
- observaciones;
- fecha de última verificación;
- geometría.

### Validaciones

- las dos comunidades deben ser diferentes;
- la distancia debe ser mayor que cero;
- debe existir al menos un medio de transporte;
- origen y destino deben corresponder a comunidades existentes y activas al momento de crear el segmento.

---

## RF-005 — Editar segmento

El sistema deberá permitir actualizar la información de un segmento.

Una modificación deberá reflejarse automáticamente en todas las rutas que reutilizan dicho segmento.

---

## RF-006 — Desactivar segmento

El sistema deberá permitir desactivar un segmento sin eliminarlo físicamente.

La operación se rechazará cuando una o más rutas activas utilicen el segmento, conforme a RF-023.

---

## RF-007 — Registrar ruta

El sistema deberá permitir crear manualmente una ruta direccional desde una comunidad de origen hacia una comunidad de destino. La inversión de esos extremos representa otra búsqueda y no se infiere automáticamente (D-030).

### Datos

- comunidad de origen;
- comunidad de destino;
- nombre personalizado opcional;
- descripción opcional;
- observaciones opcionales;
- indicador de ruta principal;
- uno o más segmentos ordenados.

### Validaciones

- las dos comunidades deben ser diferentes;
- la ruta debe contener al menos un segmento;
- los segmentos deben formar una cadena continua;
- el origen del primer segmento debe coincidir con el origen de la ruta;
- el destino del último segmento debe coincidir con el destino de la ruta;
- el orden de los segmentos no puede repetirse.

---

## RF-008 — Ayudar a construir una ruta manualmente

Al crear una ruta, la interfaz deberá facilitar la selección de segmentos que continúen desde el último punto agregado.

Ejemplo:

```text
A → B
```

Después de seleccionar ese segmento, la interfaz debería priorizar segmentos cuyo origen sea `B`.

Esto es una ayuda de interfaz y no constituye cálculo automático de rutas.

---

## RF-009 — Editar ruta

El sistema deberá permitir:

- cambiar información descriptiva;
- agregar segmentos;
- eliminar segmentos;
- cambiar el orden;
- cambiar origen y destino;
- marcar o desmarcar como principal;
- activar o desactivar la ruta.

Toda edición deberá volver a validar la continuidad.

---

## RF-010 — Ruta principal

El sistema deberá permitir identificar una ruta principal para una combinación de origen y destino.

En el comportamiento normal deberá existir como máximo una ruta principal activa para la misma combinación origen-destino.

---

## RF-011 — Consultar ruta por origen y destino

El usuario deberá poder seleccionar:

- comunidad de origen;
- comunidad de destino.

El sistema deberá recuperar rutas previamente registradas para esa combinación.

No se ejecutará cálculo automático de routing.

---

## RF-012 — Mostrar detalle de ruta

La aplicación deberá mostrar como mínimo:

- origen;
- destino;
- nombre personalizado si existe;
- distancia total;
- segmentos en orden;
- comunidades intermedias;
- distancia de cada segmento;
- tipo de camino;
- medios de transporte aplicables;
- información relevante disponible de cada segmento.

---

## RF-013 — Calcular distancia total

La distancia total deberá calcularse sumando `distancia_km` de los segmentos asociados a la ruta.

No deberá registrarse manualmente como dato independiente de la ruta.

---

## RF-014 — Consultar detalle de segmento

El usuario deberá poder consultar:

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

Cuando exista geometría, el segmento podrá visualizarse en mapa.

---

## RF-015 — Consultar comunidad

El usuario deberá poder consultar información general de una comunidad.

La aplicación podrá mostrar:

- descripción;
- observaciones;
- ubicación;
- rutas relacionadas;
- segmentos relacionados.

---

## RF-016 — Visualizar ruta en mapa

Cuando exista información geográfica suficiente, la aplicación deberá mostrar sobre un mapa los segmentos que componen la ruta.

El mapa no deberá calcular la ruta.

---

## RF-017 — Visualizar comunidades en mapa

Las comunidades con ubicación registrada deberán poder representarse mediante marcadores.

---

## RF-018 — Administración separada de la consulta

Las funciones de mantenimiento deberán encontrarse separadas de la experiencia principal de consulta.

La navegación principal del usuario no deberá estar dominada por funcionalidades administrativas.

---

## RF-019 — Autenticación para administración

Estado: diferido y sujeto a decisión final (D-029). Durante la implementación actual, las operaciones de creación, edición y desactivación no exigirán autenticación ni permisos.

Al final de la implementación se decidirá si existirán usuarios, autenticación y permisos y, en ese caso, su mecanismo. No bloquea el desarrollo actual.

---

## RF-020 — Consulta sin autenticación

El sistema deberá permitir inicialmente consultar rutas sin exigir una cuenta de usuario, salvo que un requisito posterior indique lo contrario.

# Reglas de negocio

## RN-001

Una comunidad puede participar en múltiples segmentos.

## RN-002

Un segmento conecta dos comunidades distintas.

## RN-003

La distancia de un segmento debe ser mayor que cero.

## RN-004

Un segmento debe tener al menos un medio de transporte asociado.

## RN-005

Un mismo segmento puede reutilizarse en múltiples rutas.

## RN-006

Una ruta debe contener al menos un segmento.

## RN-007

Los segmentos de una ruta deben tener un orden explícito.

## RN-008

Los segmentos de una ruta deben formar una cadena continua.

## RN-009

El origen del primer segmento debe coincidir con el origen de la ruta.

## RN-010

El destino del último segmento debe coincidir con el destino de la ruta.

## RN-011

La distancia total de una ruta es un valor derivado.

## RN-012

Las rutas son definidas manualmente.

## RN-013

El sistema no seleccionará automáticamente una ruta óptima.

## RN-014

Puede existir más de una ruta entre el mismo origen y destino.

## RN-015

Solo una ruta activa deberá ser principal para una misma combinación origen-destino.

## RN-016

La geometría de un segmento es opcional inicialmente.

## RN-017

La distancia registrada de un segmento no debe sustituirse automáticamente por la distancia calculada desde su geometría.

## RN-018

Los nombres de dominio se manejarán en español.

## RN-019

Tipo de camino, medios de transporte, dificultad, condición y características se manejarán como valores controlados y no como entidades independientes.

# Requisitos no funcionales

## RNF-001 — Mobile-first

La interfaz deberá diseñarse prioritariamente para teléfonos móviles.

## RNF-002 — Responsive

La aplicación deberá adaptarse también a tablets y computadoras.

## RNF-003 — Usabilidad

Consultar una ruta deberá requerir la menor cantidad razonable de pasos.

## RNF-004 — Integridad

Las reglas de negocio deberán validarse en el backend aunque también existan validaciones en el frontend.

## RNF-005 — Mantenibilidad

La solución deberá evitar complejidad arquitectónica innecesaria.

## RNF-006 — Modularidad

El backend deberá organizarse por módulos funcionales sin requerir microservicios.

## RNF-007 — Persistencia geográfica

La solución deberá soportar puntos geográficos para comunidades y líneas para segmentos.

## RNF-008 — Evolución a PWA

La arquitectura del frontend deberá permitir incorporar capacidades PWA posteriormente.

## RNF-009 — Evolución offline

La arquitectura no deberá impedir una futura estrategia de consulta offline.

## RNF-010 — Consistencia de idioma

Entidades, propiedades, conceptos y documentación del dominio deberán utilizar nombres en español.

## RNF-011 — Eliminación lógica

Las entidades principales deberán poder desactivarse sin eliminación física durante el uso normal.

## RNF-012 — Trazabilidad mínima

Las entidades principales deberán registrar:

- fecha de creación;
- fecha de actualización.

# Pantallas mínimas del MVP

1. Inicio / búsqueda de ruta.
2. Detalle de ruta.
3. Detalle de segmento.
4. Mapa de ruta.
5. Detalle de comunidad.
6. Panel de administración.
7. Lista de comunidades.
8. Crear/editar comunidad.
9. Lista de segmentos.
10. Crear/editar segmento.
11. Lista de rutas.
12. Crear/editar ruta.

# Flujo principal de consulta

```text
Inicio
  ↓
Seleccionar origen
  ↓
Seleccionar destino
  ↓
Buscar ruta
  ↓
Detalle de ruta
  ├── Ver segmento
  ├── Ver comunidad
  └── Ver mapa
```

# Flujo principal de administración de rutas

```text
Administración
  ↓
Rutas
  ↓
Nueva ruta
  ↓
Seleccionar origen y destino
  ↓
Agregar segmentos
  ↓
Ordenar segmentos
  ↓
Validar continuidad
  ↓
Guardar
```

# Requisitos futuros no incluidos en MVP

- funcionamiento offline;
- fotografías;
- historial completo de condiciones;
- auditoría por usuario;
- sincronización;
- navegación GPS;
- instrucciones giro por giro;
- cálculo de rutas;
- tráfico;
- predicción automática de duración;
- aplicación móvil nativa.

# Requisitos actualizados

## RF-021 — Segmentos bidireccionales

El sistema deberá tratar un segmento como una conexión bidireccional entre dos comunidades.

Un segmento entre `A` y `B` podrá utilizarse en una ruta en cualquiera de los dos sentidos.

La dirección concreta de recorrido deberá registrarse en la relación entre ruta y segmento.

## RF-022 — Evitar segmentos duplicados por par de comunidades

En el MVP, el sistema deberá impedir registrar más de un segmento activo para el mismo par de comunidades, independientemente del orden.

Ejemplo:

```text
A ↔ B
```

debe impedir crear posteriormente otro segmento:

```text
B ↔ A
```

## RF-023 — Bloquear desactivación de segmento en uso

El sistema deberá impedir desactivar un segmento cuando pertenezca a una o más rutas activas.

La respuesta deberá indicar que existen dependencias activas y, cuando sea posible, identificar las rutas relacionadas.

## RF-024 — Valores controlados modificables

Los valores utilizados para:

- tipos de camino;
- medios de transporte;
- dificultad;
- condición;
- características;

deberán provenir de una configuración centralizada y modificable.

Las listas iniciales serán placeholders y no deben considerarse definitivas.

## RF-025 — Cargar geometría desde GeoJSON

El sistema deberá permitir asociar opcionalmente a un segmento una geometría preparada externamente en QGIS y exportada como GeoJSON.

Para el MVP deberá aceptarse al menos:

```text
LineString
```

El backend deberá validar que la geometría recibida sea válida antes de persistirla.

## RF-026 — Geometría alineada al segmento

La geometría asociada a un segmento deberá representar el recorrido entre las dos comunidades que dicho segmento conecta.

Una geometría de ruta completa no deberá almacenarse como geometría de un único segmento si atraviesa varias comunidades intermedias.

## RF-027 — Demo inicial con conexión

La demo inicial podrá requerir conexión a internet.

No se exige modo offline en el MVP.

## RF-028 — Preparación para offline futuro

La solución deberá evitar decisiones que impidan incorporar posteriormente consulta offline de:

- comunidades;
- segmentos;
- rutas;
- información operativa.

El alcance del mapa offline queda pendiente.

# Reglas de negocio adicionales

## RN-020

Los segmentos son bidireccionales.

## RN-021

La dirección de recorrido pertenece al uso del segmento dentro de una ruta.

## RN-022

Solo puede existir un segmento activo por par de comunidades en el MVP.

## RN-023

No se puede desactivar un segmento utilizado por una ruta activa.

## RN-024

Los valores controlados actuales son modificables y no definitivos.

## RN-025

La geometría inicial de un segmento se prepara en QGIS y se intercambia mediante GeoJSON.

## RN-026

El modo offline no es requisito de la demo inicial, pero es una prioridad futura alta.

