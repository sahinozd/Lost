using Microsoft.Xna.Framework;

namespace Lost.Shared.Entities.Characters;

public static class CharacterVisuals
{
    /// <summary>
    /// Enlarges a character's artwork while keeping its ground contact point fixed.
    /// </summary>
    public static Rectangle Bounds(Rectangle ground)
    {
        var width = ground.Width * 5 / 4;
        var height = ground.Height * 5 / 4;
        return new Rectangle(ground.Center.X - width / 2, ground.Bottom - height, width, height);
    }
}
