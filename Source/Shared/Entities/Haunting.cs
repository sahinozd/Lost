using System;
using Lost.Shared.Level;
using Microsoft.Xna.Framework;

namespace Lost.Shared.Entities;

public sealed class Haunting
{
    private float _elapsed;
    private int _nextMoment;
    private static readonly float[] Moments = { 24f, 76f };
    public string Name { get; }
    public string Description { get; }
    public Color Color { get; }
    public float Elapsed => _elapsed;
    public float ApparitionSeconds { get; private set; }
    public int MomentsSeen { get; private set; }

    /// <summary>
    /// Selects the visual identity and introduction for the chosen maze.
    /// </summary>
    /// <param name="level">The numbered or random maze being explored.</param>
    public Haunting(LevelType level)
    {
        (Name, Description, Color) = level switch
        {
            LevelType.Level1 => ("Whispering Woods", "The trees are watching.", new Color(90, 150, 128)),
            LevelType.Level2 => ("Moonlit Ruins", "Old stones remember.", new Color(125, 155, 200)),
            LevelType.Level3 => ("The Forgotten Graveyard", "Something stirs beneath the mist.", new Color(128, 172, 150)),
            LevelType.Level4 => ("Lantern Waltz", "Follow the fading lights.", new Color(220, 159, 87)),
            LevelType.Level5 => ("Hollow Chapel", "Listen for the distant bell.", new Color(195, 164, 125)),
            LevelType.Level6 => ("Spectral Chase", "The shadows are restless.", new Color(169, 102, 113)),
            LevelType.Level7 => ("Frozen Echoes", "Cold whispers fill the passages.", new Color(132, 190, 218)),
            LevelType.Level8 => ("Witching Ritual", "Do not linger in the dark.", new Color(176, 128, 190)),
            LevelType.Level9 => ("Homeward Shadows", "The way home is close.", new Color(207, 165, 111)),
            _ => ("The Shifting Woods", "No two journeys are alike.", new Color(105, 159, 136))
        };
    }

    /// <summary>
    /// Advances at most two brief, harmless sightings without affecting the maze or player.
    /// </summary>
    /// <param name="seconds">The finite, non-negative elapsed time in seconds.</param>
    public void Update(float seconds)
    {
        if (!float.IsFinite(seconds) || seconds < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(seconds));
        }
        _elapsed += seconds;
        ApparitionSeconds = Math.Max(0, ApparitionSeconds - seconds);
        if (_nextMoment < Moments.Length && _elapsed >= Moments[_nextMoment] && ApparitionSeconds == 0)
        {
            _nextMoment++;
            MomentsSeen++;
            ApparitionSeconds = 3f;
        }
    }
}
