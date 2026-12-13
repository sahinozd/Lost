using Lost.Shared.Entities;
using Lost.Shared.Entities.Characters;
using Lost.Shared.Helper;
using Lost.Shared.Level;
using Lost.Shared.Screens;
using Lost.Specific;
using Microsoft.Xna.Framework;

namespace Lost.Tests;

public class PresentationAndQuestTests
{
    private sealed class DefaultAnimatedGhost : BaseGhost
    {
        public DefaultAnimatedGhost() : base(null!, new Maze(new MazeCell[1, 1] { { new MazeCell() } }, 4))
        {
        }

        public Rectangle CurrentSource => FrameSource;
        public void Advance(float seconds) =>
            AdvanceAnimation(new GameTime(TimeSpan.Zero, TimeSpan.FromSeconds(seconds)));
    }

    private sealed class AnimatedGhost : BaseGhost
    {
        private readonly int _frames;
        private readonly float _duration;
        protected override int FrameCount => _frames;
        protected override int FramesPerRow => _frames == 16 ? 8 : 4;
        protected override float FrameDuration => _duration;
        public int CurrentFrame => FrameIndex;
        public Rectangle CurrentSource => FrameSource;

        public AnimatedGhost(int frames, float duration)
            : base(null!, new Maze(new MazeCell[1, 1] { { new MazeCell() } }, 4))
        {
            _frames = frames;
            _duration = duration;
        }

        public void Advance(float seconds) =>
            AdvanceAnimation(new GameTime(TimeSpan.Zero, TimeSpan.FromSeconds(seconds)));
    }

    [Theory]
    [InlineData(4, .1f, .52f, 1)]
    [InlineData(16, .04f, .53f, 13)]
    [InlineData(16, .04f, .66f, 0)]
    public void CreatureAnimationUsesItsOwnFrameCountAndWraps(int frames, float duration, float elapsed, int expected)
    {
        var whole = new AnimatedGhost(frames, duration);
        var steps = new AnimatedGhost(frames, duration);
        whole.Advance(elapsed);
        for (var i = 0; i < 10; i++)
        {
            steps.Advance(elapsed / 10);
        }

        Assert.Equal(expected, whole.CurrentFrame);
        Assert.Equal(whole.CurrentFrame, steps.CurrentFrame);
    }

    [Fact]
    public void CreatureAnimationContinuesOnTheSecondSpriteSheetRow()
    {
        var creature = new AnimatedGhost(16, .04f);
        creature.Advance(.33f);
        Assert.Equal(new Rectangle(0, 256, 256, 256), creature.CurrentSource);
        creature.Advance(.28f);
        Assert.Equal(new Rectangle(1792, 256, 256, 256), creature.CurrentSource);
        creature.Advance(.04f);
        Assert.Equal(new Rectangle(0, 0, 256, 256), creature.CurrentSource);
    }

    [Fact]
    public void GhostAnimationUsesBothRowsAndLoops()
    {
        var ghost = new DefaultAnimatedGhost();
        ghost.Advance(.441f);
        Assert.Equal(new Rectangle(0, 256, 256, 256), ghost.CurrentSource);
        ghost.Advance(.44f);
        Assert.Equal(new Rectangle(0, 0, 256, 256), ghost.CurrentSource);
    }

    [Fact]
    public void LargerCharacterArtworkKeepsItsGroundContact()
    {
        var ground = new Rectangle(100, 200, 120, 120);
        var visual = CharacterVisuals.Bounds(ground);
        Assert.Equal(150, visual.Width);
        Assert.Equal(150, visual.Height);
        Assert.Equal(ground.Center.X, visual.Center.X);
        Assert.Equal(ground.Bottom, visual.Bottom);
    }

    [Theory]
    [InlineData(0, 0, 120, 120, 30, 30, 60, 60)]
    [InlineData(-11, 7, 101, 81, 14, 27, 50, 40)]
    public void VisitedFootprintIsHalfSizeAndCentered(int x, int y, int width, int height,
        int expectedX, int expectedY, int expectedWidth, int expectedHeight)
    {
        Assert.Equal(new Rectangle(expectedX, expectedY, expectedWidth, expectedHeight),
            Ground.TraceBounds(new Rectangle(x, y, width, height)));
    }

    [Fact]
    public void HauntingsAreBriefAndHappenAtMostTwice()
    {
        var haunting = new Haunting(LevelType.Level3);
        haunting.Update(23.9f);
        Assert.Equal(0, haunting.MomentsSeen);
        haunting.Update(.1f);
        Assert.Equal(1, haunting.MomentsSeen);
        Assert.Equal(3, haunting.ApparitionSeconds);
        haunting.Update(3);
        Assert.Equal(0, haunting.ApparitionSeconds);
        haunting.Update(49);
        Assert.Equal(2, haunting.MomentsSeen);
        haunting.Update(100);
        Assert.Equal(2, haunting.MomentsSeen);
        Assert.Equal(0, haunting.ApparitionSeconds);
    }

    [Fact]
    public void HauntingRejectsInvalidTime()
    {
        var haunting = new Haunting(LevelType.Level1);
        Assert.Throws<ArgumentOutOfRangeException>(() => haunting.Update(-1));
        Assert.Throws<ArgumentOutOfRangeException>(() => haunting.Update(float.NaN));
    }

    [Fact]
    public void CacheCanBeJumpedOverAndRewardsOnlyItsFirstOpening()
    {
        var cache = new HauntedCacheState();
        Assert.False(cache.TryOpen(true));
        Assert.False(cache.Advance(10, true));
        Assert.True(cache.TryOpen(false));
        Assert.False(cache.TryOpen(false));
        Assert.False(cache.Advance(1, true));
        Assert.True(cache.Advance(1, true));
        Assert.False(cache.Advance(10, true));
    }

    [Fact]
    public void AwakenedGuardianWaitsForAClearRuneWithoutRestartingItsWarning()
    {
        var cache = new HauntedCacheState();
        cache.TryOpen(false);
        Assert.False(cache.Advance(20, false));
        Assert.Equal(0, cache.SecondsLeft);
        Assert.False(cache.HasAwakened);
        Assert.False(cache.TryOpen(false));
        Assert.True(cache.Advance(0, true));
        Assert.False(cache.Advance(0, true));
    }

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

    [Fact]
    public void ThirdBanishmentAwardsOneFireballPerChain()
    {
        var chain = new BanishmentStreak();
        chain.Register();
        Assert.False(chain.MagicAwarded);
        chain.Register();
        Assert.False(chain.MagicAwarded);
        chain.Register();
        Assert.True(chain.MagicAwarded);
        chain.Register();
        Assert.False(chain.MagicAwarded);
        Assert.Equal(1, chain.MagicEarned);
        chain.Update(12f);
        chain.Register();
        chain.Register();
        chain.Register();
        Assert.True(chain.MagicAwarded);
        Assert.Equal(2, chain.MagicEarned);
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
    [InlineData(3, .49f, 0)]
    [InlineData(3, .5f, 1)]
    [InlineData(3, 1f, 2)]
    [InlineData(3, 2f, 3)]
    [InlineData(1, 10f, 1)]
    [InlineData(0, 10f, 0)]
    public void ResultStarsRevealOverTimeWithoutExceedingEarnedStars(int earned, float seconds, int expected)
    {
        Assert.Equal(expected, LevelCompletedScreen.CalculateVisibleStars(earned, seconds));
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
