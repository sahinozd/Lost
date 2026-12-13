using Lost.Shared.Helper.ResolutionIndependentRenderer;
using Lost.Shared.Screens;
using Microsoft.Xna.Framework;
#if !ANDROID && !IOS
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using Microsoft.Xna.Framework.Input.Touch;
#endif

//using Microsoft.Xna.Framework.GamerServices;

namespace Lost.Shared;

/// <summary>
///     This is the main type for your game
/// </summary>
public class Game1 : Game
{
    private readonly GraphicsDeviceManager _graphicsDeviceManager;
    private readonly ResolutionIndependentRenderer _resolutionIndependence;
    private GamePropertyBag _propertyBag;
    private readonly BackNavigationRequest _backNavigation = new BackNavigationRequest();
    /// <summary>
    /// Queues a Back action for the next game update, keeping native callbacks off the game state.
    /// </summary>
    public void RequestBackNavigation() => _backNavigation.Request();
#if !ANDROID && !IOS
    private readonly MenuNavigation _menuNavigation = new MenuNavigation();
    private IScreen _lastMenuScreen;
#endif

    /// <summary>
    /// Sets up the graphics manager and content location for the game.
    /// </summary>
    public Game1()
    {
        // First set some game related properties
        IsFixedTimeStep = true;
        Content.RootDirectory = "Content";
        _graphicsDeviceManager = new GraphicsDeviceManager(this)
        {
            SupportedOrientations = DisplayOrientation.LandscapeRight
        };

#if !ANDROID && !IOS
        _graphicsDeviceManager.PreferredBackBufferWidth = 1280;
        _graphicsDeviceManager.PreferredBackBufferHeight = 768;
        Window.AllowUserResizing = true;
        IsMouseVisible = true;
        TouchPanel.EnableMouseGestures = true;
        TouchPanel.EnableMouseTouchPoint = true;
#endif
        _resolutionIndependence = new ResolutionIndependentRenderer(this);
    }

    /// <summary>
    ///     LoadContent will be called once per game and is the place to load
    ///     all of your content.
    /// </summary>
    protected override void LoadContent()
    {
#if ANDROID
        _graphicsDeviceManager.PreferredBackBufferWidth = _graphicsDeviceManager.GraphicsDevice.DisplayMode.Width;
        _graphicsDeviceManager.PreferredBackBufferHeight = _graphicsDeviceManager.GraphicsDevice.DisplayMode.Height;
        _graphicsDeviceManager.IsFullScreen = true;
        _graphicsDeviceManager.ApplyChanges();
#endif

        _propertyBag = new GamePropertyBag(this, _graphicsDeviceManager, Content, _resolutionIndependence);
        _propertyBag.ScreenType = ScreenType.Main;
    }

    /// <summary>
    ///     UnloadContent will be called once per game and is the place to unload
    ///     all content.
    /// </summary>
    protected override void UnloadContent()
    {
        (_propertyBag?.Screen as System.IDisposable)?.Dispose();
        _propertyBag?.GameSound.Dispose();
        _propertyBag?.Content.UiPixel.Dispose();
    }

    /// <summary>
    ///     Allows the game to run logic such as updating the world,
    ///     checking for collisions, gathering input, and playing audio.
    /// </summary>
    /// <param name="gameTime">Provides a snapshot of timing values.</param>
    protected override void Update(GameTime gameTime)
    {
        _propertyBag.UpdateResolution();
        _propertyBag.BackRequested = _backNavigation.Consume();
#if !ANDROID && !IOS
        UpdateKeyboardMenu(gameTime);
#endif
        _propertyBag.Screen.Update(gameTime);
        _propertyBag.GameSound.UpdateMusic(gameTime);
    }

#if !ANDROID && !IOS
    private void UpdateKeyboardMenu(GameTime gameTime)
    {
        var keyboard = Keyboard.GetState();
        var screen = _propertyBag.Screen;
        if (!ReferenceEquals(screen, _lastMenuScreen))
        {
            _menuNavigation.ResetSelection();
            _lastMenuScreen = screen;
        }
        var targets = screen.KeyboardTargets;
        if (_menuNavigation.Update(keyboard, IsActive ? targets.Length : 0,
            (float)gameTime.ElapsedGameTime.TotalSeconds))
        {
            var position = _propertyBag.ResolutionIndependentRenderer.VirtualToScreenCoordinates(
                targets[_menuNavigation.SelectedIndex].Center.ToVector2());
            _propertyBag.Gesture = new GestureSample(GestureType.Tap, gameTime.TotalGameTime,
                position, Vector2.Zero, Vector2.Zero, Vector2.Zero);
        }
    }
#endif

    /// <summary>
    ///     This is called when the game should draw itself.
    /// </summary>
    /// <param name="gameTime">Provides a snapshot of timing values.</param>
    protected override void Draw(GameTime gameTime)
    {
        _propertyBag.ResolutionIndependentRenderer.BeginDraw();
        _propertyBag.Screen.Draw(gameTime);
#if !ANDROID && !IOS
        DrawKeyboardFocus(gameTime);
#endif
    }

#if !ANDROID && !IOS
    private void DrawKeyboardFocus(GameTime time)
    {
        var targets = _propertyBag.Screen.KeyboardTargets;
        if (targets.Length == 0)
        {
            return;
        }

        var index = System.Math.Min(_menuNavigation.SelectedIndex, targets.Length - 1);
        var box = targets[index];
        box.Inflate(5, 5);
        var batch = _propertyBag.SpriteBatch;
        var pixel = _propertyBag.Content.UiPixel;
        batch.Begin(SpriteSortMode.Deferred, BlendState.AlphaBlend, SamplerState.LinearClamp,
            DepthStencilState.None, RasterizerState.CullNone, null, _propertyBag.Camera2D.GetViewTransformationMatrix());
        var glow = Color.Gold * (0.8f + 0.2f * (float)System.Math.Sin(time.TotalGameTime.TotalSeconds * 4));
        const int arm = 18;
        foreach (var x in new[] { box.X, box.Right - arm })
        {
            batch.Draw(pixel, new Rectangle(x, box.Y, arm, 3), glow);
            batch.Draw(pixel, new Rectangle(x, box.Bottom - 3, arm, 3), glow);
        }
        foreach (var x in new[] { box.X, box.Right - 3 })
        {
            batch.Draw(pixel, new Rectangle(x, box.Y, 3, arm), glow);
            batch.Draw(pixel, new Rectangle(x, box.Bottom - arm, 3, arm), glow);
        }
        batch.Draw(pixel, new Vector2(box.X - 15, box.Center.Y), null, Color.Wheat,
            MathHelper.PiOver4, new Vector2(0.5f), new Vector2(9), SpriteEffects.None, 0);
        batch.End();
    }
#endif
}
