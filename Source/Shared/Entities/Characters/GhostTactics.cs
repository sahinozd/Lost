using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Xna.Framework;

namespace Lost.Shared.Entities.Characters;

public static class GhostTactics
{
    /// <summary>
    /// Chooses an available direction, sometimes favoring a step toward the wizard.
    /// </summary>
    /// <param name="options">The directions available at the ghost's current position.</param>
    /// <param name="ghost">The ghost's current center in world coordinates.</param>
    /// <param name="wizard">The wizard's center used to score pursuit moves.</param>
    /// <param name="cellSize">The size of a step used to compare possible ghost positions.</param>
    /// <param name="chaseChance">The chance of favoring a step toward the wizard, from zero to one.</param>
    /// <param name="random">The random source used to choose among available options.</param>
    /// <returns>The chosen direction, or Direction.None when no moves are available.</returns>
    public static Direction ChooseDirection(IReadOnlyList<Direction> options, Point ghost, Point wizard,
        int cellSize, float chaseChance, Random random)
    {
        if (options.Count == 0)
        {
            return Direction.None;
        }

        var choice = options[random.Next(options.Count)];
        if (options.Count <= 1 || Vector2.DistanceSquared(ghost.ToVector2(), wizard.ToVector2()) > 480f * 480f ||
            random.NextDouble() >= chaseChance)
        {
            return choice;
        }

        return options.OrderBy(direction => DistanceAfterStep(direction, ghost, wizard, cellSize)).First();
    }

    private static int DistanceAfterStep(Direction direction, Point ghost, Point target, int cellSize)
    {
        int x = ghost.X, y = ghost.Y;
        switch (direction)
        {
            case Direction.Left: x -= cellSize; break;
            case Direction.Right: x += cellSize; break;
            case Direction.Up: y -= cellSize; break;
            case Direction.Down: y += cellSize; break;
        }
        return Math.Abs(target.X - x) + Math.Abs(target.Y - y);
    }
}
