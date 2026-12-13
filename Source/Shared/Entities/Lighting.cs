using Lost.Shared.Entities.Characters;
using Lost.Shared.Entities.Items;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Lost.Shared.Entities;

public class Lighting : BaseEntity
{
    public HauntedCache HauntedCache { get; set; }
    private readonly LevelGhosts _ghosts;
    private readonly Wizard _wizard;
    private Texture2D _ambientSquare;
    private float _currentFormat;
    private bool _headingDown = true;
    private float _initialFormat;
    private Effect _lightingEffect;
    private Texture2D _lightmask;

    /// <summary>
    /// Prepares the lighting effect for the wizard, maze and creatures.
    /// </summary>
    /// <param name="propertyBag">The shared game state, assets and services.</param>
    /// <param name="maze">The maze whose cells, positions and bounds are used.</param>
    /// <param name="wizard">The wizard whose position and gameplay state are checked.</param>
    /// <param name="ghosts">The level's creature collection.</param>
    public Lighting(GamePropertyBag propertyBag, Maze maze, Wizard wizard, LevelGhosts ghosts)
        : base(propertyBag, maze)
    {
        _wizard = wizard;
        _ghosts = ghosts;
        Initialize();
    }


    private void Initialize()
    {
        _initialFormat = PropertyBag.UserData.VisibilityRadius;

        _currentFormat = _initialFormat;
        _ambientSquare = PropertyBag.Content.AmbientSquare;
        _lightmask = PropertyBag.Content.Lightmask;
        _lightingEffect = PropertyBag.Content.LightingEffect;
    }

    /// <summary>
    /// Builds the light mask and combines it with the rendered scene.
    /// </summary>
    public void Draw()
    {
        // Draw light mask texture first and clear graphicsdevice
        DrawLightMask();
        PropertyBag.ResolutionIndependentRenderer.SetupVirtualScreenViewport();
        PropertyBag.GraphicsDevice.Clear(Color.Black);

        // Apply the shader
        PropertyBag.SpriteBatch.Begin(SpriteSortMode.Immediate, BlendState.AlphaBlend, SamplerState.LinearWrap, DepthStencilState.None, RasterizerState.CullNone, null, PropertyBag.Camera2D.GetViewTransformationMatrix());
        _lightingEffect.Parameters["lightMask"].SetValue(PropertyBag.LightingRenderTarget);
        _lightingEffect.CurrentTechnique.Passes[0].Apply();
        //PropertyBag.GraphicsDevice.RasterizerState = RasterizerState.CullNone;
        //PropertyBag.GraphicsDevice.SamplerStates[0] = SamplerState.LinearWrap;

        var lightingRectangle = new Rectangle((int)PropertyBag.Camera2D.Position.X - GameConstants.DefaultWidth / 2, (int)PropertyBag.Camera2D.Position.Y - GameConstants.DefaultHeight / 2, GameConstants.DefaultWidth, GameConstants.DefaultHeight);

        PropertyBag.SpriteBatch.Draw(PropertyBag.MainRenderTarget, lightingRectangle, Color.White);
        PropertyBag.SpriteBatch.End();
    }

    private void DrawLightMask()
    {
        // First set the current target to lighting render target
        PropertyBag.GraphicsDevice.SetRenderTarget(PropertyBag.LightingRenderTarget);
        PropertyBag.GraphicsDevice.Clear(Color.Black);

        DrawAmbient();

        PropertyBag.SpriteBatch.Begin(SpriteSortMode.Immediate, BlendState.Additive, SamplerState.LinearWrap, DepthStencilState.None, RasterizerState.CullNone, null, PropertyBag.Camera2D.GetViewTransformationMatrix());
        // Draw out lightmaskposition, currently this is center of screen, but should be player position

        var wizardRectangle = new Rectangle(_wizard.Cell.X - (int)_currentFormat / 2 + Maze.DefaultHorizontalCellSize / 2, _wizard.Cell.Y - (int)_currentFormat / 2 + Maze.DefaultVerticalCellSize / 2, (int)_currentFormat, (int)_currentFormat);
        PropertyBag.SpriteBatch.Draw(_lightmask, wizardRectangle, Color.White);

        // Draw fireballs
        if (_wizard.Fireball != null && _wizard.Fireball.Count > 0)
        {
            foreach (var fb in _wizard.Fireball)
            {
                if (!fb.IsAnimationFinished && fb.Cell != new Rectangle(0, 0, 0, 0))
                {
                    var cell = new Rectangle(
                        (fb.Cell.Center.X - GameConstants.MinGameVisibilityRadius / 4),
                        (fb.Cell.Center.Y - GameConstants.MinGameVisibilityRadius / 4),
                        GameConstants.MinGameVisibilityRadius / 2, GameConstants.MinGameVisibilityRadius / 2);
                    PropertyBag.SpriteBatch.Draw(_lightmask, cell, Color.White);
                }
            }
        }

        foreach (var ghost in _ghosts.Items)
        {
            var cell = new Rectangle(
                (ghost.Cell.Center.X - GameConstants.MinGameVisibilityRadius / 2),
                (ghost.Cell.Center.Y - GameConstants.MinGameVisibilityRadius / 2),
                GameConstants.MinGameVisibilityRadius, GameConstants.MinGameVisibilityRadius);
            PropertyBag.SpriteBatch.Draw(_lightmask, cell, Color.White);
        }

        if (HauntedCache != null && HauntedCache.State.HasOpened && !HauntedCache.State.HasAwakened)
        {
            PropertyBag.SpriteBatch.Draw(_lightmask, HauntedCache.Rune, Color.White * .85f);
        }

        // Set rendertarget back to null
        PropertyBag.SpriteBatch.End();
        PropertyBag.GraphicsDevice.SetRenderTarget(null);
    }

    private void DrawAmbient()
    {
        // Create a Black Background
        PropertyBag.SpriteBatch.Begin(SpriteSortMode.Deferred, BlendState.AlphaBlend, SamplerState.LinearWrap, DepthStencilState.None, RasterizerState.CullNone, null, PropertyBag.Camera2D.GetViewTransformationMatrix());
        PropertyBag.SpriteBatch.Draw(_ambientSquare,
            new Rectangle((int)PropertyBag.Camera2D.Position.X - GameConstants.DefaultWidth / 2, (int)PropertyBag.Camera2D.Position.Y - GameConstants.DefaultHeight / 2, 1280, 768),
            Color.White * PropertyBag.UserData.Ambient);
        PropertyBag.SpriteBatch.End();
    }

    /// <summary>
    /// Updates the light's subtle pulsing effect.
    /// </summary>
    public void Update()
    {
        GiveShallowLightEffect();
    }

    private void GiveShallowLightEffect()
    {
        // Make the light act like flame
        if (_currentFormat > _initialFormat * 0.85 && _headingDown)
        {
            _currentFormat -= 2;
            _headingDown = true;
        }
        else if (_currentFormat <= _initialFormat)
        {
            _currentFormat += 2;
            _headingDown = _currentFormat >= _initialFormat;
        }
    }
}
