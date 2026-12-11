using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Lost.Shared.Entities.Characters;

public class WhiteGhost : BaseGhost
{
    private bool _amountDeducted;
    private Texture2D _deduction;

    /// <summary>
    /// Creates a white ghost and tries to place it at a random open cell.
    /// </summary>
    /// <param name="propertyBag">The shared game state, assets and services.</param>
    /// <param name="maze">The maze whose cells, positions and bounds are used.</param>
    public WhiteGhost(GamePropertyBag propertyBag, Maze maze)
        : base(propertyBag, maze)
    {
        Initialize();
        PrepareCellRandom();
    }

    /// <summary>
    /// Creates a white ghost at the given maze coordinates.
    /// </summary>
    /// <param name="propertyBag">The shared game state, assets and services.</param>
    /// <param name="maze">The maze whose cells, positions and bounds are used.</param>
    /// <param name="x">The horizontal maze cell coordinate, not a pixel position.</param>
    /// <param name="y">The vertical maze cell coordinate, not a pixel position.</param>
    public WhiteGhost(GamePropertyBag propertyBag, Maze maze, int x, int y)
        : base(propertyBag, maze)
    {
        Initialize();
        PrepareCellSpecific(x, y);
    }

    private void Initialize()
    {
        Texture = PropertyBag.Content.WhiteGhost;
        _deduction = PropertyBag.Content.CoinLost;
    }

    /// <summary>
    /// Draws the white ghost and its coin loss marker after contact.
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
    /// Updates the white ghost and removes up to twenty five coins on its first contact.
    /// </summary>
    /// <param name="gameTime">Timing information for the current frame.</param>
    /// <param name="w">The wizard whose position and gameplay state are checked.</param>
    public override void Update(GameTime gameTime, Wizard w)
    {
        base.Update(gameTime, w);

        if (Intersects && !IsHit && !_amountDeducted)
        {
            var userData = PropertyBag.UserData;

            if (userData.Coins > 0)
            {
                if (userData.Coins - 25 < 0)
                {
                    userData.Coins = 0;
                }
                else
                {
                    userData.Coins -= 25;
                }

                PropertyBag.UserData = userData;
            }
            _amountDeducted = true;
        }
    }
}
