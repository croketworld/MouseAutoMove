---
title: MouseAutoMove
subtitle: Manual de usuario · versión 0.0.1
lang: es-ES
---

# Qué hace

MouseAutoMove mueve el ratón un píxel cada dos segundos, sin salir de la pantalla principal, y para solo cuando lo usas. Funciona en Windows, con una ventana pequeña o desde la consola.

# Instalar

Necesitas Windows, el [SDK de .NET 11](https://dotnet.microsoft.com/download/dotnet/11.0) y [Git](https://git-scm.com/downloads). Abre una consola y escribe:

```
git clone https://github.com/croketworld/MouseAutoMove.git
cd MouseAutoMove
dotnet run --project MouseAutoMove --configuration Release
```

Se abre la ventana. Si también quieres usarlo en la consola:

```
dotnet pack MouseAutoMove.CLI --configuration Release --output artifacts
dotnet tool install --global CroketWorld.MouseAutoMove --add-source artifacts
```

Para comprobarlo, escribe `mouseautomove --version`.

# Usar la ventana

![Ventana de MouseAutoMove](../images/ventana-es.png)

1. Pulsa **Empezar** o la tecla **Intro**. El botón cambia a **Parar** y arriba aparece la hora a la que empezó.
2. Deja el ratón quieto. La ventana se queda encima de las demás.
3. Para terminar, pulsa **Parar** o **Intro**, o usa el ratón con normalidad: a la cuarta vez que lo mueves, para solo.

![Ventana mientras mueve el ratón](../images/en-marcha-es.png)

Cuando para, la ventana te dice por qué. Si la cierras, también para.

- **Parar cuando el ratón vuelva a esta ventana:** si marcas esta casilla, basta con llevar el ratón a la ventana.
- **Idioma:** español o inglés. Cambia en el momento.

# Usar la consola

| Quiero… | Escribo… |
| --- | --- |
| Empezar | `mouseautomove --start` |
| Parar | Pulsa **Ctrl+C** o usa el ratón |
| Empezar sin mensajes | `mouseautomove --start --silent` |
| Apuntar cuándo empieza y por qué para | `mouseautomove --start --log registro.txt` |
| Usarlo en inglés | `mouseautomove --lang en` |
| Ver todas las opciones | `mouseautomove --help` |

## Con el menú

Si escribes solo `mouseautomove`, se abre un menú. Escribe el número de la opción y pulsa Intro.

![Menú de MouseAutoMove](../images/menu-es.png)

# Si algo no va bien

| Qué pasa | Qué puedes hacer |
| --- | --- |
| Para enseguida | Algo mueve el ratón. Comprueba que no se mueve la mesa ni lo usa otro programa. |
| Para al acercar el ratón a la ventana | Quita la marca de la casilla. |
| Dice que no hay pantalla | Desbloquea el equipo o vuelve a conectar el escritorio remoto. |
| La consola no encuentra `mouseautomove` | Cierra la consola y abre otra. |
| Es otra cosa | Pulsa **Informar de un problema**, o escribe `mouseautomove --support`. |

# Desinstalar

```
dotnet tool uninstall --global CroketWorld.MouseAutoMove
```

La ventana no instala nada: basta con borrar la carpeta `MouseAutoMove`.
