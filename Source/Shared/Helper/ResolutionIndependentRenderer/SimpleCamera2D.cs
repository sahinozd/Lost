using Microsoft.Xna.Framework;

namespace Lost.Shared.Helper.ResolutionIndependentRenderer;

public class Camera2D
{
    private float _zoom;
    private float _rotation;
    private Vector2 _position;
    private Matrix _transform = Matrix.Identity;
    private bool _isViewTransformationDirty = true;
    private Matrix _camTranslationMatrix = Matrix.Identity;
    private Matrix _camRotationMatrix = Matrix.Identity;
    private Matrix _camScaleMatrix = Matrix.Identity;
    private Matrix _resTranslationMatrix = Matrix.Identity;


    protected ResolutionIndependentRenderer ResolutionIndependentRenderer;
    private Vector3 _camTranslationVector = Vector3.Zero;
    private Vector3 _camScaleVector = Vector3.Zero;
    private Vector3 _resTranslationVector = Vector3.Zero;

    /// <summary>
    /// Creates a camera that uses the virtual resolution renderer.
    /// </summary>
    /// <param name="resolutionIndependence">The renderer whose scaling is included in the camera view.</param>
    public Camera2D(ResolutionIndependentRenderer resolutionIndependence)
    {
        ResolutionIndependentRenderer = resolutionIndependence;

        _zoom = 0.1f;
        _rotation = 0.0f;
        _position = Vector2.Zero;
    }

    public Vector2 Position
    {
        get { return _position; }
        set
        {
            _position = value;
            _isViewTransformationDirty = true;
        }
    }

    /// <summary>
    /// Moves the camera by the supplied offset.
    /// </summary>
    /// <param name="amount">The offset to add to the camera position in world units.</param>
    public void Move(Vector2 amount)
    {
        Position += amount;
    }

    /// <summary>
    /// Sets the camera position and marks its view transform for an update.
    /// </summary>
    /// <param name="position">The new camera position in world coordinates.</param>
    public void SetPosition(Vector2 position)
    {
        Position = position;
    }

    public float Zoom
    {
        get { return _zoom; }
        set
        {
            _zoom = value;
            if (_zoom < 0.1f)
            {
                _zoom = 0.1f;
            }
            _isViewTransformationDirty = true;
        }
    }

    public float Rotation
    {
        get
        {
            return _rotation;
        }
        set
        {
            _rotation = value;
            _isViewTransformationDirty = true;
        }
    }

    /// <summary>
    /// Returns the camera view matrix, combining position, rotation, zoom and screen scaling.
    /// </summary>
    /// <returns>The combined camera and virtual screen transformation matrix.</returns>
    public Matrix GetViewTransformationMatrix()
    {
        if (_isViewTransformationDirty)
        {
            _camTranslationVector.X = -_position.X;
            _camTranslationVector.Y = -_position.Y;

            Matrix.CreateTranslation(ref _camTranslationVector, out _camTranslationMatrix);
            Matrix.CreateRotationZ(_rotation, out _camRotationMatrix);

            _camScaleVector.X = _zoom;
            _camScaleVector.Y = _zoom;
            _camScaleVector.Z = 1;

            Matrix.CreateScale(ref _camScaleVector, out _camScaleMatrix);

            _resTranslationVector.X = ResolutionIndependentRenderer.VirtualWidth * 0.5f;
            _resTranslationVector.Y = ResolutionIndependentRenderer.VirtualHeight * 0.5f;
            _resTranslationVector.Z = 0;

            Matrix.CreateTranslation(ref _resTranslationVector, out _resTranslationMatrix);

            _transform = _camTranslationMatrix *
                         _camRotationMatrix *
                         _camScaleMatrix *
                         _resTranslationMatrix *
                         ResolutionIndependentRenderer.GetTransformationMatrix();

            _isViewTransformationDirty = false;
        }

        return _transform;
    }

    /// <summary>
    /// Marks the camera's cached transforms for recalculation.
    /// </summary>
    public void RecalculateTransformationMatrices()
    {
        _isViewTransformationDirty = true;
    }
}
