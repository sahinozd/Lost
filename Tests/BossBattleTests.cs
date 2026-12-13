using Lost.Shared.Entities;
using Microsoft.Xna.Framework;

namespace Lost.Tests;

public class BossBattleTests
{
    private const float Dt = 1f / 60;

    [Fact]
    public void BattleStartsWithOnePickupAndOnlyCollectedFireCanBeSpent()
    {
        var battle = NewBattle();
        Assert.Single(battle.Pickups);
        Assert.Equal(0, battle.Ammo);
        Assert.False(battle.TryFire());
        CollectInitial(battle);
        Assert.Empty(battle.Pickups);
        Assert.Equal(1, battle.RunesCollected);
        Assert.Equal(1, battle.Ammo);
        battle.Face(Direction.Right);
        Assert.True(battle.TryFire());
        Assert.Equal(0, battle.Ammo);
        Assert.False(battle.TryFire());
        Assert.Single(battle.Shots);
        Assert.True(battle.Shots[0].Velocity.X > 0);
    }

    [Fact]
    public void LowHealthDropsACollectibleHeartAndCanDropAnotherAfterHealing()
    {
        var battle = new BossBattle(3, 600, new JumpState());
        for (var i = 0; i < 1800 && battle.PlayerHealth > 2; i++)
        {
            battle.Update(Dt, Direction.None);
        }
        Assert.Equal(2, battle.PlayerHealth);
        Assert.Null(battle.HeartPickup);
        for (var i = 0; i < 1800 && battle.PlayerHealth > 1; i++)
        {
            battle.Update(Dt, Direction.None);
        }

        Assert.Equal(1, battle.PlayerHealth);
        Assert.Equal(2, battle.HitsTaken);
        Assert.True(battle.HeartPickup.HasValue);
        var heart = battle.HeartPickup.Value;
        Assert.True(BossBattle.Room.Contains(heart));
        Assert.True(Vector2.Distance(heart, battle.PlayerPosition) > 100);
        GoTo(battle, heart);
        Assert.Equal(2, battle.PlayerHealth);
        Assert.Equal(1, battle.HeartsCollected);
        Assert.Equal(2, battle.HitsTaken);
        Assert.Null(battle.HeartPickup);

        for (var i = 0; i < 1800 && battle.PlayerHealth > 1; i++)
        {
            battle.Update(Dt, Direction.None);
        }
        Assert.Equal(1, battle.PlayerHealth);
        Assert.True(battle.HeartPickup.HasValue);
        Assert.Equal(1, battle.HeartsCollected);
    }

    [Theory]
    [InlineData(1)]
    [InlineData(2)]
    [InlineData(3)]
    [InlineData(4)]
    [InlineData(5)]
    [InlineData(6)]
    [InlineData(7)]
    [InlineData(8)]
    [InlineData(9)]
    [InlineData(10)]
    public void HeartCanBeCollectedWhenThereAreNoEmbersOnTheFloor(int level)
    {
        var battle = new BossBattle(3, 600, new JumpState(), level);
        GoTo(battle, battle.Pickups[0]);
        Assert.Empty(battle.Pickups);
        Assert.Equal(1, battle.Ammo);

        for (var i = 0; i < 3600 && battle.PlayerHealth > 1; i++)
        {
            battle.Update(Dt, Direction.None);
        }
        Assert.Equal(1, battle.PlayerHealth);
        Assert.True(battle.HeartPickup.HasValue);
        GoTo(battle, battle.HeartPickup.Value);
        Assert.Equal(2, battle.PlayerHealth);
        Assert.Equal(1, battle.HeartsCollected);
        Assert.Null(battle.HeartPickup);
        Assert.Empty(battle.Pickups);
        Assert.Equal(1, battle.Ammo);
    }

    [Fact]
    public void RetryAfterDefeatRestartsTheSameGuardianWithFreshBattleState()
    {
        var jump = new JumpState();
        var battle = new BossBattle(6, 240, jump, 3);
        Assert.Throws<InvalidOperationException>(() => battle.Retry());
        for (var i = 0; i < 3600 && battle.Result == BossBattleResult.Active; i++)
        {
            battle.Update(Dt, Direction.None);
        }
        Assert.Equal(BossBattleResult.Defeat, battle.Result);
        Assert.True(jump.TryStart());

        var retry = battle.Retry();
        Assert.Equal(battle.BossName, retry.BossName);
        Assert.Equal(BossAttackId.FeatherKnives, retry.AttackId);
        Assert.Equal(6, retry.Health);
        Assert.Equal(3, retry.PlayerHealth);
        Assert.Equal(0, retry.Ammo);
        Assert.Equal(0f, retry.Age);
        Assert.Equal(BossBattleResult.Active, retry.Result);
        Assert.Single(retry.Pickups);
        Assert.Empty(retry.EnemyShots);
        Assert.Null(retry.HeartPickup);
        Assert.False(jump.IsAirborne);
        Assert.Equal(0f, jump.CooldownSeconds);
    }

    [Fact]
    public void MissedLastShotProducesAReplacementPickupNotFreeAmmo()
    {
        var battle = NewBattle();
        CollectInitial(battle);
        battle.Face(Direction.Down);
        Assert.True(battle.TryFire());
        battle.Update(1f, Direction.None);
        Assert.Empty(battle.Pickups);
        Assert.Equal(0, battle.Ammo);
        battle.Update(1.5f, Direction.None);
        Assert.Single(battle.Pickups);
        Assert.Equal(0, battle.Ammo);
        Assert.False(battle.TryFire());
        GoTo(battle, battle.Pickups[0]);
        Assert.Equal(1, battle.Ammo);
        Assert.Equal(2, battle.RunesCollected);
    }

    [Fact]
    public void FastPlayerShotHitsOnceAndDropsCollectibleOnFloor()
    {
        var battle = NewBattle();
        CollectInitial(battle);
        Move(battle, Direction.Right, 53);
        battle.Face(Direction.Up);
        Assert.True(battle.TryFire());
        battle.Update(.3f, Direction.None);
        Assert.Equal(2, battle.Health);
        Assert.Equal(1, battle.HitsLanded);
        Assert.Empty(battle.Shots);
        var pickup = Assert.Single(battle.Pickups);
        Assert.True(BossBattle.Room.Contains(pickup));
        Assert.True(pickup.Y > battle.BossPosition.Y + 82);
        GoTo(battle, pickup);
        Assert.Equal(1, battle.Ammo);
        Assert.Equal(2, battle.RunesCollected);
        Assert.Equal(2, battle.Health);
    }

    [Fact]
    public void WarningPrecedesVisibleFastBoltAndLocksItsAim()
    {
        var battle = NewBattle();
        battle.Update(2.3f, Direction.None);
        Assert.Equal(BossAttackPhase.Warning, battle.AttackPhase);
        Assert.Empty(battle.EnemyShots);
        Assert.Equal(3, battle.PlayerHealth);
        var target = battle.PlayerPosition;
        battle.Update(.2f, Direction.Left);
        Assert.True(Vector2.Dot(Vector2.Normalize(target - battle.AttackOrigin), battle.AttackDirection) > .999f);
        battle.Update(.3f, Direction.Left);
        var shot = Assert.Single(battle.EnemyShots);
        Assert.True(shot.Velocity.Length() >= 400);
        Assert.True(Vector2.Dot(Vector2.Normalize(shot.Velocity), battle.AttackDirection) > .999f);
        battle.Update(.8f, Direction.Left);
        Assert.Equal(3, battle.PlayerHealth);
    }

    [Fact]
    public void SpreadWarnsAllLanesAndStandingStillEventuallyLoses()
    {
        var battle = NewBattle();
        while (!(battle.AttackPhase == BossAttackPhase.Warning && battle.AttackIsSpread))
        {
            battle.Update(Dt, Direction.None);
        }

        var lanes = battle.WarningLanes.Count;
        var warning = battle.Signature.WarningSeconds;
        Assert.True(lanes > 3);
        battle.Update(warning + .02f, Direction.None);
        Assert.Equal(lanes, battle.EnemyShots.Count(s => s.Attack == BossAttackId.FallingGate));
        for (var i = 0; i < 1800 && battle.Result == BossBattleResult.Active; i++)
        {
            battle.Update(Dt, Direction.None);
        }

        Assert.Equal(BossBattleResult.Defeat, battle.Result);
        Assert.Equal(0, battle.PlayerHealth);
        Assert.False(battle.TryFire());
    }

    [Fact]
    public void JumpAvoidsAProjectileButNotLaterAttacks()
    {
        var battle = NewBattle();
        while (battle.EnemyShots.Count == 0)
        {
            battle.Update(Dt, Direction.None);
        }

        while (Vector2.Distance(battle.EnemyShots[0].Position, battle.PlayerPosition) > 160)
        {
            battle.Update(Dt, Direction.None);
        }

        Assert.True(battle.Jump.TryStart());
        battle.Update(.4f, Direction.None);
        Assert.Equal(3, battle.PlayerHealth);
        Assert.Empty(battle.EnemyShots);
        battle.Update(3f, Direction.None);
        Assert.True(battle.PlayerHealth < 3);
    }

    [Fact]
    public void FastCrossingPlayerCannotTunnelThroughEnemyProjectile()
    {
        var battle = new BossBattle(3, 30000, new JumpState());
        while (battle.EnemyShots.Count == 0)
        {
            battle.Update(Dt, Direction.None);
        }

        while (battle.EnemyShots.Count > 0 && battle.EnemyShots[0].Position.Y < battle.PlayerPosition.Y - 4)
        {
            battle.Update(Dt, Direction.None);
        }
        // A single fixed step crosses the entire arena while the bolt is nearby.
        battle.Update(Dt, Direction.Right);
        Assert.Equal(2, battle.PlayerHealth);
        Assert.Empty(battle.EnemyShots);
    }

    [Fact]
    public void BossRequiresAtLeastThreeHitsAndRoomKeepsPlayerInside()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => new BossBattle(2, 240, new JumpState()));
        var battle = NewBattle();
        Move(battle, Direction.Left, 300);
        Assert.Equal(BossBattle.Room.Left + 42, battle.PlayerPosition.X);
        Assert.Equal(3, battle.Health);
        Assert.Equal(BossBattleResult.Active, battle.Result);
    }

    [Theory]
    [InlineData(3, 1)]
    [InlineData(4, 1)]
    [InlineData(5, 1)]
    [InlineData(6, 1)]
    [InlineData(4, 2)]
    [InlineData(4, 3)]
    [InlineData(5, 4)]
    [InlineData(5, 5)]
    [InlineData(5, 6)]
    [InlineData(6, 7)]
    [InlineData(6, 8)]
    [InlineData(6, 9)]
    [InlineData(6, 10)]
    public void BattleCanBeWonWithDroppedFireAfterAMiss(int bossHealth, int level)
    {
        var battle = new BossBattle(bossHealth, 240, new JumpState(), level);
        var missed = false;
        for (var i = 0; i < 7200 && battle.Result == BossBattleResult.Active; i++)
        {
            foreach (var shot in battle.EnemyShots)
            {
                if (Vector2.Distance(shot.Position, battle.PlayerPosition) < 120)
                {
                    battle.Jump.TryStart();
                }
            }

            var target = battle.PlayerPosition;
            if (battle.Ammo == 0 && battle.Pickups.Count > 0)
            {
                target = battle.Pickups[0];
            }
            else if (battle.Ammo > 0)
            {
                if (!missed)
                {
                    battle.Face(Direction.Down);
                    Assert.True(battle.TryFire());
                    missed = true;
                }
                else
                {
                    var travelTime = Math.Max(0, battle.PlayerPosition.Y - battle.BossPosition.Y - 76) / 720f;
                    target = new Vector2(640 + (float)Math.Sin((battle.Age + travelTime) * .8f) * 105,
                        Math.Max(380, battle.PlayerPosition.Y));
                    if (Math.Abs(battle.PlayerPosition.X - target.X) < 10 && battle.PlayerPosition.Y >= 350)
                    {
                        battle.Face(Direction.Up);
                        Assert.True(battle.TryFire());
                    }
                }
            }
            var delta = target - battle.PlayerPosition;
            var direction = Math.Abs(delta.X) > 8 ? (delta.X < 0 ? Direction.Left : Direction.Right)
                : Math.Abs(delta.Y) > 8 ? (delta.Y < 0 ? Direction.Up : Direction.Down) : Direction.None;
            battle.Update(Dt, direction);
        }
        Assert.True(missed);
        Assert.Equal(BossBattleResult.Victory, battle.Result);
        Assert.Equal(0, battle.Health);
        Assert.Equal(bossHealth, battle.HitsLanded);
        Assert.True(battle.RunesCollected >= bossHealth + 1);
    }

    [Fact]
    public void VictoryClearsHazardsAndAdvancesOnlyTheVictoryClock()
    {
        var battle = new BossBattle(3, 240, new JumpState(), 1);
        var hazardPresentOnWinningStep = false;
        var laserPresentOnWinningStep = false;
        for (var i = 0; i < 7200 && battle.Result == BossBattleResult.Active; i++)
        {
            foreach (var shot in battle.EnemyShots)
            {
                if (Vector2.Distance(shot.Position, battle.PlayerPosition) < 120)
                    battle.Jump.TryStart();
            }

            var target = battle.PlayerPosition;
            if (battle.Ammo == 0 && battle.Pickups.Count > 0)
                target = battle.Pickups[0];
            else if (battle.Ammo > 0)
            {
                var travelTime = Math.Max(0, battle.PlayerPosition.Y - battle.BossPosition.Y - 76) / 720f;
                target = new Vector2(640 + (float)Math.Sin((battle.Age + travelTime) * .8f) * 105,
                    Math.Max(380, battle.PlayerPosition.Y));
                if (Math.Abs(battle.PlayerPosition.X - target.X) < 10 && battle.PlayerPosition.Y >= 350)
                {
                    battle.Face(Direction.Up);
                    Assert.True(battle.TryFire());
                }
            }
            var delta = target - battle.PlayerPosition;
            var direction = Math.Abs(delta.X) > 8 ? (delta.X < 0 ? Direction.Left : Direction.Right)
                : Math.Abs(delta.Y) > 8 ? (delta.Y < 0 ? Direction.Up : Direction.Down) : Direction.None;
            if (battle.Health == 1 && battle.Shots.Count > 0 && battle.Lasers.Count == 0)
            {
                InjectLaser(battle, new BossLaser(new Vector2(350, 100), Vector2.UnitX, 1f));
                PrivateList<BossZone>(battle, "_zones").Add(new BossZone(new Vector2(400, 130), 35, 10, 1, BossAttackId.Tombfall));
                PrivateList<BossRing>(battle, "_rings").Add(new BossRing(new Vector2(400, 130), 30, 0, 0, 1, 10, BossAttackId.EchoRings));
                PrivateList<BossPendingAttack>(battle, "_pendingAttacks").Add(new BossPendingAttack(
                    new BossAttackLane(new Vector2(400, 130), Vector2.UnitY, BossAttackStyle.Spear), BossAttackId.RoyalLances, 10));
                PrivateList<BossShot>(battle, "_enemyShots").Add(new BossShot(new Vector2(400, 130), Vector2.Zero));
            }
            var hazardPresent = battle.EnemyShots.Count > 0 || battle.Zones.Count > 0;
            var laserPresent = battle.Lasers.Count > 0;
            battle.Update(Dt, direction);
            if (battle.Result == BossBattleResult.Victory)
            {
                hazardPresentOnWinningStep = hazardPresent;
                laserPresentOnWinningStep = laserPresent;
            }
        }

        Assert.Equal(BossBattleResult.Victory, battle.Result);
        Assert.True(hazardPresentOnWinningStep);
        Assert.True(laserPresentOnWinningStep);
        Assert.Empty(battle.EnemyShots);
        Assert.Empty(battle.Lasers);
        Assert.Empty(battle.Zones);
        Assert.Empty(battle.Rings);
        Assert.Empty(battle.PendingAttacks);
        Assert.Empty(battle.Shots);
        Assert.Empty(battle.AttackDirections);
        Assert.Equal(BossAttackPhase.Waiting, battle.AttackPhase);
        Assert.False(battle.IsMoving);
        var age = battle.Age;
        var victoryAge = battle.VictoryAge;
        var playerPosition = battle.PlayerPosition;
        var bossPosition = battle.BossPosition;
        var playerHealth = battle.PlayerHealth;
        battle.Update(2f, Direction.Right);
        Assert.Equal(victoryAge + 2f, battle.VictoryAge);
        Assert.Equal(age, battle.Age);
        Assert.Equal(playerPosition, battle.PlayerPosition);
        Assert.Equal(bossPosition, battle.BossPosition);
        Assert.Equal(playerHealth, battle.PlayerHealth);
        Assert.Empty(battle.EnemyShots);
        Assert.False(battle.TryFire());
    }

    [Theory]
    [InlineData(2, BossAttackStyle.Laser)]
    [InlineData(4, BossAttackStyle.Hammer)]
    public void SpecialWeaponsWarnBeforeFiring(int level, BossAttackStyle style)
    {
        var battle = new BossBattle(3, 240, new JumpState(), level);
        for (var i = 0; i < 600 &&
            !(battle.AttackPhase == BossAttackPhase.Warning && battle.AttackStyle == style); i++)
        {
            if (battle.EnemyShots.Any(s => Vector2.Distance(s.Position, battle.PlayerPosition) < 120))
                battle.Jump.TryStart();
            battle.Update(Dt, Direction.None);
        }
        Assert.Equal(BossAttackPhase.Warning, battle.AttackPhase);
        Assert.Equal(style, battle.AttackStyle);
        var start = battle.Age;
        var warningSeconds = battle.Signature.WarningSeconds;
        var warned = Array.Empty<Vector2>();
        while (battle.AttackPhase == BossAttackPhase.Warning)
        {
            warned = battle.AttackDirections.ToArray();
            battle.Update(Dt, Direction.None);
        }
        Assert.InRange(battle.Age - start, warningSeconds - .02f, warningSeconds + .02f);
        if (style == BossAttackStyle.Laser)
        {
            Assert.Equal(warned.Length, battle.Lasers.Count);
            for (var i = 0; i < warned.Length; i++)
                Assert.True(Vector2.Dot(warned[i], battle.Lasers[i].Direction) > .999f);
        }
        else
        {
            var hammers = battle.EnemyShots.Where(s => s.Style == style).ToArray();
            Assert.Equal(warned.Length, hammers.Length + battle.PendingAttacks.Count);
            Assert.True(Vector2.Dot(warned[0], Vector2.Normalize(hammers[0].Velocity)) > .999f);
            var head = BossBattle.HammerHead(hammers[0].Position, hammers[0].Age);
            Assert.InRange(Vector2.Distance(head, hammers[0].Position), 34.99f, 35.01f);
            Assert.True(Vector2.Distance(head, BossBattle.HammerHead(hammers[0].Position, hammers[0].Age + .2f)) > 40);
        }
    }

    [Theory]
    [InlineData(false, 2)]
    [InlineData(true, 3)]
    public void SweepingAcrossAnActiveLaserHitsUnlessJumping(bool jump, int expectedHealth)
    {
        var battle = new BossBattle(3, 30000, new JumpState());
        battle.Update(Dt, Direction.Left);
        InjectLaser(battle, new BossLaser(new Vector2(640, 100), Vector2.UnitY, .4f));
        if (jump) Assert.True(battle.Jump.TryStart());
        battle.Update(Dt, Direction.Right);
        Assert.Equal(expectedHealth, battle.PlayerHealth);
        battle.Update(.5f, Direction.None);
        Assert.Empty(battle.Lasers);
    }

    [Fact]
    public void RotatingHammerHeadHitsOutsideItsCentralHub()
    {
        var battle = new BossBattle(3, 2700, new JumpState());
        battle.Update(Dt, Direction.Right);
        var shots = (List<BossShot>)typeof(BossBattle)
            .GetField("_enemyShots", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic)!
            .GetValue(battle)!;
        var center = new Vector2(650, 556);
        Assert.True(Vector2.Distance(center, battle.PlayerPosition) > 23f);
        Assert.True(Vector2.Distance(BossBattle.HammerHead(center, 0), battle.PlayerPosition) > 30f);
        shots.Add(new BossShot(center, Vector2.Zero, Style: BossAttackStyle.Hammer));
        battle.Update(Dt, Direction.None);
        Assert.Equal(2, battle.PlayerHealth);
    }

    private static void InjectLaser(BossBattle battle, BossLaser laser)
    {
        var lasers = (List<BossLaser>)typeof(BossBattle)
            .GetField("_lasers", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic)!
            .GetValue(battle)!;
        lasers.Add(laser);
    }

    private static List<T> PrivateList<T>(BossBattle battle, string field) =>
        (List<T>)typeof(BossBattle).GetField(field,
            System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic)!.GetValue(battle)!;

    [Theory]
    [InlineData(3, 6f)]
    [InlineData(7, 5.95f)]
    public void LongFramesSimulateNewWeaponsLikeFixedSteps(int level, float elapsed)
    {
        var longFrame = new BossBattle(3, 240, new JumpState(), level);
        var fixedSteps = new BossBattle(3, 240, new JumpState(), level);
        longFrame.Update(elapsed, Direction.None);
        for (var i = 0; i < (int)Math.Round(elapsed / Dt); i++) fixedSteps.Update(Dt, Direction.None);
        Assert.Equal(fixedSteps.Result, longFrame.Result);
        Assert.Equal(fixedSteps.PlayerHealth, longFrame.PlayerHealth);
        Assert.Equal(fixedSteps.Lasers.Count, longFrame.Lasers.Count);
        Assert.Equal(fixedSteps.EnemyShots.Count, longFrame.EnemyShots.Count);
        for (var i = 0; i < fixedSteps.EnemyShots.Count; i++)
        {
            Assert.Equal(fixedSteps.EnemyShots[i].Style, longFrame.EnemyShots[i].Style);
            Assert.InRange(Vector2.Distance(fixedSteps.EnemyShots[i].Position, longFrame.EnemyShots[i].Position), 0, .1f);
            Assert.InRange(Math.Abs(fixedSteps.EnemyShots[i].Age - longFrame.EnemyShots[i].Age), 0, .001f);
        }
    }

    [Fact]
    public void SignatureWarningsLockEveryOriginAndDelayedProjectileLane()
    {
        var battle = new BossBattle(3, 240, new JumpState(), 3);
        while (battle.AttackPhase != BossAttackPhase.Warning) battle.Update(Dt, Direction.None);
        var warned = battle.WarningLanes.ToArray();
        Assert.Equal(5, warned.Length);
        battle.Update(.2f, Direction.Left);
        Assert.Equal(warned, battle.WarningLanes);
        while (battle.AttackPhase == BossAttackPhase.Warning) battle.Update(Dt, Direction.Left);
        Assert.Single(battle.EnemyShots);
        Assert.Equal(4, battle.PendingAttacks.Count);
        battle.Update(.4f, Direction.None);
        Assert.Empty(battle.PendingAttacks);
        var shots = battle.EnemyShots.Where(s => s.Attack == BossAttackId.FeatherKnives).ToArray();
        Assert.Equal(warned.Length, shots.Length);
        for (var i = 0; i < shots.Length; i++)
        {
            Assert.True(Vector2.Dot(warned[i].Direction, Vector2.Normalize(shots[i].Velocity)) > .9999f);
            var expected = warned[i].Origin + shots[i].Velocity * shots[i].Age;
            Assert.InRange(Vector2.Distance(expected, shots[i].Position), 0, .1f);
        }
    }

    [Fact]
    public void LongFramePreservesAttackTimingAndProjectilePaths()
    {
        var longFrame = NewBattle();
        var fixedSteps = NewBattle();
        longFrame.Update(4.4f, Direction.None);
        for (var i = 0; i < 264; i++)
        {
            fixedSteps.Update(Dt, Direction.None);
        }

        Assert.Equal(fixedSteps.AttackPhase, longFrame.AttackPhase);
        Assert.Equal(fixedSteps.AttackPattern, longFrame.AttackPattern);
        Assert.Equal(fixedSteps.PlayerHealth, longFrame.PlayerHealth);
        Assert.Equal(fixedSteps.EnemyShots.Count, longFrame.EnemyShots.Count);
        for (var i = 0; i < fixedSteps.EnemyShots.Count; i++)
        {
            Assert.True(Vector2.Distance(fixedSteps.EnemyShots[i].Position, longFrame.EnemyShots[i].Position) < .1f);
        }
    }

    [Theory]
    [InlineData(2, 3.1f)]
    [InlineData(2, 4f)]
    [InlineData(3, 3.15f)]
    [InlineData(4, 3.4f)]
    [InlineData(9, 4.4f)]
    public void LongFramePreservesSpecialAttackSimulation(int level, float elapsed)
    {
        var longFrame = new BossBattle(3, 240, new JumpState(), level);
        var fixedSteps = new BossBattle(3, 240, new JumpState(), level);
        longFrame.Update(elapsed, Direction.None);
        var frames = (int)Math.Round(elapsed / Dt);
        for (var i = 0; i < frames; i++) fixedSteps.Update(Dt, Direction.None);

        Assert.Equal(fixedSteps.AttackPhase, longFrame.AttackPhase);
        Assert.Equal(fixedSteps.PlayerHealth, longFrame.PlayerHealth);
        Assert.Equal(fixedSteps.EnemyShots.Count, longFrame.EnemyShots.Count);
        for (var i = 0; i < fixedSteps.EnemyShots.Count; i++)
        {
            Assert.True(Vector2.Distance(fixedSteps.EnemyShots[i].Position, longFrame.EnemyShots[i].Position) < .1f);
            Assert.True(Vector2.Distance(fixedSteps.EnemyShots[i].Velocity, longFrame.EnemyShots[i].Velocity) < .1f);
        }
        Assert.Equal(fixedSteps.Zones.Count, longFrame.Zones.Count);
        for (var i = 0; i < fixedSteps.Zones.Count; i++)
        {
            Assert.True(Vector2.Distance(fixedSteps.Zones[i].Position, longFrame.Zones[i].Position) < .1f);
            Assert.InRange(Math.Abs(fixedSteps.Zones[i].WarningSeconds - longFrame.Zones[i].WarningSeconds), 0, .001f);
        }
    }

    [Theory]
    [InlineData(1)]
    [InlineData(2)]
    [InlineData(3)]
    [InlineData(4)]
    [InlineData(5)]
    [InlineData(6)]
    [InlineData(7)]
    [InlineData(8)]
    [InlineData(9)]
    [InlineData(10)]
    public void MovingAfterFirstWarningAvoidsEachGuardiansOpeningAtBaseSpeed(int level)
    {
        var battle = new BossBattle(3, 240, new JumpState(), level);
        for (var i = 0; i < 300 && battle.AttackPhase != BossAttackPhase.Warning; i++)
        {
            battle.Update(Dt, Direction.None);
        }

        Assert.Equal(BossAttackPhase.Warning, battle.AttackPhase);
        var health = battle.PlayerHealth;
        battle.Update(1.25f, Direction.Left);
        Assert.Equal(health, battle.PlayerHealth);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(11)]
    public void InvalidLevelIsRejected(int level) =>
        Assert.Throws<ArgumentOutOfRangeException>(() => new BossBattle(3, 240, new JumpState(), level));

    [Fact]
    public void GuardianStylesUseDistinctMechanics()
    {
        var styles = Enumerable.Range(1, 10)
            .Select(level => new BossBattle(3, 240, new JumpState(), level).AttackStyle).ToArray();
        Assert.Equal(BossAttackStyle.Key, styles[0]);
        Assert.Equal(10, styles.Distinct().Count());
        Assert.Equal(10, Enumerable.Range(1, 10)
            .Select(level => new BossBattle(3, 240, new JumpState(), level).BossName).Distinct().Count());
    }

    [Fact]
    public void EveryGuardianCyclesExactlyThreeExclusiveSignatureAttacks()
    {
        var signatures = new HashSet<BossAttackId>();
        for (var level = 1; level <= 10; level++)
        {
            var battle = new BossBattle(3, 240, new JumpState(), level);
            typeof(BossBattle).GetField("_invulnerable",
                System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic)!.SetValue(battle, 1000f);
            var attacks = new List<BossAttackId>();
            var previous = BossAttackPhase.Waiting;
            for (var i = 0; i < 1800 && attacks.Count < 4; i++)
            {
                battle.Update(Dt, Direction.None);
                if (battle.AttackPhase == BossAttackPhase.Warning && previous == BossAttackPhase.Waiting)
                    attacks.Add(battle.AttackId);
                previous = battle.AttackPhase;
            }
            Assert.Equal(4, attacks.Count);
            Assert.Equal(attacks[0], attacks[3]);
            Assert.Equal(battle.SignatureAttacks, attacks.Take(3));
            Assert.Equal(3, attacks.Take(3).Distinct().Count());
            foreach (var attack in attacks.Take(3)) Assert.True(signatures.Add(attack), $"{attack} is shared between guardians.");
        }
        Assert.Equal(30, signatures.Count);
    }

    public static IEnumerable<object[]> AllSignatures =>
        Enum.GetValues<BossAttackId>().Select(attack => new object[] { attack });

    [Theory]
    [MemberData(nameof(AllSignatures))]
    public void EverySignatureIsTelegraphedFiresAndExpiresWithBoundedHazards(BossAttackId attack)
    {
        var battle = new BossBattle(3, 240, new JumpState(), (int)attack / 3 + 1);
        SetPrivate(battle, "_attackCount", (int)attack % 3);
        SetPrivate(battle, "_invulnerable", 1000f);
        battle.Update(2.22f, Direction.None);
        Assert.Equal(attack, battle.AttackId);
        Assert.Equal(BossAttackPhase.Warning, battle.AttackPhase);
        Assert.Empty(battle.EnemyShots);
        Assert.Empty(battle.Zones);
        Assert.Empty(battle.Rings);
        Assert.Empty(battle.Lasers);
        Assert.True(battle.WarningLanes.Count + battle.WarningMarks.Count > 0 ||
            attack is BossAttackId.EchoRings or BossAttackId.Eclipse);
        Assert.InRange(battle.Signature.WarningSeconds, .55f, 1.2f);
        for (var i = 0; i < 120 && battle.AttackPhase == BossAttackPhase.Warning; i++)
            battle.Update(Dt, Direction.None);
        Assert.Equal(BossAttackPhase.Waiting, battle.AttackPhase);
        Assert.True(battle.EnemyShots.Count + battle.Zones.Count + battle.Rings.Count +
            battle.Lasers.Count + battle.PendingAttacks.Count > 0);
        SetPrivate(battle, "_attackTimer", 100f);
        for (var i = 0; i < 420; i++)
        {
            battle.Update(Dt, Direction.None);
            Assert.InRange(battle.EnemyShots.Count + battle.PendingAttacks.Count, 0, 100);
            Assert.All(battle.EnemyShots, shot =>
            {
                Assert.True(float.IsFinite(shot.Position.X) && float.IsFinite(shot.Position.Y));
                Assert.True(BossBattle.Room.Contains(shot.Position));
            });
        }
        Assert.Empty(battle.EnemyShots);
        Assert.Empty(battle.Zones);
        Assert.Empty(battle.Rings);
        Assert.Empty(battle.Lasers);
        Assert.Empty(battle.PendingAttacks);
    }

    [Theory]
    [InlineData(BossAttackId.Firebrand, BossAttackStyle.Axe)]
    [InlineData(BossAttackId.BloodSickles, BossAttackStyle.Sickle)]
    public void ReturningWeaponsReverseOnceAndKeepTheirIdentity(BossAttackId attack, BossAttackStyle style)
    {
        var battle = NewBattle();
        PrivateList<BossShot>(battle, "_enemyShots").Add(new BossShot(new Vector2(640, 350),
            new Vector2(100, 0), Style: style, Age: .64f, Attack: attack));
        battle.Update(.03f, Direction.None);
        var returning = Assert.Single(battle.EnemyShots);
        Assert.True(returning.Velocity.X < 0);
        Assert.Equal(attack, returning.Attack);
        battle.Update(.1f, Direction.None);
        Assert.True(Assert.Single(battle.EnemyShots).Velocity.X < 0);
    }

    [Theory]
    [InlineData(BossAttackId.BoneWheel, BossAttackStyle.Bone, 6)]
    [InlineData(BossAttackId.Starfall, BossAttackStyle.Star, 3)]
    public void SplittingWeaponsProduceDistinctSecondaryTrajectoriesOnlyOnce(BossAttackId attack,
        BossAttackStyle style, int count)
    {
        var battle = NewBattle();
        PrivateList<BossShot>(battle, "_enemyShots").Add(new BossShot(new Vector2(640, 350),
            new Vector2(0, 100), Style: style, Age: .69f, Attack: attack));
        battle.Update(Dt, Direction.None);
        Assert.Equal(count, battle.EnemyShots.Count);
        Assert.Equal(count, battle.EnemyShots.Select(s => s.Velocity).Distinct().Count());
        Assert.All(battle.EnemyShots, s => Assert.True(s.Secondary));
        battle.Update(.8f, Direction.Left);
        Assert.InRange(battle.EnemyShots.Count, 0, count);
    }

    [Fact]
    public void BallLightningReflectsOffWallsInsteadOfDisappearing()
    {
        var battle = NewBattle();
        PrivateList<BossShot>(battle, "_enemyShots").Add(new BossShot(
            new Vector2(BossBattle.Room.Right - 2, 300), new Vector2(300, 0),
            Style: BossAttackStyle.ElectricOrb, Attack: BossAttackId.BallLightning, Bounces: 2));
        battle.Update(Dt, Direction.None);
        var bounced = Assert.Single(battle.EnemyShots);
        Assert.True(bounced.Velocity.X < 0);
        Assert.Equal(1, bounced.Bounces);
        Assert.True(BossBattle.Room.Contains(bounced.Position));
    }

    [Fact]
    public void SeekingEyeTracksBrieflyThenCommitsToAFasterCharge()
    {
        var battle = NewBattle();
        PrivateList<BossShot>(battle, "_enemyShots").Add(new BossShot(
            new Vector2(400, 180), new Vector2(190, 0), Style: BossAttackStyle.Eye, Attack: BossAttackId.SeekingEye));
        battle.Update(.1f, Direction.None);
        var tracking = Assert.Single(battle.EnemyShots);
        Assert.True(tracking.Velocity.Y > 0);
        Assert.InRange(tracking.Velocity.Length(), 189.9f, 190.1f);
        battle.Update(1.32f, Direction.None);
        var charging = Assert.Single(battle.EnemyShots);
        Assert.InRange(charging.Velocity.Length(), 379.9f, 380.1f);
        var direction = Vector2.Normalize(charging.Velocity);
        battle.Update(.1f, Direction.Right);
        Assert.True(Vector2.Dot(direction, Vector2.Normalize(Assert.Single(battle.EnemyShots).Velocity)) > .9999f);
    }

    [Theory]
    [InlineData(false, 2)]
    [InlineData(true, 3)]
    public void GroundRupturesWarnBeforeDamageAndCanBeJumped(bool jumping, int expectedHealth)
    {
        var battle = NewBattle();
        PrivateList<BossZone>(battle, "_zones").Add(new BossZone(battle.PlayerPosition, 35, .2f, .3f, BossAttackId.FaultLine));
        battle.Update(.1f, Direction.None);
        Assert.Equal(3, battle.PlayerHealth);
        if (jumping) Assert.True(battle.Jump.TryStart());
        battle.Update(.2f, Direction.None);
        Assert.Equal(expectedHealth, battle.PlayerHealth);
    }

    [Fact]
    public void VoidMineArmsThenWarnsAgainBeforeItsProximityBurst()
    {
        var battle = NewBattle();
        PrivateList<BossZone>(battle, "_zones").Add(new BossZone(battle.PlayerPosition, 45, .05f, 3, BossAttackId.VoidMines));
        battle.Update(.1f, Direction.None);
        var mine = Assert.Single(battle.Zones);
        Assert.True(mine.Triggered);
        Assert.True(mine.WarningSeconds > .5f);
        Assert.Equal(3, battle.PlayerHealth);
        Assert.Empty(battle.EnemyShots);
        battle.Update(.3f, Direction.Left);
        Assert.Equal(3, battle.PlayerHealth);
        Assert.Empty(battle.EnemyShots);
        battle.Update(.4f, Direction.Left);
        Assert.Equal(3, battle.PlayerHealth);
        Assert.NotEmpty(battle.EnemyShots);
    }

    [Theory]
    [InlineData(false, false, 2)]
    [InlineData(true, false, 3)]
    [InlineData(false, true, 3)]
    public void SonicRingDamagesOnlyTheWaveAndRespectsItsGapAndJump(bool jumping, bool gap, int expectedHealth)
    {
        var battle = NewBattle();
        PrivateList<BossRing>(battle, "_rings").Add(new BossRing(new Vector2(640, 390), 200, 0,
            gap ? MathHelper.PiOver2 : 0, .9f, 1, BossAttackId.EchoRings));
        if (jumping) Assert.True(battle.Jump.TryStart());
        battle.Update(Dt, Direction.None);
        Assert.Equal(expectedHealth, battle.PlayerHealth);
    }

    [Fact]
    public void FastPlayerCannotTunnelThroughAnExpandingRing()
    {
        var battle = new BossBattle(3, 30000, new JumpState());
        PrivateList<BossRing>(battle, "_rings").Add(new BossRing(new Vector2(520, 590), 80, 10,
            MathHelper.PiOver2, .9f, 1, BossAttackId.EchoRings));
        battle.Update(Dt, Direction.Left);
        Assert.Equal(2, battle.PlayerHealth);
    }

    private static void SetPrivate<T>(BossBattle battle, string field, T value) =>
        typeof(BossBattle).GetField(field, System.Reflection.BindingFlags.Instance |
            System.Reflection.BindingFlags.NonPublic)!.SetValue(battle, value);

    [Fact]
    public void MirrorAmbushTelegraphsThreeDifferentFiringOrigins()
    {
        var battle = new BossBattle(3, 240, new JumpState(), 2);
        for (var i = 0; i < 600 && !(battle.AttackPhase == BossAttackPhase.Warning &&
            battle.AttackId == BossAttackId.MirrorAmbush); i++) battle.Update(Dt, Direction.None);
        Assert.Equal(BossAttackId.MirrorAmbush, battle.AttackId);
        var lanes = battle.WarningLanes.ToArray();
        Assert.Equal(3, lanes.Length);
        Assert.Equal(3, lanes.Select(l => l.Origin).Distinct().Count());
        var target = battle.PlayerPosition;
        foreach (var lane in lanes)
            Assert.True(Vector2.Dot(Vector2.Normalize(target - lane.Origin), lane.Direction) > .9999f);
        battle.Update(.3f, Direction.Left);
        Assert.Equal(lanes, battle.WarningLanes);
    }

    [Fact]
    public void VeilWardenCurvingShotsFollowTheirWarnedPaths()
    {
        var battle = new BossBattle(3, 240, new JumpState(), 2);
        for (var i = 0; i < 600 &&
            !(battle.AttackPhase == BossAttackPhase.Warning && battle.AttackId == BossAttackId.MirrorScythes); i++)
        {
            battle.Update(Dt, Direction.None);
        }
        Assert.Equal(BossAttackStyle.Crescent, battle.AttackStyle);
        Assert.Equal(BossAttackPhase.Warning, battle.AttackPhase);
        Vector2 direction = Vector2.Zero;
        var speed = battle.WarningShotSpeed * battle.WarningLanes[0].SpeedScale;
        var turnRate = battle.WarningTurnRate(0);
        Assert.True(turnRate > 0);
        Assert.True(battle.WarningTurnRate(1) < 0);
        while (!battle.EnemyShots.Any(shot => shot.Style == BossAttackStyle.Crescent))
        {
            direction = battle.AttackDirections[0];
            battle.Update(Dt, Direction.None);
        }
        var origin = battle.AttackOrigin;
        var firedAt = battle.Age;
        var first = battle.EnemyShots.First(shot => shot.Style == BossAttackStyle.Crescent);
        var firedDirection = Vector2.Normalize(first.Velocity);
        Assert.True(Vector2.Dot(direction, firedDirection) > .9999f);
        Assert.True(Vector2.Distance(first.Position,
            origin + BossBattle.PredictShotOffset(firedDirection, speed, turnRate, 0f)) < .1f);

        battle.Update(.25f, Direction.None);
        var later = battle.EnemyShots.First(shot => shot.Style == BossAttackStyle.Crescent);
        var expected = origin + BossBattle.PredictShotOffset(firedDirection, speed, turnRate, battle.Age - firedAt);
        Assert.True(Vector2.Distance(expected, later.Position) < .1f);
        Assert.True(Vector2.Distance(Vector2.Normalize(later.Velocity), firedDirection) > .1f);
    }

    [Fact]
    public void IronKeyAcceleratesAlongItsWarnedLane()
    {
        var battle = new BossBattle(3, 240, new JumpState(), 1);
        while (battle.AttackPhase != BossAttackPhase.Warning) battle.Update(Dt, Direction.None);
        Vector2[] warned = Array.Empty<Vector2>();
        while (battle.EnemyShots.Count == 0)
        {
            warned = battle.AttackDirections.ToArray();
            battle.Update(Dt, Direction.None);
        }
        var first = battle.EnemyShots[0];
        Assert.True(Vector2.Dot(warned[0], Vector2.Normalize(first.Velocity)) > .9999f);
        battle.Update(.2f, Direction.Left);
        var later = battle.EnemyShots[0];
        Assert.True(later.Velocity.Length() > first.Velocity.Length());
        Assert.True(Vector2.Dot(Vector2.Normalize(first.Velocity), Vector2.Normalize(later.Velocity)) > .9999f);
    }

    [Fact]
    public void MeteorCrownWarnsEveryImpactAndBurstsAfterLanding()
    {
        var battle = new BossBattle(3, 240, new JumpState(), 10);
        while (battle.AttackPhase != BossAttackPhase.Warning) battle.Update(Dt, Direction.None);
        var marks = battle.WarningMarks.ToArray();
        Assert.Equal(3, marks.Length);
        Assert.Empty(battle.EnemyShots);
        battle.Update(.3f, Direction.Left);
        Assert.Equal(marks, battle.WarningMarks);
        while (battle.AttackPhase == BossAttackPhase.Warning) battle.Update(Dt, Direction.Left);
        Assert.Equal(marks, battle.Zones);
        Assert.Empty(battle.EnemyShots);
        battle.Update(Dt, Direction.Left);
        var burst = battle.EnemyShots.Where(s => s.Attack == BossAttackId.MeteorCrown).ToArray();
        Assert.Equal(6, burst.Length);
        Assert.All(burst, s => Assert.InRange(Vector2.Distance(s.Position, marks[0].Position), 0, 5));
        Assert.Equal(6, burst.Select(s => s.Velocity).Distinct().Count());
    }

    [Fact]
    public void ConfirmedProjectileHitRecordsIncomingDirection()
    {
        var battle = NewBattle();
        while (battle.EnemyShots.Count == 0) battle.Update(Dt, Direction.None);
        var direction = Vector2.Normalize(battle.EnemyShots[0].Velocity);
        while (battle.PlayerHealth == 3) battle.Update(Dt, Direction.None);
        Assert.True(Vector2.Dot(direction, battle.PlayerHitDirection) > .9999f);
    }

    [Fact]
    public void ConfirmedContactHitRecordsDirectionAwayFromGuardian()
    {
        var battle = NewBattle();
        for (var i = 0; i < 160 && battle.PlayerHealth == 3; i++)
        {
            var delta = battle.BossPosition - battle.PlayerPosition;
            var movement = Math.Abs(delta.X) > 20
                ? (delta.X < 0 ? Direction.Left : Direction.Right)
                : Direction.Up;
            battle.Update(Dt, movement);
        }
        Assert.Equal(2, battle.PlayerHealth);
        Assert.True(Vector2.Dot(Vector2.Normalize(battle.PlayerPosition - battle.BossPosition),
            battle.PlayerHitDirection) > .9999f);
    }

    [Fact]
    public void AvoidedProjectileDoesNotSetHitDirection()
    {
        var battle = NewBattle();
        while (battle.EnemyShots.Count == 0) battle.Update(Dt, Direction.None);
        while (Vector2.Distance(battle.EnemyShots[0].Position, battle.PlayerPosition) > 160)
            battle.Update(Dt, Direction.None);
        Assert.True(battle.Jump.TryStart());
        battle.Update(.4f, Direction.None);
        Assert.Equal(3, battle.PlayerHealth);
        Assert.Equal(Vector2.Zero, battle.PlayerHitDirection);
    }

    private static BossBattle NewBattle() => new BossBattle(3, 240, new JumpState());

    private static void CollectInitial(BossBattle battle)
    {
        Move(battle, Direction.Left, 40);
        Move(battle, Direction.Up, 40);
    }

    private static void GoTo(BossBattle battle, Vector2 target)
    {
        for (var i = 0; i < 600 && Vector2.Distance(battle.PlayerPosition, target) >= 40; i++)
        {
            var delta = target - battle.PlayerPosition;
            var direction = Math.Abs(delta.X) > 10 ? (delta.X < 0 ? Direction.Left : Direction.Right)
                : delta.Y < 0 ? Direction.Up : Direction.Down;
            battle.Update(Dt, direction);
        }
    }

    private static void Move(BossBattle battle, Direction direction, int frames)
    {
        for (var i = 0; i < frames; i++)
        {
            battle.Update(Dt, direction);
        }
    }
}
