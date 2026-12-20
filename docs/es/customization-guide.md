# Guía de personalización

[⬅️ Volver al README](../../README.es.md)

🌐 [English](../en/customization-guide.md) | **Español**

Puedes convertir a Breaksy en lo que quieras: tu mascota, un personaje de dibujos, un meme... Esta guía te explica cómo cambiar sus **imágenes** y sus **sonidos** sin necesidad de saber programar.

## Índice

- [Antes de empezar](#antes-de-empezar)
- [Paquetes de personaje](#paquetes-de-personaje)
- [Opción 1: el editor de personaje](#opción-1-el-editor-de-personaje)
- [Opción 2: la carpeta de personalización](#opción-2-la-carpeta-de-personalización)
- [Las imágenes del personaje](#las-imágenes-del-personaje)
- [Sonidos](#sonidos)
- [Cuándo suena cada sonido](#cuándo-suena-cada-sonido)
- [Silenciar un sonido concreto](#silenciar-un-sonido-concreto)
- [Volver al personaje original](#volver-al-personaje-original)
- [Cambiar los textos de la aplicación](#cambiar-los-textos-de-la-aplicación)
- [Probar tus cambios](#probar-tus-cambios)
- [Consejos y problemas habituales](#consejos-y-problemas-habituales)

## Antes de empezar

Tienes que saber tres cosas:

1. **Cada estado del personaje tiene sus propias imágenes y sonidos.** Por ejemplo, una imagen para cuando trabajas y otra para cuando está enfadado porque no descansas. Puedes ver la lista de estados en la [Guía de usuario](user-guide.md#conoce-a-tu-personaje).
2. **Si pones varios archivos en un mismo estado, Breaksy elige uno al azar cada vez.** Así tu personaje no repite siempre la misma pose o la misma frase.
3. **Tus archivos sustituyen a los originales.** Si añades aunque sea una imagen a un estado, en ese estado solo se verán las tuyas. Los estados que no toques seguirán como estaban.
4. **Breaksy viene sin sonidos.** Salvo la alarma del final del descanso, todos los momentos están en silencio hasta que añadas tus propios archivos.

Tus cambios **se conservan al actualizar Breaksy**.

## Paquetes de personaje

Un paquete es un personaje completo (imágenes y sonidos) en un archivo `.zip`. En **Configuración → Personalización → Paquetes de personaje** puedes:

- **Usar** un paquete. Vienen incluidos **Original** y **Gato**; **Mi personaje** es lo que tú configuras en el editor.
- **Cargar** un paquete con **Cargar .zip** o arrastrándolo a esa pantalla.
- **Copiar a Mi personaje** un paquete, para modificarlo. Reemplaza lo que tengas en Mi personaje.
- **Generar paquete** con lo que hay en Mi personaje. Donde no hayas puesto nada se incluyen los dibujos y la alarma originales, como plantilla.
- **Eliminar** los paquetes que hayas cargado.

Cambiar de paquete no borra nada. Mientras usas un paquete, lo que no traiga se ve y suena como el original. El editor de personaje cambia siempre Mi personaje. Los silencios por momento son los mismos para todos los paquetes.

<img src="../img/es/packs.png" alt="Paquetes de personaje en la configuración" width="720">

### Cómo es un paquete por dentro

```
mi-paquete.zip
├── pack.json
├── character/
│   ├── awaken/          (su primera imagen es la miniatura)
│   └── ...
└── audio/
    ├── waiting/alarm/
    └── ...
```

Las carpetas son las mismas que se explican más abajo. `pack.json` tiene esta forma, y los cuatro datos (nombre, descripción, autor y fecha) son obligatorios:

```json
{
  "formatVersion": 1,
  "id": "mi-paquete",
  "name": "Mi paquete",
  "description": "Qué personaje es.",
  "author": "Mi nombre",
  "created": "2026-12-14"
}
```

El nombre y el autor admiten hasta 40 caracteres y la descripción hasta 160. El `id` (letras, números, `-` y `_`) sirve para reconocer un paquete que ya tienes instalado.

## Opción 1: el editor de personaje

Es la forma más sencilla.

1. Abre **Configuración** (clic derecho sobre el personaje → **Configuración**).
2. Ve a la pestaña **Personalización** y elige **Editor de personaje**.
3. En la lista de la izquierda, elige el **estado** que quieres cambiar.
4. Elige la pestaña **Imagen** o **Sonido**.
5. Pulsa **Elegir o arrastrar archivo**, o arrastra tus archivos directamente encima.

Puedes añadir hasta **30 archivos** en cada lista. Para quitar uno, pulsa **Quitar** junto a él.

<img src="../img/es/editor.png" alt="Editor de personaje" width="720">

Si el personaje está en ese mismo estado, verás la imagen nueva al momento.

## Opción 2: la carpeta de personalización

Si prefieres trabajar con carpetas, por ejemplo para copiar muchos archivos de golpe:

1. Ve a **Configuración → Personalización**.
2. Pulsa **Abrir carpeta**.

Se abrirá una carpeta con dos carpetas dentro: **character** (imágenes) y **audio** (sonidos). Dentro de cada una hay una carpeta por estado. Solo tienes que copiar tus archivos en la carpeta que corresponda.

Las dos opciones hacen exactamente lo mismo, así que puedes combinarlas: lo que añadas con el editor aparece en la carpeta y al revés.

> No cambies los archivos que hay en la carpeta donde está instalado Breaksy. Se borran en cada actualización. Usa siempre el editor o el botón **Abrir carpeta**.

## Las imágenes del personaje

**Tipos de archivo admitidos:** `.png`, `.jpg`, `.jpeg` y `.gif`.

**Recomendaciones:**

- Usa imágenes **PNG con fondo transparente**, para que solo se vea el personaje y no un recuadro.
- Usa imágenes **verticales**, más altas que anchas. El personaje se muestra en un espacio de unos 140 × 180 píxeles; una imagen de 280 × 360 píxeles se verá nítida.
- Si tu imagen tiene otras proporciones, no pasa nada: se ajusta sin deformarse.

Estas son las carpetas de imágenes (dentro de **character**):

| Carpeta | Estado | Cuándo se ve |
|---|---|---|
| `idle` | Inactivo | Al abrir Breaksy, antes de empezar. |
| `awaken` | Trabajando | Mientras corre el tiempo de trabajo. Es la que más vas a ver. |
| `paused` | Pausado | Cuando pausas el tiempo. |
| `warning` | Aviso | El minuto de aviso antes del primer bloqueo. |
| `serious_warning` | Aviso serio | El último minuto de aviso, tras los 5 minutos extra. |
| `blocked_1` | Bloqueo 1 | El primer bloqueo. |
| `blocked_2` | Bloqueo 2 | El bloqueo definitivo. Buen sitio para una cara muy enfadada. |
| `sleeping` | Durmiendo | Durante el descanso. |
| `waiting` | Esperando | Al terminar el descanso, mientras espera a que vuelvas. |
| `disabled` | Desactivado | Cuando has desactivado Breaksy. |

Si dejas vacío un estado, Breaksy usa su imagen original.

## Sonidos

**Tipos de archivo admitidos:** `.mp3` y `.wav`.

En Breaksy todo es **sonido**: tú decides qué suena en cada momento. Puede ser una frase dicha por tu personaje, un efecto, un trozo de canción... lo que prefieras. Si un momento no tiene archivo, se queda en silencio.

Todos los sonidos se activan o desactivan a la vez con **Reproducir sonidos** en **Configuración → Aplicación**. Si solo quieres callar algunos, consulta [Silenciar un sonido concreto](#silenciar-un-sonido-concreto).

Consejos:

- Usa sonidos **cortos** (de 2 a 5 segundos), para que no se solapen con el siguiente.
- Que las frases de los avisos serios y del bloqueo definitivo suenen **más impacientes** que las primeras: así el personaje "sube de tono".

## Cuándo suena cada sonido

En el editor, al elegir un estado y la pestaña **Sonido**, verás un apartado para cada momento. En la carpeta de personalización, cada momento es una carpeta dentro de **audio**.

### Al empezar a trabajar (estado Trabajando)

| En el editor | Carpeta | Cuándo suena |
|---|---|---|
| Desde inactivo | `awaken/from_idle` | Al empezar por primera vez tras abrir Breaksy. |
| Desde desactivado | `awaken/from_disabled` | Al volver a activar Breaksy. |
| Tras «5 minutos más» | `awaken/from_blocked1` | Al pedir los 5 minutos extra. |
| Tras el descanso | `awaken/from_waiting` | Al empezar un nuevo ciclo después de descansar. |

### Avisos (estados Aviso y Aviso serio)

| En el editor | Carpetas | Cuándo suena |
|---|---|---|
| Inicio | `warning/step_1` y `serious_warning/step_1` | Al empezar el aviso. |
| Quedan 40 s | `warning/step_2` y `serious_warning/step_2` | Cuando faltan 40 segundos para el bloqueo. |
| Quedan 20 s | `warning/step_3` y `serious_warning/step_3` | Cuando faltan 20 segundos para el bloqueo. |

### Bloqueos (estados Bloqueo 1 y Bloqueo 2)

| En el editor | Carpetas | Cuándo suena |
|---|---|---|
| Al bloquearse | `blocked_1/enter` y `blocked_2/enter` | Al empezar el bloqueo. |
| Tras 1 minuto | `blocked_1/1_min` y `blocked_2/1_min` | Si llevas 1 minuto bloqueado sin descansar. |
| Tras 5 minutos | `blocked_1/5_min` y `blocked_2/5_min` | Si llevas 5 minutos bloqueado sin descansar. |

### Pausar y desactivar

| En el editor | Carpeta | Cuándo suena |
|---|---|---|
| Al pausar | `paused/pause` | Al pausar el tiempo. |
| Al reanudar | `paused/resume` | Al quitar la pausa. |
| Al desactivar | `disabled/disable` | Al desactivar Breaksy. |

### La alarma

La alarma que se repite al terminar el descanso, hasta que haces clic en el personaje, es el único sonido que incluye Breaksy. Para cambiarla, en el editor elige el estado **Esperando** y la pestaña **Sonido**, o copia tus archivos en `audio/waiting/alarm`. Sin archivos, suena la original.

## Silenciar un sonido concreto

Si quieres que un momento concreto no suene, pero sin borrar sus archivos:

1. Abre el editor y elige el estado.
2. En la pestaña **Sonido**, busca el momento y activa **Silenciar**.

Si la opción aparece en gris, es porque **Reproducir sonidos** está desactivado en **Configuración → Aplicación**.

## Volver al personaje original

Al final del editor, en **Valores por defecto**, tienes tres botones. Todos te piden confirmación antes de hacer nada:

- **Restablecer imágenes**: borra todas tus imágenes y vuelve a las originales.
- **Borrar mis sonidos**: borra todos tus sonidos. Todos los momentos vuelven a quedar en silencio.
- **Quitar silencios**: vuelve a activar los sonidos que hayas silenciado uno a uno.

Si solo quieres deshacer un estado, quita sus archivos con **Quitar** en el editor.

## Cambiar los textos de la aplicación

También puedes cambiar los textos de Breaksy (botones, menús, nombres de los estados...). Es algo más delicado, así que sigue los pasos con calma:

1. Abre la carpeta donde está instalado Breaksy y entra en `assets` → `lang`. Verás `es.json` (español) y `en.json` (inglés).
2. Copia el archivo del idioma que uses.
3. Pulsa **Abrir carpeta** en **Configuración → Personalización**, crea allí una carpeta llamada `lang` y pega el archivo dentro.
4. Abre la copia con el Bloc de notas. Cada línea tiene esta forma:

   ```
   "menu.pause": "Pausar",
   ```

   Cambia **solo el texto de la derecha**, el que está entre las segundas comillas. No toques lo de la izquierda ni borres comillas o comas.
5. Guarda el archivo y cambia de idioma (o reinicia Breaksy) para ver el resultado.

Algunos textos contienen marcas especiales que debes conservar:

- `{0}` se sustituye por un dato, como un número de versión.
- `\n` es un salto de línea.

Si algo se estropea, borra tu copia y Breaksy volverá a sus textos originales.

## Probar tus cambios

No hace falta esperar 20 minutos para ver cómo queda tu personaje enfadado:

1. Ve a **Configuración → Desarrollador**.
2. En **Forzar estado**, elige el estado que quieres ver y pulsa **Aplicar estado**.

> Si fuerzas un estado de bloqueo, el teclado se bloqueará de verdad. Pulsa **Descansar** con el ratón para salir.

También puedes abrir la **Consola de depuración** desde esa misma pestaña: muestra qué imagen y qué sonido está usando Breaksy en cada momento.

Y si quieres saber **cuándo** sonaría cada sonido antes de grabar los tuyos, activa **Habilitar sonido por defecto**: todos los momentos sin archivo reproducirán un sonido genérico (`assets/audio/system/fallback.mp3`). Viene desactivada por defecto.

## Consejos y problemas habituales

**He añadido una imagen y no la veo.**
Las imágenes se actualizan al cambiar de estado. Si el personaje ya estaba en ese estado, debería verse al momento; si no, pausa y reanuda o usa **Forzar estado**. Comprueba también que el archivo sea `.png`, `.jpg`, `.jpeg` o `.gif`.

**He añadido un sonido y no suena.**
Comprueba que sea `.mp3` o `.wav`, que no esté marcado como **Silenciar** y que **Reproducir sonidos** esté activado en **Configuración → Aplicación**.

**El editor no me deja añadir un archivo.**
Solo se admiten los formatos indicados y un máximo de 30 archivos por lista.

**No puedo borrar mis archivos al restablecer.**
Puede que algún archivo se esté usando en ese momento. Espera unos segundos y vuelve a intentarlo.
