using System.Diagnostics;
using System.Drawing;
using System.Runtime.Versioning;
using MouseAutoMove.Core;
using MouseAutoMove.Window.Tests;

namespace MouseAutoMove.Tests;

/// <summary>The real console program with the real mouse and browser.</summary>
public sealed class RealConsoleTests
{
    private const string Page = "https://github.com/croketworld/MouseAutoMove/issues/new";

    private static Process Start(string arguments) =>
        Process.Start(new ProcessStartInfo("dotnet", $"\"{Path.Combine(AppContext.BaseDirectory, "MouseAutoMove.CLI.dll")}\" {arguments}") { CreateNoWindow = true, RedirectStandardInput = true, RedirectStandardOutput = true })!;

    private static void Finish(Process process)
    {
        process.StandardInput.Close();
        Assert.True(process.WaitForExit(30_000), "The console program did not end.");
        Assert.Equal(0, process.ExitCode);
    }

    [RealMouseFact]
    public void SupportOpensTheBrowser() => RealBrowser.AssertOpens(Page, static () =>
    {
        using var process = Start("--support");
        Finish(process);
    });

    [RealMouseFact]
    public void TheMenuOpensTheBrowser() => RealBrowser.AssertOpens(Page, static () =>
    {
        using var process = Start("--menu");
        process.StandardInput.WriteLine("4");
        process.StandardInput.WriteLine("0");
        Finish(process);
    });

    [RealMouseFact]
    [SupportedOSPlatform("windows")]
    public void TheMenuMovesTheRealMouse()
    {
        var mouse = new WindowsPointer();
        Assert.True(mouse.TryMove(new Point(400, 400)));
        using var process = Start("--menu");
        process.StandardInput.WriteLine("1");
        Assert.True(SpinWait.SpinUntil(() => mouse.Position == new Point(402, 402), 20_000), $"The pointer is at {mouse.Position}.");
        process.StandardInput.WriteLine();
        process.StandardInput.WriteLine("0");
        Finish(process);
        var place = mouse.Position;
        Thread.Sleep(3000);
        Assert.Equal(place, mouse.Position);
    }
}
