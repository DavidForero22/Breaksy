# Prototipo de Breaksy para Linux

Programa desechable para responder a tres preguntas antes de reescribir la interfaz. No es Breaksy: no
tiene ajustes ni packs y no toca tu personalización. No forma parte de `Breaksy.sln`.

## Generar el paquete (desde Windows)

```powershell
dotnet publish prototype/linux -c Release -r linux-x64 --self-contained true -o publish/breaksy-proto
```

## Arrancar en Ubuntu

Copia `breaksy-proto-linux-x64.tar.gz` a la máquina virtual y, en la carpeta donde quede:

```bash
mkdir breaksy-proto && tar xzf breaksy-proto-linux-x64.tar.gz -C breaksy-proto
cd breaksy-proto && ./breaksy-proto
```

Si falla por `libICE.so.6` o `libSM.so.6`: `sudo apt install libice6 libsm6`.

## Qué probar

1. **Personaje:** ¿está abajo a la derecha, sin borde y con fondo transparente? Abre otra ventana
   maximizada: ¿sigue encima?
2. **Bandeja y sonido:** ¿aparece el icono arriba? Desde su menú, "Probar el sonido".
3. **Teclado:** menú, "Probar la pantalla de descanso". Mientras dure, prueba a escribir, Alt+Tab, la
   tecla Super, Alt+F4 y Ctrl+Alt+flechas. Anota cuáles te sacan de la pantalla.
4. **Ciclo:** clic en el personaje. A los 15 segundos debe salir la pantalla de descanso.

La pantalla de descanso se cierra sola a los 30 segundos y tiene el botón "Salir de la prueba".

### Segunda pasada en GNOME con Wayland

GNOME ignora la petición de retener sus atajos salvo que se active este ajuste. Repite el punto 3 con él:

```bash
gsettings set org.gnome.mutter.wayland xwayland-allow-grabs true
```

Para dejarlo como estaba:

```bash
gsettings reset org.gnome.mutter.wayland xwayland-allow-grabs
```

## Resultado

Todo queda en `prototype.log`, junto al programa: tipo de sesión, posición pedida, teclas recibidas y
veces que se perdió el foco.
