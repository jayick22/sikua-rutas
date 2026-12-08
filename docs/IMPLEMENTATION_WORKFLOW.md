# IMPLEMENTATION_WORKFLOW\.md

## Propósito

Este documento define la metodología estándar para implementar cambios en Sikua Rutas.

Su objetivo es asegurar que el desarrollo se realice mediante incrementos pequeños, verificables y documentados, manteniendo coherencia entre:

- código;
- pruebas;
- documentación;
- decisiones;
- estado actual del proyecto.

Este documento describe **cómo se trabaja**.

No sustituye:

- `PROJECT_CONTEXT.md`;
- `REQUIREMENTS.md`;
- `ARCHITECTURE.md`;
- `DECISIONS.md`;
- `CURRENT_STATE.md`;
- `TASKS.md`.

---

# 1. Principio general

Toda implementación debe realizarse de forma incremental.

Un incremento debe representar un cambio:

- pequeño;
- coherente;
- funcionalmente útil;
- verificable;
- con alcance claro.

Se debe evitar implementar grandes conjuntos de funcionalidades sin puntos intermedios de validación.

Cada incremento debe dejar el proyecto en un estado entendible y razonablemente estable.

---

# 2. Fuente de verdad antes de implementar

Antes de modificar código, revisar únicamente la documentación relevante para la tarea.

Como mínimo, considerar:

```text
AGENTS.md
PROJECT_CONTEXT.md
REQUIREMENTS.md
ARCHITECTURE.md
DECISIONS.md
CURRENT_STATE.md
TASKS.md
```

No todos los documentos deben leerse completamente en cada tarea si no son relevantes.

También se debe inspeccionar el código existente relacionado con el cambio.

Las conversaciones anteriores no deben utilizarse como fuente principal para determinar el estado actual del sistema.

Si existe diferencia entre una conversación y el repositorio, prevalece la evidencia actual del repositorio y su documentación canónica.

---

# 3. Preparación del incremento

Antes de implementar se debe determinar:

## 3.1 Objetivo

Definir concretamente qué comportamiento se quiere conseguir.

El objetivo debe describir un resultado observable, no solamente una actividad técnica.

Ejemplo:

```text
Incorrecto:
Crear controlador de comunidades.

Mejor:
Permitir crear una comunidad válida mediante la API y rechazar solicitudes sin nombre.
```

---

## 3.2 Comportamiento actual

Identificar qué hace actualmente el sistema respecto al objetivo.

Puede clasificarse como:

```text
NO IMPLEMENTADO
PARCIALMENTE IMPLEMENTADO
IMPLEMENTADO
IMPLEMENTADO CON ERROR
DESCONOCIDO
```

No asumir comportamiento sin revisar el código o ejecutar una validación cuando sea necesario.

---

## 3.3 Comportamiento deseado

Describir qué debe suceder después del incremento.

Debe estar alineado con:

- requisitos existentes;
- decisiones aceptadas;
- arquitectura actual;
- alcance del MVP.

---

## 3.4 Componentes afectados

Identificar qué partes del sistema probablemente cambiarán.

Ejemplos:

- frontend;
- backend;
- dominio;
- persistencia;
- API;
- pruebas;
- documentación.

Esto no implica que todos deban modificarse.

---

## 3.5 Restricciones

Identificar decisiones o reglas que limiten la solución.

Ejemplos:

- decisiones arquitectónicas existentes;
- compatibilidad requerida;
- reglas de negocio;
- tecnologías aceptadas;
- funcionalidades fuera de alcance;
- decisiones todavía pendientes.

No modificar una decisión aceptada silenciosamente para facilitar una implementación.

---

## 3.6 Criterios de aceptación

Antes de implementar, establecer cómo se determinará que el incremento está completo.

Los criterios deben ser verificables.

Ejemplo:

```text
- Se puede crear una comunidad con nombre válido.
- Una comunidad sin nombre es rechazada.
- La ubicación puede omitirse.
- La API devuelve códigos HTTP apropiados.
- Existen pruebas para los comportamientos modificados.
```

---

## 3.7 Pruebas necesarias

Determinar qué validaciones serán necesarias.

Pueden incluir:

```text
Pruebas unitarias
Pruebas de integración
Pruebas de API
Pruebas manuales
Validaciones de base de datos
Pruebas de regresión
```

No es obligatorio utilizar todos los tipos.

Se deben seleccionar únicamente los relevantes para el incremento.

---

# 4. Tamaño de los incrementos

Preferir incrementos que puedan entenderse y validarse de forma independiente.

Ejemplo de una implementación grande:

```text
Implementar completamente Comunidades.
```

Puede dividirse en:

```text
Incremento 1
Modelo + creación de comunidades.

Incremento 2
Consulta y listado.

Incremento 3
Edición.

Incremento 4
Desactivación.

Incremento 5
Frontend administrativo.
```

La división exacta depende de la cohesión del comportamiento.

No se debe dividir artificialmente un cambio cuando hacerlo produzca estados inútiles o imposibles de validar.

---

# 5. Implementación

Durante la implementación:

- modificar únicamente lo necesario para cumplir el objetivo;
- mantener los límites de responsabilidad existentes;
- respetar las decisiones aceptadas;
- preservar cambios existentes del usuario;
- evitar refactorizaciones no relacionadas;
- evitar abstracciones prematuras;
- evitar dependencias innecesarias;
- mantener compatibilidad cuando sea requerida.

No aprovechar una tarea pequeña para realizar cambios arquitectónicos generales salvo que exista una necesidad demostrable.

---

# 6. Alcance de una implementación

Cuando se solicite implementar una funcionalidad, el trabajo no debe detenerse únicamente en:

```text
análisis
plan
pseudocódigo
propuesta
```

Dentro del alcance solicitado, se debe avanzar hasta completar, cuando corresponda:

```text
Código
↓
Pruebas
↓
Validación
↓
Documentación
↓
Estado actualizado
```

No se requiere pedir confirmación para cada decisión rutinaria y reversible.

Se debe preguntar únicamente cuando falte información indispensable o exista una decisión con impacto significativo que no pueda resolverse usando la fuente de verdad.

---

# 7. Clasificación del trabajo

Durante el desarrollo debe distinguirse claramente entre:

## Actual

Comportamiento que existe y ha sido comprobado.

## Propuesto

Cambio considerado pero todavía no implementado.

## Experimento

Implementación o prueba realizada para evaluar una hipótesis.

## Error

Comportamiento incorrecto respecto a los requisitos aceptados.

## Deuda técnica

Problema conocido que no impide necesariamente el comportamiento actual, pero debería corregirse posteriormente.

## Decisión arquitectónica

Elección con impacto estructural que debe registrarse en `DECISIONS.md`.

No presentar una propuesta, experimento o intención futura como funcionalidad existente.

---

# 8. Experimentos

Cuando una implementación sea exploratoria y el resultado pueda afectar decisiones futuras, registrar cuando sea útil:

```text
Hipótesis
Método
Resultado
Conclusión
```

Ejemplo:

```text
Hipótesis:
PostGIS puede recibir directamente el GeoJSON producido por QGIS.

Método:
Importar una geometría LineString de prueba.

Resultado:
La geometría fue almacenada correctamente utilizando SRID 4326.

Conclusión:
El flujo es técnicamente viable.
```

Un experimento exitoso no se convierte automáticamente en una decisión arquitectónica.

---

# 9. Manejo de decisiones existentes

Si una decisión aceptada debe reconsiderarse:

1. identificar la decisión actual;
2. explicar el problema encontrado;
3. describir la alternativa;
4. explicar consecuencias;
5. determinar qué documentos serían afectados.

No reemplazar silenciosamente la decisión anterior.

Si se aprueba el cambio:

```text
Decisión anterior → REEMPLAZADA

Nueva decisión → ACEPTADA
```

El razonamiento histórico debe conservarse.

---

# 10. Validación

Después de implementar, verificar los criterios de aceptación.

Priorizar:

- comportamiento observable;
- reglas de negocio;
- manejo de errores;
- contratos de API;
- posibles regresiones;
- persistencia;
- limpieza de recursos;
- concurrencia cuando corresponda;
- integración entre componentes cuando corresponda.

---

# 11. Evidencia de validación

Distinguir explícitamente entre:

```text
PRUEBA AUTOMATIZADA EJECUTADA
PRUEBA MANUAL REALIZADA
VERIFICACIÓN ESTÁTICA
PENDIENTE DE VALIDAR
```

Nunca afirmar:

```text
"Funciona"
"Está validado"
"Las pruebas pasan"
```

si no existe evidencia correspondiente.

Si una validación no puede ejecutarse, indicar:

- qué no se pudo validar;
- por qué;
- qué sería necesario para comprobarlo.

---

# 12. Manejo de pruebas fallidas

Una prueba fallida no debe ignorarse.

Determinar si corresponde a:

```text
Error introducido por el cambio
Error preexistente
Configuración incorrecta
Dependencia externa
Prueba desactualizada
Comportamiento todavía no implementado
```

No modificar una prueba únicamente para conseguir que pase si el comportamiento esperado continúa siendo correcto.

---

# 13. Documentación viva

La documentación se actualiza únicamente cuando cambia la verdad del proyecto.

No modificar documentos solamente para registrar actividad.

---

## 13.1 CURRENT_STATE.md

Actualizar cuando cambie el estado operativo real del proyecto.

Debe reflejar:

- funcionalidades implementadas;
- funcionalidades parcialmente implementadas;
- validaciones realizadas;
- limitaciones conocidas;
- errores relevantes;
- punto exacto de reanudación.

Debe describir el presente, no mantener un historial detallado.

Git conserva el historial.

---

## 13.2 ARCHITECTURE.md

Actualizar únicamente cuando cambien:

- componentes;
- responsabilidades;
- límites;
- tecnologías;
- persistencia;
- contratos importantes;
- flujos técnicos;
- estructura general.

No modificar por cambios internos pequeños que no alteren la arquitectura.

---

## 13.3 DECISIONS.md

Actualizar cuando exista una decisión significativa sobre:

- dominio;
- arquitectura;
- tecnología;
- persistencia;
- seguridad;
- alcance;
- UX;
- integración.

No registrar decisiones triviales o fácilmente reversibles.

---

## 13.4 TASKS.md

Actualizar cuando:

- se complete trabajo de alto nivel;
- cambie la prioridad;
- aparezca un pendiente relevante;
- aparezca un bloqueo;
- una tarea deje de ser necesaria.

No convertir `TASKS.md` en una lista de commits o cambios pequeños.

---

## 13.5 REQUIREMENTS.md

Actualizar cuando:

- aparezca un requisito;
- cambie una regla de negocio;
- se elimine un comportamiento esperado;
- cambie un flujo funcional relevante.

---

## 13.6 PROJECT_CONTEXT.md

Actualizar únicamente si cambia:

- propósito;
- usuarios;
- problema;
- alcance fundamental;
- principios del producto;
- criterios generales de éxito.

Debe cambiar poco.

---

# 14. Punto de reanudación

Al terminar una implementación, otro agente debe poder entender rápidamente:

```text
Qué funciona
Qué fue validado
Qué falta
Qué limitaciones existen
Dónde continuar
```

Esta información debe estar principalmente en `CURRENT_STATE.md`.

No debe ser necesario leer conversaciones anteriores para continuar el desarrollo.

---

# 15. Encargos para otro agente

Cuando una implementación se prepare para otra sesión o agente, utilizar un brief autosuficiente.

Formato recomendado:

```md
# Implementation Brief

## Objetivo

## Contexto

## Arquitectura relevante

## Comportamiento actual

## Comportamiento deseado

## Restricciones

## Archivos relevantes

## Criterios de aceptación

## Pruebas

## Impacto documental

## Preguntas abiertas
```

El brief debe contener solamente la información necesaria para realizar la implementación.

No debe duplicar toda la documentación del proyecto.

Debe referenciar la fuente de verdad cuando corresponda.

---

# 16. Flujo estándar de trabajo

El flujo normal para una implementación será:

```text
1. Leer instrucciones relevantes
        ↓
2. Revisar documentación aplicable
        ↓
3. Inspeccionar código existente
        ↓
4. Definir objetivo concreto
        ↓
5. Identificar comportamiento actual
        ↓
6. Definir comportamiento deseado
        ↓
7. Identificar restricciones
        ↓
8. Definir criterios de aceptación
        ↓
9. Definir pruebas necesarias
        ↓
10. Implementar incremento
        ↓
11. Ejecutar pruebas
        ↓
12. Verificar criterios de aceptación
        ↓
13. Corregir problemas encontrados
        ↓
14. Actualizar documentación afectada
        ↓
15. Actualizar CURRENT_STATE
        ↓
16. Reportar cierre
```

Cuando una etapa no aplique, puede omitirse.

---

# 17. Informe de cierre

Al finalizar una implementación, reportar brevemente:

```text
Implementado:
- ...

Archivos modificados:
- ...

Pruebas ejecutadas:
- ...

Resultado:
- ...

Documentación actualizada:
- ...

Decisiones tomadas:
- ...

Limitaciones o validaciones pendientes:
- ...

Siguiente paso recomendado:
- ...
```

El informe debe describir únicamente lo que realmente ocurrió.

No incluir funcionalidades propuestas como si hubieran sido implementadas.

---

# 18. Cuándo una implementación está terminada

Un incremento se considera terminado cuando:

1. el comportamiento deseado fue implementado;
2. los criterios de aceptación relevantes fueron verificados;
3. las pruebas necesarias fueron ejecutadas, o sus limitaciones fueron documentadas;
4. no quedan errores conocidos introducidos por el incremento;
5. la documentación afectada refleja el estado actual;
6. `CURRENT_STATE.md` permite continuar el trabajo sin depender del chat.

No es necesario resolver deuda técnica o funcionalidades fuera del alcance del incremento para considerarlo completo.

---

# 19. Principio de continuidad

Cada implementación debe reducir la dependencia de conocimiento implícito.

El repositorio después del cambio debe contener suficiente información para que otra persona o agente pueda continuar el trabajo razonablemente sin necesitar reconstruir las decisiones desde conversaciones anteriores.

El código, las pruebas y la documentación vigente constituyen la evidencia principal del estado del proyecto.
