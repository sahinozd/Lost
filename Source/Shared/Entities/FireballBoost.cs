using System;
using Lost.Shared.Storage;

namespace Lost.Shared.Entities;

public sealed class FireballBoost
{
    public const float Duration = 30f;
    public static readonly TimeSpan ShotInterval = TimeSpan.FromMilliseconds(320);
    private readonly TimeProvider _clock;
    private long? _startedAt;
    private long? _lastBoostShotAt;

    /// <summary>
    /// Creates a boost timer using the supplied clock, or the system clock by default.
    /// </summary>
    /// <param name="clock">
    /// The clock used to measure real elapsed time, or null to use the system clock.
    /// </param>
    public FireballBoost(TimeProvider clock = null)
    {
        _clock = clock ?? TimeProvider.System;
    }

    public float SecondsLeft => _startedAt.HasValue
        ? (float)Math.Max(0, Duration - _clock.GetElapsedTime(_startedAt.Value).TotalSeconds)
        : 0f;
    public bool IsActive => SecondsLeft > 0;

    /// <summary>
    /// Starts or refreshes thirty real time seconds of unlimited fireballs.
    /// </summary>
    public void Activate()
    {
        if (!IsActive)
        {
            _lastBoostShotAt = null;
        }
        _startedAt = _clock.GetTimestamp();
    }

    /// <summary>
    /// Allows a free shot during the boost, otherwise spends one stored fireball if available.
    /// </summary>
    /// <param name="data">The player's ammunition, decremented only when no free fire boost is active.</param>
    /// <returns>
    /// True if a shot is allowed, false if neither a boost nor stored ammunition is available.
    /// </returns>
    public bool TrySpend(UserData data)
    {
        if (IsActive)
        {
            var now = _clock.GetTimestamp();
            if (_lastBoostShotAt.HasValue &&
                _clock.GetElapsedTime(_lastBoostShotAt.Value, now) < ShotInterval)
            {
                return false;
            }
            _lastBoostShotAt = now;
            return true;
        }

        if (data.OwnedFlames <= 0)
        {
            return false;
        }

        data.OwnedFlames--;
        return true;
    }
}
