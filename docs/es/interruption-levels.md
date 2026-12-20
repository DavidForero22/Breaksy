# Niveles de interrupción

[⬅️ Volver al README](../../README.es.md)

🌐 [English](../en/interruption-levels.md) | **Español**

Qué hace Breaksy cuando se acaba el tiempo de trabajo según el nivel elegido, y cómo está implementado cada mecanismo.

## Índice

- [Resumen](#resumen)
- [Comparativa](#comparativa)
- [Ligero](#ligero)
- [Intermedio](#intermedio)
- [Estricto](#estricto)
- [La app de Avalonia](#la-app-de-avalonia-desktop)
- [Lo que tienen en común todos los niveles](#lo-que-tienen-en-común-todos-los-niveles)
- [Implementación](#implementación)
- [Bloqueo de teclado](#bloqueo-de-teclado)
- [Si el bloqueo de teclado no está disponible](#si-el-bloqueo-de-teclado-no-está-disponible)
- [Limitaciones](#limitaciones)
- [Añadir o modificar un nivel](#añadir-o-modificar-un-nivel)

## Resumen

El nivel de interrupción se elige en **Configuración → Aplicación → Nivel de interrupción** y se guarda en `settings.json` (`InterruptionLevel`). Los valores están en `core/Models/InterruptionLevel.cs` y son acumulativos: cada nivel añade un mecanismo al anterior.

| Nivel | Valor | Idea |
|---|---|---|
| **Ligero** | `Light` | Solo avisar. |
| **Intermedio** | `Intermediate` | Avisar y bloquear el teclado. **Valor por defecto.** |
| **Estricto** | `Strict` | Avisar, bloquear el teclado y mostrar una advertencia en el centro de la pantalla. |

Ningún nivel bloquea el ratón: es necesario para pulsar **Descansar** o **+5 minutos**.

## Comparativa

| Mecanismo | Estados | Ligero | Intermedio | Estricto |
|---|---|---|---|---|
| Cambio de imagen y sonidos | Todos | ✅ | ✅ | ✅ |
| Ventana de opciones junto al personaje | `Warning`, `SeriousWarning`, `Blocked1`, `Blocked2` | ✅ | ✅ | ✅ |
| Teclado bloqueado | `Blocked1`, `Blocked2`, `Sleeping` | ❌ | ✅ | ✅ |
| Advertencia en el centro de la pantalla | `Blocked1`, `Blocked2` | ❌ | ❌ | ✅ |

Durante los avisos (`Warning`, `SeriousWarning`) el teclado nunca se bloquea, en ningún nivel.

## Ligero

El personaje cambia de imagen y avisa con sonidos. Al llegar al aviso aparece la ventana de opciones junto al personaje, pero el usuario puede seguir trabajando con normalidad: el bloqueo es solo "visual". Pensado para quien quiere un recordatorio sin interrupciones, o para depurar.

## Intermedio

Todo lo del nivel Ligero y, además, el teclado se bloquea a nivel de sistema (en todas las aplicaciones, no solo en Breaksy) durante `Blocked1`, `Blocked2` y `Sleeping`. El usuario solo puede interactuar con el ratón, normalmente para pulsar **Descansar** o **+5 minutos**.

El bloqueo continúa durante el descanso para evitar que se siga escribiendo mientras se supone que se descansa la vista. Se libera al pasar a `Waiting`.

## Estricto

Todo lo del nivel Intermedio y, además, durante `Blocked1` y `Blocked2` aparece una ventana de advertencia en el centro de la pantalla (`TimeUpWindow`) con el título **¡Se acabó el tiempo!** y un mensaje que cambia según quede prórroga o no (`timeup.can_extend` / `timeup.no_extend`).

La ventana:

- Es *topmost*, no tiene bordes, no aparece en la barra de tareas y no roba el foco (`ShowActivated="False"`).
- No tiene botones: solo informa. Las acciones siguen estando en la ventana de opciones junto al personaje.
- No cubre toda la pantalla ni impide usar el ratón en otras aplicaciones; su función es hacer el bloqueo imposible de ignorar.
- Se cierra sola al salir del bloqueo (al pulsar **Descansar** o **+5 minutos**).

## La app de Avalonia (`desktop/`)

La app en construcción para Windows y Linux aplica los mismos niveles, con dos diferencias:

| Nivel | Windows | Linux |
|---|---|---|
| Ligero | Tarjeta en la esquina | Igual |
| Intermedio | Tarjeta en la esquina y teclado bloqueado | **Igual que Estricto** |
| Estricto | El descanso tapa todas las pantallas y bloquea el teclado | El descanso tapa todas las pantallas y captura el teclado |

- **Estricto** tapa la pantalla en lugar de mostrar la ventana centrada de `TimeUpWindow`, para que interrumpa de verdad.
- **En Linux, Intermedio es igual que Estricto por una limitación del sistema.** El teclado solo se puede capturar para una ventana que tenga el foco. Se probó a dejar solo la tarjeta, como en Windows, en Ubuntu (GNOME sobre Wayland): bastaba con hacer clic en otro programa para seguir escribiendo. Tapar las pantallas impide ese clic.
- El bloqueo de Linux es suave: depende de que el escritorio respete la captura de X11.

## Lo que tienen en común todos los niveles

- Las imágenes y los audios de cada estado son los mismos en todos los niveles (ver [Máquina de estados](state-machine.md#imágenes-y-audios-por-estado)).
- La ventana de opciones (`BlockWindow`) aparece en todos los niveles desde el primer aviso, para poder descansar antes de llegar al bloqueo. El botón **+5 minutos** solo es visible en `Blocked1`.
- Las reglas de la máquina de estados no cambian: durante `Blocked1`, `Blocked2` y `Sleeping` no se puede pausar ni desactivar, sea cual sea el nivel.

## Implementación

Toda la lógica que depende del nivel está en `MainWindow.OnStateChanged` (`src/Views/MainWindow.xaml.cs`), que se ejecuta en cada cambio de estado:

```csharp
var level = _settingsService.InterruptionLevel;
bool isBlocked = e.NewState is BreaksyState.Blocked1 or BreaksyState.Blocked2;

// Teclado: Intermedio o superior, en bloqueos y descanso
bool requiresKeyboardBlock = level >= InterruptionLevel.Intermediate
    && (isBlocked || e.NewState == BreaksyState.Sleeping);

// Advertencia central: solo Estricto, en bloqueos
bool requiresTimeUpWindow = level == InterruptionLevel.Strict && isBlocked;

// Ventana de opciones: cualquier nivel, en avisos y bloqueos
bool requiresBlockWindow = isBlocked
    || e.NewState is BreaksyState.Warning or BreaksyState.SeriousWarning;
```

Puntos importantes:

- La comparación `level >= InterruptionLevel.Intermediate` depende del **orden** de los valores del enum. No lo reordenes.
- El nivel se evalúa **en cada cambio de estado**. Si el usuario cambia de nivel en mitad de un bloqueo, el cambio se aplica en la siguiente transición (por ejemplo, al pasar a `Sleeping`).
- `TimeUpWindow` se crea antes que `BlockWindow` para que la ventana de opciones quede por encima.
- Ambas ventanas son de instancia única: se crean al entrar en un estado que las requiere y se cierran al salir.

| Archivo | Papel |
|---|---|
| `core/Models/InterruptionLevel.cs` | Definición de los niveles. |
| `src/Views/MainWindow.xaml.cs` | Decide qué mecanismos activar en cada estado. |
| `src/Services/KeyboardHookService.cs` | Instala el hook de teclado y suprime pulsaciones. |
| `src/Native/KeyboardHookNative.cs` | Declaraciones P/Invoke de `user32.dll` y `kernel32.dll`. |
| `src/Views/BlockWindow.xaml` + `src/ViewModels/BlockViewModel.cs` | Ventana de opciones (**Descansar** / **+5 minutos**). |
| `src/Views/TimeUpWindow.xaml` | Advertencia central del nivel Estricto. |
| `src/ViewModels/SettingsViewModel.cs` | Lista de niveles con nombre y descripción traducidos (`level.*`). |

## Bloqueo de teclado

`KeyboardHookService` registra un hook global de bajo nivel con `SetWindowsHookEx(WH_KEYBOARD_LL, ...)`. No necesita permisos de administrador ni inyectar código en otros procesos: Windows llama al callback en el hilo de Breaksy antes de entregar cada pulsación.

- **Activación**: `MainWindow` pone `SuppressKeys = true` y llama a `TryStart()`. El hook solo está instalado mientras hace falta; fuera de los bloqueos se llama a `Stop()`.
- **Supresión**: con `SuppressKeys` activo, `HookCallback` devuelve `1` para las pulsaciones de tecla (`WM_KEYDOWN`, `WM_KEYUP`, `WM_SYSKEYDOWN`, `WM_SYSKEYUP`) **sin** llamar a `CallNextHookEx`, de modo que la tecla no llega a ninguna aplicación.
- **Referencia al delegado**: el callback se guarda en un campo (`_proc`) para que el recolector de basura no lo libere mientras el hook está instalado.
- **Callback ligero**: Windows retira en silencio un hook que tarda demasiado en responder (valor `LowLevelHooksTimeout` del registro). El callback no debe hacer trabajo pesado y el hilo de la interfaz no debe quedar bloqueado.

## Si el bloqueo de teclado no está disponible

1. **Al arrancar**, `MainWindow.CheckKeyboardHook()` llama a `KeyboardHookService.CheckAvailability()`, que instala y retira el hook para comprobar que Windows lo permite.
2. Si falla, `SettingsService.IsKeyboardBlockAvailable` pasa a `false` (no se guarda en disco) y se muestra un mensaje con el motivo (`keyboard.message`).
3. Si falla **durante un bloqueo**, se muestra una notificación en la bandeja (`tray.keyboard_*`) y el ciclo continúa sin teclado bloqueado.
4. Mientras no esté disponible, la pestaña **Aplicación** muestra un aviso (`app.keyboard_warning`) y los niveles Intermedio y Estricto se comportan como Ligero en lo que respecta al teclado. La advertencia central del nivel Estricto sigue apareciendo.

## Limitaciones

- **Ventanas elevadas**: por el aislamiento de privilegios de Windows (UIPI), un proceso sin elevar no puede interceptar las pulsaciones dirigidas a una ventana que se ejecuta como administrador. Windows no devuelve ningún error, así que Breaksy no puede detectarlo. Solución: ejecutar Breaksy también como administrador.
- **Combinaciones reservadas**: `Ctrl + Alt + Supr` y `Win + L` las gestiona Windows antes que cualquier hook y no se pueden bloquear.
- **El ratón no se bloquea**, por diseño. Durante un bloqueo se puede seguir usando el ratón en otras aplicaciones.
- **Finalizar el proceso**: cerrar Breaksy desde el Administrador de tareas retira el hook al instante. También se puede cerrar con **Cerrar Breaksy** desde el menú en cualquier estado.

## Añadir o modificar un nivel

1. Añade el valor a `InterruptionLevel` respetando el orden de menor a mayor intensidad.
2. Añade la opción en `SettingsViewModel.BuildInterruptionLevels()` con sus claves de nombre y descripción.
3. Añade las claves `level.<nombre>` y `level.<nombre>_desc` a `assets/lang/en.json` y `assets/lang/es.json`.
4. Ajusta las condiciones de `MainWindow.OnStateChanged`.
5. Actualiza este documento y la sección de niveles de la [Guía de usuario](user-guide.md#elegir-lo-estricto-que-es-breaksy).
