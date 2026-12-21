# Desarrollo local

[⬅️ Volver al README](../../README.es.md)

🌐 [English](../en/local-development.md) | **Español**

Todo lo necesario para compilar, ejecutar, depurar y publicar Breaksy por tu cuenta.

## Índice

- [Requisitos](#requisitos)
- [Obtener el código](#obtener-el-código)
- [Compilar](#compilar)
- [Ejecutar](#ejecutar)
- [Depurar](#depurar)
- [Datos locales que usa la aplicación](#datos-locales-que-usa-la-aplicación)
- [Generar una build independiente](#generar-una-build-independiente)
- [Generar el instalador](#generar-el-instalador)
- [Publicar una versión](#publicar-una-versión)
- [Cómo se actualiza la aplicación instalada](#cómo-se-actualiza-la-aplicación-instalada)
- [Añadir o modificar assets de serie](#añadir-o-modificar-assets-de-serie)
- [Añadir o modificar textos de la interfaz](#añadir-o-modificar-textos-de-la-interfaz)
- [Convenciones del proyecto](#convenciones-del-proyecto)
- [Resolución de problemas](#resolución-de-problemas)

## Requisitos

| Herramienta | Para qué | Obligatoria |
|---|---|---|
| Windows 10 u 11 | La aplicación usa WPF, WinForms y `user32.dll`. | Sí |
| [SDK de .NET 10](https://dotnet.microsoft.com/download/dotnet/10.0) | Compilar y ejecutar. | Sí |
| Git | Clonar el repositorio. | Sí |
| Visual Studio 2026 con *Desarrollo de escritorio de .NET*, o JetBrains Rider | Depurar con interfaz gráfica y diseñador XAML. | No |
| [GitHub CLI](https://cli.github.com) (`gh`) | Publicar versiones en GitHub Releases. | Solo para publicar |
| PowerShell 5.1+ | Ejecutar `scripts/release.ps1`. | Solo para instalador/publicar |

La herramienta `vpk` de [Velopack](https://velopack.io) no se instala a mano: está declarada como herramienta local en `.config/dotnet-tools.json` y el script de publicación la restaura.

Comprueba el SDK con:

```powershell
dotnet --list-sdks
```

## Obtener el código

```powershell
git clone https://github.com/DavidForero22/Breaksy.git
```

```powershell
cd Breaksy
```

La rama principal es `master`.

## Compilar

Desde la raíz del repositorio:

```powershell
dotnet build Breaksy.sln
```

En modo Release:

```powershell
dotnet build Breaksy.sln -c Release
```

El ejecutable queda en `src/bin/<Configuración>/net10.0-windows/Breaksy.exe`. La compilación copia junto a él:

- La carpeta `assets/` completa (regla `Content` de `src/Breaksy.csproj`).
- El PDF `docs/Guía de Personalización Breaksy.pdf`, que abre el botón **Abrir guía (PDF)** de la configuración.

## Ejecutar

Con la CLI de .NET:

```powershell
dotnet run --project src/Breaksy.csproj
```

O el ejecutable ya compilado:

```powershell
.\src\bin\Debug\net10.0-windows\Breaksy.exe
```

Desde Visual Studio o Rider, abre `Breaksy.sln` y pulsa **F5** (con depuración) o **Ctrl+F5** (sin depuración).

> Al ejecutar desde el código, la comprobación de actualizaciones está desactivada (solo funciona en la versión instalada con Velopack) y la versión aparece como *desarrollo*.

## Depurar

### Acortar los tiempos

No hace falta esperar 20 minutos para llegar a un bloqueo:

- **Configuración → Aplicación → Duraciones**: cambia los minutos de trabajo, los minutos de aviso y los segundos de descanso. Se guardan en `settings.json`, así que recuerda restaurarlos (20 min / 1 min / 40 s).
- **Configuración → Desarrollador → Forzar estado**: salta directamente a cualquier estado. Ignora las reglas de transición normales (ver [Máquina de estados](state-machine.md#forzar-un-estado)).

> Si fuerzas `Blocked1`, `Blocked2` o `Sleeping` con el nivel Intermedio o Estricto, **el teclado se bloquea de verdad**, también el del depurador. Sal con el botón **Descansar** usando el ratón, o baja el nivel a **Ligero** antes de probar.

### Registro

`LogService` guarda en memoria las últimas 1000 líneas y las escribe también en la salida de depuración (`System.Diagnostics.Debug`). Para verlas:

- **Configuración → Desarrollador → Consola de depuración → Abrir**: ventana con el historial completo, filtros por origen y por errores, y copia de las líneas seleccionadas (Ctrl+C) o de todas.
- La ventana **Salida** de Visual Studio/Rider mientras depuras.

No se escribe ningún archivo de log en disco.

### Bloqueo de teclado mientras depuras

El hook de teclado se ejecuta en el hilo de la interfaz. Si detienes la ejecución en un *breakpoint* mientras el teclado está bloqueado, Windows puede retirar el hook al superar su tiempo de espera, o el sistema puede notar lentitud en el teclado. Evita poner *breakpoints* en `KeyboardHookService.HookCallback` y usa el nivel **Ligero** cuando depures los bloqueos paso a paso.

## Datos locales que usa la aplicación

| Ruta | Contenido | Cómo reiniciarlo |
|---|---|---|
| `%AppData%\Breaksy\settings.json` | Preferencias del usuario (idioma, nivel, duraciones, silencios...). | Borrar el archivo con la app cerrada. |
| `%AppData%\Breaksy\assets\` | Imágenes, audios y textos personalizados por el usuario. | Borrar la carpeta, o **Valores por defecto** en el editor de personaje. |
| `HKCU\Software\Microsoft\Windows\CurrentVersion\Run`, valor `Breaksy` | Arranque con Windows. | Desactivar **Iniciar con Windows** en la configuración. |
| `%LocalAppData%\Breaksy\` | Instalación de Velopack (solo en la versión instalada). | Desinstalar desde **Configuración de Windows → Aplicaciones**. |

Estas rutas son compartidas entre la versión de desarrollo y la instalada: si tienes ambas en el mismo equipo, comparten ajustes y personalización.

## Generar una build independiente

Para obtener una carpeta que funcione en otro equipo sin tener .NET instalado:

```powershell
dotnet publish src/Breaksy.csproj -c Release -r win-x64 --self-contained true -o publish
```

El resultado queda en `publish/` (ignorada por Git). Basta con copiar la carpeta y ejecutar `Breaksy.exe`. Esta build no se actualiza sola; para eso usa el instalador.

## Generar el instalador

```powershell
powershell -ExecutionPolicy Bypass -File ./scripts/release.ps1
```

Por defecto usa la versión de `<Version>` en `src/Breaksy.csproj`. Para indicar otra:

```powershell
powershell -ExecutionPolicy Bypass -File ./scripts/release.ps1 -Version 0.3.0
```

El script:

1. Restaura `vpk` (`dotnet tool restore`).
2. Publica la app *self-contained* para `win-x64` en `publish/`.
3. Descarga la última release de GitHub para generar actualizaciones *delta* (si no hay ninguna, continúa sin deltas).
4. Empaqueta con `vpk pack` en `Releases/`.
5. Comprime el instalador en `Breaksy-win-Setup.zip`.
6. Genera el AppImage de Linux en `Releases/linux/` con `scripts/package-linux.ps1` (Velopack lo compila desde Windows).

Resultado en `Releases/` (ignorada por Git):

| Archivo | Uso |
|---|---|
| `Breaksy-win-Setup.exe` / `Breaksy-win-Setup.zip` | Instalador (crea accesos directos en el escritorio y el menú Inicio). |
| `Breaksy-win-Portable.zip` | Versión portable, sin instalación. |
| `linux/Breaksy.AppImage` | Versión de Linux (x86-64). |
| `*.nupkg`, `releases.*.json`, `RELEASES*` | Paquetes y metadatos del sistema de actualizaciones. |

## Publicar una versión

1. Sube `<Version>` en `src/Breaksy.csproj` siguiendo [SemVer](https://semver.org/lang/es/) (`0.2.0` → `0.2.1` para correcciones, `0.3.0` para funcionalidades nuevas).
2. Añade la versión, la fecha y la lista de cambios a `version.json`. Este archivo no lo usa la aplicación: es el historial de versiones que consumirá la web pública del proyecto.
3. Haz commit y push de los cambios a `master`.
4. Inicia sesión en GitHub CLI si no lo has hecho:

   ```powershell
   gh auth login
   ```

5. Genera y publica:

   ```powershell
   powershell -ExecutionPolicy Bypass -File ./scripts/release.ps1 -Upload
   ```

Con `-Upload`, además de lo anterior, el script:

- Crea la release `vX.Y.Z` en GitHub con los paquetes de Velopack (`vpk upload github`).
- Añade a la misma release el AppImage y sus actualizaciones (canal `linux`). Los enlaces de descarga de Linux apuntan a la última release, así que todas deben llevarlo.
- Sube `Breaksy-win-Setup.zip` y elimina el `.exe` suelto de la release.
- Añade como notas de la release el contenido de `scripts/release-notes.md`, sustituyendo `{{VERSION}}`.

El token se toma de la variable de entorno `GITHUB_TOKEN` si existe (útil en CI); si no, de `gh auth token`.

> Las instalaciones existentes detectan la nueva versión en cuanto se publica la release. Prueba el instalador en local antes de usar `-Upload`.

El enlace de descarga del README apunta a `releases/latest/download/...`, así que no hay que cambiarlo en cada versión.

## Cómo se actualiza la aplicación instalada

- `Program.Main` ejecuta `VelopackApp.Build().Run()` antes que nada; gestiona los eventos de instalación, actualización y desinstalación. Al desinstalar, se elimina la entrada de arranque con Windows.
- `UpdateService` consulta GitHub Releases al arrancar y cada 6 horas, sin autenticación (el repositorio debe ser público).
- Si hay versión nueva, se muestra una notificación en la bandeja y la opción **Actualizar a la versión X** en su menú y en **Configuración → General**.
- Al instalar la actualización, la aplicación se reinicia (aunque esté en mitad de un bloqueo).

## Añadir o modificar assets de serie

Los archivos de `assets/` son los que se distribuyen con la aplicación. Se copian al compilar y se sustituyen por completo en cada actualización. La estructura y las reglas de prioridad están en [Arquitectura](architecture.md#resolución-de-assets) y la lista de carpetas por estado en [Máquina de estados](state-machine.md#imágenes-y-audios-por-estado).

- **Imagen por defecto de un estado**: `assets/character/fallback/<estado>.png`. Hoy no se incluyen imágenes de serie por estado, solo estas plantillas.
- **Audio de un evento**: `assets/audio/<estado>/<evento>/`. Ningún evento trae sonidos de serie: el único sonido incluido es `assets/audio/system/wakeup_alarm.wav`. `assets/audio/system/fallback.mp3` solo suena con **Configuración → Desarrollador → Habilitar sonido por defecto**, útil para comprobar cuándo se dispara cada evento.
- **Carpeta de audio nueva**: además de crearla, añádela a `SoundService`, a `AssetPaths.CustomizableFolders` y al editor (`CharacterEditorViewModel`).

## Añadir o modificar textos de la interfaz

Los textos están en `assets/lang/en.json` y `assets/lang/es.json`. El XAML los usa con `{local:Loc clave}` y el código con `LocalizationService.Get("clave")` o `LocalizationService.Format("clave", args)`.

- Añade cada clave nueva **en los dos archivos**. Si falta en un idioma se muestra la inglesa, y si falta también ahí, la propia clave.
- Para añadir un idioma nuevo, crea `assets/lang/<código>.json` y regístralo en `LocalizationService.Languages`.

## Convenciones del proyecto

| Elemento | Idioma | Notas |
|---|---|---|
| Mensajes de commit | Español | Prefijos tipo *Conventional Commits*: `feat:`, `fix:`, `refactor:`, `docs:`. Ej.: `feat: Agregar soporte multi-idioma`. |
| Comentarios del código | Preferiblemente inglés | |
| `README.md` | Inglés | `README.es.md` es la versión en español. |
| Documentación adicional | `docs/en/` y `docs/es/` | Mismo nombre de archivo en ambas carpetas, en inglés y en *kebab-case*. |

Cada documento empieza con un enlace de vuelta al README (salvo el propio README), debajo el selector de idioma y un índice.

## Resolución de problemas

**`dotnet` no encuentra el SDK o compila con otra versión.**
Instala el SDK de .NET 10 y comprueba la lista con `dotnet --list-sdks`.

**`release.ps1` no se puede ejecutar por la directiva de ejecución.**
Lánzalo con `powershell -ExecutionPolicy Bypass -File ...` como en los ejemplos.

**`vpk pack` falla.**
El script borra `Releases/` antes de empaquetar; si falla igualmente, cierra cualquier `Breaksy.exe` que se esté ejecutando desde `publish/` y vuelve a intentarlo.

**`-Upload` falla con "No hay sesión en GitHub CLI".**
Ejecuta `gh auth login`, o define `GITHUB_TOKEN` con un token con permisos de escritura en el repositorio.

**El teclado se ha quedado bloqueado.**
Pulsa **Descansar** con el ratón. Si la aplicación no responde, pulsa `Ctrl + Alt + Supr` (Windows no permite bloquearlo), abre el Administrador de tareas y finaliza `Breaksy.exe`: al terminar el proceso, Windows retira el hook.

**El teclado no se bloquea con Visual Studio en primer plano.**
Si Visual Studio se ejecuta como administrador, Windows impide que un proceso sin elevar intercepte sus pulsaciones. Ejecuta Breaksy también como administrador o prueba con otra ventana en primer plano.
