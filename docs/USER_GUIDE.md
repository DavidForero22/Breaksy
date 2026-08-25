# Guía de Usuario de Breaksy
¡Bienvenido a **Breaksy**! Tu nuevo compañero virtual diseñado para cuidar de tu salud visual y mental mientras trabajas en el ordenador.

---

## ¿Qué es Breaksy y para qué sirve?
Pasar horas frente a la pantalla sin descanso es perjudicial. Breaksy es una pequeña "mascota" virtual que vive en la esquina de tu pantalla y se encarga de recordarte cuándo debes hacer una pausa.

Lo hace de una forma muy especial: a través de distintas fases (avisos amigables, quejas y advertencias serias). Si lo ignoras, **bloqueará temporalmente tu teclado** para obligarte a tomarte un merecido descanso (como mirar a lo lejos durante 20 segundos o estirar las piernas). ¡Es un guardián de tu salud!

---

## Cómo usar Breaksy 
Cuando abras el programa, verás a tu personaje esperando tranquilamente en la esquina inferior derecha de tu pantalla.

- **Para empezar a trabajar:** Haz clic izquierdo sobre el personaje. Verás que cambia de actitud y comienza a contar el tiempo.

- **Para abrir el menú:** Haz clic derecho sobre el personaje en cualquier momento. Aparecerá un menú emergente con varias opciones:

    - **Pausar/Reanudar:** Por si necesitas ir al baño o hacer una llamada y no quieres que el tiempo siga corriendo.

    - **Desactivar**: Apaga la rutina temporalmente hasta que decidas volver a iniciarla.

    - **Configuración**: Abre la ventana de opciones (para silenciar el programa, por ejemplo).

    - **Cerrar Breaksy**: Cierra la aplicación por completo.

Cuando el tiempo de trabajo acabe, Breaksy te avisará con audios y cambios de imagen. Si llegas a la fase de **Bloqueo**, tu teclado dejará de escribir. Tendrás que usar el ratón para hacer clic en el botón de **"Descansar"** (lo que pondrá a dormir a Breaksy unos segundos) o pedirle **"5 minutos más"**.

---

## Cómo personalizar a tu mascota 
¡Lo mejor de Breaksy es que puedes convertirlo en lo que tú quieras! Un perro, un gato, un personaje de anime, un meme... Todo se configura simplemente metiendo archivos en carpetas.

### Cambiar las imágenes
Ve a la carpeta del programa y entra en `assets/character/`. Verás varias carpetas con los nombres de los distintos estados de ánimo de la mascota (`idle` = esperando, `awaken` = trabajando, `warning` = enfadado, `sleeping` = durmiendo...).

Pon tus imágenes (`.png`, `.jpg`, `.gif`, `.webp`) dentro de la carpeta correspondiente.

Si pones varias imágenes en la misma carpeta, Breaksy elegirá una al azar cada vez.

### Cambiar las voces o sonidos
Ve a la carpeta `assets/voices/`. Aquí también verás carpetas divididas por fases (`awaken`, `warning`, `blocked_1`...).

Simplemente guarda tus archivos de audio (`.mp3` o `.wav`) en estas carpetas.

Igual que con las imágenes, si pones varios audios, sonará uno distinto al azar.

⚠️ ***¡ADVERTENCIA!*** ⚠️
 Existen dos carpetas de emergencia que ***NUNCA DEBES TOCAR, BORRAR NI MODIFICAR***:

`assets/character/fallback/`
`assets/voices/random/`

Estas carpetas contienen las plantillas y el pitido de seguridad del programa. Si las modificas o borras y el programa no encuentra tus imágenes/audios personalizados, **Breaksy podría dejar de funcionar correctamente**.

---

## Herramientas de Desarrollado
Si estás creando un pack de imágenes o sonidos y quieres probar cómo quedan sin tener que esperar minutos u horas a que el tiempo pase de forma natural, Breaksy incluye un "Modo Dios".

**¿Cómo activarlo?**

1. Haz clic derecho en el personaje y entra en **Configuración**.

2. Abajo, en la sección de Opciones de Desarrollador, marca la casilla **"Mostrar consola de depuración"** (esto abrirá una ventana negra que registra todo lo que hace el programa).

3. Haz clic en el botón **"Menú de Pruebas"**.

¿Qué puedes hacer en el Menú de Pruebas?

**Ajustar Duraciones:** Podrás cambiar instantáneamente cuánto dura la fase de trabajo, cuánto duran los avisos y cuánto dura el descanso. Escribe el número y los cambios se aplican al instante.

**Forzar Estado:** ¿Quieres ver cómo reacciona tu personaje cuando se enfada al máximo? Despliega la lista, elige un estado (por ejemplo, `Blocked2`) y haz clic en Aplicar Estado. El programa saltará automáticamente a esa fase, mostrándote la imagen, el sonido y bloqueando el teclado si es necesario.