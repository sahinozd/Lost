using System;
using Lost.Shared.Entities;
using Lost.Shared.Helper;
using Lost.Shared.Level;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input.Touch;

namespace Lost.Shared.Screens;

public class GameScreen : BaseScreen, IScreen
{
    private readonly BaseLevel _level;
    private GameControl _control;
    private Topbar _topbar;

    /// <summary>
    /// Creates the selected level and prepares its gameplay screen.
    /// </summary>
    /// <param name="bag">The shared game state, assets and services.</param>
    /// <param name="level">The numbered or random level to open in this gameplay screen.</param>
    public GameScreen(GamePropertyBag bag, LevelType level) : this(bag, BaseLevel.CreateInstance(level, bag))
    {
    }

    public GameScreen(GamePropertyBag bag, BaseLevel level) : base(bag)
    {
        TouchPanel.EnabledGestures = GestureType.Tap;
        _level = level ?? throw new ArgumentNullException(nameof(level));
        Initialize();
    }

    /// <summary>
    /// Handles gameplay input and updates the level unless navigation ends the run.
    /// </summary>
    /// <param name="time">Timing information for the current frame.</param>
    public override void Update(GameTime time)
    {
        if (ShouldReturn())
        {
            return;
        }

        if (!_level.IsEscaping)
        {
            _level.HandleGameController(_control);
        }
        _level.Update(time);
    }

    /// <summary>
    /// Draws the level, information bar, controls, warnings and reward messages.
    /// </summary>
    /// <param name="time">Timing information for the current frame.</param>
    public override void Draw(GameTime time)
    {
        _level.Draw(time);
        if (_level.Boss != null)
        {
            _control.EncounterFireballs = _level.Boss.Ammo;
            _control.Draw();
            return;
        }
        DrawAtmosphere(time);
        _topbar.Draw();
        _control.Draw();
        var batch = PropertyBag.SpriteBatch;
        var origin = PropertyBag.Camera2D.Position - new Vector2(640, 384);
        batch.Begin(SpriteSortMode.Deferred, BlendState.AlphaBlend, SamplerState.LinearClamp,
            DepthStencilState.None, RasterizerState.CullNone, null, PropertyBag.Camera2D.GetViewTransformationMatrix());
        var quest = _level.LostLights;
        var objective = quest.IsComplete ? "All spirits rescued! Now find the glowing exit."
            : "Optional: rescue 3 friendly spirits. Each gives 1 fireball.";
        if (_level.Haunting.Elapsed < 6)
        {
            objective = _level.Haunting.Name + "  |  " + _level.Haunting.Description;
        }
        else if (_level.Haunting.ApparitionSeconds > 0)
        {
            objective = "A distant shadow flickers, then fades...";
        }
        var cacheHint = _level.CacheHint;
        UiChrome.Label(PropertyBag, Box(22, 98, 620, 44), cacheHint ?? objective,
            cacheHint == null ? Color.Wheat : Color.Salmon, 0.7f);
        if (_level.Ghosts.NearbyWarning != null)
        {
            UiChrome.Label(PropertyBag, Box(754, 98, 504, 44), _level.Ghosts.NearbyWarning, Color.Gold, 0.65f);
        }

        if (_level.Curse.IsActive)
        {
            var box = Box(848, 152, 410, 62);
            UiChrome.Label(PropertyBag, box,
                $"MOVEMENT REVERSED  {Math.Ceiling(_level.Curse.SecondsLeft)}s\nRescue a spirit to cleanse the curse",
                Color.Aquamarine, 0.65f);
            UiChrome.Progress(PropertyBag, new Rectangle(box.X + 18, box.Bottom - 9, box.Width - 36, 3),
                _level.Curse.SecondsLeft / 4f, Color.Turquoise);
        }
        if (_level.Ghosts.Streak.Count > 0)
        {
            UiChrome.Label(PropertyBag, Box(22, 152, 365, 42),
                $"Banish chain x{_level.Ghosts.Streak.Count}  |  {Math.Ceiling(_level.Ghosts.Streak.SecondsLeft)}s to chain again",
                Color.Orange, 0.7f);
        }

        string message = null;
        if (_level.FireHintSeconds > 0)
        {
            message = "No fireballs left - rescue a spirit or find a flame / fire potion.";
        }
        else if (quest.MessageSeconds > 0)
        {
            message = quest.Message;
        }
        else if (_level.Ghosts.CombatMessageSeconds > 0)
        {
            message = _level.Ghosts.CombatMessage;
        }
        else if (_level.LevelItemCollection.BonusMessageSeconds > 0)
        {
            message = $"Brave treasure grab! +{DangerRules.DiamondBonus} coins";
        }

        if (message != null)
        {
            UiChrome.Label(PropertyBag, Box(360, 610, 505, 66), message, Color.Wheat, 0.85f);
        }

        batch.End();

        Rectangle Box(int x, int y, int width, int height) =>
            new Rectangle((int)origin.X + x, (int)origin.Y + y, width, height);
    }

    private void DrawAtmosphere(GameTime time)
    {
        var batch = PropertyBag.SpriteBatch;
        var pixel = PropertyBag.Content.UiPixel;
        var origin = PropertyBag.Camera2D.Position - new Vector2(640, 384);
        var age = (float)time.TotalGameTime.TotalSeconds;
        var danger = _level.DangerIntensity;
        batch.Begin(SpriteSortMode.Deferred, BlendState.AlphaBlend, SamplerState.LinearClamp,
            DepthStencilState.None, RasterizerState.CullNone, null, PropertyBag.Camera2D.GetViewTransformationMatrix());
        for (var band = 0; band < 9; band++)
        {
            var inset = band * 8;
            var tint = Color.Lerp(new Color(11, 17, 32), new Color(78, 20, 31), danger);
            var opacity = (9 - band) / 9f * (.08f + danger * .09f);
            batch.Draw(pixel, new Rectangle((int)origin.X + inset, (int)origin.Y, 8, 768), tint * opacity);
            batch.Draw(pixel, new Rectangle((int)origin.X + 1272 - inset, (int)origin.Y, 8, 768), tint * opacity);
            batch.Draw(pixel, new Rectangle((int)origin.X, (int)origin.Y + inset, 1280, 8), tint * opacity);
            batch.Draw(pixel, new Rectangle((int)origin.X, (int)origin.Y + 760 - inset, 1280, 8), tint * opacity);
        }
        for (var i = 0; i < 22; i++)
        {
            var x = ((i * 173f - origin.X * .12f + age * (2 + i % 3)) % 1280 + 1280) % 1280;
            var y = ((i * 97f - origin.Y * .12f - age * (3 + i % 4)) % 768 + 768) % 768;
            var opacity = .07f + (float)Math.Sin(age * .8f + i) * .025f;
            var tint = i % 3 == 0 ? Color.Wheat : Color.LightSteelBlue;
            tint = Color.Lerp(tint, _level.Haunting.Color, .7f);
            batch.Draw(PropertyBag.Content.FireGlow,
                new Rectangle((int)(origin.X + x) - 10, (int)(origin.Y + y) - 10, 20, 20), tint * opacity);
        }
        for (var i = 0; i < 4; i++)
        {
            var x = i % 2 == 0 ? 75 : 1205;
            var y = 230 + i * 95 + (int)(Math.Sin(age * .45f + i * 2) * 35);
            var size = 100 + i * 18;
            var opacity = .09f + .035f * (float)Math.Sin(age * .7f + i);
            batch.Draw(PropertyBag.Content.FireGlow,
                new Rectangle((int)origin.X + x - size / 2, (int)origin.Y + y - size / 2, size, size),
                _level.Haunting.Color * opacity);
        }
        var sighting = _level.Haunting.ApparitionSeconds;
        if (sighting > 0)
        {
            var alpha = Math.Min(1f, Math.Min((3f - sighting) * 2f, sighting * 2f)) * .45f;
            var phantom = new Rectangle((int)origin.X + 1000, (int)origin.Y + 205, 100, 100);
            batch.Draw(PropertyBag.Content.WhiteGhost, phantom, new Rectangle(0, 0, 256, 256),
                _level.Haunting.Color * alpha);
        }
        if (_level.IsEscaping)
        {
            var progress = 1f - _level.EscapeSeconds / 1.5f;
            var glow = new Rectangle((int)origin.X + 490, (int)origin.Y + 234, 300, 300);
            batch.Draw(PropertyBag.Content.FireGlow, glow, Color.Gold * (progress * .5f));
            batch.Draw(PropertyBag.Content.EscapedHeading,
                new Rectangle((int)origin.X + 390, (int)origin.Y + 260, 500, 90), Color.White * progress);
        }
        batch.End();
    }

    /// <summary>
    /// Creates the level's information bar and ability controls.
    /// </summary>
    public void Initialize()
    {
        _topbar = new Topbar(PropertyBag, _level);
        _control = new GameControl(PropertyBag, _level.Jump, _level.FireBoost);
    }

    protected override bool ShouldReturn()
    {
        if (base.ShouldReturn())
        {
            _level.EndRun();
            _level.RunCoins.Settle(PropertyBag.UserData, false);
            PropertyBag.RunCoins = null;
            PropertyBag.CurrentLevel = null;
            return true;
        }
        if (!_level.IsEscaping && _level.Boss == null && _level.Timer.TimeUp)
        {
            _level.EndRun();
            _level.HandleTimeUp();
            return true;
        }
        return false;
    }
}
