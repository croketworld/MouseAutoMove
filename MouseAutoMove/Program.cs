using MouseAutoMove.Core;

namespace MouseAutoMove;

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        ApplicationConfiguration.Initialize();
        using var form = new MainForm(new MouseMover(new WindowsPointer()));
        Application.Run(form);
    }
}
