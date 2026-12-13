using Lost.Shared.Entities;
using Lost.Shared.Entities.Characters;
using Lost.Shared.Entities.Items;
using Microsoft.Xna.Framework;

namespace Lost.Shared.Level;

public class LevelRandom : BaseLevel
{
    /// <summary>
    /// Creates and initializes a random maze level.
    /// </summary>
    /// <param name="bag">The shared game state, assets and services.</param>
    public LevelRandom(GamePropertyBag bag)
        : base(bag)
    {
        Initialize();
    }

    /// <summary>
    /// Generates the random maze and prepares its encounters, timer and soundtrack.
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
        const int mazeX = 45;
        const int mazeY = 45;
        LevelType = LevelType.LevelRandom;
        const int time = 420;

        Maze = new Maze(new MazeCreator(mazeX, mazeY, new Point(1, 1), false, addLoops: true).CreateMaze(),
            PropertyBag.UserData.Speed);
        //zet de character op begin positie
        PropertyBag.Camera2D.Position =
            new Vector2(
                Maze.Start.X * Maze.DefaultHorizontalCellSize +
                Maze.DefaultHorizontalCellSize / 2f,
                Maze.Start.Y * Maze.DefaultVerticalCellSize +
                Maze.DefaultVerticalCellSize / 2f);

        PrepareLevelVariables();

        Timer = new LevelTimer(time);
        Timer.Start();
    }

    private new void PrepareLevelVariables()
    {
        Ghosts = new LevelGhosts(PropertyBag, Maze, LevelType);
        LevelItemCollection = new LevelItems(PropertyBag, Maze, LevelType);
        base.PrepareLevelVariables();
    }
}
