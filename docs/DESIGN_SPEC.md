# Sikua Rutas — Especificaciones de diseño frontend

**Versión:** 1.0  
**Estado:** Referencia visual para desarrollo  
**Plataformas:** Web responsive, con prioridad móvil  
**Idioma principal:** Español  
**Experiencias:** Consulta de rutas y administración

---

## 1. Objetivo del producto

Sikua Rutas permite consultar recorridos entre comunidades rurales indígenas y administrar la información territorial que los compone.

La experiencia debe transmitir:

- Claridad y confianza.
- Cercanía con las comunidades.
- Información útil antes que complejidad técnica.
- Buen funcionamiento desde dispositivos móviles.
- Separación clara entre consulta y administración.

### Principio principal

La aplicación no debe depender exclusivamente del mapa. La distancia, duración, condición del camino, dificultad, medios recomendados y observaciones deben poder consultarse como información estructurada.

---

## 2. Arquitectura de la experiencia

La aplicación se divide en dos contextos.

### 2.1. Consulta

Experiencia principal para cualquier persona que desea conocer una ruta.

Incluye:

1. Inicio y búsqueda.
2. Detalle de ruta.
3. Detalle de segmento.
4. Mapa.
5. Directorio de comunidades.
6. Detalle de comunidad.

### 2.2. Administración

Experiencia secundaria para personas autorizadas.

Incluye:

1. Panel general.
2. Gestión de comunidades.
3. Gestión de segmentos.
4. Gestión de rutas.
5. Formulario de comunidad.
6. Formulario de segmento.
7. Creación de ruta en tres pasos.

La administración no debe aparecer como una opción primaria en la navegación móvil de consulta.

---

## 3. Sistema visual

### 3.1. Paleta de color

| Token | Valor | Uso |
|---|---:|---|
| `navy` | `#082F59` | Marca, sidebar, títulos principales y fondos de alto contraste |
| `navy-2` | `#0A3E72` | Gradientes y variaciones del azul principal |
| `blue` | `#0B68C4` | Acciones primarias, enlaces, selección y navegación activa |
| `blue-bright` | `#1687D8` | Acentos, ilustraciones y elementos secundarios |
| `sky` | `#DFF3FF` | Fondos seleccionados, iconos y superficies informativas |
| `sky-soft` | `#EFF8FD` | Fondos suaves y secciones secundarias |
| `page` | `#F5F9FC` | Fondo general de la aplicación |
| `white` | `#FFFFFF` | Tarjetas, formularios y superficies elevadas |
| `ink` | `#102D47` | Texto principal |
| `muted` | `#70879A` | Texto secundario, etiquetas y metadatos |
| `line` | `#DCE8F0` | Divisores y bordes |
| `orange` | `#D77B28` | Acento de identidad Sikua, destinos y llamadas territoriales |
| `orange-soft` | `#FFF1E3` | Estados de precaución y fondos cálidos |
| `green` | `#16856B` | Estados positivos y transitables |
| `green-soft` | `#E6F6F1` | Fondo de estados positivos |
| `red` | `#B95F27` | Advertencias y estados que requieren atención |

### Reglas de uso

- El azul debe ser el color predominante.
- El naranja debe usarse como acento, no como color principal de grandes superficies.
- El verde representa estados positivos o transitables.
- El naranja suave y el rojo se reservan para precaución.
- No comunicar un estado únicamente mediante color. Incluir siempre texto o icono.

---

## 4. Tipografía

### Familias

```css
--font-heading: 'Manrope', sans-serif;
--font-body: 'DM Sans', sans-serif;
```

Ambas fuentes están disponibles públicamente mediante Google Fonts.

### Escala recomendada

| Estilo | Escritorio | Móvil | Peso | Fuente |
|---|---:|---:|---:|---|
| Display | 40–49 px | 32 px | 700 | Manrope |
| Título de página | 40 px | 28 px | 700 | Manrope |
| Título de sección | 18 px | 17 px | 700 | Manrope |
| Título de tarjeta | 12–16 px | 12–15 px | 700 | Manrope |
| Cuerpo principal | 14 px | 12 px | 400 | DM Sans |
| Cuerpo secundario | 10–12 px | 10 px | 400 | DM Sans |
| Etiqueta | 8–10 px | 8 px | 700 | Manrope |
| Metadato | 8–10 px | 8 px | 400–600 | DM Sans |

### Reglas tipográficas

- Los títulos usan `Manrope`.
- Los textos funcionales y formularios usan `DM Sans`.
- Los títulos pueden usar un tracking aproximado de `-0.035em`.
- Las etiquetas en mayúsculas usan tracking entre `0.14em` y `0.18em`.
- Mantener una altura de línea mínima de `1.5` en textos descriptivos.

---

## 5. Espaciado y geometría

### Escala base

Usar una cuadrícula de 4 px.

```text
4, 8, 12, 16, 20, 24, 32, 40, 48, 64
```

### Radios

| Elemento | Radio |
|---|---:|
| Botón pequeño | 8 px |
| Campo de formulario | 9 px |
| Botón principal | 9 px |
| Tarjeta | 13–15 px |
| Panel destacado | 16–24 px |
| Etiqueta de estado | 20 px |
| Avatar o icono | 9–14 px |

### Sombras

Usar sombras sutiles y teñidas de azul.

```css
/* Tarjeta */
box-shadow: 0 7px 22px rgba(8, 47, 89, 0.04);

/* Tarjeta elevada */
box-shadow: 0 14px 30px rgba(8, 47, 89, 0.09);

/* Panel principal */
box-shadow: 0 22px 50px rgba(8, 47, 89, 0.14);

/* Overlay */
box-shadow: 0 15px 40px rgba(8, 47, 89, 0.20);
```

---

## 6. Estructura responsive

### Breakpoints

| Nombre | Ancho | Comportamiento |
|---|---:|---|
| Móvil pequeño | `< 540 px` | Contenido en una columna y navegación inferior |
| Móvil / tablet | `< 820 px` | Sidebar oculto y menú lateral temporal |
| Escritorio compacto | `< 1100 px` | Sidebar reducido y grids simplificados |
| Escritorio | `≥ 1100 px` | Sidebar permanente y contenido multicolumna |

### Contenedor principal

```css
max-width: 1180px;
width: calc(100% - 64px);
margin-inline: auto;
```

En móvil:

```css
width: calc(100% - 30px);
```

### Estructura de escritorio

```text
┌──────────────┬──────────────────────────────────────────┐
│ Sidebar      │ Header                                   │
│ 236 px       ├──────────────────────────────────────────┤
│              │ Contenido máximo: 1180 px                │
│              │                                          │
└──────────────┴──────────────────────────────────────────┘
```

### Estructura móvil

```text
┌───────────────────────────────┐
│ Header fijo                   │
├───────────────────────────────┤
│                               │
│ Contenido                     │
│                               │
├───────────────────────────────┤
│ Navegación inferior fija      │
└───────────────────────────────┘
```

Reservar al menos 92 px de espacio inferior en el contenido móvil para evitar que la navegación cubra elementos.

---

## 7. Navegación

### 7.1. Sidebar de escritorio

**Ancho:** 236 px  
**Fondo:** `navy`  
**Posición:** fija  
**Altura:** `100vh`

#### Consulta

- Inicio.
- Mapa.
- Comunidades.
- Acceso secundario a administración.

#### Administración

- Panel general.
- Comunidades.
- Segmentos.
- Rutas.
- Volver a consulta.

#### Opción activa

- Fondo `blue`.
- Texto blanco.
- Icono blanco.
- Radio de 10 px.
- Altura mínima de 46 px.

### 7.2. Navegación móvil

La navegación inferior contiene:

- Inicio.
- Mapa.
- Comunidades.

**Altura:** 68 px  
**Posición:** fija  
**Fondo:** blanco con transparencia y `backdrop-filter`

La administración se accede desde el menú lateral o el perfil, no desde esta barra.

### 7.3. Header

**Escritorio**

- Altura: 72 px.
- Perfil o cambio de contexto a la derecha.
- Puede mostrar la etiqueta “Espacio de administración”.

**Móvil**

- Altura: 64 px.
- Menú a la izquierda.
- Marca al centro o alineada a la izquierda.
- Perfil a la derecha.

---

## 8. Iconografía

Características:

- Iconos lineales.
- Trazo aproximado de `1.8`.
- Extremos redondeados.
- Tamaño estándar: 20–24 px.
- Tamaño compacto: 14–18 px.

Iconos necesarios:

- Inicio.
- Mapa.
- Comunidad.
- Ruta.
- Buscar.
- Ubicación.
- Reloj.
- Caminar.
- Transporte.
- Configuración.
- Editar.
- Agregar.
- Atrás.
- Continuar.
- Más opciones.
- Confirmación.

Puede utilizarse una biblioteca como Lucide, siempre que se mantenga una única familia de iconos.

---

## 9. Componentes base

## 9.1. Botón primario

Uso:

- Buscar ruta.
- Guardar.
- Continuar.
- Publicar.
- Crear un registro.

```text
Altura mínima: 44 px
Padding horizontal: 19 px
Radio: 9 px
Fondo: blue
Texto: white
Peso: 700
```

Estados:

- `default`
- `hover`: azul ligeramente más oscuro.
- `focus`: anillo de 3 px en `sky`.
- `disabled`: opacidad de 45 % y sin sombra.
- `loading`: spinner y acción bloqueada.

## 9.2. Botón secundario

```text
Borde: blue claro
Fondo: sky
Texto: blue
```

Usar para acciones como “Ver en el mapa”.

## 9.3. Botón terciario

- Sin fondo.
- Texto `blue`.
- Puede incluir flecha.
- Usar para “Ver todas”, “Ubicar en el mapa” o navegación contextual.

## 9.4. Campos

```text
Altura mínima: 43 px
Borde: line
Radio: 9 px
Padding horizontal: 12 px
Fondo: white
```

Estados:

- `focus`: borde `blue` y halo `sky`.
- `error`: borde de advertencia y mensaje descriptivo.
- `disabled`: fondo `page`, texto `muted`.
- `readonly`: mismo estilo visual con cursor no editable.

Cada campo debe incluir:

- Etiqueta visible.
- Texto de ayuda cuando sea necesario.
- Mensaje de error fuera del campo.

No utilizar el placeholder como sustituto de la etiqueta.

## 9.5. Tarjetas

```text
Fondo: white
Borde: 1 px line
Radio: 13–15 px
Sombra: sutil
```

Estados interactivos:

- Elevar 2–3 px en hover.
- Cambiar borde a azul claro.
- Mantener un foco visible mediante teclado.

## 9.6. Etiquetas de estado

### Transitable

```text
Texto: green
Fondo: green-soft
```

### Precaución

```text
Texto: red
Fondo: orange-soft
```

### Publicada o activa

Usar la variante positiva.

Formato:

```text
Padding: 5 px 9 px
Radio: 20 px
Peso: 700
```

## 9.7. Toast

Uso:

- Confirmar guardado.
- Confirmar publicación.
- Informar errores no bloqueantes.

```text
Posición: inferior derecha
Fondo positivo: green
Texto: white
Radio: 10 px
```

En móvil debe ocupar como máximo el ancho disponible menos 30 px.

---

## 10. Pantallas de consulta

## 10.1. Inicio

### Objetivo

Permitir buscar una ruta de forma inmediata.

### Estructura

1. Hero principal.
2. Título “¿A dónde quieres ir?”.
3. Selector de origen.
4. Selector de destino.
5. Acción “Buscar ruta”.
6. Rutas recientes.
7. Comunidades cercanas.
8. Recomendación de viaje.

### Búsqueda

El hero contiene una sola superficie blanca de búsqueda. Los campos «Desde» y «Hasta» se presentan horizontalmente en escritorio, cada uno con un marcador circular; el azul identifica el origen y el naranja el destino. Ambos selectores forman una unidad visual, sin divisor entre ellos ni caja/borde individual alrededor del campo cerrado. La acción «Buscar ruta» ocupa el extremo derecho.

En móvil:

- Los campos se apilan.
- El botón ocupa todo el ancho.
- El bloque se mantiene dentro del hero.

Los selectores usan la lista de comunidades activas. El desplegable puede personalizarse con `appearance: base-select` y aparecer anclado al campo cuando el navegador lo soporte; debe mantenerse el `<select>` nativo como fallback progresivo. El campo cerrado conserva un estilo integrado en la superficie de búsqueda, sin borde visible permanente. La búsqueda todavía debe contemplar estados de carga, error, ausencia de resultados y resultados.

### Datos mínimos de una ruta

- Origen.
- Destino.
- Distancia.
- Tiempo estimado; mostrar “Pendiente de estimar” hasta que exista ese dato.
- Número de segmentos.
- Número de comunidades visitadas en la secuencia.
- Condición actual de cada segmento en el recorrido, sin derivar una condición general.

## 10.2. Detalle de ruta

### Encabezado

- Nombre de la ruta.
- Fecha de actualización.
- Botón “Ver en el mapa”.

### Resumen

Panel azul con:

- Distancia total.
- Tiempo estimado; mientras ese dato no exista, mostrar “Pendiente de estimar”.
- Número de segmentos.
- Número de comunidades visitadas en la secuencia.

### Recorrido

Representar las comunidades mediante una línea vertical.

Cada segmento debe mostrar:

- Punto inicial y final.
- Distancia.
- Tipo de camino.
- Medios recomendados.
- Condición actual del segmento, sin derivar ni presentar una condición general de ruta.
- Acceso al detalle.

El resultado de la primera versión permanece debajo del formulario en Inicio (D-033); el diseño del resumen y recorrido se conserva dentro de esa presentación inline. El detalle ampliado de un segmento deberá abrirse desde el tramo correspondiente.

### Orden de prioridad

```text
Distancia → duración → segmentos → condiciones → mapa
```

## 10.3. Detalle de segmento

Debe incluir:

- Origen y destino.
- Estado actual.
- Fecha de actualización.
- Distancia.
- Tiempo estimado.
- Tipo de vía.
- Dificultad.
- Medios recomendados.
- Observaciones.
- Advertencias.
- Enlace para ubicarlo en el mapa.

Las advertencias deben incluir icono, texto y fondo diferenciado.

## 10.4. Mapa

El mapa ocupa toda el área disponible.

Elementos:

- Línea del recorrido.
- Comunidades de origen, intermedias y destino.
- Acción para regresar.
- Controles de zoom y ubicación.
- Tarjeta flotante con resumen.

La tarjeta debe mostrar:

- Estado.
- Origen y destino.
- Distancia.
- Duración.
- Número de segmentos.

El mapa representa geometría almacenada. No debe comunicar navegación en tiempo real si esa función no está disponible.

## 10.5. Comunidades

### Directorio

- Título y descripción.
- Buscador.
- Cantidad de resultados.
- Grid de tarjetas.

Cada tarjeta muestra:

- Nombre.
- Territorio.
- Número de rutas.
- Identificador visual.

Grid:

- Tres columnas en escritorio amplio.
- Dos columnas en escritorio compacto.
- Una columna en móvil.

## 10.6. Detalle de comunidad

Incluye:

- Encabezado visual.
- Nombre.
- Territorio.
- Descripción breve.
- Rutas conectadas.
- Cantidad de segmentos.
- Tipo de acceso principal.

---

## 11. Pantallas de administración

## 11.1. Panel general

### Indicadores

- Total de comunidades.
- Total de segmentos.
- Rutas publicadas.
- Registros que necesitan revisión.

### Acciones rápidas

- Agregar comunidad.
- Crear segmento.
- Construir ruta.

### Actividad reciente

Cada entrada incluye:

- Acción realizada.
- Usuario.
- Fecha relativa.
- Tipo de entidad.

## 11.2. Listados administrativos

Estructura:

1. Título.
2. Descripción.
3. Acción primaria de creación.
4. Buscador.
5. Cantidad de registros.
6. Tabla.

Columnas recomendadas:

### Comunidades

- Comunidad.
- Territorio.
- Número de rutas.
- Estado.
- Acciones.

### Segmentos

- Origen y destino.
- Distancia y tipo.
- Medios permitidos.
- Estado.
- Acciones.

### Rutas

- Origen y destino.
- Distancia y segmentos.
- Duración.
- Estado.
- Acciones.

En móvil, permitir desplazamiento horizontal de la tabla o reemplazarla por tarjetas.

## 11.3. Formulario de comunidad

Campos:

- Nombre.
- Territorio.
- Descripción.
- Ubicación aproximada.

Acciones:

- Cancelar.
- Guardar comunidad.

## 11.4. Formulario de segmento

Campos:

- Comunidad de origen.
- Comunidad de destino.
- Distancia.
- Tipo de camino.
- Dificultad.
- Condición.
- Medios permitidos.
- Observaciones.

Reglas:

- Origen y destino no pueden ser iguales.
- Distancia debe ser positiva.
- Debe seleccionarse al menos un medio permitido.

## 11.5. Crear ruta

El flujo utiliza tres pasos.

### Paso 1: definir puntos

- Comunidad de origen.
- Comunidad de destino.

### Paso 2: construir recorrido

- Listar segmentos en orden.
- Mostrar distancia, tipo y estado.
- Permitir agregar y reordenar.
- Sugerir únicamente segmentos compatibles con el último punto.

### Paso 3: revisar y publicar

- Origen y destino.
- Distancia total.
- Tiempo estimado.
- Número de segmentos.
- Estado.

Acciones:

- Atrás.
- Publicar ruta.

El progreso debe conservarse al regresar a un paso anterior.

---

## 12. Estados de interfaz

Todas las pantallas con datos deben contemplar:

### Cargando

- Skeletons con la geometría aproximada del contenido.
- No usar únicamente un spinner central en páginas completas.

### Vacío

Ejemplo:

```text
No encontramos rutas entre estas comunidades.
Prueba seleccionando otro origen o destino.
```

Debe incluir una acción de recuperación.

### Error

- Título comprensible.
- Explicación breve.
- Acción “Intentar nuevamente”.
- No mostrar mensajes técnicos del servidor.

### Sin conexión

Indicar:

- Qué información sigue disponible.
- Cuándo fue actualizada.
- Qué acciones requieren conexión.

### Éxito

Confirmar acciones administrativas mediante toast o mensaje contextual.

---

## 13. Interacciones y movimiento

### Duraciones

| Interacción | Duración |
|---|---:|
| Hover | 150–200 ms |
| Cambio de estado | 200 ms |
| Drawer | 250 ms |
| Toast | 250 ms |
| Cambio de pantalla | 200–300 ms |

### Curva sugerida

```css
transition-timing-function: ease-out;
```

### Reglas

- Evitar animaciones decorativas largas.
- No animar información crítica.
- Respetar `prefers-reduced-motion`.
- El drawer entra desde la izquierda.
- Las tarjetas pueden elevarse un máximo de 3 px.

---

## 14. Accesibilidad

Requisitos mínimos:

- Contraste WCAG AA.
- Área interactiva mínima de 44 × 44 px.
- Navegación completa mediante teclado.
- Foco siempre visible.
- Etiquetas asociadas correctamente a inputs.
- Texto alternativo para imágenes.
- Iconos decorativos con `aria-hidden="true"`.
- Botones de icono con `aria-label`.
- Estados comunicados mediante texto e icono, no solo color.
- Encabezados en orden semántico.
- Modales y drawers con bloqueo de foco.
- Escape debe cerrar overlays.

### Lectores de pantalla

Anunciar:

- Cambios de pantalla importantes.
- Resultados de búsqueda.
- Errores de formulario.
- Confirmaciones de guardado.
- Cambios de paso durante la creación de una ruta.

---

## 15. Contenido y tono

### Principios

- Frases breves.
- Lenguaje cotidiano.
- Evitar terminología técnica.
- Explicar condiciones de forma accionable.
- Priorizar verbos directos.

### Ejemplos

Correcto:

```text
El camino cruza dos quebradas.
Se recomienda viajar con luz de día.
```

Evitar:

```text
El segmento presenta intersecciones hidrográficas de transitabilidad variable.
```

### Formato

- Distancias: `13.7 km`.
- Duración: `2 h 20 min`.
- Fechas relativas: `Actualizado hace 2 días`.
- Rutas: `Grano de Oro → Shikabali`.

---

## 16. Criterios de aceptación visual

Una implementación se considera alineada cuando:

- La consulta es claramente la experiencia principal.
- Buscar una ruta requiere como máximo origen, destino y una acción.
- La información crítica se entiende sin abrir el mapa.
- Los segmentos pueden identificarse individualmente.
- Los estados de camino son visibles y comprensibles.
- La administración está separada visual y funcionalmente.
- El flujo de creación de ruta conserva tres pasos claros.
- La aplicación funciona desde 320 px de ancho.
- Todas las acciones tienen estados hover, focus y disabled.
- Las pantallas incluyen estados de carga, vacío y error.
- El sistema mantiene consistentemente tipografía, color, espaciado y radios.

---

## 17. Lista de revisión de diseño

### Identidad visual

- [ ] El azul es el color predominante.
- [ ] El naranja se utiliza únicamente como acento.
- [ ] La marca mantiene una presencia clara sin competir con el contenido.
- [ ] Los colores de estado conservan el mismo significado en toda la aplicación.
- [ ] La tipografía sigue la jerarquía definida.

### Layout

- [ ] El contenido no supera el ancho máximo establecido.
- [ ] Las tarjetas mantienen radios, bordes y sombras consistentes.
- [ ] Los espacios siguen la cuadrícula base de 4 px.
- [ ] Los grupos relacionados se perciben como una unidad.
- [ ] Existe suficiente separación entre secciones diferentes.

### Responsive

- [ ] La aplicación funciona visualmente desde 320 px.
- [ ] La navegación cambia correctamente entre sidebar y barra inferior.
- [ ] Los grids se reducen de tres a dos y una columna.
- [ ] Ninguna acción queda cubierta por la navegación móvil.
- [ ] Las tablas administrativas tienen una alternativa usable en móvil.
- [ ] El mapa conserva controles y resumen accesibles en pantallas pequeñas.

### Componentes y estados

- [ ] Los botones primarios, secundarios y terciarios se distinguen claramente.
- [ ] Todos los controles tienen estados normal, hover, focus y disabled.
- [ ] Los formularios muestran etiquetas permanentes.
- [ ] Los errores se presentan cerca del campo correspondiente.
- [ ] Las etiquetas de estado incluyen texto además de color.
- [ ] Las pantallas contemplan carga, vacío, error y éxito.

### Consulta

- [ ] La búsqueda es el elemento principal del inicio.
- [ ] Origen y destino se distinguen visualmente.
- [ ] Las rutas muestran distancia, duración, segmentos y condición.
- [ ] El detalle de ruta se entiende sin consultar el mapa.
- [ ] Los segmentos pueden abrirse individualmente.
- [ ] Las comunidades tienen presencia visual propia.

### Administración

- [ ] El cambio entre consulta y administración es evidente.
- [ ] Las acciones de creación son fáciles de localizar.
- [ ] Los listados mantienen una jerarquía clara.
- [ ] Los formularios agrupan campos relacionados.
- [ ] El flujo de creación de ruta muestra progreso y paso actual.
- [ ] La publicación requiere una pantalla de revisión.

### Accesibilidad visual

- [ ] Los textos cumplen contraste WCAG AA.
- [ ] El foco de teclado es visible.
- [ ] Las áreas interactivas tienen al menos 44 × 44 px.
- [ ] La información no depende exclusivamente del color.
- [ ] Las animaciones respetan reducción de movimiento.
