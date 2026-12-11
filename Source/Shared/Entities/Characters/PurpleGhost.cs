using Lost.Shared.Level;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Audio;

namespace Lost.Shared.Entities.Characters;

public class PurpleGhost : BaseGhost
{
    protected override float ChaseChance { get { return 0.3f; } }
    /// <summary>
    /// Creates a purple ghost and tries to place it at a random open cell.
    /// </summary>
    /// <param name="propertyBag">The shared game state, assets and services.</param>
    /// <param name="maze">The maze whose cells, positions and bounds are used.</param>
    public PurpleGhost(GamePropertyBag propertyBag, Maze maze)
        : base(propertyBag, maze)
    {
        Initialize();
        PrepareCellRandom();
    }

    /// <summary>
    /// Creates a purple ghost at the given maze coordinates.
    /// </summary>
    /// <param name="propertyBag">The shared game state, assets and services.</param>
    /// <param name="maze">The maze whose cells, positions and bounds are used.</param>
    /// <param name="x">The horizontal maze cell coordinate, not a pixel position.</param>
    /// <param name="y">The vertical maze cell coordinate, not a pixel position.</param>
    public PurpleGhost(GamePropertyBag propertyBag, Maze maze, int x, int y)
        : base(propertyBag, maze)
    {
        Initialize();
        PrepareCellSpecific(x, y);
    }

    public bool IsDark { get; set; }

    private void Initialize()
    {
        Texture = PropertyBag.Content.PurpleGhost;
    }

    /// <summary>
    /// Updates the purple ghost and handles the temporary darkness caused by contact.
    /// </summary>
    /// <param name="gameTime">Timing information for the current frame.</param>
    /// <param name="w">The wizard whose position and gameplay state are checked.</param>
    /// <param name="level">The level whose gameplay state is used.</param>
    public void Update(GameTime gameTime, Wizard w, BaseLevel level)
    {
        Time += (float)gameTime.ElapsedGameTime.TotalSeconds;
        while (Time > FrameTime)
        {
            // Play the next frame in the SpriteSheet
            FrameIndex++;
            // reset elapsed time
            Time = 0f;
        }
        if (FrameIndex >= TotalFrames)
        {
            FrameIndex = 0;
        }

        IntersectsWithWizard(w);
        if (Intersects && !IsHit)
        {
            if (PropertyBag.GameSound.GhostDissapearingSoundState != SoundState.Playing && !level.DarknessTimer.IsStarted())
            {
                PropertyBag.GameSound.PlayGhostDisappear();
            }

            w.Cell = Cell;
            StartTimer(level);

            if (!level.DarknessTimer.TimeUp)
            {
                level.IsLevelDark = true;
            }
            else
            {
                DieInstantly();
                if (IsDead)
                {
                    level.IsLevelDark = false;
                }
            }
        }
        else
        {
            if (!level.IsLevelDark)
            {
                Move(w);
            }
        }
    }

    private void InitializeTimer(BaseLevel level)
    {
        level.DarknessTimer = new LevelTimer(10);
    }

    private void StartTimer(BaseLevel level)
    {
        if (!IsDead && !level.IsLevelDark && !level.DarknessTimer.IsStarted())
        {
            InitializeTimer(level);
            level.DarknessTimer.Start();
        }
    }
}
