using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Lost.Shared.Entities;

public class BaseEntity
{
    private Texture2D _texture;

    /// <summary>
    /// Stores the shared game state and maze for an entity.
    /// </summary>
    /// <param name="propertyBag">The shared game state, assets and services.</param>
    /// <param name="maze">The maze whose cells, positions and bounds are used.</param>
    public BaseEntity(GamePropertyBag propertyBag, Maze maze)
    {
        PropertyBag = propertyBag;
        Maze = maze;
        GameConstants = new GameConstants();
    }

    public Texture2D Texture
    {
        get { return _texture; }
        set { _texture = value; }
    }

    protected GamePropertyBag PropertyBag { get; private set; }

    protected Maze Maze { get; private set; }
    protected GameConstants GameConstants { get; private set; }

    /// <summary>
    ///     Get original rectangle of object
    /// </summary>
    /// <param name="offset"></param>
    /// <returns></returns>
    protected Rectangle GetObjectRectangleOriginal(Vector2 offset)
    {
        return new Rectangle((int)(offset.X), (int)(offset.Y), _texture.Width, _texture.Height);
    }
}
