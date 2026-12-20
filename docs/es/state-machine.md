# Máquina de estados

[⬅️ Volver al README](../../README.es.md)

🌐 [English](../en/state-machine.md) | **Español**

Cómo funciona el ciclo de trabajo y descanso de Breaksy: los estados del personaje, qué los hace cambiar, y qué imagen y qué audio corresponden a cada uno.

## Índice

- [Visión general](#visión-general)
- [Estados](#estados)
- [Diagrama de transiciones](#diagrama-de-transiciones)
- [Transiciones](#transiciones)
- [Acciones del usuario y reglas de guarda](#acciones-del-usuario-y-reglas-de-guarda)
- [Temporizadores y duraciones](#temporizadores-y-duraciones)
- [La prórroga](#la-prórroga)
- [Imágenes y audios por estado](#imágenes-y-audios-por-estado)
- [Audios del sistema](#audios-del-sistema)
- [Cómo se elige el archivo](#cómo-se-elige-el-archivo)
- [Ventanas asociadas a cada estado](#ventanas-asociadas-a-cada-estado)
- [Forzar un estado](#forzar-un-estado)
- [Comportamientos a tener en cuenta](#comportamientos-a-tener-en-cuenta)

## Visión general

Toda la lógica del ciclo vive en `core/Services/BreaksyStateMachine.cs`. La clase no toca la interfaz: expone el estado actual (`CurrentState`), el tiempo restante (`RemainingTime`) y si ya se ha usado la prórroga (`ExtensionUsed`), y publica dos eventos:

- `StateChanged` (`BreaksyStateChangedEventArgs` con `OldState` y `NewState`): cada cambio de estado.
- `Tick` (`TimeSpan`): cada segundo mientras hay una cuenta atrás activa.

El resto de la aplicación reacciona a esos eventos:

| Suscriptor | Qué hace |
|---|---|
| `MainViewModel` | Cambia la imagen del personaje, los textos de estado y tiempo, y qué opciones de menú están habilitadas. |
| `SoundService` | Reproduce los sonidos de cada evento y la alarma según el estado y el tiempo restante. |
| `MainWindow` | Activa o desactiva el bloqueo de teclado y abre o cierra las ventanas de bloqueo (ver [Niveles de interrupción](interruption-levels.md)). |
| `BlockViewModel` | Muestra u oculta el botón **+5 minutos**. |

Los estados están definidos en `core/Models/BreaksyState.cs`.

## Estados

| Estado (`BreaksyState`) | Nombre en la interfaz (es) | Cuenta atrás | Descripción |
|---|---|---|---|
| `Idle` | Inactivo | No | Estado inicial al abrir la aplicación. Espera el primer clic. |
| `Awaken` | Trabajando | 20 min (o 5 min en la prórroga) | Tiempo de trabajo en curso. |
| `Paused` | Pausado | Congelada | Cuenta detenida; se recuerda el estado anterior y el tiempo restante. |
| `Warning` | Aviso | 1 min | Se agotó el tiempo de trabajo. Último margen antes del primer bloqueo. |
| `SeriousWarning` | Aviso serio | 1 min | Se agotó la prórroga. Último margen antes del bloqueo definitivo. |
| `Blocked1` | Bloqueo 1 | No | Primer bloqueo. Opciones: **Descansar** o **+5 minutos**. |
| `Blocked2` | Bloqueo 2 | No | Bloqueo definitivo. Única opción: **Descansar**. |
| `Sleeping` | Durmiendo | 40 s | Descanso en curso. |
| `Waiting` | Esperando | No | Fin del descanso. Suena la alarma hasta que el usuario hace clic. |
| `Disabled` | Desactivado | No | Breaksy apagado manualmente. |

Los nombres visibles salen de las claves `state.<Estado>` de `assets/lang/*.json`.

## Diagrama de transiciones

```mermaid
stateDiagram-v2
    [*] --> Idle
    Idle --> Awaken: clic
    Waiting --> Awaken: clic
    Disabled --> Awaken: Activar

    Awaken --> Warning: fin de 20 min (sin prórroga)
    Awaken --> SeriousWarning: fin de 5 min (con prórroga)
    Warning --> Blocked1: fin de 1 min
    SeriousWarning --> Blocked2: fin de 1 min

    Blocked1 --> Awaken: +5 minutos
    Warning --> Sleeping: Descansar
    SeriousWarning --> Sleeping: Descansar
    Blocked1 --> Sleeping: Descansar
    Blocked2 --> Sleeping: Descansar
    Sleeping --> Waiting: fin de 40 s

    Awaken --> Paused: pausar
    Warning --> Paused: pausar
    SeriousWarning --> Paused: pausar
    Paused --> Awaken: reanudar
    Paused --> Warning: reanudar
    Paused --> SeriousWarning: reanudar
```

Se omiten las transiciones a `Disabled`, posibles desde `Idle`, `Awaken`, `Paused`, `Warning`, `SeriousWarning` y `Waiting`.

## Transiciones

| Desde | Disparador | Hacia | Efectos |
|---|---|---|---|
| `Idle`, `Waiting`, `Disabled` | `Start()` | `Awaken` | `ExtensionUsed = false`; cuenta atrás de `NormalDuration`. |
| `Awaken` | Fin de cuenta, `ExtensionUsed == false` | `Warning` | Cuenta atrás de `WarningDuration`. |
| `Awaken` | Fin de cuenta, `ExtensionUsed == true` | `SeriousWarning` | Cuenta atrás de `WarningDuration`. |
| `Warning` | Fin de cuenta | `Blocked1` | Sin cuenta atrás. |
| `SeriousWarning` | Fin de cuenta | `Blocked2` | Sin cuenta atrás. |
| `Blocked1` | `RequestExtension()` | `Awaken` | `ExtensionUsed = true`; cuenta atrás de `ExtensionDuration`. |
| `Warning`, `SeriousWarning`, `Blocked1`, `Blocked2` | `RequestRest()` | `Sleeping` | Cuenta atrás de `SleepDuration`. |
| `Sleeping` | Fin de cuenta | `Waiting` | `ExtensionUsed = false`. |
| `Awaken`, `Warning`, `SeriousWarning` | `Pause()` | `Paused` | Se detiene el temporizador y se guarda el estado anterior. |
| `Paused` | `Resume()` | Estado anterior | Se reanuda con el tiempo restante exacto. |
| Cualquiera salvo `Blocked1`, `Blocked2`, `Sleeping` | `Disable()` | `Disabled` | Se detiene el temporizador; `RemainingTime = 0`; `ExtensionUsed = false`. |

Las llamadas que no son válidas en el estado actual se ignoran sin error.

## Acciones del usuario y reglas de guarda

| Acción | Método | Válida en | Dónde se dispara |
|---|---|---|---|
| Empezar ciclo | `Start()` | `Idle`, `Disabled`, `Waiting` | Clic izquierdo en el personaje (`Idle`, `Waiting`); **Activar** en el menú (`Disabled`). |
| Pausar | `Pause()` | `Awaken`, `Warning`, `SeriousWarning` | Clic izquierdo en el personaje; **Pausar** en el menú o en la bandeja. |
| Reanudar | `Resume()` | `Paused` | Clic izquierdo en el personaje; **Reanudar** en el menú o en la bandeja. |
| Desactivar | `Disable()` | Todos salvo `Blocked1`, `Blocked2`, `Sleeping` | **Desactivar** en el menú o en la bandeja. |
| Prórroga | `RequestExtension()` | `Blocked1` | Botón **+5 minutos** de la ventana de opciones. |
| Descansar | `RequestRest()` | `Warning`, `SeriousWarning`, `Blocked1`, `Blocked2` | Botón **Descansar** de la ventana de opciones. |

El clic izquierdo sobre el personaje (`MainViewModel.CharacterClickCommand`) depende del estado: inicia en `Idle`/`Waiting`, pausa en `Awaken`/`Warning`/`SeriousWarning`, reanuda en `Paused` y no hace nada en el resto.

Las opciones de menú se habilitan según el estado en `MainViewModel.UpdateVisuals`: durante `Blocked1`, `Blocked2` y `Sleeping` no se puede pausar ni desactivar.

## Temporizadores y duraciones

La máquina usa un temporizador de 1 segundo (`ICountdownTimer`, que en WPF es un `DispatcherTimer`) que descuenta `RemainingTime` en cada tick. Al llegar a cero llama a `OnCountdownExpired()`, que decide el siguiente estado.

| Propiedad | Valor por defecto | Configurable | Ajuste en `settings.json` |
|---|---|---|---|
| `NormalDuration` | 20 min | Sí (**Configuración → Aplicación**) | `AwakenMinutes` |
| `WarningDuration` | 1 min (`Warning` y `SeriousWarning`) | Sí | `WarningMinutes` |
| `SleepDuration` | 40 s | Sí | `SleepSeconds` |
| `ExtensionDuration` | 5 min | No | — |

Las duraciones se leen de `SettingsService` al crear `MainWindow` y se actualizan en caliente desde `TestMenuViewModel` cuando el usuario las cambia; el cambio afecta a la siguiente cuenta atrás, no a la que está en curso.

**Por qué 40 segundos de descanso.** La aplicación se basa en la regla 20-20-20 (cada 20 minutos, mirar a 6 metros durante 20 segundos), pero dobla el descanso: los primeros segundos se pierden en apartar la vista y enfocar un punto lejano, y así se garantiza que la vista descansa al menos los 20 segundos recomendados.

`SoundService` tiene un segundo temporizador que solo corre durante `Blocked1` y `Blocked2` para contar los segundos que el usuario lleva bloqueado (los bloqueos no tienen cuenta atrás).

## La prórroga

- Solo existe en `Blocked1` y solo una vez por ciclo.
- Al pedirla, `ExtensionUsed` pasa a `true` y se vuelve a `Awaken` con 5 minutos.
- Cuando esos 5 minutos se agotan, el `true` hace que se pase a `SeriousWarning` en vez de a `Warning`, y de ahí a `Blocked2`, donde ya no hay botón de prórroga.
- `ExtensionUsed` vuelve a `false` al terminar el descanso (`Sleeping → Waiting`), al empezar un ciclo (`Start()`) o al desactivar.

## Imágenes y audios por estado

Cada estado tiene una carpeta de imágenes y puede tener varios eventos de audio. Las rutas son relativas a la raíz de assets (ver [Cómo se elige el archivo](#cómo-se-elige-el-archivo)). Solo hay un tipo de audio (sonidos): el usuario decide si un evento lleva una voz, un efecto o nada. Ningún evento trae archivos de serie; solo la alarma viene incluida.

| Estado | Imágenes | Evento de audio | Carpeta de audio | Cuándo suena |
|---|---|---|---|---|
| `Idle` | `character/idle/` | — | — | — |
| `Awaken` | `character/awaken/` | Desde inactivo | `audio/awaken/from_idle/` | `Idle → Awaken` |
| | | Desde desactivado | `audio/awaken/from_disabled/` | `Disabled → Awaken` |
| | | Tras la prórroga | `audio/awaken/from_blocked1/` | `Blocked1 → Awaken` |
| | | Tras el descanso | `audio/awaken/from_waiting/` | `Waiting → Awaken` |
| `Paused` | `character/paused/` | Al pausar | `audio/paused/pause/` | Al entrar en `Paused` |
| | | Al reanudar | `audio/paused/resume/` | `Paused → Awaken/Warning/SeriousWarning` |
| `Warning` | `character/warning/` | Inicio | `audio/warning/step_1/` | Al entrar en `Warning` |
| | | Quedan 40 s | `audio/warning/step_2/` | Tick con 40 s restantes |
| | | Quedan 20 s | `audio/warning/step_3/` | Tick con 20 s restantes |
| `SeriousWarning` | `character/serious_warning/` | Inicio | `audio/serious_warning/step_1/` | Al entrar en `SeriousWarning` |
| | | Quedan 40 s | `audio/serious_warning/step_2/` | Tick con 40 s restantes |
| | | Quedan 20 s | `audio/serious_warning/step_3/` | Tick con 20 s restantes |
| `Blocked1` | `character/blocked_1/` | Al bloquearse | `audio/blocked_1/enter/` | Al entrar en `Blocked1` |
| | | Tras 1 minuto | `audio/blocked_1/1_min/` | 60 s en `Blocked1` |
| | | Tras 5 minutos | `audio/blocked_1/5_min/` | 300 s en `Blocked1` |
| `Blocked2` | `character/blocked_2/` | Al bloquearse | `audio/blocked_2/enter/` | Al entrar en `Blocked2` |
| | | Tras 1 minuto | `audio/blocked_2/1_min/` | 60 s en `Blocked2` |
| | | Tras 5 minutos | `audio/blocked_2/5_min/` | 300 s en `Blocked2` |
| `Sleeping` | `character/sleeping/` | — | — | — |
| `Waiting` | `character/waiting/` | Alarma | `audio/system/wakeup_alarm.wav` | En bucle mientras dure `Waiting` |
| `Disabled` | `character/disabled/` | Al desactivar | `audio/disabled/disable/` | Al entrar en `Disabled` |

Las claves de evento (por ejemplo `warning\step_1`) son las mismas en `SoundService`, `AssetPaths.CustomizableFolders`, `CharacterEditorViewModel` y en el ajuste `MutedAudio` de `settings.json`.

## Audios del sistema

| Archivo | Uso |
|---|---|
| `audio/system/wakeup_alarm.wav` | Alarma de `Waiting`, el único sonido que viene de serie. Se repite al terminar (`MediaEnded`) hasta salir del estado. Si se silencian los sonidos mientras suena, se pausa y continúa al reactivarlos. El nombre es fijo. |
| `audio/system/fallback.mp3` | Sonido por defecto. Solo suena con la opción de desarrollador **Habilitar sonido por defecto** (`IsFallbackSoundEnabled`, desactivada por defecto): sustituye a todos los eventos sin archivos, y a la alarma si falta `wakeup_alarm.wav`. |

## Cómo se elige el archivo

`AssetPaths.FindFiles` busca primero en la carpeta del usuario (`%AppData%\Breaksy\assets\`) y, solo si allí no hay archivos válidos, en la carpeta de serie junto al ejecutable. **Nunca mezcla ambas.** Si hay varios archivos, se elige uno al azar.

**Imágenes** (`CharacterImageService`, formatos `.png`, `.jpg`, `.jpeg`, `.gif`):

1. `character/<estado>/` (usuario, luego serie).
2. `character/fallback/<estado>.*` (usuario, luego serie).
3. Si no hay nada, se muestra un recuadro vacío y se registra un aviso.

**Audio** (`SoundService.PlayEvent`, formatos `.mp3`, `.wav`):

1. Si **Reproducir sonidos** está desactivado (`IsSoundMuted`) o el evento está silenciado individualmente (`MutedAudio`), no suena.
2. Se busca en `audio/<evento>/` (usuario, luego serie).
3. Si no hay archivos: si **Habilitar sonido por defecto** está activada, suena `audio/system/fallback.mp3`; si no, no suena nada.

Cada sonido usa su propio reproductor (en la app WPF, un `MediaPlayer`), que se libera al terminar, así que dos eventos que coinciden (por ejemplo el sonido de reanudar y el `step_1` de un aviso) suenan a la vez en lugar de cortarse.

La imagen se recalcula en cada cambio de estado. Además, `MainViewModel` vigila `%AppData%\Breaksy\assets\character` con un `FileSystemWatcher` y vuelve a elegir imagen (con 400 ms de espera para agrupar eventos) si cambian los archivos del estado actual.

## Ventanas asociadas a cada estado

| Estado | Ventana de opciones (`BlockWindow`) | Advertencia central (`TimeUpWindow`) | Teclado bloqueado |
|---|---|---|---|
| `Warning`, `SeriousWarning` | Sí (solo **Descansar**) | No | No |
| `Blocked1` | Sí (**Descansar** y **+5 minutos**) | Solo nivel Estricto | Nivel Intermedio o Estricto |
| `Blocked2` | Sí (solo **Descansar**) | Solo nivel Estricto | Nivel Intermedio o Estricto |
| `Sleeping` | No | No | Nivel Intermedio o Estricto |
| Resto | No | No | No |

El detalle está en [Niveles de interrupción](interruption-levels.md).

## Forzar un estado

`ForceState(BreaksyState)` está pensado solo para depuración (**Configuración → Desarrollador → Forzar estado**). Ignora las guardas y:

- Detiene el temporizador y fija `RemainingTime` según el estado: `NormalDuration` para `Awaken`, `WarningDuration` para los avisos, `SleepDuration` para `Sleeping` y cero para el resto.
- Lanza `StateChanged` con normalidad, así que se reproducen los audios, se bloquea el teclado y se abren las ventanas igual que en un cambio real.
- **No** modifica `ExtensionUsed`: forzar `Awaken` después de haber usado la prórroga lleva a `SeriousWarning` al agotarse.
- Forzar `Paused` no guarda un estado anterior válido; reanudar desde ahí vuelve al último estado pausado (por defecto `Disabled`).

## Comportamientos a tener en cuenta

- **Reanudar en un aviso repite su primer sonido.** Al reanudar, `Resume()` vuelve a lanzar `StateChanged` con `Warning` o `SeriousWarning` como estado nuevo, y `SoundService` reproduce otra vez `step_1` (además del sonido de reanudar).
- **Los avisos intermedios dependen del tiempo restante, no del transcurrido.** `step_2` y `step_3` suenan cuando quedan exactamente 40 y 20 segundos. Si `WarningDuration` es mayor de 1 minuto, siguen sonando al final; el inicio del aviso queda más espaciado.
- **Pausar oculta la ventana de opciones.** `Paused` no está en la lista de estados con `BlockWindow`, así que pausar durante un aviso la cierra y reanudar la vuelve a abrir.
- **La aplicación se puede cerrar en cualquier estado.** **Cerrar Breaksy** (menú del personaje y bandeja) no tiene guarda, también durante bloqueos y el descanso.
- **El temporizador no es de precisión.** `DispatcherTimer` se ejecuta en el hilo de la interfaz y puede retrasarse ligeramente si este está ocupado; para intervalos de minutos el desfase es despreciable.
