using System;
using Lost.Shared.Storage;

namespace Lost.Shared.Entities;

public sealed class RunCoins
{
    private bool _settled;
    public int Pending { get; private set; }

    /// <summary>
    /// Holds coins earned during this run until the wizard clears the level.
    /// </summary>
    /// <param name="amount">The non-negative number of coins earned.</param>
    public void Earn(int amount)
    {
        EnsureOpen();
        ArgumentOutOfRangeException.ThrowIfNegative(amount);
        Pending = checked(Pending + amount);
    }

    /// <summary>
    /// Applies a coin penalty to the run's coins first, then to the saved balance.
    /// </summary>
    /// <param name="data">The player's saved balance to use if the run's coins are not enough.</param>
    /// <param name="amount">The non-negative maximum number of coins to remove.</param>
    public void ApplyPenalty(UserData data, int amount)
    {
        EnsureOpen();
        ArgumentNullException.ThrowIfNull(data);
        ArgumentOutOfRangeException.ThrowIfNegative(amount);
        ArgumentOutOfRangeException.ThrowIfNegative(data.Coins);
        var fromRun = Math.Min(Pending, amount);
        Pending -= fromRun;
        data.Coins -= Math.Min(data.Coins, amount - fromRun);
    }

    /// <summary>
    /// Banks remaining run coins on a clear, or discards them when the run ends uncleared.
    /// </summary>
    /// <param name="data">The player's saved balance to credit after a clear.</param>
    /// <param name="cleared">Whether the wizard cleared the level.</param>
    /// <returns>The number of coins banked or forfeited.</returns>
    public int Settle(UserData data, bool cleared)
    {
        EnsureOpen();
        ArgumentNullException.ThrowIfNull(data);
        ArgumentOutOfRangeException.ThrowIfNegative(data.Coins);
        var amount = Pending;
        if (cleared)
        {
            data.Coins = checked(data.Coins + amount);
        }
        Pending = 0;
        _settled = true;
        return amount;
    }

    private void EnsureOpen()
    {
        if (_settled)
        {
            throw new InvalidOperationException("The level's coins have already been settled.");
        }
    }
}
