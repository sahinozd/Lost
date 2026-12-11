namespace Lost.Shared.Storage;

public static class TutorialRewards
{
    /// <summary>
    /// Claims the tutorial reward once, ensuring at least one stored fireball without removing any existing
    /// shots.
    /// </summary>
    /// <param name="userData">The player's ammunition and saved tutorial reward flag to update.</param>
    /// <returns>True if this call claimed the starter reward, false if it was already claimed.</returns>
    public static bool ClaimStarterMagic(UserData userData)
    {
        if (userData.StarterMagicClaimed)
        {
            return false;
        }

        if (userData.OwnedFlames < 1)
        {
            userData.OwnedFlames = 1;
        }

        userData.StarterMagicClaimed = true;
        return true;
    }
}
