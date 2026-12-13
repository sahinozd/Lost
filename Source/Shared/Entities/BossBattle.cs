using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;

namespace Lost.Shared.Entities;

public enum BossBattleResult { Active, Victory, Defeat }
public enum BossAttackPhase { Waiting, Warning }
public enum BossAttackPattern { Single, Spread, Twin, Fan }
public enum BossAttackStyle
{
    Straight, Bomb, Laser, Hammer,
    Key, Spike, Chain, Crescent, Crystal, Feather, Sonic, Bat, Tombstone, Stone,
    Fire, Axe, Bone, Spear, Skull, Sickle, Blood, Lightning, ElectricOrb, Mine, Eye, Star, Meteor, Sword, VoidRing
}

public readonly record struct BossShot(Vector2 Position, Vector2 Velocity, float Acceleration = 0,
    BossAttackStyle Style = BossAttackStyle.Straight, float TurnRate = 0, float Age = 0,
    BossAttackId Attack = BossAttackId.IronKey, int Bounces = 0, bool Secondary = false);
public readonly record struct BossLaser(Vector2 Origin, Vector2 Direction, float SecondsRemaining,
    float TurnRate = 0, BossAttackId Attack = BossAttackId.VeilLances);

/// <summary>Runs the isolated guardian encounter without spending stored fireballs.</summary>
public sealed partial class BossBattle
{
    public static readonly Rectangle Room = new Rectangle(340, 84, 600, 600);
    private static readonly Vector2[] ReplenishmentPoints =
    {
        new Vector2(480, 430), new Vector2(800, 420),
        new Vector2(640, 535), new Vector2(510, 325), new Vector2(780, 325)
    };
    private const float Step = 1f / 60f;
    public const float LaserDuration = .4f;
    public const float HammerOrbitRadius = 35f;
    public const float HammerSpinRate = 8f;
    private static readonly BossProfile[] Profiles =
    {
        new("THE GATEKEEPER", 440f, new[] { BossAttackId.IronKey, BossAttackId.FallingGate, BossAttackId.ChainSweep }),
        new("THE VEIL WARDEN", 410f, new[] { BossAttackId.MirrorScythes, BossAttackId.MirrorAmbush, BossAttackId.VeilLances }),
        new("THE NIGHTWING", 490f, new[] { BossAttackId.FeatherKnives, BossAttackId.EchoRings, BossAttackId.HuntingBats }),
        new("THE GRAVE TITAN", 390f, new[] { BossAttackId.GraveHammers, BossAttackId.Tombfall, BossAttackId.FaultLine }),
        new("THE EMBER REVENANT", 430f, new[] { BossAttackId.CinderSpiral, BossAttackId.Firebrand, BossAttackId.PyreSeeds }),
        new("THE HOLLOW KING", 420f, new[] { BossAttackId.BoneWheel, BossAttackId.RoyalLances, BossAttackId.SoulCage }),
        new("THE BLOODWING", 470f, new[] { BossAttackId.BloodSickles, BossAttackId.CrimsonRain, BossAttackId.VampiricFlock }),
        new("THE STORM HARBINGER", 460f, new[] { BossAttackId.ThunderColumns, BossAttackId.BallLightning, BossAttackId.StormCross }),
        new("THE DREAD ORACLE", 435f, new[] { BossAttackId.VoidMines, BossAttackId.SeekingEye, BossAttackId.Starfall }),
        new("THE ASHEN KING", 475f, new[] { BossAttackId.MeteorCrown, BossAttackId.AshenBlades, BossAttackId.Eclipse })
    };
    private sealed record BossProfile(string Name, float ShotSpeed, BossAttackId[] Signatures);
    private readonly List<BossShot> _shots = new List<BossShot>();
    private readonly List<BossShot> _enemyShots = new List<BossShot>();
    private readonly List<BossLaser> _lasers = new List<BossLaser>();
    private readonly List<Vector2> _pickups = new List<Vector2> { ReplenishmentPoints[0] };
    private readonly float _speed;
    private readonly int _levelNumber;
    private readonly BossProfile _profile;
    private Vector2? _heartPickup;
    private float _attackTimer = 2.2f;
    private float _replenishmentTimer;
    private float _invulnerable;
    private int _replenishmentIndex = 1;
    private int _attackCount;
    private Vector2 _attackTarget;
    private Vector2[] _attackDirections = Array.Empty<Vector2>();
    private IReadOnlyList<Vector2> _warningDirections = Array.Empty<Vector2>();
    private Direction _facing = Direction.Up;

    public BossBattle(int hitPoints, float movementSpeed, JumpState jump, int levelNumber = 1)
    {
        if (hitPoints < 3)
        {
            throw new ArgumentOutOfRangeException(nameof(hitPoints));
        }

        if (!float.IsFinite(movementSpeed) || movementSpeed <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(movementSpeed));
        }
        if (levelNumber < 1 || levelNumber > Profiles.Length)
        {
            throw new ArgumentOutOfRangeException(nameof(levelNumber));
        }

        Jump = jump ?? throw new ArgumentNullException(nameof(jump));
        _levelNumber = levelNumber;
        _profile = Profiles[levelNumber - 1];
        MaxHealth = Health = hitPoints;
        _speed = movementSpeed;
    }

    public JumpState Jump { get; }
    public Vector2 PlayerPosition { get; private set; } = new Vector2(640, 590);
    public Vector2 BossPosition => new Vector2(640 + (float)Math.Sin(Age * .8f) * 105,
        245 + (float)Math.Sin(Age * 1.1f) * 20);
    public int Ammo { get; private set; }
    public int PlayerHealth { get; private set; } = 3;
    public Vector2? HeartPickup => _heartPickup;
    public int HeartsCollected { get; private set; }
    public int HitsTaken { get; private set; }
    public int MaxHealth { get; }
    public int Health { get; private set; }
    public string BossName => _profile.Name;
    public float Age { get; private set; }
    public float VictoryAge { get; private set; }
    public float InvulnerableSeconds => _invulnerable;
    public Vector2 PlayerHitDirection { get; private set; }
    public BossBattleResult Result { get; private set; }
    public BossAttackPhase AttackPhase { get; private set; }
    public Vector2 AttackDirection { get; private set; }
    public Vector2 AttackOrigin { get; private set; }
    public Vector2 AttackTarget => _attackTarget;
    public BossAttackPattern AttackPattern => (BossAttackPattern)(_attackCount % 4);
    public BossAttackId AttackId => _profile.Signatures[_attackCount % _profile.Signatures.Length];
    public BossAttackStyle AttackStyle => Signature.Style;
    public BossSignature Signature => DescribeAttack(AttackId);
    public string AnnouncedAttack { get; private set; }
    public IReadOnlyList<BossAttackId> SignatureAttacks => Array.AsReadOnly(_profile.Signatures);
    public float WarningShotSpeed => _profile.ShotSpeed;
    public float WarningTurnRate(int laneIndex) => _warningLanes[laneIndex].TurnRate;
    public bool AttackIsSpread => _attackDirections.Length > 1;
    /// <summary>All projectile directions for the current warning, in firing order.</summary>
    public IReadOnlyList<Vector2> AttackDirections => _warningDirections;
    public int RunesCollected { get; private set; }
    public int HitsLanded { get; private set; }
    public bool IsMoving { get; private set; }
    public float HitFlashSeconds { get; private set; }
    public IReadOnlyList<BossShot> Shots => _shots;
    public IReadOnlyList<BossShot> EnemyShots => _enemyShots;
    public IReadOnlyList<BossLaser> Lasers => _lasers;
    public IReadOnlyList<Vector2> Pickups => _pickups;

    /// <summary>Starts a fresh encounter after defeat, retaining this guardian's level and difficulty.</summary>
    public BossBattle Retry()
    {
        if (Result != BossBattleResult.Defeat)
        {
            throw new InvalidOperationException("Only a defeated guardian encounter can be retried.");
        }

        Jump.Reset();
        return new BossBattle(MaxHealth, _speed, Jump, _levelNumber);
    }

    /// <summary>Aims in a movement direction without spending a charge.</summary>
    public void Face(Direction direction)
    {
        _ = DirectionVector(direction);
        if (direction != Direction.None)
        {
            _facing = direction;
        }
    }

    /// <summary>Fires one battle-earned charge in the last movement direction.</summary>
    public bool TryFire()
    {
        if (Result != BossBattleResult.Active || Ammo <= 0)
        {
            return false;
        }

        var direction = DirectionVector(_facing);
        _shots.Add(new BossShot(PlayerPosition + direction * 34f, direction * 720f));
        Ammo--;
        return true;
    }

    /// <summary>Advances the fight in bounded steps, including on long frames.</summary>
    public void Update(float elapsed, Direction movement)
    {
        if (!float.IsFinite(elapsed) || elapsed < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(elapsed));
        }

        var movementVector = DirectionVector(movement);
        if (Result == BossBattleResult.Victory)
        {
            VictoryAge += elapsed;
            return;
        }
        if (Result == BossBattleResult.Defeat)
        {
            return;
        }

        IsMoving = movement != Direction.None;
        Face(movement);
        while (elapsed > 0 && Result == BossBattleResult.Active)
        {
            var dt = Math.Min(elapsed, Step);
            Advance(dt, movementVector);
            elapsed -= dt;
        }
        if (Result == BossBattleResult.Victory)
        {
            VictoryAge += Math.Max(0, elapsed);
        }
    }

    private void Advance(float dt, Vector2 movement)
    {
        var oldBoss = BossPosition;
        var oldPlayer = PlayerPosition;
        Age += dt;
        HitFlashSeconds = Math.Max(0, HitFlashSeconds - dt);
        Jump.Update(dt);
        _invulnerable = Math.Max(0, _invulnerable - dt);
        var next = PlayerPosition + movement * (_speed * dt);
        PlayerPosition = new Vector2(MathHelper.Clamp(next.X, Room.Left + 42, Room.Right - 42),
            MathHelper.Clamp(next.Y, Room.Top + 42, Room.Bottom - 42));

        for (var i = _pickups.Count - 1; i >= 0; i--)
        {
            if (SegmentNear(oldPlayer, PlayerPosition, _pickups[i], 45))
            {
                _pickups.RemoveAt(i);
                Ammo++;
                RunesCollected++;
            }
        }
        if (_heartPickup.HasValue && PlayerHealth < 3 &&
            SegmentNear(oldPlayer, PlayerPosition, _heartPickup.Value, 45))
        {
            _heartPickup = null;
            PlayerHealth++;
            HeartsCollected++;
        }

        AdvancePlayerShots(dt, oldBoss);
        if (Result != BossBattleResult.Active)
        {
            return;
        }

        AdvanceLasers(dt, oldPlayer);
        AdvanceSignatureHazards(dt, oldPlayer);
        AdvanceEnemyShots(dt, oldPlayer);
        if (Result != BossBattleResult.Active)
        {
            return;
        }

        // A missed last shot cannot exhaust the only source of battle ammunition.
        if (Ammo == 0 && _shots.Count == 0 && _pickups.Count == 0)
        {
            _replenishmentTimer += dt;
            if (_replenishmentTimer >= 2f)
            {
                _pickups.Add(ReplenishmentPoints[_replenishmentIndex]);
                _replenishmentIndex = (_replenishmentIndex + 1) % ReplenishmentPoints.Length;
                _replenishmentTimer = 0;
            }
        }
        else
        {
            _replenishmentTimer = 0;
        }

        _attackTimer -= dt;
        if (_attackTimer <= 0)
        {
            if (AttackPhase == BossAttackPhase.Waiting)
            {
                AttackOrigin = BossPosition;
                _attackTarget = PlayerPosition;
                AnnouncedAttack = Signature.Name;
                UpdateAttackDirections();
                AttackPhase = BossAttackPhase.Warning;
                _attackTimer += Signature.WarningSeconds;
            }
            else
            {
                FireSignature();
                FinishAttack();
            }
        }
        if (SegmentNear(oldPlayer - oldBoss, PlayerPosition - BossPosition, Vector2.Zero, 82))
        {
            DamagePlayer(PlayerPosition - BossPosition);
        }
    }

    private void UpdateAttackDirections()
    {
        var aim = _attackTarget - AttackOrigin;
        AttackDirection = aim.LengthSquared() > .001f ? Vector2.Normalize(aim) : Vector2.UnitY;
        PrepareSignature();
        _attackDirections = new Vector2[_warningLanes.Count];
        for (var i = 0; i < _warningLanes.Count; i++)
        {
            _attackDirections[i] = _warningLanes[i].Direction;
        }
        _warningDirections = Array.AsReadOnly(_attackDirections);
    }

    private void FinishAttack()
    {
        var recovery = Signature.RecoverySeconds;
        _attackCount++;
        AttackPhase = BossAttackPhase.Waiting;
        _warningDirections = Array.Empty<Vector2>();
        _warningLanes.Clear();
        _warningMarks.Clear();
        _attackTimer += recovery;
    }

    private void AdvancePlayerShots(float dt, Vector2 oldBoss)
    {
        for (var i = _shots.Count - 1; i >= 0; i--)
        {
            var shot = _shots[i];
            var next = shot.Position + shot.Velocity * dt;
            if (SegmentNear(shot.Position - oldBoss, next - BossPosition, Vector2.Zero, 76))
            {
                _shots.RemoveAt(i);
                Health--;
                HitsLanded++;
                HitFlashSeconds = .2f;
                if (Health == 0)
                {
                    Result = BossBattleResult.Victory;
                    IsMoving = false;
                    AttackPhase = BossAttackPhase.Waiting;
                    _warningDirections = Array.Empty<Vector2>();
                    _shots.Clear();
                    _enemyShots.Clear();
                    _lasers.Clear();
                    _pickups.Clear();
                    _heartPickup = null;
                    ClearSignatureHazards();
                }
                else
                {
                    // Drop below the guardian, beyond its contact radius and inside the room.
                    _pickups.Add(new Vector2(MathHelper.Clamp(BossPosition.X, Room.Left + 60, Room.Right - 60),
                        MathHelper.Clamp(BossPosition.Y + 120, Room.Top + 60, Room.Bottom - 60)));
                }
                if (Result != BossBattleResult.Active)
                {
                    return;
                }
            }
            else if (!Room.Contains(next))
            {
                _shots.RemoveAt(i);
            }
            else
            {
                _shots[i] = shot with { Position = next };
            }
        }
    }

    private void AdvanceEnemyShots(float dt, Vector2 oldPlayer)
    {
        for (var i = _enemyShots.Count - 1; i >= 0; i--)
        {
            var shot = _enemyShots[i];
            shot = SteerSignatureShot(shot, dt);
            var next = shot.Position + TravelOffset(shot.Velocity, shot.TurnRate, dt);
            if (shot.Attack == BossAttackId.VampiricFlock)
            {
                var side = new Vector2(-shot.Velocity.Y, shot.Velocity.X);
                if (side.LengthSquared() > 0) side.Normalize();
                next += side * (float)(Math.Sin((shot.Age + dt) * 11) - Math.Sin(shot.Age * 11)) * 14;
            }
            var hit = SegmentNear(shot.Position - oldPlayer, next - PlayerPosition, Vector2.Zero,
                shot.Style == BossAttackStyle.Hammer || shot.Style == BossAttackStyle.Chain ? 23f : 27f);
            if (shot.Style == BossAttackStyle.Hammer || shot.Style == BossAttackStyle.Chain)
            {
                var oldHead = WeaponHead(shot);
                var nextHead = WeaponHead(shot with { Position = next, Age = shot.Age + dt });
                hit |= SegmentNear(oldHead - oldPlayer, nextHead - PlayerPosition, Vector2.Zero, 30f);
            }
            if (hit)
            {
                _enemyShots.RemoveAt(i);
                DamagePlayer(shot.Velocity);
                if (Result != BossBattleResult.Active)
                {
                    return;
                }
            }
            else if (shot.Age >= 4f)
            {
                _enemyShots.RemoveAt(i);
            }
            else if (!Room.Contains(next) && shot.Bounces > 0)
            {
                var velocity = shot.Velocity;
                if (next.X < Room.Left || next.X >= Room.Right) velocity.X = -velocity.X;
                if (next.Y < Room.Top || next.Y >= Room.Bottom) velocity.Y = -velocity.Y;
                _enemyShots[i] = shot with { Position = ClampToRoom(next, 2), Velocity = velocity,
                    Bounces = shot.Bounces - 1, Age = shot.Age + dt };
            }
            else if (!Room.Contains(next))
            {
                _enemyShots.RemoveAt(i);
            }
            else if (!shot.Secondary && shot.Age < .7f && shot.Age + dt >= .7f &&
                (shot.Attack == BossAttackId.BoneWheel || shot.Attack == BossAttackId.Starfall))
            {
                SplitSignatureShot(shot with { Position = next });
                _enemyShots.RemoveAt(i);
            }
            else
            {
                var velocity = Rotate(shot.Velocity, shot.TurnRate * dt);
                if (shot.Acceleration != 0)
                {
                    var speed = MathHelper.Clamp(velocity.Length() + shot.Acceleration * dt, 230f, 620f);
                    velocity = Vector2.Normalize(velocity) * speed;
                }
                _enemyShots[i] = shot with { Position = next, Velocity = velocity, Age = shot.Age + dt };
            }
        }
    }

    public static Vector2 HammerHead(Vector2 center, float age) =>
        center + Rotate(Vector2.UnitX, age * HammerSpinRate) * HammerOrbitRadius;

    public static Vector2 WeaponHead(BossShot shot) => shot.Style == BossAttackStyle.Chain
        ? shot.Position + Rotate(Vector2.UnitX, shot.Age * 4f) * 60f : HammerHead(shot.Position, shot.Age);

    private void AdvanceLasers(float dt, Vector2 oldPlayer)
    {
        for (var i = _lasers.Count - 1; i >= 0; i--)
        {
            var laser = _lasers[i];
            var direction = Rotate(laser.Direction, laser.TurnRate * dt);
            var end = laser.Origin + direction * 1000f;
            var oldEnd = laser.Origin + laser.Direction * 1000f;
            if (SegmentsWithin(oldPlayer, PlayerPosition, laser.Origin, end, 24f) ||
                SegmentsWithin(oldPlayer, PlayerPosition, laser.Origin, oldEnd, 24f))
            {
                DamagePlayer(laser.Direction);
            }
            var remaining = laser.SecondsRemaining - dt;
            if (remaining <= 0) _lasers.RemoveAt(i);
            else _lasers[i] = laser with { Direction = direction, SecondsRemaining = remaining };
        }
    }

    private static bool SegmentsWithin(Vector2 a, Vector2 b, Vector2 c, Vector2 d, float radius)
    {
        var ab = b - a;
        var cd = d - c;
        var cross = ab.X * cd.Y - ab.Y * cd.X;
        if (Math.Abs(cross) > .00001f)
        {
            var ac = c - a;
            var t = (ac.X * cd.Y - ac.Y * cd.X) / cross;
            var u = (ac.X * ab.Y - ac.Y * ab.X) / cross;
            if (t >= 0 && t <= 1 && u >= 0 && u <= 1) return true;
        }
        return SegmentNear(a, b, c, radius) || SegmentNear(a, b, d, radius) ||
            SegmentNear(c, d, a, radius) || SegmentNear(c, d, b, radius);
    }

    private static bool SegmentNear(Vector2 start, Vector2 end, Vector2 target, float radius)
    {
        var delta = end - start;
        var lengthSquared = delta.LengthSquared();
        var t = lengthSquared > 0 ? MathHelper.Clamp(Vector2.Dot(target - start, delta) / lengthSquared, 0, 1) : 0;
        return Vector2.DistanceSquared(start + delta * t, target) < radius * radius;
    }

    /// <summary>Predicts a curving projectile's path from the guardian's center.</summary>
    public static Vector2 PredictShotOffset(Vector2 direction, float speed, float turnRate, float seconds) =>
        direction * 65f + TravelOffset(direction * speed, turnRate, seconds);

    private static Vector2 TravelOffset(Vector2 velocity, float turnRate, float seconds)
    {
        if (Math.Abs(turnRate) < .0001f)
        {
            return velocity * seconds;
        }
        var angle = turnRate * seconds;
        var sin = (float)Math.Sin(angle);
        var oneMinusCos = 1f - (float)Math.Cos(angle);
        return new Vector2((velocity.X * sin - velocity.Y * oneMinusCos) / turnRate,
            (velocity.X * oneMinusCos + velocity.Y * sin) / turnRate);
    }

    public static Vector2 Rotate(Vector2 direction, float angle) => new Vector2(
        direction.X * (float)Math.Cos(angle) - direction.Y * (float)Math.Sin(angle),
        direction.X * (float)Math.Sin(angle) + direction.Y * (float)Math.Cos(angle));

    private void DamagePlayer(Vector2 direction)
    {
        if (Jump.IsAirborne || _invulnerable > 0)
        {
            return;
        }

        PlayerHitDirection = direction.LengthSquared() > .001f ? Vector2.Normalize(direction) : Vector2.UnitY;
        PlayerHealth--;
        HitsTaken++;
        _invulnerable = 1.4f;
        if (PlayerHealth == 1 && !_heartPickup.HasValue)
        {
            var left = new Vector2(480, 430);
            var right = new Vector2(800, 420);
            _heartPickup = Vector2.DistanceSquared(PlayerPosition, left) >
                Vector2.DistanceSquared(PlayerPosition, right) ? left : right;
        }
        if (PlayerHealth == 0)
        {
            Result = BossBattleResult.Defeat;
        }
    }

    private static Vector2 DirectionVector(Direction direction) => direction switch
    {
        Direction.None => Vector2.Zero,
        Direction.Up => -Vector2.UnitY,
        Direction.Down => Vector2.UnitY,
        Direction.Left => -Vector2.UnitX,
        Direction.Right => Vector2.UnitX,
        _ => throw new ArgumentOutOfRangeException(nameof(direction))
    };
}
