using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;
using Microsoft.Xna.Framework.Input.Touch;

namespace Lost.Shared.Screens;

public abstract class BaseScreen
{
    private bool _backWasDown;
    protected BaseScreen(GamePropertyBag propertyBag)
    {
        PropertyBag = propertyBag;
        //PropertyBag.SetResolutionIndependence();
        GameConstants = new GameConstants();
        _backWasDown = IsBackDown();
    }

    protected GamePropertyBag PropertyBag { get; private set; }
    public virtual Rectangle[] KeyboardTargets => System.Array.Empty<Rectangle>();

    /// <summary>
    /// Checks and handles Back navigation for the current screen.
    /// </summary>
    /// <param name="gameTime">Timing information for the current frame.</param>
    public virtual void Update(GameTime gameTime)
    {
        ShouldReturn();
    }

    /// <summary>
    /// Provides a drawing hook for screens, the base screen draws nothing.
    /// </summary>
    /// <param name="gameTime">Timing information for the current frame.</param>
    public virtual void Draw(GameTime gameTime)
    {
    }

    /// <summary>
    ///     Method checks if backbutton was pressed and takes proper action on it
    /// </summary>
    protected virtual bool ShouldReturn()
    {
        var shouldReturn = false;
        var backDown = IsBackDown();
        var backPressed = PropertyBag.BackRequested || (backDown && !_backWasDown);
        PropertyBag.BackRequested = false;
        _backWasDown = backDown;
        if (backPressed)
        {
            shouldReturn = true;
            ClearGestures();
            PropertyBag.GameSound.Stop();

            switch (PropertyBag.ScreenType)
            {
                case ScreenType.Main:
#if !IOS
                    PropertyBag.Game.Exit();
#endif
                    break;
                case ScreenType.Game:
                case ScreenType.Random:
                    PropertyBag.ScreenType = ScreenType.Main;
                    break;
                case ScreenType.Settings:
                case ScreenType.Upgrades:
                case ScreenType.Help:
                case ScreenType.Tutorial:
                case ScreenType.LevelSelection:
                case ScreenType.Endgame:
                    PropertyBag.ScreenType = ScreenType.Main;
                    break;
                case ScreenType.LevelCompleted:
                    PropertyBag.ScreenType = ScreenType.LevelSelection;
                    break;
            }
        }
        return shouldReturn;
    }

    private static bool IsBackDown()
    {
        return GamePad.GetState(PlayerIndex.One).Buttons.Back == ButtonState.Pressed ||
            Keyboard.GetState().IsKeyDown(Keys.Escape);
    }

    private void ClearGestures()
    {
        // Wait till gesture is cleared
        while (TouchPanel.IsGestureAvailable) { TouchPanel.ReadGesture(); }
        PropertyBag.Gesture = default(GestureSample);
    }

    protected virtual void ReturnToMain(bool shouldReturn)
    {
        // If back button is pressed, exit
        if (shouldReturn)
        {
            PropertyBag.GameSound.Stop();
            PropertyBag.ScreenType = ScreenType.Main;
        }
    }
    protected GameConstants GameConstants { get; private set; }

}
