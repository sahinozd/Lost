using System;
using Microsoft.Xna.Framework.Input;

namespace Lost.Shared;

public class MenuNavigation
{
    private KeyboardState _previous;
    private int _heldDirection;
    private float _repeatSeconds;
    public int SelectedIndex { get; private set; }

    /// <summary>
    /// Selects the first menu button and clears held navigation repeat state.
    /// </summary>
    public void ResetSelection()
    {
        SelectedIndex = 0;
        _heldDirection = 0;
        _repeatSeconds = 0;
    }

    /// <summary>
    /// Updates keyboard menu selection and returns whether Enter or Space activated the selected button.
    /// </summary>
    /// <param name="keyboard">The keyboard state to read for this update.</param>
    /// <param name="count">The number of selectable menu buttons, with zero disabling activation.</param>
    /// <param name="elapsed">The elapsed seconds to advance the update or timer.</param>
    /// <returns>
    /// True when Enter or Space newly activates a button, false for no activation or an empty menu.
    /// </returns>
    public bool Update(KeyboardState keyboard, int count, float elapsed)
    {
        var activate = (keyboard.IsKeyDown(Keys.Enter) && _previous.IsKeyUp(Keys.Enter)) ||
            (keyboard.IsKeyDown(Keys.Space) && _previous.IsKeyUp(Keys.Space));
        _previous = keyboard;
        if (count == 0)
        {
            return false;
        }

        SelectedIndex = Math.Clamp(SelectedIndex, 0, count - 1);
        var backward = keyboard.IsKeyDown(Keys.Up) || keyboard.IsKeyDown(Keys.W) || keyboard.IsKeyDown(Keys.Left);
        var forward = keyboard.IsKeyDown(Keys.Down) || keyboard.IsKeyDown(Keys.S) || keyboard.IsKeyDown(Keys.Right);
        var direction = forward == backward ? 0 : forward ? 1 : -1;
        if (direction == 0)
        {
            _heldDirection = 0;
            _repeatSeconds = 0;
        }
        else if (direction != _heldDirection)
        {
            SelectedIndex = (SelectedIndex + direction + count) % count;
            _heldDirection = direction;
            _repeatSeconds = 0.4f;
        }
        else
        {
            _repeatSeconds -= elapsed;
            if (_repeatSeconds <= 0)
            {
                SelectedIndex = (SelectedIndex + direction + count) % count;
                _repeatSeconds = 0.12f;
            }
        }
        return activate;
    }
}
