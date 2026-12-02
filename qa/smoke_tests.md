# Smoke Tests – Nivel 1 (CapiOficios)

Verificación en `matiassanchez48.itch.io/capioficios`.

## Ejecución Inicial

| ID Smoke | ID TC Vinculado | Módulo | Verificación | Resultado Esperado | Estado | Observaciones / Evidencias visuales | Tester | Fecha | Bug ID |
| :--- | :--- | :--- | :--- | :--- | :--- | :--- | :--- | :--- | :--- |
| `ST-001` | `TC-LVL1-001` (`SUB-01-01`) | MOD-01 Sistema/UI | Abrir el link de itch.io, presionar "Run Game" / "Cargar Juego". | El reproductor Unity WebGL carga la barra al 100% y muestra el Menú Principal sin pantalla en negro. | PASO | - | - | - | - |
| `ST-002` | `TC-LVL1-002` (`SUB-04-01`) | MOD-04 Backend-(Persistencia) | Abrir la Consola (F12), iniciar el nivel o interactuar. | Se establece conexión con Firebase; no hay errores fatales en rojo de CORS o credenciales. | PASO | - | - | - | - |
| `ST-003` | `TC-LVL1-003` (`SUB-05-02`) | MOD-05 Accesibilidad/Asistencia | Hacer clic en la pantalla de inicio y esperar la locución/sonido. | El contexto de audio del navegador inicializa la voz/música sin bloquearse. | FALLO | El contexto de audio del navegador se inicializa, pero el build de WebGL no posee sonido, música ni locuciones de voz implementadas. | - | - | - |
| `ST-004` | `TC-GEN-001` (`SUB-01-01`) | MOD-01-Sistema/UI | Seleccionar el oficio (Barismo/Carpintería) y cargar la escena del Nivel 1. *(SOLO BARISMO DISPONIBLE)* | Transición fluida a la mesa de trabajo en menos de 3 segundos sin congelar la pestaña. *(NIVEL 1)* | PASO | Tiempo Transición Total (Timeline): 1) Inicio → Campo de Nombre = 1.89s. 2) Oficio → Mapa de Niveles = 1.87s. 3) Mapa de Niveles → Nivel 1 (3D) = 1.72s. CUMPLE. | - | - | - |
| `ST-005` | `TC-LVL1-?` (`SUB-02-03`) | MOD-02 Físicas e Interacción | Hacer clic y arrastrar la herramienta principal del Nivel 1 (ej. taza o portafiltro). | El objeto responde al cursor sin atravesar la mesa ni crashear los FPS del navegador. | PASO | Solo se pudieron probar los elementos en lvl 1 fase intro. | - | - | - |
| `ST-006` | `TC-GEN-004` (`SUB-01-01`) | MOD-01 Sistema/UI | En el ingreso de nombre, clicar fuera del input/campo de datos. | La pantalla NO debe avanzar a la siguiente automáticamente al hacer clic en el fondo neutro. | PASO | El clic fuera del input avanza automáticamente a la siguiente pantalla. Con nombre vacío no avanza y muestra validación (ver `BUG-017` y `BUG-002`). Act. `BUG-002` CORREGIDO, revisado 28/10. | - | - | - |
| `ST-007` | `TC-GEN-006` (`SUB-01-02`) | MOD-01 Sistema/UI | En el menú de oficios, cliquear en 'Carpintería'. | Desplegar aviso no punitivo ("Próximamente") en lugar de dejar pantalla vacía. | PASO | Ya no queda en blanco, aparece cartel emergente notificando "Próximamente.. capi está trabajando en ello" nivel 2" (`BUG-015`). CORREGIDO y REVISADO 28/10. | - | - | - |
| `ST-008` | `TC-GEN-010` (`SUB-01-03`) | MOD-01 Accesibilidad | Presionar el botón 🔊 de una consigna dos veces seguidas. | El audio se reinicia sin superponerse. | PENDIENTE | - | - | - | - |

---

## Smoke Test Nivel 1 – Versión 2

| ID Smoke | ID TC Vinculado | Módulo | Verificación | Resultado Esperado | Estado | Observaciones / Evidencias visuales | Tester | Fecha | Bug ID |
| :--- | :--- | :--- | :--- | :--- | :--- | :--- | :--- | :--- | :--- |
| `ST-001` | `TC-LVL1-001` (`SUB-01-01`) | MOD-01 Sistema/UI | Abrir el link de itch.io, presionar "Run Game" / "Cargar Juego". | El reproductor Unity WebGL carga la barra al 100% y muestra el Menú Principal sin pantalla en negro. | PASO | Carga correctamente. | Abigail | 09/11/2026 | - |
| `ST-002` | `TC-LVL1-002` (`SUB-04-01`) | MOD-04 Backend-(Persistencia) | Abrir la Consola (F12), iniciar el nivel o interactuar. | Se establece conexión con Firebase; no hay errores fatales en rojo de CORS o credenciales. | PASO | Conecta con Firebase correctamente. | Abigail | 09/11/2026 | - |
| `ST-003` | `TC-LVL1-003` (`SUB-05-02`) | MOD-05 Accesibilidad/Asistencia | Hacer clic en la pantalla de inicio y esperar la locución/sonido. | El contexto de audio del navegador inicializa la voz/música sin bloquearse. | PENDIENTE | Pendiente de que desarrollo agregue sonido. | Abigail | 09/11/2026 | - |
| `ST-004` | `TC-GEN-001` (`SUB-01-01`) | MOD-01-Sistema/UI | Seleccionar el oficio (Barismo/Carpintería) y cargar la escena del Nivel 1. *(SOLO BARISMO DISPONIBLE)* | Transición fluida a la mesa de trabajo en menos de 3 segundos sin congelar la pestaña. *(NIVEL 1)* | PASO | Transiciona correctamente. | Abigail | 09/11/2026 | - |
| `ST-005` | `TC-LVL1-?` (`SUB-02-03`) | MOD-02 Físicas e Interacción | El elemento/herramienta se muestra en pantalla de reconocimiento principal del Nivel 1 (ej. taza o portafiltro) y no se rompen polígonos. | El objeto responde al cursor sin atravesar la mesa ni crashear los FPS del navegador. | FALLO | En la posibilidad de rotación y hacerle zoom al elemento/herramienta, se rompen gráficos o delimita el marco del asset. | Migue | 09/11/2026 | - |
| `ST-006` | `TC-GEN-004` (`SUB-01-01`) | MOD-01 Sistema/UI | En el ingreso de nombre, clicar fuera del input/campo de datos. | La pantalla NO debe avanzar a la siguiente automáticamente al hacer clic en el fondo neutro. | PASO | Al realizar múltiples clicks por fuera del input de nombre la pantalla NO avanza manteniéndose en la selección o decisión de nombre. | Migue | 09/11/2026 | - |
| `ST-007` | `TC-GEN-006` (`SUB-01-02`) | MOD-01 Sistema/UI | En el menú de oficios, cliquear en 'Carpintería'. | Desplegar aviso no punitivo ("Próximamente") en lugar de dejar pantalla vacía. | PASO | Al seleccionar oficio "carpintería" avanza correctamente a pantalla con leyenda "Próximamente... Capi está trabajando en ello!". | Migue | 09/11/2026 | - |
| `ST-008` | `TC-GEN-010` (`SUB-01-03`) | MOD-01 Accesibilidad | Presionar el botón 🔊 de una consigna dos veces seguidas. | El audio se reinicia sin superponerse. | PENDIENTE | Pendiente de que desarrollo agregue sonido. | Migue | 09/11/2026 | - |
| `ST-009` | `TC-GEN` | MOD-01 Sistema y UI | Completar el flujo principal del Nivel 1 hasta la pantalla de finalización en navegador Brave. | El flujo puede completarse desde principio a fin sin bloqueos ni errores críticos. | PASO | Testeado en navegador Brave (Migue). Testeado en navegador Chrome (Abigail). | Migue, Abigail | 09/11/2026 | - |
