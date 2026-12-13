using Lost.Shared.Level;

namespace Lost.Shared.Storage;

[Serializable]
public class LevelSetting
{
    // Workaround to be able to serialize
    /// <summary>
    /// Creates an empty level progress record for XML serialization.
    /// </summary>
    public LevelSetting()
    {
    }

    /// <summary>
    /// Creates a progress record for the selected level.
    /// </summary>
    /// <param name="levelType">The level whose assets or state are requested.</param>
    public LevelSetting(LevelType levelType)
    {
        LevelType = levelType;
    }

    public LevelType LevelType { get; set; }
    public bool IsCompleted { get; set; }
    public bool IsAvailable { get; set; }
    public int AmountOfStars { get; set; }
    public string BestTime { get; set; }

}
