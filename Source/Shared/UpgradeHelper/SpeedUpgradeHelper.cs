using Lost.Shared.Helper;
using Microsoft.Xna.Framework.Graphics;

namespace Lost.Shared.UpgradeHelper;

public class SpeedUpgradeHelper : IUpgradeHelper
{
    private readonly GamePropertyBag _bag;

    /// <summary>
    /// Connects the movement speed upgrade helper to the shared game state.
    /// </summary>
    /// <param name="bag">The shared game state, assets and services.</param>
    public SpeedUpgradeHelper(GamePropertyBag bag)
    {
        _bag = bag;
    }

    /// <summary>
    /// Returns the indicator texture for the current movement speed upgrade level.
    /// </summary>
    /// <param name="current">The current movement speed, converted to an integer.</param>
    /// <typeparam name="T">The type of the current upgrade value.</typeparam>
    /// <returns>The indicator texture corresponding to the movement speed.</returns>
    public Texture2D GetControlTexture<T>(T current)
    {
        var tmp = GenericsHelper.ConvertValue<int>(current);
        Texture2D returnTexture;
        switch (tmp)
        {
            case 4:
                returnTexture = _bag.Content.ControlsLevel0Of4;
                break;
            case 5:
                returnTexture = _bag.Content.ControlsLevel1Of4;
                break;
            case 6:
                returnTexture = _bag.Content.ControlsLevel2Of4;
                break;
            case 7:
                returnTexture = _bag.Content.ControlsLevel3Of4;
                break;
            case 8:
                returnTexture = _bag.Content.ControlsLevel4Of4;
                break;
            default:
                returnTexture = _bag.Content.ControlsLevel0Of4;
                break;
        }

        return returnTexture;
    }

    /// <summary>
    /// Returns the purchase button texture for the current movement speed upgrade level.
    /// </summary>
    /// <param name="current">The current movement speed, converted to an integer.</param>
    /// <typeparam name="T">The type of the current upgrade value.</typeparam>
    /// <returns>The purchase button texture associated with the movement speed.</returns>
    public Texture2D GetButtonTexture<T>(T current)
    {
        var tmp = GenericsHelper.ConvertValue<int>(current);
        Texture2D returnTexture;
        switch (tmp)
        {
            case 4:
                returnTexture = _bag.Content.Buy50Button;
                break;
            case 5:
                returnTexture = _bag.Content.Buy75Button;
                break;
            case 6:
                returnTexture = _bag.Content.Buy100Button;
                break;
            case 7:
                returnTexture = _bag.Content.Buy125Button;
                break;
            case 8:
                returnTexture = _bag.Content.Buy150Button;
                break;
            default:
                returnTexture = _bag.Content.Buy150Button;
                break;
        }

        return returnTexture;
    }

    /// <summary>
    /// Returns the price associated with the current movement speed upgrade level.
    /// </summary>
    /// <param name="current">The current movement speed, converted to an integer.</param>
    /// <typeparam name="T">The type of the current upgrade value.</typeparam>
    /// <returns>The coin price associated with the movement speed.</returns>
    public int GetPrice<T>(T current)
    {
        var tmp = GenericsHelper.ConvertValue<int>(current);
        int price;
        switch (tmp)
        {
            case 4:
                price = 50;
                break;
            case 5:
                price = 75;
                break;
            case 6:
                price = 100;
                break;
            case 7:
                price = 125;
                break;
            case 8:
                price = 150;
                break;
            default:
                price = 150;
                break;
        }

        return price;
    }
}
