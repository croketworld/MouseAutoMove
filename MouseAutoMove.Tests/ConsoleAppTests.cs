using System.Drawing;
using MouseAutoMove.CLI;
using MouseAutoMove.Core;

namespace MouseAutoMove.Tests;

public sealed class ConsoleAppTests : IDisposable
{
    private readonly string _folder = Directory.CreateTempSubdirectory("mouseautomove-ñ-").FullName;
    private readonly FakePointer _mouse = new();
    private readonly List<string> _pages = [];

    public ConsoleAppTests() => Local.TryUse("es");

    public void Dispose() => Directory.Delete(_folder, recursive: true);

    private string At(string name) => Path.Combine(_folder, name);

    private Task<(int Code, string Output, string Error)> RunAsync(string typed, params string[] arguments) =>
        RunAsync(new MouseMover(_mouse, TimeSpan.FromMilliseconds(1)), new StringReader(typed), CancellationToken.None, arguments);

    private async Task<(int Code, string Output, string Error)> RunAsync(MouseMover? mover, TextReader input, CancellationToken cancellationToken, params string[] arguments)
    {
        using var output = new StringWriter();
        using var error = new StringWriter();
        var code = await new ConsoleApp(mover, input, output, error) { OpenPage = _pages.Add }.RunAsync(arguments, cancellationToken);
        return (code, output.ToString(), error.ToString());
    }

    private void SomebodyUsesTheMouse() => _mouse.Moved = static mouse => mouse.Position = new Point(mouse.Position!.Value.X > 50 ? 5 : 95, 40);

    [Theory]
    [InlineData("--nada")]
    [InlineData("archivo.txt")]
    [InlineData("--log")]
    [InlineData("--log", "--start")]
    [InlineData("--lang", "fr")]
    [InlineData("--silent")]
    public async Task WrongUseGivesTwoAndSaysWhy(params string[] arguments)
    {
        var (code, output, error) = await RunAsync("", arguments);
        Assert.Equal((2, ""), (code, output));
        Assert.StartsWith("Error: ", error, StringComparison.Ordinal);
        Assert.Contains("--help", error, StringComparison.Ordinal);
        Assert.Empty(_mouse.Moves);
    }

    [Fact]
    public async Task TheInformationOptionsWork()
    {
        Assert.Contains("OPCIONES", (await RunAsync("", "--help")).Output, StringComparison.Ordinal);
        Assert.Contains("0.0.1", (await RunAsync("", "--version")).Output, StringComparison.Ordinal);
        await RunAsync("", "--support");
        Assert.Equal([ConsoleApp.SupportUrl], _pages);
        Assert.Contains("OPTIONS", (await RunAsync("", "-h", "--lang", "en")).Output, StringComparison.Ordinal);
    }

    [Fact]
    public async Task ItMovesUntilSomebodyUsesTheMouseAndKeepsALog()
    {
        SomebodyUsesTheMouse();
        var (code, output, error) = await RunAsync("", "--start", "--log", At("log.txt"));
        Assert.Equal((0, ""), (code, error));
        Assert.Contains("Moviendo el ratón", output, StringComparison.Ordinal);
        Assert.Contains("estás usando el ratón", output, StringComparison.Ordinal);
        Assert.Equal((0, "", ""), await RunAsync("", "--start", "--silent", "--log", At("log.txt")));
        Assert.Equal(4, (await File.ReadAllLinesAsync(At("log.txt"))).Length);
    }

    [Fact]
    public async Task ControlCStopsIt()
    {
        using var stop = new CancellationTokenSource();
        _mouse.Moved = _ => stop.Cancel();
        var (code, output, _) = await RunAsync(new MouseMover(_mouse, TimeSpan.FromMilliseconds(1)), new StringReader(""), stop.Token, "--start");
        Assert.Equal(0, code);
        Assert.Contains("Parado.", output, StringComparison.Ordinal);
    }

    [Fact]
    public async Task ProblemsGiveOne()
    {
        var (code, _, error) = await RunAsync("", "--start", "--log", _folder);
        Assert.Equal(1, code);
        Assert.Contains("registro", error, StringComparison.Ordinal);
        Assert.Empty(_mouse.Moves);

        _mouse.Screen = null;
        (code, _, error) = await RunAsync("", "--start", "--silent");
        Assert.Equal(1, code);
        Assert.Contains("pantalla", error, StringComparison.Ordinal);

        (code, _, error) = await RunAsync(null, new StringReader(""), CancellationToken.None, "--start");
        Assert.Equal(1, code);
        Assert.Contains("Windows", error, StringComparison.Ordinal);
    }

    [Fact]
    public async Task TheMenuDoesTheSame()
    {
        // Start and stop with Enter, help, language, support, a mistake and exit.
        var (code, output, _) = await RunAsync("1\n\n2\n3\n4\nx\n0\n");
        Assert.Equal(0, code);
        Assert.Contains("Pulsa Intro para parar.", output, StringComparison.Ordinal);
        Assert.Contains("Parado.", output, StringComparison.Ordinal);
        Assert.Contains("OPCIONES", output, StringComparison.Ordinal);
        Assert.Contains("0. Exit", output, StringComparison.Ordinal);
        Assert.Contains("Choose a number from 0 to 4.", output, StringComparison.Ordinal);
        Assert.Equal([ConsoleApp.SupportUrl], _pages);
        Assert.Equal(0, (await RunAsync("", "--menu")).Code);
        Assert.Contains("OPTIONS", (await RunAsync("\uFEFF2\n0\n", "--lang", "en", "--menu")).Output, StringComparison.Ordinal);
    }

    [Fact]
    public async Task TheMenuWaitsForEnterIfTheMovementStopsByItself()
    {
        SomebodyUsesTheMouse();
        using var typed = new SlowReader("1", "", "0");
        var (code, output, _) = await RunAsync(new MouseMover(_mouse, TimeSpan.FromMilliseconds(1)), typed, CancellationToken.None);
        Assert.Equal(0, code);
        Assert.Contains("Pulsa Intro para volver al menú.", output, StringComparison.Ordinal);
    }
}
