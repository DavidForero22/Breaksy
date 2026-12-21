# Arquitectura

[⬅️ Volver al README](../../README.es.md)

🌐 [English](../en/architecture.md) | **Español**

Visión general del código de Breaksy: qué piezas lo forman, cómo se comunican y dónde guarda sus datos. Pensado para orientarse rápido antes de hacer un cambio.

## Índice

- [Stack y decisiones técnicas](#stack-y-decisiones-técnicas)
- [Estructura de carpetas](#estructura-de-carpetas)
- [Arranque de la aplicación](#arranque-de-la-aplicación)
- [Componentes](#componentes)
- [Flujo de eventos](#flujo-de-eventos)
- [Ventanas](#ventanas)
- [Configuración persistente](#configuración-persistente)
- [Resolución de assets](#resolución-de-assets)
- [Localización](#localización)
- [Registro y errores](#registro-y-errores)
- [Actualizaciones](#actualizaciones)
- [Dónde tocar para...](#dónde-tocar-para)

## Stack y decisiones técnicas

| Pieza | Elección | Motivo |
|---|---|---|
| Lenguaje y runtime | C# / .NET 10 (LTS) | Acceso directo a la API de Windows por P/Invoke. |
| Interfaz | WPF con patrón MVVM | Ventanas sin bordes, transparentes y *topmost* de forma sencilla. |
| Bandeja del sistema | WinForms `NotifyIcon` | WPF no tiene un equivalente nativo. Es el único uso de WinForms. |
| Bloqueo de teclado | Hook `WH_KEYBOARD_LL` | Suprime pulsaciones en todo el sistema sin permisos de administrador. |
| Audio | WPF `MediaPlayer` | Reproduce `.mp3` y `.wav` sin dependencias externas. |
| Instalador y actualizaciones | Velopack (única dependencia NuGet) | Instalador sin .NET previo, actualizaciones delta desde GitHub Releases. |

No hay contenedor de inyección de dependencias ni librería MVVM: `MainWindow` crea los servicios y los pasa por constructor, y los ViewModels implementan `INotifyPropertyChanged` a mano (con un `RelayCommand` propio en `MainViewModel.cs`). Tampoco hay proyecto de pruebas automáticas.

En `src/Breaksy.csproj` se eliminan los `using` implícitos de `System.Windows.Forms` y `System.Drawing` para evitar ambigüedades con los tipos de WPF (`Application`, `MessageBox`, `Color`...). Si necesitas un tipo de WinForms, cualifícalo por completo.

## Estructura de carpetas

```
core/                          # Breaksy.Core (net10.0): lógica sin interfaz ni nada de Windows
├── Models/                    # Enumeraciones sin lógica
└── Services/                  # Estados, ajustes, idiomas, recursos, packs y registro
desktop/                       # Aplicación Avalonia (Windows y Linux), en construcción; comparte core/
src/                           # La aplicación (WPF)
├── Program.cs                 # Punto de entrada: Velopack y arranque de WPF
├── App.xaml(.cs)              # Recursos globales y captura de errores no controlados
├── app.manifest               # asInvoker: se ejecuta sin elevar
├── Native/                    # P/Invoke
│   ├── KeyboardHookNative.cs      # SetWindowsHookEx y compañía
│   └── WindowAnimationHelper.cs   # Recupera las animaciones de minimizar en ventanas sin bordes
├── Services/                  # Sonido, teclado, bandeja, tema, arranque y actualizaciones
├── ViewModels/                # Estado y comandos de cada vista
├── Views/                     # XAML y code-behind
└── Themes/                   # Horizonte.Light/Dark.xaml (colores, ThemeService cambia entre ellos) y Controls.xaml (estilos)
```

## Arranque de la aplicación

1. `Program.Main` ejecuta `VelopackApp.Build().Run()`. En los eventos de instalación, actualización o desinstalación Velopack puede terminar el proceso aquí. Al desinstalar se elimina el arranque con Windows.
2. Se crea `App` y se abre `MainWindow` (definida como `StartupUri` en `App.xaml`).
3. El constructor de `MainWindow` actúa como *composition root*: crea `BreaksyStateMachine`, `KeyboardHookService`, `SettingsService`, `SoundService`, `MainViewModel`, `TrayIconService` y `UpdateService`, y aplica las duraciones guardadas.
4. Al cargarse, la ventana se coloca en la esquina inferior derecha del área de trabajo.
5. Tras el primer renderizado se comprueba que el hook de teclado se puede registrar y se inicia la búsqueda periódica de actualizaciones.
6. El personaje queda en `Idle` esperando el primer clic.

Al cerrar `MainWindow` se liberan todos los servicios y se cierran el resto de ventanas.

## Componentes

### Servicios (`core/Services/` y `src/Services/`)

Los que no dependen de Windows viven en `core/Services/`: `BreaksyStateMachine`, sus argumentos, `SettingsService`, `CharacterImageService`, `AssetPaths`, `PackService`, `LocalizationService` y `LogService`. La aplicación les pasa lo que depende de WPF: el temporizador (`ICountdownTimer`, implementado por `DispatcherCountdownTimer`) y la lectura del tamaño de una imagen (`WpfImageSize`).

`MainViewModel` también está en `core/ViewModels/`, para que lo usen la app WPF y la de Avalonia (`desktop/`). Esta última tiene, por ahora, el personaje, su menú, los temas, la bandeja, las ventanas de descanso y el bloqueo del teclado; tiene la ventana de configuración (ajustes generales, de la aplicación y de desarrollador), que comparte su lógica con la de WPF en `PreferencesViewModel` (`core/`). También tiene los packs de personaje y el editor de personaje, cuya lógica comparte con WPF (`PacksViewModel` y `CharacterEditorViewModel` en `core/`); cada app pone sus diálogos con `IDialogs`. Puede arrancar al iniciar sesión (`AutoStart`: la clave Run en Windows, con un nombre distinto al de la app WPF, y `~/.config/autostart/breaksy.desktop` en Linux). Las actualizaciones usan `UpdateService` (en `core/`), el mismo que la app WPF: en Linux, la app se distribuye como AppImage, que genera `scripts/package-linux.ps1` desde Windows sin publicar nada. `-- --actualizaciones <carpeta>` busca las versiones nuevas en esa carpeta en lugar de en GitHub. El sonido lo decide `SoundService` (en `core/`) y cada app lo reproduce con su `IAudioPlayer`: `MediaPlayer` en WPF; en Avalonia, MCI en Windows y en Linux el reproductor del sistema (`pw-play`, `paplay`, `ffplay` o `aplay`), que al reanudar la alarma la empieza de nuevo. `-- --probar-sonido` reproduce los dos sonidos incluidos. Los niveles cambian respecto a la app WPF; ver [Niveles de interrupción](interruption-levels.md#la-app-de-avalonia-desktop). En Linux el teclado se captura con X11 (bloqueo suave: el escritorio puede no respetarlo). `-- --nivel ligero|medio|estricto` prueba un nivel sin cambiar los ajustes. Se arranca con `dotnet run --project desktop`; con `-- --rapido` el ciclo dura menos de un minuto.

| Clase | Responsabilidad |
|---|---|
| `BreaksyStateMachine` | Estados, transiciones y temporizador. Ver [Máquina de estados](state-machine.md). |
| `BreaksyStateChangedEventArgs` | Argumentos del evento `StateChanged` (`OldState`, `NewState`). |
| `SettingsService` | Preferencias del usuario y su persistencia en `settings.json`. Notifica cambios con `INotifyPropertyChanged` y guarda en cada cambio. |
| `SoundService` | Reproduce los sonidos de cada evento y la alarma según el estado y el tiempo (en `core/`). |
| `CharacterImageService` | Elige la imagen del estado actual. |
| `AssetPaths` | Resuelve archivos entre la carpeta del usuario y la de serie. |
| `KeyboardHookService` | Instala, retira y usa el hook de teclado. Ver [Niveles de interrupción](interruption-levels.md#bloqueo-de-teclado). |
| `KeyboardKeyEventArgs` | Argumentos del evento `KeyPressed` del hook. |
| `LocalizationService` | Textos traducidos de `assets/lang/*.json`. |
| `TrayIconService` | Icono y menú de la bandeja; notificaciones. |
| `UpdateService` | Búsqueda, descarga e instalación de actualizaciones con Velopack. |
| `StartupService` | Arranque con Windows (clave `Run` del registro del usuario). |
| `LogService` | Registro en memoria con marca de tiempo. |

### ViewModels (`src/ViewModels/`)

| Clase | Vista | Responsabilidad |
|---|---|---|
| `MainViewModel` | `MainWindow`, `CharacterContextMenu` | Imagen, textos de estado y tiempo, comandos del personaje. Contiene también `RelayCommand`. |
| `BlockViewModel` | `BlockWindow` | Comandos **Descansar** y **+5 minutos**. |
| `SettingsViewModel` | `SettingsWindow` | Opciones de las pestañas General y Aplicación; agrupa los otros dos ViewModels de la configuración. |
| `TestMenuViewModel` | `SettingsWindow` | Duraciones (pestaña Aplicación) y forzar estado (pestaña Desarrollador). |
| `CharacterEditorViewModel` | `CharacterEditorView` | Editor de personaje: listas de imágenes y sonidos por estado, silencio individual de cada evento, restablecer valores. Define también `ObservableBase`. |

## Flujo de eventos

```mermaid
flowchart LR
    User([Usuario]) -->|clic / menú| MVM[MainViewModel]
    User -->|Descansar / +5 min| BVM[BlockViewModel]
    MVM --> SM[BreaksyStateMachine]
    BVM --> SM
    SM -- StateChanged / Tick --> MVM
    SM -- StateChanged / Tick --> VS[SoundService]
    SM -- StateChanged --> MW[MainWindow]
    SM -- StateChanged --> BVM
    MW --> KH[KeyboardHookService]
    MW --> Win[BlockWindow / TimeUpWindow]
    Settings[SettingsService] -- PropertyChanged --> MVM
    Settings -- PropertyChanged --> VS
    Settings -- PropertyChanged --> MW
```

- La máquina de estados es la **única fuente de verdad** del ciclo. Nadie más cambia el estado: los ViewModels llaman a sus métodos públicos y reaccionan a sus eventos.
- `SettingsService` es la fuente de verdad de las preferencias. Los cambios hechos en la configuración se propagan por `PropertyChanged` y se guardan en disco automáticamente.
- Todo ocurre en el hilo de la interfaz (los temporizadores son `DispatcherTimer`; el de la máquina de estados le llega a través de `ICountdownTimer`). Las excepciones son el `FileSystemWatcher` de `MainViewModel` y `LogService.EntryAdded`, que pueden llegar desde otros hilos y se pasan al `Dispatcher`.

## Ventanas

| Ventana | Cuándo existe | Características |
|---|---|---|
| `MainWindow` | Siempre | El personaje. Sin bordes, transparente, *topmost*, esquina inferior derecha. Clic izquierdo: acción principal; clic derecho: `CharacterContextMenu`. |
| `BlockWindow` | `Warning`, `SeriousWarning`, `Blocked1`, `Blocked2` | Botones **Descansar** y **+5 minutos**, encima del personaje. No roba el foco. |
| `TimeUpWindow` | `Blocked1`, `Blocked2` en nivel Estricto | Advertencia centrada, sin botones. |
| `SettingsWindow` | Bajo demanda | No modal, instancia única, sin propietario (si tuviera `Owner` quedaría siempre por encima del personaje). Cuatro pestañas: General, Aplicación, Personalización, Desarrollador. |
| `DebugConsoleWindow` | Botón **Abrir** de Configuración → Desarrollador → Consola de depuración | Muestra el historial de `LogService` con filtros por origen y por errores. Instancia única: pulsar **Abrir** otra vez la trae al frente. |

`PathToImageConverter` carga las imágenes en memoria (sin dejar el archivo abierto) para que el editor pueda borrar o sustituir un archivo mientras se está mostrando. `LocExtension` es la extensión de marcado `{local:Loc clave}` que traduce textos en XAML y los actualiza al cambiar de idioma.

## Configuración persistente

| Dato | Dónde | Quién lo gestiona |
|---|---|---|
| Preferencias | `%AppData%\Breaksy\settings.json` | `SettingsService` |
| Personalización | `%AppData%\Breaksy\assets\` | `AssetPaths`, editor de personaje |
| Arranque con Windows | `HKCU\Software\Microsoft\Windows\CurrentVersion\Run`, valor `Breaksy` | `StartupService` |

Campos de `settings.json`:

| Campo | Tipo | Por defecto | Descripción |
|---|---|---|---|
| `Language` | `string` | `"en"` | Idioma de la interfaz (`en`, `es`). |
| `Theme` | `int` | `0` (`System`) | Tema de color: `System`, `Light` o `Dark`. Se guarda como número. |
| `IsSoundMuted` | `bool` | `false` | Todos los sonidos silenciados (en la interfaz se muestra invertido: **Reproducir sonidos**). |
| `ShowState` | `bool` | `true` | Mostrar el estado bajo el personaje. |
| `ShowTimer` | `bool` | `true` | Mostrar el tiempo restante bajo el personaje. |
| `InterruptionLevel` | `int` | `1` (`Intermediate`) | Nivel de interrupción. Se guarda como número. |
| `AwakenMinutes` | `int` | `20` | Duración del trabajo (mínimo 1). |
| `WarningMinutes` | `int` | `1` | Duración de cada aviso (mínimo 1). |
| `SleepSeconds` | `int` | `40` | Duración del descanso (mínimo 1). |
| `MutedAudio` | `string[]` | `[]` | Eventos silenciados individualmente. |

Reglas:

- **No renombres campos**: los usuarios perderían su configuración. `PersistedSettings` es el contrato con el disco.
- Un archivo corrupto se ignora (se registra el error) y se sobrescribe en el siguiente guardado.
- `IsKeyboardBlockAvailable` vive en `SettingsService` para que la interfaz pueda reaccionar, pero no es una preferencia y no se guarda.
- El arranque con Windows no está en `settings.json` porque el instalador de Velopack también lo gestiona y ambos deben usar la misma entrada del registro.

## Resolución de assets

Hay dos raíces:

| Raíz | Ruta | Contenido |
|---|---|---|
| Usuario (`AssetPaths.UserRoot`) | `%AppData%\Breaksy\assets\` | Personalización. No se toca al actualizar. |
| Serie (`AssetPaths.BundledRoot`) | `<carpeta del ejecutable>\assets\` | Copia de `assets/` del repositorio. Se sustituye en cada actualización. |

`AssetPaths.FindFiles(relativeDir, pattern, filter)` devuelve los archivos de la carpeta del usuario **si hay alguno válido**; si no, los de serie. No mezcla nunca ambas raíces, para que personalizar un estado sustituya por completo a los originales. Las reglas concretas de imágenes y audio (incluidos los *fallback*) están en [Máquina de estados](state-machine.md#cómo-se-elige-el-archivo).

`AssetPaths.EnsureUserFolders()` crea la estructura vacía de la carpeta del usuario cuando se pulsa **Abrir carpeta**. La lista de carpetas está en `CustomizableFolders`.

Contenido de serie de `assets/`:

```
assets/
├── audio/
│   └── system/                # wakeup_alarm.wav (único sonido de serie), fallback.mp3 (opción de desarrollador)
├── character/fallback/        # <estado>.png: imagen por defecto de cada estado
├── icon/                      # icon.ico (aplicación y bandeja), icon.svg
└── lang/                      # en.json, es.json
```

## Localización

- `LocalizationService` carga `lang/<idioma>.json` con `AssetPaths.FindFiles`, así que un archivo de idioma del usuario sustituye al de serie.
- El inglés es el idioma por defecto y el de reserva: si falta una clave en el idioma actual, se usa la inglesa; si falta también, se devuelve la propia clave.
- Los idiomas disponibles están fijados en `LocalizationService.Languages`.
- Para refrescar textos generados por código al cambiar de idioma se usa `LocalizationService.Subscribe(owner, handler)`, que guarda una referencia débil al propietario.
- Algunos mensajes de error en `App.xaml.cs` y `SettingsViewModel` aún están escritos directamente en español en el código.

## Registro y errores

- `LogService.Log(mensaje)` añade una línea con marca de tiempo a un búfer en memoria de 1000 entradas y a la salida de depuración. Por convención, cada línea empieza por el nombre de la clase entre corchetes (`[SoundService] ...`), los mensajes se escriben en inglés y los fallos contienen la palabra `ERROR` (el filtro **Errores** de la consola la busca).
- No se escribe ningún archivo de log.
- `App` captura las excepciones no controladas del hilo de la interfaz, las registra y muestra un mensaje sin cerrar la aplicación. Las de otros hilos solo se registran antes de que el proceso termine.

## Actualizaciones

`UpdateService` usa `UpdateManager` de Velopack con `GithubSource` apuntando al repositorio público. Solo funciona si la aplicación se instaló con Velopack (`IsInstalled`). El proceso de publicación está en [Desarrollo local](local-development.md#publicar-una-versión).

## Dónde tocar para...

| Quiero... | Archivos |
|---|---|
| Cambiar una duración por defecto | `BreaksyStateMachine` y `SettingsService` (`PersistedSettings` y el campo privado). |
| Añadir un estado | `BreaksyState`, `BreaksyStateMachine`, `CharacterImageService.GetStateKey`, `AssetPaths.CustomizableFolders`, `CharacterEditorViewModel`, `assets/lang/*.json` (`state.*`), `assets/character/fallback/`. |
| Añadir un evento de audio | `SoundService`, `AssetPaths.CustomizableFolders`, `CharacterEditorViewModel`, `assets/lang/*.json` (`event.*`). |
| Añadir una opción de configuración | `SettingsService` (propiedad y `PersistedSettings`), `SettingsViewModel`, `SettingsWindow.xaml`, `assets/lang/*.json`. |
| Cambiar qué hace un nivel de interrupción | `MainWindow.OnStateChanged`. Ver [Niveles de interrupción](interruption-levels.md). |
| Cambiar textos | `assets/lang/en.json` y `assets/lang/es.json`. |
| Cambiar el menú del personaje | `CharacterContextMenu.xaml` y `MainViewModel`. |
| Cambiar el menú de la bandeja | `TrayIconService`. |
