using Lost.Shared.Entities;
using Lost.Shared.Storage;
using Microsoft.Xna.Framework;

namespace Lost.Tests;

public class FireballAndJumpTests
{
    [Fact]
    public void JumpVisualRisesAndGrowsWithoutChangingGroundBounds()
    {
        var jump = new JumpState();
        var ground = new Rectangle(100, 200, 120, 120);
        Assert.Equal(ground, jump.VisualBounds(ground));
        Assert.True(jump.TryStart());
        jump.Update(.325f);
        var apex = jump.VisualBounds(ground);
        Assert.Equal(150, apex.Width);
        Assert.Equal(150, apex.Height);
        Assert.Equal(ground.Center.X, apex.Center.X);
        Assert.Equal(ground.Bottom - 64, apex.Bottom);
        jump.Update(.325f);
        Assert.Equal(ground, jump.VisualBounds(ground));
    }

    [Fact]
    public void DodgeFeedbackHappensOnlyOncePerAirborneJump()
    {
        var jump = new JumpState();
        Assert.False(jump.TryCelebrateDodge(true));
        jump.TryStart();
        Assert.False(jump.TryCelebrateDodge(false));
        Assert.True(jump.TryCelebrateDodge(true));
        Assert.False(jump.TryCelebrateDodge(true));
        jump.Update(1.6f);
        Assert.False(jump.TryCelebrateDodge(true));
        jump.TryStart();
        Assert.True(jump.TryCelebrateDodge(true));
    }

    private sealed class ManualClock : TimeProvider
    {
        private long _timestamp;
        public override long TimestampFrequency => TimeSpan.TicksPerSecond;
        public override long GetTimestamp() => _timestamp;
        public void Advance(TimeSpan elapsed) => _timestamp += elapsed.Ticks;
    }

    [Theory]
    [InlineData(0)]
    [InlineData(7)]
    public void UnlimitedFireWorksAtZeroAndPreservesStoredShotsUntilExactExpiry(int stored)
    {
        var data = new UserData { OwnedFlames = stored };
        var clock = new ManualClock();
        var boost = new FireballBoost(clock);
        boost.Activate();
        for (var i = 0; i < 50; i++)
        {
            Assert.True(boost.TrySpend(data));
            clock.Advance(FireballBoost.ShotInterval);
        }

        Assert.Equal(stored, data.OwnedFlames);
        clock.Advance(TimeSpan.FromTicks(30 * TimeSpan.TicksPerSecond - 1) -
            TimeSpan.FromTicks(50 * FireballBoost.ShotInterval.Ticks));
        Assert.True(boost.IsActive);
        Assert.InRange(boost.SecondsLeft, 0.00000009f, 0.00000011f);
        Assert.True(boost.TrySpend(data));
        clock.Advance(TimeSpan.FromTicks(1));
        Assert.False(boost.IsActive);
        Assert.Equal(0f, boost.SecondsLeft);
        Assert.Equal(stored > 0, boost.TrySpend(data));
        Assert.Equal(Math.Max(0, stored - 1), data.OwnedFlames);
    }

    [Fact]
    public void UnlimitedFireRequiresAnIntervalEvenAfterRepeatedPressesOrRefresh()
    {
        var clock = new ManualClock();
        var boost = new FireballBoost(clock);
        var data = new UserData { OwnedFlames = 4 };
        boost.Activate();
        Assert.True(boost.TrySpend(data));
        Assert.False(boost.TrySpend(data));
        clock.Advance(FireballBoost.ShotInterval - TimeSpan.FromTicks(1));
        boost.Activate();
        Assert.False(boost.TrySpend(data));
        clock.Advance(TimeSpan.FromTicks(1));
        Assert.True(boost.TrySpend(data));
        Assert.Equal(4, data.OwnedFlames);
    }

    [Fact]
    public void NewBoostAfterExpiryAllowsAnImmediateShot()
    {
        var clock = new ManualClock();
        var boost = new FireballBoost(clock);
        var data = new UserData();
        boost.Activate();
        clock.Advance(TimeSpan.FromSeconds(29.9));
        Assert.True(boost.TrySpend(data));
        clock.Advance(TimeSpan.FromSeconds(.1));
        boost.Activate();
        Assert.True(boost.TrySpend(data));
    }

    [Fact]
    public void AnotherPotionRefreshesRatherThanStacksAndStalledUpdatesCannotExtendIt()
    {
        var clock = new ManualClock();
        var boost = new FireballBoost(clock);
        boost.Activate();
        clock.Advance(TimeSpan.FromSeconds(12));
        boost.Activate();
        Assert.Equal(30f, boost.SecondsLeft);
        clock.Advance(TimeSpan.FromSeconds(29));
        Assert.True(boost.IsActive);
        clock.Advance(TimeSpan.FromSeconds(51));
        Assert.False(boost.IsActive);
        Assert.False(boost.TrySpend(new UserData()));
    }

    [Fact]
    public void NormalShotsConsumeExactlyOneAndCannotOverdraw()
    {
        var data = new UserData { OwnedFlames = 1 };
        var boost = new FireballBoost();
        Assert.True(boost.TrySpend(data));
        Assert.Equal(0, data.OwnedFlames);
        Assert.False(boost.TrySpend(data));
        Assert.Equal(0, data.OwnedFlames);
    }

    private static Maze Floor()
    {
        var cells = new MazeCell[9, 9];
        for (var x = 0; x < 9; x++)
        {
            for (var y = 0; y < 9; y++)
            {
                cells[x, y] = new MazeCell
                {
                    X = x,
                    Y = y,
                    Value = x == 0 || y == 0 || x == 8 || y == 8 ? -1 : 0
                };
            }
        }

        return new Maze(cells, 4);
    }

    [Theory]
    [InlineData(Direction.Left, 2, 4)]
    [InlineData(Direction.Right, 6, 4)]
    [InlineData(Direction.Up, 4, 2)]
    [InlineData(Direction.Down, 4, 6)]
    public void TravelingShotDestroysTheCorrectWallWithoutDrawing(Direction direction, int x, int y)
    {
        var maze = Floor();
        maze.Cells[x, y].Value = 1;
        maze.TreeCells[x, y] = new Rectangle(x * 120, y * 120, 120, 120);
        var flight = new FireballFlight(maze, new Vector2(540, 540), direction);

        flight.Update(1f, Array.Empty<Rectangle>());

        Assert.True(flight.HasImpacted);
        Assert.True(flight.DestroyedWall);
        Assert.Equal(0, maze.Cells[x, y].Value);
        Assert.Equal(Rectangle.Empty, maze.TreeCells[x, y]);
        Assert.Equal(new Rectangle(x * 120, y * 120, 120, 120), maze.PathCells[x, y]);
        Assert.True(flight.IsFinished);
    }

    [Fact]
    public void NarrowShotPassesAdjacentWallsAndHitsAGhostDuringALongUpdate()
    {
        var maze = Floor();
        for (var x = 1; x < 8; x++)
        {
            maze.Cells[x, 2].Value = 1;
        }

        var flight = new FireballFlight(maze, new Vector2(180, 400), Direction.Right);
        var ghost = new Rectangle(600, 360, 120, 120);

        flight.Update(.8f, new[] { ghost });

        Assert.Equal(0, flight.HitGhostIndex);
        Assert.False(flight.DestroyedWall);
        Assert.All(Enumerable.Range(1, 7), x => Assert.Equal(1, maze.Cells[x, 2].Value));
        flight.Update(1f, Array.Empty<Rectangle>());
        Assert.True(flight.IsFinished);
    }

    [Fact]
    public void WallStopsTheShotBeforeAGhostAndOnlyOneWallIsDestroyed()
    {
        var maze = Floor();
        maze.Cells[3, 4].Value = 1;
        maze.Cells[4, 4].Value = 1;
        var flight = new FireballFlight(maze, new Vector2(180, 540), Direction.Right);

        flight.Update(1f, new[] { new Rectangle(600, 480, 120, 120) });

        Assert.Equal(-1, flight.HitGhostIndex);
        Assert.Equal(0, maze.Cells[3, 4].Value);
        Assert.Equal(1, maze.Cells[4, 4].Value);
    }

    [Fact]
    public void BoundaryWallsAbsorbFireWithoutOpeningTheMaze()
    {
        var maze = Floor();
        var flight = new FireballFlight(maze, new Vector2(180, 540), Direction.Left);

        flight.Update(.5f, Array.Empty<Rectangle>());

        Assert.True(flight.HasImpacted);
        Assert.False(flight.DestroyedWall);
        Assert.Equal(-1, maze.Cells[0, 4].Value);
        Assert.NotEqual(Rectangle.Empty, maze.TreeCells[0, 4]);
    }

    [Fact]
    public void FlightSpeedDoesNotDependOnFrameCount()
    {
        var once = new FireballFlight(Floor(), new Vector2(180, 540), Direction.Right);
        var many = new FireballFlight(Floor(), new Vector2(180, 540), Direction.Right);
        once.Update(.3f, Array.Empty<Rectangle>());
        for (var i = 0; i < 30; i++)
        {
            many.Update(.01f, Array.Empty<Rectangle>());
        }

        Assert.InRange(Vector2.Distance(once.Position, many.Position), 0, .01f);
        Assert.False(once.HasImpacted);
    }

    [Fact]
    public void JumpDodgesOnlyWhileAirborneAndCannotChainBeforeCooldown()
    {
        var jump = new JumpState();
        Assert.True(jump.TryStart());
        Assert.False(jump.TryStart());
        Assert.True(jump.IsAirborne);
        jump.Update(.325f);
        Assert.InRange(jump.Height, 63.9f, 64.1f);
        jump.Update(.325f);
        Assert.False(jump.IsAirborne);
        Assert.Equal(0, jump.Height);
        Assert.False(jump.TryStart());
        jump.Update(1f);
        Assert.True(jump.TryStart());
    }
}
