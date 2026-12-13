using Lost.Shared.Entities;
using Lost.Shared.Entities.Characters;
using Lost.Shared.Helper;
using Lost.Shared.Storage;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
#if !ANDROID && !IOS
using Microsoft.Xna.Framework.Input;
#endif
using Microsoft.Xna.Framework.Input.Touch;

namespace Lost.Shared.Screens;

public class TutorialScreen : BaseScreen, IScreen
{
    private readonly GameControl _control;
    private Rectangle _exit = new Rectangle(20, 20, 170, 65);
    private Rectangle _start = new Rectangle(1030, 20, 220, 65);
    private Vector2 _wizard = new Vector2(510, 390);
    private readonly Rectangle _coin = new Rectangle(760, 390, 100, 100);
    private int _step;
    private bool _fireTouched;
    private bool _fireActive;
    private float _fireTime;
    private float _visualAge;
    private float _walkTime;
    private bool _walking;
    private Vector2 _firePosition;
    private Vector2 _ghostPosition;
    private readonly JumpState _jump = new JumpState();
    private bool _jumpTouched;
    public override Rectangle[] KeyboardTargets => _step == 2 ? new[] { _start, _exit }
        : System.Array.Empty<Rectangle>();

    /// <summary>
    /// Creates the practice controls and enables tap input for the tutorial.
    /// </summary>
    /// <param name="propertyBag">The shared game state, assets and services.</param>
    public TutorialScreen(GamePropertyBag propertyBag) : base(propertyBag)
    {
        TouchPanel.EnabledGestures = GestureType.Tap;
        _control = new GameControl(propertyBag, _jump);
    }

    /// <summary>
    /// Provides the initialization hook, tutorial setup happens in the constructor.
    /// </summary>
    public void Initialize() { }

    /// <summary>
    /// Updates tutorial movement, jumps, firing, practice encounters and completion choices.
    /// </summary>
    /// <param name="gameTime">Timing information for the current frame.</param>
    public override void Update(GameTime gameTime)
    {
        if (ShouldReturn())
        {
            return;
        }

        var keyboardGesture = PropertyBag.Gesture;
        PropertyBag.Gesture = default(GestureSample);
        if (HandleMenuGesture(keyboardGesture))
        {
            return;
        }

        while (TouchPanel.IsGestureAvailable)
        {
            var gesture = TouchPanel.ReadGesture();
            if (HandleMenuGesture(gesture))
            {
                return;
            }
        }

        var fire = false;
        var jump = false;
        var elapsed = (float)gameTime.ElapsedGameTime.TotalSeconds;
        _visualAge += elapsed;
        _walking = false;
        _jump.Update(elapsed);
        var touches = TouchPanel.GetState();
        if (_step == 0)
        {
            _control.UpdateJoystick(touches);
            var direction = _control.MovementDirection;
#if !ANDROID && !IOS
            if (PropertyBag.Game.IsActive)
            {
                var keyboardDirection = KeyboardControls.Movement(Keyboard.GetState());
                if (keyboardDirection != Direction.None)
                {
                    direction = keyboardDirection;
                }
            }
#endif
            Move(direction, gameTime);
            _walking = direction != Direction.None;
            if (_walking)
            {
                _walkTime += elapsed;
            }
        }
        else
        {
            _control.ResetJoystick();
        }
#if !ANDROID && !IOS
        if (PropertyBag.Game.IsActive)
        {
            fire = KeyboardControls.Fire(Keyboard.GetState());
            jump = KeyboardControls.Jump(Keyboard.GetState());
        }
#endif
        for (var i = 0; i < touches.Count; i++)
        {
            if (touches[i].State != TouchLocationState.Pressed && touches[i].State != TouchLocationState.Moved)
            {
                continue;
            }

            var position = PropertyBag.ResolutionIndependentRenderer.ScaleMouseToScreenCoordinates(touches[i].Position);
            if (!_control.IsJoystickTouch(touches[i].Id) && _control.FireButtonRectangle.Contains(position))
            {
                fire = true;
            }

            if (!_control.IsJoystickTouch(touches[i].Id) && _control.JumpButtonRectangle.Contains(position))
            {
                jump = true;
            }
        }
        if (jump && !_jumpTouched && _jump.TryStart())
        {
            PropertyBag.Haptics.Play(HapticEvent.Control);
        }

        _jumpTouched = jump;

        if (_step == 0 && new Rectangle((int)_wizard.X, (int)_wizard.Y, 100, 100).Intersects(_coin))
        {
            _step = 1;
            _ghostPosition = new Vector2(850, _wizard.Y);
            PropertyBag.GameSound.PlayCoin();
        }
        if (_step == 1 && fire && !_fireTouched && !_fireActive)
        {
            _firePosition = _wizard + new Vector2(70, 50);
            _fireTime = 0f;
            _fireActive = true;
            PropertyBag.Haptics.Play(HapticEvent.Fire);
            PropertyBag.GameSound.PlayFireItem();
        }
        if (_fireActive)
        {
            _fireTime += elapsed;
            var target = _ghostPosition + new Vector2(50, 50);
            var delta = target - _firePosition;
            var distance = 400f * elapsed;
            if (delta.LengthSquared() <= distance * distance)
            {
                _fireActive = false;
                _step = 2;
                PropertyBag.GameSound.PlayGhostDisappear();
            }
            else
            {
                _firePosition += Vector2.Normalize(delta) * distance;
            }
        }
        _fireTouched = fire;
        _control.FireButton = fire ? PropertyBag.Content.FireControlPressed : PropertyBag.Content.FireControl;
    }

    private bool HandleMenuGesture(GestureSample gesture)
    {
        if (gesture.GestureType != GestureType.Tap)
        {
            return false;
        }

        var position = PropertyBag.ResolutionIndependentRenderer.ScaleMouseToScreenCoordinates(gesture.Position);
        if (_exit.Contains(position))
        {
            ReturnToMain(true);
            return true;
        }
        if (_step == 2 && _start.Contains(position))
        {
            StartLevel();
            return true;
        }
        return false;
    }

    private void Move(Direction direction, GameTime gameTime)
    {
        var distance = (float)gameTime.ElapsedGameTime.TotalSeconds * 240f;
        if (direction == Direction.Left)
        {
            _wizard.X -= distance;
        }
        else if (direction == Direction.Right)
        {
            _wizard.X += distance;
        }
        else if (direction == Direction.Up)
        {
            _wizard.Y -= distance;
        }
        else if (direction == Direction.Down)
        {
            _wizard.Y += distance;
        }
        _wizard.X = MathHelper.Clamp(_wizard.X, 365, 900);
        _wizard.Y = MathHelper.Clamp(_wizard.Y, 285, 570);
    }

    private void StartLevel()
    {
        var userData = PropertyBag.UserData;
        if (TutorialRewards.ClaimStarterMagic(userData))
        {
            PropertyBag.UserData = userData;
        }

        PropertyBag.SetLevel(Level.LevelType.Level1);
    }

    /// <summary>
    /// Draws the tutorial scene, instructions and practice controls.
    /// </summary>
    /// <param name="gameTime">Timing information for the current frame.</param>
    public override void Draw(GameTime gameTime)
    {
        var batch = PropertyBag.SpriteBatch;
        var content = PropertyBag.Content;
        batch.Begin(SpriteSortMode.Deferred, BlendState.AlphaBlend, SamplerState.LinearClamp,
            DepthStencilState.None, RasterizerState.CullNone, null, PropertyBag.Camera2D.GetViewTransformationMatrix());
        batch.Draw(content.TutorialScreen, new Rectangle(0, 0, 1280, 768), Color.White);
        UiChrome.Panel(PropertyBag, new Rectangle(220, 130, 840, 155), Color.White);
        var instruction = _step == 0 ?
#if !ANDROID && !IOS
            "Use arrows or WASD to collect the coin.\nRelease to stop. J jumps over ghosts." :
            _step == 1 ? "Press Space to shoot a fireball.\nFireballs banish ghosts and break ordinary walls." :
#else
            "Drag the joystick to collect the coin.\nRelease to stop. Jump dodges ghosts, not walls." :
            _step == 1 ? "Tap Fire to shoot a fireball.\nFireballs banish ghosts and break ordinary walls." :
#endif
            (PropertyBag.UserData.StarterMagicClaimed
                ? "Practice complete! Your starter reward was already claimed.\nRescue spirits: +1 fireball each, all three +25 coins.\nJump avoids curses. Chain banishments for bonus coins."
                : "Well done! You earned a starter fireball.\nRescue spirits: +1 fireball each, all three +25 coins.\nJump avoids curses. Chain banishments for bonus coins.");
        UiText.Draw(batch, content.Font, instruction, new Rectangle(245, 145, 790, 125), Color.White,
            centered: false, padding: 16);
        batch.Draw(content.BackButton, _exit, Color.White);
        if (_step == 2)
        {
            batch.Draw(content.TutorialStartButton, _start, Color.White);
        }

        for (var x = 340; x < 940; x += 120)
        {
            batch.Draw(content.Ground, new Rectangle(x, 380, 120, 120), Color.White);
        }

        if (_step == 0)
        {
            batch.Draw(content.Coin, _coin, Color.White);
        }

        if (_step == 1)
        {
            var ghostFrame = (int)(_visualAge / .055f) % 16;
            batch.Draw(content.WhiteGhost, new Rectangle((int)_ghostPosition.X, (int)_ghostPosition.Y, 100, 100),
                new Rectangle(ghostFrame % 8 * 256, ghostFrame / 8 * 256, 256, 256), Color.White);
        }
        var wizardBounds = _jump.VisualBounds(new Rectangle((int)_wizard.X, (int)_wizard.Y, 100, 100));
        var wizardFrame = _walking ? (int)(_walkTime / .04f) % 16 : 0;
        batch.Draw(content.Wizard, wizardBounds,
            new Rectangle(wizardFrame % 8 * 256, wizardFrame / 8 * 256, 256, 256), Color.White);
        Wizard.DrawStaffFlame(batch, content.Fireball,
            new Vector2(wizardBounds.Center.X, wizardBounds.Bottom),
            new Vector2(wizardBounds.Width / 256f, wizardBounds.Height / 256f), 0f, _visualAge);

        if (_fireActive)
        {
            FireballVisual.Draw(batch, content.Fireball, content.FireGlow, _firePosition,
                _ghostPosition + new Vector2(50, 50) - _firePosition, 72f, _fireTime, 0, false);
        }
        batch.End();
        _control.Draw();
    }
}
