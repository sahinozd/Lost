using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Audio;

namespace Lost.Shared.Entities.Characters;

public class Wizard : BaseEntity
{
    private const int FrameSize = 256;
    private int _frameIndex;
    private float _time;

    /// <summary>
    /// Creates the wizard and aligns its position with the camera.
    /// </summary>
    /// <param name="propertyBag">The shared game state, assets and services.</param>
    /// <param name="maze">The maze whose cells, positions and bounds are used.</param>
    public Wizard(GamePropertyBag propertyBag, Maze maze) : base(propertyBag, maze)
    {
        Texture = propertyBag.Content.Wizard;
        SyncPosition();
    }

    public Rectangle Cell { get; set; }
    public bool IsMoving { get; set; }
    public List<Fireball> Fireball { get; } = new List<Fireball>();
    public Direction Direction { get; set; } = Direction.Right;
    public JumpState Jump { get; } = new JumpState();
    public MovementCurse Curse { get; } = new MovementCurse();
    public FireballBoost FireBoost { get; } = new FireballBoost();

    private void SyncPosition()
    {
        var position = PropertyBag.Camera2D.Position;
        Cell = new Rectangle((int)position.X - Maze.DefaultHorizontalCellSize / 2,
            (int)position.Y - Maze.DefaultVerticalCellSize / 2,
            Maze.DefaultHorizontalCellSize, Maze.DefaultVerticalCellSize);
    }

    /// <summary>
    /// Draws the wizard's animation, jump height and movement curse tint.
    /// </summary>
    /// <param name="gameTime">Timing information for the current frame.</param>
    public void Draw(GameTime gameTime)
    {
        var source = new Rectangle((IsMoving ? _frameIndex : 0) * FrameSize, 0, FrameSize, FrameSize);
        var destination = Cell;
        if (Jump.IsAirborne)
        {
            PropertyBag.SpriteBatch.Draw(Texture,
                new Rectangle(Cell.X + 20, Cell.Bottom - 18, Cell.Width - 40, 20), source, Color.Black * 0.4f);
            destination.Y -= (int)Jump.Height;
        }
        PropertyBag.SpriteBatch.Draw(Texture, destination, source, Curse.IsActive ? Color.LightCyan : Color.White);
    }

    /// <summary>
    /// Fires in the chosen direction when stored ammunition or an active boost allows it.
    /// </summary>
    /// <param name="direction">The direction to fire, with no shot fired for Direction.None.</param>
    /// <param name="ghosts">The level's creature collection.</param>
    public void Fire(Direction direction, LevelGhosts ghosts)
    {
        var userData = PropertyBag.UserData;
        if (direction == Direction.None || !FireBoost.TrySpend(userData))
        {
            return;
        }

        if (!FireBoost.IsActive)
        {
            PropertyBag.UserData = userData;
        }

        Fireball.Add(new Fireball(PropertyBag, Maze, ghosts, PropertyBag.Camera2D.Position, direction));
    }

    /// <summary>
    /// Draws the wizard's active fireballs.
    /// </summary>
    /// <param name="gameTime">Timing information for the current frame.</param>
    public void DrawFire(GameTime gameTime)
    {
        foreach (var fireball in Fireball)
        {
            fireball.Draw();
        }
    }

    /// <summary>
    /// Updates the wizard's position, animation, jump, curse, walking sound and fireballs.
    /// </summary>
    /// <param name="gameTime">Timing information for the current frame.</param>
    public void Update(GameTime gameTime)
    {
        SyncPosition();
        var elapsed = (float)gameTime.ElapsedGameTime.TotalSeconds;
        Jump.Update(elapsed);
        Curse.Update(elapsed);
        if (IsMoving)
        {
            _time += elapsed;
            while (_time >= 0.1f)
            {
                _frameIndex = (_frameIndex + 1) % 4;
                _time -= 0.1f;
            }
        }
        if (IsMoving && !Jump.IsAirborne)
        {
            if (PropertyBag.GameSound.WalkSoundState != SoundState.Playing)
            {
                PropertyBag.GameSound.PlayWalk();
            }
        }
        else
        {
            PropertyBag.GameSound.StopWalk();
        }

        foreach (var fireball in Fireball)
        {
            fireball.Update(gameTime);
        }

        Fireball.RemoveAll(fireball => fireball.IsAnimationFinished);
    }
}
