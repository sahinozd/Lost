using Lost.Shared.Helper;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input.Touch;
//using Microsoft.Xna.Framework.GamerServices;

namespace Lost.Shared.Screens;

public class MainScreen : BaseScreen, IScreen
{
    private Texture2D _background;
    private Rectangle _backgroundRectangle;
    private Texture2D _helpButton;
    private Rectangle _helpButtonRectangle;
    private Texture2D _playButton;
    private Rectangle _playButtonRectangle;
    private Texture2D _randomButton;
    private Rectangle _randomButtonRectangle;
    private Texture2D _settingsButton;
    private Rectangle _settingsButtonRectangle;
    private Texture2D _upgradesButton;
    private Rectangle _upgradesButtonRectangle;
    private readonly Rectangle _tutorialButtonRectangle = new Rectangle(25, 690, 250, 65);
    public override Rectangle[] KeyboardTargets => new[] { _playButtonRectangle, _randomButtonRectangle,
        _upgradesButtonRectangle, _settingsButtonRectangle, _helpButtonRectangle, _tutorialButtonRectangle };
    //private readonly GenericHelper _helper;
    /// <summary>
    /// Creates the main menu and prepares its controls and soundtrack.
    /// </summary>
    /// <param name="propertyBag">The shared game state, assets and services.</param>
    public MainScreen(GamePropertyBag propertyBag) :
        base(propertyBag)
    {
        TouchPanel.EnabledGestures = GestureType.Tap;
        Initialize();
    }

    /// <summary>
    /// Handles main menu navigation and button input.
    /// </summary>
    /// <param name="gameTime">Timing information for the current frame.</param>
    public override void Update(GameTime gameTime)
    {
        base.Update(gameTime);

        CatchGesture();
        HandleTap();

        PropertyBag.Gesture = default(GestureSample);
    }

    /// <summary>
    /// Draws the main menu background, buttons and introductory text.
    /// </summary>
    /// <param name="gameTime">Timing information for the current frame.</param>
    public override void Draw(GameTime gameTime)
    {
        PropertyBag.SpriteBatch.Begin(SpriteSortMode.Deferred, BlendState.AlphaBlend, SamplerState.LinearClamp, DepthStencilState.None, RasterizerState.CullNone, null, PropertyBag.Camera2D.GetViewTransformationMatrix());

        PropertyBag.SpriteBatch.Draw(_background, _backgroundRectangle, Color.White);

        PropertyBag.SpriteBatch.Draw(_playButton, _playButtonRectangle, Color.White);
        PropertyBag.SpriteBatch.Draw(_randomButton, _randomButtonRectangle, Color.White);
        PropertyBag.SpriteBatch.Draw(_upgradesButton, _upgradesButtonRectangle, Color.White);
        PropertyBag.SpriteBatch.Draw(_settingsButton, _settingsButtonRectangle, Color.White);
        PropertyBag.SpriteBatch.Draw(_helpButton, _helpButtonRectangle, Color.White);
        PropertyBag.SpriteBatch.Draw(PropertyBag.Content.TutorialButton, _tutorialButtonRectangle, Color.White);
#if !ANDROID && !IOS
        UiText.Draw(PropertyBag.SpriteBatch, PropertyBag.Content.Font,
            "Up / Down: select    Enter: confirm    Esc: back", new Rectangle(350, 710, 650, 50),
            Color.White, 0.7f);
#endif
        UiText.Draw(PropertyBag.SpriteBatch, PropertyBag.Content.Font,
            "Rescue the spirits. Dodge the wraiths. Find your way home.",
            new Rectangle(280, 190, 720, 48), Color.LightCyan, 0.8f);

        PropertyBag.SpriteBatch.End();

        base.Draw(gameTime);
    }

    /// <summary>
    /// Prepares the main menu controls and applies the saved music volume.
    /// </summary>
    public void Initialize()
    {
        PrepareObjects();
        PropertyBag.GameSound.PlayMainScreen();
        PropertyBag.GameSound.UpdateSoundVolume(PropertyBag.UserData);

    }

    private void PrepareObjects()
    {

        _background = PropertyBag.Content.MainScreen;
        _backgroundRectangle = new Rectangle(0, 0, GameConstants.DefaultWidth, GameConstants.DefaultHeight);

        // Buttons
        const int width = 300;
        const int height = 75;
        const int offset = 10;
        var startX = GameConstants.DefaultWidth / 2 - width / 2;
        var startY = GameConstants.DefaultHeight / 3;

        _playButton = PropertyBag.Content.PlayButton;
        _playButtonRectangle = new Rectangle(startX, startY, width, height);

        _randomButton = PropertyBag.Content.RandomButton;
        _randomButtonRectangle = new Rectangle(startX, startY + height + offset, width, height);

        _upgradesButton = PropertyBag.Content.UpgradesButton;
        _upgradesButtonRectangle = new Rectangle(startX, startY + (2 * height) + (2 * offset), width, height);

        _settingsButton = PropertyBag.Content.SettingsButton;
        _settingsButtonRectangle = new Rectangle(startX, startY + (3 * height) + (3 * offset), width, height);

        _helpButton = PropertyBag.Content.HelpButton;
        _helpButtonRectangle = new Rectangle(startX, startY + (4 * height) + (4 * offset), width, height);

    }

    /// <summary>
    ///     Method checks if there is a gesture available. If so, catch the type of gesture
    /// </summary>
    private void CatchGesture()
    {
        // When gesture is available (touchscreen action), get the sample. If tap, set the gesture
        while (TouchPanel.IsGestureAvailable)
        {
            var tmpGesture = TouchPanel.ReadGesture();
            if (tmpGesture.GestureType == GestureType.Tap)
            {
                PropertyBag.Gesture = tmpGesture;
            }
        }
    }

    /// <summary>
    ///     Method determines whether tap is pressed. If so, go to game screen, otherwise, stay in screen.
    /// </summary>
    private void HandleTap()
    {
        // When tap is pressed, Move the monkey to the start position and go to the game screen
        if (PropertyBag.Gesture.GestureType == GestureType.Tap)
        {
            var pos = PropertyBag.ResolutionIndependentRenderer.ScaleMouseToScreenCoordinates(new Vector2(PropertyBag.Gesture.Position.X, PropertyBag.Gesture.Position.Y));
            var touch = new Rectangle((int)pos.X, (int)pos.Y, 20, 20);
            if (touch.Intersects(_playButtonRectangle))
            {
                PropertyBag.ScreenType = ScreenType.LevelSelection;
            }
            else if (touch.Intersects(_randomButtonRectangle))
            {
                PropertyBag.ScreenType = ScreenType.Random;
            }
            else if (touch.Intersects(_upgradesButtonRectangle))
            {
                PropertyBag.ScreenType = ScreenType.Upgrades;
            }
            else if (touch.Intersects(_settingsButtonRectangle))
            {
                PropertyBag.ScreenType = ScreenType.Settings;
            }
            else if (touch.Intersects(_helpButtonRectangle))
            {
                PropertyBag.ScreenType = ScreenType.Help;
            }
            else if (touch.Intersects(_tutorialButtonRectangle))
            {
                PropertyBag.ScreenType = ScreenType.Tutorial;
            }
        }
    }
}
