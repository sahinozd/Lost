using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Lost.Shared.Entities.Characters;

public sealed class MirrorGhost : BaseGhost
{
    private bool _hasCursed;
    private float _age;
    protected override float ChaseChance => 0.6f;
    protected override Color Tint => new Color(100, 245, 220);
    protected override Color AuraColor => Color.Turquoise;

    /// <summary>
    /// Creates a mirror wraith at the given maze cell.
    /// </summary>
    /// <param name="bag">The shared game state, assets and services.</param>
    /// <param name="maze">The maze whose cells, positions and bounds are used.</param>
    /// <param name="x">The horizontal maze cell coordinate, not a pixel position.</param>
    /// <param name="y">The vertical maze cell coordinate, not a pixel position.</param>
    public MirrorGhost(GamePropertyBag bag, Maze maze, int x, int y) : base(bag, maze)
    {
        Texture = bag.Content.WhiteGhost;
        PrepareCellSpecific(x, y);
    }

    /// <summary>
    /// Updates the wraith and tries to apply its movement curse on first contact.
    /// </summary>
    /// <param name="time">Timing information for the current frame.</param>
    /// <param name="wizard">The wizard whose position and gameplay state are checked.</param>
    public override void Update(GameTime time, Wizard wizard)
    {
        _age += (float)time.ElapsedGameTime.TotalSeconds;
        base.Update(time, wizard);
        if (Intersects && !IsHit && !_hasCursed)
        {
            _hasCursed = true;
            wizard.Curse.TryApply();
        }
    }

    /// <summary>
    /// Draws the wraith, its displaced reflection and the shards orbiting it.
    /// </summary>
    public override void Draw()
    {
        var reflection = CharacterVisuals.Bounds(Cell);
        reflection.X += 18 + (int)(Math.Sin(_age * 5) * 5);
        PropertyBag.SpriteBatch.Draw(Texture, reflection, FrameSource,
            new Color(100, 245, 220) * (Alpha * 0.22f), 0, Vector2.Zero, SpriteEffects.FlipHorizontally, 0);
        base.Draw();
        for (var i = 0; i < 3; i++)
        {
            var angle = _age * 2 + i * MathHelper.TwoPi / 3;
            var center = Cell.Center.ToVector2() + new Vector2((float)Math.Cos(angle) * 58,
                (float)Math.Sin(angle) * 35);
            PropertyBag.SpriteBatch.Draw(PropertyBag.Content.PickupSparkle,
                new Rectangle((int)center.X - 8, (int)center.Y - 8, 16, 16), Color.Aquamarine * Alpha);
        }
    }
}
