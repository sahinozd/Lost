using Lost.Shared.Entities;
using Lost.Shared.Entities.Characters;
using Microsoft.Xna.Framework;

namespace Lost.Tests;

public class GameplayRulesTests
{
    [Theory]
    [InlineData(359, true)]
    [InlineData(360, false)]
    [InlineData(361, false)]
    public void NearbyThresholdExcludesTheBoundary(int distance, bool expected)
    {
        Assert.Equal(expected, DangerRules.IsNearby(Point.Zero, new Point(distance, 0)));
    }

    [Fact]
    public void ChasingGhostChoosesAnAvailableDirectionTowardsWizard()
    {
        var choices = new[] { Direction.Left, Direction.Up, Direction.Right };
        var direction = GhostTactics.ChooseDirection(choices, Point.Zero, new Point(200, 0), 120, 1f, new Random(1));
        Assert.Equal(Direction.Right, direction);
    }

    [Fact]
    public void GhostDoesNotChaseThroughUnavailableDirection()
    {
        var choices = new[] { Direction.Up, Direction.Down };
        var direction = GhostTactics.ChooseDirection(choices, Point.Zero, new Point(200, 0), 120, 1f, new Random(1));
        Assert.Contains(direction, choices);
    }

    [Fact]
    public void TrappedGhostDoesNotMove()
    {
        var direction = GhostTactics.ChooseDirection(Array.Empty<Direction>(), Point.Zero, Point.Zero, 120, 1f, new Random(1));
        Assert.Equal(Direction.None, direction);
    }

    [Fact]
    public void DistantGhostDoesNotStartChasing()
    {
        var choices = new[] { Direction.Left, Direction.Right };
        var actual = GhostTactics.ChooseDirection(choices, Point.Zero, new Point(481, 0), 120, 1f, new Random(0));
        var expected = choices[new Random(0).Next(choices.Length)];
        Assert.Equal(expected, actual);
    }
}
