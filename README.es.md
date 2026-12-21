# Breaksy

🌐 [English](README.md) | **Español**

Aplicación de escritorio para Windows (y para Linux, en pruebas) que te obliga a hacer descansos visuales periódicos mientras trabajas frente al ordenador. Un personaje vive en una esquina de la pantalla, cuenta el tiempo de trabajo y, cuando toca descansar, te avisa, se impacienta y, si lo ignoras, bloquea el teclado hasta que descansas.

## Índice

- [El problema](#el-problema)
- [La idea](#la-idea)
- [La regla 20-20-20 y por qué 40 segundos](#la-regla-20-20-20-y-por-qué-40-segundos)
- [Funcionalidades](#funcionalidades)
- [Descarga](#descarga)
- [Primeros pasos](#primeros-pasos)
- [Compilar desde el código fuente](#compilar-desde-el-código-fuente)
- [Stack técnico](#stack-técnico)
- [Estructura del proyecto](#estructura-del-proyecto)
- [Documentación técnica](#documentación-técnica)
- [Licencia](#licencia)

## El problema

Es fácil perder la noción del tiempo mientras se trabaja y encadenar varias horas seguidas frente a la pantalla sin descansar la vista. Los temporizadores manuales (móvil, alarmas sueltas) fallan porque dependen de la disciplina del usuario para volver a activarlos tras cada descanso, y ese hábito se abandona con facilidad.

## La idea

Un personaje (mascota) anclado en la esquina inferior derecha de la pantalla, siempre visible por encima del resto de ventanas. Mientras el temporizador corre, puedes ver su estado de un vistazo. Cuando se acaba el tiempo de trabajo, el personaje empieza a mostrar señales de impaciencia y, si lo ignoras, termina bloqueando el teclado hasta que decides conscientemente descansar o pedir una prórroga de 5 minutos.

Al elegir descansar, el personaje duerme durante 40 segundos con el teclado bloqueado. Al terminar, suena una alarma y el personaje espera a que hagas clic para empezar un nuevo ciclo, de modo que no se consume tiempo de trabajo si no estás delante del ordenador.

## La regla 20-20-20 y por qué 40 segundos

Breaksy se inspira en la regla **20-20-20**: cada 20 minutos de trabajo, mirar algo situado a 20 pies (unos 6 metros) durante 20 segundos.

Breaksy mantiene los 20 minutos de trabajo, pero el descanso por defecto es de **40 segundos**. En la práctica, los primeros segundos del descanso se pierden en apartar la vista de la pantalla, levantarse o buscar un punto lejano en el que fijarse; duplicar el tiempo garantiza que la vista descanse de verdad al menos los 20 segundos que recomienda la regla.

Las tres duraciones (trabajo, avisos y descanso) se pueden cambiar en **Configuración → Aplicación**.

## Funcionalidades

- **Personaje siempre visible** con su estado y el tiempo restante.
- **Avisos progresivos**: cambios de imagen y sonidos que suben de tono a medida que se acerca el bloqueo.
- **Tres niveles de interrupción**: *Ligero* (solo avisos), *Intermedio* (bloquea el teclado) y *Estricto* (bloquea el teclado y muestra una advertencia en el centro de la pantalla).
- **Una prórroga por ciclo** ("+5 minutos").
- **Personalización completa** de imágenes y sonidos (voces, efectos... lo que prefieras), desde un editor integrado o copiando archivos en una carpeta.
- **Interfaz en inglés y español**.
- **Icono en la bandeja del sistema** con acceso rápido a las acciones principales.
- **Inicio con Windows** opcional.
- **Actualizaciones automáticas** desde GitHub Releases.

## Descarga

**[⬇ Descargar Breaksy para Windows](https://github.com/DavidForero22/Breaksy/releases/latest/download/Breaksy-win-Setup.zip)** (última versión)

Descomprime el `.zip` y ejecuta `Breaksy-win-Setup.exe`. La aplicación se actualiza sola cuando se publica una versión nueva.

¿Prefieres no instalar nada? Descarga la [versión portable](https://github.com/DavidForero22/Breaksy/releases/latest/download/Breaksy-win-Portable.zip) (también se actualiza automáticamente).

> Windows puede mostrar *"Windows protegió su PC"* porque el instalador no está firmado: pulsa **Más información → Ejecutar de todas formas**.

### Linux (en pruebas)

**[⬇ Descargar el AppImage](https://github.com/DavidForero22/Breaksy/releases/latest/download/Breaksy.AppImage)** (x86-64)

No se instala: dale permiso de ejecución y ábrelo. Deja el archivo en una carpeta fija, porque el arranque automático y las actualizaciones usan ese archivo.

```bash
chmod +x Breaksy.AppImage
./Breaksy.AppImage
```

Si aparece un error sobre `libfuse.so.2`, instala FUSE 2 (en Ubuntu 24.04 o posterior, `sudo apt install libfuse2t64`).

La versión de Linux está probada solo en una máquina virtual de Ubuntu con GNOME, y se diferencia de la de Windows en esto:

- El nivel *Intermedio* funciona como el *Estricto*: el descanso tapa la pantalla.
- En *Estricto*, el descanso tapa toda la pantalla en lugar de mostrar una ventana en el centro.
- El bloqueo del teclado depende del escritorio, que puede no respetarlo.

Si algo falla, [abre una incidencia](https://github.com/DavidForero22/Breaksy/issues) indicando tu distribución y tu escritorio.

## Primeros pasos

1. Abre Breaksy: el personaje aparece en la esquina inferior derecha.
2. Haz **clic izquierdo** sobre él para empezar a contar el tiempo de trabajo.
3. Haz **clic derecho** para pausar, desactivar, abrir la configuración o cerrar la aplicación.

Para aprender a usarla con detalle, consulta la [Guía de usuario](docs/es/user-guide.md). Para cambiar las imágenes y los sonidos del personaje, consulta la [Guía de personalización](docs/es/customization-guide.md).

## Compilar desde el código fuente

Requisitos: Windows 10 u 11 y el [SDK de .NET 10](https://dotnet.microsoft.com/download/dotnet/10.0).

```powershell
dotnet run --project src/Breaksy.csproj
```

La guía de [Desarrollo local](docs/es/local-development.md) explica todos los comandos: compilar, depurar, generar el instalador y publicar una versión.

## Stack técnico

- **Lenguaje y framework**: C# sobre .NET 10 (LTS), interfaz con WPF. WinForms se usa únicamente para el icono de la bandeja del sistema.
- **Bloqueo de teclado**: hook global de bajo nivel de Windows (`WH_KEYBOARD_LL`) mediante P/Invoke; no requiere permisos de administrador.
- **Audio**: `MediaPlayer` de WPF (archivos `.mp3` y `.wav`).
- **Instalador y actualizaciones**: [Velopack](https://velopack.io), publicado en GitHub Releases.
- **Linux**: la app de `desktop/`, hecha con [Avalonia](https://avaloniaui.net), comparte la lógica (`core/`) con la de Windows.
- **Plataforma**: Windows 10 y 11; Linux x86-64 en pruebas.

## Estructura del proyecto

```
Breaksy/
├── .config/dotnet-tools.json   # Herramienta local vpk (Velopack)
├── assets/                     # Archivos de serie que se copian junto al ejecutable
│   ├── audio/system/           # Alarma de despertar y sonido por defecto
│   ├── character/fallback/     # Imagen por defecto de cada estado
│   ├── icon/                   # Icono de la aplicación
│   └── lang/                   # Textos de la interfaz (en.json, es.json)
├── docs/
│   ├── es/                     # Documentación en español
│   └── en/                     # Documentación en inglés
├── scripts/
│   ├── release.ps1             # Genera el instalador y el AppImage, y publica versiones
│   ├── package-linux.ps1       # Genera el AppImage de Linux
│   └── release-notes.md        # Plantilla de notas de cada release
├── core/                       # Lógica sin interfaz (Breaksy.Core)
│   ├── Models/                 # Enumeraciones: estados, niveles
│   └── Services/               # Máquina de estados, ajustes, packs, idiomas...
├── src/                        # Aplicación de Windows (WPF, Breaksy.csproj)
│   ├── Native/                 # Interop con la API de Windows
│   ├── Services/               # Audio, teclado, bandeja, actualizaciones...
│   ├── Themes/                 # Estilos de la interfaz
│   ├── ViewModels/             # Lógica de presentación (MVVM)
│   └── Views/                  # Ventanas y controles XAML
├── desktop/                    # Aplicación de Avalonia, la que se usa en Linux
├── Breaksy.sln
├── version.json                # Historial de versiones para la web pública
└── web/                        # Web pública (React + Vite, Bun, Vercel)
```

El detalle de cada pieza está en [Arquitectura](docs/es/architecture.md).

## Documentación técnica

| Documento | Contenido |
|---|---|
| [Desarrollo local](docs/es/local-development.md) | Requisitos, compilar, ejecutar, depurar, generar el instalador y publicar versiones. |
| [Arquitectura](docs/es/architecture.md) | Componentes, flujo de eventos, archivos de datos y resolución de assets. |
| [Máquina de estados](docs/es/state-machine.md) | Estados del personaje, transiciones, temporizadores, imágenes y sonidos de cada estado. |
| [Niveles de interrupción](docs/es/interruption-levels.md) | Qué hacen los niveles Ligero, Intermedio y Estricto y cómo se implementan. |

## Licencia

- **Código**: [GNU GPL 3.0](LICENSE). Si distribuyes una versión modificada, publica su código con la misma licencia y conserva la atribución descrita en [NOTICE](NOTICE).
- **Dibujos y sonidos**: [CC BY-SA 4.0](assets/LICENSE.md).
- **Tipografías**: SIL Open Font License (`src/Fonts/OFL-*.txt`).

Las contribuciones se aceptan bajo estas mismas licencias.
