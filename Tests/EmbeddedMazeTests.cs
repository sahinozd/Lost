using Lost.Shared.Entities;
using Lost.Shared.Helper;
using Lost.Shared.Level;
using Lost.Specific;
using Microsoft.Xna.Framework;

namespace Lost.Tests;

public class EmbeddedMazeTests
{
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
        Assert.Equal(3, LostLightQuest.SelectCells(maze.Cells, maze.Start, maze.End, occupied).Count);
        Assert.Throws<InvalidOperationException>(() => EncounterPlacement.FindCell(maze, distances.Keys, 12));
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
