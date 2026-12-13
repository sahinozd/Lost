using Lost.Shared.Helper;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input.Touch;

namespace Lost.Shared.Screens;

public class SettingsScreen : BaseScreen, IScreen
{
    private Texture2D _backButton;
    private Rectangle _backButtonRectangle;
    private Texture2D _background;
    private Rectangle _backgroundRectangle;
    private Texture2D _controlOnOff;
    private Rectangle _controlOnOffRectangle;
    private Rectangle _hapticsRectangle;
    private Texture2D _labelMusic;
    private Rectangle _labelMusicRectangle;
    private Texture2D _labelSfx;
    private Rectangle _labelSfxRectangle;
    private Texture2D _labelSound;
    private Rectangle _labelSoundRectangle;
    private Texture2D _sfxVolume;
    private Rectangle _sfxVolumeRectangle;
    private Texture2D _soundVolume;
    private Rectangle _soundVolumeRectangle;
    public override Rectangle[] KeyboardTargets => new[] {
        _controlOnOffRectangle,
        new Rectangle(_sfxVolumeRectangle.X, _sfxVolumeRectangle.Y, _sfxVolumeRectangle.Width / 2, _sfxVolumeRectangle.Height),
        new Rectangle(_sfxVolumeRectangle.Center.X, _sfxVolumeRectangle.Y, _sfxVolumeRectangle.Width / 2, _sfxVolumeRectangle.Height),
        new Rectangle(_soundVolumeRectangle.X, _soundVolumeRectangle.Y, _soundVolumeRectangle.Width / 2, _soundVolumeRectangle.Height),
        new Rectangle(_soundVolumeRectangle.Center.X, _soundVolumeRectangle.Y, _soundVolumeRectangle.Width / 2, _soundVolumeRectangle.Height),
        _hapticsRectangle, _backButtonRectangle };
    //private readonly GenericHelper _helper;
    /// <summary>
    /// Creates the settings screen and prepares its controls.
    /// </summary>
    /// <param name="propertyBag">The shared game state, assets and services.</param>
    public SettingsScreen(GamePropertyBag propertyBag) :
        base(propertyBag)
    {
        Initialize();
    }

    /// <summary>
    /// Handles changes to audio and haptic settings and navigation back to the menu.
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
    /// Draws the settings controls and their current values.
    /// </summary>
    /// <param name="gameTime">Timing information for the current frame.</param>
    public override void Draw(GameTime gameTime)
    {
        PropertyBag.SpriteBatch.Begin(SpriteSortMode.Deferred, BlendState.AlphaBlend, SamplerState.LinearClamp, DepthStencilState.None, RasterizerState.CullNone, null, PropertyBag.Camera2D.GetViewTransformationMatrix());
        // Bg
        PropertyBag.SpriteBatch.Draw(_background, _backgroundRectangle, Color.White);
        // Labels
        PropertyBag.SpriteBatch.Draw(_labelSound, _labelSoundRectangle, Color.White);
        PropertyBag.SpriteBatch.Draw(_labelSfx, _labelSfxRectangle, Color.White);
        PropertyBag.SpriteBatch.Draw(_labelMusic, _labelMusicRectangle, Color.White);
        UiText.Draw(PropertyBag.SpriteBatch, PropertyBag.Content.Font, "Haptics:",
            new Rectangle(390, _hapticsRectangle.Y, 200, 50), Color.Wheat, centered: false);
        // Control
        PropertyBag.SpriteBatch.Draw(_controlOnOff, _controlOnOffRectangle, Color.White);
        PropertyBag.SpriteBatch.Draw(_sfxVolume, _sfxVolumeRectangle, Color.White);
        PropertyBag.SpriteBatch.Draw(_soundVolume, _soundVolumeRectangle, Color.White);
        PropertyBag.SpriteBatch.Draw(PropertyBag.UserData.HapticsEnabled
            ? PropertyBag.Content.ControlsOnOffOn : PropertyBag.Content.ControlsOnOffOff, _hapticsRectangle, Color.White);

        PropertyBag.SpriteBatch.Draw(_backButton, _backButtonRectangle, Color.White);

        PropertyBag.SpriteBatch.End();

        base.Draw(gameTime);
    }

    /// <summary>
    /// Prepares the settings screen controls.
    /// </summary>
    public void Initialize()
    {
        PrepareObjects();
        //PropertyBag.GameSound.PlayMainScreen();
    }

    private void PrepareObjects()
    {
        // BG
        _background = PropertyBag.Content.SettingsScreen;
        _backgroundRectangle = new Rectangle(0, 0, GameConstants.DefaultWidth, GameConstants.DefaultHeight);

        const int offset = 90;
        var startX = 390;
        const int startY = 310;

        // Labels
        var width = 200;
        var height = 50;

        _labelSound = PropertyBag.Content.LabelSound;
        _labelSoundRectangle = new Rectangle(startX, startY + (0 * offset), width, height);

        _labelSfx = PropertyBag.Content.LabelSfx;
        _labelSfxRectangle = new Rectangle(startX, startY + (1 * offset), width, height);

        _labelMusic = PropertyBag.Content.LabelMusic;
        _labelMusicRectangle = new Rectangle(startX, startY + (2 * offset), width, height);


        // Controls
        width = 350;
        startX = 600;

        var x = PropertyBag.UserData;

        _controlOnOff = x.SoundOn ? PropertyBag.Content.ControlsOnOffOn : PropertyBag.Content.ControlsOnOffOff;
        _controlOnOffRectangle = new Rectangle(startX, startY + (0 * offset), width, height);

        _sfxVolume = GetTexture(x.SoundEffectsVolume);
        _sfxVolumeRectangle = new Rectangle(startX, startY + (1 * offset), width, height);


        _soundVolume = GetTexture(x.SoundVolume);
        _soundVolumeRectangle = new Rectangle(startX, startY + (2 * offset), width, height);
        _hapticsRectangle = new Rectangle(startX, startY + (3 * offset), width, height);

        // Buttons
        width = 160;
        height = 65;

        _backButton = PropertyBag.Content.BackButton;
        _backButtonRectangle = new Rectangle(20, GameConstants.DefaultHeight - height, width, height);
    }

    private Texture2D GetTexture(int vol)
    {
        Texture2D returnTexture = null;
        switch (vol)
        {
            case 0:
                returnTexture = PropertyBag.Content.ControlsVolume0;
                break;
            case 1:
                returnTexture = PropertyBag.Content.ControlsVolume1;
                break;
            case 2:
                returnTexture = PropertyBag.Content.ControlsVolume2;
                break;
            case 3:
                returnTexture = PropertyBag.Content.ControlsVolume3;
                break;
            case 4:
                returnTexture = PropertyBag.Content.ControlsVolume4;
                break;
        }

        return returnTexture;
    }

    private void HandleOnOff()
    {
        var x = PropertyBag.UserData;

        if (x.SoundOn)
        {
            _controlOnOff = PropertyBag.Content.ControlsOnOffOff;
            x.SoundOn = false;
            PropertyBag.UserData = x;
        }
        else
        {
            _controlOnOff = PropertyBag.Content.ControlsOnOffOn;
            x.SoundOn = true;
            PropertyBag.UserData = x;
        }


        PropertyBag.GameSound.ResetSoundOnOff(PropertyBag.UserData);
    }

    private void HandleSfxVolume(int amount)
    {
        var x = PropertyBag.UserData;
        x.SoundEffectsVolume += amount;

        if (x.SoundEffectsVolume <= 0)
        {
            x.SoundEffectsVolume = 0;
        }
        else if (x.SoundEffectsVolume >= 4)
        {
            x.SoundEffectsVolume = 4;
        }

        PropertyBag.UserData = x;
        _sfxVolume = GetTexture(x.SoundEffectsVolume);

        PropertyBag.GameSound.UpdateSoundEffectsVolume(x);
        PropertyBag.GameSound.PlayTestSound();
    }

    private void HandleSoundVolume(int amount)
    {
        var x = PropertyBag.UserData;
        x.SoundVolume += amount;

        if (x.SoundVolume <= 0)
        {
            x.SoundVolume = 0;
        }
        else if (x.SoundVolume >= 4)
        {
            x.SoundVolume = 4;
        }

        PropertyBag.UserData = x;
        PropertyBag.GameSound.UpdateSoundVolume(PropertyBag.UserData);

        _soundVolume = GetTexture(x.SoundVolume);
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
            var pos =
                PropertyBag.ResolutionIndependentRenderer.ScaleMouseToScreenCoordinates(
                    new Vector2(PropertyBag.Gesture.Position.X, PropertyBag.Gesture.Position.Y));
            var touch = new Rectangle((int)pos.X, (int)pos.Y, 20, 20);
            if (touch.Intersects(_controlOnOffRectangle))
            {
                HandleOnOff();
            }

            if (touch.Intersects(_hapticsRectangle))
            {
                var data = PropertyBag.UserData;
                data.HapticsEnabled = !data.HapticsEnabled;
                PropertyBag.UserData = data;
                if (data.HapticsEnabled)
                {
                    PropertyBag.Haptics.Play(HapticEvent.Control);
                }
            }

            if (touch.Intersects(_backButtonRectangle))
            {
                ReturnToMain(true);
            }

            // + / - for rectangle sfx
            var sfxLeftRect = new Rectangle(_sfxVolumeRectangle.X, _sfxVolumeRectangle.Y,
                _sfxVolumeRectangle.Width / 2, _sfxVolumeRectangle.Height);
            var sfxRightRect = new Rectangle(_sfxVolumeRectangle.X + _sfxVolumeRectangle.Width / 2,
                _sfxVolumeRectangle.Y, _sfxVolumeRectangle.Width / 2, _sfxVolumeRectangle.Height);
            if (touch.Intersects(sfxLeftRect))
            {
                HandleSfxVolume(-1);
            }
            else if (touch.Intersects(sfxRightRect))
            {
                HandleSfxVolume(1);
            }

            var soundLeftRect = new Rectangle(_soundVolumeRectangle.X, _soundVolumeRectangle.Y,
                _soundVolumeRectangle.Width / 2, _soundVolumeRectangle.Height);
            var soundRightRect = new Rectangle(_soundVolumeRectangle.X + _soundVolumeRectangle.Width / 2,
                _soundVolumeRectangle.Y, _soundVolumeRectangle.Width / 2, _soundVolumeRectangle.Height);
            if (touch.Intersects(soundLeftRect))
            {
                HandleSoundVolume(-1);
            }
            else if (touch.Intersects(soundRightRect))
            {
                HandleSoundVolume(1);
            }
        }
    }
}
