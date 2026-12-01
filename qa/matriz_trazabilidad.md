# Matriz de Trazabilidad – CapiOficios

| Módulo | Submódulo / Componente | ID | Funcionalidad a Probar |
| :--- | :--- | :--- | :--- |
| **MOD-01 Sistema y UI** | Menú Principal | `SUB-01-01` | Carga inicial, intro y transición al juego. |
| **MOD-01 Sistema y UI** | Selección de Oficio | `SUB-01-02` | Tarjetas y elección entre Barismo y Carpintería. |
| **MOD-01 Sistema y UI** | Mapa de Niveles | `SUB-01-03` | Estados bloqueado/desbloqueado y selección de nivel. |
| **MOD-01 Sistema y UI** | Pantalla de Victoria | `SUB-01-04` | Modal de fin de nivel y botón "Siguiente Nivel". |
| **MOD-01 Sistema y UI** | Ajustes y Opciones | `SUB-01-05` | Control de volumen, audio y preferencias. *[Confirmar si aplica]* |
| **MOD-02 Físicas e Interacción 3D** | Control de Cámara | `SUB-02-01` | Cámara frontal fija, transiciones suaves (lerp) y bloqueo 360°. |
| **MOD-02 Físicas e Interacción 3D** | Detección y Selección | `SUB-02-02` | Brillo/contorno en herramientas activas e hitboxes ampliadas. |
| **MOD-02 Físicas e Interacción 3D** | Agarre y Manipulación | `SUB-02-03` | Arrastre, restricción de 1 objeto en mano y límites de mesa. |
| **MOD-02 Físicas e Interacción 3D** | Físicas y Colisiones | `SUB-02-04` | Encastre magnético (snap), colisiones y autorretorno al vacío. |
| **MOD-03 Gameplay de Barismo** | Nivel 1: Presentación y Trivia | `SUB-03-01` | Visualización de herramientas, lectura/interacción de presentación y respuesta a la trivia inicial. |
| **MOD-03 Gameplay de Barismo** | Nivel 2: Recetas (Espresso, Café con Leche, Cappuccino) | `SUB-03-02` | Preparación secuencial correcta de las tres recetas de café (molienda, prensado, extracción y uso de leche si aplica). |
| **MOD-03 Gameplay de Barismo** | Nivel 3: Gestión de Comandas | `SUB-03-03` | Recepción, preparación simultánea o en orden y entrega correcta de comandas a los clientes. |
| **MOD-04 Backend y Datos** | Persistencia y Autoguardado | `SUB-04-01` | Guardado automático local/nube al terminar niveles. |
| **MOD-04 Backend y Datos** | Recuperación de Sesión | `SUB-04-02` | Carga del progreso al reabrir el juego. |
| **MOD-04 Backend y Datos** | Conectividad y Offline | `SUB-04-03` | Funcionamiento sin internet y reintentos silenciosos en segundo plano. |
| **MOD-05 Accesibilidad y Asistencia** | Textos y Pictogramas | `SUB-05-01` | Formato de lectura fácil y acoplamiento visual. |
| **MOD-05 Accesibilidad y Asistencia** | Locución y Audio (TTS) | `SUB-05-02` | TTS o voz en off al tocar textos/pictogramas. |
| **MOD-05 Accesibilidad y Asistencia** | Mascotita Guía / Mentor | `SUB-05-03` | Capibara, pistas visuales por inactividad y animación sin bloqueos. |
| **MOD-05 Accesibilidad y Asistencia** | Sistema No Punitivo | `SUB-05-04` | Guía amable ante errores, bloqueo preventivo y cero castigos de tiempo/vidas. |
