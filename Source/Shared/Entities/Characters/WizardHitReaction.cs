using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Lost.Shared.Entities.Characters;

/// <summary>Short-lived visual feedback that never changes the wizard's gameplay position.</summary>
public sealed class WizardHitReaction
{
    private const float Duration = .55f;
    private float _remaining;
    private Vector2 _direction = Vector2.UnitX;

    public bool IsActive => _remaining > 0;
    private float Strength => _remaining / Duration;

    public void Trigger(Vector2 awayFrom)
    {
        _remaining = Duration;
        _direction = awayFrom.LengthSquared() > .0001f ? Vector2.Normalize(awayFrom) : Vector2.UnitX;
    }

    public void Update(float elapsed)
    {
        _remaining = Math.Max(0, _remaining - Math.Max(0, elapsed));
    }

    public void Reset() => _remaining = 0;

    public Vector2 Offset => _direction * (9f * Strength);
    public float Angle => (_direction.X < 0 ? -1f : 1f) * .14f * Strength;

    public Color Tint(Color normal)
    {
        if (!IsActive)
        {
            return normal;
        }

        var flash = .55f + .4f * (float)Math.Abs(Math.Sin((Duration - _remaining) * 22f));
        return Color.Lerp(normal, Color.OrangeRed, flash * Strength);
    }

    public void DrawBurst(SpriteBatch batch, Texture2D glow, Texture2D sparkle, Rectangle bounds)
    {
        if (!IsActive)
        {
            return;
        }

        var progress = 1f - Strength;
        var center = bounds.Center.ToVector2();
        var radius = bounds.Width * (.33f + progress * .38f);
        var halo = bounds;
        halo.Inflate((int)(16 + progress * 18), (int)(16 + progress * 18));
        batch.Draw(glow, halo, Color.OrangeRed * (Strength * .4f));
        for (var i = 0; i < 6; i++)
        {
            var angle = i * MathHelper.TwoPi / 6f + .35f;
            var point = center + new Vector2((float)Math.Cos(angle), (float)Math.Sin(angle)) * radius;
            var size = Math.Max(3, (int)(12 * Strength));
            batch.Draw(sparkle, new Rectangle((int)point.X - size / 2, (int)point.Y - size / 2, size, size),
                Color.Gold * Strength);
        }
    }
}
