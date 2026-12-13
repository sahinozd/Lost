using System;
using Lost.Shared.Entities;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input.Touch;

namespace Lost.Shared;

public sealed class VirtualJoystick
{
    private int? _touchId;

    public Direction Direction { get; private set; }
    public Vector2 KnobOffset { get; private set; }
    public bool IsActive => _touchId.HasValue;

    /// <summary>
    /// Checks whether the given touch is the one currently controlling the joystick.
    /// </summary>
    /// <param name="id">The touch identifier to check against the tracked joystick touch.</param>
    /// <returns>True if the identifier is currently controlling the joystick, otherwise false.</returns>
    public bool IsTouch(int id) => _touchId == id;

    /// <summary>
    /// Tracks a touch inside the joystick bounds and releases movement when that touch ends.
    /// </summary>
    /// <param name="touches">
    /// The current touch states, including press, movement and release information.
    /// </param>
    /// <param name="bounds">The joystick touch area in virtual screen coordinates.</param>
    /// <param name="toScreen">
    /// The conversion from physical touch positions to the joystick's virtual coordinates.
    /// </param>
    public void Update(TouchCollection touches, Rectangle bounds, Func<Vector2, Vector2> toScreen)
    {
        if (_touchId.HasValue)
        {
            for (var i = 0; i < touches.Count; i++)
            {
                if (touches[i].Id == _touchId && (touches[i].State == TouchLocationState.Pressed ||
                    touches[i].State == TouchLocationState.Moved))
                {
                    SetPosition(toScreen(touches[i].Position), bounds);
                    return;
                }
            }
            Reset();
        }

        for (var i = 0; i < touches.Count; i++)
        {
            if (touches[i].State != TouchLocationState.Pressed)
            {
                continue;
            }

            var position = toScreen(touches[i].Position);
            if (!bounds.Contains(position))
            {
                continue;
            }

            _touchId = touches[i].Id;
            SetPosition(position, bounds);
            return;
        }
    }

    /// <summary>
    /// Releases the joystick touch and clears its direction and knob offset.
    /// </summary>
    public void Reset()
    {
        _touchId = null;
        Direction = Direction.None;
        KnobOffset = Vector2.Zero;
    }

    /// <summary>
    /// Chooses a direction from the joystick offset, using a dead zone and the previous direction to reduce
    /// jitter.
    /// </summary>
    /// <param name="offset">The joystick offset from its center.</param>
    /// <param name="deadZone">The offset radius inside which movement is treated as neutral.</param>
    /// <param name="previous">
    /// The previous joystick direction, used to keep small changes from causing jitter.
    /// </param>
    /// <returns>The chosen cardinal direction, or Direction.None inside the dead zone.</returns>
    public static Direction GetDirection(Vector2 offset, float deadZone, Direction previous)
    {
        if (offset.LengthSquared() < deadZone * deadZone)
        {
            return Direction.None;
        }

        var x = Math.Abs(offset.X);
        var y = Math.Abs(offset.Y);
        var horizontal = x > y;
        if ((previous == Direction.Left && offset.X < 0 || previous == Direction.Right && offset.X > 0) && x * 1.15f >= y)
        {
            horizontal = true;
        }
        else if ((previous == Direction.Up && offset.Y < 0 || previous == Direction.Down && offset.Y > 0) && y * 1.15f >= x)
        {
            horizontal = false;
        }

        return horizontal ? (offset.X < 0 ? Direction.Left : Direction.Right)
            : (offset.Y < 0 ? Direction.Up : Direction.Down);
    }

    private void SetPosition(Vector2 position, Rectangle bounds)
    {
        var offset = position - bounds.Center.ToVector2();
        var radius = Math.Min(bounds.Width, bounds.Height) * 0.32f;
        Direction = GetDirection(offset, radius * 0.25f, Direction);
        KnobOffset = offset.LengthSquared() > radius * radius ? Vector2.Normalize(offset) * radius : offset;
    }
}
