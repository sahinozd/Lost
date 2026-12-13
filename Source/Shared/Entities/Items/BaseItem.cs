using System;
using Lost.Shared.Entities.Characters;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Lost.Shared.Entities.Items;

public class BaseItem
{
    /// <summary>
    /// Stores the shared game state and maze for a pickup.
    /// </summary>
    /// <param name="propertyBag">The shared game state, assets and services.</param>
    /// <param name="maze">The maze used to place the pickup and calculate its tile bounds.</param>
    public BaseItem(GamePropertyBag propertyBag, Maze maze)
    {
        PropertyBag = propertyBag;
        Maze = maze;
    }

    protected GamePropertyBag PropertyBag { get; set; }

    protected Maze Maze { get; set; }
    public Texture2D Texture { get; set; }
    public Rectangle Cell { get; set; }
    public bool IsRemoved { get; set; }

    /// <summary>
    /// Provides a drawing hook for pickup types, the base item draws nothing.
    /// </summary>
    public virtual void Draw()
    {
    }

    /// <summary>
    /// Provides a collection update hook for pickup types, the base item does nothing.
    /// </summary>
    /// <param name="w">The wizard whose position and gameplay state are checked.</param>
    public virtual void Update(Wizard w)
    {
    }

    protected void PrepareCellSpecific(int x, int y)
    {
        Cell = new Rectangle((x * Maze.DefaultHorizontalCellSize), (y * Maze.DefaultVerticalCellSize), Maze.DefaultHorizontalCellSize, Maze.DefaultVerticalCellSize);
    }

    protected void PrepareCellRandom()
    {
        var rand = new Random();
        var x = rand.Next(0, Maze.HorizontalCells - 1);
        var y = rand.Next(0, Maze.VerticalCells - 1);

        if (Maze.Cells[x, y].Value == 0)
        {
            Cell = new Rectangle((x * Maze.DefaultHorizontalCellSize), (y * Maze.DefaultVerticalCellSize), Maze.DefaultHorizontalCellSize, Maze.DefaultVerticalCellSize);
        }
    }

}
