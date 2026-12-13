using System;
using System.Collections.Generic;
using System.Linq;
using Lost.Shared.Entities.Characters;
using Lost.Shared.Level;
using Microsoft.Xna.Framework;

namespace Lost.Shared.Entities.Items;

public class LevelItems
{
    //private readonly int _amountCoins;
    //private readonly int _amountDaylights;
    //private readonly int _amountDiamonds;
    //private readonly int _amountExtraTime;
    //private readonly int _amountFlames;
    private readonly GamePropertyBag _gamePropertyBag;
    private readonly Maze _maze;
    private readonly LevelType _lvlType;
    private readonly List<PickupBurst> _bursts = new List<PickupBurst>();

    private sealed class PickupBurst
    {
        public Vector2 Position;
        public float Age;
    }

    /// <summary>
    /// Creates the pickup collection for the selected level.
    /// </summary>
    /// <param name="bag">The shared game state, assets and services.</param>
    /// <param name="maze">The maze whose cells, positions and bounds are used.</param>
    /// <param name="lvlType">The level that determines the pickup or creature layout.</param>
    public LevelItems(GamePropertyBag bag, Maze maze, LevelType lvlType)
    {
        _gamePropertyBag = bag;
        _maze = maze;
        _lvlType = lvlType;

        Initialize();
    }

    public List<BaseItem> Items { get; private set; }
    public List<BaseItem> CellsToDraw { get; private set; }
    public float BonusMessageSeconds { get; private set; }

    private void Initialize()
    {
        CellsToDraw = new List<BaseItem>();

        switch (_lvlType)
        {
            case LevelType.Level1:
                CreateLevel1Items();
                break;
            case LevelType.Level2:
                CreateLevel2Items();
                break;
            case LevelType.Level3:
                CreateLevel3Items();
                break;
            case LevelType.Level4:
                CreateLevel4Items();
                break;
            case LevelType.Level5:
                CreateLevel5Items();
                break;
            case LevelType.Level6:
                CreateLevel6Items();
                break;
            case LevelType.Level7:
                CreateLevel7Items();
                break;
            case LevelType.Level8:
                CreateLevel8Items();
                break;
            case LevelType.Level9:
                CreateLevel9Items();
                break;
            case LevelType.LevelRandom:
                CreateLevelRandomItems();
                break;
        }
    }


    private void CreateLevelRandomItems()
    {
        Items = new List<BaseItem>();

        // coins
        for (var i = 0; i < 6; i++)
        {
            Coin c;
            do
            {
                c = new Coin(_gamePropertyBag, _maze);
            } while (c.Cell == Rectangle.Empty || c.Cell.Contains(_maze.Start) || c.Cell.Contains(_maze.End) || Items.Any(a => (a.Cell.Intersects(c.Cell))));

            Items.Add(c);
        }
        // diamonds
        for (var i = 0; i < 2; i++)
        {
            Diamond d;
            do
            {
                d = new Diamond(_gamePropertyBag, _maze);
            } while (d.Cell == Rectangle.Empty || d.Cell.Contains(_maze.Start) || d.Cell.Contains(_maze.End) || Items.Any(a => (a.Cell.Intersects(d.Cell))));

            Items.Add(d);
        }
        // daylights
        for (var i = 0; i < 2; i++)
        {
            Daylight d;
            do
            {
                d = new Daylight(_gamePropertyBag, _maze);
            } while (d.Cell == Rectangle.Empty || d.Cell.Contains(_maze.Start) || d.Cell.Contains(_maze.End) || Items.Any(a => (a.Cell.Intersects(d.Cell))));

            Items.Add(d);
        }
        // extra time
        for (var i = 0; i < 2; i++)
        {
            ExtraTime t;
            var rnd = new Random();
            var values = Enum.GetValues<ExtraSeconds>();
            do
            {
                var num = rnd.Next(0, values.Length);
                t = new ExtraTime(_gamePropertyBag, _maze, values[num]);
            } while (t.Cell == Rectangle.Empty || t.Cell.Contains(_maze.Start) || t.Cell.Contains(_maze.End) || Items.Any(a => (a.Cell.Intersects(t.Cell))));

            Items.Add(t);
        }
        // flames
        for (var i = 0; i < 1; i++)
        {
            Flame f;
            do
            {
                f = new Flame(_gamePropertyBag, _maze);
            } while (f.Cell == Rectangle.Empty || f.Cell.Contains(_maze.Start) || f.Cell.Contains(_maze.End) || Items.Any(a => (a.Cell.Intersects(f.Cell))));

            Items.Add(f);
        }
    }

    private void CreateLevel1Items()
    {
        Items = new List<BaseItem>()
        {
            new Coin(_gamePropertyBag, _maze, 7,5), new Coin(_gamePropertyBag, _maze, 1, 19), new Coin(_gamePropertyBag, _maze, 15,1),
            new Diamond(_gamePropertyBag, _maze, 3, 5),
            new Daylight(_gamePropertyBag, _maze, 13,11),
            new ExtraTime(_gamePropertyBag, _maze, ExtraSeconds.Fifteen, 3, 17)
            // No flames
        };
    }

    private void CreateLevel2Items()
    {
        Items = new List<BaseItem>()
        {
            new Coin(_gamePropertyBag, _maze, 15, 13), new Coin(_gamePropertyBag, _maze, 11,1), new Coin(_gamePropertyBag, _maze, 29,3),
            new Coin(_gamePropertyBag, _maze, 26,33), new Coin(_gamePropertyBag, _maze, 31,7), new Coin(_gamePropertyBag, _maze, 5,9),
            new Diamond(_gamePropertyBag, _maze, 33, 11), new Diamond(_gamePropertyBag, _maze, 21, 31),
            new Daylight(_gamePropertyBag, _maze, 17,9), new Daylight(_gamePropertyBag, _maze, 3,25),
            new ExtraTime(_gamePropertyBag, _maze, ExtraSeconds.Fifteen, 1, 29), new ExtraTime(_gamePropertyBag, _maze, ExtraSeconds.Ten, 7, 5),
            new Flame(_gamePropertyBag, _maze, 31,17)
        };
    }
    private void CreateLevel3Items()
    {
        Items = new List<BaseItem>()
        {
            new Coin(_gamePropertyBag, _maze, 3,1), new Coin(_gamePropertyBag, _maze, 5,3), new Coin(_gamePropertyBag, _maze, 37,11),
            new Coin(_gamePropertyBag, _maze, 25,37), new Coin(_gamePropertyBag, _maze, 33,35), new Coin(_gamePropertyBag, _maze, 7,9),
            new Diamond(_gamePropertyBag, _maze, 5, 15),new Diamond(_gamePropertyBag, _maze, 25, 33), new Diamond(_gamePropertyBag, _maze, 1, 31),
            new Daylight(_gamePropertyBag, _maze, 21,13), new Daylight(_gamePropertyBag, _maze, 33,35),
            new ExtraTime(_gamePropertyBag, _maze, ExtraSeconds.Ten, 9, 17), new ExtraTime(_gamePropertyBag, _maze, ExtraSeconds.Fifteen, 7,5), new ExtraTime(_gamePropertyBag, _maze, ExtraSeconds.Twenty, 39,11),
            new Flame(_gamePropertyBag, _maze, 11,9), new Flame(_gamePropertyBag, _maze, 29,31)
        };
    }
    private void CreateLevel4Items()
    {
        Items = new List<BaseItem>()
        {
            new Coin(_gamePropertyBag, _maze, 7,5), new Coin(_gamePropertyBag, _maze, 41,1), new Coin(_gamePropertyBag, _maze, 23,21),
            new Coin(_gamePropertyBag, _maze, 19,11), new Coin(_gamePropertyBag, _maze, 5,37), new Coin(_gamePropertyBag, _maze, 27,35),
            new Diamond(_gamePropertyBag, _maze, 33, 29),new Diamond(_gamePropertyBag, _maze, 23, 21),new Diamond(_gamePropertyBag, _maze, 1, 21),
            new Daylight(_gamePropertyBag, _maze, 25,23),new Daylight(_gamePropertyBag, _maze, 10,7),new Daylight(_gamePropertyBag, _maze, 26,19),
            new ExtraTime(_gamePropertyBag, _maze, ExtraSeconds.Twenty, 3, 1),new ExtraTime(_gamePropertyBag, _maze, ExtraSeconds.Fifteen, 45, 7),
            new ExtraTime(_gamePropertyBag, _maze, ExtraSeconds.Ten, 1,27),new ExtraTime(_gamePropertyBag, _maze, ExtraSeconds.Ten, 29, 21),
            new Flame(_gamePropertyBag, _maze, 27,35), new Flame(_gamePropertyBag, _maze, 3,35)
        };
    }
    private void CreateLevel5Items()
    {
        Items = new List<BaseItem>()
        {
            new Coin(_gamePropertyBag, _maze, 49,8), new Coin(_gamePropertyBag, _maze, 23,27), new Coin(_gamePropertyBag, _maze, 43,17), new Coin(_gamePropertyBag, _maze, 38,25),
            new Coin(_gamePropertyBag, _maze, 3,39), new Coin(_gamePropertyBag, _maze, 45,38), new Coin(_gamePropertyBag, _maze, 11,43),
            new Diamond(_gamePropertyBag, _maze, 23,7),new Diamond(_gamePropertyBag, _maze, 47,25),new Diamond(_gamePropertyBag, _maze, 29,35),new Diamond(_gamePropertyBag, _maze, 17,15),
            new Daylight(_gamePropertyBag, _maze, 49,49),new Daylight(_gamePropertyBag, _maze, 1,49),new Daylight(_gamePropertyBag, _maze, 21,3),
            new ExtraTime(_gamePropertyBag, _maze, ExtraSeconds.Fifteen, 49,15),new ExtraTime(_gamePropertyBag, _maze, ExtraSeconds.Ten, 1,21),
            new ExtraTime(_gamePropertyBag, _maze, ExtraSeconds.Ten, 31,3),new ExtraTime(_gamePropertyBag, _maze, ExtraSeconds.Ten, 13,30),
            new Flame(_gamePropertyBag, _maze, 39,19), new Flame(_gamePropertyBag, _maze, 29,33)
        };
    }
    private void CreateLevel6Items()
    {
        Items = new List<BaseItem>()
        {
            new Coin(_gamePropertyBag, _maze, 7,5), new Coin(_gamePropertyBag, _maze, 27,5), new Coin(_gamePropertyBag, _maze, 1, 57), new Coin(_gamePropertyBag, _maze, 11,21),
            new Coin(_gamePropertyBag, _maze, 55,19), new Coin(_gamePropertyBag, _maze, 35,53), new Coin(_gamePropertyBag, _maze, 17,35),
            new Diamond(_gamePropertyBag, _maze, 57,55), new Diamond(_gamePropertyBag, _maze, 3,1), new Diamond(_gamePropertyBag, _maze, 33,25), new Diamond(_gamePropertyBag, _maze, 49,11),
            new Daylight(_gamePropertyBag, _maze, 15,11), new Daylight(_gamePropertyBag, _maze, 16,25), new Daylight(_gamePropertyBag, _maze, 55,37),
            new Daylight(_gamePropertyBag, _maze, 57,11), new Daylight(_gamePropertyBag, _maze, 16,53),
            new ExtraTime(_gamePropertyBag, _maze, ExtraSeconds.Ten, 21,51), new ExtraTime(_gamePropertyBag, _maze, ExtraSeconds.Ten, 47,27),
            new ExtraTime(_gamePropertyBag, _maze, ExtraSeconds.Fifteen, 1,51), new ExtraTime(_gamePropertyBag, _maze, ExtraSeconds.Twenty, 15,45),
            new Flame(_gamePropertyBag, _maze, 11,43), new Flame(_gamePropertyBag, _maze, 55,31)
        };
    }
    private void CreateLevel7Items()
    {
        Items = new List<BaseItem>()
        {
            new Coin(_gamePropertyBag, _maze, 17,25), new Coin(_gamePropertyBag, _maze, 13,19), new Coin(_gamePropertyBag, _maze, 37,57), new Coin(_gamePropertyBag, _maze, 59,63),
            new Coin(_gamePropertyBag, _maze, 39,61), new Coin(_gamePropertyBag, _maze, 21,17), new Coin(_gamePropertyBag, _maze, 25,29),
            new Diamond(_gamePropertyBag, _maze, 3,1), new Diamond(_gamePropertyBag, _maze, 59,1), new Diamond(_gamePropertyBag, _maze, 55,7), new Diamond(_gamePropertyBag, _maze, 33,41),
            new Daylight(_gamePropertyBag, _maze, 51,31), new Daylight(_gamePropertyBag, _maze, 25,55), new Daylight(_gamePropertyBag, _maze, 37,59), new Daylight(_gamePropertyBag, _maze, 44,39),
            new ExtraTime(_gamePropertyBag, _maze, ExtraSeconds.Ten, 23,41), new ExtraTime(_gamePropertyBag, _maze, ExtraSeconds.Ten, 37,63),
            new ExtraTime(_gamePropertyBag, _maze, ExtraSeconds.Ten, 1,5), new ExtraTime(_gamePropertyBag, _maze, ExtraSeconds.Ten, 59,37),
            new Flame(_gamePropertyBag, _maze, 13,11), new Flame(_gamePropertyBag, _maze, 59,17)
        };
    }
    private void CreateLevel8Items()
    {
        Items = new List<BaseItem>()
        {
            new Coin(_gamePropertyBag, _maze, 3,1), new Coin(_gamePropertyBag, _maze, 51,53), new Coin(_gamePropertyBag, _maze, 8,61), new Coin(_gamePropertyBag, _maze, 51,41),
            new Coin(_gamePropertyBag, _maze, 39,23), new Coin(_gamePropertyBag, _maze, 49,19), new Coin(_gamePropertyBag, _maze, 57,57),
            new Diamond(_gamePropertyBag, _maze, 63,63), new Diamond(_gamePropertyBag, _maze, 8,55), new Diamond(_gamePropertyBag, _maze, 53,55),
            new Diamond(_gamePropertyBag, _maze, 51,61), new Diamond(_gamePropertyBag, _maze, 5,7),
            new Daylight(_gamePropertyBag, _maze, 5,9), new Daylight(_gamePropertyBag, _maze, 9,61), new Daylight(_gamePropertyBag, _maze, 61,17), new Daylight(_gamePropertyBag, _maze, 39,61),
            new ExtraTime(_gamePropertyBag, _maze, ExtraSeconds.Twenty, 7,5), new ExtraTime(_gamePropertyBag, _maze, ExtraSeconds.Twenty, 55,53),
            new ExtraTime(_gamePropertyBag, _maze, ExtraSeconds.Ten, 63,27), new ExtraTime(_gamePropertyBag, _maze, ExtraSeconds.Fifteen, 1,35),
            new Flame(_gamePropertyBag, _maze, 1,63), new Flame(_gamePropertyBag, _maze, 39,13), new Flame(_gamePropertyBag, _maze, 61,7),
        };
    }
    private void CreateLevel9Items()
    {
        Items = new List<BaseItem>()
        {
            new Coin(_gamePropertyBag, _maze, 3,1), new Coin(_gamePropertyBag, _maze, 1,21), new Coin(_gamePropertyBag, _maze, 3,39), new Coin(_gamePropertyBag, _maze, 65,35),
            new Coin(_gamePropertyBag, _maze, 67,51), new Coin(_gamePropertyBag, _maze, 35,9), new Coin(_gamePropertyBag, _maze, 61,29),
            new Diamond(_gamePropertyBag, _maze, 3,5), new Diamond(_gamePropertyBag, _maze, 1,29), new Diamond(_gamePropertyBag, _maze, 22,37),
            new Diamond(_gamePropertyBag, _maze, 43,37), new Diamond(_gamePropertyBag, _maze, 65,49),
            new Daylight(_gamePropertyBag, _maze, 7,5), new Daylight(_gamePropertyBag, _maze, 43,9), new Daylight(_gamePropertyBag, _maze, 69,15), new Daylight(_gamePropertyBag, _maze, 53,33),
            new ExtraTime(_gamePropertyBag, _maze, ExtraSeconds.Ten, 9,3), new ExtraTime(_gamePropertyBag, _maze, ExtraSeconds.Ten, 67,47),
            new ExtraTime(_gamePropertyBag, _maze, ExtraSeconds.Ten, 53,37), new ExtraTime(_gamePropertyBag, _maze, ExtraSeconds.Ten, 15,45),
            new Flame(_gamePropertyBag, _maze, 13,11), new Flame(_gamePropertyBag, _maze, 39,55), new Flame(_gamePropertyBag, _maze, 21,19), new Flame(_gamePropertyBag, _maze, 3,43),
        };
    }

    /// <summary>
    /// Draws visible pickups and their collection effects.
    /// </summary>
    public void Draw()
    {
        //Items.ForEach(a => a.Draw());
        CellsToDraw.ForEach(a => a.Draw());
        foreach (var burst in _bursts)
        {
            var progress = burst.Age / 0.65f;
            for (var i = 0; i < 8; i++)
            {
                var angle = i * MathHelper.TwoPi / 8;
                var offset = new Vector2((float)Math.Cos(angle), (float)Math.Sin(angle)) * (20 + progress * 55);
                var position = burst.Position + offset;
                var size = (int)(18 - progress * 8);
                _gamePropertyBag.SpriteBatch.Draw(_gamePropertyBag.Content.PickupSparkle,
                    new Rectangle((int)position.X - size / 2, (int)position.Y - size / 2, size, size),
                    Color.White * (1f - progress));
            }
        }
    }

    /// <summary>
    /// Updates nearby pickups, collection rewards and fading collection effects.
    /// </summary>
    /// <param name="w">The wizard whose position and gameplay state are checked.</param>
    /// <param name="t">The level countdown that receives collected clock rewards.</param>
    /// <param name="ghosts">The level's creature collection.</param>
    /// <param name="gameTime">Timing information for the current frame.</param>
    public void Update(Wizard w, LevelTimer t, LevelGhosts ghosts, GameTime gameTime)
    {
        BonusMessageSeconds = Math.Max(0, BonusMessageSeconds - (float)gameTime.ElapsedGameTime.TotalSeconds);
        foreach (var burst in _bursts)
        {
            burst.Age += (float)gameTime.ElapsedGameTime.TotalSeconds;
        }

        _bursts.RemoveAll(burst => burst.Age >= 0.65f);
        UpdateCellsToDraw();
        UpdateTime(w, t, ghosts);
    }

    private void UpdateCellsToDraw()
    {
        var lowX = Convert.ToInt32(Math.Ceiling(_gamePropertyBag.Camera2D.Position.X - (float)_gamePropertyBag.GraphicsDevice.Viewport.Width / 2 - _maze.DefaultHorizontalCellSize));
        var highX = Convert.ToInt32(Math.Ceiling(_gamePropertyBag.Camera2D.Position.X + (float)_gamePropertyBag.GraphicsDevice.Viewport.Width / 2));
        var lowY = Convert.ToInt32(Math.Ceiling(_gamePropertyBag.Camera2D.Position.Y - (float)_gamePropertyBag.GraphicsDevice.Viewport.Height / 2 - _maze.DefaultVerticalCellSize));
        var highY = Convert.ToInt32(Math.Ceiling(_gamePropertyBag.Camera2D.Position.Y + (float)_gamePropertyBag.GraphicsDevice.Viewport.Height / 2));

        CellsToDraw = Items.Where(a => a.Cell.Y >= lowY && a.Cell.Y <= highY && a.Cell.X >= lowX && a.Cell.X <= highX).ToList();
    }

    private void UpdateTime(Wizard w, LevelTimer t, LevelGhosts ghosts)
    {
        foreach (var x in Items)
        {
            var wasRemoved = x.IsRemoved;
            var time = x as ExtraTime;
            if (time != null)
            {
                time.Update(w, t);
            }
            else if (x is Diamond diamond)
            {
                var danger = ghosts.Items.Any(g => !g.IsDead && !g.IsHit &&
                    DangerRules.IsNearby(g.Cell.Center, w.Cell.Center));
                diamond.Update(w, danger);
                if (!wasRemoved && diamond.IsRemoved && danger)
                {
                    BonusMessageSeconds = 2.5f;
                }
            }
            else
            {
                x.Update(w);
            }
            if (!wasRemoved && x.IsRemoved)
            {
                _bursts.Add(new PickupBurst { Position = x.Cell.Center.ToVector2() });
            }
        }
    }
}
