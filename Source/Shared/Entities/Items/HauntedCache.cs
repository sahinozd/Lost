using System;
using System.Linq;
using Lost.Shared.Entities.Characters;
using Lost.Shared.Level;
using Microsoft.Xna.Framework;

namespace Lost.Shared.Entities.Items;

public sealed class HauntedCache : BaseItem
{
    private readonly LevelTimer _timer;
    private readonly Point _guardianCell;
    private readonly Rectangle _rune;
    private float _age;
    public HauntedCacheState State { get; } = new HauntedCacheState();
    public Rectangle Rune => _rune;

    /// <summary>
    /// Places optional cursed treasure and its nearby guardian rune in the maze.
    /// </summary>
    /// <param name="bag">The shared game state, assets and services.</param>
    /// <param name="maze">The maze that contains the treasure and its guardian.</param>
    /// <param name="timer">The countdown that receives the guardian's contact penalty.</param>
    /// <param name="cell">The treasure's position in maze coordinates.</param>
    /// <param name="guardianCell">The reserved guardian position in maze coordinates.</param>
    public HauntedCache(GamePropertyBag bag, Maze maze, LevelTimer timer, Point cell, Point guardianCell)
        : base(bag, maze)
    {
        _timer = timer;
        _guardianCell = guardianCell;
        PrepareCellSpecific(cell.X, cell.Y);
        _rune = new Rectangle(guardianCell.X * maze.DefaultHorizontalCellSize,
            guardianCell.Y * maze.DefaultVerticalCellSize,
            maze.DefaultHorizontalCellSize, maze.DefaultVerticalCellSize);
    }

    /// <summary>
    /// Rewards opening the cache and awakens its guardian after a safe, visible warning.
    /// </summary>
    /// <param name="time">Timing information for the current frame.</param>
    /// <param name="wizard">The wizard who can open or jump over the cache.</param>
    /// <param name="ghosts">The creatures that receive the awakened guardian.</param>
    public void Update(GameTime time, Wizard wizard, LevelGhosts ghosts)
    {
        var elapsed = (float)time.ElapsedGameTime.TotalSeconds;
        _age += elapsed;
        if (Cell.Contains(wizard.Cell.Center) && State.TryOpen(wizard.Jump.IsAirborne))
        {
            var data = PropertyBag.UserData;
            PropertyBag.RunCoins.Earn(HauntedCacheState.CoinReward);
            data.OwnedFlames += HauntedCacheState.FireballReward;
            PropertyBag.UserData = data;
            PropertyBag.GameSound.PlayRelicAwakening();
            return;
        }

        var safe = Vector2.DistanceSquared(wizard.Cell.Center.ToVector2(), _rune.Center.ToVector2()) >=
            MathF.Pow(Math.Max(_rune.Width, _rune.Height) * 2f, 2) &&
            !ghosts.Items.Any(ghost => !ghost.IsDead && !ghost.IsHit && ghost.Cell.Intersects(_rune));
        if (State.Advance(elapsed, safe))
        {
            ghosts.Items.Add(new MazeCreature(PropertyBag, Maze, _timer, CreatureKind.Revenant, _guardianCell));
        }
    }

    /// <summary>
    /// Describes nearby treasure or its awakening warning without interrupting movement.
    /// </summary>
    /// <param name="wizardPosition">The wizard's center in world coordinates.</param>
    /// <returns>The nearby cache hint, or null when there is no warning to show.</returns>
    public string GetHint(Point wizardPosition)
    {
        if (State.HasOpened && !State.HasAwakened)
        {
            return State.SecondsLeft > 0
                ? $"+25 coins / +2 shots! Revenant in {Math.Ceiling(State.SecondsLeft)}s. Avoid the red rune!"
                : "Revenant ready! Step away from the red rune.";
        }
        if (!State.HasOpened && DangerRules.IsNearby(Cell.Center, wizardPosition))
        {
            return "Cursed cache: +25 coins / +2 shots, wakes a revenant. Jump to skip.";
        }
        return null;
    }

    /// <summary>
    /// Draws the golden cache and its treasure glow.
    /// </summary>
    public override void Draw()
    {
        var batch = PropertyBag.SpriteBatch;
        var glow = PropertyBag.Content.FireGlow;
        var ember = new Color(245, 104, 62);
        var pulse = 0.14f + (float)Math.Sin(_age * 2.5f) * 0.025f;
        batch.Draw(glow, Cell, Color.Gold * (State.HasOpened ? 0.04f : pulse));
        var body = new Rectangle(Cell.X + Cell.Width / 4, Cell.Y + Cell.Height / 2,
            Cell.Width / 2, Cell.Height / 3);
        batch.Draw(PropertyBag.Content.OrnatePanel, body, State.HasOpened ? Color.SlateGray : Color.Goldenrod);
        if (!State.HasOpened)
        {
            batch.Draw(PropertyBag.Content.PickupSparkle,
                new Rectangle(body.Center.X - 10, body.Y - 12, 20, 28), ember);
        }
    }

    /// <summary>
    /// Draws the guardian's red warning above the fog so it stays clearly visible.
    /// </summary>
    public void DrawWarningRune()
    {
        if (State.HasOpened && !State.HasAwakened)
        {
            var batch = PropertyBag.SpriteBatch;
            var glow = PropertyBag.Content.FireGlow;
            var ember = new Color(245, 104, 62);
            var pulse = 0.14f + (float)Math.Sin(_age * 2.5f) * 0.025f;
            batch.Draw(glow, _rune, ember * (pulse + 0.12f));
            var inset = _rune;
            inset.Inflate(-_rune.Width / 6, -_rune.Height / 6);
            var pixel = PropertyBag.Content.UiPixel;
            batch.Draw(pixel, new Rectangle(inset.X, inset.Y, inset.Width, 3), ember);
            batch.Draw(pixel, new Rectangle(inset.X, inset.Bottom - 3, inset.Width, 3), ember);
            batch.Draw(pixel, new Rectangle(inset.X, inset.Y, 3, inset.Height), ember);
            batch.Draw(pixel, new Rectangle(inset.Right - 3, inset.Y, 3, inset.Height), ember);
        }
    }
}
