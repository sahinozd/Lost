using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Lost.Shared.Entities;

public class Fog : BaseEntity
{
    private Vector2 _offset; //Offset to start drawing our image
    private Vector2 _speed; //Speed of movement of our parallax effect

    /// <summary>
    /// Prepares the fog texture and its drifting offset.
    /// </summary>
    /// <param name="propertyBag">The shared game state, assets and services.</param>
    /// <param name="maze">The maze whose cells, positions and bounds are used.</param>
    public Fog(GamePropertyBag propertyBag, Maze maze)
        : base(propertyBag, maze)
    {
        Initialize();
    }

    public Rectangle Cell
    {
        get
        {
            return new Rectangle((int)(_offset.X), (int)(_offset.Y),
                Maze.Width + GameConstants.DefaultWidth,
                Maze.Height + GameConstants.DefaultHeight);
        }
    }

    public Direction Direction { get; set; }

    private void Initialize()
    {
        Texture = PropertyBag.Content.Fog;

        _offset = Vector2.Zero;
        _speed = new Vector2(300, 300);
    }

    /// <summary>
    /// Draws the fog overlay using its current offset.
    /// </summary>
    public void Draw()
    {
        PropertyBag.SpriteBatch.Draw(Texture, new Vector2(PropertyBag.GraphicsDevice.Viewport.X - GameConstants.DefaultWidth / 2f, PropertyBag.GraphicsDevice.Viewport.Y - GameConstants.DefaultHeight / 2f), Cell, Color.White, 0, Vector2.Zero, 1, SpriteEffects.None, 1);
    }

    /// <summary>
    /// Moves the fog offset using the supplied direction and elapsed time.
    /// </summary>
    /// <param name="gametime">Timing information for the current frame.</param>
    /// <param name="direction">The drift vector multiplied by the fog speed and frame duration.</param>
    public void Update(GameTime gametime, Vector2 direction)
    {
        var elapsed = (float)gametime.ElapsedGameTime.TotalSeconds;

        //Calculate the distance to move our image, based on speed
        var distance = direction * _speed * elapsed;

        //Update our offset
        _offset += distance;
    }

    /// <summary>
    /// Drifts the fog according to its current movement direction.
    /// </summary>
    /// <param name="gametime">Timing information for the current frame.</param>
    public void Update(GameTime gametime)
    {
        var elapsed = (float)gametime.ElapsedGameTime.TotalSeconds;
        Vector2 dir;
        switch (Direction)
        {
            case Direction.Left:
                dir = new Vector2(0.1f, -0.1f);
                break;
            case Direction.Right:
                dir = new Vector2(-0.1f, -0.1f);
                break;
            case Direction.Up:
                dir = new Vector2(0.1f, 0.1f);
                break;
            case Direction.Down:
                dir = new Vector2(0.1f, -0.1f);
                break;
            default:
                dir = new Vector2(0f, -0.1f);
                break;
        }
        //Calculate the distance to move our image, based on speed
        var distance = dir * _speed * elapsed;

        //Update our offset
        _offset += distance;
    }
}
