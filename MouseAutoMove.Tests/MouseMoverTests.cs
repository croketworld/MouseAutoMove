using System.Drawing;
using MouseAutoMove.Core;

namespace MouseAutoMove.Tests;

public sealed class MouseMoverTests
{
    private static readonly TimeSpan Fast = TimeSpan.FromMilliseconds(1);
    private readonly FakePointer _mouse = new();

    [Fact]
    public void ItMovesOnePixelEachTime()
    {
        var mover = new MouseMover(_mouse);
        Assert.Equal(TimeSpan.FromSeconds(2), MouseMover.DefaultInterval);
        Assert.Null(mover.Step());
        Assert.Null(mover.Step());
        Assert.Equal([new Point(51, 41), new Point(52, 42)], _mouse.Moves);
    }

    [Theory]
    [InlineData(99, 40, 98, 41)]
    [InlineData(50, 79, 51, 78)]
    [InlineData(99, 79, 98, 78)]
    public void ItTurnsRoundAtTheFarEdges(int x, int y, int nextX, int nextY)
    {
        _mouse.Position = new Point(x, y);
        new MouseMover(_mouse).Step();
        Assert.Equal(new Point(nextX, nextY), _mouse.Position);
    }

    [Fact]
    public void ItNeverLeavesTheScreen()
    {
        var mover = new MouseMover(_mouse);
        for (var count = 0; count < 1000; count++)
            Assert.Null(mover.Step());
        Assert.All(_mouse.Moves, move => Assert.True(_mouse.Screen!.Value.Contains(move)));
        Assert.Contains(_mouse.Moves, static move => move.X == 0);
        Assert.Contains(_mouse.Moves, static move => move.Y == 0);
        Assert.Contains(_mouse.Moves, static move => move.X == 99);
        Assert.Contains(_mouse.Moves, static move => move.Y == 79);
    }

    [Fact]
    public void ItStopsTheFourthTimeThatSomebodyMovesTheMouse()
    {
        var mover = new MouseMover(_mouse);
        mover.Step();
        for (var count = 0; count < MouseMover.AllowedChanges; count++)
        {
            _mouse.Position = new Point(count % 2 == 0 ? 10 : 90, 40);
            Assert.Null(mover.Step());
        }

        var moves = _mouse.Moves.Count;
        _mouse.Position = new Point(90, 5);
        Assert.Equal(MovementEnd.MouseInUse, mover.Step());
        Assert.Equal(moves, _mouse.Moves.Count);
    }

    [Fact]
    public void ASmallChangeIsNotAPerson()
    {
        var mover = new MouseMover(_mouse);
        mover.Step();
        for (var count = 0; count < 20; count++)
        {
            _mouse.Position = new Point(_mouse.Position!.Value.X > 50 ? 41 : 59, 40);
            Assert.Null(mover.Step());
        }
    }

    [Fact]
    public void ItStopsWhenTheMouseComesBackToTheWindow()
    {
        var mover = new MouseMover(_mouse) { StopArea = () => new Rectangle(40, 30, 20, 20) };
        Assert.Null(mover.Step());
        Assert.Null(mover.Step());
        _mouse.Position = new Point(5, 5);
        Assert.Null(mover.Step());
        _mouse.Position = new Point(45, 35);
        Assert.Equal(MovementEnd.OverWindow, mover.Step());
    }

    [Fact]
    public void WithoutAnAreaTheWindowDoesNotStopIt()
    {
        var mover = new MouseMover(_mouse) { StopArea = static () => null };
        _mouse.Position = new Point(5, 5);
        mover.Step();
        _mouse.Position = new Point(45, 35);
        Assert.Null(mover.Step());
    }

    [Fact]
    public void ALockedSessionIsWaitedFor()
    {
        var mover = new MouseMover(_mouse);
        _mouse.Position = null;
        Assert.Null(mover.Step());
        Assert.Empty(_mouse.Moves);
        _mouse.Position = new Point(10, 10);
        _mouse.IsBlocked = true;
        Assert.Null(mover.Step());
        _mouse.IsBlocked = false;
        Assert.Null(mover.Step());
        Assert.Single(_mouse.Moves);
    }

    [Fact]
    public async Task WithoutAScreenItDoesNotStart()
    {
        _mouse.Screen = null;
        Assert.Equal(MovementEnd.NoScreen, await new MouseMover(_mouse, Fast).RunAsync());
    }

    [Fact]
    public async Task ItStopsIfTheScreenGoesAway()
    {
        _mouse.Moved = static mouse => mouse.Screen = null;
        Assert.Equal(MovementEnd.NoScreen, await new MouseMover(_mouse, Fast).RunAsync());
        Assert.Single(_mouse.Moves);
    }

    [Fact]
    public async Task ItCanBeStoppedAndStartedAgain()
    {
        var mover = new MouseMover(_mouse, Fast);
        for (var time = 1; time <= 2; time++)
        {
            using var stop = new CancellationTokenSource();
            var wanted = time * 5;
            _mouse.Moved = mouse => { if (mouse.Moves.Count >= wanted) stop.Cancel(); };
            Assert.Equal(MovementEnd.Stopped, await mover.RunAsync(stop.Token));
            Assert.Equal(wanted, _mouse.Moves.Count);
        }
    }

    [Fact]
    public async Task EachStartForgetsTheChangesOfTheLastOne()
    {
        var mover = new MouseMover(_mouse, Fast);
        for (var time = 0; time < 2; time++)
        {
            _mouse.Moves.Clear();
            _mouse.Moved = static mouse => mouse.Position = new Point(mouse.Position!.Value.X > 50 ? 5 : 95, 40);
            Assert.Equal(MovementEnd.MouseInUse, await mover.RunAsync());
            Assert.Equal(MouseMover.AllowedChanges + 1, _mouse.Moves.Count);
        }
    }

    [Fact]
    public void EveryEndHasItsMessageInBothLanguages()
    {
        foreach (var language in new[] { "es", "en" })
        {
            Assert.True(Local.TryUse(language));
            var texts = Enum.GetValues<MovementEnd>().Select(MovementMessages.Ended).Append(MovementMessages.Started(new TimeOnly(9, 5, 7))).ToArray();
            Assert.Equal(texts.Length, texts.Distinct().Count());
            Assert.Contains("09:05:07", texts[^1], StringComparison.Ordinal);
        }

        Assert.False(Local.TryUse("fr"));
        Assert.False(Local.TryUse(null));
    }
}
