using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;

namespace Lost.Shared.Entities;

public sealed class FireballFlight
{
    private const float Speed = 900f;
    private const int Radius = 18;
    private const float ImpactDuration = 0.45f;
    private readonly Maze _maze;
    private float _flightAge;
    private float _impactAge;

    /// <summary>
    /// Creates a fireball flight with its starting position and travel direction.
    /// </summary>
    /// <param name="maze">The maze whose cells, positions and bounds are used.</param>
    /// <param name="center">The fireball's center in world coordinates.</param>
    /// <param name="direction">
    /// A cardinal travel direction, Direction.None and unsupported values are rejected.
    /// </param>
    public FireballFlight(Maze maze, Vector2 center, Direction direction)
    {
        _maze = maze;
        Position = center;
        Velocity = direction switch
        {
            Direction.Left => new Vector2(-Speed, 0),
            Direction.Right => new Vector2(Speed, 0),
            Direction.Up => new Vector2(0, -Speed),
            Direction.Down => new Vector2(0, Speed),
            _ => throw new ArgumentOutOfRangeException(nameof(direction))
        };
    }

    public Vector2 Position { get; private set; }
    public Vector2 Velocity { get; }
    public Rectangle Bounds => new Rectangle((int)Math.Round(Position.X) - Radius,
        (int)Math.Round(Position.Y) - Radius, Radius * 2, Radius * 2);
    public bool HasImpacted { get; private set; }
    public bool DestroyedWall { get; private set; }
    public int HitGhostIndex { get; private set; } = -1;
    public bool IsFinished { get; private set; }
    public float Age { get; private set; }
    public int ImpactFrame => 11 + Math.Min(4, (int)(_impactAge / 0.09f));

    /// <summary>
    /// Advances the flight, checks walls and creatures, and updates the impact animation.
    /// </summary>
    /// <param name="elapsed">The elapsed seconds to advance the update or timer.</param>
    /// <param name="ghosts">
    /// The collision rectangles of creatures that can be hit, in the order used for the hit index.
    /// </param>
    public void Update(float elapsed, IReadOnlyList<Rectangle> ghosts)
    {
        if (IsFinished)
        {
            return;
        }

        Age += elapsed;
        if (HasImpacted)
        {
            AdvanceImpact(elapsed);
            return;
        }

        var remaining = elapsed;
        // Steps smaller than the hitbox prevent fast shots tunneling through a target.
        while (remaining > 0 && !HasImpacted && !IsFinished)
        {
            var step = Math.Min(remaining, 12f / Speed);
            Position += Velocity * step;
            _flightAge += step;
            remaining -= step;
            if (Position.X < 0 || Position.Y < 0 || Position.X >= _maze.Width ||
                Position.Y >= _maze.Height || _flightAge >= 12f)
            {
                IsFinished = true;
                break;
            }

            var bounds = Bounds;
            var minX = Math.Max(0, bounds.Left / _maze.DefaultHorizontalCellSize);
            var maxX = Math.Min(_maze.HorizontalCells - 1, (bounds.Right - 1) / _maze.DefaultHorizontalCellSize);
            var minY = Math.Max(0, bounds.Top / _maze.DefaultVerticalCellSize);
            var maxY = Math.Min(_maze.VerticalCells - 1, (bounds.Bottom - 1) / _maze.DefaultVerticalCellSize);
            for (var x = minX; x <= maxX && !HasImpacted; x++)
            {
                for (var y = minY; y <= maxY && !HasImpacted; y++)
                {
                    var cell = _maze.Cells[x, y];
                    if (cell.Value != 1 && cell.Value != -1)
                    {
                        continue;
                    }

                    HasImpacted = true;
                    var wall = new Rectangle(x * _maze.DefaultHorizontalCellSize, y * _maze.DefaultVerticalCellSize,
                        _maze.DefaultHorizontalCellSize, _maze.DefaultVerticalCellSize);
                    Position = wall.Center.ToVector2();
                    if (cell.Value == 1)
                    {
                        cell.Value = 0;
                        _maze.TreeCells[x, y] = Rectangle.Empty;
                        _maze.PathCells[x, y] = wall;
                        DestroyedWall = true;
                    }
                }
            }

            if (!HasImpacted)
            {
                for (var i = 0; i < ghosts.Count; i++)
                {
                    if (!bounds.Intersects(ghosts[i]))
                    {
                        continue;
                    }

                    HitGhostIndex = i;
                    Position = ghosts[i].Center.ToVector2();
                    HasImpacted = true;
                    break;
                }
            }
        }
        if (HasImpacted)
        {
            AdvanceImpact(remaining);
        }
    }

    private void AdvanceImpact(float elapsed)
    {
        _impactAge += elapsed;
        IsFinished = _impactAge >= ImpactDuration;
    }
}
