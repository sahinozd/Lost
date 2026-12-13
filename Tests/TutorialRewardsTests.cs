using System.Xml.Serialization;
using Lost.Shared.Storage;

namespace Lost.Tests;

public class TutorialRewardsTests
{
    [Fact]
    public void OlderSaveReceivesStarterMagicWithoutLosingProgress()
    {
        var serializer = new XmlSerializer(typeof(UserData));
        using var reader = new StringReader("<UserData Coins=\"42\" MaxFlames=\"0\" OwnedFlames=\"0\" />");
        var userData = Assert.IsType<UserData>(serializer.Deserialize(reader));

        Assert.True(TutorialRewards.ClaimStarterMagic(userData));
        Assert.Equal(42, userData.Coins);
        Assert.Equal(0, userData.MaxFlames);
        Assert.Equal(1, userData.OwnedFlames);
        Assert.True(userData.StarterMagicClaimed);

        using var writer = new StringWriter();
        serializer.Serialize(writer, userData);
        using var reloaded = new StringReader(writer.ToString());
        var saved = Assert.IsType<UserData>(serializer.Deserialize(reloaded));
        saved.OwnedFlames = 0;
        Assert.False(TutorialRewards.ClaimStarterMagic(saved));
        Assert.Equal(0, saved.OwnedFlames);
    }

    [Fact]
    public void StarterRewardDoesNotReduceExistingMagic()
    {
        var userData = new UserData { MaxFlames = 2, OwnedFlames = 2 };

        Assert.True(TutorialRewards.ClaimStarterMagic(userData));
        Assert.Equal(2, userData.MaxFlames);
        Assert.Equal(2, userData.OwnedFlames);
    }
}
