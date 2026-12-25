using MouseAutoMove.Core;

namespace MouseAutoMove.Window.Tests;

/// <summary>Uses every control of the window as a person would.</summary>
public sealed class WindowTests
{
    private readonly FakeMouse _mouse = new();
    private readonly List<string> _pages = [];

    private WindowDriver Open(IPointer? pointer = null, TimeSpan? interval = null) => new(() =>
    {
        Local.TryUse("es");
        return new MainForm(new MouseMover(pointer ?? _mouse, interval ?? TimeSpan.FromMilliseconds(20))) { OpenPage = _pages.Add };
    });

    private static string Text(WindowDriver window, string name) => window.Read(() => WindowDriver.Find<Control>(window.Main, name).Text);

    private static void WaitForText(WindowDriver window, string text) =>
        window.Until(() => Text(window, "lblStatus").Contains(text, StringComparison.Ordinal), text);

    [Fact]
    public void TheButtonAndEnterStartAndStop()
    {
        using var window = Open();
        Assert.True(window.Read(() => window.Main.TopMost));
        Assert.Equal("&Empezar", Text(window, "btnStartStop"));
        window.Picture(window.Main, "ventana-es");

        window.Press(window.Main, "btnStartStop");
        WaitForText(window, "Moviendo el ratón");
        Assert.Equal("&Parar", Text(window, "btnStartStop"));
        window.Picture(window.Main, "en-marcha-es");
        window.Until(() => _mouse.Moves > 3, "several movements");
        window.Press(window.Main, "btnStartStop");
        WaitForText(window, "Parado.");
        var moves = _mouse.Moves;
        Thread.Sleep(200);
        Assert.Equal(moves, _mouse.Moves);

        window.Type(window.Main, "chkStopOver", Keys.Enter);
        WaitForText(window, "Moviendo el ratón");
        window.Type(window.Main, "chkStopOver", Keys.Enter);
        WaitForText(window, "Parado.");
    }

    [Fact]
    public void ItStopsWhenThePointerComesBackToTheWindow()
    {
        using var window = Open();
        var inside = window.Read(() => new Point(window.Main.Left + 30, window.Main.Top + 30));
        // The pointer is over the window when the button is pressed.
        _mouse.Position = inside;
        window.Press(window.Main, "chkStopOver");
        window.Press(window.Main, "btnStartStop");
        window.Until(() => _mouse.Moves > 3, "movements although the pointer is over the window");
        _mouse.Position = new Point(3000, 2500);
        Thread.Sleep(200);
        _mouse.Position = inside;
        WaitForText(window, "ha vuelto a esta ventana");
        Assert.Equal("&Empezar", Text(window, "btnStartStop"));

        window.Press(window.Main, "chkStopOver");
        window.Press(window.Main, "btnStartStop");
        _mouse.Position = new Point(3000, 2500);
        Thread.Sleep(200);
        var moves = _mouse.Moves;
        _mouse.Position = inside;
        window.Until(() => _mouse.Moves > moves + 3, "movements with the option off");
    }

    [Fact]
    public void ItStopsByItselfAndSaysWhy()
    {
        using var window = Open();
        _mouse.IsInUse = true;
        window.Press(window.Main, "btnStartStop");
        WaitForText(window, "estás usando el ratón");
        _mouse.Screen = null;
        window.Press(window.Main, "btnStartStop");
        WaitForText(window, "ninguna pantalla");
    }

    [Fact]
    public void TheLanguageChangesAtOnceAndSupportOpensThePage()
    {
        using var window = Open();
        window.Press(window.Main, "btnStartStop");
        WaitForText(window, "Moviendo el ratón");
        window.Choose(window.Main, "comboLanguage", "English");
        WaitForText(window, "Moving the mouse");
        Assert.Equal("&Stop", Text(window, "btnStartStop"));
        window.Picture(window.Main, "moving-en");
        window.Press(window.Main, "btnStartStop");
        WaitForText(window, "Stopped.");
        window.Picture(window.Main, "window-en");
        window.Press(window.Main, "btnSupport");
        Assert.Single(_pages);
        window.Choose(window.Main, "comboLanguage", "Español");
        WaitForText(window, "Parado.");
    }

    [Fact]
    public void ClosingStopsTheMovement()
    {
        using var window = Open();
        window.Press(window.Main, "btnStartStop");
        window.Until(() => _mouse.Moves > 0, "a movement");
        window.Main.BeginInvoke(window.Main.Close);
        window.WaitForExit();
        var moves = _mouse.Moves;
        Thread.Sleep(200);
        Assert.InRange(_mouse.Moves, moves, moves + 1);
    }

    /// <summary>Moves the real mouse, so it only runs where nobody is working: a virtual machine or Windows Sandbox.</summary>
    [RealMouseFact]
    public void TheRealMouseMoves()
    {
        var mouse = new WindowsPointer();
        Assert.NotNull(mouse.Screen);
        Assert.True(mouse.TryMove(new Point(300, 300)));
        using var window = Open(mouse, MouseMover.DefaultInterval);
        window.Press(window.Main, "btnStartStop");
        Thread.Sleep(5000);
        Assert.Equal(new Point(302, 302), mouse.Position);
    }
}
