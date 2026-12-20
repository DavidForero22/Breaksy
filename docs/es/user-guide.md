# Guía de usuario

[⬅️ Volver al README](../../README.es.md)

🌐 [English](../en/user-guide.md) | **Español**

¡Bienvenido a **Breaksy**! Tu compañero virtual para cuidar la vista mientras trabajas con el ordenador.

## Índice

- [¿Qué es Breaksy?](#qué-es-breaksy)
- [Instalar Breaksy](#instalar-breaksy)
- [Conoce a tu personaje](#conoce-a-tu-personaje)
- [Empezar a trabajar](#empezar-a-trabajar)
- [Cuando se acaba el tiempo](#cuando-se-acaba-el-tiempo)
- [El descanso](#el-descanso)
- [El menú del personaje](#el-menú-del-personaje)
- [El icono junto al reloj de Windows](#el-icono-junto-al-reloj-de-windows)
- [Configuración](#configuración)
- [Elegir lo estricto que es Breaksy](#elegir-lo-estricto-que-es-breaksy)
- [Actualizaciones](#actualizaciones)
- [Preguntas frecuentes](#preguntas-frecuentes)

## ¿Qué es Breaksy?

Pasar muchas horas mirando la pantalla sin parar cansa la vista. Breaksy es una pequeña mascota que vive en una esquina de tu pantalla y te recuerda cuándo debes hacer una pausa.

Funciona así: cada **20 minutos** de trabajo, Breaksy te pide un descanso de **40 segundos** para que mires a lo lejos y relajes los ojos. Primero te avisa con amabilidad, luego se impacienta y, si sigues sin hacerle caso, **bloquea tu teclado** hasta que descanses.

## Instalar Breaksy

1. Descarga el instalador desde la [página de descargas](https://github.com/DavidForero22/Breaksy/releases/latest/download/Breaksy-win-Setup.zip).
2. Descomprime el archivo y abre `Breaksy-win-Setup.exe`.
3. Si Windows muestra el mensaje *"Windows protegió su PC"*, pulsa **Más información** y después **Ejecutar de todas formas**. Aparece porque Breaksy es un programa pequeño e independiente, no porque sea peligroso.

Breaksy crea un acceso directo en el escritorio y en el menú Inicio.

> ¿Prefieres no instalar nada? Descarga la [versión portable](https://github.com/DavidForero22/Breaksy/releases/latest/download/Breaksy-win-Portable.zip), descomprímela donde quieras y abre `Breaksy.exe`.

## Conoce a tu personaje

Al abrir Breaksy, el personaje aparece en la **esquina inferior derecha** de la pantalla, siempre por encima del resto de ventanas. Debajo de él verás:

- **El estado**: qué está haciendo en este momento (por ejemplo, *Trabajando* o *Pausado*).
- **El tiempo restante**: cuánto falta para el siguiente cambio.

Puedes ocultar cualquiera de los dos desde la [configuración](#configuración).

<img src="../img/es/character.png" alt="El personaje trabajando, con el estado y el tiempo restante debajo" width="230">

El personaje cambia de imagen (y, si has añadido sonidos, de sonido) según cómo esté:

| Estado | Qué significa |
|---|---|
| **Inactivo** | Acabas de abrir Breaksy y está esperando a que empieces. |
| **Trabajando** | El tiempo de trabajo está corriendo. |
| **Pausado** | Has detenido el tiempo un momento. |
| **Aviso** | Se ha acabado tu tiempo de trabajo: tienes un minuto antes del bloqueo. |
| **Aviso serio** | Se han acabado los 5 minutos extra: último aviso antes del bloqueo definitivo. |
| **Bloqueo 1** | Primer bloqueo: elige entre descansar o pedir 5 minutos más. |
| **Bloqueo 2** | Bloqueo definitivo: solo queda descansar. |
| **Durmiendo** | Estás descansando. |
| **Esperando** | El descanso ha terminado y el personaje espera a que vuelvas. |
| **Desactivado** | Has apagado Breaksy temporalmente. |

## Empezar a trabajar

Haz **clic izquierdo** sobre el personaje. Cambiará a *Trabajando* y empezará la cuenta atrás de 20 minutos.

Mientras trabajas, cada clic izquierdo sobre el personaje **pausa** o **reanuda** el tiempo. Es útil si te levantas a por un café o atiendes una llamada.

## Cuando se acaba el tiempo

1. **Aviso (1 minuto).** El personaje cambia de cara y te avisa (con un sonido, si has añadido uno). Junto a él aparece un pequeño recuadro con el botón **Descansar**: si lo pulsas ya, empiezas el descanso sin esperar al bloqueo.
2. **Bloqueo 1.** Si dejas pasar el minuto, llega el primer bloqueo. Según el nivel que hayas elegido, el teclado deja de funcionar. Usa el **ratón** para elegir:
   - **Descansar**: empiezas el descanso.
   - **+5 minutos**: te da 5 minutos más de trabajo. Solo puedes usarlo **una vez** por ciclo.
3. **Aviso serio (1 minuto).** Si pediste los 5 minutos extra y se acaban, el personaje te avisa otra vez, ahora más serio.
4. **Bloqueo 2.** Si sigues sin descansar, llega el bloqueo definitivo. Ya no hay más prórrogas: solo puedes pulsar **Descansar**.

Mientras estés en un bloqueo, el personaje te irá recordando que descanses si pasa más tiempo sin que elijas nada.

<img src="../img/es/warning.png" alt="Aviso: recuadro con el botón Descansar sobre el personaje" width="280">

<img src="../img/es/blocked.png" alt="Primer bloqueo: botones Descansar y +5 minutos sobre el personaje" width="280">

## El descanso

Al pulsar **Descansar**, el personaje se duerme durante **40 segundos**. Aprovecha para mirar por la ventana o a algo que esté lejos. Durante el descanso el teclado sigue bloqueado (según el nivel elegido).

Cuando termina, suena una **alarma** y el personaje pasa a *Esperando*. **Haz clic sobre él** para empezar un nuevo ciclo de 20 minutos. Breaksy no vuelve a contar solo para no gastar tu tiempo de trabajo si te has ido del ordenador.

> ¿Por qué 40 segundos y no 20? Los primeros segundos del descanso se pierden en apartar la mirada y buscar un punto lejano. Con 40 segundos te aseguras de que la vista descansa de verdad.

## El menú del personaje

Haz **clic derecho** sobre el personaje para abrir su menú:

- **Pausar / Reanudar**: detiene el tiempo o lo vuelve a poner en marcha.
- **Desactivar / Activar**: apaga Breaksy hasta que lo vuelvas a activar. Mientras está desactivado no cuenta el tiempo ni te avisa.
- **Configuración**: abre la ventana de opciones.
- **Cerrar Breaksy**: cierra el programa.

Durante los bloqueos y el descanso no se puede pausar ni desactivar: esas opciones aparecen en gris.

<img src="../img/es/menu.png" alt="Menú del personaje" width="266">

## El icono junto al reloj de Windows

Breaksy también tiene un icono en la zona de notificaciones de Windows (junto al reloj, a veces dentro de la flecha **^**). Si pasas el ratón por encima, verás el estado actual. Con **clic derecho** tienes las mismas acciones que en el menú del personaje y, además, **Mostrar personaje** por si lo has perdido de vista. Un **doble clic** también lo muestra.

## Configuración

Abre la configuración desde el menú del personaje o desde el icono junto al reloj. Tiene cuatro pestañas:

### General

- **Iniciar con Windows**: abre Breaksy automáticamente al encender el ordenador.
- **Idioma**: inglés o español.
- **Versión**: la versión que tienes instalada y un enlace al historial de versiones.
- **Actualizaciones**: busca e instala versiones nuevas.

### Aplicación

- **Reproducir sonidos**: activa o silencia todos los sonidos: los que añadas a cada estado (voces o efectos) y la alarma del final del descanso.
- **Mostrar estado** y **Mostrar temporizador**: muestran u ocultan los textos de debajo del personaje.
- **Nivel de interrupción**: lo estricto que es Breaksy cuando se acaba el tiempo (ver la [siguiente sección](#elegir-lo-estricto-que-es-breaksy)).
- **Duraciones**: cuántos minutos de trabajo, cuántos minutos dura cada aviso y cuántos segundos dura el descanso.

### Personalización

Aquí puedes cambiar las imágenes y los sonidos del personaje. Breaksy viene sin sonidos (solo la alarma): tú añades los que quieras. Todo se explica paso a paso en la [Guía de personalización](customization-guide.md).

### Desarrollador

Herramientas pensadas para probar cambios, por ejemplo cuando estás creando tu propio personaje:

- **Consola de depuración**: el botón **Abrir** abre una ventana que muestra todo lo que va haciendo Breaksy (en inglés).
- **Habilitar sonido por defecto**: reproduce un sonido genérico (`assets/audio/system/fallback.mp3`) en todos los momentos que no tengan sonido propio. Útil para saber cuándo sonaría cada uno. Viene desactivada.
- **Forzar estado**: elige un estado de la lista y pulsa **Aplicar estado** para ver al momento cómo se ve y cómo suena, sin esperar 20 minutos.

> Cuidado: si fuerzas un estado de bloqueo, el teclado se bloqueará de verdad. Pulsa **Descansar** con el ratón para salir.

## Elegir lo estricto que es Breaksy

En **Configuración → Aplicación → Nivel de interrupción** puedes elegir entre tres niveles:

| Nivel | Qué pasa cuando se acaba el tiempo |
|---|---|
| **Ligero** | El personaje te avisa y aparece el recuadro con **Descansar**, pero puedes seguir escribiendo. |
| **Intermedio** *(recomendado)* | Además, el teclado se bloquea durante los bloqueos y el descanso. |
| **Estricto** | Además, aparece un gran mensaje en el centro de la pantalla durante los bloqueos. |

El ratón nunca se bloquea: lo necesitas para pulsar **Descansar** o **+5 minutos**.

<img src="../img/es/strict.png" alt="Mensaje central del nivel Estricto" width="480">

## Actualizaciones

Breaksy comprueba si hay versiones nuevas al abrirse y cada pocas horas. Cuando hay una, verás un aviso junto al reloj de Windows. Para instalarla:

- Pulsa el aviso, o
- Elige **Actualizar a la versión...** en el menú del icono junto al reloj, o
- Ve a **Configuración → General** y pulsa **Actualizar y reiniciar**.

Breaksy se cerrará un momento y se abrirá de nuevo ya actualizado. Tus ajustes y tu personaje personalizado se conservan.

## Preguntas frecuentes

**El teclado no se bloquea en algunos programas.**
Si un programa se ha abierto "como administrador", Windows no deja que Breaksy bloquee el teclado mientras ese programa está en primer plano. Si te pasa a menudo, abre también Breaksy como administrador (clic derecho sobre su acceso directo → **Ejecutar como administrador**).

**Breaksy me avisa de que el bloqueo de teclado no está disponible.**
Windows no ha permitido a Breaksy bloquear el teclado en este equipo. El resto sigue funcionando (avisos, sonidos y botones), pero el teclado no se bloqueará. Prueba a reiniciar Breaksy.

**¿Puedo seguir usando `Ctrl + Alt + Supr` durante un bloqueo?**
Sí. Windows reserva algunas combinaciones, como `Ctrl + Alt + Supr` o `Win + L`, y ningún programa puede bloquearlas.

**No oigo nada.**
Comprueba en **Configuración → Aplicación** que **Reproducir sonidos** esté activado y que el volumen de Windows no esté silenciado. Recuerda que Breaksy viene sin sonidos: salvo la alarma, solo oirás los que añadas en **Personalización**.

**He perdido de vista al personaje.**
Haz doble clic en el icono de Breaksy junto al reloj de Windows, o elige **Mostrar personaje** en su menú.
