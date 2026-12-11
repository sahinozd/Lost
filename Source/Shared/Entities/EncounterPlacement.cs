using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Xna.Framework;

namespace Lost.Shared.Entities;

public static class EncounterPlacement
{
    /// <summary>
    /// Finds a free, reachable spawn cell near the preferred path distance, or throws if none is available.
    /// </summary>
    /// <param name="maze">The maze whose cells, positions and bounds are used.</param>
    /// <param name="occupied">
    /// Maze cell coordinates already occupied and unavailable for new placements.
    /// </param>
    /// <param name="preferredDistance">
    /// The preferred path distance from the entry, measured in maze cells.
    /// </param>
    /// <returns>An available spawn cell in maze coordinates.</returns>
    public static Point FindCell(Maze maze, IEnumerable<Point> occupied, int preferredDistance)
    {
        var blocked = new HashSet<Point>(occupied) { maze.Start, maze.End };
        var available = Maze.GetPathDistances(maze.Cells, maze.Start)
            .Where(pair => pair.Value >= 8 && !blocked.Contains(pair.Key) &&
                pair.Key.X > 0 && pair.Key.Y > 0 && pair.Key.X < maze.HorizontalCells - 1 &&
                pair.Key.Y < maze.VerticalCells - 1)
            .OrderBy(pair => Math.Abs(pair.Value - preferredDistance))
            .ThenBy(pair => pair.Key.Y).ThenBy(pair => pair.Key.X).Select(pair => pair.Key).ToList();
        if (available.Count == 0)
        {
            throw new InvalidOperationException("The maze has no reachable, unoccupied encounter cell.");
        }

        var spaced = available.Where(cell => blocked.All(other =>
            Math.Abs(cell.X - other.X) + Math.Abs(cell.Y - other.Y) >= 5)).ToList();
        return spaced.Count > 0 ? spaced[0] : available[0];
    }
}
