using Lost.Shared.Level;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Audio;
using Microsoft.Xna.Framework.Graphics;

namespace Lost.Shared;

public class Content
{
    /// <summary>
    /// Loads the textures, fonts and sounds used by the game.
    /// </summary>
    /// <param name="bag">The shared game state, assets and services.</param>
    public Content(GamePropertyBag bag)
    {
        Initialize(bag);
    }

    public Texture2D Stars3 { get; set; }
    public Texture2D Stars2 { get; set; }
    public Texture2D Stars1 { get; set; }
    public Texture2D Stars0 { get; set; }
    public Texture2D Fog { get; set; }

    public Texture2D Ground { get; set; }
    public Texture2D Ground2 { get; set; }
    public Texture2D Ground3 { get; set; }
    public Texture2D Ground4 { get; set; }
    public Texture2D Ground5 { get; set; }


    public Texture2D Tree { get; set; }
    public Texture2D Wall { get; set; }
    public Texture2D Tree2 { get; set; }

    public Texture2D GroundFinish { get; set; }
    public Texture2D GroundVisited { get; set; }
    public Texture2D Coin { get; set; }
    public Texture2D Daylight { get; set; }
    public Texture2D Diamond { get; set; }
    public Texture2D ExtraTimeTen { get; set; }
    public Texture2D ExtraTimeFifteen { get; set; }
    public Texture2D ExtraTimeTwenty { get; set; }
    public Texture2D Fireball { get; set; }
    public Texture2D Flame { get; set; }
    public Texture2D FireGlow { get; private set; }
    public Texture2D UnlimitedFire { get; private set; }
    public Texture2D RescueSpirit { get; private set; }
    public Texture2D Zombie { get; private set; }
    public Texture2D Bat { get; private set; }
    public Texture2D BossGuardian { get; private set; }
    public Texture2D[] BossGuardians { get; private set; }
    public Texture2D BossEffects { get; private set; }
    public Texture2D BossHammer { get; private set; }
    public Texture2D BossWeapons { get; private set; }
    public Texture2D HeartPickup { get; private set; }
    public Texture2D AmbientSquare { get; set; }
    public Texture2D UiPixel { get; private set; }
    public Texture2D OrnatePanel { get; private set; }
    public Texture2D JumpControl { get; private set; }
    public Texture2D Lightmask { get; set; }
    public Texture2D PickupSparkle { get; set; }
    public Effect LightingEffect { get; set; }
    public Texture2D Topbar { get; set; }
    public SpriteFont Font { get; set; }
    public SpriteFont FontBig { get; set; }
    public Texture2D Wizard { get; set; }
    public Texture2D WhiteGhost { get; set; }
    public Texture2D OrangeGhost { get; set; }
    public Texture2D PurpleGhost { get; set; }
    public Texture2D TimeLost { get; set; }
    public Texture2D CoinLost { get; set; }
    public Texture2D DarkLevel { get; set; }
    public Texture2D FireControl { get; set; }
    public Texture2D FireControlPressed { get; set; }
#if ANDROID || IOS
    public Texture2D JoystickBase { get; set; }
    public Texture2D JoystickKnob { get; set; }
#endif
    public Texture2D MainScreen { get; set; }
    public Texture2D HelpScreen { get; private set; }
    public Texture2D TutorialScreen { get; private set; }
    public Texture2D EscapedHeading { get; private set; }
    public Texture2D SettingsScreen { get; set; }
    public Texture2D UpgradesScreen { get; set; }
    public Texture2D LevelSelectionScreen { get; set; }
    public Texture2D LevelFailedScreen { get; set; }
    public Texture2D LevelCompletedScreen { get; set; }
    public Texture2D PlayButton { get; set; }
    public Texture2D RandomButton { get; set; }
    public Texture2D UpgradesButton { get; set; }
    public Texture2D SettingsButton { get; set; }
    public Texture2D HelpButton { get; set; }
    public Texture2D TutorialButton { get; set; }
    public Texture2D TutorialStartButton { get; set; }
    public Texture2D Buy150Button { get; set; }
    public Texture2D Buy125Button { get; set; }
    public Texture2D Buy100Button { get; set; }
    public Texture2D Buy75Button { get; set; }
    public Texture2D Buy50Button { get; set; }
    //public Texture2D Buy25Button { get; set; }
    public Texture2D ResetButton { get; set; }
    public Texture2D MainButton { get; set; }
    public Texture2D RetryButton { get; set; }
    public Texture2D NextButton { get; set; }
    public Texture2D BackButton { get; set; }
    public Texture2D LabelSound { get; set; }
    public Texture2D LabelSfx { get; set; }
    public Texture2D LabelMusic { get; set; }
    public Texture2D LabelView { get; set; }
    public Texture2D LabelTrace { get; set; }
    public Texture2D LabelSpeed { get; set; }
    public Texture2D LabelAmbient { get; set; }
    public Texture2D ControlsOnOffOff { get; set; }
    public Texture2D ControlsOnOffOn { get; set; }
    public Texture2D ControlsVolume0 { get; set; }
    public Texture2D ControlsVolume1 { get; set; }
    public Texture2D ControlsVolume2 { get; set; }
    public Texture2D ControlsVolume3 { get; set; }
    public Texture2D ControlsVolume4 { get; set; }
    public Texture2D ControlsOn { get; set; }
    public Texture2D ControlsOff { get; set; }
    public Texture2D ControlsLevel4Of4 { get; set; }
    public Texture2D ControlsLevel3Of4 { get; set; }
    public Texture2D ControlsLevel2Of4 { get; set; }
    public Texture2D ControlsLevel1Of4 { get; set; }
    public Texture2D ControlsLevel0Of4 { get; set; }
    public Texture2D ControlsLevel3Of3 { get; set; }
    public Texture2D ControlsLevel2Of3 { get; set; }
    public Texture2D ControlsLevel1Of3 { get; set; }
    public Texture2D ControlsLevel0Of3 { get; set; }
    public Texture2D NewRecord { get; set; }
    public SoundEffect TestSound { get; set; }
    public SoundEffect Item2Sound { get; set; }
    public SoundEffect Item1Sound { get; set; }
    public SoundEffect DiamondSound { get; set; }
    public SoundEffect CoinSound { get; set; }
    public SoundEffect FireItemSound { get; set; }
    public SoundEffect TreeDisappearSound { get; set; }
    public SoundEffect WizardWalkSound { get; set; }
    public SoundEffect GhostDieSound { get; set; }
    public SoundEffect LevelCompletedSound { get; set; }
    public SoundEffect LevelFailedSound { get; set; }
    public SoundEffect StarsSound { get; set; }
    public SoundEffect NewRecordSound { get; set; }
    public SoundEffect ForestAmbientSound { get; set; }
    public SoundEffect GhostWarningSound { get; set; }
    public SoundEffect RecordedBellSound { get; private set; }
    public SoundEffect RecordedDoorSound { get; private set; }
    public SoundEffect BeastGrowlSound { get; private set; }
    public SoundEffect HeartbeatSound { get; private set; }
    public SoundEffect HauntedRoomSound { get; private set; }

    /// <summary>
    /// Loads the level selection tile, or returns null for an unsupported level.
    /// </summary>
    /// <param name="bag">The shared game state, assets and services.</param>
    /// <param name="t">The level whose selection tile is requested.</param>
    /// <returns>The requested level tile texture, or null if the level has no tile mapping.</returns>
    public Texture2D GetLevelTile(GamePropertyBag bag, LevelType t)
    {
        Texture2D texture = null;
        const string prefix = "Images\\Screens\\LevelButtons\\";
        switch (t)
        {
            case LevelType.Level1:
                texture = bag.ContentManager.Load<Texture2D>(prefix + "Level1");
                break;
            case LevelType.Level2:
                texture = bag.ContentManager.Load<Texture2D>(prefix + "Level2");
                break;
            case LevelType.Level3:
                texture = bag.ContentManager.Load<Texture2D>(prefix + "Level3");
                break;
            case LevelType.Level4:
                texture = bag.ContentManager.Load<Texture2D>(prefix + "Level4");
                break;
            case LevelType.Level5:
                texture = bag.ContentManager.Load<Texture2D>(prefix + "Level5");
                break;
            case LevelType.Level6:
                texture = bag.ContentManager.Load<Texture2D>(prefix + "Level6");
                break;
            case LevelType.Level7:
                texture = bag.ContentManager.Load<Texture2D>(prefix + "Level7");
                break;
            case LevelType.Level8:
                texture = bag.ContentManager.Load<Texture2D>(prefix + "Level8");
                break;
            case LevelType.Level9:
                texture = bag.ContentManager.Load<Texture2D>(prefix + "Level9");
                break;
            case LevelType.Level10:
                texture = bag.ContentManager.Load<Texture2D>(prefix + "Level10");
                break;
        }

        return texture;
    }

    private void Initialize(GamePropertyBag bag)
    {
        Fog = bag.ContentManager.Load<Texture2D>("Images\\fog");

        Ground = bag.ContentManager.Load<Texture2D>("Images\\Scenery\\path");
        Ground2 = bag.ContentManager.Load<Texture2D>("Images\\Scenery\\path2");
        Ground3 = bag.ContentManager.Load<Texture2D>("Images\\Scenery\\path3");
        Ground4 = bag.ContentManager.Load<Texture2D>("Images\\Scenery\\path4");
        Ground5 = bag.ContentManager.Load<Texture2D>("Images\\Scenery\\path5");
        GroundFinish = bag.ContentManager.Load<Texture2D>("Images\\Scenery\\path_finish");
        GroundVisited = bag.ContentManager.Load<Texture2D>("Images\\Scenery\\path_visited");

        Tree = bag.ContentManager.Load<Texture2D>("Images\\Scenery\\tree");
        Wall = bag.ContentManager.Load<Texture2D>("Images\\Scenery\\wall");
        Tree2 = bag.ContentManager.Load<Texture2D>("Images\\Scenery\\tree2");

        Wizard = bag.ContentManager.Load<Texture2D>("Images\\wizard_spritesheet");
        WhiteGhost = bag.ContentManager.Load<Texture2D>("Images\\ghost1_spritesheet");
        PurpleGhost = bag.ContentManager.Load<Texture2D>("Images\\ghost2_spritesheet");
        OrangeGhost = bag.ContentManager.Load<Texture2D>("Images\\ghost3_spritesheet");
        Zombie = bag.ContentManager.Load<Texture2D>("Images\\zombie_spritesheet");
        Bat = bag.ContentManager.Load<Texture2D>("Images\\bat_spritesheet");
        BossGuardian = bag.ContentManager.Load<Texture2D>("Images\\boss_guardian_1");
        BossGuardians = new Texture2D[10];
        BossGuardians[0] = BossGuardian;
        for (var i = 1; i < BossGuardians.Length; i++)
        {
            BossGuardians[i] = bag.ContentManager.Load<Texture2D>($"Images\\boss_guardian_{i + 1}");
        }
        BossEffects = bag.ContentManager.Load<Texture2D>("Images\\boss_effects");
        BossHammer = bag.ContentManager.Load<Texture2D>("Images\\boss_hammer");
        BossWeapons = bag.ContentManager.Load<Texture2D>("Images\\boss_weapons");
        HeartPickup = bag.ContentManager.Load<Texture2D>("Images\\Items\\heart_pickup");
        FireGlow = bag.ContentManager.Load<Texture2D>("Images\\fire_glow");
        UnlimitedFire = bag.ContentManager.Load<Texture2D>("Images\\Items\\unlimited_fire");
        RescueSpirit = bag.ContentManager.Load<Texture2D>("Images\\Items\\rescue_spirit");

        Coin = bag.ContentManager.Load<Texture2D>("Images\\Items\\coin");
        Diamond = bag.ContentManager.Load<Texture2D>("Images\\Items\\diamond");
        Daylight = bag.ContentManager.Load<Texture2D>("Images\\Items\\daylight");
        ExtraTimeTen = bag.ContentManager.Load<Texture2D>("Images\\Items\\time_10");
        ExtraTimeFifteen = bag.ContentManager.Load<Texture2D>("Images\\Items\\time_15");
        ExtraTimeTwenty = bag.ContentManager.Load<Texture2D>("Images\\Items\\time_20");
        Fireball = bag.ContentManager.Load<Texture2D>("Images\\flame_spritesheet");
        Flame = bag.ContentManager.Load<Texture2D>("Images\\Items\\flame_pickup");

        TimeLost = bag.ContentManager.Load<Texture2D>("Images\\Items\\time_lose");
        CoinLost = bag.ContentManager.Load<Texture2D>("Images\\Items\\coin_lose");
        DarkLevel = bag.ContentManager.Load<Texture2D>("Images\\blacksquare");

        AmbientSquare = bag.ContentManager.Load<Texture2D>("Images\\ambientsquare");
        UiPixel = new Texture2D(bag.GraphicsDevice, 1, 1);
        UiPixel.SetData(new[] { Color.White });
        Lightmask = bag.ContentManager.Load<Texture2D>("Images\\lightmask");
        PickupSparkle = bag.ContentManager.Load<Texture2D>("Images\\pickup-sparkle");

        Topbar = bag.ContentManager.Load<Texture2D>("Images\\Screens\\Controls\\Topbar");
        OrnatePanel = bag.ContentManager.Load<Texture2D>("Images\\Screens\\Controls\\OrnatePanel");
        JumpControl = bag.ContentManager.Load<Texture2D>("Images\\GameControls\\jump");

        Font = bag.ContentManager.Load<SpriteFont>("Font\\font");
        FontBig = bag.ContentManager.Load<SpriteFont>("Font\\fontBig");

        LightingEffect = bag.ContentManager.Load<Effect>("Effects\\lighting");

        MainScreen = bag.ContentManager.Load<Texture2D>("Images\\Screens\\Main");
        HelpScreen = bag.ContentManager.Load<Texture2D>("Images\\Screens\\Help");
        TutorialScreen = bag.ContentManager.Load<Texture2D>("Images\\Screens\\Tutorial");
        EscapedHeading = bag.ContentManager.Load<Texture2D>("Images\\Screens\\Controls\\Escaped");
        SettingsScreen = bag.ContentManager.Load<Texture2D>("Images\\Screens\\Settings");
        UpgradesScreen = bag.ContentManager.Load<Texture2D>("Images\\Screens\\Upgrades");
        LevelSelectionScreen = bag.ContentManager.Load<Texture2D>("Images\\Screens\\Level");
        LevelCompletedScreen = bag.ContentManager.Load<Texture2D>("Images\\Screens\\LevelCompleted");
        LevelFailedScreen = bag.ContentManager.Load<Texture2D>("Images\\Screens\\LevelFailed");

#if ANDROID || IOS
        JoystickBase = bag.ContentManager.Load<Texture2D>("Images\\GameControls\\joystick-base");
        JoystickKnob = bag.ContentManager.Load<Texture2D>("Images\\GameControls\\joystick-knob");
#endif

        FireControl = bag.ContentManager.Load<Texture2D>("Images\\GameControls\\fire");
        FireControlPressed = bag.ContentManager.Load<Texture2D>("Images\\GameControls\\fire_pressed");

        PlayButton = bag.ContentManager.Load<Texture2D>("Images\\Screens\\Buttons\\Play");
        RandomButton = bag.ContentManager.Load<Texture2D>("Images\\Screens\\Buttons\\Random");
        UpgradesButton = bag.ContentManager.Load<Texture2D>("Images\\Screens\\Buttons\\Upgrades");
        SettingsButton = bag.ContentManager.Load<Texture2D>("Images\\Screens\\Buttons\\Settings");
        HelpButton = bag.ContentManager.Load<Texture2D>("Images\\Screens\\Buttons\\Help");
        TutorialButton = bag.ContentManager.Load<Texture2D>("Images\\Screens\\Buttons\\Tutorial");
        TutorialStartButton = bag.ContentManager.Load<Texture2D>("Images\\Screens\\Buttons\\Start");
        //Buy25Button = bag.ContentManager.Load<Texture2D>("Images\\Screens\\Buttons\\Buy-25");
        Buy50Button = bag.ContentManager.Load<Texture2D>("Images\\Screens\\Buttons\\Buy-50");
        Buy75Button = bag.ContentManager.Load<Texture2D>("Images\\Screens\\Buttons\\Buy-75");
        Buy100Button = bag.ContentManager.Load<Texture2D>("Images\\Screens\\Buttons\\Buy-100");
        Buy125Button = bag.ContentManager.Load<Texture2D>("Images\\Screens\\Buttons\\Buy-125");
        Buy150Button = bag.ContentManager.Load<Texture2D>("Images\\Screens\\Buttons\\Buy-150");
        ResetButton = bag.ContentManager.Load<Texture2D>("Images\\Screens\\Buttons\\Reset");
        BackButton = bag.ContentManager.Load<Texture2D>("Images\\Screens\\Buttons\\Back");
        NextButton = bag.ContentManager.Load<Texture2D>("Images\\Screens\\Buttons\\Next");
        RetryButton = bag.ContentManager.Load<Texture2D>("Images\\Screens\\Buttons\\Retry");
        MainButton = bag.ContentManager.Load<Texture2D>("Images\\Screens\\Buttons\\Main");


        LabelSound = bag.ContentManager.Load<Texture2D>("Images\\Screens\\Labels\\Sound");
        LabelSfx = bag.ContentManager.Load<Texture2D>("Images\\Screens\\Labels\\Sfx");
        LabelMusic = bag.ContentManager.Load<Texture2D>("Images\\Screens\\Labels\\Music");
        LabelAmbient = bag.ContentManager.Load<Texture2D>("Images\\Screens\\Labels\\Ambient");
        LabelSpeed = bag.ContentManager.Load<Texture2D>("Images\\Screens\\Labels\\Speed");
        LabelTrace = bag.ContentManager.Load<Texture2D>("Images\\Screens\\Labels\\Trace");
        LabelView = bag.ContentManager.Load<Texture2D>("Images\\Screens\\Labels\\View");

        ControlsOnOffOff = bag.ContentManager.Load<Texture2D>("Images\\Screens\\Controls\\OnOff_Off");
        ControlsOnOffOn = bag.ContentManager.Load<Texture2D>("Images\\Screens\\Controls\\OnOff_On");
        ControlsVolume0 = bag.ContentManager.Load<Texture2D>("Images\\Screens\\Controls\\Volume-0");
        ControlsVolume1 = bag.ContentManager.Load<Texture2D>("Images\\Screens\\Controls\\Volume-1");
        ControlsVolume2 = bag.ContentManager.Load<Texture2D>("Images\\Screens\\Controls\\Volume-2");
        ControlsVolume3 = bag.ContentManager.Load<Texture2D>("Images\\Screens\\Controls\\Volume-3");
        ControlsVolume4 = bag.ContentManager.Load<Texture2D>("Images\\Screens\\Controls\\Volume-4");
        ControlsLevel0Of3 = bag.ContentManager.Load<Texture2D>("Images\\Screens\\Controls\\Level-0of3");
        ControlsLevel1Of3 = bag.ContentManager.Load<Texture2D>("Images\\Screens\\Controls\\Level-1of3");
        ControlsLevel2Of3 = bag.ContentManager.Load<Texture2D>("Images\\Screens\\Controls\\Level-2of3");
        ControlsLevel3Of3 = bag.ContentManager.Load<Texture2D>("Images\\Screens\\Controls\\Level-3of3");
        ControlsLevel0Of4 = bag.ContentManager.Load<Texture2D>("Images\\Screens\\Controls\\Level-0of4");
        ControlsLevel1Of4 = bag.ContentManager.Load<Texture2D>("Images\\Screens\\Controls\\Level-1of4");
        ControlsLevel2Of4 = bag.ContentManager.Load<Texture2D>("Images\\Screens\\Controls\\Level-2of4");
        ControlsLevel3Of4 = bag.ContentManager.Load<Texture2D>("Images\\Screens\\Controls\\Level-3of4");
        ControlsLevel4Of4 = bag.ContentManager.Load<Texture2D>("Images\\Screens\\Controls\\Level-4of4");
        ControlsOff = bag.ContentManager.Load<Texture2D>("Images\\Screens\\Controls\\Off");
        ControlsOn = bag.ContentManager.Load<Texture2D>("Images\\Screens\\Controls\\On");
        NewRecord = bag.ContentManager.Load<Texture2D>("Images\\Screens\\Controls\\New-Record");
        CoinSound = bag.ContentManager.Load<SoundEffect>("SoundEffects\\coin");
        DiamondSound = bag.ContentManager.Load<SoundEffect>("SoundEffects\\diamond");
        Item1Sound = bag.ContentManager.Load<SoundEffect>("SoundEffects\\item1");
        Item2Sound = bag.ContentManager.Load<SoundEffect>("SoundEffects\\item2");
        WizardWalkSound = bag.ContentManager.Load<SoundEffect>("SoundEffects\\walk");
        TreeDisappearSound = bag.ContentManager.Load<SoundEffect>("SoundEffects\\treedisappear");
        FireItemSound = bag.ContentManager.Load<SoundEffect>("SoundEffects\\fireitem");
        GhostDieSound = bag.ContentManager.Load<SoundEffect>("SoundEffects\\ooow");
        LevelCompletedSound = bag.ContentManager.Load<SoundEffect>("SoundEffects\\levelcompleted");
        LevelFailedSound = bag.ContentManager.Load<SoundEffect>("SoundEffects\\levelfailed");
        StarsSound = bag.ContentManager.Load<SoundEffect>("SoundEffects\\stars");
        NewRecordSound = bag.ContentManager.Load<SoundEffect>("SoundEffects\\record");
        TestSound = bag.ContentManager.Load<SoundEffect>("SoundEffects\\testSound");
        ForestAmbientSound = bag.ContentManager.Load<SoundEffect>("SoundEffects\\forest-ambient");
        GhostWarningSound = bag.ContentManager.Load<SoundEffect>("SoundEffects\\ghost-warning");
        RecordedBellSound = bag.ContentManager.Load<SoundEffect>("SoundEffects\\cc0-bell");
        RecordedDoorSound = bag.ContentManager.Load<SoundEffect>("SoundEffects\\cc0-door");
        BeastGrowlSound = bag.ContentManager.Load<SoundEffect>("SoundEffects\\cc0-beast-growl");
        HeartbeatSound = bag.ContentManager.Load<SoundEffect>("SoundEffects\\heartbeat");
        HauntedRoomSound = bag.ContentManager.Load<SoundEffect>("SoundEffects\\cc0-dungeon");


        Stars0 = bag.ContentManager.Load<Texture2D>("Images\\Screens\\LevelButtons\\Stars_0");
        Stars1 = bag.ContentManager.Load<Texture2D>("Images\\Screens\\LevelButtons\\Stars_1");
        Stars2 = bag.ContentManager.Load<Texture2D>("Images\\Screens\\LevelButtons\\Stars_2");
        Stars3 = bag.ContentManager.Load<Texture2D>("Images\\Screens\\LevelButtons\\Stars_3");
    }

}
