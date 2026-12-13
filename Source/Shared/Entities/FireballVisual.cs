using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Lost.Shared.Entities;

internal static class FireballVisual
{
    private const int FrameSize = 128;
    private static readonly Vector2 FrameCenter = new Vector2(FrameSize / 2f);

    /// <summary>
    /// Draws the fireball's hot core, moving flame, embers and impact flash.
    /// </summary>
    /// <param name="batch">An already started sprite batch used for drawing.</param>
    /// <param name="flame">The fireball sprite sheet containing flame and impact frames.</param>
    /// <param name="glow">The glow texture drawn around the fireball.</param>
    /// <param name="center">The fireball's center in world coordinates.</param>
    /// <param name="direction">
    /// The flame orientation vector, with a rightward fallback if it is near zero.
    /// </param>
    /// <param name="size">The size used to scale the fireball artwork in world units.</param>
    /// <param name="age">The fireball's age in seconds, used to animate its flame.</param>
    /// <param name="impactFrame">The frame to use when drawing the fireball impact.</param>
    /// <param name="impacting">Whether to draw the impact animation rather than the traveling flame.</param>
    public static void Draw(SpriteBatch batch, Texture2D flame, Texture2D glow, Vector2 center,
        Vector2 direction, float size, float age, int impactFrame, bool impacting)
    {
        if (direction.LengthSquared() < 0.0001f)
        {
            direction = Vector2.UnitX;
        }
        else
        {
            direction.Normalize();
        }

        var rotation = (float)Math.Atan2(direction.Y, direction.X);
        var frame = impacting ? impactFrame : (int)(age * 28f) % 11;
        var source = new Rectangle(frame * FrameSize, 0, FrameSize, FrameSize);
        var fade = impacting ? 1f - (impactFrame - 11) / 5f : 1f;
        batch.Draw(glow, center, null, new Color(255, 115, 30) * (.55f * fade),
            0, FrameCenter, size / FrameSize * (impacting ? 1.8f : 1.1f), SpriteEffects.None, 0f);

        if (!impacting)
        {
            var trailGrowth = MathHelper.Clamp(age * 7f, 0f, 1f);
            if (age < .075f)
            {
                batch.Draw(glow, center - direction * age * 900f, null,
                    Color.LightGoldenrodYellow * (1f - age / .075f), 0, FrameCenter,
                    size / FrameSize * .85f, SpriteEffects.None, 0f);
            }
            var sideways = new Vector2(-direction.Y, direction.X);
            for (var i = 0; i < 7; i++)
            {
                var phase = (age * 3f + i / 7f) % 1f;
                var distance = size * (.2f + phase) * trailGrowth;
                var spread = (float)Math.Sin(age * 8f + i * 2.4f) * size * .2f * phase;
                var sparkSize = size * (.055f - .04f * phase);
                var position = center - direction * distance + sideways * spread;
                batch.Draw(glow, position, null, new Color(255, 180, 55) * ((1f - phase) * trailGrowth),
                    0, FrameCenter, sparkSize / FrameSize, SpriteEffects.None, 0f);
            }
        }

        var origin = impacting ? FrameCenter : new Vector2(84, 64);
        batch.Draw(flame, center, source, Color.White, rotation, origin,
            size / FrameSize * (impacting ? 1.4f : 1f), SpriteEffects.None, 0f);
    }
}
