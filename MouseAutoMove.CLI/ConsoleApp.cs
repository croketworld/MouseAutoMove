using System.ComponentModel;
using System.Diagnostics;
using System.Globalization;
using MouseAutoMove.Core;

namespace MouseAutoMove.CLI;

/// <summary>The console program: it only reads what the user asks for and shows the results.</summary>
/// <param name="mover">Moves the mouse, or <see langword="null"/> if this system is not Windows.</param>
/// <param name="input">Where the user types.</param>
/// <param name="output">Where the results go.</param>
/// <param name="error">Where the errors go.</param>
internal sealed class ConsoleApp(MouseMover? mover, TextReader input, TextWriter output, TextWriter error)
{
    public const string SupportUrl = "https://github.com/croketworld/MouseAutoMove/issues/new";
    private const int Success = 0;
    private const int Failed = 1;
    private const int WrongUse = 2;

    /// <summary>Opens a web page. The tests change it.</summary>
    public Action<string> OpenPage { get; init; } = static address => Process.Start(new ProcessStartInfo(address) { UseShellExecute = true })?.Dispose();

    private static string Version => typeof(ConsoleApp).Assembly.GetName().Version!.ToString(3);

    private static string Help => Local.T(
        $"""
        MouseAutoMove {Version} — CroketWorld
        Mueve un poco el ratón cada dos segundos. Para solo cuando usas el ratón.

        USO
          mouseautomove [opciones]

        Sin argumentos se abre el menú.

        OPCIONES
          --start            Empieza a mover el ratón. Pulsa Ctrl+C para parar.
          --silent           Con --start, solo muestra los errores.
          --log <archivo>    Añade a un archivo cuándo empieza y por qué para.
          --lang <es|en>     Idioma del programa.
          --menu             Abre el menú.
          --support          Abre la página para informar de un problema.
          --version, -h, --help
        """,
        $"""
        MouseAutoMove {Version} — CroketWorld
        Moves the mouse a little every two seconds. It stops by itself when you use the mouse.

        USAGE
          mouseautomove [options]

        Without arguments, the menu opens.

        OPTIONS
          --start            Starts moving the mouse. Press Ctrl+C to stop.
          --silent           With --start, only shows errors.
          --log <file>       Adds to a file when it starts and why it stops.
          --lang <es|en>     Language of the program.
          --menu             Opens the menu.
          --support          Opens the page to report a problem.
          --version, -h, --help
        """);

    private static string Menu => Local.T(
        """

        1. Empezar a mover el ratón
        2. Ayuda
        3. Idioma: English
        4. Informar de un problema
        0. Salir
        """,
        """

        1. Start moving the mouse
        2. Help
        3. Language: Español
        4. Report a problem
        0. Exit
        """);

    public async Task<int> RunAsync(IReadOnlyList<string> arguments, CancellationToken cancellationToken = default)
    {
        CommandLine line;
        try
        {
            line = CommandLine.Parse(arguments);
        }
        catch (ArgumentException exception)
        {
            await error.WriteLineAsync($"Error: {exception.Message} {Local.T("Consulta --help.", "See --help.")}").ConfigureAwait(false);
            return WrongUse;
        }

        switch (line.Command)
        {
            case Command.Start:
                return await MoveAsync(line, cancellationToken).ConfigureAwait(false);
            case Command.Menu:
                return await RunMenuAsync(line, cancellationToken).ConfigureAwait(false);
            case Command.Support:
                await ShowSupportAsync().ConfigureAwait(false);
                return Success;
            default:
                await output.WriteLineAsync(line.Command == Command.Help ? Help : $"MouseAutoMove {Version}").ConfigureAwait(false);
                return Success;
        }
    }

    private async Task<int> MoveAsync(CommandLine line, CancellationToken cancellationToken)
    {
        if (mover is null)
        {
            await error.WriteLineAsync(Local.T("Error: solo puede mover el ratón en Windows.", "Error: it can only move the mouse on Windows.")).ConfigureAwait(false);
            return Failed;
        }

        // The log is tried first: nothing moves if it cannot be written.
        var started = MovementMessages.Started(TimeOnly.FromDateTime(DateTime.Now));
        if (!await TryLogAsync(line.LogPath, started).ConfigureAwait(false))
            return Failed;
        if (!line.Silent)
            await output.WriteLineAsync(started).ConfigureAwait(false);

        var end = await mover.RunAsync(cancellationToken).ConfigureAwait(false);
        var ended = MovementMessages.Ended(end);
        var hasFailed = end == MovementEnd.NoScreen;
        if (hasFailed)
            await error.WriteLineAsync(ended).ConfigureAwait(false);
        else if (!line.Silent)
            await output.WriteLineAsync(ended).ConfigureAwait(false);
        return await TryLogAsync(line.LogPath, ended).ConfigureAwait(false) && !hasFailed ? Success : Failed;
    }

    private async Task<int> RunMenuAsync(CommandLine line, CancellationToken cancellationToken)
    {
        while (!cancellationToken.IsCancellationRequested)
        {
            await output.WriteLineAsync(Menu).ConfigureAwait(false);
            await output.WriteAsync("> ").ConfigureAwait(false);
            // The end of the input also leaves the menu.
            // Windows PowerShell puts a byte order mark before the text that it sends.
            switch ((await input.ReadLineAsync(cancellationToken).ConfigureAwait(false))?.Trim().TrimStart('\uFEFF'))
            {
                case null or "0":
                    return Success;
                case "1":
                    await MoveUntilEnterAsync(line, cancellationToken).ConfigureAwait(false);
                    break;
                case "2":
                    await output.WriteLineAsync(Help).ConfigureAwait(false);
                    break;
                case "3":
                    Local.TryUse(Local.IsSpanish ? "en" : "es");
                    break;
                case "4":
                    await ShowSupportAsync().ConfigureAwait(false);
                    break;
                default:
                    await output.WriteLineAsync(Local.T("Elige un número del 0 al 4.", "Choose a number from 0 to 4.")).ConfigureAwait(false);
                    break;
            }
        }

        return Success;
    }

    private async Task MoveUntilEnterAsync(CommandLine line, CancellationToken cancellationToken)
    {
        await output.WriteLineAsync(Local.T("Pulsa Intro para parar.", "Press Enter to stop.")).ConfigureAwait(false);
        using var stop = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
        var moving = MoveAsync(line, stop.Token);
        var enter = Task.Run(input.ReadLine, CancellationToken.None);
        if (await Task.WhenAny(moving, enter).ConfigureAwait(false) == moving)
            await output.WriteLineAsync(Local.T("Pulsa Intro para volver al menú.", "Press Enter to go back to the menu.")).ConfigureAwait(false);
        await enter.WaitAsync(cancellationToken).ConfigureAwait(false);
        await stop.CancelAsync().ConfigureAwait(false);
        await moving.ConfigureAwait(false);
    }

    private async Task<bool> TryLogAsync(string? path, string text)
    {
        if (path is null)
            return true;
        try
        {
            await File.AppendAllTextAsync(path, string.Create(CultureInfo.InvariantCulture, $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] {text}{Environment.NewLine}")).ConfigureAwait(false);
            return true;
        }
        catch (Exception exception) when (exception is IOException or UnauthorizedAccessException or ArgumentException or NotSupportedException)
        {
            await error.WriteLineAsync(Local.T("No se puede escribir el registro: ", "The log cannot be written: ") + exception.Message).ConfigureAwait(false);
            return false;
        }
    }

    private async Task ShowSupportAsync()
    {
        await output.WriteLineAsync(SupportUrl).ConfigureAwait(false);
        try
        {
            OpenPage(SupportUrl);
        }
        catch (Exception exception) when (exception is Win32Exception or InvalidOperationException or PlatformNotSupportedException)
        {
            // Without a browser, the address is already on the screen.
        }
    }
}
