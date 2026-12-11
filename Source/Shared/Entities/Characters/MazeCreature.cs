using System;
using Lost.Shared.Level;
using Microsoft.Xna.Framework;

namespace Lost.Shared.Entities.Characters;

public enum CreatureKind { Zombie, Bat }

public sealed class MazeCreature : BaseGhost
{
    private readonly LevelTimer _timer;
    public CreatureKind Kind { get; }
    public bool HasTakenTime { get; private set; }
    public int PenaltySeconds => Kind == CreatureKind.Zombie ? 8 : 5;
    public string Name => Kind == CreatureKind.Zombie ? "Zombie" : "Bat";
    protected override float Speed => Kind == CreatureKind.Zombie ? 6f : 5f;
    protected override float ChaseChance => Kind == CreatureKind.Zombie ? .85f : .45f;

    /// <summary>
    /// Creates a zombie or bat at the given maze cell and connects its time penalty.
    /// </summary>
    /// <param name="bag">The shared game state, assets and services.</param>
    /// <param name="maze">The maze whose cells, positions and bounds are used.</param>
    /// <param name="timer">The level countdown that receives creature contact penalties.</param>
    /// <param name="kind">Whether to create a zombie or a bat.</param>
    /// <param name="cell">The horizontal and vertical maze cell coordinates.</param>
    public MazeCreature(GamePropertyBag bag, Maze maze, LevelTimer timer, CreatureKind kind, Point cell)
        : base(bag, maze)
    {
        Kind = kind;
        _timer = timer;
        Texture = kind == CreatureKind.Zombie ? bag.Content.Zombie : bag.Content.Bat;
        PrepareCellSpecific(cell.X, cell.Y);
    }

    /// <summary>
    /// Moves and animates the creature, applying its contact time penalty at most once.
    /// </summary>
    /// <param name="gameTime">Timing information for the current frame.</param>
    /// <param name="wizard">The wizard whose position and gameplay state are checked.</param>
    public override void Update(GameTime gameTime, Wizard wizard)
    {
        base.Update(gameTime, wizard);
        if (Intersects && !IsHit && !HasTakenTime)
        {
            _timer.Add(TimeSpan.FromSeconds(-PenaltySeconds));
            HasTakenTime = true;
        }
    }
}
