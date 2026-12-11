using System;
using Lost.Shared.Entities.Characters;
using Microsoft.Xna.Framework;

namespace Lost.Shared.Entities.Items;

public class Diamond : BaseItem
{
    public int AwardedCoins { get; private set; }

    /// <summary>
    /// Creates a diamond and tries to place it at a random open cell.
    /// </summary>
    /// <param name="propertyBag">The shared game state, assets and services.</param>
    /// <param name="maze">The maze whose cells, positions and bounds are used.</param>
    public Diamond(GamePropertyBag propertyBag, Maze maze)
        : base(propertyBag, maze)
    {
        Initialize();
        PrepareCells();
    }

    /// <summary>
    /// Creates a diamond at the given maze coordinates.
    /// </summary>
    /// <param name="propertyBag">The shared game state, assets and services.</param>
    /// <param name="maze">The maze whose cells, positions and bounds are used.</param>
    /// <param name="x">The horizontal maze cell coordinate, not a pixel position.</param>
    /// <param name="y">The vertical maze cell coordinate, not a pixel position.</param>
    public Diamond(GamePropertyBag propertyBag, Maze maze, int x, int y)
        : base(propertyBag, maze)
    {
        Initialize();
        PrepareCellSpecific(x, y);
    }

    private void Initialize()
    {
        Texture = PropertyBag.Content.Diamond;
    }

    private void PrepareCells()
    {
        var rand = new Random();
        var x = rand.Next(0, Maze.HorizontalCells - 1);
        var y = rand.Next(0, Maze.VerticalCells - 1);

        if (Maze.Cells[x, y].Value == 0)
        {
            Cell = new Rectangle((x * Maze.DefaultHorizontalCellSize), (y * Maze.DefaultVerticalCellSize), Maze.DefaultHorizontalCellSize, Maze.DefaultVerticalCellSize);
        }
    }

    /// <summary>
    /// Draws the diamond while it has not been collected.
    /// </summary>
    public override void Draw()
    {
        if (!IsRemoved)
        {
            PropertyBag.SpriteBatch.Draw(Texture, Cell, Color.White);
        }
    }

    /// <summary>
    /// Collects the diamond on contact without adding a nearby creature bonus.
    /// </summary>
    /// <param name="w">The wizard whose position and gameplay state are checked.</param>
    public override void Update(Wizard w)
    {
        Update(w, false);
    }

    /// <summary>
    /// Collects the diamond on contact and includes the extra coins if the danger bonus applies.
    /// </summary>
    /// <param name="w">The wizard whose position and gameplay state are checked.</param>
    /// <param name="dangerBonus">
    /// Whether collecting this diamond should also grant the nearby creature bonus.
    /// </param>
    public void Update(Wizard w, bool dangerBonus)
    {
        var halfRect = new Rectangle(Cell.X + Cell.Width / 4, Cell.Y + Cell.Height / 4, Cell.Width / 2, Cell.Height / 2);
        if (halfRect.Intersects(w.Cell))
        {
            if (!IsRemoved)
            {
                var userData = PropertyBag.UserData;
                AwardedCoins = new GameConstants().DiamondValue + (dangerBonus ? DangerRules.DiamondBonus : 0);
                userData.Coins += AwardedCoins;
                PropertyBag.UserData = userData;
                PropertyBag.GameSound.PlayDiamond();

                IsRemoved = true;
            }
        }
    }
}
