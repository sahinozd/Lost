using System;

namespace Lost.Shared.Entities;

public class BanishmentStreak
{
    public int Count { get; private set; }
    public int Coins { get; private set; }
    public float SecondsLeft { get; private set; }
    public bool MagicAwarded { get; private set; }
    public int MagicEarned { get; private set; }

    /// <summary>
    /// Records a banishment, refreshes the chain timer and marks the third defeat's fireball reward.
    /// </summary>
    /// <returns>The coins awarded for this banishment, five, ten or fifteen depending on the chain.</returns>
    public int Register()
    {
        MagicAwarded = SecondsLeft > 0 && Count == 2;
        if (MagicAwarded)
        {
            MagicEarned++;
        }
        Count = SecondsLeft > 0 ? Math.Min(Count + 1, 3) : 1;
        SecondsLeft = 12f;
        var reward = 5 * Count;
        Coins += reward;
        return reward;
    }

    /// <summary>
    /// Counts down the banishment chain and clears its count when the time expires.
    /// </summary>
    /// <param name="elapsed">The elapsed seconds to advance the update or timer.</param>
    public void Update(float elapsed)
    {
        SecondsLeft = Math.Max(0, SecondsLeft - elapsed);
        if (SecondsLeft == 0)
        {
            Count = 0;
        }
    }
}
