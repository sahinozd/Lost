using System;

namespace Lost.Shared.Entities;

public sealed class HauntedCacheState
{
    public const int CoinReward = 25;
    public const int FireballReward = 2;
    public bool HasOpened { get; private set; }
    public bool HasAwakened { get; private set; }
    public float SecondsLeft { get; private set; }

    /// <summary>
    /// Opens the cache once, starting its two-second warning, unless the wizard is jumping.
    /// </summary>
    /// <param name="isAirborne">Whether the wizard is jumping over the cache instead of opening it.</param>
    /// <returns>True only when the cache opens and its reward should be given.</returns>
    public bool TryOpen(bool isAirborne)
    {
        if (HasOpened || isAirborne)
        {
            return false;
        }

        HasOpened = true;
        SecondsLeft = 2f;
        return true;
    }

    /// <summary>
    /// Counts down the warning and awakens the guardian once its rune is safe to use.
    /// </summary>
    /// <param name="seconds">The finite, non-negative elapsed time, in seconds.</param>
    /// <param name="spawnIsSafe">Whether the rune is clear of the wizard and other creatures.</param>
    /// <returns>True only on the update that should create the guardian.</returns>
    public bool Advance(float seconds, bool spawnIsSafe)
    {
        if (!float.IsFinite(seconds) || seconds < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(seconds));
        }
        if (!HasOpened || HasAwakened)
        {
            return false;
        }

        SecondsLeft = Math.Max(0, SecondsLeft - seconds);
        if (SecondsLeft > 0 || !spawnIsSafe)
        {
            return false;
        }

        HasAwakened = true;
        return true;
    }
}
