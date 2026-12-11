using Microsoft.Xna.Framework;

namespace Lost.Shared.Storage;

public static class MagicInventory
{
    /// <summary>
    /// Adds one stored fireball when an uncollected pickup touches the wizard, returning whether it was
    /// collected.
    /// </summary>
    /// <param name="userData">The player's ammunition state, incremented if collection succeeds.</param>
    /// <param name="pickup">The pickup rectangle used to build the contact area.</param>
    /// <param name="wizard">The wizard's rectangle used to check pickup contact.</param>
    /// <param name="alreadyCollected">Whether this pickup has already been collected.</param>
    /// <returns>
    /// True if one fireball was added, false if the pickup was already collected or did not touch the wizard.
    /// </returns>
    public static bool TryCollectFireball(UserData userData, Rectangle pickup, Rectangle wizard, bool alreadyCollected)
    {
        if (alreadyCollected)
        {
            return false;
        }

        var hitbox = new Rectangle(pickup.X + pickup.Width / 4, pickup.Y + pickup.Height / 4,
            pickup.Width / 2, pickup.Height / 2);
        if (!hitbox.Intersects(wizard))
        {
            return false;
        }

        userData.OwnedFlames = checked(userData.OwnedFlames + 1);
        return true;
    }
}
