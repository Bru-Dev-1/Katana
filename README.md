# Katana

Fondos animados para Windows 11: la lluvia de Matrix o tus propios vídeos, en el escritorio, en el salvapantallas y, como imagen fija, en la pantalla de bloqueo.

Durante mucho tiempo usé un SW que hacía esto pero se cargaba la mitad de tu ram. Lo simplifiqué tanto como pude y armé sólo un par de temas.

Son unos pocos ficheros de C# y PowerShell. Se compila con lo que ya trae Windows, sin instalar nada.

| Matrix | OP |
|---|---|
| ![Matrix](captura.png) | [![OP](https://moewalls.com/wp-content/uploads/2024/07/luffy-gear-5-lightning-god-one-piece-thumb.jpg)](https://moewalls.com/anime/luffy-gear-5-lightning-god-one-piece-live-wallpaper/) |
| **OP Soft** | **Black Clover** |
| [![OP Soft](https://moewalls.com/wp-content/uploads/2023/12/going-merry-ship-one-thumb.jpg)](https://moewalls.com/anime/going-merry-ship-one-piece-live-wallpaper/) | [![Black Clover](https://moewalls.com/wp-content/uploads/2023/06/black-asta-demon-dweller-sword-black-clover-thumb.jpg)](https://moewalls.com/anime/black-asta-demon-dweller-sword-black-clover-live-wallpaper/) |

Las miniaturas de los temas son de sus autores y se cargan desde MoeWalls. La lista completa está en [TEMAS.md](TEMAS.md).

## Qué hace

- **Matrix**: dibujada por la gráfica, con color (también arcoíris), velocidad y densidad a elegir.
- **Temas**: cada carpeta dentro de `Videos` es un tema y sus vídeos van rotando al azar.
- **Varios monitores**: cada uno usa la versión del vídeo que le toca por resolución. Se pueden enchufar y quitar en marcha.
- **Vídeos nuevos**: se adaptan solos a las pantallas conectadas, a 30 fps y sin audio.
- **Pantalla de bloqueo**: sigue al fondo que haya puesto.
- **Se pausa** cuando no se ve el escritorio, al bloquear, con la pantalla apagada, con el ahorro de energía y, si se quiere, con batería.

## Instalar

En PowerShell, dentro de la carpeta:

```powershell
powershell -ExecutionPolicy Bypass -File .\compilar.ps1
```

```powershell
.\Katana.exe
```

Todo lo demás está en el icono de la bandeja. Para que arranque con Windows, crea un acceso directo a `Katana.exe` en la carpeta que abre `shell:startup`.

## Añadir vídeos

El repositorio no incluye ninguno; en [TEMAS.md](TEMAS.md) hay tres temas ya elegidos con sus enlaces. Crea una carpeta por tema y mete los tuyos (`.mp4`, `.m4v`, `.mov` o `.wmv`):

```
Videos\
    Mi tema\
        uno.mp4
        otro.mp4
```

Katana crea al lado las carpetas `1080p`, `1200p`... con las versiones para cada pantalla, y `bloqueo` con las imágenes. Al quitar un vídeo, lo suyo va a la papelera la siguiente vez que arranca.

## Salvapantallas

```powershell
powershell -ExecutionPolicy Bypass -File .\salvapantallas.ps1 -Minutos 5
```

Con `-Quitar` se desactiva.

## Limitaciones

- Probado solo en Windows 11 24H2 con gráfica Intel. En versiones anteriores el escritorio está montado de otra forma y es posible que no se enganche.
- La pantalla de bloqueo es una imagen fija; Windows no admite vídeo ahí.
- Los vídeos se recortan para llenar la pantalla; lo ideal es que sean 16:9.

## Licencia

[MIT](LICENSE) para el código. Los vídeos enlazados en TEMAS.md son de sus autores.
