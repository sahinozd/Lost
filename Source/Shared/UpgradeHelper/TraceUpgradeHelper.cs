using Microsoft.Xna.Framework.Graphics;

namespace Lost.Shared.UpgradeHelper;

public class TraceUpgradeHelper : IUpgradeHelper
{
    private readonly GamePropertyBag _bag;

    /// <summary>
    /// Connects the visited path upgrade helper to the shared game state.
    /// </summary>
    /// <param name="bag">The shared game state, assets and services.</param>
    public TraceUpgradeHelper(GamePropertyBag bag)
    {
        _bag = bag;
    }

    /// <summary>
    /// Returns the indicator texture for the player's saved visited path upgrade state.
    /// </summary>
    /// <param name="current">
    /// Kept for the shared interface, the player's saved trail setting is used instead.
    /// </param>
    /// <typeparam name="T">The type of the current upgrade value.</typeparam>
    /// <returns>The enabled or disabled trail indicator from the player's saved setting.</returns>
    public Texture2D GetControlTexture<T>(T current)
    {
        return _bag.UserData.HasTrace ? _bag.Content.ControlsOn : _bag.Content.ControlsOff;
    }

    /// <summary>
    /// Returns the purchase button texture for the visited path upgrade.
    /// </summary>
    /// <param name="current">
    /// Kept for the shared interface, this upgrade always uses the same purchase button.
    /// </param>
    /// <typeparam name="T">The type of the current upgrade value.</typeparam>
    /// <returns>The fixed purchase button texture for the trail upgrade.</returns>
    public Texture2D GetButtonTexture<T>(T current)
    {
        return _bag.Content.Buy125Button;
    }

    /// <summary>
    /// Returns the fixed price of the visited path upgrade.
    /// </summary>
    /// <param name="current">Kept for the shared interface, it does not change the fixed price.</param>
    /// <typeparam name="T">The type of the current upgrade value.</typeparam>
    /// <returns>The fixed trail upgrade price of 125 coins.</returns>
    public int GetPrice<T>(T current)
    {
        return 125;
    }
}
