using Lost.Shared.Entities;
using Microsoft.Xna.Framework.Input;

namespace Lost.Shared;

public static class KeyboardControls
{
    /// <summary>
    /// Reads one movement direction from arrows or WASD, cancelling opposing keys.
    /// </summary>
    /// <param name="keyboard">The keyboard state to read for this update.</param>
    /// <returns>One movement direction, or Direction.None when no unopposed movement key is held.</returns>
    public static Direction Movement(KeyboardState keyboard)
    {
        var left = keyboard.IsKeyDown(Keys.Left) || keyboard.IsKeyDown(Keys.A);
        var right = keyboard.IsKeyDown(Keys.Right) || keyboard.IsKeyDown(Keys.D);
        var up = keyboard.IsKeyDown(Keys.Up) || keyboard.IsKeyDown(Keys.W);
        var down = keyboard.IsKeyDown(Keys.Down) || keyboard.IsKeyDown(Keys.S);
        if (left != right)
        {
            return left ? Direction.Left : Direction.Right;
        }

        if (up != down)
        {
            return up ? Direction.Up : Direction.Down;
        }

        return Direction.None;
    }

    /// <summary>
    /// Checks whether Space or either Ctrl key is held to fire.
    /// </summary>
    /// <param name="keyboard">The keyboard state to read for this update.</param>
    /// <returns>True while Space or either Ctrl key is held, otherwise false.</returns>
    public static bool Fire(KeyboardState keyboard) =>
        keyboard.IsKeyDown(Keys.Space) || keyboard.IsKeyDown(Keys.LeftControl) || keyboard.IsKeyDown(Keys.RightControl);

    /// <summary>
    /// Checks whether J is held to jump.
    /// </summary>
    /// <param name="keyboard">The keyboard state to read for this update.</param>
    /// <returns>True while J is held, otherwise false.</returns>
    public static bool Jump(KeyboardState keyboard) => keyboard.IsKeyDown(Keys.J);
}

/// <summary>Requires a release after opening gameplay before accepting the fire key.</summary>
public sealed class KeyboardFireInput
{
    private bool _ready;

    public bool Update(KeyboardState keyboard)
    {
        var down = KeyboardControls.Fire(keyboard);
        if (!down)
        {
            _ready = true;
        }
        return _ready && down;
    }
}
