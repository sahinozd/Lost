using System;
using Lost.Shared.Entities;
using Lost.Shared.Entities.Characters;
using Lost.Shared.Entities.Items;
using Lost.Shared.Helper;
using Microsoft.Xna.Framework;

namespace Lost.Shared.Level;

public class Level8 : BaseLevel
{
    /// <summary>
    /// Creates and initializes level eight.
    /// </summary>
    /// <param name="bag">The shared game state, assets and services.</param>
    public Level8(GamePropertyBag bag)
        : base(bag)
    {
        Initialize();
    }

    /// <summary>
    /// Prepares level eight's maze, encounters, timer and soundtrack.
    /// </summary>
    public new void Initialize()
    {
        PrepareLevel();

        base.Initialize();
        PropertyBag.GameSound.Play(LevelType);
    }

    /// <summary>
    ///     Prepare the monkey for the gamescreen.
    /// </summary>
    private void PrepareLevel()
    {
        LevelType = LevelType.Level8;
        TotalTime = new TimeSpan(0, 0, 0, 840);
        var cells = GenericsHelper.GetMazeCellArray(new Specific.Storage().Deserialize(LevelType));

        Maze = new Maze(cells, PropertyBag.UserData.Speed);
        //zet de character op begin positie
        PropertyBag.Camera2D.Position =
            new Vector2(
                Maze.Start.X * Maze.DefaultHorizontalCellSize +
                Maze.DefaultHorizontalCellSize / 2f,
                Maze.Start.Y * Maze.DefaultVerticalCellSize +
                Maze.DefaultVerticalCellSize / 2f);

        PrepareLevelVariables();

        Timer = new LevelTimer((int)TotalTime.TotalSeconds);
        Timer.Start();
    }

    private new void PrepareLevelVariables()
    {
        Ghosts = new LevelGhosts(PropertyBag, Maze, LevelType);

        LevelItemCollection = new LevelItems(PropertyBag, Maze, LevelType);

        base.PrepareLevelVariables();
    }
}
