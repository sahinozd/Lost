using Lost.Shared.Helper;
using Microsoft.Xna.Framework.Graphics;

namespace Lost.Shared.UpgradeHelper;

public class AmbientUpgradeHelper : IUpgradeHelper
{
    private readonly GamePropertyBag _bag;

    /// <summary>
    /// Connects the ambient light upgrade helper to the shared game state.
    /// </summary>
    /// <param name="bag">The shared game state, assets and services.</param>
    public AmbientUpgradeHelper(GamePropertyBag bag)
    {
        _bag = bag;
    }

    /// <summary>
    /// Returns the indicator texture for the current ambient light upgrade level.
    /// </summary>
    /// <param name="current">The current ambient light value, converted to a float.</param>
    /// <typeparam name="T">The type of the current upgrade value.</typeparam>
    /// <returns>The indicator texture corresponding to the ambient light level.</returns>
    public Texture2D GetControlTexture<T>(T current)
    {
        var tmp = GenericsHelper.ConvertValue<float>(current);
        Texture2D returnTexture;
        switch ((int)(tmp * 10))
        {
            case 2:
                returnTexture = _bag.Content.ControlsLevel0Of3;
                break;
            case 3:
                returnTexture = _bag.Content.ControlsLevel1Of3;
                break;
            case 4:
                returnTexture = _bag.Content.ControlsLevel2Of3;
                break;
            case 5:
                returnTexture = _bag.Content.ControlsLevel3Of3;
                break;
            default:
                returnTexture = _bag.Content.ControlsLevel0Of3;
                break;
        }

        return returnTexture;
    }

    /// <summary>
    /// Returns the purchase button texture for the current ambient light upgrade level.
    /// </summary>
    /// <param name="current">The current ambient light value, converted to a float.</param>
    /// <typeparam name="T">The type of the current upgrade value.</typeparam>
    /// <returns>The purchase button texture associated with the ambient light level.</returns>
    public Texture2D GetButtonTexture<T>(T current)
    {
        var tmp = GenericsHelper.ConvertValue<float>(current);
        Texture2D returnTexture;
        switch ((int)(tmp * 10))
        {
            case 2:
                returnTexture = _bag.Content.Buy50Button;
                break;
            case 3:
                returnTexture = _bag.Content.Buy100Button;
                break;
            case 4:
                returnTexture = _bag.Content.Buy125Button;
                break;
            case 5:
                returnTexture = _bag.Content.Buy150Button;
                break;
            default:
                returnTexture = _bag.Content.Buy150Button;
                break;
        }

        return returnTexture;
    }

    /// <summary>
    /// Returns the price associated with the current ambient light upgrade level.
    /// </summary>
    /// <param name="current">The current ambient light value, converted to a float.</param>
    /// <typeparam name="T">The type of the current upgrade value.</typeparam>
    /// <returns>The coin price associated with the ambient light level.</returns>
    public int GetPrice<T>(T current)
    {
        var tmp = GenericsHelper.ConvertValue<float>(current);
        int price;
        switch ((int)(tmp * 10))
        {
            case 2:
                price = 50;
                break;
            case 3:
                price = 100;
                break;
            case 4:
                price = 125;
                break;
            case 5:
                price = 150;
                break;
            default:
                price = 150;
                break;
        }

        return price;
    }
}
