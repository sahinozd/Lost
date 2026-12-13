using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;

namespace Lost.Shared.Entities;

public class MazeCreator
{
    #region Variables and properties

    /// <summary>
    ///     Defines whether all corridors should stay with one tile separation, keeping to neat horizontal and vertical lines
    /// </summary>
    public bool DiagonalTunnelingAllowed { get; private set; }

    /// <summary>
    ///     The maze as it looks now. Empty Points are zeroes and walls are ones
    /// </summary>
    public MazeCell[,] Maze { get; private set; }

    //The stack of points not tested yet
    private readonly Stack<Point> _tiletoTry = new Stack<Point>();

    /// <summary>
    ///     The list of offsets to use to get the tiles above, below, to the right and the left of a specific tile
    /// </summary>
    private readonly List<Point> _nsew = new List<Point>
    {
        new Point(0, 1),
        new Point(0, -1),
        new Point(1, 0),
        new Point(-1, 0)
    };

    /// <summary>
    ///     Used to generate random values
    /// </summary>
    private static readonly Random Rnd = new Random();

    private int _width, _height;
    private Point _currentTile;
    private readonly bool _addLoops;

    /// <summary>
    ///     The width of the maze
    /// </summary>
    public int Width
    {
        get { return _width; }
        private set
        {
            //must be larger than two
            if (value < 3)
            {
                throw new ArgumentException("Width must be larger than two for the generator to work");
            }

            _width = value;
        }
    }

    /// <summary>
    ///     The height of the maze
    /// </summary>
    public int Height
    {
        get { return _height; }
        private set
        {
            //must be larger than two
            if (value < 3)
            {
                throw new ArgumentException("Height must be larger than two for the generator to work");
            }

            _height = value;
        }
    }

    /// <summary>
    ///     The tile where development of the maze is currently at
    /// </summary>
    public Point CurrentTile
    {
        get { return _currentTile; }
        private set
        {
            if (value.X < 1 || value.X >= Width - 1 || value.Y < 1 || value.Y >= Height - 1)
            {
                throw new ArgumentException("CurrentTile must be within the one tile border all around the maze");
            }
            if (value.X % 2 == 1 || value.Y % 2 == 1 || DiagonalTunnelingAllowed)
            {
                _currentTile = value;
            }
            else
            {
                throw new ArgumentException(
                    "The current square must not be both on an even X-axis and an even Y-axis when DiagonalTunnelingAllowed is false, to ensure we can get walls around all tunnels");
            }
        }
    }

    public Point EndPoint { get; set; }

    #endregion

    #region Constructors

    /// <summary>
    /// Creates a maze generator with its starting cell at coordinates one, one.
    /// </summary>
    /// <param name="width">The number of columns in the maze or tile grid.</param>
    /// <param name="height">The number of rows in the maze or tile grid.</param>
    public MazeCreator(int width, int height) : this(width, height, new Point(1, 1))
    {
    }


    /// <summary>
    /// Creates a maze generator with the supplied starting cell and no diagonal tunneling.
    /// </summary>
    /// <param name="width">The number of columns in the maze or tile grid.</param>
    /// <param name="height">The number of rows in the maze or tile grid.</param>
    /// <param name="startingPosition">The cell where maze generation begins.</param>
    public MazeCreator(int width, int height, Point startingPosition) : this(width, height, startingPosition, false)
    {
    }


    /// <summary>
    /// Creates a maze generator with the supplied dimensions, starting cell and tunneling option.
    /// </summary>
    /// <param name="width">The number of columns in the maze or tile grid.</param>
    /// <param name="height">The number of rows in the maze or tile grid.</param>
    /// <param name="startingPosition">The cell where maze generation begins.</param>
    /// <param name="diagonalTunnelingAllowed">Whether maze generation may use diagonal tunneling.</param>
    /// <param name="addLoops">Whether to open a few interior shortcuts after carving the maze.</param>
    public MazeCreator(int width, int height, Point startingPosition, bool diagonalTunnelingAllowed,
        bool addLoops = false)
    {
        Width = width;
        Height = height;

        DiagonalTunnelingAllowed = diagonalTunnelingAllowed;
        _addLoops = addLoops;

        Maze = new MazeCell[Width, Height];

        //initialize all fields as taken
        for (var x = 0; x < Width; x++)
        {
            for (var y = 0; y < Height; y++)
            {
                Maze[x, y] = new MazeCell { X = x, Y = y, Value = 1, IsVisited = false };
            }
        }

        //start the excavation from the current position
        CurrentTile = startingPosition;
        //add the beginning position to the tiles to try
        _tiletoTry.Push(CurrentTile);
    }

    #endregion

    #region CreateMaze

    /// <summary>
    /// Builds the maze's corridors, outer walls and exit.
    /// </summary>
    /// <returns>The generated maze cell grid.</returns>
    public MazeCell[,] CreateMaze()
    {
        //local variable to store neighbors to the current square
        //as we work our way through the maze
        List<Point> neighbors;

        //as long as there are still tiles to try
        while (_tiletoTry.Count > 0)
        {
            //excavate the square we are on
            Maze[CurrentTile.X, CurrentTile.Y] = new MazeCell
            {
                X = CurrentTile.X,
                Y = CurrentTile.Y,
                Value = 0,
                IsVisited = false
            };

            //get all valid neighbors for the new tile  
            neighbors = GetValidNeighbors(CurrentTile);

            //if there are any interesting looking neighbors
            if (neighbors.Count > 0)
            {
                //remember this tile, by putting it on the stack
                _tiletoTry.Push(CurrentTile);
                //move on to a random of the neighboring tiles
                CurrentTile = neighbors[Rnd.Next(neighbors.Count)];
            }
            else
            {
                //if there were no neighbors to try, we are at a dead-end
                //test to see if this dead end will be the furthest point in the maze
                //toss this tile out 
                //(thereby returning to a previous tile in the list to check).
                CurrentTile = _tiletoTry.Pop();
            }
        }

        CorrectBorders();
        if (_addLoops)
        {
            OpenShortcuts();
        }
        // Add start point 
        Maze[0, 1] = new MazeCell { X = 0, Y = 1, Value = 0, IsVisited = false };
        // Add end point
        AddEndPoint();

        return Maze;
    }

    private void OpenShortcuts()
    {
        var candidates = new List<Point>();
        for (var x = 2; x < Width - 2; x++)
        {
            for (var y = 2; y < Height - 2; y++)
            {
                if (Maze[x, y].Value != 1)
                {
                    continue;
                }
                var horizontal = Maze[x - 1, y].Value == 0 && Maze[x + 1, y].Value == 0 &&
                    Maze[x, y - 1].Value == 1 && Maze[x, y + 1].Value == 1;
                var vertical = Maze[x, y - 1].Value == 0 && Maze[x, y + 1].Value == 0 &&
                    Maze[x - 1, y].Value == 1 && Maze[x + 1, y].Value == 1;
                if (horizontal || vertical)
                {
                    candidates.Add(new Point(x, y));
                }
            }
        }

        var count = Math.Min(candidates.Count, Width * Height / 180);
        for (var i = 0; i < count; i++)
        {
            var index = Rnd.Next(candidates.Count);
            var cell = candidates[index];
            Maze[cell.X, cell.Y].Value = 0;
            candidates.RemoveAt(index);
        }
    }

    private void CorrectBorders()
    {
        var maxRow = Maze.GetUpperBound(0);
        var maxCol = Maze.GetUpperBound(1);
        // do top and bottom
        for (var col = 0; col <= maxCol; ++col)
        {
            Maze[0, col].Value = -1;
            Maze[maxRow, col].Value = -1;
        }
        // do left and right
        for (var row = 0; row <= maxRow; ++row)
        {
            Maze[row, 0].Value = -1;
            Maze[row, maxCol].Value = -1;
        }
    }

    private void AddEndPoint()
    {
        var x = new List<Point>();
        for (var i = 0; i < Height; i++)
        {
            if (Maze[Width - 2, i].Value == 0)
            {
                x.Add(new Point(Width - 1, i));
            }
        }
        EndPoint = x[new Random().Next(x.Count - 1)];
        Maze[EndPoint.X, EndPoint.Y] = new MazeCell { X = EndPoint.X, Y = EndPoint.Y, Value = 0, IsVisited = false };
    }

    #endregion

    #region Helpermethods

    /// <summary>
    ///     Get all the prospective neighboring tiles
    /// </summary>
    /// <param name="centerTile">The tile to test</param>
    /// <returns>All and any valid neighbors</returns>
    private List<Point> GetValidNeighbors(Point centerTile)
    {
        var validNeighbors = new List<Point>();

        //Check all four directions around the tile
        foreach (var offset in _nsew)
        {
            //find the neighbor's position
            var toCheck = new Point(centerTile.X + offset.X, centerTile.Y + offset.Y);

            //make sure the tile is not on both an even X-axis and an even Y-axis
            //to ensure we can get walls around all tunnels
            if (toCheck.X % 2 == 1 || toCheck.Y % 2 == 1 || DiagonalTunnelingAllowed)
            {
                //if the potential neighbor is unexcavated (==1)
                //and still has three walls intact (new territory)
                if (Maze[toCheck.X, toCheck.Y].Value == 1 && HasThreeWallsIntact(toCheck))
                {
                    //add the neighbor
                    validNeighbors.Add(toCheck);
                }
            }
        }

        return validNeighbors;
    }


    /// <summary>
    ///     Counts the number of intact walls around a tile
    /// </summary>
    /// <param name="pointToCheck">The coordinates of the tile to check</param>
    /// <returns>Whether there are three intact walls (the tile has not been dug into earlier.</returns>
    private bool HasThreeWallsIntact(Point pointToCheck)
    {
        var intactWallCounter = 0;

        //Check all four directions around the tile
        foreach (var offset in _nsew)
        {
            //find the neighbor's position
            var neighborToCheck = new Point(pointToCheck.X + offset.X, pointToCheck.Y + offset.Y);

            //make sure it is inside the maze, and it hasn't been dug out yet
            if (IsInside(neighborToCheck) && Maze[neighborToCheck.X, neighborToCheck.Y].Value == 1)
            {
                intactWallCounter++;
            }
        }

        //tell whether three walls are intact
        return intactWallCounter == 3;
    }

    /// <summary>
    ///     Find out whether a tile is inside the maze
    /// </summary>
    /// <param name="p">The coordinates of the tile to check</param>
    /// <returns>Whether the tile is inside the maze</returns>
    private bool IsInside(Point p)
    {
        return p.X >= 0 && p.Y >= 0 && p.X < Width && p.Y < Height;
    }

    #endregion
}
