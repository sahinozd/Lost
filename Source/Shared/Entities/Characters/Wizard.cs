using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Audio;
using Microsoft.Xna.Framework.Graphics;

namespace Lost.Shared.Entities.Characters;

public class Wizard : BaseEntity
{
    private const int FrameSize = 256;
    private int _frameIndex;
    private float _time;
    private float _visualAge;
    private float _walkPhase;
    private float _walkBlend;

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
    public WizardHitReaction HitReaction { get; } = new WizardHitReaction();

    private void SyncPosition()
    {
        var position = PropertyBag.Camera2D.Position;
        Cell = new Rectangle((int)position.X - Maze.DefaultHorizontalCellSize / 2,
            (int)position.Y - Maze.DefaultVerticalCellSize / 2,
            Maze.DefaultHorizontalCellSize, Maze.DefaultVerticalCellSize);
    }

    /// <summary>
    /// Draws the wizard's warm staff light, animation and jump.
    /// </summary>
    /// <param name="gameTime">Timing information for the current frame.</param>
    public void Draw(GameTime gameTime)
    {
        var frame = IsMoving ? _frameIndex : 0;
        var source = new Rectangle(frame % 8 * FrameSize, frame / 8 * FrameSize, FrameSize, FrameSize);
        var destination = Jump.VisualBounds(CharacterVisuals.Bounds(Cell));
        var batch = PropertyBag.SpriteBatch;
        var idle = (float)Math.Sin(_visualAge * 2f);
        var stride = (float)Math.Sin(_walkPhase);
        var idleBob = -idle * 2f;
        var walkBob = -(1f + (float)Math.Sin(_walkPhase * 2f)) * 1.5f;
        var bob = Jump.IsAirborne ? 0f : MathHelper.Lerp(idleBob, walkBob, _walkBlend);
        var staff = new Rectangle(destination.X + destination.Width * 9 / 100,
            destination.Y + (int)bob + destination.Height * 14 / 100, destination.Width / 3, destination.Height / 3);
        var warm = Curse.IsActive ? Color.Turquoise : Color.Gold;
        batch.Draw(PropertyBag.Content.FireGlow, staff,
            warm * (.19f + (float)Math.Sin(_visualAge * 2.3f) * .025f));
        HitReaction.DrawBurst(batch, PropertyBag.Content.FireGlow, PropertyBag.Content.PickupSparkle, destination);
        var angle = (Jump.IsAirborne ? 0f : MathHelper.Lerp(idle * .01f, stride * .035f, _walkBlend))
            + HitReaction.Angle;
        var anchor = new Vector2(destination.Center.X, destination.Bottom + bob) + HitReaction.Offset;
        var scale = new Vector2(destination.Width / (float)FrameSize, destination.Height / (float)FrameSize);
        batch.Draw(Texture, anchor, source, HitReaction.Tint(Curse.IsActive ? Color.LightCyan : Color.White), angle,
            new Vector2(FrameSize / 2f, FrameSize), scale, SpriteEffects.None, 0f);
        DrawStaffFlame(batch, PropertyBag.Content.Fireball, anchor, scale, angle, _visualAge);
    }

    internal static void DrawStaffFlame(SpriteBatch batch, Texture2D flame, Vector2 anchor,
        Vector2 scale, float angle, float age)
    {
        var flameOffset = new Vector2((55f - FrameSize / 2f) * scale.X, (79f - FrameSize) * scale.Y);
        var flamePosition = anchor + Vector2.Transform(flameOffset, Matrix.CreateRotationZ(angle));
        var flameFrame = (int)(age * 18f) % 11;
        batch.Draw(flame, flamePosition, new Rectangle(flameFrame * 128, 0, 128, 128),
            Color.White * .8f, MathHelper.PiOver2 + angle, new Vector2(84, 64),
            new Vector2(scale.X * .48f, scale.Y * .48f), SpriteEffects.None, 0f);
    }

    /// <summary>
    /// Draws the wizard's shadow on the ground, below walls and creatures.
    /// </summary>
    public void DrawShadow()
    {
        var lift = Jump.Height / 64f;
        var width = (int)(Cell.Width * (.5f - .15f * lift));
        var shadow = new Rectangle(Cell.Center.X - width / 2, Cell.Bottom - Cell.Height / 6,
            width, Cell.Height / 6);
        PropertyBag.SpriteBatch.Draw(PropertyBag.Content.FireGlow, shadow, Color.Black * (.48f - .18f * lift));
    }

    /// <summary>
    /// Fires in the chosen direction when stored ammunition or an active boost allows it.
    /// </summary>
    /// <param name="direction">The direction to fire, with no shot fired for Direction.None.</param>
    /// <param name="ghosts">The level's creature collection.</param>
    /// <returns>True when a fireball was launched.</returns>
    public bool Fire(Direction direction, LevelGhosts ghosts)
    {
        var userData = PropertyBag.UserData;
        if (direction == Direction.None || !FireBoost.TrySpend(userData))
        {
            return false;
        }

        if (!FireBoost.IsActive)
        {
            PropertyBag.UserData = userData;
        }

        Fireball.Add(new Fireball(PropertyBag, Maze, ghosts, PropertyBag.Camera2D.Position, direction));
        return true;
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
        HitReaction.Update(elapsed);
        _visualAge += elapsed;
        _walkPhase += elapsed * 10f;
        _walkBlend = MathHelper.Clamp(_walkBlend + (IsMoving ? elapsed : -elapsed) * 6f, 0f, 1f);
        Jump.Update(elapsed);
        Curse.Update(elapsed);
        if (IsMoving)
        {
            _time += elapsed;
            while (_time >= 0.04f)
            {
                _frameIndex = (_frameIndex + 1) % 16;
                _time -= 0.04f;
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
