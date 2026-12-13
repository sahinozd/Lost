using Lost.Shared;
using Lost.Shared.Entities;
using Lost.Shared.Screens;
using Microsoft.Xna.Framework.Input;

namespace Lost.Tests;

public class KeyboardControlsTests
{
    [Fact]
    public void NativeBackRequestsCoalesceAndCannotCascadeToTheNextScreen()
    {
        var back = new BackNavigationRequest();
        Assert.False(back.Consume());
        Parallel.For(0, 100, _ => back.Request());
        Assert.True(back.Consume());
        Assert.False(back.Consume());
        back.Request();
        Assert.True(back.Consume());
        Assert.False(back.Consume());
    }

    [Fact]
    public void MovementUsesArrowsOrWasdAndStopsOnRelease()
    {
        Assert.Equal(Direction.Left, KeyboardControls.Movement(new KeyboardState(Keys.A)));
        Assert.Equal(Direction.Up, KeyboardControls.Movement(new KeyboardState(Keys.Up)));
        Assert.Equal(Direction.None, KeyboardControls.Movement(new KeyboardState()));
        Assert.Equal(Direction.None, KeyboardControls.Movement(new KeyboardState(Keys.Left, Keys.Right)));
    }

    [Fact]
    public void FireUsesSpaceOrControl()
    {
        Assert.True(KeyboardControls.Fire(new KeyboardState(Keys.Space)));
        Assert.True(KeyboardControls.Fire(new KeyboardState(Keys.RightControl)));
        Assert.False(KeyboardControls.Fire(new KeyboardState(Keys.F)));
    }

    [Fact]
    public void MenuSpaceCannotFireUntilReleasedInTheNewGameplayScreen()
    {
        var navigation = new MenuNavigation();
        Assert.True(navigation.Update(new KeyboardState(Keys.Space), 3, .016f));
        var fire = new KeyboardFireInput();
        Assert.False(fire.Update(new KeyboardState(Keys.Space)));
        Assert.False(fire.Update(new KeyboardState(Keys.Space)));
        Assert.False(fire.Update(new KeyboardState(Keys.Space, Keys.LeftControl)));
        Assert.False(fire.Update(new KeyboardState()));
        Assert.True(fire.Update(new KeyboardState(Keys.Space)));
        Assert.True(fire.Update(new KeyboardState(Keys.Space)));

        var retry = new KeyboardFireInput();
        Assert.False(retry.Update(new KeyboardState(Keys.Space)));
        Assert.False(retry.Update(new KeyboardState()));
        Assert.True(retry.Update(new KeyboardState(Keys.RightControl)));
    }

    [Fact]
    public void JumpUsesJWithoutTakingOverTheFireKeys()
    {
        Assert.True(KeyboardControls.Jump(new KeyboardState(Keys.J)));
        Assert.False(KeyboardControls.Fire(new KeyboardState(Keys.J)));
        Assert.False(KeyboardControls.Jump(new KeyboardState(Keys.Space)));
        Assert.False(KeyboardControls.Jump(new KeyboardState()));
    }

    [Fact]
    public void MenuSelectsButtonsWithUpAndDownAndWraps()
    {
        var navigation = new MenuNavigation();
        Assert.False(navigation.Update(new KeyboardState(Keys.Down), 3, 0.016f));
        Assert.Equal(1, navigation.SelectedIndex);
        navigation.Update(new KeyboardState(), 3, 0.016f);
        navigation.Update(new KeyboardState(Keys.Up), 3, 0.016f);
        Assert.Equal(0, navigation.SelectedIndex);
        navigation.Update(new KeyboardState(), 3, 0.016f);
        navigation.Update(new KeyboardState(Keys.Up), 3, 0.016f);
        Assert.Equal(2, navigation.SelectedIndex);
    }

    [Fact]
    public void HeldEnterDoesNotActivateAgainAfterChangingScreens()
    {
        var navigation = new MenuNavigation();
        Assert.True(navigation.Update(new KeyboardState(Keys.Enter), 4, .016f));
        navigation.ResetSelection();
        Assert.False(navigation.Update(new KeyboardState(Keys.Enter), 9, .016f));
        navigation.Update(new KeyboardState(), 9, .016f);
        Assert.True(navigation.Update(new KeyboardState(Keys.Enter), 9, .016f));
    }

    [Fact]
    public void HeldArrowHasAnInitialDelayThenRepeatsAndClampsAfterButtonRemoval()
    {
        var navigation = new MenuNavigation();
        navigation.Update(new KeyboardState(Keys.Down), 4, .016f);
        navigation.Update(new KeyboardState(Keys.Down), 4, .2f);
        Assert.Equal(1, navigation.SelectedIndex);
        navigation.Update(new KeyboardState(Keys.Down), 4, .21f);
        Assert.Equal(2, navigation.SelectedIndex);
        navigation.Update(new KeyboardState(Keys.Down), 4, .13f);
        Assert.Equal(3, navigation.SelectedIndex);
        Assert.False(navigation.Update(new KeyboardState(), 1, .016f));
        Assert.Equal(0, navigation.SelectedIndex);
        Assert.False(navigation.Update(new KeyboardState(Keys.Enter), 0, .016f));
    }
}
