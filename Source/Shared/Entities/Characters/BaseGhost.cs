using System;
using System.Collections.Generic;
using System.Linq;
using Lost.Shared.Helper;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Audio;
using Microsoft.Xna.Framework.Graphics;

namespace Lost.Shared.Entities.Characters;

public class BaseGhost : BaseEntity
{
    // total number of frames in our spritesheet
    protected const int TotalFrames = 4;
    // define the size of our animation frame
    private const int FrameHeight = 256;
    // duration of time to show each frame
    protected const float FrameTime = 0.1f;
    private const int FrameWidth = 256;
    private readonly Random _random;
    private readonly RectangleArrayHelper _rHelper;
    protected virtual float Speed => 3f;
    private Direction _currentDir;
    // an index of the current frame being shown
    protected int FrameIndex;
    // the elapsed amount of time the frame has been shown for
    protected float Time;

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
        _rHelper = new RectangleArrayHelper(Maze.DefaultHorizontalCellSize, Maze.DefaultVerticalCellSize, Maze.HorizontalCells, Maze.VerticalCells);
    }

    public Rectangle Cell { get; set; }
    public bool IsDead { get; set; }
    public bool IsHit { get; set; }
    protected bool Intersects { get; set; }
    protected float Alpha { get; set; }
    private bool StopMoving { get; set; }
    protected virtual float ChaseChance { get { return 0f; } }
    protected virtual Color Tint => Color.White;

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
        Cell = new Rectangle((x * Maze.DefaultHorizontalCellSize), (y * Maze.DefaultVerticalCellSize), Maze.DefaultHorizontalCellSize, Maze.DefaultVerticalCellSize);
    }

    /// <summary>
    /// Draws the ghost's current animation frame and fade.
    /// </summary>
    public virtual void Draw()
    {
        DrawMoving();
    }

    /// <summary>
    ///     Draw method
    /// </summary>
    private void DrawMoving()
    {
        // Calculate the source rectangle of the current frame.
        var source = new Rectangle(FrameIndex * FrameWidth, 0, FrameWidth, FrameHeight);
        var effect = SpriteEffects.None;
        if (_currentDir == Direction.Left)
        {
            effect = SpriteEffects.None;
        }
        else if (_currentDir == Direction.Right)
        {
            effect = SpriteEffects.FlipHorizontally;
        }

        PropertyBag.SpriteBatch.Draw(Texture, Cell, source, Tint * Alpha, 0f, Vector2.Zero, effect, 0f);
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
        Time += (float)gameTime.ElapsedGameTime.TotalSeconds;
        while (Time > FrameTime)
        {
            // Play the next frame in the SpriteSheet
            FrameIndex++;
            // reset elapsed time
            Time = 0f;
        }
        if (FrameIndex >= TotalFrames)
        {
            FrameIndex = 0;
        }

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
            var options = CheckDirectionsToMove();
            var dir = GhostTactics.ChooseDirection(options, Cell.Center,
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

    private List<Direction> CheckDirectionsToMove()
    {
        var options = new List<Direction>();
        var toLeft = new Rectangle((int)(Cell.X - Speed), Cell.Y, Cell.Width, Cell.Height);
        var toRight = new Rectangle((int)(Cell.X + Speed), Cell.Y, Cell.Width, Cell.Height);
        var toUp = new Rectangle(Cell.X, (int)(Cell.Y - Speed), Cell.Width, Cell.Height);
        var toDown = new Rectangle(Cell.X, (int)(Cell.Y + Speed), Cell.Width, Cell.Height);

        var pos = new Vector2(Cell.X, Cell.Y);
        var treeSubset = _rHelper.GetRectanglesInViewPort(pos, Maze.TreeCells).Where(a => a.Y >= Cell.Y - Speed - Maze.DefaultVerticalCellSize && a.Y <= Cell.Y + Speed + Maze.DefaultVerticalCellSize && a.X >= Cell.X - Speed - Maze.DefaultHorizontalCellSize && a.X <= Cell.X + Speed + Maze.DefaultHorizontalCellSize).ToList();


        if (toLeft.X >= Maze.Start.X && !treeSubset.Any(a => a.Intersects(toLeft)))
        {
            options.Add(Direction.Left);
        }

        if (toRight.X <= Maze.Width - Maze.DefaultHorizontalCellSize && !treeSubset.Any(a => a.Intersects(toRight)))
        {
            options.Add(Direction.Right);
        }

        if (toUp.Y >= Maze.Start.Y && !treeSubset.Any(a => a.Intersects(toUp)))
        {
            options.Add(Direction.Up);
        }

        if (toDown.Y <= Maze.Height - Maze.DefaultVerticalCellSize && !treeSubset.Any(a => a.Intersects(toDown)))
        {
            options.Add(Direction.Down);
        }

        if (options.Count > 1)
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

        var wizard = new Rectangle(w.Cell.Center.X - Maze.DefaultHorizontalCellSize / 4, w.Cell.Center.Y - Maze.DefaultVerticalCellSize / 4, Maze.DefaultHorizontalCellSize / 4, Maze.DefaultVerticalCellSize / 4);
        var ghost = new Rectangle(Cell.Center.X - Maze.DefaultHorizontalCellSize / 4, Cell.Center.Y - Maze.DefaultVerticalCellSize / 4, Maze.DefaultHorizontalCellSize / 4, Maze.DefaultVerticalCellSize / 4);
        if (Math.Abs(w.Cell.X - Cell.X) < Maze.DefaultHorizontalCellSize * 2 &&
            Math.Abs(w.Cell.Y - Cell.Y) < Maze.DefaultVerticalCellSize * 2)
        {
            if (ghost.Intersects(wizard))
            {
                if (!Intersects && !IsHit)
                {
                    PropertyBag.Haptics.Play(HapticEvent.GhostContact);
                }

                Intersects = true;
            }
        }
        return Intersects;
    }
}
