using System;
using System.Globalization;
using System.Linq;
using Lost.Shared.Entities;
using Lost.Shared.Entities.Items;
using Lost.Shared.Helper;
using Lost.Shared.Level;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input.Touch;
//using Microsoft.Xna.Framework.GamerServices;

namespace Lost.Shared.Screens;

public class LevelCompletedScreen : BaseScreen, IScreen
{
    private Texture2D _background;
    private Rectangle _backgroundRectangle;
    private Texture2D _retryButton;
    private Rectangle _retryButtonRectangle;
    private Texture2D _mainButton;
    private Rectangle _mainButtonRectangle;
    private Texture2D _nextButton;
    private Rectangle _nextButtonRectangle;
    private Texture2D _stars;
    private Rectangle _starsRectangle;
    private Texture2D _record;
    private Rectangle _recordRectangle;

    private bool _starsFinished;
    private bool _newRecordPlayed;
    private int _starsFrameCounter;
    private int _earnedStars;
    private const int ClearBonus = 15;
    public override Rectangle[] KeyboardTargets =>
        _hasCompleted && _currentLevel.LevelType != LevelType.Level9 && _currentLevel.LevelType != LevelType.LevelRandom
            ? new[] { _nextButtonRectangle, _retryButtonRectangle, _mainButtonRectangle }
            : new[] { _retryButtonRectangle, _mainButtonRectangle };

    private readonly BaseLevel _currentLevel;
    private readonly bool _hasCompleted;
    private readonly SpriteFont _fontBig;

    /// <summary>
    /// Creates the results screen for the finished level.
    /// </summary>
    /// <param name="propertyBag">The shared game state, assets and services.</param>
    /// <param name="currentLevel">The finished run whose results will be shown.</param>
    public LevelCompletedScreen(GamePropertyBag propertyBag, BaseLevel currentLevel) :
        base(propertyBag)
    {
        TouchPanel.EnabledGestures = GestureType.Tap;

        _currentLevel = currentLevel;
        _hasCompleted = currentLevel.HasCompleted;
        _fontBig = PropertyBag.Content.FontBig;
        _stars = PropertyBag.Content.Stars0;

        Initialize();
    }

    /// <summary>
    /// Prepares the result controls and star rewards and switches to the menu music.
    /// </summary>
    public void Initialize()
    {
        PrepareObjects();
        PropertyBag.GameSound.PlayMainScreen();
        PropertyBag.GameSound.UpdateSoundVolume(PropertyBag.UserData);

        DetermineAmountofStars();
    }

    /// <summary>
    /// Animates the result stars and handles navigation button input.
    /// </summary>
    /// <param name="gameTime">Timing information for the current frame.</param>
    public override void Update(GameTime gameTime)
    {
        UpdateStarFrames();

        base.Update(gameTime);

        CatchGesture();
        HandleTap();

        PropertyBag.Gesture = default(GestureSample);
    }


    /// <summary>
    /// Draws the level results, star goals, record information and navigation buttons.
    /// </summary>
    /// <param name="gameTime">Timing information for the current frame.</param>
    public override void Draw(GameTime gameTime)
    {
        PropertyBag.SpriteBatch.Begin(SpriteSortMode.Deferred, BlendState.AlphaBlend, SamplerState.LinearClamp, DepthStencilState.None, RasterizerState.CullNone, null, PropertyBag.Camera2D.GetViewTransformationMatrix());
        PropertyBag.SpriteBatch.Draw(_background, _backgroundRectangle, Color.White);

        DrawText();
        DrawStarGoals();
        DrawButtons();
        DrawStars();
        DrawIsHighScore();

        PropertyBag.SpriteBatch.End();

        base.Draw(gameTime);
    }

    private void DrawIsHighScore()
    {
        if (_hasCompleted && _starsFinished)
        {
            var levelData = PropertyBag.LevelData;
            var setting = levelData.LevelSettings.FirstOrDefault(a => a.LevelType == _currentLevel.LevelType);
            if (setting == null)
            {
                return;
            }

            TimeSpan currentBestTime;
            TimeSpan.TryParse(setting.BestTime, CultureInfo.InvariantCulture, out currentBestTime);
            if (currentBestTime == TimeSpan.Zero || currentBestTime >= _currentLevel.CompletedTime)
            {
                PropertyBag.SpriteBatch.Draw(_record, _recordRectangle, Color.White);
                if (!_newRecordPlayed)
                {
                    PropertyBag.GameSound.PlayNewRecord();
                    _newRecordPlayed = true;
                }
                setting.BestTime = _currentLevel.CompletedTime.ToString();
                PropertyBag.LevelData = levelData;
            }
        }
    }

    private void DrawStars()
    {
        _starsRectangle = new Rectangle(403, 292, 474, 142);
        PropertyBag.SpriteBatch.Draw(_stars, _starsRectangle, Color.White);
    }

    private void DrawButtons()
    {
        PropertyBag.SpriteBatch.Draw(_retryButton, _retryButtonRectangle, Color.White);
        PropertyBag.SpriteBatch.Draw(_mainButton, _mainButtonRectangle, Color.White);
        if (_hasCompleted)
        {
            if (_currentLevel.LevelType != LevelType.Level9 && _currentLevel.LevelType != LevelType.LevelRandom)
            {
                PropertyBag.SpriteBatch.Draw(_nextButton, _nextButtonRectangle, Color.White);
            }
        }
    }

    private void DrawText()
    {
        var time = _hasCompleted ? $"Time: {_currentLevel.CompletedTime:mm\\:ss}" : "Time up!";
        UiText.Draw(PropertyBag.SpriteBatch, _fontBig, time, new Rectangle(340, 448, 600, 70), Color.White);
        var coins = _currentLevel.LevelItemCollection.Items.Count(a => a is Coin && a.IsRemoved) * new GameConstants().CoinValue;
        coins += _currentLevel.LevelItemCollection.Items.OfType<Diamond>().Sum(d => d.AwardedCoins);
        coins += _currentLevel.Ghosts.Streak.Coins;
        if (_currentLevel.LostLights.IsComplete)
        {
            coins += LostLightQuest.CompletionCoins;
        }

        UiText.Draw(PropertyBag.SpriteBatch, _fontBig, $"Coins collected: {coins}",
            new Rectangle(300, 520, 680, 75), Color.White);
        var reward = _hasCompleted ? $"Clear bonus: +{ClearBonus}  |  " : "";
        reward += $"Spirits rescued: {_currentLevel.LostLights.Collected}/{_currentLevel.LostLights.Total}";
        UiText.Draw(PropertyBag.SpriteBatch, PropertyBag.Content.Font, reward,
            new Rectangle(300, 603, 680, 46), Color.Gold, 0.85f);
    }

    private void DrawStarGoals()
    {
        if (!_hasCompleted)
        {
            return;
        }

        const string message = "Stars: exit, finish in half the time, defeat every creature";
        UiText.Draw(PropertyBag.SpriteBatch, PropertyBag.Content.Font, message,
            new Rectangle(280, 243, 720, 45), Color.Gold, 0.85f);
    }

    private void UpdateStarFrames()
    {
        // it must take 20 frames per star
        if (_starsFrameCounter < 180)
        {
            var content = PropertyBag.Content;
            if (_starsFrameCounter <= 30 && _earnedStars >= 0)
            {
                _stars = content.Stars0;
            }
            else if (_starsFrameCounter > 30 && _starsFrameCounter <= 60 && _earnedStars >= 1)
            {
                _stars = content.Stars1;
            }
            else if (_starsFrameCounter > 60 && _starsFrameCounter <= 120 && _earnedStars >= 2)
            {
                _stars = content.Stars2;
            }
            else if (_earnedStars >= 3)
            {
                _stars = content.Stars3;
            }

            _starsFrameCounter++;
        }
        else
        {
            _starsFinished = true;
        }
    }

    private void DetermineAmountofStars()
    {
        if (!_hasCompleted)
        {
            PropertyBag.GameSound.PlayLevelFailed();
            return;
        }

        var userData = PropertyBag.UserData;
        userData.Coins += ClearBonus;
        PropertyBag.UserData = userData;
        _earnedStars = CalculateStars(_currentLevel.TotalTime, _currentLevel.CompletedTime,
            _currentLevel.Ghosts.Items.Count);

        var levelData = PropertyBag.LevelData;
        var currentLevelSetting = levelData.LevelSettings.FirstOrDefault(a => a.LevelType == _currentLevel.LevelType);
        var currentIndex = levelData.LevelSettings.IndexOf(currentLevelSetting);

        if (currentLevelSetting != null)
        {
            currentLevelSetting.IsCompleted = currentLevelSetting.IsCompleted ? currentLevelSetting.IsCompleted : _currentLevel.HasCompleted;
            currentLevelSetting.AmountOfStars = currentLevelSetting.AmountOfStars > _earnedStars ? currentLevelSetting.AmountOfStars : _earnedStars;
            var nextLevelSetting = levelData.LevelSettings.Skip(currentIndex + 1).FirstOrDefault();
            if (nextLevelSetting != null)
            {
                nextLevelSetting.IsAvailable = true;
            }

            PropertyBag.LevelData = levelData;
        }

        if (_hasCompleted)
        {
            PropertyBag.GameSound.PlayStars();
        }
    }

    /// <summary>
    /// Calculates a base star, a half time completion star and a star for clearing every creature.
    /// </summary>
    /// <param name="allowed">The total time allowed for the level.</param>
    /// <param name="elapsed">The time spent completing the level.</param>
    /// <param name="remainingGhosts">The number of creatures still remaining when the run ended.</param>
    /// <returns>One to three stars, based on the time and remaining creature goals.</returns>
    public static int CalculateStars(TimeSpan allowed, TimeSpan elapsed, int remainingGhosts)
    {
        return 1 + (elapsed <= TimeSpan.FromTicks(allowed.Ticks / 2) ? 1 : 0) +
            (remainingGhosts == 0 ? 1 : 0);
    }

    private void PrepareObjects()
    {
        _background = _hasCompleted ? PropertyBag.Content.LevelCompletedScreen : PropertyBag.Content.LevelFailedScreen;
        _backgroundRectangle = new Rectangle(0, 0, GameConstants.DefaultWidth, GameConstants.DefaultHeight);

        // Buttons
        const int width = 160;
        const int height = 65;
        const int xOffset = 264;
        const int startX = 314; //GameConstants.DefaultWidth / 2 - width / 2;
        const int startY = 668; //GameConstants.DefaultHeight / 3;

        _retryButton = PropertyBag.Content.RetryButton;
        _retryButtonRectangle = new Rectangle(startX, startY, width, height);

        _mainButton = PropertyBag.Content.MainButton;
        _mainButtonRectangle = new Rectangle(startX + xOffset, startY, width, height);

        _nextButton = PropertyBag.Content.NextButton;
        _nextButtonRectangle = new Rectangle(startX + (2 * xOffset), startY, width, height);

        _record = PropertyBag.Content.NewRecord;
        _recordRectangle = new Rectangle(760, 400, 190, 140);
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
            if (touch.Intersects(_retryButtonRectangle))
            {
                PropertyBag.SetLevel(_currentLevel.LevelType);
                PropertyBag.ScreenType = ScreenType.Game;
            }
            else if (touch.Intersects(_mainButtonRectangle))
            {
                PropertyBag.ScreenType = ScreenType.Main;
            }
            else if (touch.Intersects(_nextButtonRectangle) && _hasCompleted)
            {
                if (_currentLevel.LevelType == LevelType.Level9 || _currentLevel.LevelType == LevelType.LevelRandom)
                {
                    return;
                }

                PropertyBag.SetLevel(_currentLevel.LevelType + 1);
                PropertyBag.ScreenType = ScreenType.Game;
            }
        }
    }
}
