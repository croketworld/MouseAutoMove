<h1 align="center">MouseAutoMove</h1>

<p align="center"><b><a href="#es">Español</a> · <a href="#en">English</a></b></p>

---

<a id="es"></a>

## Español

MouseAutoMove mueve un poco el ratón cada dos segundos en Windows, y para solo cuando lo usas. Tiene una ventana pequeña y un programa de consola.

![Ventana de MouseAutoMove](docs/images/ventana-es.png)

[Funciones](#es-funciones) · [Instalación](#es-instalacion) · [Ventana](#es-ventana) · [Consola](#es-consola) · [Compilar y probar](#es-compilar) · [Licencia](#es-licencia)

<a id="es-funciones"></a>

### Funciones

- **Movimiento mínimo:** un píxel cada dos segundos, sin salir de la pantalla principal.
- **No estorba:** para a la cuarta vez que mueves el ratón.
- **Para al volver a la ventana**, si marcas la casilla.
- **Te dice** cuándo empezó y por qué paró.
- **Español e inglés**, en la ventana y en la consola.

<a id="es-instalacion"></a>

### Instalación

Todavía no hay descargas: se compila desde el código. Necesitas Windows, el [SDK de .NET 11](https://dotnet.microsoft.com/download) y Git.

```bash
git clone https://github.com/croketworld/MouseAutoMove.git
cd MouseAutoMove
dotnet run --project MouseAutoMove --configuration Release
```

Para usarlo también en la consola:

```bash
dotnet pack MouseAutoMove.CLI --configuration Release --output artifacts
dotnet tool install --global CroketWorld.MouseAutoMove --add-source artifacts
```

<a id="es-ventana"></a>

### Ventana

Pulsa **Empezar** o la tecla Intro. Para terminar, pulsa **Parar**, vuelve a pulsar Intro o usa el ratón con normalidad. La ventana queda siempre encima de las demás.

La guía está en PDF: [español](docs/MouseAutoMove-manual-es.pdf) · [inglés](docs/MouseAutoMove-manual-en.pdf).

<a id="es-consola"></a>

### Consola

`mouseautomove` abre un menú. También puedes usar opciones:

| Opción | Para qué sirve |
| --- | --- |
| `--start` | Empezar a mover el ratón. Se para con Ctrl+C |
| `--silent` | Con `--start`, mostrar solo los errores |
| `--log ARCHIVO` | Añadir a un archivo cuándo empieza y por qué para |
| `--lang es` o `en` | Idioma del programa |
| `--menu` | Abrir el menú |
| `--support` | Abrir la página para informar de un problema |
| `--version`, `--help` | Mostrar la versión o la ayuda |

El programa termina con 0 si todo va bien, con 1 si hay un problema y con 2 si una opción no es correcta.

<a id="es-compilar"></a>

### Compilar y probar

```bash
dotnet build MouseAutoMove.slnx --configuration Release
dotnet test MouseAutoMove.Tests --configuration Release
```

`MouseAutoMove.Window.Tests` abre la ventana mientras dura, pero usa un ratón simulado. Las pruebas con ratón, navegador y escala de verdad solo funcionan con `MOUSEAUTOMOVE_REAL=1`: úsalas en un Windows desechable. GitHub las pasa en cada cambio.

| Carpeta | Contenido |
| --- | --- |
| `MouseAutoMove.Core` | Biblioteca que mueve el ratón |
| `MouseAutoMove` | Ventana |
| `MouseAutoMove.CLI` | Programa de consola |
| `MouseAutoMove.Tests`, `MouseAutoMove.Window.Tests` | Pruebas |

<a id="es-licencia"></a>

### Créditos y licencia

Creado por [CroketWorld](https://croket.tech). Licencia MIT: consulta [LICENSE](LICENSE).

---

<a id="en"></a>

## English

MouseAutoMove moves the mouse a little every two seconds on Windows, and stops by itself when you use it. It has a small window and a console program.

![MouseAutoMove window](docs/images/window-en.png)

[Features](#en-features) · [Installation](#en-installation) · [Window](#en-window) · [Console](#en-console) · [Building and testing](#en-building) · [Licence](#en-licence)

<a id="en-features"></a>

### Features

- **The smallest movement:** one pixel every two seconds, without leaving the main screen.
- **It does not get in the way:** it stops the fourth time that you move the mouse.
- **It stops when the mouse comes back to the window**, if you tick the box.
- **It tells you** when it started and why it stopped.
- **Spanish and English**, in the window and in the console.

<a id="en-installation"></a>

### Installation

There are no downloads yet: you build it from the code. You need Windows, the [.NET 11 SDK](https://dotnet.microsoft.com/download) and Git.

```bash
git clone https://github.com/croketworld/MouseAutoMove.git
cd MouseAutoMove
dotnet run --project MouseAutoMove --configuration Release
```

To use it in the console too:

```bash
dotnet pack MouseAutoMove.CLI --configuration Release --output artifacts
dotnet tool install --global CroketWorld.MouseAutoMove --add-source artifacts
```

<a id="en-window"></a>

### Window

Press **Start** or the Enter key. To finish, press **Stop**, press Enter again or simply use the mouse. The window always stays on top of the others.

The guide is a PDF: [English](docs/MouseAutoMove-manual-en.pdf) · [Spanish](docs/MouseAutoMove-manual-es.pdf).

<a id="en-console"></a>

### Console

`mouseautomove` opens a menu. You can also use options:

| Option | What it does |
| --- | --- |
| `--start` | Start moving the mouse. Ctrl+C stops it |
| `--silent` | With `--start`, only show errors |
| `--log FILE` | Add to a file when it starts and why it stops |
| `--lang es` or `en` | Language of the program |
| `--menu` | Open the menu |
| `--support` | Open the page to report a problem |
| `--version`, `--help` | Show the version or the help |

The program ends with 0 if all goes well, 1 if there is a problem and 2 if an option is wrong.

<a id="en-building"></a>

### Building and testing

```bash
dotnet build MouseAutoMove.slnx --configuration Release
dotnet test MouseAutoMove.Tests --configuration Release
```

`MouseAutoMove.Window.Tests` opens the window while it runs, but uses a simulated mouse. The tests with the real mouse, browser and scale only work with `MOUSEAUTOMOVE_REAL=1`: use them in a Windows that you can throw away. GitHub runs them in every change.

| Folder | Contents |
| --- | --- |
| `MouseAutoMove.Core` | Library that moves the mouse |
| `MouseAutoMove` | Window |
| `MouseAutoMove.CLI` | Console program |
| `MouseAutoMove.Tests`, `MouseAutoMove.Window.Tests` | Tests |

<a id="en-licence"></a>

### Credits and licence

Created by [CroketWorld](https://croket.tech). MIT licence: see [LICENSE](LICENSE).
