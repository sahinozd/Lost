using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Xna.Framework;

namespace Lost.Shared.Entities;

public class LostLightQuest
{
    public const int CompletionCoins = 25;
    private readonly List<Point> _remaining;
    private readonly int _total;
    private float _age;

    /// <summary>
    /// Chooses reachable, unoccupied cells for the level's optional spirit rescues.
    /// </summary>
    /// <param name="maze">The maze whose cells, positions and bounds are used.</param>
    /// <param name="occupied">
    /// Maze cell coordinates already occupied and unavailable for new placements.
    /// </param>
    public LostLightQuest(Maze maze, IEnumerable<Point> occupied)
    {
        _remaining = SelectCells(maze.Cells, maze.Start, maze.End, occupied);
        _total = _remaining.Count;
    }

    public int Collected { get { return _total - _remaining.Count; } }
    public int Total { get { return _total; } }
    public float MessageSeconds { get; private set; }
    public float RevealSeconds { get; private set; }
    public string Message { get; private set; }
    public bool IsComplete { get { return _total > 0 && _remaining.Count == 0; } }

    /// <summary>
    /// Records a rescue at the given cell, starts a path reveal and clears an active movement curse.
    /// </summary>
    /// <param name="cell">The horizontal and vertical maze cell coordinates.</param>
    /// <param name="curse">An optional movement curse to clear, or null if no curse state is supplied.</param>
    /// <returns>True if this call rescued a remaining spirit, false if that cell had no spirit left.</returns>
    public bool TryCollect(Point cell, MovementCurse curse = null)
    {
        if (!_remaining.Remove(cell))
        {
            return false;
        }

        RevealSeconds = IsComplete ? 18f : 5f;
        Message = IsComplete ? $"All spirits rescued! +1 fireball and +{CompletionCoins} coins!"
            : $"Spirit rescued ({Collected}/{Total})! +1 fireball. Paths revealed!";
        if (curse != null && curse.IsActive)
        {
            curse.Clear();
            Message += " Curse lifted!";
        }
        MessageSeconds = 4f;
        return true;
    }

    /// <summary>
    /// Selects up to three spaced spirit cells, avoiding occupied cells and the maze endpoints.
    /// </summary>
    /// <param name="cells">The maze cell grid, indexed by horizontal and vertical cell coordinates.</param>
    /// <param name="start">The maze entry cell used as the starting point.</param>
    /// <param name="end">The maze exit cell, which is excluded from spirit placement.</param>
    /// <param name="occupied">
    /// Maze cell coordinates already occupied and unavailable for new placements.
    /// </param>
    /// <returns>Up to three reachable spirit positions in maze cell coordinates.</returns>
    public static List<Point> SelectCells(MazeCell[,] cells, Point start, Point end, IEnumerable<Point> occupied)
    {
        var blocked = new HashSet<Point>(occupied) { start, end };
        var distances = Maze.GetPathDistances(cells, start);
        var offsets = new[] { new Point(1, 0), new Point(-1, 0), new Point(0, 1), new Point(0, -1) };
        bool Open(Point p) => p.X >= 0 && p.Y >= 0 && p.X < cells.GetLength(0) &&
            p.Y < cells.GetLength(1) && cells[p.X, p.Y].Value == 0;
        var candidates = distances.Keys.Where(p => !blocked.Contains(p) && distances[p] >= 5 &&
            p.X > 0 && p.Y > 0 && p.X < cells.GetLength(0) - 1 && p.Y < cells.GetLength(1) - 1)
            .OrderBy(p => offsets.Count(offset => Open(p + offset)) == 1 ? 0 : 1)
            .ThenBy(p => distances[p]).ToList();
        var selected = new List<Point>();
        foreach (var candidate in candidates)
        {
            if (selected.All(p => Math.Abs(p.X - candidate.X) + Math.Abs(p.Y - candidate.Y) >= 6))
            {
                selected.Add(candidate);
            }

            if (selected.Count == 3)
            {
                break;
            }
        }
        return selected;
    }

    /// <summary>
    /// Checks for nearby spirit rescues, grants their rewards and updates reveal and message timers.
    /// </summary>
    /// <param name="bag">The shared game state, assets and services.</param>
    /// <param name="maze">The maze whose cells, positions and bounds are used.</param>
    /// <param name="gameTime">Timing information for the current frame.</param>
    /// <param name="curse">The wizard's movement curse to clear on a rescue.</param>
    public void Update(GamePropertyBag bag, Maze maze, GameTime gameTime, MovementCurse curse)
    {
        var elapsed = (float)gameTime.ElapsedGameTime.TotalSeconds;
        _age += elapsed;
        MessageSeconds = Math.Max(0, MessageSeconds - elapsed);
        RevealSeconds = Math.Max(0, RevealSeconds - elapsed);
        var position = bag.Camera2D.Position;
        for (var i = _remaining.Count - 1; i >= 0; i--)
        {
            var cell = _remaining[i];
            var center = new Vector2((cell.X + 0.5f) * maze.DefaultHorizontalCellSize,
                (cell.Y + 0.5f) * maze.DefaultVerticalCellSize);
            if (Vector2.DistanceSquared(center, position) > 52 * 52)
            {
                continue;
            }

            TryCollect(cell, curse);
            var data = bag.UserData;
            data.OwnedFlames++;
            if (IsComplete)
            {
                bag.RunCoins.Earn(CompletionCoins);
            }

            bag.UserData = data;
            bag.GameSound.PlayDiamond();
            bag.Haptics.Play(HapticEvent.Control);
        }
    }

    /// <summary>
    /// Draws the remaining friendly spirits with their bobbing animation.
    /// </summary>
    /// <param name="bag">The shared game state, assets and services.</param>
    /// <param name="maze">The maze whose cells, positions and bounds are used.</param>
    public void Draw(GamePropertyBag bag, Maze maze)
    {
        foreach (var cell in _remaining)
        {
            var center = new Vector2((cell.X + 0.5f) * maze.DefaultHorizontalCellSize,
                (cell.Y + 0.5f) * maze.DefaultVerticalCellSize);
            var bob = (float)Math.Sin(_age * 3 + cell.X) * 5;
            bag.SpriteBatch.Draw(bag.Content.RescueSpirit,
                new Rectangle((int)center.X - 36, (int)(center.Y + bob) - 36, 72, 72), Color.White);
        }
    }
}
