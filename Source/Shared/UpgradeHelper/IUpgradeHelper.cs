using Microsoft.Xna.Framework.Graphics;

namespace Lost.Shared.UpgradeHelper;

public interface IUpgradeHelper
{
    /// <summary>
    /// Returns the indicator texture for the current upgrade value.
    /// </summary>
    /// <param name="current">The current upgrade value used to select its indicator, button or price.</param>
    /// <typeparam name="T">The type of the current upgrade value.</typeparam>
    /// <returns>The texture indicating the current upgrade value.</returns>
    Texture2D GetControlTexture<T>(T current);
    /// <summary>
    /// Returns the purchase button texture for the current upgrade value.
    /// </summary>
    /// <param name="current">The current upgrade value used to select its indicator, button or price.</param>
    /// <typeparam name="T">The type of the current upgrade value.</typeparam>
    /// <returns>The purchase button texture associated with the current upgrade value.</returns>
    Texture2D GetButtonTexture<T>(T current);
    /// <summary>
    /// Returns the upgrade price associated with the current value.
    /// </summary>
    /// <param name="current">The current upgrade value used to select its indicator, button or price.</param>
    /// <typeparam name="T">The type of the current upgrade value.</typeparam>
    /// <returns>The coin price associated with the current upgrade value.</returns>
    int GetPrice<T>(T current);
}
