using MouseAutoMove.Core;
using MouseAutoMove.Tests;

namespace MouseAutoMove.Window.Tests;

/// <summary>The real program with the real mouse, scale and browser. Only in a Windows that is thrown away.</summary>
public sealed class RealWindowsTests
{
    private static readonly WindowsPointer Pointer = new();

    private static WindowDriver Open() => new(static () =>
    {
        Local.TryUse("es");
        return new MainForm(new MouseMover(Pointer));
    });

    private static void WaitForText(WindowDriver window, string text) =>
        window.Until(() => window.Read(() => WindowDriver.Find<Control>(window.Main, "lblStatus").Text).Contains(text, StringComparison.Ordinal), text);

    private static void PutPointer(int x, int y) => Assert.True(Pointer.TryMove(new Point(x, y)));

    [RealMouseFact]
    public void ItMovesTwoPixelsInFiveSeconds()
    {
        using var window = Open();
        window.Press(window.Main, "btnStartStop");
        PutPointer(300, 300);
        Thread.Sleep(5000);
        Assert.Equal(new Point(302, 302), Pointer.Position);
        window.Press(window.Main, "btnStartStop");
        WaitForText(window, "Parado.");
        var place = Pointer.Position;
        Thread.Sleep(3000);
        Assert.Equal(place, Pointer.Position);
    }

    [RealMouseFact]
    public void ItStopsWhenAPersonUsesTheMouse()
    {
        using var window = Open();
        window.Press(window.Main, "btnStartStop");
        for (var turn = 0; turn < 6; turn++)
        {
            PutPointer(200 + (turn % 2 * 400), 200);
            Thread.Sleep(2100);
        }

        WaitForText(window, "estás usando el ratón");
    }

    [RealMouseFact]
    public void ItTurnsRoundAtTheCorner()
    {
        using var window = Open();
        window.Press(window.Main, "btnStartStop");
        var corner = Pointer.Screen!.Value;
        PutPointer(corner.Right - 1, corner.Bottom - 1);
        Thread.Sleep(3000);
        Assert.Equal(new Point(corner.Right - 2, corner.Bottom - 2), Pointer.Position);
    }

    [RealMouseFact]
    public void ReportingAProblemOpensTheBrowser()
    {
        using var window = Open();
        RealBrowser.AssertOpens("https://github.com/croketworld/MouseAutoMove/issues/new", () => window.Press(window.Main, "btnSupport"), static () => RealProgram.Picture("real-navegador"));
    }

    [RealMouseFact]
    public void TheProgramWorksAt100() => UseTheProgram("real-100", 96);

    [RealMouseFact]
    public void TheProgramWorksAt150()
    {
        using var scale = new ScreenScale(150);
        UseTheProgram("real-150", 144);
    }

    private static void UseTheProgram(string picture, int dpi)
    {
        using var program = new RealProgram();
        program.Find("Pulsa el botón", "Press the button");
        RealProgram.Picture(picture);
        Assert.Equal(dpi, program.Dpi);
        Assert.True(program.Place.Width >= 460 * dpi / 96, $"The window has not grown: {program.Place}");
        Assert.All(program.Controls, control => Assert.True(program.Place.Contains(control.Place), $"{control.Text} is outside: {control.Place} in {program.Place}"));

        // It starts with the pointer over the window, and stops when it goes out and comes back.
        RealProgram.Click(program.Find("&vuelva a esta ventana", "&back to this window").Place);
        var start = program.Find("&Empezar", "&Start").Place;
        RealProgram.Click(start);
        program.Find("Moviendo el ratón", "Moving the mouse");
        PutPointer(program.Place.Right + 40, program.Place.Bottom + 40);
        Thread.Sleep(2500);
        PutPointer(program.Place.Right - 20, program.Place.Bottom - 20);
        program.Find("&Empezar", "&Start");
        program.Find("ha vuelto a esta ventana", "back over this window");
        RealProgram.Picture(picture + "-parado");
    }
}
