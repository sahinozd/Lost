using Lost.Shared.Entities.Characters;
using Microsoft.Xna.Framework;

namespace Lost.Tests;

public class WizardHitReactionTests
{
    [Fact]
    public void HitFlashesAndReelsWithoutPersisting()
    {
        var reaction = new WizardHitReaction();
        reaction.Trigger(new Vector2(-1, 0));

        Assert.True(reaction.IsActive);
        Assert.True(reaction.Offset.X < 0);
        Assert.NotEqual(Color.White, reaction.Tint(Color.White));
        var initialOffset = reaction.Offset.X;
        reaction.Update(.3f);
        Assert.InRange(reaction.Offset.X, initialOffset, 0);
        reaction.Update(1f);
        Assert.False(reaction.IsActive);
        Assert.Equal(Vector2.Zero, reaction.Offset);
        Assert.Equal(Color.LightCyan, reaction.Tint(Color.LightCyan));
    }

    [Fact]
    public void AnotherHitRestartsFeedbackAndResetClearsIt()
    {
        var reaction = new WizardHitReaction();
        reaction.Trigger(-Vector2.UnitX);
        reaction.Update(.5f);
        reaction.Trigger(Vector2.UnitX);

        Assert.True(reaction.Offset.X > 8f);
        reaction.Update(.1f);
        Assert.True(reaction.IsActive);
        reaction.Reset();
        Assert.False(reaction.IsActive);
        Assert.Equal(0f, reaction.Angle);
    }

    [Fact]
    public void RecoilFollowsTheIncomingDirectionIncludingVerticalHits()
    {
        var reaction = new WizardHitReaction();
        reaction.Trigger(new Vector2(0, -20));
        Assert.Equal(0f, reaction.Offset.X);
        Assert.True(reaction.Offset.Y < 0);

        reaction.Trigger(Vector2.Zero);
        Assert.True(reaction.Offset.X > 0);
    }
}
