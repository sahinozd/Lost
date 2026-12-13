using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Audio;
using Microsoft.Xna.Framework.Graphics;

namespace Lost.Shared.Entities.Characters;

public class BaseGhost : BaseEntity
{
    // define the size of our animation frame
    private const int FrameHeight = 256;
    private const int FrameWidth = 256;
    private readonly Random _random;
    protected virtual float Speed => 3f;
    private Direction _currentDir;
    // an index of the current frame being shown
    protected int FrameIndex;
    // the elapsed amount of time the frame has been shown for
    protected float Time;
    private float _visualAge;

    /// <summary>
    /// Sets up a ghost with the shared game state and maze.
    /// </summary>
    /// <param name="propertyBag">The shared game state, assets and services.</param>
    /// <param name="maze">The maze whose cells, positions and bounds are used.</param>
    public BaseGhost(GamePropertyBag propertyBag, Maze maze)
        : base(propertyBag, maze)
    {
        Alpha = 1.0f;
        _random = new Random();
    }

    public Rectangle Cell { get; set; }
    public bool IsDead { get; set; }
    public bool IsHit { get; set; }
    protected bool Intersects { get; set; }
    protected float Alpha { get; set; }
    private bool StopMoving { get; set; }
    protected virtual float ChaseChance { get { return 0f; } }
    protected virtual Color Tint => Color.White;
    protected virtual Color AuraColor => new Color(123, 203, 224);
    protected virtual bool Floats => true;
    protected virtual bool IsSpectral => true;
    protected virtual int FrameCount => 16;
    protected virtual int FramesPerRow => 8;
    protected virtual float FrameDuration => 0.055f;
    protected Rectangle FrameSource => new Rectangle(FrameIndex % FramesPerRow * FrameWidth,
        FrameIndex / FramesPerRow * FrameHeight, FrameWidth, FrameHeight);

    protected void PrepareCellRandom()
    {
        do
        {
            var x = _random.Next(0, Maze.HorizontalCells - 1);
            var y = _random.Next(0, Maze.VerticalCells - 1);

            if (Maze.Cells[x, y].Value == 0)
            {
                Cell = new Rectangle((x * Maze.DefaultHorizontalCellSize), (y * Maze.DefaultVerticalCellSize), Maze.DefaultHorizontalCellSize, Maze.DefaultVerticalCellSize);
            }
        } while (Cell == new Rectangle(0, 0, 0, 0));
    }

    protected void PrepareCellSpecific(int x, int y)
    {
        var cell = new Rectangle(x * Maze.DefaultHorizontalCellSize, y * Maze.DefaultVerticalCellSize,
            Maze.DefaultHorizontalCellSize, Maze.DefaultVerticalCellSize);
        if (!GhostTactics.CanOccupy(Maze, cell))
        {
            throw new ArgumentOutOfRangeException(nameof(x), $"Creature spawn ({x}, {y}) is outside a maze path.");
        }
        Cell = cell;
    }

    /// <summary>
    /// Draws the creature's drifting animation, shadow, eerie aura and fade.
    /// </summary>
    public virtual void Draw()
    {
        DrawMoving();
    }

    private void DrawMoving()
    {
        // Calculate the source rectangle of the current frame.
        var source = FrameSource;
        var effect = SpriteEffects.None;
        if (_currentDir == Direction.Left)
        {
            effect = SpriteEffects.None;
        }
        else if (_currentDir == Direction.Right)
        {
            effect = SpriteEffects.FlipHorizontally;
        }

        var batch = PropertyBag.SpriteBatch;
        var phase = _visualAge * 2.6f + Cell.X * .004f + Cell.Y * .002f;
        var bob = Floats ? -7f - (float)Math.Sin(phase) * 5f
            : -(1f + (float)Math.Sin(_visualAge * 10f)) * 1.5f;
        var destination = new Rectangle(Cell.X, Cell.Y + (int)bob, Cell.Width, Cell.Height);
        var shadow = new Rectangle(Cell.X + Cell.Width / 5, Cell.Bottom - Cell.Height / 5,
            Cell.Width * 3 / 5, Cell.Height / 5);
        batch.Draw(PropertyBag.Content.FireGlow, shadow, Color.Black * (Alpha * .42f));
        if (IsSpectral)
        {
            var haze = new Rectangle(destination.X - Cell.Width / 5, destination.Y - Cell.Height / 5,
                Cell.Width * 7 / 5, Cell.Height * 7 / 5);
            batch.Draw(PropertyBag.Content.FireGlow, haze, Color.Black * (Alpha * .28f));
            batch.Draw(PropertyBag.Content.FireGlow, haze, AuraColor * (Alpha * .10f));
        }
        var pulse = .13f + (float)Math.Sin(_visualAge * 2f) * .025f;
        batch.Draw(PropertyBag.Content.FireGlow, destination, AuraColor * (Alpha * pulse));
        if (IsSpectral)
        {
            for (var i = 0; i < 3; i++)
            {
                var drift = (float)Math.Sin(phase + i * 2f);
                var wisp = new Rectangle(Cell.X + Cell.Width * (i + 1) / 4 - Cell.Width / 8 + (int)(drift * 5),
                    Cell.Bottom - Cell.Height / 5 + (int)(drift * 4), Cell.Width / 4, Cell.Height / 3);
                batch.Draw(PropertyBag.Content.FireGlow, wisp, AuraColor * (Alpha * .16f));
            }
        }
        var angle = (float)Math.Sin(phase) * (Floats ? .035f : .025f);
        var anchor = new Vector2(Cell.Center.X, Cell.Bottom + bob);
        var breathe = IsSpectral ? (float)Math.Sin(phase * 1.3f) * .035f : 0f;
        var visual = CharacterVisuals.Bounds(Cell);
        var scale = new Vector2(visual.Width / (float)FrameWidth * (1f + breathe),
            visual.Height / (float)FrameHeight * (1f - breathe));
        batch.Draw(Texture, anchor, source, Tint * Alpha, angle,
            new Vector2(FrameWidth / 2f, FrameHeight), scale, effect, 0f);
    }

    protected void Dissolve()
    {
        if (Alpha > 0.0f)
        {
            Alpha -= 0.007f;
        }
        else
        {
            IsDead = true;
        }
    }

    protected void DieInstantly()
    {
        Alpha = 0.0f;
        IsDead = true;
    }

    /// <summary>
    /// Updates the ghost's animation, movement and contact with the wizard.
    /// </summary>
    /// <param name="gameTime">Timing information for the current frame.</param>
    /// <param name="w">The wizard whose position and gameplay state are checked.</param>
    public virtual void Update(GameTime gameTime, Wizard w)
    {
        AdvanceAnimation(gameTime);

        IntersectsWithWizard(w);
        if (Intersects && !IsHit)
        {
            if (PropertyBag.GameSound.GhostDissapearingSoundState != SoundState.Playing && Alpha >= 1.0f)
            {
                PropertyBag.GameSound.PlayGhostDisappear();
            }

            Dissolve();
        }
        else
        {
            // otherwise Move
            Move(w);
        }
    }

    protected void AdvanceAnimation(GameTime time)
    {
        var elapsed = (float)time.ElapsedGameTime.TotalSeconds;
        _visualAge += elapsed;
        Time += elapsed;
        while (Time >= FrameDuration)
        {
            FrameIndex = (FrameIndex + 1) % FrameCount;
            Time -= FrameDuration;
        }
    }

    /// <summary>
    /// Stops the ghost from moving and starts its disappearance.
    /// </summary>
    public void Stop()
    {
        StopMoving = true;
        Dissolve();
    }

    /// <summary>
    /// Moves the ghost along an available path, choosing whether to wander or pursue the wizard.
    /// </summary>
    /// <param name="wizard">The wizard whose position and gameplay state are checked.</param>
    public void Move(Wizard wizard)
    {
        Vector2 position;

        if (!StopMoving)
        {
            var threat = this is MazeCreature { Kind: CreatureKind.Bat }
                ? wizard.Fireball.Where(ball => ball.IsFlying &&
                    Vector2.DistanceSquared(Cell.Center.ToVector2(), ball.Cell.Center.ToVector2()) < 220f * 220f)
                    .OrderBy(ball => Vector2.DistanceSquared(Cell.Center.ToVector2(), ball.Cell.Center.ToVector2()))
                    .FirstOrDefault()
                : null;
            var options = CheckDirectionsToMove(threat != null);
            var dir = threat != null
                ? GhostTactics.Flee(options, Cell.Center, threat.Cell.Center, Maze.DefaultHorizontalCellSize)
                : GhostTactics.ChooseDirection(options, Cell.Center,
                    wizard.Cell.Center, Maze.DefaultHorizontalCellSize, ChaseChance, _random);
            if (dir == Direction.None)
            {
                return;
            }

            switch (dir)
            {
                case Direction.Left:
                    position = new Vector2(Cell.X - Speed, Cell.Y);
                    break;
                case Direction.Right:
                    position = new Vector2(Cell.X + Speed, Cell.Y);
                    break;
                case Direction.Up:
                    position = new Vector2(Cell.X, Cell.Y - Speed);
                    break;
                case Direction.Down:
                    position = new Vector2(Cell.X, Cell.Y + Speed);
                    break;
                default:
                    position = new Vector2(Cell.X, Cell.Y);
                    break;
            }

            _currentDir = dir;
        }
        else
        {
            position = new Vector2(Cell.X, Cell.Y);
        }

        Cell = new Rectangle((int)position.X, (int)position.Y, Cell.Width, Cell.Height);
    }

    private List<Direction> CheckDirectionsToMove(bool allowReverse)
    {
        var options = new List<Direction>();
        var toLeft = new Rectangle((int)(Cell.X - Speed), Cell.Y, Cell.Width, Cell.Height);
        var toRight = new Rectangle((int)(Cell.X + Speed), Cell.Y, Cell.Width, Cell.Height);
        var toUp = new Rectangle(Cell.X, (int)(Cell.Y - Speed), Cell.Width, Cell.Height);
        var toDown = new Rectangle(Cell.X, (int)(Cell.Y + Speed), Cell.Width, Cell.Height);

        if (GhostTactics.CanOccupy(Maze, toLeft))
        {
            options.Add(Direction.Left);
        }

        if (GhostTactics.CanOccupy(Maze, toRight))
        {
            options.Add(Direction.Right);
        }

        if (GhostTactics.CanOccupy(Maze, toUp))
        {
            options.Add(Direction.Up);
        }

        if (GhostTactics.CanOccupy(Maze, toDown))
        {
            options.Add(Direction.Down);
        }

        if (options.Count > 1 && !allowReverse)
        {
            switch (_currentDir)
            {
                case Direction.Left:
                    options.Remove(Direction.Right);
                    break;
                case Direction.Right:
                    options.Remove(Direction.Left);
                    break;
                case Direction.Up:
                    options.Remove(Direction.Down);
                    break;
                case Direction.Down:
                    options.Remove(Direction.Up);
                    break;
            }
        }
        return options;
    }

    protected bool IntersectsWithWizard(Wizard w)
    {
        if (w.Jump.IsAirborne || IsDead || IsHit)
        {
            return Intersects;
        }

        if (WouldTouchWizard(w))
        {
            if (!Intersects && !IsHit)
            {
                PropertyBag.Haptics.Play(HapticEvent.GhostContact);
                w.HitReaction.Trigger(w.Cell.Center.ToVector2() - Cell.Center.ToVector2());
            }
            Intersects = true;
        }
        return Intersects;
    }

    /// <summary>
    /// Checks whether an active creature could make new contact with the wizard.
    /// </summary>
    /// <param name="wizard">The wizard whose ground position is checked.</param>
    /// <returns>True when their contact areas overlap and the creature has not already attacked.</returns>
    public bool WouldTouchWizard(Wizard wizard)
    {
        if (IsDead || IsHit || Intersects)
        {
            return false;
        }
        var playerBounds = new Rectangle(wizard.Cell.Center.X - Maze.DefaultHorizontalCellSize / 4,
            wizard.Cell.Center.Y - Maze.DefaultVerticalCellSize / 4,
            Maze.DefaultHorizontalCellSize / 4, Maze.DefaultVerticalCellSize / 4);
        var creatureBounds = new Rectangle(Cell.Center.X - Maze.DefaultHorizontalCellSize / 4,
            Cell.Center.Y - Maze.DefaultVerticalCellSize / 4,
            Maze.DefaultHorizontalCellSize / 4, Maze.DefaultVerticalCellSize / 4);
        return playerBounds.Intersects(creatureBounds);
    }
}
