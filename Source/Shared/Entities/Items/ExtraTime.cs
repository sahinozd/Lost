using System;
using Lost.Shared.Entities.Characters;
using Lost.Shared.Level;
using Microsoft.Xna.Framework;

namespace Lost.Shared.Entities.Items;

public class ExtraTime : BaseItem
{
    private readonly int _extraTime;

    /// <summary>
    /// Creates an extra time pickup with the given reward and tries to place it at a random open cell.
    /// </summary>
    /// <param name="propertyBag">The shared game state, assets and services.</param>
    /// <param name="maze">The maze whose cells, positions and bounds are used.</param>
    /// <param name="extraSeconds">The number of extra seconds this clock pickup awards.</param>
    public ExtraTime(GamePropertyBag propertyBag, Maze maze, ExtraSeconds extraSeconds)
        : base(propertyBag, maze)
    {
        _extraTime = (int)extraSeconds;
        Initialize();
        PrepareCells();
    }

    /// <summary>
    /// Creates an extra time pickup with the given reward at the selected maze coordinates.
    /// </summary>
    /// <param name="propertyBag">The shared game state, assets and services.</param>
    /// <param name="maze">The maze whose cells, positions and bounds are used.</param>
    /// <param name="extraSeconds">The number of extra seconds this clock pickup awards.</param>
    /// <param name="x">The horizontal maze cell coordinate, not a pixel position.</param>
    /// <param name="y">The vertical maze cell coordinate, not a pixel position.</param>
    public ExtraTime(GamePropertyBag propertyBag, Maze maze, ExtraSeconds extraSeconds, int x, int y)
        : base(propertyBag, maze)
    {
        _extraTime = (int)extraSeconds;
        Initialize();
        PrepareCellSpecific(x, y);
    }


    private void Initialize()
    {
        switch (_extraTime)
        {
            case 10:
                Texture = PropertyBag.Content.ExtraTimeTen;
                break;
            case 15:
                Texture = PropertyBag.Content.ExtraTimeFifteen;
                break;
            case 20:
                Texture = PropertyBag.Content.ExtraTimeTwenty;
                break;
            default:
                Texture = PropertyBag.Content.ExtraTimeTen;
                break;
        }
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
    /// Draws the extra time pickup while it has not been collected.
    /// </summary>
    public override void Draw()
    {
        if (!IsRemoved)
        {
            PropertyBag.SpriteBatch.Draw(Texture, Cell, Color.White);
        }
    }

    /// <summary>
    /// Collects the clock on contact and adds its reward to the remaining level time.
    /// </summary>
    /// <param name="w">The wizard whose position and gameplay state are checked.</param>
    /// <param name="time">
    /// The level countdown to adjust when contact or a pickup changes the remaining time.
    /// </param>
    public void Update(Wizard w, LevelTimer time)
    {
        var halfRect = new Rectangle(Cell.X + Cell.Width / 4, Cell.Y + Cell.Height / 4, Cell.Width / 2, Cell.Height / 2);
        if (halfRect.Intersects(w.Cell))
        {
            if (!IsRemoved)
            {
                time.Add(new TimeSpan(0, 0, _extraTime));
                PropertyBag.GameSound.PlayItem2();

                IsRemoved = true;
            }
        }
    }
}
