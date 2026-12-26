using System.Drawing;

namespace MouseAutoMove.Core;

/// <summary>Moves the mouse a little every two seconds, until somebody uses it.</summary>
/// <param name="mouse">The pointer to move.</param>
/// <param name="interval">Time between two movements; two seconds if it is <see langword="null"/>.</param>
public sealed class MouseMover(IPointer mouse, TimeSpan? interval = null)
{
    /// <summary>How many pixels the pointer can be from where it was left before the change counts as made by a person.</summary>
    public const int Tolerance = 20;

    /// <summary>How many changes made by a person are allowed. One more stops the movement.</summary>
    public const int AllowedChanges = 3;

    /// <summary>The usual time between two movements.</summary>
    public static readonly TimeSpan DefaultInterval = TimeSpan.FromSeconds(2);

    private readonly TimeSpan _interval = interval ?? DefaultInterval;
    private Size _step = new(1, 1);
    private Point? _left;
    private int _changes;
    private bool _hasBeenOutside;

    /// <summary>Gets or sets what gives the window that stops the movement when the pointer comes back to it.</summary>
    /// <remarks>It gives <see langword="null"/> while no window has to stop it.</remarks>
    public Func<Rectangle?>? StopArea { get; set; }

    /// <summary>Moves the mouse until something stops it.</summary>
    /// <param name="cancellationToken">Stops the movement.</param>
    /// <returns>Why it stopped.</returns>
    public async Task<MovementEnd> RunAsync(CancellationToken cancellationToken = default)
    {
        _left = null;
        _changes = 0;
        _hasBeenOutside = false;
        if (mouse.Screen is null)
            return MovementEnd.NoScreen;

        using var timer = new PeriodicTimer(_interval);
        try
        {
            MovementEnd? end = null;
            while (end is null && await timer.WaitForNextTickAsync(cancellationToken).ConfigureAwait(false))
                end = Step();
            return end ?? MovementEnd.Stopped;
        }
        catch (OperationCanceledException)
        {
            return MovementEnd.Stopped;
        }
    }

    /// <summary>Moves the mouse once, if nobody is using it.</summary>
    /// <returns>Why the movement has to stop, or <see langword="null"/> to go on.</returns>
    internal MovementEnd? Step()
    {
        if (mouse.Screen is not { } screen)
            return MovementEnd.NoScreen;
        // In a locked session the pointer cannot be read. The movement goes on when the person comes back.
        if (mouse.Position is not { } current)
            return null;
        if (HasComeBack(current))
            return MovementEnd.OverWindow;
        if (_left is { } left && IsFar(left, current) && ++_changes > AllowedChanges)
            return MovementEnd.MouseInUse;

        // The pointer turns round at the edges of the screen.
        _step = new Size(Turn(_step.Width, current.X, screen.Left, screen.Right), Turn(_step.Height, current.Y, screen.Top, screen.Bottom));
        var next = current + _step;
        _left = mouse.TryMove(next) ? next : current;
        return null;
    }

    private static bool IsFar(Point left, Point current) =>
        Math.Abs(left.X - current.X) > Tolerance || Math.Abs(left.Y - current.Y) > Tolerance;

    private static int Turn(int step, int position, int start, int end) =>
        position + step < start ? 1 : position + step >= end ? -1 : step;

    // The pointer is over the window when its button is pressed, so it has to go out first.
    private bool HasComeBack(Point current)
    {
        if (StopArea?.Invoke() is not { } area)
            return false;
        var isInside = area.Contains(current);
        var hasComeBack = isInside && _hasBeenOutside;
        _hasBeenOutside |= !isInside;
        return hasComeBack;
    }
}
