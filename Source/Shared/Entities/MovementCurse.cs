using System;

namespace Lost.Shared.Entities;

public sealed class MovementCurse
{
    public float SecondsLeft { get; private set; }
    public bool IsActive => SecondsLeft > 0;
    /// <summary>
    /// Starts a four second movement curse if none is active, without refreshing an existing curse.
    /// </summary>
    /// <returns>True if the curse starts, false if a curse is already active.</returns>
    public bool TryApply()
    {
        if (IsActive)
        {
            return false;
        }

        SecondsLeft = 4f;
        return true;
    }

    /// <summary>
    /// Counts down the movement curse using elapsed seconds.
    /// </summary>
    /// <param name="elapsed">The elapsed seconds to advance the update or timer.</param>
    public void Update(float elapsed) => SecondsLeft = Math.Max(0, SecondsLeft - elapsed);
    /// <summary>
    /// Clears the movement curse immediately.
    /// </summary>
    public void Clear() => SecondsLeft = 0;

    /// <summary>
    /// Reverses movement while cursed, otherwise returns the original direction.
    /// </summary>
    /// <param name="direction">The direction used for movement or firing.</param>
    /// <returns>The reversed direction while cursed, or the unchanged direction otherwise.</returns>
    public Direction Transform(Direction direction)
    {
        if (!IsActive)
        {
            return direction;
        }

        return direction switch
        {
            Direction.Up => Direction.Down,
            Direction.Down => Direction.Up,
            Direction.Left => Direction.Right,
            Direction.Right => Direction.Left,
            _ => Direction.None
        };
    }
}
