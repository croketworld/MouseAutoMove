using MouseAutoMove.Core;

namespace MouseAutoMove.Window.Tests;

/// <summary>A mouse that only exists in the tests, so that the real one stays still.</summary>
internal sealed class FakeMouse : IPointer
{
    private int _moves;

    public Rectangle? Screen { get; set; } = new Rectangle(0, 0, 4000, 3000);

    public Point? Position { get; set; } = new Point(3000, 2500);

    public int Moves => Volatile.Read(ref _moves);

    /// <summary>Gets or sets whether a person moves the mouse after each movement.</summary>
    public bool IsInUse { get; set; }

    public bool TryMove(Point position)
    {
        Interlocked.Increment(ref _moves);
        Position = IsInUse ? new Point(position.X > 2000 ? 100 : 3900, position.Y) : position;
        return true;
    }
}
