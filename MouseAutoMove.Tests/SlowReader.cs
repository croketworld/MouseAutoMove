namespace MouseAutoMove.Tests;

/// <summary>A person who takes a while to press Enter.</summary>
internal sealed class SlowReader(params string[] lines) : TextReader
{
    private int _next;

    public override string? ReadLine()
    {
        var line = _next < lines.Length ? lines[_next] : null;
        _next++;
        if (line is "")
            Thread.Sleep(1500);
        return line;
    }

    public override ValueTask<string?> ReadLineAsync(CancellationToken cancellationToken) => ValueTask.FromResult(ReadLine());
}
