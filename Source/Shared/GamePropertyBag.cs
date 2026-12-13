using Lost.Shared.Entities;
using Lost.Shared.Helper.ResolutionIndependentRenderer;
using Lost.Shared.Level;
using Lost.Shared.Screens;
using Lost.Shared.Storage;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input.Touch;

namespace Lost.Shared;

public class GamePropertyBag
{
    private LevelData _levelData;
    private ScreenType _screenType = ScreenType.Main;
    private UserData _userData;

    /// <summary>
    /// Connects the game services, prepares resolution scaling and creates the scene render targets.
    /// </summary>
    /// <param name="game">The running game that owns the services and navigation state.</param>
    /// <param name="graphicsDeviceManager">
    /// The graphics manager that owns the game's display configuration.
    /// </param>
    /// <param name="contentManager">The content manager used to load game assets.</param>
    /// <param name="renderer">The renderer used to scale the game's virtual screen.</param>
    public GamePropertyBag(Game1 game, GraphicsDeviceManager graphicsDeviceManager, ContentManager contentManager,
        ResolutionIndependentRenderer renderer)
    {
        Game = game;
        GraphicsDeviceManager = graphicsDeviceManager;
        GraphicsDevice = GraphicsDeviceManager.GraphicsDevice;
        ResolutionIndependentRenderer = renderer;
        Camera2D = new Camera2D(ResolutionIndependentRenderer) { Zoom = 1f, Position = new Vector2(ResolutionIndependentRenderer.VirtualWidth / 2f, ResolutionIndependentRenderer.VirtualHeight / 2f) };
        SetResolutionIndependence();

        ContentManager = contentManager;

        // We need to initialize these graphics variables once when the propertybag is initialized. After that it will be reinitialized from the GameScreens Draw Method
        SpriteBatch = new SpriteBatch(GraphicsDevice);
        RecreateRenderTargets();

        Content = new Content(this);
        GameSound = new GameSound(this, UserData);
#if ANDROID || IOS
        Haptics = new GameHaptics(this);
#else
        Haptics = new GameHaptics();
#endif
    }

    public UserData UserData
    {
        get
        {
            if (_userData == null)
            {
                var storage = new Specific.Storage();
                _userData = storage.LoadUserData();
            }

            return _userData;
        }
        set
        {
            _userData = value;
            var storage = new Specific.Storage();
            storage.SaveUserData(_userData);
        }
    }

    public LevelData LevelData
    {
        get
        {
            if (_levelData == null)
            {
                var storage = new Specific.Storage();
                _levelData = storage.LoadLevelData();
            }

            return _levelData;
        }
        set
        {
            _levelData = value;
            var storage = new Specific.Storage();
            storage.SaveLevelData(_levelData);
        }
    }

    public Game Game { get; private set; }
    public GraphicsDeviceManager GraphicsDeviceManager { get; private set; }
    public GraphicsDevice GraphicsDevice { get; private set; }
    public ContentManager ContentManager { get; private set; }
    public ResolutionIndependentRenderer ResolutionIndependentRenderer { get; private set; }
    public Camera2D Camera2D { get; private set; }
    public RenderTarget2D MainRenderTarget { get; set; }
    public RenderTarget2D LightingRenderTarget { get; set; }
    public SpriteBatch SpriteBatch { get; set; }
    public GestureSample Gesture { get; set; }
    public IScreen Screen { get; set; }
    public bool BackRequested { get; set; }
    public Content Content { get; private set; }
    private LevelType LevelType { get; set; }
    public BaseLevel CurrentLevel { get; set; }
    public RunCoins RunCoins { get; set; }

    public ScreenType ScreenType
    {
        get { return _screenType; }
        set
        {
            _screenType = value;
            SetScreen();
        }
    }

    public GameSound GameSound { get; private set; }
    public GameHaptics Haptics { get; private set; }

    /// <summary>
    ///     Set the new screen to display
    /// </summary>
    private void SetScreen()
    {
        (Screen as System.IDisposable)?.Dispose();
        //Camera2D.Position = new Vector2(GraphicsDevice.Viewport.Width/2, GraphicsDevice.Viewport.Height/2);
        //SetResolutionIndependence();
        SetCameraPositionToDefault();
        switch (_screenType)
        {
            case ScreenType.Main:
                Screen = new MainScreen(this);
                break;
            case ScreenType.LevelSelection:
                LevelType = LevelType.None;
                Screen = new LevelSelectionScreen(this);
                break;
            case ScreenType.LevelCompleted:
                Screen = new LevelCompletedScreen(this, CurrentLevel);
                break;
            case ScreenType.Game:
                Screen = new GameScreen(this, LevelType);
                break;
            case ScreenType.Random:
                Screen = new GameScreen(this, LevelType.LevelRandom);
                break;
            case ScreenType.Settings:
                Screen = new SettingsScreen(this);
                break;
            case ScreenType.Upgrades:
                Screen = new UpgradesScreen(this);
                break;
            case ScreenType.Help:
                Screen = new HelpScreen(this);
                break;
            case ScreenType.Tutorial:
                Screen = new TutorialScreen(this);
                break;
            case ScreenType.Endgame:
                Screen = new EndgameScreen(this);
                break;
        }
    }

    /// <summary>
    /// Selects the level and switches to its gameplay screen.
    /// </summary>
    /// <param name="level">The level to select or prepare.</param>
    public void SetLevel(LevelType level)
    {
        LevelType = level;
        ScreenType = ScreenType.Game;
    }

    /// <summary>Returns from the results screen to the defeated guardian encounter.</summary>
    public void RetryBoss()
    {
        if (CurrentLevel == null)
        {
            throw new System.InvalidOperationException("There is no level to retry.");
        }
        CurrentLevel.RetryBoss();
        _screenType = ScreenType.Game;
        SetCameraPositionToDefault();
        Screen = new GameScreen(this, CurrentLevel);
    }

    /// <summary>
    /// Sets up virtual resolution scaling for the current back buffer size.
    /// </summary>
    public void SetResolutionIndependence()
    {
        var pp = GraphicsDevice.PresentationParameters;
        InitializeResolutionIndependence(pp.BackBufferWidth, pp.BackBufferHeight);
    }

    /// <summary>
    /// Updates scaling and recreates render targets when the back buffer size changes.
    /// </summary>
    public void UpdateResolution()
    {
        var pp = GraphicsDevice.PresentationParameters;
        if (pp.BackBufferWidth == ResolutionIndependentRenderer.ScreenWidth &&
            pp.BackBufferHeight == ResolutionIndependentRenderer.ScreenHeight)
        {
            return;
        }

        SetResolutionIndependence();
        RecreateRenderTargets();
    }

    private void RecreateRenderTargets()
    {
        var viewport = GraphicsDevice.Viewport;
        var format = GraphicsDevice.PresentationParameters.BackBufferFormat;
        var main = new RenderTarget2D(GraphicsDevice, viewport.Width, viewport.Height, false,
            format, DepthFormat.None, 0, RenderTargetUsage.PreserveContents);
        var lighting = new RenderTarget2D(GraphicsDevice, viewport.Width, viewport.Height, false,
            format, DepthFormat.None, 0, RenderTargetUsage.PreserveContents);
        MainRenderTarget?.Dispose();
        LightingRenderTarget?.Dispose();
        MainRenderTarget = main;
        LightingRenderTarget = lighting;
    }

    /// <summary>
    /// Centers the camera on the default virtual screen.
    /// </summary>
    public void SetCameraPositionToDefault()
    {
        Camera2D.Position = new Vector2(ResolutionIndependentRenderer.VirtualWidth / 2f, ResolutionIndependentRenderer.VirtualHeight / 2f);
    }

    private void InitializeResolutionIndependence(int realScreenWidth, int realScreenHeight)
    {
        ResolutionIndependentRenderer.VirtualWidth = 1280;
        ResolutionIndependentRenderer.VirtualHeight = 768;
        ResolutionIndependentRenderer.ScreenWidth = realScreenWidth;
        ResolutionIndependentRenderer.ScreenHeight = realScreenHeight;
        ResolutionIndependentRenderer.Initialize();

        Camera2D.RecalculateTransformationMatrices();
    }
}
