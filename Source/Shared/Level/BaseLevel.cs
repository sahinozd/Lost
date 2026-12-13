using System;
using System.Linq;
using Lost.Shared.Entities;
using Lost.Shared.Entities.Characters;
using Lost.Shared.Entities.Items;
using Lost.Shared.Helper;
using Lost.Shared.Screens;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
#if !ANDROID && !IOS
using Microsoft.Xna.Framework.Input;
#endif
using Microsoft.Xna.Framework.Input.Touch;

namespace Lost.Shared.Level;

public class BaseLevel
{
    private readonly Texture2D _darkness;
    private readonly SpriteFont _font;
    private bool _isFireButtonTouched;
    private bool _isJumpButtonTouched;
    private RectangleArrayHelper _rHelper;
    private HauntedCache _hauntedCache;
    private Direction _bossMovement;

    /// <summary>
    /// Stores the shared game state used by a level.
    /// </summary>
    /// <param name="propertybag">The shared game state, assets and services.</param>
    public BaseLevel(GamePropertyBag propertybag)
    {
        PropertyBag = propertybag;
        _darkness = PropertyBag.Content.DarkLevel;
        _font = PropertyBag.Content.Font;
    }

    public LevelTimer DarknessTimer { get; set; }
    // Objects
    public bool IsLevelDark { get; set; }
    protected Maze Maze { get; set; }
    protected Fog Fog { get; set; }
    protected Ground Ground { get; set; }
    protected Tree Tree { get; set; }
    protected Wizard Wizard { get; set; }
    public LevelGhosts Ghosts { get; set; }

    public LevelType LevelType { get; set; }
    public LevelTimer Timer { get; set; }
    public TimeSpan TotalTime { get; set; }
    public TimeSpan CompletedTime { get; set; }
    public bool HasCompleted { get; set; }
    public int TotalCoinsPickedUp { get; set; }
    public float FireHintSeconds { get; private set; }
    public LostLightQuest LostLights { get; private set; }
    public JumpState Jump => Wizard.Jump;
    public MovementCurse Curse => Wizard.Curse;
    public FireballBoost FireBoost => Wizard.FireBoost;
    public Haunting Haunting { get; private set; }
    public bool IsEscaping { get; private set; }
    public float EscapeSeconds { get; private set; }
    public bool HasCache => _hauntedCache != null;
    public BossBattle Boss { get; private set; }
    public bool CacheOpened => _hauntedCache != null && _hauntedCache.State.HasOpened;
    public RunCoins RunCoins { get; private set; } = new RunCoins();
    public string CacheHint => _hauntedCache?.GetHint(Wizard.Cell.Center);
    public float DangerIntensity => Math.Max(Ghosts.DangerProximity,
        Timer.GetTime().TotalSeconds <= 30 ? 0.3f : 0f);
    public string ExitBearing
    {
        get
        {
            var target = new Vector2((Maze.End.X + 0.5f) * Maze.DefaultHorizontalCellSize,
                (Maze.End.Y + 0.5f) * Maze.DefaultVerticalCellSize);
            var delta = target - PropertyBag.Camera2D.Position;
            var vertical = Math.Abs(delta.Y) > Maze.DefaultVerticalCellSize ? (delta.Y < 0 ? "North" : "South") : "";
            var horizontal = Math.Abs(delta.X) > Maze.DefaultHorizontalCellSize ? (delta.X < 0 ? "West" : "East") : "";
            return "Exit: " + (vertical + " " + horizontal).Trim();
        }
    }

    public LevelItems LevelItemCollection { get; set; }
    // Effects
    protected Lighting Lighting { get; set; }
    protected GamePropertyBag PropertyBag { get; set; }

    protected virtual void Initialize()
    {
        PropertyBag.RunCoins = RunCoins;
        Haunting = new Haunting(LevelType);
        DarknessTimer = new LevelTimer(0);
        _rHelper = new RectangleArrayHelper(Maze.DefaultHorizontalCellSize, Maze.DefaultVerticalCellSize, Maze.HorizontalCells, Maze.VerticalCells);
        Point Tile(Rectangle cell) => new Point(cell.X / Maze.DefaultHorizontalCellSize,
            cell.Y / Maze.DefaultVerticalCellSize);
        var occupied = LevelItemCollection.Items.Select(item => Tile(item.Cell))
            .Concat(Ghosts.Items.Select(ghost => Tile(ghost.Cell))).ToList();
        var boostCell = EncounterPlacement.FindCell(Maze, occupied, 12);
        LevelItemCollection.Items.Add(new UnlimitedFirePickup(PropertyBag, Maze, boostCell));
        occupied.Add(boostCell);
        Ghosts.AddCreatures(occupied, Timer);
        occupied.AddRange(Ghosts.Items.Select(ghost => Tile(ghost.Cell)));
        if (LevelType != LevelType.Level1)
        {
            var cacheCell = EncounterPlacement.FindCell(Maze, occupied, 32);
            var guardianCell = EncounterPlacement.FindGuardianCell(Maze, occupied, cacheCell);
            _hauntedCache = new HauntedCache(PropertyBag, Maze, Timer, cacheCell, guardianCell);
            Lighting.HauntedCache = _hauntedCache;
            occupied.Add(cacheCell);
            occupied.Add(guardianCell);
        }
        LostLights = new LostLightQuest(Maze, occupied);
    }

    /// <summary>
    /// Draws the maze scene, creatures, pickups and lighting for the current frame.
    /// </summary>
    /// <param name="gameTime">Timing information for the current frame.</param>
    public void Draw(GameTime gameTime)
    {
        if (Boss != null)
        {
            BossArena.Draw(PropertyBag, Boss, LevelType, Wizard.HitReaction);
            return;
        }
        // We need to initialize this stuff in this way for lighting effects by rendering 2 render targets
        PropertyBag.GraphicsDevice.SetRenderTarget(PropertyBag.MainRenderTarget);
        PropertyBag.GraphicsDevice.Clear(Color.Black);

        // Draw everything except the lighting effect as normal
        PropertyBag.SpriteBatch.Begin(SpriteSortMode.Deferred, BlendState.AlphaBlend, SamplerState.LinearWrap, DepthStencilState.None, RasterizerState.CullNone, null, PropertyBag.Camera2D.GetViewTransformationMatrix());

        Ground.Draw();
        LevelItemCollection.Draw();
        _hauntedCache?.Draw();
        LostLights.Draw(PropertyBag, Maze);

        Wizard.DrawShadow();
        Ghosts.Draw();
        Tree.Draw();
        Ghosts.DrawBanishment();
        if (Wizard.Jump.IsAirborne && Ghosts.DodgeSeconds > 0)
        {
            var glow = Wizard.Jump.VisualBounds(CharacterVisuals.Bounds(Wizard.Cell));
            glow.Inflate(28, 28);
            PropertyBag.SpriteBatch.Draw(PropertyBag.Content.FireGlow, glow,
                Color.Turquoise * (.24f * Ghosts.DodgeSeconds / .8f));
        }
        Wizard.Draw(gameTime);
        Wizard.DrawFire(gameTime);
        Fog.Draw();
        _hauntedCache?.DrawWarningRune();

        if (IsLevelDark)
        {
            DrawDarkness();
            if (Wizard.HitReaction.IsActive)
            {
                Wizard.Draw(gameTime);
            }
        }

        PropertyBag.SpriteBatch.End();
        PropertyBag.GraphicsDevice.SetRenderTarget(null);
        PropertyBag.ResolutionIndependentRenderer.SetupVirtualScreenViewport();

        // Then switch to lighting effect renderer
        var lightList = LevelItemCollection.Items.OfType<Daylight>().ToList();
        if (!IsLevelDark && LostLights.RevealSeconds <= 0 && !lightList.Any(a => a.IsEnabled))
        {
            Lighting.Draw();
        }
        else
        {
            var camera = PropertyBag.Camera2D;
            var constants = new GameConstants();
            var destination = new Rectangle((int)camera.Position.X - constants.DefaultWidth / 2,
                (int)camera.Position.Y - constants.DefaultHeight / 2,
                constants.DefaultWidth, constants.DefaultHeight);
            PropertyBag.SpriteBatch.Begin(SpriteSortMode.Deferred, BlendState.AlphaBlend, SamplerState.LinearClamp,
                DepthStencilState.None, RasterizerState.CullNone, null, camera.GetViewTransformationMatrix());
            PropertyBag.SpriteBatch.Draw(PropertyBag.MainRenderTarget, destination, Color.White);
            PropertyBag.SpriteBatch.End();
        }
    }

    /// <summary>
    /// Updates the wizard, pickups, creatures, lighting and completion state for the frame.
    /// </summary>
    /// <param name="gameTime">Timing information for the current frame.</param>
    public void Update(GameTime gameTime)
    {
        var elapsed = (float)gameTime.ElapsedGameTime.TotalSeconds;
        if (IsEscaping)
        {
            Boss?.Update(elapsed, Direction.None);
            Wizard.HitReaction.Update(elapsed);
            EscapeSeconds = Math.Max(0, EscapeSeconds - elapsed);
            if (EscapeSeconds == 0)
            {
                PropertyBag.CurrentLevel = this;
                PropertyBag.ScreenType = ScreenType.LevelCompleted;
            }
            return;
        }
        if (Boss != null)
        {
            Wizard.HitReaction.Update(elapsed);
            var oldRunes = Boss.RunesCollected;
            var oldHits = Boss.HitsLanded;
            var oldHitsTaken = Boss.HitsTaken;
            var oldHearts = Boss.HeartsCollected;
            Boss.Update(elapsed, _bossMovement);
            if (Boss.RunesCollected != oldRunes || Boss.HeartsCollected != oldHearts)
            {
                PropertyBag.GameSound.PlayItem1();
            }
            if (Boss.HitsLanded != oldHits)
            {
                PropertyBag.GameSound.PlayRelicAwakening();
            }
            if (Boss.HitsTaken != oldHitsTaken)
            {
                Wizard.HitReaction.Trigger(Boss.PlayerHitDirection);
                PropertyBag.GameSound.PlayBossRoar();
                PropertyBag.Haptics.Play(HapticEvent.GhostContact);
            }
            PropertyBag.GameSound.UpdateMood(gameTime, 1f);
            if (Boss.Result != BossBattleResult.Active)
            {
                HasCompleted = Boss.Result == BossBattleResult.Victory;
                CompletedTime = TotalTime.Subtract(Timer.GetTime());
                if (HasCompleted)
                {
                    PropertyBag.GameSound.PlayLevelCompleted();
                }
                EndRun();
                IsEscaping = true;
                EscapeSeconds = 2f;
            }
            return;
        }
        Haunting.Update(elapsed);
        FireHintSeconds = Math.Max(0, FireHintSeconds - (float)gameTime.ElapsedGameTime.TotalSeconds);
        Wizard.Update(gameTime);
        LostLights.Update(PropertyBag, Maze, gameTime, Wizard.Curse);
        LevelItemCollection.Update(Wizard, Timer, Ghosts, gameTime);
        _hauntedCache?.Update(gameTime, Wizard, Ghosts);
        if (FireBoost.IsActive)
        {
            FireHintSeconds = 0;
        }

        Ghosts.Update(gameTime, Wizard, this);
        if (IsLevelDark && DarknessTimer.TimeUp)
        {
            IsLevelDark = false;
        }

        Ground.Update(gameTime);
        Tree.Update(gameTime);
        Fog.Update(gameTime);
        Lighting.Update();
        PropertyBag.GameSound.UpdateMood(gameTime, DangerIntensity);

        HandleFinish();
    }

    private void HandleFinish()
    {
        var mcr = new Rectangle(Maze.End.X * Maze.DefaultHorizontalCellSize, Maze.End.Y * Maze.DefaultVerticalCellSize, Maze.DefaultHorizontalCellSize, Maze.DefaultVerticalCellSize);
        if (!mcr.Contains(Wizard.Cell.Center))
        {
            return;
        }

        EndRun();
        if (Timer.TimeUp)
        {
            return;
        }
        var health = 4 + Math.Min(2, Math.Max(0, ((int)LevelType - 1) / 3));
        Boss = new BossBattle(health, PropertyBag.UserData.Speed * 60f, Wizard.Jump,
            Math.Clamp((int)LevelType, 1, 10));
        Wizard.HitReaction.Reset();
        PropertyBag.SetCameraPositionToDefault();
        _isFireButtonTouched = false;
        _isJumpButtonTouched = false;
        PropertyBag.GameSound.PlayBossRoar();
    }

    /// <summary>Restarts a defeated guardian while preserving the maze's completed progress.</summary>
    public void RetryBoss()
    {
        if (Boss == null || Boss.Result != BossBattleResult.Defeat)
        {
            throw new InvalidOperationException("There is no defeated guardian to retry.");
        }
        if (PropertyBag.RunCoins != null)
        {
            throw new InvalidOperationException("The previous run's coins must be settled before retrying.");
        }

        Boss = Boss.Retry();
        RunCoins = new RunCoins();
        PropertyBag.RunCoins = RunCoins;
        IsEscaping = false;
        EscapeSeconds = 0;
        _bossMovement = Direction.None;
        _isFireButtonTouched = false;
        _isJumpButtonTouched = false;
        Wizard.HitReaction.Reset();
        PropertyBag.GameSound.Play(LevelType);
        PropertyBag.GameSound.PlayBossRoar();
    }

    /// <summary>
    /// Ends the run as a failure when time expires and opens its results.
    /// </summary>
    public void HandleTimeUp()
    {
        var gs = PropertyBag.GameSound;
        HasCompleted = false;

        gs.StopWalk();
        CompletedTime = TotalTime.Subtract(Timer.GetTime());
        PropertyBag.CurrentLevel = this;
        PropertyBag.ScreenType = ScreenType.LevelCompleted;
    }

    protected void PrepareLevelVariables()
    {
        Wizard = new Wizard(PropertyBag, Maze);
        Ground = new Ground(PropertyBag, Maze, LevelType);
        Tree = new Tree(PropertyBag, Maze, LevelType);
        Fog = new Fog(PropertyBag, Maze);
        Lighting = new Lighting(PropertyBag, Maze, Wizard, Ghosts);
    }

    /// <summary>
    /// Handles movement, firing and jumping from keyboard and touch controls.
    /// </summary>
    /// <param name="control">The movement and ability controls for the current wizard.</param>
    public void HandleGameController(GameControl control)
    {
        if (Boss != null)
        {
            HandleBossController(control);
            return;
        }
        var currentCell = _rHelper.GetRectanglesInViewPort(PropertyBag.Camera2D.Position, Maze.PathCells).FirstOrDefault(a => a.Contains(PropertyBag.Camera2D.Position));
        var touches = TouchPanel.GetState();
        control.UpdateJoystick(touches);
        var direction = control.MovementDirection;
        var fireTouched = false;
        var jumpTouched = false;

#if !ANDROID && !IOS
        if (PropertyBag.Game.IsActive)
        {
            var keyboard = Keyboard.GetState();
            var keyboardDirection = KeyboardControls.Movement(keyboard);
            if (keyboardDirection != Direction.None)
            {
                direction = keyboardDirection;
            }

            fireTouched = control.ReadKeyboardFire(keyboard);
            jumpTouched = KeyboardControls.Jump(keyboard);
        }
#endif
        var moving = HandleMovement(Wizard.Curse.Transform(direction));
        for (var i = 0; i < touches.Count; i++)
        {
            if (touches[i].State != TouchLocationState.Pressed &&
                touches[i].State != TouchLocationState.Moved)
            {
                continue;
            }

            var position = PropertyBag.ResolutionIndependentRenderer.ScaleMouseToScreenCoordinates(touches[i].Position);

            if (!control.IsJoystickTouch(touches[i].Id) && control.FireButtonRectangle.Contains(position))
            {
                fireTouched = true;
            }

            if (!control.IsJoystickTouch(touches[i].Id) && control.JumpButtonRectangle.Contains(position))
            {
                jumpTouched = true;
            }
        }

        if (!moving)
        {
            Wizard.IsMoving = false;
            Fog.Direction = Direction.None;
        }

        if (fireTouched && (!_isFireButtonTouched || FireBoost.IsActive))
        {
            HandleFire();
        }

        if (jumpTouched && !_isJumpButtonTouched && Wizard.Jump.TryStart())
        {
            PropertyBag.Haptics.Play(HapticEvent.Control);
        }

        _isFireButtonTouched = fireTouched;
        _isJumpButtonTouched = jumpTouched;
        control.FireButton = fireTouched ? PropertyBag.Content.FireControlPressed : PropertyBag.Content.FireControl;

        Maze.UpdateVisitedCells(PropertyBag.Camera2D, currentCell);
    }

    private void HandleBossController(GameControl control)
    {
        var touches = TouchPanel.GetState();
        control.UpdateJoystick(touches);
        var direction = control.MovementDirection;
        var fireTouched = false;
        var jumpTouched = false;
#if !ANDROID && !IOS
        if (PropertyBag.Game.IsActive)
        {
            var keyboard = Keyboard.GetState();
            var keyboardDirection = KeyboardControls.Movement(keyboard);
            if (keyboardDirection != Direction.None)
            {
                direction = keyboardDirection;
            }
            fireTouched = control.ReadKeyboardFire(keyboard);
            jumpTouched = KeyboardControls.Jump(keyboard);
        }
#endif
        foreach (var touch in touches)
        {
            if (touch.State != TouchLocationState.Pressed && touch.State != TouchLocationState.Moved)
            {
                continue;
            }
            var position = PropertyBag.ResolutionIndependentRenderer.ScaleMouseToScreenCoordinates(touch.Position);
            if (!control.IsJoystickTouch(touch.Id) && control.FireButtonRectangle.Contains(position))
            {
                fireTouched = true;
            }
            if (!control.IsJoystickTouch(touch.Id) && control.JumpButtonRectangle.Contains(position))
            {
                jumpTouched = true;
            }
        }
        _bossMovement = direction;
        Boss.Face(direction);
        if (fireTouched && !_isFireButtonTouched && Boss.TryFire())
        {
            PropertyBag.GameSound.PlayFireItem();
            PropertyBag.Haptics.Play(HapticEvent.Fire);
        }
        if (jumpTouched && !_isJumpButtonTouched && Boss.Jump.TryStart())
        {
            PropertyBag.Haptics.Play(HapticEvent.Control);
        }
        _isFireButtonTouched = fireTouched;
        _isJumpButtonTouched = jumpTouched;
        control.FireButton = fireTouched ? PropertyBag.Content.FireControlPressed : PropertyBag.Content.FireControl;
        control.EncounterFireballs = Boss.Ammo;
    }

    private void HandleFire()
    {
        if (!FireBoost.IsActive && PropertyBag.UserData.OwnedFlames <= 0)
        {
            FireHintSeconds = 2.5f;
            PropertyBag.Haptics.Play(HapticEvent.Control);
            return;
        }
        if (Wizard.Direction != Direction.None && Wizard.Fire(Wizard.Direction, Ghosts))
        {
            PropertyBag.Haptics.Play(HapticEvent.Fire);
        }
    }

    /// <summary>
    /// Stops the level, darkness and daylight timers and walking audio when leaving a run.
    /// </summary>
    public void EndRun()
    {
        Timer.Stop();
        DarknessTimer.Stop();
        foreach (var light in LevelItemCollection.Items.OfType<Daylight>())
        {
            light.Stop();
        }

        PropertyBag.GameSound.StopWalk();
    }

    private bool HandleMovement(Direction direction)
    {
        var view = PropertyBag.GraphicsDevice.Viewport;
        var cam = PropertyBag.Camera2D;

        // If needs to move and magician does not intersect with a tree
        if (direction == Direction.Left)
        {
            Maze.Move(view, cam, Direction.Right, Wizard.Cell, Tree.CellsToDrawOriginal);
            Fog.Direction = Direction.Right;

            Wizard.Direction = Direction.Left;
        }
        else if (direction == Direction.Right)
        {
            Maze.Move(view, cam, Direction.Left, Wizard.Cell, Tree.CellsToDrawOriginal);
            Fog.Direction = Direction.Left;

            Wizard.Direction = Direction.Right;
        }
        else if (direction == Direction.Up)
        {
            Maze.Move(view, cam, Direction.Up, Wizard.Cell, Tree.CellsToDrawOriginal);
            Fog.Direction = Direction.Up;

            Wizard.Direction = Direction.Up;
        }
        else if (direction == Direction.Down)
        {
            Maze.Move(view, cam, Direction.Down, Wizard.Cell, Tree.CellsToDrawOriginal);
            Fog.Direction = Direction.Down;

            Wizard.Direction = Direction.Down;
        }
        else
        {
            return false;
        }

        Wizard.IsMoving = true;
        return true;
    }

    private void DrawDarkness()
    {
        var c = new GameConstants();
        var r = new Rectangle((int)PropertyBag.Camera2D.Position.X - c.DefaultWidth / 2, (int)PropertyBag.Camera2D.Position.Y - c.DefaultHeight / 2, c.DefaultWidth, c.DefaultHeight);
        PropertyBag.SpriteBatch.Draw(_darkness, r, Color.White);

        const string oops = "Who turned off the light ?!?";
        var scale = new Vector2(2, 2);
        var x = (int)_font.MeasureString(oops).X * (int)scale.X;
        var y = (int)_font.MeasureString(oops).Y * (int)scale.Y;
        var pos = new Vector2((int)PropertyBag.Camera2D.Position.X - x / 2f, (int)PropertyBag.Camera2D.Position.Y - y / 2f);
        PropertyBag.SpriteBatch.DrawString(_font, oops, pos, Color.White, 0.0f, Vector2.Zero, scale, SpriteEffects.None, 0.0f);

        var sec = String.Format("{0} sec", DarknessTimer.GetTime().ToString("ss"));
        x = (int)_font.MeasureString(sec).X * (int)scale.X;
        y = (int)_font.MeasureString(sec).Y * (int)scale.Y;
        pos = new Vector2((int)PropertyBag.Camera2D.Position.X - x / 2f, (int)PropertyBag.Camera2D.Position.Y + y);
        PropertyBag.SpriteBatch.DrawString(_font, sec, pos, Color.White, 0.0f, Vector2.Zero, scale, SpriteEffects.None, 0.0f);
    }

    /// <summary>
    /// Creates the selected numbered or random level, returns null for no selection, and rejects level ten.
    /// </summary>
    /// <param name="level">
    /// The numbered or random level to create, with None giving no level and level ten unimplemented.
    /// </param>
    /// <param name="propertyBag">The shared game state, assets and services.</param>
    /// <returns>The initialized level instance, or null for no selection or an unmapped type.</returns>
    public static BaseLevel CreateInstance(LevelType level, GamePropertyBag propertyBag)
    {
        BaseLevel lvl = null;
        switch (level)
        {
            case LevelType.Level1:
                lvl = new Level1(propertyBag);
                break;
            case LevelType.Level2:
                lvl = new Level2(propertyBag);
                break;
            case LevelType.Level3:
                lvl = new Level3(propertyBag);
                break;
            case LevelType.Level4:
                lvl = new Level4(propertyBag);
                break;
            case LevelType.Level5:
                lvl = new Level5(propertyBag);
                break;
            case LevelType.Level6:
                lvl = new Level6(propertyBag);
                break;
            case LevelType.Level7:
                lvl = new Level7(propertyBag);
                break;
            case LevelType.Level8:
                lvl = new Level8(propertyBag);
                break;
            case LevelType.Level9:
                lvl = new Level9(propertyBag);
                break;
            case LevelType.Level10:
                throw new NotImplementedException("Level not implemented  yet");
            case LevelType.LevelRandom:
                lvl = new LevelRandom(propertyBag);
                break;
            case LevelType.None:
                break;
        }
        return lvl;
    }
}
