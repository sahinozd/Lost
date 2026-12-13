using System;
using Lost.Shared.Level;
using Microsoft.Xna.Framework;

namespace Lost.Shared.Entities.Characters;

public enum CreatureKind { Zombie, Bat, Revenant }

public sealed class MazeCreature : BaseGhost
{
    private readonly LevelTimer _timer;
    public CreatureKind Kind { get; }
    public bool HasTakenTime { get; private set; }
    public int PenaltySeconds => Kind == CreatureKind.Bat ? 5 : 8;
    public string Name => Kind == CreatureKind.Revenant ? "Ashen revenant"
        : Kind == CreatureKind.Zombie ? "Zombie" : "Bat";
    protected override float Speed => Kind == CreatureKind.Revenant ? 7f
        : Kind == CreatureKind.Zombie ? 6f : 5f;
    protected override float ChaseChance => Kind == CreatureKind.Revenant ? .95f
        : Kind == CreatureKind.Zombie ? .85f : .45f;
    protected override bool Floats => Kind == CreatureKind.Bat;
    protected override bool IsSpectral => false;
    protected override int FrameCount => 16;
    protected override int FramesPerRow => 8;
    protected override float FrameDuration => .04f;
    protected override Color AuraColor => Kind == CreatureKind.Revenant ? new Color(255, 105, 62)
        : Kind == CreatureKind.Zombie ? new Color(150, 183, 89) : new Color(178, 119, 211);
    protected override Color Tint => Kind == CreatureKind.Revenant ? new Color(255, 170, 130) : Color.White;

    /// <summary>
    /// Creates a zombie, bat or awakened revenant and connects its time penalty.
    /// </summary>
    /// <param name="bag">The shared game state, assets and services.</param>
    /// <param name="maze">The maze whose cells, positions and bounds are used.</param>
    /// <param name="timer">The level countdown that receives creature contact penalties.</param>
    /// <param name="kind">The creature to create, revenants guard opened cursed caches.</param>
    /// <param name="cell">The horizontal and vertical maze cell coordinates.</param>
    public MazeCreature(GamePropertyBag bag, Maze maze, LevelTimer timer, CreatureKind kind, Point cell)
        : base(bag, maze)
    {
        Kind = kind;
        _timer = timer;
        Texture = kind == CreatureKind.Bat ? bag.Content.Bat : bag.Content.Zombie;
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
