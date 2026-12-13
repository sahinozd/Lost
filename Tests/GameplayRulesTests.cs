using Lost.Shared.Entities;
using Lost.Shared.Entities.Characters;
using Lost.Shared.Storage;
using Microsoft.Xna.Framework;

namespace Lost.Tests;

public class GameplayRulesTests
{
    [Theory]
    [InlineData(true, 140)]
    [InlineData(false, 100)]
    public void RunCoinsAreSavedOnlyOnClear(bool cleared, int expectedBalance)
    {
        var data = new UserData { Coins = 100 };
        var coins = new RunCoins();
        coins.Earn(5);
        coins.Earn(35);
        Assert.Equal(100, data.Coins);
        Assert.Equal(40, coins.Settle(data, cleared));
        Assert.Equal(expectedBalance, data.Coins);
        Assert.Equal(0, coins.Pending);
        Assert.Throws<InvalidOperationException>(() => coins.Settle(data, cleared));
    }

    [Theory]
    [InlineData(100, 40, 25, 100, 15)]
    [InlineData(100, 10, 25, 85, 0)]
    [InlineData(5, 3, 25, 0, 0)]
    public void CoinPenaltyUsesRunCoinsBeforeSavedBalance(
        int saved, int earned, int penalty, int expectedSaved, int expectedPending)
    {
        var data = new UserData { Coins = saved };
        var coins = new RunCoins();
        coins.Earn(earned);
        coins.ApplyPenalty(data, penalty);
        Assert.Equal(expectedSaved, data.Coins);
        Assert.Equal(expectedPending, coins.Pending);
        coins.Settle(data, false);
        Assert.Equal(expectedSaved, data.Coins);
    }

    [Fact]
    public void ForfeitedCoinsCannotLeakIntoTheNextRun()
    {
        var data = new UserData { Coins = 10 };
        var firstRun = new RunCoins();
        firstRun.Earn(25);
        firstRun.Settle(data, false);
        var retry = new RunCoins();
        retry.Earn(5);
        retry.Settle(data, true);
        Assert.Equal(15, data.Coins);
        Assert.Throws<InvalidOperationException>(() => firstRun.Earn(1));
    }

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
    public void BatFleesAlongAvailablePathsAndCanReverse()
    {
        var choices = new[] { Direction.Right, Direction.Left, Direction.Up };
        Assert.Equal(Direction.Left, GhostTactics.Flee(choices, Point.Zero, new Point(100, 0), 120));
        Assert.Equal(Direction.Up, GhostTactics.Flee(new[] { Direction.Up }, Point.Zero, new Point(100, 0), 120));
        Assert.Equal(Direction.None, GhostTactics.Flee(Array.Empty<Direction>(), Point.Zero, Point.Zero, 120));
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
