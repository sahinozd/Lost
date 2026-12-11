using Lost.Shared.Helper;
using Microsoft.Xna.Framework.Graphics;

namespace Lost.Shared.UpgradeHelper;

public class ViewUpgradeHelper : IUpgradeHelper
{
    private readonly GamePropertyBag _bag;

    /// <summary>
    /// Connects the visibility upgrade helper to the shared game state.
    /// </summary>
    /// <param name="bag">The shared game state, assets and services.</param>
    public ViewUpgradeHelper(GamePropertyBag bag)
    {
        _bag = bag;
    }

    /// <summary>
    /// Returns the indicator texture for the current visibility upgrade level.
    /// </summary>
    /// <param name="current">The current visibility radius, converted to an integer.</param>
    /// <typeparam name="T">The type of the current upgrade value.</typeparam>
    /// <returns>The indicator texture corresponding to the visibility radius.</returns>
    public Texture2D GetControlTexture<T>(T current)
    {
        var tmp = GenericsHelper.ConvertValue<int>(current);
        Texture2D returnTexture;
        switch (tmp)
        {
            case 300:
                returnTexture = _bag.Content.ControlsLevel0Of4;
                break;
            case 400:
                returnTexture = _bag.Content.ControlsLevel1Of4;
                break;
            case 500:
                returnTexture = _bag.Content.ControlsLevel2Of4;
                break;
            case 600:
                returnTexture = _bag.Content.ControlsLevel3Of4;
                break;
            case 700:
                returnTexture = _bag.Content.ControlsLevel4Of4;
                break;
            default:
                returnTexture = _bag.Content.ControlsLevel0Of4;
                break;
        }

        return returnTexture;
    }

    /// <summary>
    /// Returns the purchase button texture for the current visibility upgrade level.
    /// </summary>
    /// <param name="current">The current visibility radius, converted to an integer.</param>
    /// <typeparam name="T">The type of the current upgrade value.</typeparam>
    /// <returns>The purchase button texture associated with the visibility radius.</returns>
    public Texture2D GetButtonTexture<T>(T current)
    {
        var tmp = GenericsHelper.ConvertValue<int>(current);
        Texture2D returnTexture;
        switch (tmp)
        {
            case 300:
                returnTexture = _bag.Content.Buy50Button;
                break;
            case 400:
                returnTexture = _bag.Content.Buy75Button;
                break;
            case 500:
                returnTexture = _bag.Content.Buy100Button;
                break;
            case 600:
                returnTexture = _bag.Content.Buy125Button;
                break;
            case 700:
                returnTexture = _bag.Content.Buy150Button;
                break;
            default:
                returnTexture = _bag.Content.Buy150Button;
                break;
        }

        return returnTexture;
    }

    /// <summary>
    /// Returns the price associated with the current visibility upgrade level.
    /// </summary>
    /// <param name="current">The current visibility radius, converted to an integer.</param>
    /// <typeparam name="T">The type of the current upgrade value.</typeparam>
    /// <returns>The coin price associated with the visibility radius.</returns>
    public int GetPrice<T>(T current)
    {
        var tmp = GenericsHelper.ConvertValue<int>(current);
        int price;
        switch (tmp)
        {
            case 300:
                price = 50;
                break;
            case 400:
                price = 75;
                break;
            case 500:
                price = 100;
                break;
            case 600:
                price = 125;
                break;
            case 700:
                price = 150;
                break;
            default:
                price = 150;
                break;
        }

        return price;
    }
}
