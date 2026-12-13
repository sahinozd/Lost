using System;
using System.Collections.Generic;
using System.Linq;
using Lost.Shared.Level;
using Microsoft.Xna.Framework;

namespace Lost.Shared.Entities.Characters;

public class LevelGhosts
{
    private readonly GameConstants _gameConstants;
    private readonly GamePropertyBag _gamePropertyBag;
    private readonly LevelType _lvlType;
    private readonly Maze _maze;
    private float _warningCooldown;
    public string NearbyWarning { get; private set; }
    public float DangerProximity { get; private set; }
    private readonly HashSet<BaseGhost> _banished = new HashSet<BaseGhost>();
    public BanishmentStreak Streak { get; } = new BanishmentStreak();
    public string CombatMessage { get; private set; }
    public float CombatMessageSeconds { get; private set; }
    public float DodgeSeconds { get; private set; }
    private Point _banishmentPosition;
    private float _banishmentSeconds;

    /// <summary>
    /// Rewards a creature's banishment once and updates the chain and reward message.
    /// </summary>
    /// <param name="ghost">The creature that was banished.</param>
    public void RegisterBanishment(BaseGhost ghost)
    {
        if (!_banished.Add(ghost))
        {
            return;
        }

        var reward = Streak.Register();
        _banishmentPosition = ghost.Cell.Center;
        _banishmentSeconds = 1f;
        var data = _gamePropertyBag.UserData;
        _gamePropertyBag.RunCoins.Earn(reward);
        if (Streak.MagicAwarded)
        {
            data.OwnedFlames++;
        }
        _gamePropertyBag.UserData = data;
        var name = ghost is MazeCreature creature ? creature.Name : "Ghost";
        CombatMessage = Streak.Count == 1 ? $"{name} banished! +{reward} coins"
            : $"Banish chain x{Streak.Count}! +{reward} coins" +
                (Streak.MagicAwarded ? " / +1 fireball!" : "");
        CombatMessageSeconds = 3f;
        _gamePropertyBag.GameSound.PlayGhostDisappear();
    }

    /// <summary>
    /// Creates the ghost collection for the selected level.
    /// </summary>
    /// <param name="bag">The shared game state, assets and services.</param>
    /// <param name="maze">The maze whose cells, positions and bounds are used.</param>
    /// <param name="lvlType">The level that determines the pickup or creature layout.</param>
    public LevelGhosts(GamePropertyBag bag, Maze maze, LevelType lvlType)
    {
        _lvlType = lvlType;
        _gameConstants = new GameConstants();
        _gamePropertyBag = bag;
        _maze = maze;

        Initialize();
    }

    public List<BaseGhost> Items { get; private set; }
    public List<BaseGhost> CellsToDraw { get; private set; }

    /// <summary>
    /// Adds the level's zombies and bats at free, reachable cells away from existing spawns.
    /// </summary>
    /// <param name="occupied">
    /// Maze cell coordinates already occupied and unavailable for new placements.
    /// </param>
    /// <param name="timer">The level countdown that receives creature contact penalties.</param>
    public void AddCreatures(IEnumerable<Point> occupied, LevelTimer timer)
    {
        var blocked = occupied.ToList();
        var count = _lvlType == LevelType.Level1 || _lvlType == LevelType.Level2 ? 1 : 2;
        for (var i = 0; i < count; i++)
        {
            Add(CreatureKind.Zombie, 24 + i * 24);
        }

        if (_lvlType >= LevelType.Level3)
        {
            Add(CreatureKind.Bat, 36);
        }

        void Add(CreatureKind kind, int distance)
        {
            var cell = EncounterPlacement.FindCell(_maze, blocked, distance);
            Items.Add(new MazeCreature(_gamePropertyBag, _maze, timer, kind, cell));
            blocked.Add(cell);
        }
    }

    private void Initialize()
    {
        CellsToDraw = new List<BaseGhost>();

        switch (_lvlType)
        {
            case LevelType.Level1:
                CreateLevel1Ghosts();
                break;
            case LevelType.Level2:
                CreateLevel2Ghosts();
                break;
            case LevelType.Level3:
                CreateLevel3Ghosts();
                break;
            case LevelType.Level4:
                CreateLevel4Ghosts();
                break;
            case LevelType.Level5:
                CreateLevel5Ghosts();
                break;
            case LevelType.Level6:
                CreateLevel6Ghosts();
                break;
            case LevelType.Level7:
                CreateLevel7Ghosts();
                break;
            case LevelType.Level8:
                CreateLevel8Ghosts();
                break;
            case LevelType.Level9:
                CreateLevel9Ghosts();
                break;

            case LevelType.LevelRandom:
                CreateLevelRandomGhosts();
                break;
        }
        if (_lvlType != LevelType.Level1 && Items != null)
        {
            AddMirrorGhosts();
        }
    }

    private void AddMirrorGhosts()
    {
        var distances = Maze.GetPathDistances(_maze.Cells, _maze.Start);
        var candidates = distances.Where(pair => pair.Value >= 12 && pair.Value <= 40 &&
                pair.Key.X > 0 && pair.Key.Y > 0 && pair.Key.X < _maze.HorizontalCells - 1 &&
                pair.Key.Y < _maze.VerticalCells - 1 && pair.Key != _maze.End)
            .OrderBy(pair => pair.Value).Select(pair => pair.Key).ToList();
        var count = _lvlType >= LevelType.Level5 && _lvlType <= LevelType.Level9 ? 2 : 1;
        for (var i = 0; i < count; i++)
        {
            var occupied = Items.Select(ghost => new Point(ghost.Cell.X / _maze.DefaultHorizontalCellSize,
                ghost.Cell.Y / _maze.DefaultVerticalCellSize)).ToList();
            var available = candidates.Where(cell => occupied.All(other =>
                Math.Abs(cell.X - other.X) + Math.Abs(cell.Y - other.Y) >= 5)).ToList();
            if (available.Count == 0)
            {
                break;
            }

            var chosen = available[Math.Min((int)_lvlType, available.Count - 1)];
            Items.Add(new MirrorGhost(_gamePropertyBag, _maze, chosen.X, chosen.Y));
        }
    }

    private void CreateLevel1Ghosts()
    {
        Items = new List<BaseGhost>
        {
            new WhiteGhost(_gamePropertyBag, _maze, 1, 19),
            new OrangeGhost(_gamePropertyBag, _maze, 19, 1),
        };
    }

    private void CreateLevel2Ghosts()
    {
        Items = new List<BaseGhost>
        {
            new WhiteGhost(_gamePropertyBag, _maze, 29, 31),
            new OrangeGhost(_gamePropertyBag, _maze, 3, 1),
            new OrangeGhost(_gamePropertyBag, _maze, 33, 17),
            new PurpleGhost(_gamePropertyBag, _maze, 1, 33)
        };
    }
    private void CreateLevel3Ghosts()
    {
        Items = new List<BaseGhost>
        {
            new WhiteGhost(_gamePropertyBag, _maze, 39, 1),
            new OrangeGhost(_gamePropertyBag, _maze, 1, 27),
            new OrangeGhost(_gamePropertyBag, _maze, 26, 9),
            new PurpleGhost(_gamePropertyBag, _maze, 3, 1)
        };
    }
    private void CreateLevel4Ghosts()
    {
        Items = new List<BaseGhost>
        {
            new WhiteGhost(_gamePropertyBag, _maze, 7, 3),
            new WhiteGhost(_gamePropertyBag, _maze, 35, 3),
            new OrangeGhost(_gamePropertyBag, _maze, 10, 29),
            new PurpleGhost(_gamePropertyBag, _maze, 27, 37)
        };
    }
    private void CreateLevel5Ghosts()
    {
        Items = new List<BaseGhost>
        {
            new WhiteGhost(_gamePropertyBag, _maze, 17, 11),
            new WhiteGhost(_gamePropertyBag, _maze, 29, 31),
            new OrangeGhost(_gamePropertyBag, _maze, 49, 23),
            new PurpleGhost(_gamePropertyBag, _maze, 11, 31),
            new PurpleGhost(_gamePropertyBag, _maze, 41, 43)
        };
    }
    private void CreateLevel6Ghosts()
    {
        Items = new List<BaseGhost>
        {
            new WhiteGhost(_gamePropertyBag, _maze, 17, 3),
            new WhiteGhost(_gamePropertyBag, _maze, 27, 47),
            new OrangeGhost(_gamePropertyBag, _maze, 57, 27),
            new OrangeGhost(_gamePropertyBag, _maze, 1, 27),
            new PurpleGhost(_gamePropertyBag, _maze, 57, 57),
            new PurpleGhost(_gamePropertyBag, _maze, 5, 15)
        };
    }
    private void CreateLevel7Ghosts()
    {
        Items = new List<BaseGhost>
        {
            new WhiteGhost(_gamePropertyBag, _maze, 31,31),
            new WhiteGhost(_gamePropertyBag, _maze, 27,41),
            new WhiteGhost(_gamePropertyBag, _maze, 51,31),
            new OrangeGhost(_gamePropertyBag, _maze, 7,19),
            new OrangeGhost(_gamePropertyBag, _maze, 59,17),
            new OrangeGhost(_gamePropertyBag, _maze, 7, 1),
            new PurpleGhost(_gamePropertyBag, _maze, 29, 33),
            new PurpleGhost(_gamePropertyBag, _maze, 59, 63)
        };
    }
    private void CreateLevel8Ghosts()
    {
        Items = new List<BaseGhost>
        {
            new WhiteGhost(_gamePropertyBag, _maze, 6,1),
            new WhiteGhost(_gamePropertyBag, _maze, 4,9),
            new WhiteGhost(_gamePropertyBag, _maze, 49,19),
            new WhiteGhost(_gamePropertyBag, _maze, 29,29),
            new OrangeGhost(_gamePropertyBag, _maze, 1,63),
            new OrangeGhost(_gamePropertyBag, _maze, 63,21),
            new OrangeGhost(_gamePropertyBag, _maze, 35,55),
            new PurpleGhost(_gamePropertyBag, _maze, 53,53),
            new PurpleGhost(_gamePropertyBag, _maze, 1,61),
            new PurpleGhost(_gamePropertyBag, _maze, 61,35)
        };
    }
    private void CreateLevel9Ghosts()
    {
        Items = new List<BaseGhost>
        {
            new WhiteGhost(_gamePropertyBag, _maze, 1,65),
            new WhiteGhost(_gamePropertyBag, _maze, 69,5),
            new WhiteGhost(_gamePropertyBag, _maze, 69,29),
            new WhiteGhost(_gamePropertyBag, _maze, 37,17),
            new OrangeGhost(_gamePropertyBag, _maze, 1,67),
            new OrangeGhost(_gamePropertyBag, _maze, 69,63),
            new OrangeGhost(_gamePropertyBag, _maze, 69,47),
            new OrangeGhost(_gamePropertyBag, _maze, 37,49),
            new PurpleGhost(_gamePropertyBag, _maze, 1,9),
            new PurpleGhost(_gamePropertyBag, _maze, 37,35),
            new PurpleGhost(_gamePropertyBag, _maze, 69,69)
        };
    }

    private void CreateLevelRandomGhosts()
    {
        Items = new List<BaseGhost>();

        for (var i = 0; i < 2; i++)
        {
            WhiteGhost g;
            do
            {
                g = new WhiteGhost(_gamePropertyBag, _maze);
            } while (g.Cell == Rectangle.Empty || g.Cell.Contains(_maze.Start) || Items.Any(a => (a.Cell.Intersects(g.Cell))));

            Items.Add(g);
        }

        for (var i = 0; i < 2; i++)
        {
            OrangeGhost g;
            do
            {
                g = new OrangeGhost(_gamePropertyBag, _maze);
            } while (g.Cell == Rectangle.Empty || g.Cell.Contains(_maze.Start) || Items.Any(a => (a.Cell.Intersects(g.Cell))));

            Items.Add(g);
        }

        for (var i = 0; i < 1; i++)
        {
            PurpleGhost g;
            do
            {
                g = new PurpleGhost(_gamePropertyBag, _maze);
            } while (g.Cell == Rectangle.Empty || g.Cell.Contains(_maze.Start) || Items.Any(a => (a.Cell.Intersects(g.Cell))));

            Items.Add(g);
        }
    }

    /// <summary>
    /// Draws the creatures currently in view.
    /// </summary>
    public void Draw()
    {
        CellsToDraw.ForEach(a => a.Draw());
    }

    /// <summary>
    /// Draws the brief burst left by the most recent banishment.
    /// </summary>
    public void DrawBanishment()
    {
        if (_banishmentSeconds <= 0)
        {
            return;
        }
        var batch = _gamePropertyBag.SpriteBatch;
        var content = _gamePropertyBag.Content;
        var progress = 1f - _banishmentSeconds;
        var radius = 30f + 100f * progress;
        var center = _banishmentPosition.ToVector2();
        var glowSize = (int)(100 + 100 * progress);
        batch.Draw(content.FireGlow, new Rectangle(_banishmentPosition.X - glowSize / 2,
            _banishmentPosition.Y - glowSize / 2, glowSize, glowSize), Color.Orange * (_banishmentSeconds * .5f));
        for (var i = 0; i < 10; i++)
        {
            var angle = MathHelper.TwoPi * i / 10f + progress;
            var position = center + new Vector2((float)Math.Cos(angle), (float)Math.Sin(angle)) * radius;
            var size = 10 + i % 3 * 3;
            batch.Draw(content.PickupSparkle, new Rectangle((int)position.X - size / 2,
                (int)position.Y - size / 2, size, size),
                (i % 2 == 0 ? Color.Gold : Color.Turquoise) * _banishmentSeconds);
        }
    }

    /// <summary>
    /// Updates the creatures, banishment chain and nearby creature warning.
    /// </summary>
    /// <param name="gameTime">Timing information for the current frame.</param>
    /// <param name="w">The wizard whose position and gameplay state are checked.</param>
    /// <param name="l">The current level, including its darkness and timing state.</param>
    public void Update(GameTime gameTime, Wizard w, BaseLevel l)
    {
        var elapsed = (float)gameTime.ElapsedGameTime.TotalSeconds;
        Streak.Update(elapsed);
        CombatMessageSeconds = Math.Max(0, CombatMessageSeconds - elapsed);
        DodgeSeconds = Math.Max(0, DodgeSeconds - elapsed);
        _banishmentSeconds = Math.Max(0, _banishmentSeconds - elapsed);
        for (var i = 0; i < Items.Count; i++)
        {
            if (Items[i].IsDead)
            {
                continue;
            }

            var creature = Items[i] as MazeCreature;
            var hadContact = creature != null && creature.HasTakenTime;
            var ghostOrange = Items[i] as OrangeGhost;
            if (ghostOrange != null)
            {
                ghostOrange.Update(gameTime, w, l.Timer);
            }
            else
            {
                var ghostPurple = Items[i] as PurpleGhost;
                if (ghostPurple != null)
                {
                    ghostPurple.Update(gameTime, w, l);
                }
                else
                {
                    Items[i].Update(gameTime, w);
                }
            }
            if (creature != null && !hadContact && creature.HasTakenTime)
            {
                CombatMessage = $"{creature.Name} attack! -{creature.PenaltySeconds}s. Jump or fire to dodge.";
                CombatMessageSeconds = 3f;
            }
        }
        if (w.Jump.TryCelebrateDodge(w.Jump.IsAirborne && Items.Any(ghost => ghost.WouldTouchWizard(w))))
        {
            DodgeSeconds = .8f;
            CombatMessage = "Close call! You jumped over a creature.";
            CombatMessageSeconds = 2f;
        }
        UpdateCellsToDraw();
        _warningCooldown = Math.Max(0, _warningCooldown - (float)gameTime.ElapsedGameTime.TotalSeconds);
        var nearest = Items.Where(g => !g.IsDead && !g.IsHit)
            .OrderBy(g => Vector2.DistanceSquared(g.Cell.Center.ToVector2(), w.Cell.Center.ToVector2()))
            .FirstOrDefault();
        DangerProximity = nearest == null ? 0f : MathHelper.Clamp(1f -
            Vector2.Distance(nearest.Cell.Center.ToVector2(), w.Cell.Center.ToVector2()) /
            DangerRules.WarningRadius, 0f, 1f);
        if (nearest != null && DangerRules.IsNearby(nearest.Cell.Center, w.Cell.Center))
        {
            NearbyWarning = nearest is MazeCreature nearby
                ? $"{nearby.Name} nearby! Jump or fire - contact costs {nearby.PenaltySeconds}s"
                : nearest is MirrorGhost ? "Mirror wraith! Jump or fire - it reverses movement"
                : nearest is OrangeGhost ? "Orange ghost nearby - guard your time"
                : nearest is PurpleGhost ? "Purple ghost nearby - beware the darkness"
                : "White ghost nearby - protect your coins";
            if (_warningCooldown <= 0)
            {
                var pan = MathHelper.Clamp((nearest.Cell.Center.X - w.Cell.Center.X) / DangerRules.WarningRadius, -1f, 1f);
                _gamePropertyBag.GameSound.PlayCreatureWarning(nearest, pan);
                _warningCooldown = 9f;
            }
        }
        else
        {
            NearbyWarning = null;
        }
    }

    private void UpdateCellsToDraw()
    {
        var lowX =
            Convert.ToInt32(
                Math.Ceiling(_gamePropertyBag.Camera2D.Position.X -
                             (float)_gameConstants.DefaultWidth / 2 -
                             _maze.DefaultHorizontalCellSize));
        var highX =
            Convert.ToInt32(
                Math.Ceiling(_gamePropertyBag.Camera2D.Position.X +
                             (float)_gameConstants.DefaultWidth / 2));
        var lowY =
            Convert.ToInt32(
                Math.Ceiling(_gamePropertyBag.Camera2D.Position.Y -
                             (float)_gameConstants.DefaultHeight / 2 -
                             _maze.DefaultVerticalCellSize));
        var highY =
            Convert.ToInt32(
                Math.Ceiling(_gamePropertyBag.Camera2D.Position.Y +
                             (float)_gameConstants.DefaultHeight / 2));

        var deadGhosts = Items.Where(a => a.IsDead).ToList();

        foreach (var ghost in deadGhosts)
        {
            Items.Remove(ghost);
        }

        CellsToDraw =
            Items.Where(a => a.Cell.Y >= lowY && a.Cell.Y <= highY && a.Cell.X >= lowX && a.Cell.X <= highX)
                .ToList();
    }
}
