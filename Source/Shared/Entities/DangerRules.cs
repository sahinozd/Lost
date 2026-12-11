using Microsoft.Xna.Framework;

namespace Lost.Shared.Entities;

public static class DangerRules
{
    public const int DiamondBonus = 10;
    public const float WarningRadius = 360f;

    /// <summary>
    /// Checks whether a creature is close enough to trigger a warning.
    /// </summary>
    /// <param name="ghost">The creature's position in world coordinates.</param>
    /// <param name="wizard">The wizard's position in world coordinates.</param>
    /// <returns>True if the creature is within the warning radius, otherwise false.</returns>
    public static bool IsNearby(Point ghost, Point wizard)
    {
        return Vector2.DistanceSquared(ghost.ToVector2(), wizard.ToVector2()) < WarningRadius * WarningRadius;
    }
}
