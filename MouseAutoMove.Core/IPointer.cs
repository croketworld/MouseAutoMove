using System.Drawing;

namespace MouseAutoMove.Core;

/// <summary>The mouse pointer of a computer.</summary>
public interface IPointer
{
    /// <summary>Gets the area of the main screen, or <see langword="null"/> if there is no screen.</summary>
    Rectangle? Screen { get; }

    /// <summary>Gets where the pointer is, or <see langword="null"/> if it cannot be known, as in a locked session.</summary>
    Point? Position { get; }

    /// <summary>Puts the pointer somewhere else.</summary>
    /// <param name="position">The new position.</param>
    /// <returns>Whether the system allowed it.</returns>
    bool TryMove(Point position);
}
