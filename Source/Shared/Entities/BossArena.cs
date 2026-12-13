using System;
using Lost.Shared.Entities.Characters;
using Lost.Shared.Helper;
using Lost.Shared.Level;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Lost.Shared.Entities;

internal static class BossArena
{
    public static void Draw(GamePropertyBag bag, BossBattle battle, LevelType level, WizardHitReaction hitReaction)
    {
        var batch = bag.SpriteBatch;
        var content = bag.Content;
        var room = BossBattle.Room;
        var tint = (int)level switch
        {
            1 => Color.Goldenrod,
            2 => Color.Turquoise,
            3 => Color.MediumPurple,
            4 => Color.YellowGreen,
            5 => Color.OrangeRed,
            6 => Color.Aquamarine,
            7 => Color.Crimson,
            8 => Color.SkyBlue,
            9 => Color.Orchid,
            _ => Color.OrangeRed
        };
        batch.Begin(SpriteSortMode.Deferred, BlendState.AlphaBlend, SamplerState.LinearClamp,
            DepthStencilState.None, RasterizerState.CullNone, null, bag.Camera2D.GetViewTransformationMatrix());
        batch.Draw(content.UiPixel, new Rectangle(0, 0, 1280, 768), new Color(8, 10, 20));
        for (var y = 0; y < 5; y++)
        {
            for (var x = 0; x < 5; x++)
            {
                batch.Draw(content.Ground, new Rectangle(room.X + x * 120, room.Y + y * 120, 120, 120),
                    new Color(135, 135, 150));
            }
        }
        Border(batch, content.UiPixel, room, new Color(108, 89, 72), 10);
        Border(batch, content.UiPixel, new Rectangle(room.X + 11, room.Y + 11, room.Width - 22, room.Height - 22),
            tint * .6f, 3);

        if (battle.AttackPhase == BossAttackPhase.Warning)
        {
            foreach (var lane in battle.WarningLanes)
            {
                DrawLaneWarning(batch, content, lane, battle.WarningShotSpeed, room, tint);
            }
            foreach (var mark in battle.WarningMarks) DrawZone(batch, content, mark, battle.Age, true);
            if (battle.AttackId == BossAttackId.EchoRings)
                DrawRing(batch, content.FireGlow, new BossRing(battle.AttackOrigin, 90, 0,
                    (float)Math.Atan2(battle.AttackDirection.Y, battle.AttackDirection.X) + .75f,
                    .95f, 1, BossAttackId.EchoRings), tint, .35f);
            if (battle.AttackId == BossAttackId.Eclipse)
            {
                var target = battle.AttackTarget - room.Center.ToVector2();
                DrawRing(batch, content.FireGlow, new BossRing(room.Center.ToVector2(), 280, 0,
                    (float)Math.Atan2(target.Y, target.X) + .6f, 1, 1, BossAttackId.Eclipse), tint, .4f);
            }
        }
        foreach (var pending in battle.PendingAttacks)
            DrawLaneWarning(batch, content, pending.Lane, battle.WarningShotSpeed, room, tint);
        foreach (var zone in battle.Zones) DrawZone(batch, content, zone, battle.Age, false);
        foreach (var ring in battle.Rings) DrawRing(batch, content.FireGlow, ring, tint, .8f);
        foreach (var laser in battle.Lasers)
        {
            var length = RayLength(laser.Origin, laser.Direction, room);
            var beamColor = laser.Attack == BossAttackId.VeilLances ? Color.Turquoise : Color.DeepSkyBlue;
            DrawBeam(batch, content.UiPixel, laser.Origin, laser.Direction, length, 28, beamColor * .35f);
            if (laser.Attack == BossAttackId.ThunderColumns)
            {
                var previous = laser.Origin;
                var side = new Vector2(-laser.Direction.Y, laser.Direction.X);
                for (var distance = 20f; distance <= length; distance += 20)
                {
                    var point = laser.Origin + laser.Direction * distance +
                        side * (float)Math.Sin(distance * .27f + battle.Age * 40) * 8;
                    var segment = point - previous;
                    DrawBeam(batch, content.UiPixel, previous, Vector2.Normalize(segment), segment.Length(), 5, Color.White);
                    previous = point;
                }
            }
            else
            {
                DrawBeam(batch, content.UiPixel, laser.Origin, laser.Direction, length, 12, beamColor * .9f);
                DrawBeam(batch, content.UiPixel, laser.Origin, laser.Direction, length, 4, Color.White);
            }
        }
        foreach (var pickup in battle.Pickups)
        {
            var age = battle.Age + pickup.X * .01f;
            var flame = pickup + new Vector2(0, -8 + (float)Math.Sin(age * 3f) * 3f);
            batch.Draw(content.FireGlow, new Rectangle((int)pickup.X - 30, (int)pickup.Y + 20, 60, 16),
                Color.Black * .4f);
            batch.Draw(content.FireGlow, Centered(flame, 100), Color.Goldenrod * .35f);
            var pickupFrame = (int)(age * 9f) % 4;
            batch.Draw(content.BossEffects, flame, new Rectangle(pickupFrame * 384, 512, 384, 512),
                Color.White, 0f, new Vector2(195, 285), .30f, SpriteEffects.None, 0f);
        }
        if (battle.HeartPickup is Vector2 heart)
        {
            var bob = (float)Math.Sin(battle.Age * 3f) * 3f;
            var center = heart + new Vector2(0, -8 + bob);
            batch.Draw(content.FireGlow, new Rectangle((int)heart.X - 30, (int)heart.Y + 20, 60, 16),
                Color.Black * .4f);
            batch.Draw(content.FireGlow, Centered(center, 95), Color.Crimson * .45f);
            batch.Draw(content.HeartPickup, Centered(center, 65), Color.White);
        }

        var boss = battle.BossPosition;
        var shatter = battle.Result == BossBattleResult.Victory
            ? MathHelper.Clamp(battle.VictoryAge / 2f, 0f, 1f) : 0f;
        batch.Draw(content.FireGlow, new Rectangle((int)boss.X - 80, (int)boss.Y + 55, 160, 45),
            Color.Black * (.65f * (1f - shatter)));
        batch.Draw(content.FireGlow, Centered(boss, 250), tint * (.28f * (1f - shatter)));
        var breath = 1f + .035f * (float)Math.Sin(battle.Age * 2.8f);
        var bossFrame = (int)(battle.Age / .04f) % 16;
        var bossSource = new Rectangle(bossFrame % 8 * 256, bossFrame / 8 * 256, 256, 256);
        if (shatter < 1f)
        {
            var bossColor = shatter > 0 ? Color.Lerp(Color.White, Color.Gold, shatter) *
                Math.Max(0f, 1f - battle.VictoryAge / .45f)
                : battle.HitFlashSeconds > 0 ? Color.Salmon : Color.White;
            var tremble = shatter > 0 ? new Vector2((float)Math.Sin(battle.VictoryAge * 61f) * 6f * (1f - shatter), 0)
                : Vector2.Zero;
            batch.Draw(content.BossGuardians[Math.Clamp((int)level - 1, 0, 9)], boss + new Vector2(0, -5) + tremble,
                bossSource, bossColor, .025f * (float)Math.Sin(battle.Age * 1.7f), new Vector2(128, 128),
                240f / 256f * breath * (1f + shatter * .18f), SpriteEffects.None, 0);
        }
        if (battle.Result == BossBattleResult.Victory && shatter < 1f)
        {
            DrawShatter(batch, content, content.BossGuardians[Math.Clamp((int)level - 1, 0, 9)],
                bossSource, boss, tint, battle.VictoryAge, shatter);
        }

        foreach (var shot in battle.Shots)
        {
            FireballVisual.Draw(batch, content.Fireball, content.FireGlow, shot.Position, shot.Velocity,
                65f, battle.Age, 0, false);
        }
        foreach (var shot in battle.EnemyShots)
        {
            DrawEnemyShot(batch, content, shot, level, battle.Age);
        }

        var player = battle.PlayerPosition;
        batch.Draw(content.FireGlow, new Rectangle((int)player.X - 29, (int)player.Y + 27, 58, 20),
            Color.Black * .5f);
        var ground = Centered(player, 100);
        var wizard = battle.Jump.VisualBounds(CharacterVisuals.Bounds(ground));
        var frame = battle.IsMoving ? (int)(battle.Age / .04f) % 16 : 0;
        var source = new Rectangle(frame % 8 * 256, frame / 8 * 256, 256, 256);
        var playerTint = battle.InvulnerableSeconds > 0 ? Color.White * .8f : Color.White;
        hitReaction.DrawBurst(batch, content.FireGlow, content.PickupSparkle, wizard);
        var playerAnchor = new Vector2(wizard.Center.X, wizard.Bottom) + hitReaction.Offset;
        var playerScale = new Vector2(wizard.Width / 256f, wizard.Height / 256f);
        batch.Draw(content.Wizard, playerAnchor, source, hitReaction.Tint(playerTint), hitReaction.Angle,
            new Vector2(128, 256), playerScale, SpriteEffects.None, 0f);
        Wizard.DrawStaffFlame(batch, content.Fireball, playerAnchor, playerScale, hitReaction.Angle, battle.Age);

        UiChrome.Label(bag, new Rectangle(365, 16, 550, 58),
            $"{battle.BossName}  {battle.Health} / {battle.MaxHealth}", Color.Wheat, .9f);
        UiChrome.Progress(bag, new Rectangle(390, 66, 500, 5),
            battle.Health / (float)battle.MaxHealth, tint);
        UiChrome.Label(bag, new Rectangle(18, 110, 295, 148),
            $"GUARDIAN FIGHT\nHearts: {battle.PlayerHealth} / 3\nBattle fireballs: {battle.Ammo}",
            Color.Wheat, .8f);
        UiChrome.Label(bag, new Rectangle(967, 110, 295, 184),
            "Collect embers to fire.\nA heart appears when low.\nWatch the warning marks.\nMove or jump to dodge!",
            Color.AntiqueWhite, .7f);
        if (battle.Result == BossBattleResult.Active && battle.AnnouncedAttack != null)
            UiChrome.Label(bag, new Rectangle(350, 687, 580, 50), battle.AnnouncedAttack,
                battle.AttackPhase == BossAttackPhase.Warning ? Color.Gold : Color.LightSteelBlue, .75f);
        if (battle.Result != BossBattleResult.Active)
        {
            UiChrome.Label(bag, new Rectangle(430, 344, 420, 72),
                battle.Result == BossBattleResult.Victory ? "GUARDIAN BANISHED!" : "THE GUARDIAN PREVAILS",
                battle.Result == BossBattleResult.Victory ? Color.Gold : Color.Salmon, 1f);
        }
        batch.End();
    }

    private static void DrawShatter(SpriteBatch batch, Content content, Texture2D guardian,
        Rectangle source, Vector2 boss, Color tint, float age, float progress)
    {
        var flash = Math.Max(0f, 1f - age / .35f);
        batch.Draw(content.FireGlow, Centered(boss, (int)(260 + progress * 260)),
            Color.Lerp(Color.White, tint, progress) * (.25f + flash * .5f) * (1f - progress * .7f));
        var fade = 1f - progress;
        const int pieceSize = 64;
        var scale = 240f / 256f;
        for (var y = 0; y < 4; y++)
        {
            for (var x = 0; x < 4; x++)
            {
                var offset = new Vector2((x + .5f) * pieceSize - 128, (y + .5f) * pieceSize - 128);
                var outward = Vector2.Normalize(offset);
                var speed = 85f + (x * 3 + y) % 4 * 32f;
                var position = boss + new Vector2(0, -5) + offset * scale +
                    outward * speed * age + new Vector2(0, 85f * age * age);
                var piece = new Rectangle(source.X + x * pieceSize, source.Y + y * pieceSize,
                    pieceSize, pieceSize);
                var spin = age * ((x + y) % 2 == 0 ? 2f : -2f);
                batch.Draw(guardian, position, piece, Color.Lerp(Color.White, tint, progress) * fade,
                    spin, new Vector2(pieceSize / 2f), scale * (1f - progress * .45f), SpriteEffects.None, 0f);
            }
        }
        for (var i = 0; i < 14; i++)
        {
            var angle = i * MathHelper.TwoPi / 14f + (i % 3) * .21f;
            var outward = new Vector2((float)Math.Cos(angle), (float)Math.Sin(angle));
            var speed = 150f + i % 4 * 45f;
            var position = boss + outward * speed * age + new Vector2(0, 70f * age * age);
            var spin = angle + age * (i % 2 == 0 ? 5f : -4f);
            DrawShard(batch, content.UiPixel, position, spin, tint * fade, 30f + i % 3 * 10f, 16f);
            DrawShard(batch, content.UiPixel, position, spin, Color.White * (fade * .8f), 14f, 6f);
        }
    }

    private static Rectangle Centered(Vector2 center, int size) =>
        new Rectangle((int)center.X - size / 2, (int)center.Y - size / 2, size, size);

    private static void DrawEnemyShot(SpriteBatch batch, Content content, BossShot shot, LevelType level, float age)
    {
        var direction = shot.Velocity.LengthSquared() > .0001f
            ? Vector2.Normalize(shot.Velocity) : Vector2.UnitX;
        var angle = (float)Math.Atan2(direction.Y, direction.X);
        var frame = (int)(age * 12f + Math.Abs(shot.Position.X) * .01f) % 4;
        var color = ((int)level) switch
        {
            1 => new Color(161, 133, 255),
            2 => new Color(106, 230, 224),
            3 => new Color(164, 146, 255),
            4 => new Color(157, 214, 142),
            5 => new Color(255, 138, 72),
            6 => new Color(127, 211, 191),
            7 => new Color(255, 112, 145),
            8 => new Color(137, 200, 255),
            9 => new Color(235, 144, 255),
            10 => new Color(255, 126, 91),
            _ => Color.MediumPurple
        };

        if (DrawSignatureWeapon(batch, content, shot, color, angle, age))
            return;

        switch (shot.Style)
        {
            case BossAttackStyle.Hammer:
                var head = BossBattle.HammerHead(shot.Position, shot.Age);
                var arm = head - shot.Position;
                var spin = (float)Math.Atan2(arm.Y, arm.X);
                for (var i = 4; i >= 1; i--)
                {
                    var previous = BossBattle.HammerHead(shot.Position - shot.Velocity * (i * .012f),
                        shot.Age - i * .025f);
                    batch.Draw(content.FireGlow, Centered(previous, 30 - i * 3), color * (.28f - i * .045f));
                }
                batch.Draw(content.FireGlow, Centered(head, 66), color * .24f);
                // The authored head is 70 texels from the grip, matching the 35-unit collision orbit.
                batch.Draw(content.BossHammer, shot.Position, null, Color.White, spin,
                    new Vector2(100, 128), .5f, SpriteEffects.None, 0f);
                break;

            default:
                batch.Draw(content.FireGlow, Centered(shot.Position, 72), color * .35f);
                batch.Draw(content.BossEffects, shot.Position, new Rectangle(frame * 384, 0, 384, 512),
                    Color.White, angle, new Vector2(308, 300), .32f, SpriteEffects.None, 0f);
                break;
        }
    }

    private static void DrawWeapon(SpriteBatch batch, Content content, int icon, Vector2 position,
        float angle, float size, Color tint)
    {
        batch.Draw(content.BossWeapons, position, new Rectangle(icon % 5 * 128, icon / 5 * 128, 128, 128),
            tint, angle, new Vector2(64), size / 128f, SpriteEffects.None, 0f);
    }

    private static bool DrawSignatureWeapon(SpriteBatch batch, Content content, BossShot shot,
        Color color, float angle, float age)
    {
        if (shot.Style == BossAttackStyle.Chain)
        {
            var head = BossBattle.WeaponHead(shot);
            for (var i = 0; i < 7; i++)
            {
                var link = Vector2.Lerp(shot.Position, head, i / 7f);
                batch.Draw(content.FireGlow, Centered(link, 10), Color.LightSlateGray * .7f);
            }
            batch.Draw(content.FireGlow, Centered(head, 66), color * .25f);
            DrawWeapon(batch, content, 2, head, shot.Age * 4f, 60, Color.White);
            return true;
        }
        var icon = shot.Style switch
        {
            BossAttackStyle.Key => 0, BossAttackStyle.Spike => 1,
            BossAttackStyle.Crescent or BossAttackStyle.Sickle => 3,
            BossAttackStyle.Crystal => 4, BossAttackStyle.Feather => 5, BossAttackStyle.Bat => 6,
            BossAttackStyle.Axe => 9, BossAttackStyle.Bone => 10, BossAttackStyle.Spear => 11,
            BossAttackStyle.Skull => 12, BossAttackStyle.Blood => 13, BossAttackStyle.ElectricOrb => 14,
            BossAttackStyle.Eye => 16, BossAttackStyle.Star => 17, BossAttackStyle.Sword => 19,
            _ => -1
        };
        if (shot.Style == BossAttackStyle.Fire)
        {
            var frame = (int)(age * 12) % 4;
            batch.Draw(content.FireGlow, Centered(shot.Position, 66), Color.OrangeRed * .35f);
            batch.Draw(content.BossEffects, shot.Position, new Rectangle(frame * 384, 512, 384, 512),
                Color.White, angle + MathHelper.PiOver2, new Vector2(195, 285), .22f, SpriteEffects.None, 0f);
            return true;
        }
        if (icon < 0) return false;
        var spinning = shot.Style is BossAttackStyle.Axe or BossAttackStyle.Bone or
            BossAttackStyle.Star or BossAttackStyle.Crescent or BossAttackStyle.Sickle;
        var rotation = spinning ? angle + shot.Age * 7f : angle;
        if (shot.Style is BossAttackStyle.Skull or BossAttackStyle.Eye or BossAttackStyle.ElectricOrb) rotation = 0;
        if (shot.Style == BossAttackStyle.Blood) rotation += MathHelper.PiOver2;
        var size = shot.Style is BossAttackStyle.Key or BossAttackStyle.Spear or BossAttackStyle.Sword ? 78f : 65f;
        if (shot.Style == BossAttackStyle.Bat) size *= 1f + .12f * (float)Math.Sin(shot.Age * 24);
        batch.Draw(content.FireGlow, Centered(shot.Position, (int)size), color * .25f);
        if (shot.Attack == BossAttackId.BoneWheel && !shot.Secondary)
        {
            for (var i = 0; i < 3; i++)
                DrawWeapon(batch, content, icon, shot.Position, rotation + i * MathHelper.Pi / 3, 70, Color.White);
        }
        else
        {
            var tint = shot.Style == BossAttackStyle.Sickle || shot.Attack == BossAttackId.VampiricFlock
                ? new Color(255, 155, 168) : Color.White;
            DrawWeapon(batch, content, icon, shot.Position, rotation, shot.Secondary ? size * .72f : size, tint);
        }
        if (shot.Style == BossAttackStyle.ElectricOrb)
            for (var i = 0; i < 3; i++)
            {
                var spoke = BossBattle.Rotate(Vector2.UnitX, age * 12 + i * MathHelper.TwoPi / 3);
                DrawShard(batch, content.UiPixel, shot.Position + spoke * 25,
                    (float)Math.Atan2(spoke.Y, spoke.X), Color.AliceBlue * .7f, 16, 5);
            }
        return true;
    }

    private static void DrawLaneWarning(SpriteBatch batch, Content content, BossAttackLane lane,
        float speed, Rectangle room, Color color)
    {
        var warningColor = lane.Style is BossAttackStyle.Laser or BossAttackStyle.Lightning ? Color.OrangeRed : color;
        for (var i = 0; i < 60; i++)
        {
            var offset = BossBattle.PredictShotOffset(lane.Direction, speed * lane.SpeedScale, lane.TurnRate, i * .04f)
                - lane.Direction * 65f;
            var point = lane.Origin + offset;
            if (!room.Contains(point)) break;
            batch.Draw(content.FireGlow, Centered(point, 12), warningColor * .45f);
        }
        if (lane.Style == BossAttackStyle.Laser && lane.TurnRate != 0)
            AimLine(batch, content.FireGlow, lane.Origin, BossBattle.Rotate(lane.Direction, lane.TurnRate * .7f),
                room, Color.Gold);
        if (lane.Style == BossAttackStyle.Crystal || lane.Style == BossAttackStyle.Skull)
        {
            batch.Draw(content.FireGlow, Centered(lane.Origin, 58), warningColor * .5f);
            DrawWeapon(batch, content, lane.Style == BossAttackStyle.Skull ? 12 : 4, lane.Origin, 0, 40,
                Color.White * .55f);
        }
    }

    private static void DrawZone(SpriteBatch batch, Content content, BossZone zone, float age, bool planned)
    {
        var warning = planned || zone.WarningSeconds > 0;
        var color = zone.Attack switch
        {
            BossAttackId.PyreSeeds or BossAttackId.MeteorCrown => Color.OrangeRed,
            BossAttackId.VoidMines => Color.MediumPurple,
            _ => Color.PaleGoldenrod
        };
        var pulse = .7f + .3f * (float)Math.Sin(age * (zone.Triggered ? 20 : 6));
        if (warning || zone.Attack == BossAttackId.PyreSeeds)
        {
            for (var i = 0; i < 20; i++)
            {
                var direction = BossBattle.Rotate(Vector2.UnitX, i * MathHelper.TwoPi / 20 + age * .2f);
                batch.Draw(content.FireGlow, Centered(zone.Position + direction * zone.Radius, 13), color * .6f);
            }
            if (warning)
                batch.Draw(content.PickupSparkle, Centered(zone.Position, 27), color * pulse);
        }
        else
            batch.Draw(content.FireGlow, Centered(zone.Position, (int)(zone.Radius * 2.4f)), color * (.5f * pulse));
        if (zone.Attack == BossAttackId.PyreSeeds)
        {
            var frame = (int)(age * 10) % 4;
            if (warning)
            {
                var fall = !planned ? Math.Min(1, zone.WarningSeconds / .6f) * 90 : 0;
                batch.Draw(content.BossEffects, zone.Position - new Vector2(0, fall),
                    new Rectangle(frame * 384, 512, 384, 512), Color.White * (planned ? .4f : 1f),
                    0, new Vector2(195, 285), .15f, SpriteEffects.None, 0f);
            }
            else
            {
                batch.Draw(content.FireGlow, Centered(zone.Position, (int)(zone.Radius * 2.4f)), Color.OrangeRed * .6f);
                for (var i = 0; i < 5; i++)
                {
                    var offset = BossBattle.Rotate(Vector2.UnitX, i * MathHelper.TwoPi / 5 + .4f) * (zone.Radius * .45f);
                    batch.Draw(content.BossEffects, zone.Position + offset,
                        new Rectangle((frame + i) % 4 * 384, 512, 384, 512), new Color(255, 170, 125),
                        0, new Vector2(195, 285), .17f, SpriteEffects.None, 0f);
                }
            }
            return;
        }
        var icon = zone.Attack switch
        {
            BossAttackId.Tombfall => 7, BossAttackId.FaultLine => 8,
            BossAttackId.VoidMines => 15, BossAttackId.MeteorCrown => 18, _ => 18
        };
        var rise = warning && !planned && zone.Attack != BossAttackId.VoidMines
            ? Math.Min(1, zone.WarningSeconds / .6f) * 90 : 0;
        var opacity = planned ? .4f : 1f;
        DrawWeapon(batch, content, icon, zone.Position - new Vector2(0, rise),
            zone.Attack == BossAttackId.MeteorCrown ? -.6f : 0, zone.Radius * 2, Color.White * opacity);
    }

    private static void DrawRing(SpriteBatch batch, Texture2D glow, BossRing ring, Color tint, float opacity)
    {
        var count = Math.Max(24, (int)(ring.Radius * .5f));
        for (var i = 0; i < count; i++)
        {
            var angle = i * MathHelper.TwoPi / count;
            var gap = Math.Abs(MathHelper.WrapAngle(angle - ring.GapAngle));
            if (gap < ring.GapWidth / 2 || (ring.Attack == BossAttackId.Eclipse &&
                gap > MathHelper.Pi - ring.GapWidth / 2)) continue;
            var point = ring.Center + BossBattle.Rotate(Vector2.UnitX, angle) * ring.Radius;
            if (!BossBattle.Room.Contains(point)) continue;
            batch.Draw(glow, Centered(point, 29), (ring.Attack == BossAttackId.Eclipse ? Color.MediumPurple : tint) * opacity);
            batch.Draw(glow, Centered(point, 12), Color.White * (opacity * .7f));
        }
    }

    private static void DrawShard(SpriteBatch batch, Texture2D pixel, Vector2 center, float angle,
        Color color, float length, float width)
    {
        const int strips = 12;
        var direction = new Vector2((float)Math.Cos(angle), (float)Math.Sin(angle));
        for (var i = 0; i < strips; i++)
        {
            var x = (i + .5f) / strips * 2f - 1f;
            batch.Draw(pixel, center + direction * (x * length * .5f), null, color, angle,
                new Vector2(.5f), new Vector2(length / strips + .5f, width * (1f - Math.Abs(x))),
                SpriteEffects.None, 0f);
        }
    }

    private static void AimLine(SpriteBatch batch, Texture2D glow, Vector2 start, Vector2 direction, Rectangle room,
        Color color)
    {
        for (var i = 0; i < 40; i++)
        {
            var point = start + direction * (75 + i * 19);
            if (point.X < room.Left + 7 || point.X >= room.Right - 7 ||
                point.Y < room.Top + 7 || point.Y >= room.Bottom - 7)
            {
                break;
            }
            batch.Draw(glow, Centered(point, 14), color * .55f);
        }
    }

    private static float RayLength(Vector2 start, Vector2 direction, Rectangle room)
    {
        var x = direction.X > 0 ? (room.Right - start.X) / direction.X :
            direction.X < 0 ? (room.Left - start.X) / direction.X : float.PositiveInfinity;
        var y = direction.Y > 0 ? (room.Bottom - start.Y) / direction.Y :
            direction.Y < 0 ? (room.Top - start.Y) / direction.Y : float.PositiveInfinity;
        return Math.Max(0, Math.Min(x, y));
    }

    private static void DrawBeam(SpriteBatch batch, Texture2D pixel, Vector2 origin, Vector2 direction,
        float length, float width, Color color)
    {
        batch.Draw(pixel, origin, null, color, (float)Math.Atan2(direction.Y, direction.X),
            new Vector2(0, .5f), new Vector2(length, width), SpriteEffects.None, 0f);
    }

    private static void Border(SpriteBatch batch, Texture2D pixel, Rectangle bounds, Color color, int width)
    {
        batch.Draw(pixel, new Rectangle(bounds.X, bounds.Y, bounds.Width, width), color);
        batch.Draw(pixel, new Rectangle(bounds.X, bounds.Bottom - width, bounds.Width, width), color);
        batch.Draw(pixel, new Rectangle(bounds.X, bounds.Y, width, bounds.Height), color);
        batch.Draw(pixel, new Rectangle(bounds.Right - width, bounds.Y, width, bounds.Height), color);
    }

}
