using System;
using Lost.Shared.Level;

namespace Lost.Shared.Entities;

public static class MusicThemes
{
    private static readonly string[] Levels = {
        "WhisperingWoods", "MoonlitRuins", "ClockworkCrypt", "LanternWaltz", "HollowChapel",
        "SpectralChase", "FrozenEchoes", "WitchingRitual", "HomewardShadows"
    };

    public const string Menu = "LostSpookyScore";

    /// <summary>
    /// Returns the soundtrack name for a numbered level, rejecting unsupported level types.
    /// </summary>
    /// <param name="level">The numbered level whose soundtrack is requested.</param>
    /// <returns>The soundtrack asset name for the numbered level.</returns>
    public static string ForLevel(LevelType level)
    {
        var index = (int)level - 1;
        if (index < 0 || index >= Levels.Length)
        {
            throw new ArgumentOutOfRangeException(nameof(level), level, "A numbered level from 1 to 9 is required.");
        }

        return Levels[index];
    }

    /// <summary>
    /// Chooses a level soundtrack for a random maze without repeating the previous theme.
    /// </summary>
    /// <param name="previousTheme">
    /// The last level theme to avoid, or null if there is no previous theme.
    /// </param>
    /// <param name="random">The random source used to choose among available options.</param>
    /// <returns>A level theme name that differs from the previous valid level theme.</returns>
    public static string ForRandomMaze(string previousTheme, Random random)
    {
        var previous = Array.IndexOf(Levels, previousTheme);
        var index = random.Next(previous < 0 ? Levels.Length : Levels.Length - 1);
        if (previous >= 0 && index >= previous)
        {
            index++;
        }

        return Levels[index];
    }
}
