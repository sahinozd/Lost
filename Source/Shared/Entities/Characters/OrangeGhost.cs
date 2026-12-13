using System;
using Lost.Shared.Level;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Lost.Shared.Entities.Characters;

public class OrangeGhost : BaseGhost
{
    protected override float ChaseChance { get { return 0.75f; } }
    protected override Color AuraColor => new Color(235, 151, 79);
    private bool _amountDeducted;
    private Texture2D _deduction;

    /// <summary>
    /// Creates an orange ghost and tries to place it at a random open cell.
    /// </summary>
    /// <param name="propertyBag">The shared game state, assets and services.</param>
    /// <param name="maze">The maze whose cells, positions and bounds are used.</param>
    public OrangeGhost(GamePropertyBag propertyBag, Maze maze)
        : base(propertyBag, maze)
    {
        Initialize();
        PrepareCellRandom();
    }

    /// <summary>
    /// Creates an orange ghost at the given maze coordinates.
    /// </summary>
    /// <param name="propertyBag">The shared game state, assets and services.</param>
    /// <param name="maze">The maze whose cells, positions and bounds are used.</param>
    /// <param name="x">The horizontal maze cell coordinate, not a pixel position.</param>
    /// <param name="y">The vertical maze cell coordinate, not a pixel position.</param>
    public OrangeGhost(GamePropertyBag propertyBag, Maze maze, int x, int y)
        : base(propertyBag, maze)
    {
        Initialize();
        PrepareCellSpecific(x, y);
    }

    private void Initialize()
    {
        Texture = PropertyBag.Content.OrangeGhost;
        _deduction = PropertyBag.Content.TimeLost;
    }

    /// <summary>
    /// Draws the orange ghost and its time loss marker after contact.
    /// </summary>
    public override void Draw()
    {
        if (Intersects && !IsHit)
        {
            var rect = new Rectangle(Cell.X, Cell.Y, Cell.Width, Cell.Height);
            PropertyBag.SpriteBatch.Draw(_deduction, rect, Color.White);
        }

        base.Draw();
    }

    /// <summary>
    /// Updates the orange ghost and deducts fifteen seconds on its first contact.
    /// </summary>
    /// <param name="gameTime">Timing information for the current frame.</param>
    /// <param name="w">The wizard whose position and gameplay state are checked.</param>
    /// <param name="time">
    /// The level countdown to adjust when contact or a pickup changes the remaining time.
    /// </param>
    public void Update(GameTime gameTime, Wizard w, LevelTimer time)
    {
        base.Update(gameTime, w);
        if (Intersects && !IsHit && !_amountDeducted)
        {
            time.Add(new TimeSpan(0, 0, -15));
            _amountDeducted = true;
        }
    }
}
