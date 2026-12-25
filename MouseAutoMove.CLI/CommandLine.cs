using MouseAutoMove.Core;

namespace MouseAutoMove.CLI;

/// <summary>The arguments of the console program, already checked.</summary>
internal sealed record CommandLine(Command Command, bool Silent, string? LogPath)
{
    /// <summary>Reads the arguments. The language is changed at once, so that the errors use it.</summary>
    /// <exception cref="ArgumentException">An argument is wrong.</exception>
    public static CommandLine Parse(IReadOnlyList<string> arguments)
    {
        var command = Command.Menu;
        var silent = false;
        string? logPath = null;
        for (var index = 0; index < arguments.Count; index++)
        {
            var argument = arguments[index];
            switch (argument)
            {
                case "--start":
                    command = Command.Start;
                    break;
                case "--menu":
                    command = Command.Menu;
                    break;
                case "-h" or "--help":
                    command = Command.Help;
                    break;
                case "--version":
                    command = Command.Version;
                    break;
                case "--support":
                    command = Command.Support;
                    break;
                case "--silent":
                    silent = true;
                    break;
                case "--log":
                    logPath = ValueAfter(arguments, ref index);
                    break;
                case "--lang":
                    UseLanguage(ValueAfter(arguments, ref index));
                    break;
                default:
                    throw new ArgumentException(Local.T($"No conozco «{argument}».", $"I do not know “{argument}”."));
            }
        }

        if (silent && command == Command.Menu)
            throw new ArgumentException(Local.T("--silent necesita --start.", "--silent needs --start."));
        return new CommandLine(command, silent, logPath);
    }

    private static string ValueAfter(IReadOnlyList<string> arguments, ref int index)
    {
        var name = arguments[index];
        index++;
        return index < arguments.Count && !arguments[index].StartsWith("--", StringComparison.Ordinal)
            ? arguments[index]
            : throw new ArgumentException(Local.T($"Falta el valor de {name}.", $"The value of {name} is missing."));
    }

    private static void UseLanguage(string language)
    {
        if (!Local.TryUse(language))
            throw new ArgumentException(Local.T($"No hay textos en «{language}». Usa es o en.", $"There are no texts in “{language}”. Use es or en."));
    }
}
