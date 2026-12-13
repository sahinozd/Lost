using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Lost.Shared.Helper.ResolutionIndependentRenderer;

public class ResolutionIndependentRenderer
{
    private readonly Game _game;
    private Viewport _viewport;
    private float _ratioX;
    private float _ratioY;
    private float _scale;
    private Vector2 _virtualMousePosition;

    public Color BackgroundColor = Color.Black;

    /// <summary>
    /// Connects the virtual resolution renderer to the game.
    /// </summary>
    /// <param name="game">The game whose graphics device and viewport are used.</param>
    public ResolutionIndependentRenderer(Game game)
    {
        _game = game;
        VirtualWidth = 768;
        VirtualHeight = 1280;

        ScreenWidth = 1024;
        ScreenHeight = 768;
    }

    public int VirtualHeight;

    public int VirtualWidth;

    public int ScreenWidth;
    public int ScreenHeight;

    /// <summary>
    /// Sets up the virtual viewport and refreshes its scaling ratios.
    /// </summary>
    public void Initialize()
    {
        SetupVirtualScreenViewport();

        _ratioX = (float)_viewport.Width / VirtualWidth;
        _ratioY = (float)_viewport.Height / VirtualHeight;

        _dirtyMatrix = true;
    }

    /// <summary>
    /// Sets the viewport to the full physical screen.
    /// </summary>
    public void SetupFullViewport()
    {
        var vp = new Viewport();
        vp.X = vp.Y = 0;
        vp.Width = ScreenWidth;
        vp.Height = ScreenHeight;
        _game.GraphicsDevice.Viewport = vp;
        _dirtyMatrix = true;
    }

    /// <summary>
    /// Clears the full screen and restores the viewport used to draw the virtual screen.
    /// </summary>
    public void BeginDraw()
    {
        // Start by reseting viewport to (0,0,1,1)
        SetupFullViewport();
        // Clear to Black
        _game.GraphicsDevice.Clear(BackgroundColor);
        // Calculate Proper Viewport according to Aspect Ratio
        SetupVirtualScreenViewport();
        // and clear that
        // This way we are gonna have black bars if aspect ratio requires it and
        // the clear color on the rest
    }

    public bool RenderingToScreenIsFinished;
    private static Matrix _scaleMatrix;
    private bool _dirtyMatrix = true;

    /// <summary>
    /// Returns the cached virtual screen scaling matrix, rebuilding it when needed.
    /// </summary>
    /// <returns>The matrix that scales the virtual screen for drawing.</returns>
    public Matrix GetTransformationMatrix()
    {
        if (_dirtyMatrix)
        {
            RecreateScaleMatrix();
        }

        return _scaleMatrix;
    }

    private void RecreateScaleMatrix()
    {
        //Matrix.CreateScale((float)ScreenWidth / VirtualWidth, (float)ScreenWidth / VirtualWidth, 1f, out _scaleMatrix);
        //_dirtyMatrix = false;

        Matrix.CreateScale(_scale, _scale, 1f, out _scaleMatrix);
        _dirtyMatrix = false;

    }

    /// <summary>
    /// Converts a physical pointer position to virtual screen coordinates, accounting for letterboxing.
    /// </summary>
    /// <param name="screenPosition">The pointer position in physical screen pixels.</param>
    /// <returns>The equivalent pointer position in virtual screen coordinates.</returns>
    public Vector2 ScaleMouseToScreenCoordinates(Vector2 screenPosition)
    {
        var realX = screenPosition.X - _viewport.X;
        var realY = screenPosition.Y - _viewport.Y;

        _virtualMousePosition.X = realX / _ratioX;
        _virtualMousePosition.Y = realY / _ratioY;

        return _virtualMousePosition;
    }

    /// <summary>
    /// Converts a horizontal screen distance to virtual units using the current scale.
    /// </summary>
    /// <param name="pos">The horizontal distance in physical screen pixels.</param>
    /// <returns>The equivalent horizontal distance in virtual screen units.</returns>
    public float ScalePosToScreen(float pos)
    {
        return pos / _ratioX;
    }

    /// <summary>
    /// Converts a virtual position to physical screen coordinates, including the viewport offset.
    /// </summary>
    /// <param name="virtualPosition">The position in the game's virtual screen coordinates.</param>
    /// <returns>The equivalent position in physical screen pixels.</returns>
    public Vector2 VirtualToScreenCoordinates(Vector2 virtualPosition)
    {
        return new Vector2(virtualPosition.X * _ratioX + _viewport.X,
            virtualPosition.Y * _ratioY + _viewport.Y);
    }

    /// <summary>
    /// Fits and centers the virtual viewport inside the physical screen.
    /// </summary>
    public void SetupVirtualScreenViewport()
    {
        //var targetAspectRatio = VirtualWidth / (float) VirtualHeight;
        //// figure out the largest area that fits in this resolution at the desired aspect ratio
        //var width = ScreenWidth;
        //var height = (int)(width / targetAspectRatio + .5f);

        //if (height > ScreenHeight)
        //{
        //    height = ScreenHeight;
        //    // PillarBox
        //    width = (int)(height * targetAspectRatio + .5f);
        //}

        //// set up the new viewport centered in the backbuffer
        //_viewport = new Viewport
        //                {
        //                    X = (ScreenWidth / 2) - (width / 2),
        //                    Y = (ScreenHeight / 2) - (height / 2),
        //                    Width = width,
        //                    Height = height
        //                };

        //_game.GraphicsDevice.Viewport = _viewport;
        int height, width;
        var widthScale = (float)ScreenWidth / VirtualWidth;
        var heightScale = (float)ScreenHeight / VirtualHeight;

        if (widthScale < heightScale)
        {
            _scale = widthScale;
        }
        else
        {
            _scale = heightScale;
        }

        width = (int)(VirtualWidth * _scale);
        height = (int)(VirtualHeight * _scale);

        // set up the new viewport centered in the backbuffer
        _viewport = new Viewport
        {
            X = (ScreenWidth - width) / 2,
            Y = (ScreenHeight - height) / 2,
            Width = width,
            Height = height
        };

        _game.GraphicsDevice.Viewport = _viewport;


    }

    public float Scale
    {
        get { return _scale; }
    }
}
