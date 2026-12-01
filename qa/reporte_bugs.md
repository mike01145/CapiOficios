# Reporte de Bugs – CapiOficios

## Resumen de Defectos

| ID | Título | Módulo / Caso | Severidad | Prioridad | Estado |
| :--- | :--- | :--- | :--- | :--- | :--- |
| `BUG-001` | Superposición de elementos y textos tras zoom al 200% | `TC-GEN-003` (`SUB-01-01`) | Media | Baja | Pendiente |
| `BUG-002` | Falta de mensaje guía ("Primero terminá el Nivel 1") en niveles bloqueados | `TC-GEN-007` (`SUB-01-02`) | Media | Media | Abierto |
| `BUG-003` | Falta de signo de exclamación de apertura (`¡`) en diálogos y tutoriales | `TC-GEN-008` (`SUB-01-03`) | Alta | Alta | Abierto |
| `BUG-004` | Uso de color rojo punitivo al seleccionar opción incorrecta en trivia | `TC-GEN-012` (`SUB-03-01`) | Alta | Alta | Abierto |
| `BUG-005` | Alerta punitiva con capibara enojado y signos rojos en trivia | `TC-LVL1-005` (`SUB-03-01`) | Alta | Alta | Abierto |
| `BUG-006` | Botón "Reiniciar" en Nivel 1 redirige a la 2.ª trivia en vez de la 1.ª | `TC-LVL1-008` (`SUB-01-02`) | Media | Media | Abierto |
| `BUG-007` | Solapamiento de elementos 3D sobre el nombre del ítem al hacer zoom | `TC-LVL1-012` (`SUB-02-03`) | Baja | Baja | Abierto |
| `BUG-008` | Falta de redirección tras registro exitoso en Firebase | `TC-LVL1-013` (`SUB-04-01`) | Alta | Alta | Abierto |
| `BUG-009` | Falta de redirección automática tras recargar página (F5) con sesión activa | `TC-LVL1-021` (`SUB-04-01`) | Alta | Alta | Abierto |
| `BUG-010` | Falta de redirección al menú tras inicio de sesión exitoso | `TC-LVL1-031` (`SUB-04-01`) | Alta | Alta | Abierto |
| `BUG-011` | Mensaje de error incorrecto ("Email inválido") con campos vacíos | `TC-LVL1-036` (`SUB-04-01`) | Alta | Alta | Abierto |
| `BUG-012` | Falta de respuesta y redirección en "¿Olvidaste tu contraseña?" | `TC-LVL1-037` (`SUB-04-01`) | Media | Media | Abierto |
| `BUG-EC-001` | Objeto 3D se oculta o desaparece al chocar contra límites de la maquinaria | `EC-004` | Alta | Alta | Nuevo |

---

## Detalle de Defectos

### BUG-001: Superposición de elementos, textos tras incremento de zoom al 200%
- **Caso de prueba relacionado:** `TC-GEN-003` (`SUB-01-01`)
- **Fecha y autor:** 09/11/2026 — Abigail / Migue
- **Entorno:** Navegadores Brave y Chrome
- **Severidad / Prioridad:** Media / Baja — **Estado:** PENDIENTE
- **Pasos para reproducir:**
  1. Juego activo en navegador.
  2. Cambiar resolución, zoom (200%) o pantalla completa mediante DevTools (`F12`).
  3. Observar elementos a disposición en pantalla.
- **Resultado esperado:** La interfaz (HUD), botones y globos de texto se reescalan sin solaparse ni cortarse.
- **Resultado actual:** Al realizar el zoom al 200% se superponen los elementos y se dejan de visualizar el resto en la disposición correcta para el usuario.
- **Evidencia:** *Pendiente de adjuntar captura.*

---

### BUG-002: Falta de mensaje de retroalimentación ("Primero terminá el Nivel 1") al intentar acceder a niveles bloqueados
- **Caso de prueba relacionado:** `TC-GEN-007` (`SUB-01-02`)
- **Fecha y autor:** 13/11/2026 — Abigail
- **Entorno:** WebGL / Navegador
- **Severidad / Prioridad:** Media / Media — **Estado:** Abierto
- **Descripción y contexto:** En el mapa de niveles, al intentar seleccionar un nivel que aún se encuentra bloqueado (Nivel 2 o Nivel 3), el sistema bloquea correctamente el acceso pero omite el mensaje de guía de Capi que indica al usuario cómo desbloquearlo, además de mencionar el Nivel 2 cuando aún no se completó el Nivel 1.
- **Pasos para reproducir:**
  1. Iniciar la aplicación y acceder al mapa de niveles.
  2. Asegurarse de tener los Niveles 2 y 3 bloqueados (sin haber completado el Nivel 1).
  3. Tocar o hacer clic sobre el Nivel 2 o el Nivel 3.
- **Resultado esperado:** El sistema impide el ingreso al nivel bloqueado y Capi muestra/dice el mensaje *"Primero terminá el Nivel 1."* (sin sonido punitivo de error).
- **Resultado actual:** No permite el ingreso al Nivel 2 (o 3), pero no hay mensaje de guía *"Primero terminá el nivel 1"* y además dice *"continuemos con el nivel 2"* cuando aún no se hizo el Nivel 1.
- **Evidencia:** *Pendiente de adjuntar captura.*

---

### BUG-003: Falta de signo de exclamación de apertura (`¡`) en textos de diálogos y tutoriales
- **Caso de prueba relacionado:** `TC-GEN-008` (`SUB-01-03`)
- **Fecha y autor:** 13/11/2026 — Abigail
- **Entorno:** WebGL / Navegador
- **Severidad / Prioridad:** Alta / Alta — **Estado:** Abierto
- **Descripción y contexto:** Durante la revisión de accesibilidad cognitiva y ortografía en diálogos y tutoriales, la tipografía (Noto Sans) y el contraste (4.5:1) cumplen con lo requerido, pero se omiten los signos de exclamación de apertura en las pantallas indicadas en las capturas.
- **Pasos para reproducir:**
  1. Iniciar la aplicación.
  2. Recorrer los diálogos y pantallas de tutoriales indicados en las capturas.
  3. Inspeccionar la ortografía y puntuación de los textos en pantalla.
- **Resultado esperado:** Tipografía "Noto Sans", contraste mínimo 4.5:1, consignas en voseo de 3 a 5 palabras, sin jerga técnica y sin errores de ortografía (incluyendo signos de apertura).
- **Resultado actual:** Tipografía "Noto Sans" y contraste 4.5:1 correctos, pero falta el signo de exclamación de apertura (`¡`) en las pantallas indicadas en las capturas.
- **Evidencia:** *Pendiente de adjuntar captura.*

---

### BUG-004: Uso de color rojo punitivo al seleccionar una opción incorrecta en la trivia del tutorial
- **Caso de prueba relacionado:** `TC-GEN-012` (`SUB-03-01`)
- **Fecha y autor:** 13/11/2026 — Abigail
- **Entorno:** WebGL / Navegador
- **Severidad / Prioridad:** Alta / Alta — **Estado:** Abierto
- **Descripción y contexto:** Durante la ejecución de la trivia/tutorial, el flujo funcional de selección, intentos y avance entre pantallas opera correctamente, pero al elegir una respuesta incorrecta la interfaz utiliza color rojo (feedback punitivo) en lugar de una señalización amigable y no punitiva.
- **Pasos para reproducir:**
  1. Iniciar la aplicación y acceder al tutorial/trivia.
  2. Seleccionar una opción incorrecta entre las 3 disponibles.
  3. Observar el comportamiento visual y el feedback de la interfaz antes de reintentar y completar la trivia.
- **Resultado esperado:** Los botones de las 3 opciones funcionan; al fallar se sombrea y desactiva la opción incorrecta permitiendo reintentar sin feedback punitivo (sin color rojo), brindando un mensaje amigable hasta acertar y finalizar con *"Felicitaciones Tutorial Completado"* y opciones para reintentar o avanzar.
- **Resultado actual:** La trivia completa funciona, pero al seleccionar una opción incorrecta exhibe color rojo punitivo en lugar de un feedback amigable (como un globo de diálogo que invite a elegir otra respuesta o pensarlo mejor).
- **Evidencia:** *Pendiente de adjuntar captura.*

---

### BUG-005: Presencia de alerta punitiva con imagen de capibara enojado y signos rojos al seleccionar opción incorrecta en trivia
- **Caso de prueba relacionado:** `TC-LVL1-005` (`SUB-03-01`)
- **Fecha y autor:** 13/11/2026 — Abigail
- **Entorno:** WebGL / Navegador
- **Severidad / Prioridad:** Alta / Alta — **Estado:** Abierto
- **Descripción y contexto:** Al interactuar con las consignas interactivas o trivias del nivel y seleccionar una opción incorrecta, aunque el sistema sombrea y desactiva correctamente la opción, muestra un elemento visual y de alerta considerado punitivo (imagen de capibara enojado con signos rojos).
- **Pasos para reproducir:**
  1. Iniciar la aplicación y acceder a una consigna interactiva o trivia.
  2. Seleccionar una opción incorrecta.
  3. Observar la reacción visual y los elementos gráficos que aparecen en pantalla al fallar.
- **Resultado esperado:** La opción incorrecta se sombrea y desactiva, permitiendo reintentar de forma fluida y sin emitir alertas ni sonidos punitivos.
- **Resultado actual:** Al seleccionar una opción incorrecta, la opción se sombrea pero se activa una alerta con la imagen del capibara enojado con signos rojos, lo cual genera feedback punitivo.
- **Evidencia:** *Pendiente de adjuntar captura.*

---

### BUG-006: El botón "Reiniciar" al finalizar el Nivel 1 redirige incorrectamente a la segunda trivia en lugar de iniciar desde la primera
- **Caso de prueba relacionado:** `TC-LVL1-008` (`SUB-01-02`)
- **Fecha y autor:** 13/11/2026 — Migue
- **Entorno:** WebGL / Navegador
- **Severidad / Prioridad:** Media / Media — **Estado:** Abierto
- **Descripción y contexto:** En la pantalla final del Nivel 1, al seleccionar la opción de repetir o reiniciar el nivel, el flujo de navegación salta el primer reconocimiento de elementos y se posiciona directamente en la segunda trivia, alterando la secuencia prevista.
- **Pasos para reproducir:**
  1. Completar y finalizar el Nivel 1.
  2. En la pantalla final, seleccionar la opción de repetir o reiniciar el tutorial.
  3. Observar la pantalla a la que redirige el sistema.
- **Resultado esperado:** El juego reinicia el flujo del tutorial desde la primera pantalla de introducción/reconocimiento de elementos de manera fluida.
- **Resultado actual:** Al finalizar el Nivel 1 y seleccionar "Reiniciar", el sistema lleva directamente a la primera pantalla del segundo reconocimiento de elementos (correspondiente a la 2.ª trivia) en lugar de trasladar a la primera trivia.
- **Evidencia:** *Pendiente de adjuntar captura.*

---

### BUG-007: Solapamiento y superposición de ciertos elementos gráficos sobre el nombre del ítem al hacer zoom
- **Caso de prueba relacionado:** `TC-LVL1-012` (`SUB-02-03`)
- **Fecha y autor:** 13/11/2026 — Miguel
- **Entorno:** WebGL / Navegador
- **Severidad / Prioridad:** Baja / Baja — **Estado:** Abierto
- **Descripción y contexto:** Al interactuar en el espacio 3D haciendo clic, rotando y aplicando zoom sobre los objetos, determinados elementos presentan fallas de renderizado de capas, provocando que se solapen directamente sobre las etiquetas de texto con el nombre del ítem.
- **Pasos para reproducir:**
  1. Seleccionar un objeto interactivo en la escena.
  2. Hacer clic, mantener presionado y rotar el objeto.
  3. Aplicar zoom-in y zoom-out sobre el elemento y observar la relación visual con el texto del nombre.
- **Resultado esperado:** El objeto sigue suavemente la rotación, permitiendo hacer zoom-in y zoom-out de forma limpia sin colisionar gráficos ni superponerse sobre los textos.
- **Resultado actual:** Ciertos elementos gráficos (no todos) se solapan y superponen directamente sobre el nombre mismo del ítem al realizar la acción de zoom.
- **Evidencia:** *Pendiente de adjuntar captura.*

---

### BUG-008: Falta de redirección a la pantalla de bienvenida o selección de oficios tras un registro exitoso en Firebase
- **Caso de prueba relacionado:** `TC-LVL1-013` (`SUB-04-01`)
- **Fecha y autor:** 13/11/2026 — Abigail
- **Entorno:** WebGL / Navegador
- **Severidad / Prioridad:** Alta / Alta — **Estado:** Abierto
- **Descripción y contexto:** Al completar el formulario de registro con datos válidos y hacer clic en "Crear cuenta", el backend procesa la solicitud correctamente (respuesta `200 OK` y registro exitoso en Firebase), pero la interfaz no realiza la redirección automática a la pantalla de bienvenida o selección de oficios.
- **Pasos para reproducir:**
  1. Completar el campo Nombre con un usuario válido.
  2. Ingresar un correo válido (`user@test.com`), contraseña (`321654`) y confirmar contraseña coincidente.
  3. Hacer clic en "Crear cuenta" y observar el comportamiento de la interfaz.
- **Resultado esperado:** La cuenta se registra con éxito en Firebase y la aplicación redirige de forma fluida al menú principal, pantalla de bienvenida o selección de oficios.
- **Resultado actual:** El envío de datos se realiza correctamente (código HTTP `200 OK` y registro en Firebase), pero la interfaz se queda estática y no ejecuta la redirección esperada.
- **Evidencia:** *Pendiente de adjuntar captura.*

---

### BUG-009: Falta de redirección automática a la pantalla de selección al persistir la sesión tras recargar la página (F5)
- **Caso de prueba relacionado:** `TC-LVL1-021` (`SUB-04-01`)
- **Fecha y autor:** 13/11/2026 — Abigail
- **Entorno:** WebGL / Navegador
- **Severidad / Prioridad:** Alta / Alta — **Estado:** Abierto
- **Descripción y contexto:** Al iniciar sesión con una cuenta válida y recargar la página (`F5`) o cerrar y abrir la pestaña, el token o la sesión se valida correctamente con el servidor (`status 200`), pero la interfaz se queda estática y no redirige a la pantalla de selección.
- **Pasos para reproducir:**
  1. Iniciar sesión con una cuenta válida en la aplicación.
  2. Recargar la página (`F5`) o cerrar y reabrir la pestaña del navegador.
  3. Observar si la sesión se mantiene activa y la pantalla a la que redirige el sistema.
- **Resultado esperado:** La sesión permanece activa de forma persistente y el sistema redirige automáticamente a la pantalla de selección.
- **Resultado actual:** La conexión se establece correctamente (`status 200 OK` y sesión activa), pero el sistema no realiza la redirección automática a la pantalla de selección.
- **Evidencia:** *Pendiente de adjuntar captura.*

---

### BUG-010: Falta de redirección al menú o selección de nivel tras una autenticación de inicio de sesión exitosa
- **Caso de prueba relacionado:** `TC-LVL1-031` (`SUB-04-01`)
- **Fecha y autor:** 13/11/2026 — Abigail
- **Entorno:** WebGL / Navegador
- **Severidad / Prioridad:** Alta / Alta — **Estado:** Abierto
- **Descripción y contexto:** Al ingresar credenciales válidas y hacer clic en "Iniciar sesión", el sistema valida y autentica correctamente al usuario, pero la interfaz no ejecuta la redirección hacia el menú principal o la pantalla de selección de nivel.
- **Pasos para reproducir:**
  1. Ingresar un correo válido y registrado (`user@test.com`).
  2. Ingresar la contraseña correcta (`321654`).
  3. Hacer clic en "Iniciar sesión" y observar el comportamiento de la interfaz.
- **Resultado esperado:** El sistema autentica con éxito y redirige fluidamente al menú principal o pantalla de selección de nivel.
- **Resultado actual:** La autenticación se realiza de manera correcta, pero el sistema no redirige a ninguna parte, dejando la interfaz sin cambios tras el acceso.
- **Evidencia:** *Pendiente de adjuntar captura.*

---

### BUG-011: Mensaje de error
