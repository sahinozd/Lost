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
    public GameScreen(GamePropertyBag bag, LevelType level) : base(bag)
    {
        TouchPanel.EnabledGestures = GestureType.Tap;
        _level = BaseLevel.CreateInstance(level, bag);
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

        _level.HandleGameController(_control, time);
        _level.Update(time);
    }

    /// <summary>
    /// Draws the level, information bar, controls, warnings and reward messages.
    /// </summary>
    /// <param name="time">Timing information for the current frame.</param>
    public override void Draw(GameTime time)
    {
        _level.Draw(time);
        _topbar.Draw();
        _control.Draw();
        var batch = PropertyBag.SpriteBatch;
        var origin = PropertyBag.Camera2D.Position - new Vector2(640, 384);
        batch.Begin(SpriteSortMode.Deferred, BlendState.AlphaBlend, SamplerState.LinearClamp,
            DepthStencilState.None, RasterizerState.CullNone, null, PropertyBag.Camera2D.GetViewTransformationMatrix());
        var quest = _level.LostLights;
        var objective = quest.IsComplete ? "All spirits rescued! Now find the glowing exit."
            : "Optional: rescue 3 friendly spirits. Each gives 1 fireball.";
        UiChrome.Label(PropertyBag, Box(22, 98, 620, 44), objective, Color.Wheat, 0.7f);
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
            PropertyBag.CurrentLevel = null;
            return true;
        }
        if (_level.Timer.TimeUp)
        {
            _level.EndRun();
            _level.HandleTimeUp();
            return true;
        }
        return false;
    }
}
