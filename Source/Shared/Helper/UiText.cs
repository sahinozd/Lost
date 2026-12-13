using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Lost.Shared.Helper;

public static class UiText
{
    /// <summary>
    /// Finds a text scale that fits the bounds and padding without exceeding the maximum.
    /// </summary>
    /// <param name="measured">The unscaled width and height of the measured text.</param>
    /// <param name="bounds">The text area, which must leave room for padding on every side.</param>
    /// <param name="maximumScale">The largest allowed text scale, which must be greater than zero.</param>
    /// <param name="padding">The space to leave around the text, in the bounds' coordinate units.</param>
    /// <returns>A scale that fits the measured text and does not exceed maximumScale.</returns>
    public static float FitScale(Vector2 measured, Rectangle bounds, float maximumScale = 1f, int padding = 12)
    {
        if (bounds.Width <= padding * 2 || bounds.Height <= padding * 2)
        {
            throw new ArgumentException("Text bounds must leave room for padding.", nameof(bounds));
        }

        if (maximumScale <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(maximumScale));
        }

        var widthScale = measured.X > 0 ? (bounds.Width - padding * 2) / measured.X : maximumScale;
        var heightScale = measured.Y > 0 ? (bounds.Height - padding * 2) / measured.Y : maximumScale;
        return Math.Min(maximumScale, Math.Min(widthScale, heightScale));
    }

    /// <summary>
    /// Draws text within the supplied bounds, scaling and optionally centering it to fit.
    /// </summary>
    /// <param name="batch">An already started sprite batch used for drawing.</param>
    /// <param name="font">The font used to measure and draw the text.</param>
    /// <param name="text">The text to display.</param>
    /// <param name="bounds">The text area, which must leave room for padding on every side.</param>
    /// <param name="color">The color used to draw the text or filled progress.</param>
    /// <param name="maximumScale">The largest allowed text scale, which must be greater than zero.</param>
    /// <param name="centered">Whether to center the text horizontally inside the bounds.</param>
    /// <param name="padding">The space to leave around the text, in the bounds' coordinate units.</param>
    public static void Draw(SpriteBatch batch, SpriteFont font, string text, Rectangle bounds,
        Color color, float maximumScale = 1f, bool centered = true, int padding = 12)
    {
        var measured = font.MeasureString(text);
        var scale = FitScale(measured, bounds, maximumScale, padding);
        var size = measured * scale;
        var position = new Vector2(centered ? bounds.Center.X - size.X / 2 : bounds.X + padding,
            bounds.Center.Y - size.Y / 2);
        batch.DrawString(font, text, position, color, 0f, Vector2.Zero, scale, SpriteEffects.None, 0f);
    }
}
