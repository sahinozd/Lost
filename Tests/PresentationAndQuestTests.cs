using Lost.Shared.Entities;
using Lost.Shared.Helper;
using Lost.Shared.Level;
using Lost.Shared.Screens;
using Lost.Specific;
using Microsoft.Xna.Framework;

namespace Lost.Tests;

public class PresentationAndQuestTests
{
    [Theory]
    [InlineData(Direction.Up, Direction.Down)]
    [InlineData(Direction.Down, Direction.Up)]
    [InlineData(Direction.Left, Direction.Right)]
    [InlineData(Direction.Right, Direction.Left)]
    [InlineData(Direction.None, Direction.None)]
    public void MirrorCurseReversesOnlyMovementWhileActive(Direction input, Direction reversed)
    {
        var curse = new MovementCurse();
        Assert.Equal(input, curse.Transform(input));
        Assert.True(curse.TryApply());
        Assert.Equal(reversed, curse.Transform(input));
        curse.Update(4f);
        Assert.False(curse.IsActive);
        Assert.Equal(input, curse.Transform(input));
    }

    [Fact]
    public void MirrorContactsCannotStackOrRefreshAnActiveCurse()
    {
        var curse = new MovementCurse();
        curse.TryApply();
        curse.Update(3.9f);
        Assert.False(curse.TryApply());
        curse.Update(.11f);
        Assert.False(curse.IsActive);
        Assert.True(curse.TryApply());
        curse.Update(30);
        Assert.False(curse.IsActive);
    }

    [Fact]
    public void OnlyAnUnrescuedSpiritCleansesTheMovementCurse()
    {
        var maze = new Maze(GenericsHelper.GetMazeCellArray(new Storage().Deserialize(LevelType.Level1)), 3f);
        var spirit = LostLightQuest.SelectCells(maze.Cells, maze.Start, maze.End, Array.Empty<Point>())[0];
        var quest = new LostLightQuest(maze, Array.Empty<Point>());
        var curse = new MovementCurse();
        curse.TryApply();
        Assert.False(quest.TryCollect(maze.Start, curse));
        Assert.True(curse.IsActive);
        Assert.True(quest.TryCollect(spirit, curse));
        Assert.False(curse.IsActive);
        curse.TryApply();
        Assert.False(quest.TryCollect(spirit, curse));
        Assert.True(curse.IsActive);
    }

    [Fact]
    public void BanishmentChainCapsItsRewardAndExpiresWithoutLosingEarnedCoins()
    {
        var chain = new BanishmentStreak();
        Assert.Equal(5, chain.Register());
        chain.Update(11.9f);
        Assert.Equal(10, chain.Register());
        Assert.Equal(15, chain.Register());
        Assert.Equal(15, chain.Register());
        Assert.Equal(3, chain.Count);
        Assert.Equal(45, chain.Coins);
        chain.Update(12f);
        Assert.Equal(0, chain.Count);
        Assert.Equal(5, chain.Register());
        Assert.Equal(50, chain.Coins);
    }

    [Theory]
    [InlineData(50, 0, 3)]
    [InlineData(50, 2, 2)]
    [InlineData(51, 0, 2)]
    [InlineData(51, 2, 1)]
    public void GhostStarRequiresNoRemainingGhosts(int elapsedSeconds, int remainingGhosts, int expected)
    {
        Assert.Equal(expected, LevelCompletedScreen.CalculateStars(TimeSpan.FromSeconds(100),
            TimeSpan.FromSeconds(elapsedSeconds), remainingGhosts));
    }

    [Theory]
    [InlineData(1200, 40, 240, 150)]
    [InlineData(600, 150, 780, 80)]
    [InlineData(70, 32, 240, 150)]
    public void TextFitsBothDimensionsAndDoesNotGrow(int textWidth, int textHeight, int width, int height)
    {
        var scale = UiText.FitScale(new Vector2(textWidth, textHeight), new Rectangle(0, 0, width, height), .85f);
        Assert.InRange(scale, 0.001f, .85f);
        Assert.True(textWidth * scale <= width - 24 + .001f);
        Assert.True(textHeight * scale <= height - 24 + .001f);
    }

    [Theory]
    [InlineData(LevelType.Level1)]
    [InlineData(LevelType.Level2)]
    [InlineData(LevelType.Level3)]
    [InlineData(LevelType.Level4)]
    [InlineData(LevelType.Level5)]
    [InlineData(LevelType.Level6)]
    [InlineData(LevelType.Level7)]
    [InlineData(LevelType.Level8)]
    [InlineData(LevelType.Level9)]
    public void EachMazeHasThreeSpacedReachableOptionalLights(LevelType level)
    {
        var cells = GenericsHelper.GetMazeCellArray(new Storage().Deserialize(level));
        var maze = new Maze(cells, 3f);
        var occupied = new[] { new Point(3, 1), new Point(5, 3) };
        var lights = LostLightQuest.SelectCells(cells, maze.Start, maze.End, occupied);
        Assert.Equal(3, lights.Count);
        foreach (var light in lights)
        {
            Assert.Equal(0, cells[light.X, light.Y].Value);
            Assert.DoesNotContain(light, occupied);
            Assert.NotEqual(maze.Start, light);
            Assert.NotEqual(maze.End, light);
            foreach (var other in lights.Where(p => p != light))
            {
                Assert.True(Math.Abs(light.X - other.X) + Math.Abs(light.Y - other.Y) >= 6);
            }
        }

        var reachable = new HashSet<Point> { maze.Start };
        var queue = new Queue<Point>();
        queue.Enqueue(maze.Start);
        while (queue.TryDequeue(out var current))
        {
            foreach (var offset in new[] { new Point(1, 0), new Point(-1, 0), new Point(0, 1), new Point(0, -1) })
            {
                var next = current + offset;
                if (next.X >= 0 && next.Y >= 0 && next.X < maze.HorizontalCells && next.Y < maze.VerticalCells &&
                    cells[next.X, next.Y].Value == 0 && reachable.Add(next))
                {
                    queue.Enqueue(next);
                }
            }
        }
        Assert.All(lights, light => Assert.Contains(light, reachable));
    }

    [Fact]
    public void ARescuedLightCannotBeClaimedTwiceAndTheFinalOneExtendsReveal()
    {
        var maze = new Maze(GenericsHelper.GetMazeCellArray(new Storage().Deserialize(LevelType.Level1)), 3f);
        var lights = LostLightQuest.SelectCells(maze.Cells, maze.Start, maze.End, Array.Empty<Point>());
        var quest = new LostLightQuest(maze, Array.Empty<Point>());
        Assert.True(quest.TryCollect(lights[0]));
        Assert.False(quest.TryCollect(lights[0]));
        Assert.Equal(1, quest.Collected);
        Assert.Equal(5f, quest.RevealSeconds);
        Assert.False(quest.IsComplete);
        Assert.True(quest.TryCollect(lights[1]));
        Assert.True(quest.TryCollect(lights[2]));
        Assert.True(quest.IsComplete);
        Assert.Equal(18f, quest.RevealSeconds);
        Assert.False(quest.TryCollect(lights[2]));
    }
}
