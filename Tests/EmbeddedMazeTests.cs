using Lost.Shared.Entities;
using Lost.Shared.Entities.Characters;
using Lost.Shared.Helper;
using Lost.Shared.Level;
using Lost.Specific;
using Microsoft.Xna.Framework;

namespace Lost.Tests;

public class EmbeddedMazeTests
{
    [Theory]
    [InlineData(LevelType.Level3, 1, 31, false)]
    [InlineData(LevelType.Level3, 1, 27, true)]
    [InlineData(LevelType.Level4, 27, 45, false)]
    [InlineData(LevelType.Level4, 27, 37, true)]
    [InlineData(LevelType.Level3, -1, 1, false)]
    [InlineData(LevelType.Level3, 0, 0, false)]
    public void CreatureBoundsMustFitAPathInsideTheActualMaze(LevelType level, int x, int y, bool expected)
    {
        var maze = new Maze(GenericsHelper.GetMazeCellArray(new Storage().Deserialize(level)), 4);
        Assert.Equal(expected, GhostTactics.CanOccupy(maze, new Rectangle(x * 120, y * 120, 120, 120)));
    }

    [Fact]
    public void CreatureCannotStepPartwayThroughABoundaryOrWall()
    {
        var maze = new Maze(GenericsHelper.GetMazeCellArray(new Storage().Deserialize(LevelType.Level3)), 4);
        Assert.True(GhostTactics.CanOccupy(maze, new Rectangle(0, 120, 120, 120)));
        Assert.False(GhostTactics.CanOccupy(maze, new Rectangle(-3, 120, 120, 120)));
        Assert.False(GhostTactics.CanOccupy(maze, new Rectangle(0, 117, 120, 120)));
        Assert.False(GhostTactics.CanOccupy(maze, new Rectangle(0, 123, 120, 120)));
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
    public void SharedAssemblyContainsPlayableMaze(LevelType level)
    {
        var maze = new Storage().Deserialize(level);
        Assert.NotEmpty(maze);
        Assert.NotEmpty(maze[0]);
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
    public void EncountersAreReachableAwayFromEntryExitAndOccupiedCells(LevelType level)
    {
        var maze = new Maze(GenericsHelper.GetMazeCellArray(new Storage().Deserialize(level)), 4);
        var distances = Maze.GetPathDistances(maze.Cells, maze.Start);
        var occupied = new List<Point> { new Point(3, 1), new Point(5, 3) };
        foreach (var target in new[] { 12, 24, 48, 36 })
        {
            var cell = EncounterPlacement.FindCell(maze, occupied, target);
            Assert.True(distances[cell] >= 8);
            Assert.DoesNotContain(cell, occupied);
            Assert.NotEqual(maze.Start, cell);
            Assert.NotEqual(maze.End, cell);
            occupied.Add(cell);
        }
        var cache = EncounterPlacement.FindCell(maze, occupied, 32);
        var guardian = EncounterPlacement.FindGuardianCell(maze, occupied, cache);
        Assert.InRange(Maze.GetPathDistances(maze.Cells, cache)[guardian], 3, 6);
        Assert.True(distances[guardian] >= 8);
        Assert.DoesNotContain(guardian, occupied);
        Assert.NotEqual(cache, guardian);
        Assert.NotEqual(maze.End, guardian);
        occupied.Add(cache);
        occupied.Add(guardian);
        Assert.Equal(3, LostLightQuest.SelectCells(maze.Cells, maze.Start, maze.End, occupied).Count);
        Assert.Throws<InvalidOperationException>(() => EncounterPlacement.FindCell(maze, distances.Keys, 12));
        Assert.Throws<InvalidOperationException>(() => EncounterPlacement.FindGuardianCell(maze, distances.Keys, cache));
    }

    [Fact]
    public void CreaturePenaltiesImmediatelyClampTheTimerAndEndAnExhaustedRun()
    {
        var timer = new LevelTimer(6);
        timer.Stop();
        timer.Add(TimeSpan.FromSeconds(-8));
        Assert.Equal(TimeSpan.Zero, timer.GetTime());
        Assert.Equal("00:00", timer.GetTimeString());
        Assert.True(timer.TimeUp);
        Assert.False(timer.IsStarted());
    }
}
