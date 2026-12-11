using Lost.Shared.Storage;
using Microsoft.Xna.Framework;

namespace Lost.Tests;

public class MagicInventoryTests
{
    [Theory]
    [InlineData(0, 0, 1)]
    [InlineData(1, 1, 2)]
    [InlineData(5, 1, 6)]
    public void CollectingFireballsIgnoresLegacyCapacity(int owned, int legacyCapacity, int expected)
    {
        var userData = new UserData { OwnedFlames = owned, MaxFlames = legacyCapacity, Coins = 42 };

        Assert.True(MagicInventory.TryCollectFireball(userData, new Rectangle(0, 0, 120, 120),
            new Rectangle(60, 60, 120, 120), false));

        Assert.Equal(expected, userData.OwnedFlames);
        Assert.Equal(legacyCapacity, userData.MaxFlames);
        Assert.Equal(42, userData.Coins);
    }

    [Fact]
    public void FireballIsCollectedOnlyOnceAndOnlyWhenTouched()
    {
        var userData = new UserData();
        var pickup = new Rectangle(0, 0, 120, 120);
        Assert.False(MagicInventory.TryCollectFireball(userData, pickup, new Rectangle(200, 200, 120, 120), false));
        Assert.True(MagicInventory.TryCollectFireball(userData, pickup, pickup, false));
        Assert.False(MagicInventory.TryCollectFireball(userData, pickup, pickup, true));
        Assert.Equal(1, userData.OwnedFlames);
    }
}
