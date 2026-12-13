namespace Lost.Shared;

public class GameConstants
{
    /// <summary>
    /// Sets the game's screen dimensions, upgrade limits and pickup values.
    /// </summary>
    public GameConstants()
    {
        DefaultWidth = 1280;
        DefaultHeight = 768;

        MaxGameSpeed = 8;
        MaxGameSpeedStep = 1;
        MaxGameVisibilityRadius = 700;
        MinGameVisibilityRadius = 300;
        MaxGameVisibilityRadiusStep = 100;
        MaxGameAmbient = 0.5f;
        MaxGameAmbientStep = 0.1f;
        CoinValue = 5;
        DiamondValue = 15;
    }

    public int MaxGameSpeed { get; private set; }
    public int MaxGameSpeedStep { get; private set; }
    public int MaxGameVisibilityRadius { get; private set; }
    public int MinGameVisibilityRadius { get; private set; }
    public int MaxGameVisibilityRadiusStep { get; private set; }
    public float MaxGameAmbient { get; private set; }
    public float MaxGameAmbientStep { get; private set; }
    public int DefaultWidth { get; private set; }
    public int DefaultHeight { get; private set; }

    public int CoinValue { get; private set; }
    public int DiamondValue { get; private set; }
}
