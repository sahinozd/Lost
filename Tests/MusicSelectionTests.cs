using Lost.Shared.Entities;
using Lost.Shared.Level;

namespace Lost.Tests;

public class MusicSelectionTests
{
    [Theory]
    [InlineData(LevelType.None)]
    [InlineData(LevelType.Level10)]
    [InlineData(LevelType.LevelRandom)]
    public void NumberedSelectionRejectsLevelsWithoutANumberedScore(LevelType level)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => MusicThemes.ForLevel(level));
    }

    [Fact]
    public void RandomMazesNeverRepeatThePreviousThemeAndCanReachEveryTheme()
    {
        var choices = Enumerable.Range(1, 9).Select(i => MusicThemes.ForLevel((LevelType)i)).ToHashSet();
        var heard = new HashSet<string>();
        var random = new Random(473);
        foreach (var numberedTheme in choices)
        {
            var previous = numberedTheme;
            for (var i = 0; i < 100; i++)
            {
                var next = MusicThemes.ForRandomMaze(previous, random);
                Assert.Contains(next, choices);
                Assert.NotEqual(previous, next);
                heard.Add(next);
                previous = next;
            }
        }
        Assert.True(heard.SetEquals(choices));
    }
}
