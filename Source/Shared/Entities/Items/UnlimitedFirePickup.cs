using Lost.Shared.Entities.Characters;
using Microsoft.Xna.Framework;

namespace Lost.Shared.Entities.Items;

public sealed class UnlimitedFirePickup : BaseItem
{
    /// <summary>
    /// Creates an unlimited fireball potion at the given maze cell.
    /// </summary>
    /// <param name="bag">The shared game state, assets and services.</param>
    /// <param name="maze">The maze whose cells, positions and bounds are used.</param>
    /// <param name="cell">The horizontal and vertical maze cell coordinates.</param>
    public UnlimitedFirePickup(GamePropertyBag bag, Maze maze, Point cell) : base(bag, maze)
    {
        Texture = bag.Content.UnlimitedFire;
        PrepareCellSpecific(cell.X, cell.Y);
    }

    /// <summary>
    /// Draws the potion and its glow while it has not been collected.
    /// </summary>
    public override void Draw()
    {
        if (IsRemoved)
        {
            return;
        }

        var bounds = Cell;
        bounds.Inflate(-18, -18);
        PropertyBag.SpriteBatch.Draw(Texture, bounds, Color.White);
    }

    /// <summary>
    /// Collects the potion on contact and starts the wizard's unlimited fireball boost.
    /// </summary>
    /// <param name="wizard">The wizard whose position and gameplay state are checked.</param>
    public override void Update(Wizard wizard)
    {
        var hitbox = new Rectangle(Cell.X + Cell.Width / 4, Cell.Y + Cell.Height / 4,
            Cell.Width / 2, Cell.Height / 2);
        if (IsRemoved || !hitbox.Intersects(wizard.Cell))
        {
            return;
        }

        wizard.FireBoost.Activate();
        IsRemoved = true;
        PropertyBag.GameSound.PlayItem1();
        PropertyBag.Haptics.Play(HapticEvent.Control);
    }
}
