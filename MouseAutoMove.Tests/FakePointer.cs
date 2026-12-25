using System.Drawing;
using MouseAutoMove.Core;

// The language of the texts belongs to the whole process.
[assembly: CollectionBehavior(DisableTestParallelization = true)]

namespace MouseAutoMove.Tests;

/// <summary>A mouse that only exists in the tests.</summary>
internal sealed class FakePointer : IPointer
{
    public Rectangle? Screen { get; set; } = new Rectangle(0, 0, 100, 80);

    public Point? Position { get; set; } = new Point(50, 40);

    public bool IsBlocked { get; set; }

    public List<Point> Moves { get; } = [];

    /// <summary>Gets or sets what happens after each movement.</summary>
    public Action<FakePointer>? Moved { get; set; }

    public bool TryMove(Point position)
    {
        if (IsBlocked)
            return false;
        Position = position;
        Moves.Add(position);
        Moved?.Invoke(this);
        return true;
    }
}
