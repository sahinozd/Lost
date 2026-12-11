using System.Collections.Generic;
using System.Linq;
using Lost.Shared.Helper.ResolutionIndependentRenderer;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Lost.Shared.Entities;

public class Maze
{
    private readonly float _speed;

    /// <summary>
    /// Creates a maze from its cells and movement speed, preparing endpoints and tile bounds.
    /// </summary>
    /// <param name="cells">The maze cell grid, indexed by horizontal and vertical cell coordinates.</param>
    /// <param name="movementSpeed">The distance the camera moves on each movement step, in world units.</param>
    public Maze(MazeCell[,] cells, float movementSpeed)
    {
        _speed = movementSpeed;

        Cells = cells;
        HorizontalCells = Cells.GetLength(0);
        VerticalCells = Cells.GetLength(1);

        Width = HorizontalCells * DefaultHorizontalCellSize;
        Height = VerticalCells * DefaultVerticalCellSize;
        Start = new Point(0, 1);
        End = GetEndpoint();
        InitializeTexturCells();
    }

    public int HorizontalCells { get; set; }
    public int VerticalCells { get; set; }

    public int DefaultHorizontalCellSize
    {
        get { return 120; }
    }

    public int DefaultVerticalCellSize
    {
        get { return 120; }
    }

    public int Width { get; set; }
    public int Height { get; set; }
    public MazeCell[,] Cells { get; set; }
    public Point Start { get; set; }
    public Point End { get; set; }
    public Rectangle[,] TreeCells { get; set; }
    public Rectangle[,] PathCells { get; set; }

    /// <summary>
    /// Returns the shortest path distance from the starting cell to each reachable open cell.
    /// </summary>
    /// <param name="cells">The maze cell grid, indexed by horizontal and vertical cell coordinates.</param>
    /// <param name="start">The cell from which reachable path distances are measured.</param>
    /// <returns>Reachable cell coordinates mapped to their shortest distance in steps from the start.</returns>
    public static Dictionary<Point, int> GetPathDistances(MazeCell[,] cells, Point start)
    {
        var distances = new Dictionary<Point, int> { [start] = 0 };
        var pending = new Queue<Point>();
        pending.Enqueue(start);
        var offsets = new[] { new Point(1, 0), new Point(-1, 0), new Point(0, 1), new Point(0, -1) };
        while (pending.Count > 0)
        {
            var current = pending.Dequeue();
            foreach (var offset in offsets)
            {
                var next = current + offset;
                if (next.X >= 0 && next.Y >= 0 && next.X < cells.GetLength(0) && next.Y < cells.GetLength(1) &&
                    cells[next.X, next.Y].Value == 0 && !distances.ContainsKey(next))
                {
                    distances[next] = distances[current] + 1;
                    pending.Enqueue(next);
                }
            }
        }
        return distances;
    }

    private Point GetEndpoint()
    {
        var maxRow = Cells.GetUpperBound(0);
        var maxCol = Cells.GetUpperBound(1);
        var tmp = new List<Point>();
        // do top and bottom
        for (var col = 0; col <= maxCol; col++)
        {
            if (Cells[0, col].Value == 0)
            {
                tmp.Add(new Point(0, col));
            }
            if (Cells[maxRow, col].Value == 0)
            {
                tmp.Add(new Point(maxRow, col));
            }
        }
        // do left and right
        for (var row = 0; row <= maxRow; row++)
        {
            if (Cells[row, 0].Value == 0)
            {
                tmp.Add(new Point(row, 0));
            }
            if (Cells[row, maxCol].Value == 0)
            {
                tmp.Add(new Point(row, maxCol));
            }
        }

        return tmp.FirstOrDefault(a => a.X != Start.X && a.Y != Start.Y);
    }

    private void InitializeTexturCells()
    {
        //PathCells = new List<Rectangle>();

        PathCells = new Rectangle[HorizontalCells, VerticalCells];
        TreeCells = new Rectangle[HorizontalCells, VerticalCells];

        for (var i = 0; i < HorizontalCells; i++)
        {
            for (var j = 0; j < VerticalCells; j++)
            {
                PathCells[i, j] = new Rectangle(i * DefaultHorizontalCellSize, j * DefaultVerticalCellSize, DefaultHorizontalCellSize, DefaultVerticalCellSize);

                var val = Cells[i, j].Value;
                if (val == 1 || val == -1)
                {
                    TreeCells[i, j] = new Rectangle(i * DefaultHorizontalCellSize, j * DefaultVerticalCellSize, DefaultHorizontalCellSize, DefaultVerticalCellSize);
                }
            }
        }
    }

    /// <summary>
    /// Moves the camera through the maze without crossing walls or the outer boundary.
    /// </summary>
    /// <param name="view">Kept for the existing interface, movement checks the maze's own bounds.</param>
    /// <param name="camera">The camera whose position tracks the wizard.</param>
    /// <param name="dir">The requested movement direction.</param>
    /// <param name="wizardRect">
    /// Kept for the existing interface, movement builds its collision rectangle from the camera.
    /// </param>
    /// <param name="trees">The wall rectangles used to reject blocked movement.</param>
    public void Move(Viewport view, Camera2D camera, Direction dir, Rectangle wizardRect, List<Rectangle> trees)
    {
        var pos = new Vector2();
        switch (dir)
        {
            case Direction.Down:
                pos = new Vector2(camera.Position.X, camera.Position.Y + _speed);
                break;
            case Direction.Up:
                pos = new Vector2(camera.Position.X, camera.Position.Y - _speed);
                break;
            case Direction.Left:
                pos = new Vector2(camera.Position.X + _speed, camera.Position.Y);
                break;
            case Direction.Right:
                pos = new Vector2(camera.Position.X - _speed, camera.Position.Y);
                break;
        }

        // if not hitting a tree or hitting bounds
        var tmpRect = new Rectangle((int)pos.X - DefaultHorizontalCellSize / 2, (int)pos.Y - DefaultHorizontalCellSize / 2, DefaultHorizontalCellSize, DefaultVerticalCellSize);
        var hitWall = trees.Any(a => a.Intersects(tmpRect));

        if (hitWall)
        {
            var verticalMovement = dir == Direction.Up || dir == Direction.Down;
            var coordinate = verticalMovement ? camera.Position.X : camera.Position.Y;
            var cellSize = verticalMovement ? DefaultHorizontalCellSize : DefaultVerticalCellSize;
            var center = (int)(coordinate / cellSize) * cellSize + cellSize / 2f;
            var correction = MathHelper.Clamp(center - coordinate, -_speed, _speed);
            var aligned = camera.Position + (verticalMovement
                ? new Vector2(correction, 0)
                : new Vector2(0, correction));
            var alignedRect = new Rectangle((int)aligned.X - DefaultHorizontalCellSize / 2,
                (int)aligned.Y - DefaultVerticalCellSize / 2, DefaultHorizontalCellSize, DefaultVerticalCellSize);
            if (correction != 0 && !GuardBounds(aligned) && !trees.Any(a => a.Intersects(alignedRect)))
            {
                camera.SetPosition(aligned);
            }

            return;
        }
        if (!GuardBounds(pos))
        {
            camera.SetPosition(pos); // = pos;
        }
    }

    /// <summary>
    /// Marks the wizard's current maze cell as visited.
    /// </summary>
    /// <param name="camera">
    /// Kept for the existing interface, currentCell determines which cell is marked visited.
    /// </param>
    /// <param name="currentCell">The wizard's current rectangle in world coordinates.</param>
    public void UpdateVisitedCells(Camera2D camera, Rectangle currentCell)
    {
        Cells[currentCell.X / DefaultHorizontalCellSize, currentCell.Y / DefaultHorizontalCellSize].IsVisited = true;
    }

    private bool GuardBounds(Vector2 newPos)
    {
        var isGuarded = false;
        // Do logic not to move the camera it it hits the bounds of the maze
        //Vector2 camPosAdjustment = new Vector2(accelerometerState.X * 50, accelerometerState.Y * 50);
        //camera.Position = camera.Position + camPosAdjustment;

        //Protect bounds of maze
        /*
        if  x < 0 then
            x = 0
        elseif x + w > world_w
            x = world_w - w

        if y < 0 then
            y = 0
        elseif y + h > world_h
            y = world_h - h
        */

        //if (camera.Position.X < Start.X + view.Width / 2)
        if (newPos.X < Start.X + DefaultHorizontalCellSize / 2f)
        {
            //camera.Position = new Vector2(Start.X, camera.Position.Y);
            isGuarded = true;
            //camera.Position = new Vector2(Start.X + view.Width / 2, camera.Position.Y);
        }
        //else if (camera.Position.X + view.Width / 2 > Width)
        else if (newPos.X > Width - DefaultHorizontalCellSize / 2f)
        {
            //camera.Position = new Vector2(Width - DefaultHorizontalCellSize, camera.Position.Y);
            isGuarded = true;
            //camera.Position = new Vector2(Width - view.Width / 2, camera.Position.Y);
        }
        //if (camera.Position.Y < Start.Y + view.Height / 2)
        if (newPos.Y < Start.Y + DefaultVerticalCellSize / 2f)
        {
            //camera.Position = new Vector2(camera.Position.X, Start.Y);
            isGuarded = true;
            //camera.Position = new Vector2(camera.Position.X, Start.Y + view.Height / 2);
        }
        //else if (camera.Position.Y + view.Height / 2 > Height)
        else if (newPos.Y > Height - DefaultVerticalCellSize / 2f)
        {
            //camera.Position = new Vector2(camera.Position.X, Height - DefaultVerticalCellSize);
            isGuarded = true;
            //camera.Position = new Vector2(camera.Position.X, Height - view.Height / 2);
        }

        return isGuarded;
    }
}
