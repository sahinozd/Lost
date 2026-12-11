using System;
using Lost.Shared.Entities.Characters;
using Lost.Shared.Storage;
using Microsoft.Xna.Framework;

namespace Lost.Shared.Entities.Items;

public class Flame : BaseItem
{
    /// <summary>
    /// Creates a stored fireball pickup and tries to place it at a random open cell.
    /// </summary>
    /// <param name="propertyBag">The shared game state, assets and services.</param>
    /// <param name="maze">The maze whose cells, positions and bounds are used.</param>
    public Flame(GamePropertyBag propertyBag, Maze maze)
       : base(propertyBag, maze)
    {
        Initialize();
        PrepareCells();
    }

    /// <summary>
    /// Creates a stored fireball pickup at the given maze coordinates.
    /// </summary>
    /// <param name="propertyBag">The shared game state, assets and services.</param>
    /// <param name="maze">The maze whose cells, positions and bounds are used.</param>
    /// <param name="x">The horizontal maze cell coordinate, not a pixel position.</param>
    /// <param name="y">The vertical maze cell coordinate, not a pixel position.</param>
    public Flame(GamePropertyBag propertyBag, Maze maze, int x, int y)
        : base(propertyBag, maze)
    {
        Initialize();
        PrepareCellSpecific(x, y);
    }

    private void Initialize()
    {
        Texture = PropertyBag.Content.Flame;
    }

    private void PrepareCells()
    {
        var rand = new Random();
        var x = rand.Next(0, Maze.HorizontalCells - 1);
        var y = rand.Next(0, Maze.VerticalCells - 1);

        if (Maze.Cells[x, y].Value == 0)
        {
            Cell = new Rectangle((x * Maze.DefaultHorizontalCellSize), (y * Maze.DefaultVerticalCellSize),
                Maze.DefaultHorizontalCellSize, Maze.DefaultVerticalCellSize);
        }
    }

    /// <summary>
    /// Draws the stored fireball pickup while it has not been collected.
    /// </summary>
    public override void Draw()
    {
        if (!IsRemoved)
        {
            PropertyBag.SpriteBatch.Draw(Texture, Cell, Color.White);
        }
    }

    /// <summary>
    /// Collects the pickup on contact and adds one stored fireball.
    /// </summary>
    /// <param name="w">The wizard whose position and gameplay state are checked.</param>
    public override void Update(Wizard w)
    {
        var userData = PropertyBag.UserData;
        if (MagicInventory.TryCollectFireball(userData, Cell, w.Cell, IsRemoved))
        {
            PropertyBag.UserData = userData;
            PropertyBag.GameSound.PlayItem1();
            IsRemoved = true;
        }
    }
}
