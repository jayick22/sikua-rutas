# PROJECT_CONTEXT.md

## Proyecto

**Nombre de trabajo:** Sikua Rutas  
**Contexto institucional:** TC-645 — *Sikua Dtisö: Compartiendo aprendizajes*  
**Ámbito:** Territorio indígena cabécar de Chirripó, Costa Rica.

## Propósito

Desarrollar una aplicación web responsive, con enfoque **mobile-first**, para registrar, administrar y consultar rutas conocidas entre comunidades del territorio indígena cabécar de Chirripó.

La aplicación busca centralizar conocimiento territorial útil para la planificación y realización de giras, especialmente información sobre:

- comunidades;
- segmentos de camino entre comunidades;
- distancias;
- tipos de camino;
- medios de transporte aplicables;
- dificultad y condición del recorrido;
- características especiales del camino;
- observaciones operativas;
- representación geográfica de los segmentos;
- rutas conocidas compuestas por segmentos previamente registrados.

## Contexto del problema

El TC-645 desarrolla actividades en comunidades y liceos rurales del territorio indígena cabécar de Chirripó.

Las condiciones de acceso constituyen una dificultad importante para la planificación de giras. Algunas comunidades permiten acceso vehicular y otras requieren recorridos adicionales mediante motocicleta, caballo o caminata.

La información de acceso existe principalmente a partir del conocimiento de las personas que trabajan y se desplazan en la zona. El proyecto busca estructurar y preservar ese conocimiento en una herramienta especializada.

## Problema

Actualmente no existe dentro del proyecto una herramienta especializada que centralice de manera estructurada información sobre:

- cómo llegar a las distintas comunidades;
- qué comunidades forman parte de un recorrido;
- qué segmentos componen una ruta;
- qué distancia existe en cada segmento;
- qué medios de transporte pueden utilizarse;
- qué tipo de camino existe;
- qué condiciones o características deben conocerse antes de realizar una gira.

Los sistemas convencionales de navegación no constituyen el objetivo de esta aplicación.

La necesidad principal no es descubrir nuevos caminos ni calcular automáticamente la mejor ruta, sino **registrar, mantener y consultar rutas previamente conocidas y validadas mediante conocimiento local**.

## Objetivo principal

Construir una aplicación que permita consultar cómo llegar desde una comunidad de origen hasta una comunidad de destino mediante una ruta previamente definida.

La aplicación deberá presentar:

- comunidades atravesadas;
- segmentos del recorrido en orden;
- distancia de cada segmento;
- distancia total;
- tipo de camino;
- medios de transporte aplicables;
- dificultad;
- condición actual;
- características y observaciones relevantes;
- representación visual del recorrido sobre un mapa.

## Usuarios iniciales

- Estudiantes participantes del TC-645.
- Personas responsables o coordinadoras del proyecto.
- Personas que deban planificar o realizar giras hacia las comunidades.

La definición de perfiles adicionales podrá incorporarse posteriormente.

## Modelo de dominio principal

El dominio se organiza alrededor de tres entidades principales:

### Comunidad

Representa una comunidad del territorio que puede funcionar como origen, destino o punto intermedio de un recorrido.

### Segmento

Representa un camino conocido entre dos comunidades.

El segmento concentra la mayor parte de la información operativa del recorrido.

Puede incluir:

- comunidad de origen;
- comunidad de destino;
- distancia;
- tipo de camino;
- medios de transporte;
- dificultad;
- condición actual;
- características;
- observaciones;
- fecha de última verificación;
- geometría geográfica.

### Ruta

Representa un recorrido conocido entre una comunidad de origen y una comunidad de destino.

Una ruta está formada por una **secuencia ordenada de segmentos previamente registrados**.

Un mismo segmento puede reutilizarse en diferentes rutas.

## Principio de definición de rutas

Las rutas son definidas manualmente con base en conocimiento existente del territorio.

La aplicación **no tendrá como responsabilidad calcular automáticamente la ruta óptima**.

Cuando una persona consulta cómo llegar de una comunidad a otra, el sistema recupera una ruta previamente registrada y muestra sus segmentos en el orden definido.

Si existen varias rutas conocidas entre el mismo origen y destino, una puede marcarse como principal y las demás como alternativas.

## Principios del producto

### Conocimiento local primero

La aplicación documenta conocimiento real y conocido del territorio. No debe inferir rutas automáticamente cuando no existe información validada.

### Especialización sobre generalidad

La aplicación está diseñada específicamente para las necesidades del TC-645 y del territorio en el que desarrolla sus actividades.

### Mobile-first

La experiencia principal debe diseñarse primero para teléfonos móviles.

### Segmentos reutilizables

La información de un camino debe registrarse una sola vez y poder reutilizarse en diferentes rutas.

### Consulta simple

Consultar cómo llegar a una comunidad debe requerir pocos pasos.

### Información operativa

La aplicación debe priorizar información útil para realizar una gira por encima de funcionalidades de navegación generalista.

## Alcance inicial

La primera versión deberá permitir:

- registrar comunidades;
- editar comunidades;
- activar o desactivar comunidades;
- registrar segmentos entre comunidades;
- editar segmentos;
- indicar la distancia de un segmento;
- indicar el tipo de camino;
- indicar uno o más medios de transporte;
- registrar dificultad;
- registrar condición actual;
- registrar características relevantes;
- registrar observaciones;
- registrar fecha de última verificación;
- almacenar opcionalmente la geometría de un segmento;
- crear rutas manualmente;
- asignar segmentos existentes a una ruta;
- ordenar los segmentos de una ruta;
- validar la continuidad de los segmentos;
- consultar rutas por origen y destino;
- mostrar comunidades intermedias;
- calcular la distancia total a partir de los segmentos;
- visualizar una ruta sobre un mapa;
- consultar el detalle de un segmento;
- consultar información de una comunidad;
- administrar comunidades, segmentos y rutas.

## Fuera de alcance inicial

No se pretende implementar inicialmente:

- navegación GPS en tiempo real;
- instrucciones giro por giro;
- cálculo automático de la ruta óptima;
- algoritmos de shortest path;
- tráfico en tiempo real;
- predicción automática de tiempos de viaje;
- descubrimiento automático de caminos;
- capacidades equivalentes a Google Maps;
- aplicación móvil nativa independiente para Android o iOS;
- microservicios;
- infraestructura distribuida compleja.

## Posibles extensiones futuras

No forman parte del MVP, pero la arquitectura no debería impedir su incorporación futura:

- consulta offline;
- instalación como PWA;
- fotografías de segmentos o puntos relevantes;
- historial de condiciones;
- registro de quién verificó una ruta o segmento;
- nuevos roles de usuario;
- mayor detalle de puntos de referencia;
- importación de geometrías desde herramientas GIS;
- sincronización de información para uso sin conexión.

## Criterios generales de éxito

El MVP será funcional cuando sea posible:

1. registrar comunidades;
2. registrar caminos conocidos entre comunidades;
3. describir características relevantes de esos caminos;
4. construir manualmente una ruta utilizando segmentos existentes;
5. consultar una ruta entre dos comunidades;
6. mostrar correctamente los segmentos en el orden definido;
7. calcular la distancia total de la ruta;
8. visualizar las condiciones relevantes de cada tramo;
9. representar el recorrido sobre un mapa cuando exista geometría;
10. utilizar las funciones principales cómodamente desde un teléfono.

## Decisiones operativas confirmadas

### Segmentos bidireccionales

Los segmentos se consideran bidireccionales para el MVP.

Un único segmento representa la conexión entre dos comunidades:

```text
Comunidad A ↔ Comunidad B
```

No se registrarán dos segmentos separados únicamente por invertir el sentido.

La dirección de recorrido se determina al utilizar el segmento dentro de una ruta.

### Un solo segmento por par de comunidades

En el producto inicial solo podrá existir un segmento activo entre el mismo par de comunidades, independientemente del orden de sus extremos.

Ejemplo:

```text
A ↔ B
```

impide registrar adicionalmente:

```text
B ↔ A
```

como otro segmento.

La posibilidad de tener múltiples caminos distintos entre las mismas comunidades queda fuera del MVP y podrá revisarse más adelante.

### Valores controlados modificables

Los valores de:

- tipo de camino;
- medios de transporte;
- dificultad;
- condición;
- características;

serán inicialmente valores placeholder configurables.

No deben considerarse listas definitivas ni implementarse de forma rígida que impida modificarlas posteriormente.

### Desactivación de segmentos

Un segmento no podrá desactivarse mientras forme parte de una ruta activa.

Antes de desactivar un segmento, deberán modificarse o desactivarse las rutas activas que lo utilizan.

### Geometrías

QGIS será la herramienta inicial para preparar y editar las geometrías de los recorridos.

GeoJSON será el formato de intercambio inicial con Sikua Rutas.

Cada segmento podrá almacenar opcionalmente una geometría `LineString` en PostGIS.

La geometría debe corresponder al tramo entre las dos comunidades que define el segmento y no a una ruta completa.

### Offline

El funcionamiento offline tiene prioridad futura **muy alta**, debido a que gran parte de los trayectos puede no contar con conexión.

Sin embargo, la demo y primera versión web requerirán conexión.

La arquitectura deberá evitar decisiones que dificulten una futura estrategia offline.

### Autenticación e infraestructura

El mecanismo concreto de autenticación y permisos queda pendiente hasta una etapa avanzada de implementación, ya que todavía no existen especificaciones suficientes.

La infraestructura de despliegue también permanece pendiente.
