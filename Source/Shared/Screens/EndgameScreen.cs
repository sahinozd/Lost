using System;
using System.Collections.Generic;
using Lost.Shared.Entities;
using Lost.Shared.Helper;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using Microsoft.Xna.Framework.Input.Touch;

namespace Lost.Shared.Screens;

/// <summary>A thirty-second, perspective-based ending using the game's painted artwork.</summary>
public sealed class EndgameScreen : BaseScreen, IScreen, IDisposable
{
    private readonly EndgameSequence _sequence = new EndgameSequence();
    private readonly BasicEffect _effect;
    private readonly RenderTarget2D _wizardFrame, _guardianFrame;
    private readonly BlendState _frameBlend;
    private readonly VertexPositionColorTexture[] _vertices = new VertexPositionColorTexture[6];
    private readonly VertexPositionColorTexture[] _floorMesh, _wallMesh;
    private readonly List<MovieSprite> _sprites = new List<MovieSprite>(96);
    private Vector3 _camera, _target, _right;
    private bool _skipReady, _disposed;
    private static readonly Vector3 Guardian = new Vector3(2.3f, 0, -2);
    private static readonly Vector3 Portal = new Vector3(2.7f, 0, -4);
    private readonly record struct MovieSprite(Texture2D Texture, Rectangle Source, Vector3 Center,
        float Width, float Height, Color Tint, float Spin = 0, float Tilt = 1);

    public EndgameScreen(GamePropertyBag bag) : base(bag)
    {
        (_floorMesh, _wallMesh) = BuildMaze();
        _effect = new BasicEffect(bag.GraphicsDevice)
        {
            TextureEnabled = true, VertexColorEnabled = true, FogEnabled = true,
            FogStart = 12, FogEnd = 30
        };
        _wizardFrame = new RenderTarget2D(bag.GraphicsDevice, 256, 256);
        _guardianFrame = new RenderTarget2D(bag.GraphicsDevice, 256, 256);
        _frameBlend = new BlendState
        {
            ColorSourceBlend = Blend.One, ColorDestinationBlend = Blend.One,
            AlphaSourceBlend = Blend.One, AlphaDestinationBlend = Blend.One
        };
        TouchPanel.EnabledGestures = GestureType.Tap;
        while (TouchPanel.IsGestureAvailable) TouchPanel.ReadGesture();
        bag.Gesture = default(GestureSample);
        bag.SetCameraPositionToDefault();
        bag.GameSound.PlayMainScreen();
    }

    /// <summary>Advances the movie and returns to Main automatically or after a deliberate skip.</summary>
    public override void Update(GameTime time)
    {
        if (ShouldReturn()) return;
        var oldAge = _sequence.Age;
        _sequence.Update((float)time.ElapsedGameTime.TotalSeconds);
        if (oldAge < 2.3f && _sequence.Age >= 2.3f) PropertyBag.GameSound.PlayFireItem();
        if (oldAge < 5 && _sequence.Age >= 5) PropertyBag.GameSound.PlayBossRoar();
        if (oldAge < 23 && _sequence.Age >= 23) PropertyBag.GameSound.PlayLevelCompleted();
        var keyboard = Keyboard.GetState();
        var skipDown = PropertyBag.Game.IsActive &&
            (keyboard.IsKeyDown(Keys.Space) || keyboard.IsKeyDown(Keys.Enter));
        if (!skipDown) _skipReady = true;
        var tap = PropertyBag.Gesture.GestureType == GestureType.Tap;
        PropertyBag.Gesture = default(GestureSample);
        while (TouchPanel.IsGestureAvailable)
            tap |= TouchPanel.ReadGesture().GestureType == GestureType.Tap;
        if (_sequence.IsFinished || (_sequence.Age >= 1 && (tap || (skipDown && _skipReady))))
            PropertyBag.ScreenType = ScreenType.Main;
    }

    /// <summary>Renders smoothly blended characters in a lit, fogged perspective scene.</summary>
    public override void Draw(GameTime time)
    {
        var device = PropertyBag.GraphicsDevice;
        var age = _sequence.Age;
        PrepareFrames(age);
        MoveCamera(age);
        DrawBackdrop(age);
        _effect.World = Matrix.Identity;
        _effect.View = Matrix.CreateLookAt(_camera, _target, Vector3.Up);
        _effect.Projection = Matrix.CreatePerspectiveFieldOfView(MathHelper.ToRadians(42), 1280f / 768, .1f, 60);
        _effect.FogColor = Vector3.Lerp(new Vector3(.025f, .035f, .06f), new Vector3(.22f, .2f, .16f), _sequence.Dawn);
        _right = Vector3.Normalize(Vector3.Cross(_target - _camera, Vector3.Up));
        device.BlendState = BlendState.AlphaBlend;
        device.DepthStencilState = DepthStencilState.Default;
        device.RasterizerState = RasterizerState.CullNone;
        device.SamplerStates[0] = SamplerState.LinearClamp;
        var mazeFade = 1 - EndgameSequence.Ease((age - 21) / 2);
        DrawMaze(mazeFade);
        device.DepthStencilState = DepthStencilState.DepthRead;
        _sprites.Clear();
        AddGuardian(age);
        AddPortal(age, mazeFade);
        AddSpirits(age);
        AddWizard(age);
        _sprites.Sort((a, b) => Vector3.DistanceSquared(b.Center, _camera).CompareTo(Vector3.DistanceSquared(a.Center, _camera)));
        foreach (var sprite in _sprites)
        {
            var right = _right * sprite.Width * .5f * sprite.Tilt;
            var up = Vector3.Up * sprite.Height * .5f;
            var sine = (float)Math.Sin(sprite.Spin);
            var cosine = (float)Math.Cos(sprite.Spin);
            var horizontal = right * cosine + up * sine;
            var vertical = up * cosine - right * sine;
            Quad(sprite.Texture, sprite.Source, sprite.Center - horizontal + vertical,
                sprite.Center + horizontal + vertical, sprite.Center - horizontal - vertical,
                sprite.Center + horizontal - vertical, sprite.Tint);
        }
        DrawTitles(age);
    }

    private void PrepareFrames(float age)
    {
        var device = PropertyBag.GraphicsDevice;
        var targets = device.GetRenderTargets();
        var viewport = device.Viewport;
        BlendFrames(PropertyBag.Content.Wizard, _wizardFrame, age is >= 13 and < 21 ? age * 14 : 0);
        BlendFrames(PropertyBag.Content.BossGuardians[8], _guardianFrame, Math.Min(age, 5) * 12);
        device.SetRenderTargets(targets);
        device.Viewport = viewport;
    }

    private void BlendFrames(Texture2D sheet, RenderTarget2D target, float frame)
    {
        var index = (int)frame % 16;
        var next = (index + 1) % 16;
        var blend = frame - (int)frame;
        PropertyBag.GraphicsDevice.SetRenderTarget(target);
        PropertyBag.GraphicsDevice.Clear(Color.Transparent);
        var batch = PropertyBag.SpriteBatch;
        batch.Begin(SpriteSortMode.Deferred, _frameBlend, SamplerState.LinearClamp, DepthStencilState.None, RasterizerState.CullNone);
        // Add weighted premultiplied frames so interpolation does not darken the character.
        batch.Draw(sheet, target.Bounds, new Rectangle(index % 8 * 256, index / 8 * 256, 256, 256), Color.White * (1 - blend));
        batch.Draw(sheet, target.Bounds, new Rectangle(next % 8 * 256, next / 8 * 256, 256, 256), Color.White * blend);
        batch.End();
    }

    private void MoveCamera(float age)
    {
        if (age < 10)
        {
            var move = EndgameSequence.Ease(age / 7);
            _camera = Vector3.Lerp(new Vector3(7, 5.4f, 13), new Vector3(4, 3.8f, 10), move);
            _target = Vector3.Lerp(new Vector3(0, 1.4f, 0), new Vector3(0, 1.6f, -.5f), move);
        }
        else if (age < 21)
        {
            var move = EndgameSequence.Ease((age - 10) / 11);
            _camera = Vector3.Lerp(new Vector3(4, 3.8f, 10), new Vector3(1.4f, 3, 7), move);
            _target = Vector3.Lerp(new Vector3(0, 1.6f, -.5f), new Vector3(2.1f, 1.4f, -3.2f), move);
        }
        else if (age < 23)
        {
            var move = EndgameSequence.Ease((age - 21) / 2);
            _camera = Vector3.Lerp(new Vector3(1.4f, 3, 7), new Vector3(.1f, 2.4f, 5.6f), move);
            _target = Vector3.Lerp(new Vector3(2.1f, 1.4f, -3.2f), new Vector3(0, 1.5f, 0), move);
        }
        else
        {
            _camera = Vector3.Lerp(new Vector3(.1f, 2.4f, 5.6f), new Vector3(-.7f, 2.2f, 5), EndgameSequence.Ease((age - 23) / 7));
            _target = new Vector3(0, 1.5f, 0);
        }
    }

    private void BeginOverlay() => PropertyBag.SpriteBatch.Begin(SpriteSortMode.Deferred, BlendState.AlphaBlend,
        SamplerState.LinearClamp, DepthStencilState.None, RasterizerState.CullNone, null,
        PropertyBag.Camera2D.GetViewTransformationMatrix());

    private void DrawBackdrop(float age)
    {
        var batch = PropertyBag.SpriteBatch;
        var c = PropertyBag.Content;
        var dawn = _sequence.Dawn;
        BeginOverlay();
        batch.Draw(c.UiPixel, new Rectangle(0, 0, 1280, 768), new Color(8, 10, 20));
        var crop = new Rectangle(0, c.MainScreen.Height / 4, c.MainScreen.Width, c.MainScreen.Height * 3 / 4);
        batch.Draw(c.MainScreen, new Rectangle(-60 + (int)(_camera.X * 5), -30, 1400, 840), crop,
            Color.Lerp(new Color(100, 120, 150), Color.White, dawn));
        batch.Draw(c.FireGlow, new Rectangle(500, -100, 900, 1050), Color.Wheat * (dawn * .55f));
        for (var i = 0; i < 7; i++)
            batch.Draw(c.UiPixel, new Vector2(970 + i * 37, 80), null, Color.Wheat * (dawn * .035f),
                .3f + i * .07f + (float)Math.Sin(age * .15f) * .02f, Vector2.Zero,
                new Vector2(18 + i % 3 * 12, 1000), SpriteEffects.None, 0);
        batch.End();
        PropertyBag.GraphicsDevice.Clear(ClearOptions.DepthBuffer, Color.Black, 1, 0);
    }

    private void DrawMaze(float opacity)
    {
        if (opacity <= 0) return;
        var c = PropertyBag.Content;
        _effect.Alpha = opacity;
        _effect.DiffuseColor = Vector3.Lerp(Vector3.One, new Vector3(1.2f, 1.14f, .98f), _sequence.Dawn);
        DrawMesh(c.Ground, _floorMesh);
        DrawMesh(c.Wall, _wallMesh);
        _effect.Alpha = 1;
        _effect.DiffuseColor = Vector3.One;
    }

    private void DrawMesh(Texture2D texture, VertexPositionColorTexture[] vertices)
    {
        _effect.Texture = texture;
        foreach (var pass in _effect.CurrentTechnique.Passes)
        {
            pass.Apply();
            PropertyBag.GraphicsDevice.DrawUserPrimitives(PrimitiveType.TriangleList, vertices, 0, vertices.Length / 3);
        }
    }

    private static (VertexPositionColorTexture[], VertexPositionColorTexture[]) BuildMaze()
    {
        var floors = new List<VertexPositionColorTexture>(800);
        var walls = new List<VertexPositionColorTexture>(2400);
        var floor = new Color(140, 140, 165);
        var top = new Color(165, 172, 185);
        var side = new Color(94, 103, 122);
        const float height = 1.2f;
        for (var z = -5; z < 6; z++)
            for (var x = -6; x < 6; x++)
            {
                MeshQuad(floors, new Vector3(x, 0, z), new Vector3(x + 1, 0, z),
                    new Vector3(x, 0, z + 1), new Vector3(x + 1, 0, z + 1), floor);
                if (x is -6 or 5 || z == -5 || (z == 5 && Math.Abs(x) > 2) ||
                    (Math.Abs(x) == 4 && z is -2 or 1))
                {
                    MeshQuad(walls, new Vector3(x, height, z), new Vector3(x + 1, height, z),
                        new Vector3(x, height, z + 1), new Vector3(x + 1, height, z + 1), top);
                    MeshQuad(walls, new Vector3(x, height, z + 1), new Vector3(x + 1, height, z + 1),
                        new Vector3(x, 0, z + 1), new Vector3(x + 1, 0, z + 1), side);
                    MeshQuad(walls, new Vector3(x + 1, height, z), new Vector3(x, height, z),
                        new Vector3(x + 1, 0, z), new Vector3(x, 0, z), side);
                    MeshQuad(walls, new Vector3(x, height, z), new Vector3(x, height, z + 1),
                        new Vector3(x, 0, z), new Vector3(x, 0, z + 1), side * .8f);
                    MeshQuad(walls, new Vector3(x + 1, height, z + 1), new Vector3(x + 1, height, z),
                        new Vector3(x + 1, 0, z + 1), new Vector3(x + 1, 0, z), side);
                }
            }
        return (floors.ToArray(), walls.ToArray());
    }

    private static void MeshQuad(List<VertexPositionColorTexture> mesh, Vector3 topLeft, Vector3 topRight,
        Vector3 bottomLeft, Vector3 bottomRight, Color tint)
    {
        var a = new VertexPositionColorTexture(topLeft, tint, Vector2.Zero);
        var b = new VertexPositionColorTexture(topRight, tint, Vector2.UnitX);
        var c = new VertexPositionColorTexture(bottomLeft, tint, Vector2.UnitY);
        var d = new VertexPositionColorTexture(bottomRight, tint, Vector2.One);
        mesh.Add(a); mesh.Add(b); mesh.Add(c);
        mesh.Add(b); mesh.Add(d); mesh.Add(c);
    }

    private void AddGuardian(float age)
    {
        var c = PropertyBag.Content;
        var defeat = _sequence.BossDefeat;
        if (age < 5)
            Sprite(_guardianFrame, Guardian + Vector3.Up * 1.6f, 3.2f, 3.2f, Color.White);
        else if (defeat < 1)
        {
            Sprite(c.FireGlow, Guardian + Vector3.Up * 1.7f, 5 + defeat * 4, 5 + defeat * 4, Color.MediumPurple * ((1 - defeat) * .55f));
            for (var i = 0; i < 16; i++)
            {
                var offset = new Vector3((i % 4 - 1.5f) * .8f, (1.5f - i / 4) * .8f, 0);
                var outward = Vector3.Normalize(new Vector3(offset.X, offset.Y, i % 2 == 0 ? .7f : -.7f));
                var position = Guardian + Vector3.Up * 1.6f + offset + outward * defeat * 2.7f -
                    Vector3.Up * (defeat * defeat * 1.5f);
                _sprites.Add(new MovieSprite(_guardianFrame, new Rectangle(i % 4 * 64, i / 4 * 64, 64, 64),
                    position, .8f, .8f, Color.Lerp(Color.White, Color.Gold, defeat) * (1 - defeat),
                    defeat * (i % 2 == 0 ? 3 : -3), (float)Math.Cos(defeat * (2 + i % 3))));
            }
        }
        if (age is >= 2.3f and < 5.4f)
        {
            var progress = Math.Clamp((age - 2.3f) / 2.7f, 0, 1);
            var start = new Vector3(-2.3f, 1.7f, 2);
            var position = Vector3.Lerp(start, Guardian + Vector3.Up * 1.7f, progress);
            var frame = age < 5 ? (int)(age * 28) % 11 : Math.Clamp(11 + (int)((age - 5) * 12), 11, 15);
            var fade = age < 5 ? 1 : 1 - Math.Clamp((age - 5) / .4f, 0, 1);
            _sprites.Add(new MovieSprite(c.Fireball, new Rectangle(frame * 128, 0, 128, 128), position, 1, 1, Color.White * fade));
            Sprite(c.FireGlow, position, 1.7f, 1.7f, Color.OrangeRed * (.6f * fade));
            for (var i = 1; i < 6 && age < 5; i++)
                Sprite(c.FireGlow, position - Vector3.Normalize(Guardian - start) * (i * .15f), .35f, .35f, Color.Gold * (.35f - i * .045f));
        }
    }

    private void AddPortal(float age, float opacity)
    {
        if (age < 9 || opacity <= 0) return;
        var c = PropertyBag.Content;
        opacity *= EndgameSequence.Ease((age - 9) / 2);
        var center = Portal + Vector3.Up * 1.8f;
        Sprite(c.FireGlow, center, 4.4f, 5.4f, Color.Aquamarine * (.55f * opacity));
        for (var i = 0; i < 40; i++)
        {
            var angle = i * MathHelper.TwoPi / 40 + age * .25f;
            var position = center + new Vector3((float)Math.Cos(angle) * 1.25f, (float)Math.Sin(angle) * 1.8f, 0);
            Sprite(c.FireGlow, position, .4f, .4f, Color.Aquamarine * (.5f * opacity));
            Sprite(c.PickupSparkle, position, .17f, .17f, Color.Wheat * opacity);
        }
    }

    private void AddSpirits(float age)
    {
        if (age < 9 || age >= 23) return;
        var c = PropertyBag.Content;
        for (var i = 0; i < 3; i++)
        {
            var progress = EndgameSequence.Ease((age - 9.5f - i * .6f) / 9);
            var position = Vector3.Lerp(Guardian + new Vector3(-1 + i * .8f, 1.2f + i * .35f, .8f),
                Portal + Vector3.Up * 1.8f, progress);
            position.Y += (float)Math.Sin(age * 2 + i * 2) * .12f;
            var opacity = EndgameSequence.Ease((age - 9) / 2) * (1 - progress);
            Sprite(c.FireGlow, position, 1.4f, 1.4f, Color.Aquamarine * (.3f * opacity));
            Sprite(c.RescueSpirit, position, .9f, .9f, Color.White * opacity);
        }
    }

    private void AddWizard(float age)
    {
        var escape = _sequence.Escape;
        var ground = age < 23 ? Vector3.Lerp(new Vector3(-2.7f, 0, 2), Portal, escape) : Vector3.Zero;
        var opacity = age < 23 ? 1 - EndgameSequence.Ease((age - 20) / 1.5f) : EndgameSequence.Ease((age - 23) / 1);
        var size = age < 23 ? 2.7f : 2.45f;
        Sprite(_wizardFrame, ground + Vector3.Up * (size * .5f), size, size, Color.White * opacity);
        if (opacity > 0)
        {
            var glow = PropertyBag.Content.FireGlow;
            Quad(glow, glow.Bounds, ground + new Vector3(-.8f, .015f, -.45f), ground + new Vector3(.8f, .015f, -.45f),
                ground + new Vector3(-.8f, .015f, .45f), ground + new Vector3(.8f, .015f, .45f), Color.Black * (.6f * opacity));
        }
    }

    private void Sprite(Texture2D texture, Vector3 center, float width, float height, Color tint) =>
        _sprites.Add(new MovieSprite(texture, texture.Bounds, center, width, height, tint));

    private void Quad(Texture2D texture, Rectangle source, Vector3 topLeft, Vector3 topRight,
        Vector3 bottomLeft, Vector3 bottomRight, Color tint)
    {
        var uv0 = new Vector2(source.Left / (float)texture.Width, source.Top / (float)texture.Height);
        var uv1 = new Vector2(source.Right / (float)texture.Width, source.Bottom / (float)texture.Height);
        _vertices[0] = new VertexPositionColorTexture(topLeft, tint, uv0);
        _vertices[1] = new VertexPositionColorTexture(topRight, tint, new Vector2(uv1.X, uv0.Y));
        _vertices[2] = new VertexPositionColorTexture(bottomLeft, tint, new Vector2(uv0.X, uv1.Y));
        _vertices[3] = _vertices[1];
        _vertices[4] = new VertexPositionColorTexture(bottomRight, tint, uv1);
        _vertices[5] = _vertices[2];
        _effect.Texture = texture;
        foreach (var pass in _effect.CurrentTechnique.Passes)
        {
            pass.Apply();
            PropertyBag.GraphicsDevice.DrawUserPrimitives(PrimitiveType.TriangleList, _vertices, 0, 2);
        }
    }

    private void DrawTitles(float age)
    {
        var batch = PropertyBag.SpriteBatch;
        var c = PropertyBag.Content;
        BeginOverlay();
        if (_sequence.Dawn > 0)
        {
            var cropHeight = c.MainScreen.Height * 3 / 4;
            DrawFoliage(new Rectangle(-150 + (int)(_camera.X * 25), 70, 370, 640),
                new Rectangle(0, c.MainScreen.Height / 4, c.MainScreen.Width / 5, cropHeight), true);
            DrawFoliage(new Rectangle(1100 + (int)(_camera.X * 35), 70, 370, 640),
                new Rectangle(c.MainScreen.Width * 4 / 5, c.MainScreen.Height / 4, c.MainScreen.Width / 5, cropHeight), false);
        }
        batch.Draw(c.UiPixel, new Rectangle(0, 0, 1280, 95), Color.Black * .9f);
        batch.Draw(c.UiPixel, new Rectangle(0, 650, 1280, 118), Color.Black * .9f);
        var title = _sequence.Stage switch
        {
            EndgameStage.LastGuardian => "THE LAST GUARDIAN FALLS",
            EndgameStage.Escape => "BEYOND THE MAZES",
            _ => "NO LONGER LOST"
        };
        var caption = age < 5 ? "One last spell. One last guardian."
            : age < 10 ? "The Dread Oracle falls. The spell binding the mazes begins to break."
            : age < 17 ? "The freed spirits show the magician the way out of their dark world."
            : age < 23 ? "He leaves the world of mazes behind."
            : "At last, you have found your way home.";
        var titleAge = _sequence.Stage == EndgameStage.LastGuardian ? age : _sequence.Stage == EndgameStage.Escape ? age - 10 : age - 23;
        var textOpacity = EndgameSequence.Ease(titleAge / .8f);
        UiText.Draw(batch, c.FontBig, title, new Rectangle(120, 20, 1040, 60), Color.Wheat * textOpacity, .8f);
        UiText.Draw(batch, c.Font, caption, new Rectangle(100, 666, 1080, 44), Color.AntiqueWhite, .8f);
        if (age >= 1)
        {
#if ANDROID || IOS
            const string skip = "Tap to skip";
#else
            const string skip = "Tap / Space / Enter to skip";
#endif
            UiText.Draw(batch, c.Font, skip, new Rectangle(440, 719, 400, 30), Color.LightSlateGray, .55f, padding: 2);
        }
        batch.Draw(c.UiPixel, new Rectangle(0, 0, 1280, 768), Color.Black * (1 - _sequence.Opacity));
        batch.End();
    }

    private void DrawFoliage(Rectangle destination, Rectangle source, bool left)
    {
        const int strips = 32;
        for (var i = 0; i < strips; i++)
        {
            var x0 = destination.X + i * destination.Width / strips;
            var x1 = destination.X + (i + 1) * destination.Width / strips;
            var sx0 = source.X + i * source.Width / strips;
            var sx1 = source.X + (i + 1) * source.Width / strips;
            var edge = (i + .5f) / strips;
            var opacity = EndgameSequence.Ease(left ? 1 - edge : edge) * _sequence.Dawn * .55f;
            PropertyBag.SpriteBatch.Draw(PropertyBag.Content.MainScreen,
                new Rectangle(x0, destination.Y, x1 - x0, destination.Height),
                new Rectangle(sx0, source.Y, sx1 - sx0, source.Height), Color.White * opacity);
        }
    }

    /// <summary>Releases the movie's private interpolation targets and perspective effect.</summary>
    public void Dispose()
    {
        if (_disposed) return;
        _disposed = true;
        _effect.Dispose();
        _wizardFrame.Dispose();
        _guardianFrame.Dispose();
        _frameBlend.Dispose();
    }
}
