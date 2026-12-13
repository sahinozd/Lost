using System.Collections.Generic;
using Lost.Shared.Helper;
using Lost.Shared.UpgradeHelper;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input.Touch;

//using Microsoft.Xna.Framework.GamerServices;

namespace Lost.Shared.Screens;

public class UpgradesScreen : BaseScreen, IScreen
{
    private Texture2D _background;
    private Rectangle _backgroundRectangle;

    // controls
    private Texture2D _controlView;
    private Rectangle _controlViewRectangle;
    private Texture2D _controlTrace;
    private Rectangle _controlTraceRectangle;
    private Texture2D _controlSpeed;
    private Rectangle _controlSpeedRectangle;
    private Texture2D _controlAmbient;
    private Rectangle _controlAmbientRectangle;

    // labels
    private Texture2D _labelView;
    private Rectangle _labelViewRectangle;
    private Texture2D _labelTrace;
    private Rectangle _labelTraceRectangle;
    private Texture2D _labelSpeed;
    private Rectangle _labelSpeedRectangle;
    private Texture2D _labelAmbient;
    private Rectangle _labelAmbientRectangle;

    private Texture2D _buttonBuyView;
    private Rectangle _buttonBuyViewRectangle;
    private Texture2D _buttonBuyTrace;
    private Rectangle _buttonBuyTraceRectangle;
    private Texture2D _buttonBuySpeed;
    private Rectangle _buttonBuySpeedRectangle;
    private Texture2D _buttonBuyAmbient;
    private Rectangle _buttonBuyAmbientRectangle;

    private Texture2D _buttonReset;
    private Rectangle _buttonResetRectangle;

    // font for coin text
    private SpriteFont _fontCoin;
    private Vector2 _fontCoinVector2;

    private Texture2D _backButton;
    private Rectangle _backButtonRectangle;
    public override Rectangle[] KeyboardTargets
    {
        get
        {
            var targets = new List<Rectangle>();
            if (!PropertyBag.UserData.HasTrace)
            {
                targets.Add(_buttonBuyTraceRectangle);
            }

            if (PropertyBag.UserData.VisibilityRadius < GameConstants.MaxGameVisibilityRadius)
            {
                targets.Add(_buttonBuyViewRectangle);
            }

            if (PropertyBag.UserData.Speed < GameConstants.MaxGameSpeed)
            {
                targets.Add(_buttonBuySpeedRectangle);
            }

            if (PropertyBag.UserData.Ambient < GameConstants.MaxGameAmbient)
            {
                targets.Add(_buttonBuyAmbientRectangle);
            }

            targets.Add(_buttonResetRectangle);
            targets.Add(_backButtonRectangle);
            return targets.ToArray();
        }
    }

    /// <summary>
    /// Creates the upgrade screen and prepares its controls.
    /// </summary>
    /// <param name="propertyBag">The shared game state, assets and services.</param>
    public UpgradesScreen(GamePropertyBag propertyBag) :
        base(propertyBag)
    {
        Initialize();
    }

    /// <summary>
    /// Handles upgrade purchases and navigation back to the menu.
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
    /// Draws upgrade levels, prices, purchase buttons and the player's coin balance.
    /// </summary>
    /// <param name="gameTime">Timing information for the current frame.</param>
    public override void Draw(GameTime gameTime)
    {
        PropertyBag.SpriteBatch.Begin(SpriteSortMode.Deferred, BlendState.AlphaBlend, SamplerState.LinearClamp, DepthStencilState.None, RasterizerState.CullNone, null, PropertyBag.Camera2D.GetViewTransformationMatrix());
        // Bg
        PropertyBag.SpriteBatch.Draw(_background, _backgroundRectangle, Color.White);
        // Labels
        PropertyBag.SpriteBatch.Draw(_labelTrace, _labelTraceRectangle, Color.White);
        PropertyBag.SpriteBatch.Draw(_labelView, _labelViewRectangle, Color.White);
        PropertyBag.SpriteBatch.Draw(_labelSpeed, _labelSpeedRectangle, Color.White);
        PropertyBag.SpriteBatch.Draw(_labelAmbient, _labelAmbientRectangle, Color.White);

        // Controls
        PropertyBag.SpriteBatch.Draw(_controlTrace, _controlTraceRectangle, Color.White);
        PropertyBag.SpriteBatch.Draw(_controlView, _controlViewRectangle, Color.White);
        PropertyBag.SpriteBatch.Draw(_controlSpeed, _controlSpeedRectangle, Color.White);
        PropertyBag.SpriteBatch.Draw(_controlAmbient, _controlAmbientRectangle, Color.White);

        // Coins
        UiText.Draw(PropertyBag.SpriteBatch, _fontCoin, $"Coins: {PropertyBag.UserData.Coins}",
            new Rectangle((int)_fontCoinVector2.X, (int)_fontCoinVector2.Y, 265, 50),
            Color.White, centered: false);

        // Buttons
        if (!PropertyBag.UserData.HasTrace)
        {
            DrawPrice(_buttonBuyTrace, _buttonBuyTraceRectangle, new TraceUpgradeHelper(PropertyBag).GetPrice(0));
        }

        if (PropertyBag.UserData.VisibilityRadius < GameConstants.MaxGameVisibilityRadius)
        {
            DrawPrice(_buttonBuyView, _buttonBuyViewRectangle, new ViewUpgradeHelper(PropertyBag).GetPrice(PropertyBag.UserData.VisibilityRadius));
        }

        if (PropertyBag.UserData.Speed < GameConstants.MaxGameSpeed)
        {
            DrawPrice(_buttonBuySpeed, _buttonBuySpeedRectangle, new SpeedUpgradeHelper(PropertyBag).GetPrice(PropertyBag.UserData.Speed));
        }

        if (PropertyBag.UserData.Ambient < GameConstants.MaxGameAmbient)
        {
            DrawPrice(_buttonBuyAmbient, _buttonBuyAmbientRectangle, new AmbientUpgradeHelper(PropertyBag).GetPrice(PropertyBag.UserData.Ambient));
        }

        PropertyBag.SpriteBatch.Draw(_buttonReset, _buttonResetRectangle, Color.White);
        PropertyBag.SpriteBatch.Draw(_backButton, _backButtonRectangle, Color.White);

        PropertyBag.SpriteBatch.End();

        base.Draw(gameTime);
    }

    private void DrawPrice(Texture2D texture, Rectangle rectangle, int price)
    {
        var color = PropertyBag.UserData.Coins >= price ? Color.White : Color.White * 0.4f;
        PropertyBag.SpriteBatch.Draw(texture, rectangle, color);
    }

    /// <summary>
    /// Prepares the upgrade screen controls.
    /// </summary>
    public void Initialize()
    {
        PrepareObjects();
    }

    private void PrepareObjects()
    {
        // BG
        _background = PropertyBag.Content.UpgradesScreen;
        _backgroundRectangle = new Rectangle(0, 0, GameConstants.DefaultWidth, GameConstants.DefaultHeight);
        //276
        const int offset = 80;
        const int offsetXControls = 276;
        const int offsetXButtons = 548; //18
        const int startX = 300;
        const int startY = 267;

        // Labels
        _labelTrace = PropertyBag.Content.LabelTrace;
        _labelTraceRectangle = new Rectangle(startX, startY + (0 * offset), 210, 60);

        _labelView = PropertyBag.Content.LabelView;
        _labelViewRectangle = new Rectangle(startX, startY + (1 * offset), 190, 60);

        _labelSpeed = PropertyBag.Content.LabelSpeed;
        _labelSpeedRectangle = new Rectangle(startX, startY + (2 * offset), 210, 60);

        _labelAmbient = PropertyBag.Content.LabelAmbient;
        _labelAmbientRectangle = new Rectangle(startX, startY + (3 * offset), 265, 60);

        // Coins
        _fontCoin = PropertyBag.Content.Font;
        _fontCoinVector2 = new Vector2(startX, startY + (4 * offset) + 20);

        // Controls
        var x = PropertyBag.UserData;

        _controlTrace = new TraceUpgradeHelper(PropertyBag).GetControlTexture(0);
        _controlTraceRectangle = new Rectangle(startX + offsetXControls, startY + (0 * offset), 130, 50);

        _controlView = new ViewUpgradeHelper(PropertyBag).GetControlTexture(x.VisibilityRadius);
        _controlViewRectangle = new Rectangle(startX + offsetXControls, startY + (1 * offset), 270, 50);

        _controlSpeed = new SpeedUpgradeHelper(PropertyBag).GetControlTexture(x.Speed);
        _controlSpeedRectangle = new Rectangle(startX + offsetXControls, startY + (2 * offset), 270, 50);

        _controlAmbient = new AmbientUpgradeHelper(PropertyBag).GetControlTexture(x.Ambient);
        _controlAmbientRectangle = new Rectangle(startX + offsetXControls, startY + (3 * offset), 210, 50);

        var width = 160;
        var height = 65;

        _buttonReset = PropertyBag.Content.ResetButton;
        _buttonResetRectangle = new Rectangle(startX + offsetXControls, startY + (4 * offset), width, height);
        //Buttons

        _buttonBuyTrace = new TraceUpgradeHelper(PropertyBag).GetButtonTexture(0);
        _buttonBuyTraceRectangle = new Rectangle(startX + offsetXButtons, startY + (0 * offset), width, height);

        _buttonBuyView = new ViewUpgradeHelper(PropertyBag).GetButtonTexture(x.VisibilityRadius);
        _buttonBuyViewRectangle = new Rectangle(startX + offsetXButtons, startY + (1 * offset), width, height);

        _buttonBuySpeed = new SpeedUpgradeHelper(PropertyBag).GetButtonTexture(x.Speed);
        _buttonBuySpeedRectangle = new Rectangle(startX + offsetXButtons, startY + (2 * offset), width, height);

        _buttonBuyAmbient = new AmbientUpgradeHelper(PropertyBag).GetButtonTexture(x.Ambient);
        _buttonBuyAmbientRectangle = new Rectangle(startX + offsetXButtons, startY + (3 * offset), width, height);

        width = 160;
        height = 65;

        _backButton = PropertyBag.Content.BackButton;
        _backButtonRectangle = new Rectangle(20, GameConstants.DefaultHeight - height, width, height);

    }

    private void HandleBuyTrace()
    {
        var x = PropertyBag.UserData;
        var helper = new TraceUpgradeHelper(PropertyBag);
        x.HasTrace = true;
        x.Coins -= helper.GetPrice(0);

        PropertyBag.UserData = x;
        _controlTrace = helper.GetControlTexture(0);
        PropertyBag.GameSound.PlayCoin();
    }

    private void HandleBuyView()
    {
        var constants = new GameConstants();

        var x = PropertyBag.UserData;
        var helper = new ViewUpgradeHelper(PropertyBag);
        x.Coins -= helper.GetPrice(x.VisibilityRadius);
        x.VisibilityRadius += constants.MaxGameVisibilityRadiusStep;

        if (x.VisibilityRadius >= constants.MaxGameVisibilityRadius)
        {
            x.VisibilityRadius = constants.MaxGameVisibilityRadius;
        }

        PropertyBag.UserData = x;
        _controlView = helper.GetControlTexture(x.VisibilityRadius);
        _buttonBuyView = helper.GetButtonTexture(x.VisibilityRadius);
        PropertyBag.GameSound.PlayCoin();
    }

    private void HandleBuySpeed()
    {
        var constants = new GameConstants();

        var x = PropertyBag.UserData;
        var helper = new SpeedUpgradeHelper(PropertyBag);
        x.Coins -= helper.GetPrice(x.Speed);
        x.Speed += constants.MaxGameSpeedStep;

        if (x.Speed >= constants.MaxGameSpeed)
        {
            x.Speed = constants.MaxGameSpeed;
        }

        PropertyBag.UserData = x;
        _controlSpeed = helper.GetControlTexture(x.Speed);
        _buttonBuySpeed = helper.GetButtonTexture(x.Speed);
        PropertyBag.GameSound.PlayCoin();
    }

    private void HandleBuyAmbient()
    {
        var constants = new GameConstants();

        var x = PropertyBag.UserData;
        var helper = new AmbientUpgradeHelper(PropertyBag);
        x.Coins -= helper.GetPrice(x.Ambient);
        x.Ambient += constants.MaxGameAmbientStep;

        if (x.Ambient >= constants.MaxGameAmbient)
        {
            x.Ambient = constants.MaxGameAmbient;
        }

        PropertyBag.UserData = x;
        _controlAmbient = helper.GetControlTexture(x.Ambient);
        _buttonBuyAmbient = helper.GetButtonTexture(x.Ambient);
        PropertyBag.GameSound.PlayCoin();
    }

    private void HandleReset()
    {
        var x = new Specific.Storage().LoadDefaultUserData();
        PropertyBag.UserData = x;
        Initialize();
        PropertyBag.GameSound.PlayTestSound();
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
            if (touch.Intersects(_backButtonRectangle))
            {
                ReturnToMain(true);
            }
            else if (PropertyBag.UserData.Coins >= new TraceUpgradeHelper(PropertyBag).GetPrice(0) && !PropertyBag.UserData.HasTrace && touch.Intersects(_buttonBuyTraceRectangle))
            {
                HandleBuyTrace();
            }
            else if (PropertyBag.UserData.Coins >= new ViewUpgradeHelper(PropertyBag).GetPrice(PropertyBag.UserData.VisibilityRadius) && PropertyBag.UserData.VisibilityRadius < GameConstants.MaxGameVisibilityRadius && touch.Intersects(_buttonBuyViewRectangle))
            {
                HandleBuyView();
            }
            else if (PropertyBag.UserData.Coins >= new SpeedUpgradeHelper(PropertyBag).GetPrice(PropertyBag.UserData.Speed) && PropertyBag.UserData.Speed < GameConstants.MaxGameSpeed && touch.Intersects(_buttonBuySpeedRectangle))
            {
                HandleBuySpeed();
            }
            else if (PropertyBag.UserData.Coins >= new AmbientUpgradeHelper(PropertyBag).GetPrice(PropertyBag.UserData.Ambient) && PropertyBag.UserData.Ambient < GameConstants.MaxGameAmbient && touch.Intersects(_buttonBuyAmbientRectangle))
            {
                HandleBuyAmbient();
            }
            else if (touch.Intersects(_buttonResetRectangle))
            {
                HandleReset();
            }
        }
    }
}
