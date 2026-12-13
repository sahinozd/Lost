using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;

namespace Lost.Shared.Entities;

public enum BossAttackId
{
    IronKey, FallingGate, ChainSweep,
    MirrorScythes, MirrorAmbush, VeilLances,
    FeatherKnives, EchoRings, HuntingBats,
    GraveHammers, Tombfall, FaultLine,
    CinderSpiral, Firebrand, PyreSeeds,
    BoneWheel, RoyalLances, SoulCage,
    BloodSickles, CrimsonRain, VampiricFlock,
    ThunderColumns, BallLightning, StormCross,
    VoidMines, SeekingEye, Starfall,
    MeteorCrown, AshenBlades, Eclipse
}

public readonly record struct BossSignature(string Name, BossAttackStyle Style,
    float WarningSeconds = .8f, float RecoverySeconds = .75f);
public readonly record struct BossAttackLane(Vector2 Origin, Vector2 Direction, BossAttackStyle Style,
    float Delay = 0, float TurnRate = 0, float SpeedScale = 1);
public readonly record struct BossPendingAttack(BossAttackLane Lane, BossAttackId Attack, float SecondsUntilFire);
public readonly record struct BossZone(Vector2 Position, float Radius, float WarningSeconds,
    float SecondsRemaining, BossAttackId Attack, bool Triggered = false);
public readonly record struct BossRing(Vector2 Center, float Radius, float Speed, float GapAngle,
    float GapWidth, float SecondsRemaining, BossAttackId Attack);

public sealed partial class BossBattle
{
    private readonly List<BossAttackLane> _warningLanes = new List<BossAttackLane>();
    private readonly List<BossZone> _warningMarks = new List<BossZone>();
    private readonly List<BossPendingAttack> _pendingAttacks = new List<BossPendingAttack>();
    private readonly List<BossZone> _zones = new List<BossZone>();
    private readonly List<BossRing> _rings = new List<BossRing>();
    public IReadOnlyList<BossAttackLane> WarningLanes => _warningLanes;
    public IReadOnlyList<BossZone> WarningMarks => _warningMarks;
    public IReadOnlyList<BossPendingAttack> PendingAttacks => _pendingAttacks;
    public IReadOnlyList<BossZone> Zones => _zones;
    public IReadOnlyList<BossRing> Rings => _rings;

    public static BossSignature DescribeAttack(BossAttackId attack) => attack switch
    {
        BossAttackId.IronKey => new("IRON KEY", BossAttackStyle.Key, .55f, .55f),
        BossAttackId.FallingGate => new("FALLING GATE", BossAttackStyle.Spike, .85f),
        BossAttackId.ChainSweep => new("CHAIN SWEEP", BossAttackStyle.Chain, .8f, 1.1f),
        BossAttackId.MirrorScythes => new("MIRROR SCYTHES", BossAttackStyle.Crescent),
        BossAttackId.MirrorAmbush => new("LOOKING-GLASS AMBUSH", BossAttackStyle.Crystal, .9f, 1f),
        BossAttackId.VeilLances => new("VEIL LANCES", BossAttackStyle.Laser, 1.1f, 1f),
        BossAttackId.FeatherKnives => new("FEATHER KNIVES", BossAttackStyle.Feather, .65f, .8f),
        BossAttackId.EchoRings => new("ECHO RINGS", BossAttackStyle.Sonic, .9f, 1.3f),
        BossAttackId.HuntingBats => new("HUNTING BATS", BossAttackStyle.Bat, .85f, 1f),
        BossAttackId.GraveHammers => new("GRAVE HAMMERS", BossAttackStyle.Hammer, .75f, 1f),
        BossAttackId.Tombfall => new("TOMBFALL", BossAttackStyle.Tombstone, .9f, 1f),
        BossAttackId.FaultLine => new("FAULT LINE", BossAttackStyle.Stone, .8f, 1.2f),
        BossAttackId.CinderSpiral => new("CINDER SPIRAL", BossAttackStyle.Fire, .8f, 1.3f),
        BossAttackId.Firebrand => new("RETURNING FIREBRAND", BossAttackStyle.Axe, .8f, 1.2f),
        BossAttackId.PyreSeeds => new("PYRE SEEDS", BossAttackStyle.Bomb, .9f, 1.3f),
        BossAttackId.BoneWheel => new("SPLINTERING BONE WHEEL", BossAttackStyle.Bone, .75f, 1f),
        BossAttackId.RoyalLances => new("ROYAL LANCES", BossAttackStyle.Spear, 1f, 1.2f),
        BossAttackId.SoulCage => new("SOUL CAGE", BossAttackStyle.Skull, 1f, 1.3f),
        BossAttackId.BloodSickles => new("BLOOD SICKLES", BossAttackStyle.Sickle, .8f, 1f),
        BossAttackId.CrimsonRain => new("CRIMSON RAIN", BossAttackStyle.Blood, .85f, 1.1f),
        BossAttackId.VampiricFlock => new("VAMPIRIC FLOCK", BossAttackStyle.Bat, .85f, 1.3f),
        BossAttackId.ThunderColumns => new("THUNDER COLUMNS", BossAttackStyle.Lightning, 1.1f, 1f),
        BossAttackId.BallLightning => new("RICOCHET LIGHTNING", BossAttackStyle.ElectricOrb, .85f, 1.1f),
        BossAttackId.StormCross => new("ROTATING STORM CROSS", BossAttackStyle.Laser, 1.2f, 1.3f),
        BossAttackId.VoidMines => new("WATCHFUL VOID MINES", BossAttackStyle.Mine, 1f, 1.2f),
        BossAttackId.SeekingEye => new("THE SEEKING EYE", BossAttackStyle.Eye, .9f, 1.3f),
        BossAttackId.Starfall => new("FRACTURED STARFALL", BossAttackStyle.Star, .9f, 1.2f),
        BossAttackId.MeteorCrown => new("METEOR CROWN", BossAttackStyle.Meteor, 1f, 1.2f),
        BossAttackId.AshenBlades => new("ASHEN BLADES", BossAttackStyle.Sword, .85f, 1f),
        BossAttackId.Eclipse => new("CLOSING ECLIPSE", BossAttackStyle.VoidRing, 1.1f, 2.8f),
        _ => throw new ArgumentOutOfRangeException(nameof(attack))
    };

    private static Vector2 ClampToRoom(Vector2 position, float margin) => new Vector2(
        MathHelper.Clamp(position.X, Room.Left + margin, Room.Right - margin),
        MathHelper.Clamp(position.Y, Room.Top + margin, Room.Bottom - margin));

    private void PrepareSignature()
    {
        _warningLanes.Clear();
        _warningMarks.Clear();
        var style = AttackStyle;
        void Lane(Vector2 origin, Vector2 direction, float delay = 0, float turn = 0, float speed = 1)
            => _warningLanes.Add(new BossAttackLane(origin, direction, style, delay, turn, speed));
        void Fan(int count, float spread, float stagger = 0, float turn = 0, float speed = 1)
        {
            for (var i = 0; i < count; i++)
            {
                var direction = Rotate(AttackDirection, (i - (count - 1) / 2f) * spread);
                Lane(AttackOrigin + direction * 65, direction, i * stagger,
                    turn * (i % 2 == 0 ? 1 : -1), speed);
            }
        }
        void Mark(Vector2 point, float radius, float delay, float duration)
            => _warningMarks.Add(new BossZone(ClampToRoom(point, radius + 8), radius, Math.Max(.001f, delay), duration, AttackId));
        Vector2 Aim(Vector2 origin) => Vector2.Normalize(_attackTarget - origin);
        switch (AttackId)
        {
            case BossAttackId.IronKey:
                Fan(AttackPattern switch { BossAttackPattern.Single => 1, BossAttackPattern.Spread => 3,
                    BossAttackPattern.Twin => 2, _ => 5 }, .24f);
                break;
            case BossAttackId.FallingGate:
                var gap = MathHelper.Clamp(_attackTarget.X + 100, Room.Left + 100, Room.Right - 100);
                for (var x = Room.Left + 30; x < Room.Right - 20; x += 50)
                    if (Math.Abs(x - gap) > 65)
                        Lane(new Vector2(x, Room.Top + 20), Vector2.UnitY, 0, 0, .8f);
                break;
            case BossAttackId.ChainSweep:
                Fan(2, .5f, .18f, 0, .55f);
                break;
            case BossAttackId.MirrorScythes:
                Fan(2, .7f, 0, .85f, .85f);
                break;
            case BossAttackId.MirrorAmbush:
                var portals = new[] { new Vector2(Room.Left + 25, 300),
                    new Vector2(Room.Right - 25, 400), new Vector2(640, Room.Top + 25) };
                for (var i = 0; i < portals.Length; i++) Lane(portals[i], Aim(portals[i]), i * .2f);
                break;
            case BossAttackId.VeilLances:
                var side = new Vector2(-AttackDirection.Y, AttackDirection.X) * 55;
                Lane(AttackOrigin + side, AttackDirection);
                Lane(AttackOrigin - side, AttackDirection);
                break;
            case BossAttackId.FeatherKnives:
                Fan(5, .15f, .09f, 0, 1f);
                break;
            case BossAttackId.EchoRings:
                break;
            case BossAttackId.HuntingBats:
                Fan(3, .4f, .12f, 0, .6f);
                break;
            case BossAttackId.GraveHammers:
                Fan(3, .4f, .1f, 0, .72f);
                break;
            case BossAttackId.Tombfall:
                for (var i = -1; i <= 1; i++) Mark(_attackTarget + new Vector2(i * 135, 0), 54, (i + 1) * .22f, .22f);
                break;
            case BossAttackId.FaultLine:
                for (var i = 0; i < 7; i++) Mark(AttackOrigin + AttackDirection * (115 + i * 58), 34, i * .13f, .3f);
                break;
            case BossAttackId.CinderSpiral:
                for (var i = 0; i < 16; i++)
                {
                    var direction = Rotate(AttackDirection, i * MathHelper.TwoPi / 16);
                    Lane(AttackOrigin + direction * 65, direction, i * .055f, .4f, .6f);
                }
                break;
            case BossAttackId.Firebrand:
                Fan(1, 0, 0, 0, .95f);
                break;
            case BossAttackId.PyreSeeds:
                for (var i = -1; i <= 1; i++) Mark(_attackTarget + new Vector2(i * 135, -i * 65), 48, .2f + Math.Abs(i) * .2f, 2.2f);
                break;
            case BossAttackId.BoneWheel:
                Fan(1, 0, 0, 0, .65f);
                break;
            case BossAttackId.RoyalLances:
                for (var i = 0; i < 5; i++)
                {
                    var y = Room.Top + 85 + i * 100;
                    var fromLeft = i % 2 == 0;
                    Lane(new Vector2(fromLeft ? Room.Left + 20 : Room.Right - 20, y),
                        fromLeft ? Vector2.UnitX : -Vector2.UnitX, i * .16f, 0, .85f);
                }
                break;
            case BossAttackId.SoulCage:
                for (var i = 0; i < 8; i++)
                {
                    if (i == 2 || i == 3) continue;
                    var outward = Rotate(Vector2.UnitX, i * MathHelper.TwoPi / 8);
                    var origin = ClampToRoom(_attackTarget + outward * 165, 25);
                    Lane(origin, Aim(origin), .35f, 0, .45f);
                }
                break;
            case BossAttackId.BloodSickles:
                Fan(3, .3f, .15f, 0, .85f);
                break;
            case BossAttackId.CrimsonRain:
                for (var i = -3; i <= 3; i++)
                    Lane(new Vector2(MathHelper.Clamp(_attackTarget.X + i * 65, Room.Left + 20, Room.Right - 20),
                        Room.Top + 18), Vector2.UnitY, Math.Abs(i) * .12f, 0, .8f);
                break;
            case BossAttackId.VampiricFlock:
                for (var i = 0; i < 6; i++)
                {
                    var origin = new Vector2(i % 2 == 0 ? Room.Left + 25 : Room.Right - 25, 200 + i * 65);
                    Lane(origin, Aim(origin), i * .12f, 0, .5f);
                }
                break;
            case BossAttackId.ThunderColumns:
                for (var i = -1; i <= 1; i++)
                    Lane(new Vector2(MathHelper.Clamp(_attackTarget.X + i * 135, Room.Left + 30, Room.Right - 30),
                        Room.Top + 15), Vector2.UnitY, (i + 1) * .22f);
                break;
            case BossAttackId.BallLightning:
                Fan(3, .5f, .12f, 0, .5f);
                break;
            case BossAttackId.StormCross:
                for (var i = 0; i < 4; i++) Lane(AttackOrigin, Rotate(AttackDirection, i * MathHelper.PiOver2), 0, .5f);
                break;
            case BossAttackId.VoidMines:
                for (var i = -1; i <= 1; i++) Mark(_attackTarget + new Vector2(i * 130, -Math.Abs(i) * 100), 45, .2f, 3f);
                break;
            case BossAttackId.SeekingEye:
                Fan(1, 0, 0, 0, .44f);
                break;
            case BossAttackId.Starfall:
                for (var i = -2; i <= 2; i++)
                {
                    var origin = new Vector2(640 + i * 110, Room.Top + 25);
                    Lane(origin, Aim(origin), Math.Abs(i) * .13f, 0, .75f);
                }
                break;
            case BossAttackId.MeteorCrown:
                for (var i = -1; i <= 1; i++) Mark(_attackTarget + new Vector2(i * 145, -Math.Abs(i) * 50), 55, (i + 1) * .25f, .25f);
                break;
            case BossAttackId.AshenBlades:
                Fan(6, .26f, .07f, .7f, .8f);
                break;
            case BossAttackId.Eclipse:
                break;
            default:
                throw new InvalidOperationException("A guardian attack has no warning plan.");
        }
    }

    private void FireSignature()
    {
        foreach (var lane in _warningLanes)
        {
            if (lane.Delay == 0) FireLane(lane, AttackId);
            else _pendingAttacks.Add(new BossPendingAttack(lane, AttackId, lane.Delay));
        }
        _zones.AddRange(_warningMarks);
        if (AttackId == BossAttackId.EchoRings)
        {
            var angle = (float)Math.Atan2(AttackDirection.Y, AttackDirection.X) + .75f;
            _rings.Add(new BossRing(AttackOrigin, 65, 210, angle, .95f, 3f, AttackId));
            _rings.Add(new BossRing(AttackOrigin, 5, 210, angle, .95f, 3.3f, AttackId));
        }
        if (AttackId == BossAttackId.Eclipse)
        {
            var center = Room.Center.ToVector2();
            var offset = _attackTarget - center;
            _rings.Add(new BossRing(center, 280, -135, (float)Math.Atan2(offset.Y, offset.X) + .6f,
                1f, 1.8f, AttackId));
        }
    }

    private void FireLane(BossAttackLane lane, BossAttackId attack)
    {
        if (lane.Style == BossAttackStyle.Laser || lane.Style == BossAttackStyle.Lightning)
        {
            _lasers.Add(new BossLaser(lane.Origin, lane.Direction,
                attack == BossAttackId.StormCross ? .7f : LaserDuration, lane.TurnRate, attack));
            return;
        }
        var acceleration = attack == BossAttackId.IronKey ? 260f : 0f;
        _enemyShots.Add(new BossShot(lane.Origin, lane.Direction * _profile.ShotSpeed * lane.SpeedScale,
            acceleration, lane.Style, lane.TurnRate, Attack: attack,
            Bounces: attack == BossAttackId.BallLightning ? 2 : 0));
    }

    private BossShot SteerSignatureShot(BossShot shot, float dt)
    {
        if ((shot.Attack == BossAttackId.Firebrand || shot.Attack == BossAttackId.BloodSickles) &&
            shot.Age < .65f && shot.Age + dt >= .65f)
            return shot with { Velocity = -shot.Velocity * .9f };
        var trackingTime = shot.Attack == BossAttackId.SeekingEye ? 1.4f : .65f;
        if ((shot.Attack == BossAttackId.HuntingBats || shot.Attack == BossAttackId.SeekingEye) &&
            shot.Age < trackingTime)
        {
            var target = PlayerPosition - shot.Position;
            var angle = (float)Math.Atan2(shot.Velocity.Y, shot.Velocity.X);
            var desired = (float)Math.Atan2(target.Y, target.X);
            var turn = MathHelper.Clamp(MathHelper.WrapAngle(desired - angle), -1.4f * dt, 1.4f * dt);
            shot = shot with { Velocity = Rotate(shot.Velocity, turn) };
            if (shot.Attack == BossAttackId.SeekingEye && shot.Age + dt >= trackingTime)
                shot = shot with { Velocity = shot.Velocity * 2f };
        }
        return shot;
    }

    private void SplitSignatureShot(BossShot shot)
    {
        var count = shot.Attack == BossAttackId.BoneWheel ? 6 : 3;
        var direction = Vector2.Normalize(shot.Velocity);
        for (var i = 0; i < count; i++)
        {
            var angle = shot.Attack == BossAttackId.BoneWheel ? i * MathHelper.TwoPi / count : (i - 1) * .5f;
            _enemyShots.Add(shot with { Velocity = Rotate(direction, angle) * 250f, Age = 0, Secondary = true });
        }
    }

    private void AdvanceSignatureHazards(float dt, Vector2 oldPlayer)
    {
        for (var i = _pendingAttacks.Count - 1; i >= 0; i--)
        {
            var pending = _pendingAttacks[i] with { SecondsUntilFire = _pendingAttacks[i].SecondsUntilFire - dt };
            if (pending.SecondsUntilFire <= 0)
            {
                FireLane(pending.Lane, pending.Attack);
                _pendingAttacks.RemoveAt(i);
            }
            else _pendingAttacks[i] = pending;
        }
        for (var i = _zones.Count - 1; i >= 0; i--)
        {
            var zone = _zones[i];
            if (zone.WarningSeconds > 0)
            {
                zone = zone with { WarningSeconds = zone.WarningSeconds - dt };
                if (zone.WarningSeconds <= 0 &&
                    (zone.Attack == BossAttackId.MeteorCrown || (zone.Attack == BossAttackId.VoidMines && zone.Triggered)))
                {
                    for (var j = 0; j < 6; j++)
                        _enemyShots.Add(new BossShot(zone.Position, Rotate(Vector2.UnitY, j * MathHelper.TwoPi / 6) * 230,
                            Style: zone.Attack == BossAttackId.MeteorCrown ? BossAttackStyle.Fire : BossAttackStyle.Eye,
                            Attack: zone.Attack, Secondary: true));
                }
            }
            if (zone.WarningSeconds <= 0)
            {
                if (zone.Attack == BossAttackId.VoidMines && !zone.Triggered)
                {
                    if (SegmentNear(oldPlayer, PlayerPosition, zone.Position, 110))
                        zone = zone with { WarningSeconds = .6f, SecondsRemaining = .2f, Triggered = true };
                }
                else if (SegmentNear(oldPlayer, PlayerPosition, zone.Position, zone.Radius + 16))
                    DamagePlayer(PlayerPosition - zone.Position);
                zone = zone with { SecondsRemaining = zone.SecondsRemaining - dt };
            }
            if (zone.SecondsRemaining <= 0) _zones.RemoveAt(i);
            else _zones[i] = zone;
        }
        for (var i = _rings.Count - 1; i >= 0; i--)
        {
            var ring = _rings[i];
            var nextRadius = ring.Radius + ring.Speed * dt;
            var nextAngle = ring.GapAngle + (ring.Attack == BossAttackId.Eclipse ? .35f * dt : 0);
            if (RingTouchesPlayer(ring, oldPlayer, PlayerPosition, nextRadius, nextAngle))
                DamagePlayer(PlayerPosition - ring.Center);
            ring = ring with { Radius = nextRadius, GapAngle = nextAngle, SecondsRemaining = ring.SecondsRemaining - dt };
            if (ring.SecondsRemaining <= 0 || ring.Radius < 20) _rings.RemoveAt(i);
            else _rings[i] = ring;
        }
    }

    private static bool RingTouchesPlayer(BossRing ring, Vector2 start, Vector2 end, float nextRadius, float nextAngle)
    {
        var origin = start - ring.Center;
        var movement = end - start;
        var growth = nextRadius - ring.Radius;
        bool At(float t)
        {
            if (t < 0 || t > 1) return false;
            var point = origin + movement * t;
            var angle = MathHelper.WrapAngle((float)Math.Atan2(point.Y, point.X) - MathHelper.Lerp(ring.GapAngle, nextAngle, t));
            if (Math.Abs(angle) < ring.GapWidth / 2 ||
                (ring.Attack == BossAttackId.Eclipse && Math.Abs(angle) > MathHelper.Pi - ring.GapWidth / 2))
                return false;
            return Math.Abs(point.Length() - MathHelper.Lerp(ring.Radius, nextRadius, t)) <= 25.01f;
        }
        if (At(0) || At(1)) return true;
        // Solve both edges of the moving annulus, including fast player crossings.
        for (var edgeIndex = 0; edgeIndex < 2; edgeIndex++)
        {
            var edge = edgeIndex == 0 ? -25f : 25f;
            var radius = ring.Radius + edge;
            var a = movement.LengthSquared() - growth * growth;
            var b = 2 * (Vector2.Dot(origin, movement) - radius * growth);
            var c = origin.LengthSquared() - radius * radius;
            if (Math.Abs(a) < .00001f)
            {
                if (Math.Abs(b) > .00001f && At(-c / b)) return true;
                continue;
            }
            var discriminant = b * b - 4 * a * c;
            if (discriminant < 0) continue;
            var root = (float)Math.Sqrt(discriminant);
            if (At((-b - root) / (2 * a)) || At((-b + root) / (2 * a))) return true;
        }
        return false;
    }

    private void ClearSignatureHazards()
    {
        _warningLanes.Clear();
        _warningMarks.Clear();
        _pendingAttacks.Clear();
        _zones.Clear();
        _rings.Clear();
    }
}
