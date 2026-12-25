<h1 align="center">MouseAutoMove</h1>

<p align="center"><b><a href="#es">Español</a> · <a href="#en">English</a></b></p>

---

<a id="es"></a>

## Español

MouseAutoMove quiere ser una aplicación que mueva el ratón sola en Windows.

> **Prototipo.** Todavía no funciona bien. Es mejor no ejecutarla en un equipo que estés usando, porque puede tomar el control del ratón.

[Qué hay hoy](#es-hoy) · [Qué falta](#es-falta) · [Requisitos y compilación](#es-compilar) · [Código](#es-codigo) · [Créditos y licencia](#es-licencia)

<a id="es-hoy"></a>

### Qué hay hoy

- Una ventana con un botón para empezar y parar.
- Una casilla para detener el movimiento al pasar por encima.
- Un primer código que calcula el movimiento.

<a id="es-falta"></a>

### Qué falta

- Corregir el movimiento, que acumula tareas sin parar mientras está en marcha.
- Decidir cómo será el comportamiento y la ventana.
- Pruebas automáticas y capturas de la aplicación.

<a id="es-compilar"></a>

### Requisitos y compilación

Necesitas Windows y el [SDK de .NET 10](https://dotnet.microsoft.com/download). No hay descargas: se compila desde el código.

```powershell
git clone https://github.com/croketworld/MouseAutoMove.git
cd MouseAutoMove
dotnet build MouseAutoMove.slnx --configuration Release
```

<a id="es-codigo"></a>

### Código

| Carpeta | Contenido |
| --- | --- |
| `MouseAutoMove` | Aplicación de ventana, en C# |

<a id="es-licencia"></a>

### Créditos y licencia

Creado por [CroketWorld](https://croket.tech). El repositorio no incluye una licencia. Puedes leer el código, pero no hay permiso escrito para reutilizarlo; si te interesa, pregunta antes.

---

<a id="en"></a>

## English

MouseAutoMove aims to be an app that moves the mouse by itself on Windows.

> **Prototype.** It does not work properly yet. It is best not to run it on a computer you are using, because it may take control of the mouse.

[What there is today](#en-today) · [What is missing](#en-missing) · [Requirements and building](#en-building) · [Code](#en-code) · [Credits and licence](#en-licence)

<a id="en-today"></a>

### What there is today

- A window with a button to start and stop.
- A tick box to stop the movement when the pointer passes over it.
- Some early code that works out the movement.

<a id="en-missing"></a>

### What is missing

- Fixing the movement, which keeps piling up tasks while it is running.
- Deciding on the behaviour and the window.
- Automated tests and screenshots of the app.

<a id="en-building"></a>

### Requirements and building

You need Windows and the [.NET 10 SDK](https://dotnet.microsoft.com/download). There are no downloads: you build it from the source code.

```powershell
git clone https://github.com/croketworld/MouseAutoMove.git
cd MouseAutoMove
dotnet build MouseAutoMove.slnx --configuration Release
```

<a id="en-code"></a>

### Code

| Folder | Contents |
| --- | --- |
| `MouseAutoMove` | Desktop app, in C# |

<a id="en-licence"></a>

### Credits and licence

Created by [CroketWorld](https://croket.tech). The repository does not include a licence. You can read the code, but there is no written permission to reuse it; if you are interested, ask first.
