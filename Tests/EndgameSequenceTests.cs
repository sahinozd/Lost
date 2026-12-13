using Lost.Shared.Entities;
using Lost.Shared.Level;

namespace Lost.Tests;

public class EndgameSequenceTests
{
    [Theory]
    [InlineData(LevelType.Level9, true, true)]
    [InlineData(LevelType.Level9, false, false)]
    [InlineData(LevelType.Level8, true, false)]
    [InlineData(LevelType.Level1, true, false)]
    [InlineData(LevelType.LevelRandom, true, false)]
    public void EndingRequiresVictoryInTheLastNumberedLevel(LevelType level, bool won, bool expected) =>
        Assert.Equal(expected, EndgameSequence.ShouldPlay(level, won));

    [Fact]
    public void MovieShowsTheDefeatThenEscapeThenHomeBeforeFinishing()
    {
        var movie = new EndgameSequence();
        Assert.Equal(EndgameStage.LastGuardian, movie.Stage);
        movie.Update(5f);
        Assert.Equal(0, movie.BossDefeat);
        movie.Update(5f);
        Assert.Equal(1, movie.BossDefeat);
        Assert.Equal(EndgameStage.Escape, movie.Stage);
        Assert.False(movie.IsFinished);
        movie.Update(13);
        Assert.Equal(1, movie.Escape);
        Assert.Equal(EndgameStage.Home, movie.Stage);
        movie.Update(6.99f);
        Assert.False(movie.IsFinished);
        Assert.InRange(movie.Opacity, 0, .02f);
        movie.Update(.01f);
        Assert.True(movie.IsFinished);
        Assert.Equal(0, movie.Opacity);
    }

    [Fact]
    public void LongFramesFinishOnceAtTheSameFinalStateAsSmallFrames()
    {
        var whole = new EndgameSequence();
        var steps = new EndgameSequence();
        whole.Update(60);
        for (var i = 0; i < 300; i++) steps.Update(.1f);
        Assert.True(whole.IsFinished);
        Assert.Equal(whole.Stage, steps.Stage);
        Assert.Equal(whole.Dawn, steps.Dawn);
        Assert.InRange(steps.Age, EndgameSequence.Duration - .001f, EndgameSequence.Duration);
        whole.Update(30);
        Assert.Equal(EndgameSequence.Duration, whole.Age);
    }

    [Theory]
    [InlineData(-1f)]
    [InlineData(float.NaN)]
    [InlineData(float.PositiveInfinity)]
    public void InvalidElapsedTimeIsRejected(float elapsed) =>
        Assert.Throws<ArgumentOutOfRangeException>(() => new EndgameSequence().Update(elapsed));
}
