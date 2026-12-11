using System;

namespace Lost.Shared.Entities;

public sealed class JumpState
{
    private const float Duration = 0.65f;
    private const float CooldownDuration = 1.6f;
    private float _airborneSeconds;
    public float CooldownSeconds { get; private set; }
    public bool IsAirborne => _airborneSeconds > 0;
    public float ReadyFraction => 1f - Math.Clamp(CooldownSeconds / CooldownDuration, 0, 1);
    public float Height => IsAirborne ? 64f * (float)Math.Sin(Math.PI * (1f - _airborneSeconds / Duration)) : 0f;

    /// <summary>
    /// Starts a jump if the previous jump's cooldown has finished, returning whether it started.
    /// </summary>
    /// <returns>True if a new jump starts, false while the jump cooldown is still active.</returns>
    public bool TryStart()
    {
        if (CooldownSeconds > 0 || IsAirborne)
        {
            return false;
        }

        _airborneSeconds = Duration;
        CooldownSeconds = CooldownDuration;
        return true;
    }

    /// <summary>
    /// Advances the jump's airborne time and cooldown.
    /// </summary>
    /// <param name="elapsed">The elapsed seconds to advance the update or timer.</param>
    public void Update(float elapsed)
    {
        _airborneSeconds = Math.Max(0, _airborneSeconds - elapsed);
        CooldownSeconds = Math.Max(0, CooldownSeconds - elapsed);
    }
}
