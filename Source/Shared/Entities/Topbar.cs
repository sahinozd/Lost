using System;
using System.Linq;
using Lost.Shared.Entities.Items;
using Lost.Shared.Helper;
using Lost.Shared.Level;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Lost.Shared.Entities;

public class Topbar : BaseEntity
{
    private readonly BaseLevel _level;

    /// <summary>
    /// Connects the gameplay information bar to the current level and shared game state.
    /// </summary>
    /// <param name="bag">The shared game state, assets and services.</param>
    /// <param name="level">
    /// The current run whose counters and ability state appear in the information bar.
    /// </param>
    public Topbar(GamePropertyBag bag, BaseLevel level) : base(bag, null)
    {
        _level = level;
    }

    /// <summary>
    /// Draws the gameplay information cards, including coins, fireballs, time, spirits and creatures.
    /// </summary>
    public void Draw()
    {
        var batch = PropertyBag.SpriteBatch;
        var origin = PropertyBag.Camera2D.Position - new Vector2(640, 384);
        batch.Begin(SpriteSortMode.Deferred, BlendState.AlphaBlend, SamplerState.LinearClamp,
            DepthStencilState.None, RasterizerState.CullNone, null, PropertyBag.Camera2D.GetViewTransformationMatrix());
        var data = PropertyBag.UserData;
        Card(22, 230, "BANK / RUN", $"{data.Coins} / {_level.RunCoins.Pending}", PropertyBag.Content.Coin, Color.Wheat);
        Card(264, 200, _level.FireBoost.IsActive ? "UNLIMITED FIRE" : "FIREBALLS",
            _level.FireBoost.IsActive ? $"{Math.Ceiling(_level.FireBoost.SecondsLeft)}s" : data.OwnedFlames.ToString(),
            _level.FireBoost.IsActive ? PropertyBag.Content.UnlimitedFire : PropertyBag.Content.Flame, Color.Orange);
        var seconds = _level.Timer.GetTime().TotalSeconds;
        var timeColor = seconds <= 20 ? Color.Salmon : seconds <= 60 ? Color.Gold : Color.Wheat;
        Card(476, 270, "TIME LEFT", _level.Timer.GetTimeString(), PropertyBag.Content.ExtraTimeTen, timeColor);
        UiChrome.Progress(PropertyBag, new Rectangle((int)origin.X + 496, (int)origin.Y + 78, 230, 3),
            (float)(seconds / _level.TotalTime.TotalSeconds), timeColor);
        Card(758, 240, "SPIRITS RESCUED", $"{_level.LostLights.Collected} / {_level.LostLights.Total}",
            PropertyBag.Content.RescueSpirit, Color.Aquamarine);
        Card(1010, 248, "CREATURES LEFT", _level.Ghosts.Items.Count.ToString(),
            PropertyBag.Content.WhiteGhost, Color.Lavender, new Rectangle(0, 0, 256, 256));

        var lightSeconds = _level.LevelItemCollection.Items.OfType<Daylight>().Where(light => light.IsEnabled)
            .Sum(light => light.GetTime());
        if (_level.FireBoost.IsActive)
        {
            UiChrome.Label(PropertyBag, new Rectangle((int)origin.X + 400, (int)origin.Y + 238, 480, 42),
                "UNLIMITED FIREBALLS - hold Fire to unleash!", Color.Gold, .7f);
        }

        if (lightSeconds > 0 || _level.LostLights.RevealSeconds > 0)
        {
            var reveal = Math.Max(lightSeconds, (int)Math.Ceiling(_level.LostLights.RevealSeconds));
            UiChrome.Label(PropertyBag, new Rectangle((int)origin.X + 470, (int)origin.Y + 150, 340, 42),
                $"Paths revealed: {reveal}s  |  {_level.ExitBearing}", Color.Aquamarine, 0.65f);
        }
        batch.End();

        void Card(int x, int width, string label, string value, Texture2D icon, Color accent, Rectangle? source = null)
        {
            var box = new Rectangle((int)origin.X + x, (int)origin.Y + 14, width, 76);
            UiChrome.Panel(PropertyBag, box, Color.White);
            batch.Draw(icon, new Rectangle(box.X + 14, box.Y + 15, 46, 46), source, Color.White);
            UiText.Draw(batch, PropertyBag.Content.Font, label,
                new Rectangle(box.X + 70, box.Y + 6, box.Width - 82, 25), accent, 0.5f, false, 2);
            UiText.Draw(batch, PropertyBag.Content.FontBig, value,
                new Rectangle(box.X + 70, box.Y + 29, box.Width - 82, 38), Color.AntiqueWhite, 0.6f, false, 2);
        }
    }
}
