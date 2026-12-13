using System;
using Microsoft.Xna.Framework;

namespace Lost.Shared.Entities;

public sealed class JumpState
{
    private const float Duration = 0.65f;
    private const float CooldownDuration = 1.6f;
    private float _airborneSeconds;
    private bool _dodgeCelebrated;
    public float CooldownSeconds { get; private set; }
    public bool IsAirborne => _airborneSeconds > 0;
    public float ReadyFraction => 1f - Math.Clamp(CooldownSeconds / CooldownDuration, 0, 1);
    public float Height => IsAirborne ? 64f * (float)Math.Sin(Math.PI * (1f - _airborneSeconds / Duration)) : 0f;

    /// <summary>Clears jump and cooldown state for a fresh encounter.</summary>
    public void Reset()
    {
        _airborneSeconds = 0;
        CooldownSeconds = 0;
        _dodgeCelebrated = false;
    }

    /// <summary>
    /// Calculates the lifted and enlarged sprite bounds without changing collision.
    /// </summary>
    /// <param name="groundBounds">The wizard's normal bounds on the ground.</param>
    /// <returns>The visual bounds for the current point in the jump.</returns>
    public Rectangle VisualBounds(Rectangle groundBounds)
    {
        var height = Height;
        var scale = 1f + .25f * height / 64f;
        var width = (int)Math.Round(groundBounds.Width * scale);
        var spriteHeight = (int)Math.Round(groundBounds.Height * scale);
        return new Rectangle(groundBounds.Center.X - width / 2,
            groundBounds.Bottom - spriteHeight - (int)height, width, spriteHeight);
    }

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
        _dodgeCelebrated = false;
        return true;
    }

    /// <summary>
    /// Recognizes the first avoided creature contact in this jump.
    /// </summary>
    /// <param name="overlapsCreature">Whether the wizard overlaps an active creature's contact area.</param>
    /// <returns>True once per jump when contact is avoided, otherwise false.</returns>
    public bool TryCelebrateDodge(bool overlapsCreature)
    {
        if (!IsAirborne || !overlapsCreature || _dodgeCelebrated)
        {
            return false;
        }

        _dodgeCelebrated = true;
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
