using System.Text;
using MouseAutoMove.CLI;
using MouseAutoMove.Core;

Console.OutputEncoding = Encoding.UTF8;
using var stop = new CancellationTokenSource();
Console.CancelKeyPress += (_, e) =>
{
    // The program says why it stops instead of ending at once.
    e.Cancel = true;
    stop.Cancel();
};
var mover = OperatingSystem.IsWindows() ? new MouseMover(new WindowsPointer()) : null;
try
{
    return await new ConsoleApp(mover, Console.In, Console.Out, Console.Error).RunAsync(args, stop.Token).ConfigureAwait(false);
}
catch (OperationCanceledException)
{
    return 0;
}
