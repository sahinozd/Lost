using Lost.Shared.Entities;
using Lost.Shared.Helper;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using Microsoft.Xna.Framework.Input.Touch;

namespace Lost.Shared;

public class GameControl : BaseEntity
{
    private readonly VirtualJoystick _joystick = new VirtualJoystick();
    private readonly JumpState _jump;
    private readonly FireballBoost _fireBoost;
    private readonly KeyboardFireInput _keyboardFire = new KeyboardFireInput();

    /// <summary>
    /// Prepares the movement, fire and jump controls using the wizard's ability state.
    /// </summary>
    /// <param name="propertyBag">The shared game state, assets and services.</param>
    /// <param name="jump">The wizard's jump and cooldown state.</param>
    /// <param name="fireBoost">
    /// The boost state used to display free shots, or null for controls without a boost.
    /// </param>
    public GameControl(GamePropertyBag propertyBag, JumpState jump, FireballBoost fireBoost = null)
        : base(propertyBag, null)
    {
        _jump = jump;
        _fireBoost = fireBoost;
        Initialize();
    }

    public Texture2D FireButton { get; set; }
    public Rectangle GamepadRectangle { get; set; }
    public Rectangle FireButtonRectangle { get; set; }
    public Rectangle JumpButtonRectangle { get; private set; }
    public Direction MovementDirection => _joystick.Direction;
    public int? EncounterFireballs { get; set; }
    public bool ReadKeyboardFire(KeyboardState keyboard) => _keyboardFire.Update(keyboard);
    private Rectangle FireButtonDrawRectangle { get; set; }

    /// <summary>
    /// Checks whether the given touch belongs to the joystick.
    /// </summary>
    /// <param name="id">The touch identifier to check against the tracked joystick touch.</param>
    /// <returns>True if the identifier belongs to the tracked joystick touch, otherwise false.</returns>
    public bool IsJoystickTouch(int id) => _joystick.IsTouch(id);

    /// <summary>
    /// Updates the mobile joystick and its haptic feedback, or resets it on desktop.
    /// </summary>
    /// <param name="touches">
    /// The current touch states, including press, movement and release information.
    /// </param>
    public void UpdateJoystick(TouchCollection touches)
    {
#if ANDROID || IOS
        var previous = _joystick.Direction;
        var wasActive = _joystick.IsActive;
        _joystick.Update(touches, GamepadRectangle,
            PropertyBag.ResolutionIndependentRenderer.ScaleMouseToScreenCoordinates);
        if ((!wasActive && _joystick.IsActive) ||
            (_joystick.Direction != Direction.None && _joystick.Direction != previous))
        {
            PropertyBag.Haptics.Play(HapticEvent.Control);
        }
#else
        _joystick.Reset();
#endif
    }

    /// <summary>
    /// Releases the tracked joystick touch and clears movement.
    /// </summary>
    public void ResetJoystick() => _joystick.Reset();

    /// <summary>
    /// Sets the joystick and ability button bounds and loads the fire button texture.
    /// </summary>
    public void Initialize()
    {
        const int size = 300;
        const int buttonSize = 175;
        GamepadRectangle = new Rectangle(50, GameConstants.DefaultHeight - size - 30, size, size);
        FireButton = PropertyBag.Content.FireControl;
        FireButtonRectangle = new Rectangle(GameConstants.DefaultWidth - buttonSize - 30, GameConstants.DefaultHeight - (int)(buttonSize * 1.35) - 30, buttonSize, buttonSize);
        FireButtonDrawRectangle = FireButtonRectangle;
        JumpButtonRectangle = new Rectangle(FireButtonRectangle.X - 185, FireButtonRectangle.Bottom - 160, 160, 160);
    }

    /// <summary>
    /// Draws the ability buttons and their readiness, showing the joystick only on mobile.
    /// </summary>
    public void Draw()
    {
        var origin = PropertyBag.Camera2D.Position - new Vector2(640, 384);
        FireButtonDrawRectangle = new Rectangle((int)origin.X + FireButtonRectangle.X,
            (int)origin.Y + FireButtonRectangle.Y, FireButtonRectangle.Width, FireButtonRectangle.Height);
        PropertyBag.SpriteBatch.Begin(SpriteSortMode.Deferred, BlendState.AlphaBlend, SamplerState.LinearClamp,
            DepthStencilState.None, RasterizerState.CullNone, null, PropertyBag.Camera2D.GetViewTransformationMatrix());
#if !ANDROID && !IOS
        var bounds = new Rectangle((int)origin.X + 280, (int)origin.Y + 710, 720, 48);
        UiChrome.Panel(PropertyBag, bounds, Color.White * 0.9f);
        UiText.Draw(PropertyBag.SpriteBatch, PropertyBag.Content.Font,
            "Arrows / WASD: move   Space / Ctrl: fire   J: jump   Esc: back", bounds, Color.Wheat, 0.75f);
#else
        const int size = 300;
        var gamepadDrawRectangle = new Rectangle((int) PropertyBag.Camera2D.Position.X - GameConstants.DefaultWidth/2 + 50, (int) PropertyBag.Camera2D.Position.Y + GameConstants.DefaultHeight/2 - size - 30, size, size);

        PropertyBag.SpriteBatch.Draw(PropertyBag.Content.JoystickBase, gamepadDrawRectangle, Color.White * 0.65f);
        var center = gamepadDrawRectangle.Center.ToVector2() + _joystick.KnobOffset;
        const int knobSize = 100;
        PropertyBag.SpriteBatch.Draw(PropertyBag.Content.JoystickKnob,
            new Rectangle((int)center.X - knobSize / 2, (int)center.Y - knobSize / 2, knobSize, knobSize),
            Color.White * 0.85f);
#endif
        var practice = PropertyBag.ScreenType == Screens.ScreenType.Tutorial;
        var count = EncounterFireballs ?? PropertyBag.UserData.OwnedFlames;
        var boosted = !EncounterFireballs.HasValue && _fireBoost != null && _fireBoost.IsActive;
        PropertyBag.SpriteBatch.Draw(FireButton, FireButtonDrawRectangle, Color.White * (practice || boosted || count > 0 ? 0.95f : 0.55f));
        var badge = new Rectangle(FireButtonDrawRectangle.X + 12, FireButtonDrawRectangle.Bottom - 42,
            FireButtonDrawRectangle.Width - 24, 42);
        UiChrome.Label(PropertyBag, badge, practice ? "Practice" : boosted
            ? $"FREE {System.Math.Ceiling(_fireBoost.SecondsLeft)}s" : $"Fire x {count}",
            boosted ? Color.Gold : practice || count > 0 ? Color.Wheat : Color.LightGray);
        if (boosted)
        {
            UiChrome.Progress(PropertyBag, new Rectangle(badge.X + 15, badge.Bottom - 7, badge.Width - 30, 3),
                _fireBoost.SecondsLeft / FireballBoost.Duration, Color.Orange);
        }

        var jumpBox = new Rectangle((int)origin.X + JumpButtonRectangle.X,
            (int)origin.Y + JumpButtonRectangle.Y, JumpButtonRectangle.Width, JumpButtonRectangle.Height);
        var ready = _jump.CooldownSeconds <= 0;
        PropertyBag.SpriteBatch.Draw(PropertyBag.Content.JumpControl, jumpBox,
            Color.White * (ready || _jump.IsAirborne ? 0.95f : 0.45f));
        var status = _jump.IsAirborne ? "Airborne" : ready ? "Jump" : $"{_jump.CooldownSeconds:0.0}s";
        var jumpBadge = new Rectangle(jumpBox.X + 8, jumpBox.Bottom - 39, jumpBox.Width - 16, 39);
        UiChrome.Label(PropertyBag, jumpBadge, status,
            _jump.IsAirborne ? Color.LightCyan : ready ? Color.Wheat : Color.LightGray);
        UiChrome.Progress(PropertyBag, new Rectangle(jumpBadge.X + 15, jumpBadge.Bottom - 8,
            jumpBadge.Width - 30, 3), _jump.ReadyFraction, Color.Turquoise);
        PropertyBag.SpriteBatch.End();
    }
}
