using Microsoft.Xna.Framework;

namespace Lost.Shared.Screens;

public interface IScreen
{
    Rectangle[] KeyboardTargets { get; }
    /// <summary>
    /// Updates the screen's state and input for the current frame.
    /// </summary>
    /// <param name="gameTime">Timing information for the current frame.</param>
    void Update(GameTime gameTime);
    /// <summary>
    /// Draws the screen for the current frame.
    /// </summary>
    /// <param name="gameTime">Timing information for the current frame.</param>
    void Draw(GameTime gameTime);
}
