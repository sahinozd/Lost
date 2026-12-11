using System;
using System.Timers;
using Lost.Shared.Entities.Characters;
using Microsoft.Xna.Framework;

namespace Lost.Shared.Entities.Items;

public class Daylight : BaseItem
{
    private int _counter = 20;
    private const int Tick = 1;

    private Timer _timer;

    /// <summary>
    /// Creates a daylight pickup and tries to place it at a random open cell.
    /// </summary>
    /// <param name="propertyBag">The shared game state, assets and services.</param>
    /// <param name="maze">The maze whose cells, positions and bounds are used.</param>
    public Daylight(GamePropertyBag propertyBag, Maze maze)
        : base(propertyBag, maze)
    {
        Initialize();
        PrepareCells();
    }

    /// <summary>
    /// Creates a daylight pickup at the given maze coordinates.
    /// </summary>
    /// <param name="propertyBag">The shared game state, assets and services.</param>
    /// <param name="maze">The maze whose cells, positions and bounds are used.</param>
    /// <param name="x">The horizontal maze cell coordinate, not a pixel position.</param>
    /// <param name="y">The vertical maze cell coordinate, not a pixel position.</param>
    public Daylight(GamePropertyBag propertyBag, Maze maze, int x, int y)
        : base(propertyBag, maze)
    {
        Initialize();
        PrepareCellSpecific(x, y);
    }

    private void Initialize()
    {
        Texture = PropertyBag.Content.Daylight;

        SetTimer();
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
    ///     Set the timer to update the speed
    /// </summary>
    private void SetTimer()
    {
        _timer = new Timer();
        _timer.Elapsed += Timer_Tick;
        _timer.Interval = Tick * 1000;
    }

    private void StartTimer()
    {
        IsEnabled = true;
        _timer.Start();
    }

    /// <summary>
    /// Returns the daylight effect's remaining counter in seconds.
    /// </summary>
    /// <returns>The daylight effect's current remaining counter in seconds.</returns>
    public int GetTime()
    {
        return _counter;
    }

    /// <summary>
    /// Stops the daylight timer and disables its reveal effect.
    /// </summary>
    public void Stop()
    {
        _timer.Stop();
        IsEnabled = false;
    }

    /// <summary>
    /// Draws the daylight pickup while it has not been collected.
    /// </summary>
    public override void Draw()
    {
        if (!IsRemoved)
        {
            PropertyBag.SpriteBatch.Draw(Texture, Cell, Color.White);
        }
    }

    /// <summary>
    /// Collects the daylight pickup on contact and starts its temporary reveal timer.
    /// </summary>
    /// <param name="w">The wizard whose position and gameplay state are checked.</param>
    public override void Update(Wizard w)
    {
        var halfRect = new Rectangle(Cell.X + Cell.Width / 4, Cell.Y + Cell.Height / 4, Cell.Width / 2, Cell.Height / 2);
        if (halfRect.Intersects(w.Cell))
        {
            if (!IsRemoved)
            {
                PropertyBag.GameSound.PlayItem1();
                StartTimer();
                IsRemoved = true;
            }
        }
    }

    #region Timer event

    private void Timer_Tick(object sender, EventArgs e)
    {
        if (_counter > 0)
        {
            _counter--;
        }
        else
        {
            _counter = 20;
            IsEnabled = false;
            _timer.Stop();
        }
    }
    #endregion

    public bool IsEnabled { get; set; }
}
