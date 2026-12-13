using System;
using Microsoft.Xna.Framework;

namespace Lost.Shared.Helper;

public static class UiChrome
{
    /// <summary>
    /// Draws an ornate panel without stretching its corners.
    /// </summary>
    /// <param name="bag">The shared game state, assets and services.</param>
    /// <param name="bounds">The rectangle within which the content is drawn or fitted.</param>
    /// <param name="tint">The tint applied to the panel.</param>
    public static void Panel(GamePropertyBag bag, Rectangle bounds, Color tint)
    {
        var texture = bag.Content.OrnatePanel;
        const int sourceCorner = 24;
        var corner = Math.Min(18, Math.Min(bounds.Width, bounds.Height) / 2);
        var sx = new[] { 0, sourceCorner, texture.Width - sourceCorner, texture.Width };
        var sy = new[] { 0, sourceCorner, texture.Height - sourceCorner, texture.Height };
        var dx = new[] { bounds.X, bounds.X + corner, bounds.Right - corner, bounds.Right };
        var dy = new[] { bounds.Y, bounds.Y + corner, bounds.Bottom - corner, bounds.Bottom };
        for (var y = 0; y < 3; y++)
        {
            for (var x = 0; x < 3; x++)
            {
                bag.SpriteBatch.Draw(texture, new Rectangle(dx[x], dy[y], dx[x + 1] - dx[x], dy[y + 1] - dy[y]),
                    new Rectangle(sx[x], sy[y], sx[x + 1] - sx[x], sy[y + 1] - sy[y]), tint);
            }
        }
    }

    /// <summary>
    /// Draws a panel with text scaled to fit inside it.
    /// </summary>
    /// <param name="bag">The shared game state, assets and services.</param>
    /// <param name="bounds">The rectangle within which the content is drawn or fitted.</param>
    /// <param name="text">The text to display.</param>
    /// <param name="color">The color used to draw the text or filled progress.</param>
    /// <param name="scale">The largest text scale to use within the label.</param>
    public static void Label(GamePropertyBag bag, Rectangle bounds, string text, Color color, float scale = 0.8f)
    {
        Panel(bag, bounds, Color.White);
        UiText.Draw(bag.SpriteBatch, bag.Content.Font, text, bounds, color, scale, padding: 10);
    }

    /// <summary>
    /// Draws a progress bar, keeping its filled fraction between zero and one.
    /// </summary>
    /// <param name="bag">The shared game state, assets and services.</param>
    /// <param name="bounds">The rectangle within which the content is drawn or fitted.</param>
    /// <param name="fraction">The progress fraction to fill, clamped between zero and one.</param>
    /// <param name="color">The color used to draw the text or filled progress.</param>
    public static void Progress(GamePropertyBag bag, Rectangle bounds, float fraction, Color color)
    {
        bag.SpriteBatch.Draw(bag.Content.UiPixel, bounds, new Color(5, 15, 23));
        var width = (int)(bounds.Width * Math.Clamp(fraction, 0, 1));
        if (width > 0)
        {
            bag.SpriteBatch.Draw(bag.Content.UiPixel, new Rectangle(bounds.X, bounds.Y, width, bounds.Height), color);
        }
    }
}
