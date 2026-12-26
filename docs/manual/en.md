---
title: MouseAutoMove
subtitle: User guide · version 0.0.1
lang: en-GB
---

# What it does

MouseAutoMove moves the mouse one pixel every two seconds, without leaving the main screen, and stops by itself when you use it. It works on Windows, with a small window or from the console.

# Install

You need Windows, the [.NET 11 SDK](https://dotnet.microsoft.com/download/dotnet/11.0) and [Git](https://git-scm.com/downloads). Open a console and type:

```
git clone https://github.com/croketworld/MouseAutoMove.git
cd MouseAutoMove
dotnet run --project MouseAutoMove --configuration Release
```

The window opens. If you also want to use it in the console:

```
dotnet pack MouseAutoMove.CLI --configuration Release --output artifacts
dotnet tool install --global CroketWorld.MouseAutoMove --add-source artifacts
```

To check it, type `mouseautomove --version`.

# Use the window

![The MouseAutoMove window](../images/window-en.png)

1. Press **Start** or the **Enter** key. The button changes to **Stop** and the time when it started appears at the top.
2. Leave the mouse still. The window stays on top of the others.
3. To finish, press **Stop** or **Enter**, or just use the mouse: the fourth time that you move it, it stops by itself.

![The window while it moves the mouse](../images/moving-en.png)

When it stops, the window tells you why. It also stops if you close the window.

- **Stop when the mouse comes back to this window:** if you tick this box, you only need to take the mouse to the window.
- **Language:** Spanish or English. It changes at once.

# Use the console

| I want to… | I type… |
| --- | --- |
| Start | `mouseautomove --start` |
| Stop | Press **Ctrl+C** or use the mouse |
| Start without messages | `mouseautomove --start --silent` |
| Note when it starts and why it stops | `mouseautomove --start --log log.txt` |
| Use it in Spanish | `mouseautomove --lang es` |
| See every option | `mouseautomove --help` |

## With the menu

If you type only `mouseautomove`, a menu opens. Type the number of the option and press Enter.

![The MouseAutoMove menu](../images/menu-en.png)

# If something goes wrong

| What happens | What you can do |
| --- | --- |
| It stops straight away | Something moves the mouse. Check that the desk is still and that no other program uses it. |
| It stops when the mouse gets near the window | Untick the box. |
| It says that there is no screen | Unlock the computer or connect the remote desktop again. |
| The console cannot find `mouseautomove` | Close the console and open another one. |
| Something else | Press **Report a problem**, or type `mouseautomove --support`. |

# Uninstall

```
dotnet tool uninstall --global CroketWorld.MouseAutoMove
```

The window installs nothing: just delete the `MouseAutoMove` folder.
