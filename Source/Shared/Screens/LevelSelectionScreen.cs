using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Lost.Shared.Helper;
using Lost.Shared.Level;
using Lost.Shared.Storage;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input.Touch;

//using Microsoft.Xna.Framework.GamerServices;

namespace Lost.Shared.Screens;

public class LevelSelectionScreen : BaseScreen, IScreen
{
    private Texture2D _background;
    private Rectangle _backgroundRectangle;
    private List<Tuple<LevelSetting, Texture2D, Rectangle>> _drawables;
    private SpriteFont _font;
    private Texture2D _backButton;
    private Rectangle _backButtonRectangle;
    private float _lockedMessageSeconds;
    public override Rectangle[] KeyboardTargets => _drawables.Select(item => item.Item3)
        .Concat(new[] { _backButtonRectangle }).ToArray();

    /// <summary>
    /// Creates the level selection screen and its controls.
    /// </summary>
    /// <param name="propertyBag">The shared game state, assets and services.</param>
    public LevelSelectionScreen(GamePropertyBag propertyBag) :
        base(propertyBag)
    {
        TouchPanel.EnabledGestures = GestureType.Tap;
        Initialize();
    }

    /// <summary>
    /// Handles level selection input and the screen's message timer.
    /// </summary>
    /// <param name="gameTime">Timing information for the current frame.</param>
    public override void Update(GameTime gameTime)
    {
        base.Update(gameTime);

        _lockedMessageSeconds = Math.Max(0, _lockedMessageSeconds - (float)gameTime.ElapsedGameTime.TotalSeconds);
        CatchGesture();
        HandleTap();
        PropertyBag.Gesture = default(GestureSample);
    }

    /// <summary>
    /// Draws level buttons with their unlock state, stars and saved best times.
    /// </summary>
    /// <param name="gameTime">Timing information for the current frame.</param>
    public override void Draw(GameTime gameTime)
    {
        PropertyBag.SpriteBatch.Begin(SpriteSortMode.Deferred, BlendState.AlphaBlend, SamplerState.LinearClamp, DepthStencilState.None, RasterizerState.CullNone, null, PropertyBag.Camera2D.GetViewTransformationMatrix());

        PropertyBag.SpriteBatch.Draw(_background, _backgroundRectangle, Color.White);

        DrawLevelTiles();

        base.Draw(gameTime);
    }

    private void DrawLevelTiles()
    {
        for (var i = 0; i < _drawables.Count; i++)
        {
            var l = _drawables[i].Item1;
            var t = _drawables[i].Item2;
            var r = _drawables[i].Item3;
            var tint = l.IsAvailable ? Color.White : Color.White * 0.6f;

            if (l.IsAvailable)
            {
                PropertyBag.SpriteBatch.Draw(t, r, Color.White);
                if (_drawables[i].Item1.BestTime != String.Empty)
                {
                    _font = PropertyBag.Content.Font;
                    TimeSpan currentBestTime;
                    TimeSpan.TryParse(_drawables[i].Item1.BestTime, CultureInfo.InvariantCulture, out currentBestTime);
                    var time = currentBestTime != TimeSpan.Zero ? String.Format("{0}:{1}", currentBestTime.ToString("mm"), currentBestTime.ToString("ss")) : "???";
                    UiText.Draw(PropertyBag.SpriteBatch, _font, $"Time: {time}",
                        new Rectangle(r.X + 18, r.Y + 66, r.Width - 36, 27), Color.White, 0.7f, padding: 2);
                }
            }
            else
            {
                PropertyBag.SpriteBatch.Draw(t, r, tint);
            }

            var theme = GetTheme(l.LevelType);
            UiText.Draw(PropertyBag.SpriteBatch, PropertyBag.Content.Font, theme,
                new Rectangle(r.X + 18, r.Y + 40, r.Width - 36, 28), tint, 0.65f, padding: 2);
            var star = PropertyBag.Content.Stars0;
            if (l.AmountOfStars == 1)
            {
                star = PropertyBag.Content.Stars1;
            }
            else if (l.AmountOfStars == 2)
            {
                star = PropertyBag.Content.Stars2;
            }
            else if (l.AmountOfStars == 3)
            {
                star = PropertyBag.Content.Stars3;
            }

            if (l.IsAvailable)
            {
                PropertyBag.SpriteBatch.Draw(star, new Rectangle(r.X + 48, r.Y + 93, (int)((star.Width / 2f) * 0.7), (int)((star.Height / 2f) * 0.7)), Color.White);
            }
            else
            {
                UiText.Draw(PropertyBag.SpriteBatch, PropertyBag.Content.Font, "LOCKED",
                    new Rectangle(r.X + 18, r.Y + 100, r.Width - 36, 30), tint, 0.7f, padding: 2);
            }
        }

        PropertyBag.SpriteBatch.Draw(_backButton, _backButtonRectangle, Color.White);
        if (_lockedMessageSeconds > 0)
        {
            const string message = "Finish the previous maze to unlock this one.";
            var box = new Rectangle(250, 195, 780, 48);
            PropertyBag.SpriteBatch.Draw(PropertyBag.Content.Topbar,
                box, Color.White * 0.9f);
            UiText.Draw(PropertyBag.SpriteBatch, PropertyBag.Content.Font, message, box, Color.Gold);
        }

        PropertyBag.SpriteBatch.End();
    }

    private static string GetTheme(LevelType level)
    {
        switch (level)
        {
            case LevelType.Level1: return "Whispering Woods";
            case LevelType.Level2: return "Old Stone Walls";
            case LevelType.Level3: return "Forgotten Ruins";
            case LevelType.Level4: return "Deep Forest";
            case LevelType.Level5: return "Rocky Hollow";
            case LevelType.Level6: return "Ancient Stones";
            case LevelType.Level7: return "Haunted Ruins";
            case LevelType.Level8: return "Stonewood";
            case LevelType.Level9: return "Midnight Woods";
            default: return "Mysterious Maze";
        }
    }

    /// <summary>
    /// Prepares the level selection controls.
    /// </summary>
    public void Initialize()
    {
        PrepareObjects();
    }

    private void PrepareObjects()
    {
        var levelSettings = PropertyBag.LevelData.LevelSettings.OrderBy(a => a.LevelType).ToList();
        _drawables = new List<Tuple<LevelSetting, Texture2D, Rectangle>>();
        const int startX = 277;
        const int startY = 251;
        const int width = 240;
        const int height = 150;

        var offsetX = 0;
        var offsetY = 0;

        for (var i = 0; i < levelSettings.Count; i++)
        {
            if (i + 1 == 4 || i + 1 == 7)
            {
                offsetY += 168;
            }

            if (i + 1 != 1 && i + 1 != 4 && i + 1 != 7)
            {
                offsetX += 258;
            }
            else
            {
                offsetX = 0;
            }

            _drawables.Add(new Tuple<LevelSetting, Texture2D, Rectangle>(levelSettings[i], PropertyBag.Content.GetLevelTile(PropertyBag, (LevelType)i + 1), new Rectangle(startX + offsetX, startY + offsetY, width, height)));
        }

        _background = PropertyBag.Content.LevelSelectionScreen;
        _backgroundRectangle = new Rectangle(0, 0, GameConstants.DefaultWidth, GameConstants.DefaultHeight);
        _backButton = PropertyBag.Content.BackButton;
        _backButtonRectangle = new Rectangle(20, GameConstants.DefaultHeight - 85, 180, 65);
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
                return;
            }

            var x = _drawables.FirstOrDefault(a => touch.Intersects(a.Item3));
            if (x != null)
            {
                if (x.Item1.IsAvailable)
                {
                    PropertyBag.SetLevel(x.Item1.LevelType);
                }
                else
                {
                    _lockedMessageSeconds = 2.5f;
                }
            }
        }
    }
}
