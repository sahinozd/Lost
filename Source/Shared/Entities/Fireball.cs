using System.Linq;
using Lost.Shared.Entities.Characters;
using Microsoft.Xna.Framework;

namespace Lost.Shared.Entities;

public class Fireball : BaseEntity
{
    private readonly LevelGhosts _ghosts;
    private readonly FireballFlight _flight;
    private bool _impactHandled;

    /// <summary>
    /// Creates a fireball at the given position and plays its firing sound.
    /// </summary>
    /// <param name="propertyBag">The shared game state, assets and services.</param>
    /// <param name="maze">The maze whose cells, positions and bounds are used.</param>
    /// <param name="ghosts">The level's creature collection.</param>
    /// <param name="center">The fireball's center in world coordinates.</param>
    /// <param name="direction">The direction used for movement or firing.</param>
    public Fireball(GamePropertyBag propertyBag, Maze maze, LevelGhosts ghosts, Vector2 center, Direction direction)
        : base(propertyBag, maze)
    {
        _ghosts = ghosts;
        _flight = new FireballFlight(maze, center, direction);
        Texture = propertyBag.Content.Fireball;
        propertyBag.GameSound.PlayFireItem();
    }

    public Rectangle Cell => _flight.Bounds;
    public bool IsAnimationFinished => _flight.IsFinished;
    public bool IsFlying => !_flight.HasImpacted && !_flight.IsFinished;

    /// <summary>
    /// Draws the fireball's flame or impact effect.
    /// </summary>
    public void Draw()
    {
        if (IsAnimationFinished)
        {
            return;
        }

        FireballVisual.Draw(PropertyBag.SpriteBatch, Texture, PropertyBag.Content.FireGlow,
            _flight.Position, _flight.Velocity, Maze.DefaultHorizontalCellSize, _flight.Age,
            _flight.ImpactFrame, _flight.HasImpacted);
    }

    /// <summary>
    /// Advances the fireball and handles creature banishments and broken walls.
    /// </summary>
    /// <param name="gameTime">Timing information for the current frame.</param>
    public void Update(GameTime gameTime)
    {
        var targets = _ghosts.Items.Where(ghost => !ghost.IsHit && !ghost.IsDead).ToList();
        _flight.Update((float)gameTime.ElapsedGameTime.TotalSeconds, targets.Select(ghost => ghost.Cell).ToArray());
        if (!_flight.HasImpacted || _impactHandled)
        {
            return;
        }

        _impactHandled = true;
        if (_flight.HitGhostIndex >= 0)
        {
            var ghost = targets[_flight.HitGhostIndex];
            ghost.IsHit = true;
            ghost.IsDead = true;
            _ghosts.RegisterBanishment(ghost);
        }
        else
        {
            PropertyBag.GameSound.PlayTreeDisappear();
        }
    }
}
