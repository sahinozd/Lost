using Lost.Shared.Entities.Characters;
using Microsoft.Xna.Framework;

namespace Lost.Shared.Entities.Items;

public class Coin : BaseItem
{
    /// <summary>
    /// Creates a coin and tries to place it at a random open cell.
    /// </summary>
    /// <param name="propertyBag">The shared game state, assets and services.</param>
    /// <param name="maze">The maze whose cells, positions and bounds are used.</param>
    public Coin(GamePropertyBag propertyBag, Maze maze)
        : base(propertyBag, maze)
    {
        Initialize();
        PrepareCellRandom();
    }

    /// <summary>
    /// Creates a coin at the given maze coordinates.
    /// </summary>
    /// <param name="propertyBag">The shared game state, assets and services.</param>
    /// <param name="maze">The maze whose cells, positions and bounds are used.</param>
    /// <param name="x">The horizontal maze cell coordinate, not a pixel position.</param>
    /// <param name="y">The vertical maze cell coordinate, not a pixel position.</param>
    public Coin(GamePropertyBag propertyBag, Maze maze, int x, int y)
        : base(propertyBag, maze)
    {
        Initialize();
        PrepareCellSpecific(x, y);
    }

    private void Initialize()
    {
        Texture = PropertyBag.Content.Coin;
        Cell = new Rectangle();
    }

    /// <summary>
    /// Draws the coin while it has not been collected.
    /// </summary>
    public override void Draw()
    {
        if (!IsRemoved)
        {
            PropertyBag.SpriteBatch.Draw(Texture, Cell, Color.White);
        }
    }

    /// <summary>
    /// Collects the coin on contact with the wizard and adds its value to the player's balance.
    /// </summary>
    /// <param name="w">The wizard whose position and gameplay state are checked.</param>
    public override void Update(Wizard w)
    {
        if (!IsRemoved)
        {
            var halfRect = new Rectangle(Cell.X + Cell.Width / 4, Cell.Y + Cell.Height / 4, Cell.Width / 2, Cell.Height / 2);
            if (halfRect.Intersects(w.Cell))
            {
                var userData = PropertyBag.UserData;
                userData.Coins += new GameConstants().CoinValue;
                PropertyBag.UserData = userData;
                PropertyBag.GameSound.PlayCoin();
                IsRemoved = true;
            }
        }
    }
}
