using System;
using System.Collections.Generic;
using Lost.Shared.Helper;
using Lost.Shared.Level;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Lost.Shared.Entities;

public class Ground : BaseEntity
{
    private RectangleArrayHelper _rHelper;
    private Texture2D _textureFinish;
    private Texture2D _textureVisited;
    private LevelType _levelType;
    private float _visualAge;

    /// <summary>
    /// Prepares the level's floor textures and tile bounds.
    /// </summary>
    /// <param name="propertyBag">The shared game state, assets and services.</param>
    /// <param name="maze">The maze whose cells, positions and bounds are used.</param>
    /// <param name="levelType">The level whose assets or state are requested.</param>
    public Ground(GamePropertyBag propertyBag, Maze maze, LevelType levelType)
        : base(propertyBag, maze)
    {
        _levelType = levelType;
        Initialize();
    }

    public List<Rectangle> CellsToDraw { get; set; }

    private void Initialize()
    {
        CellsToDraw = new List<Rectangle>();
        Texture = GetTexture();
        _rHelper = new RectangleArrayHelper(Maze.DefaultHorizontalCellSize, Maze.DefaultVerticalCellSize, Maze.HorizontalCells, Maze.VerticalCells);
        _textureVisited = PropertyBag.Content.GroundVisited;
        _textureFinish = PropertyBag.Content.GroundFinish;
    }

    private Texture2D GetTexture()
    {
        var tmp = PropertyBag.Content.Ground;

        switch (_levelType)
        {
            case LevelType.Level1:
            case LevelType.Level5:
            case LevelType.Level8:
            case LevelType.LevelRandom:
                break;
            case LevelType.Level2:
            case LevelType.Level6:
                tmp = PropertyBag.Content.Ground2;
                break;
            case LevelType.Level3:
                tmp = PropertyBag.Content.Ground4;
                break;
            case LevelType.Level4:
            case LevelType.Level7:
                tmp = PropertyBag.Content.Ground3;
                break;
            case LevelType.Level9:
                tmp = PropertyBag.Content.Ground5;
                break;
            case LevelType.None:
                break;
        }

        return tmp;
    }

    /// <summary>
    /// Draws the floor tiles currently in view, including visited paths and the exit.
    /// </summary>
    public void Draw()
    {
        for (var i = 0; i < CellsToDraw.Count; i++)
        {
            var mc = Maze.Cells[CellsToDraw[i].X / Maze.DefaultHorizontalCellSize, CellsToDraw[i].Y / Maze.DefaultVerticalCellSize];
            if (mc.X == Maze.End.X && mc.Y == Maze.End.Y)
            {
                var tile = CellsToDraw[i];
                PropertyBag.SpriteBatch.Draw(_textureFinish, tile, Color.White);
                var pulse = .26f + .08f * (float)Math.Sin(_visualAge * 2.4f);
                var glow = new Rectangle(tile.X + tile.Width / 8, tile.Y + tile.Height / 8,
                    tile.Width * 3 / 4, tile.Height * 3 / 4);
                PropertyBag.SpriteBatch.Draw(PropertyBag.Content.FireGlow, glow, Color.LimeGreen * pulse);
            }
            else
            {
                PropertyBag.SpriteBatch.Draw(Texture, CellsToDraw[i], Color.White);
                if (mc.IsVisited && PropertyBag.UserData.HasTrace)
                {
                    PropertyBag.SpriteBatch.Draw(_textureVisited, TraceBounds(CellsToDraw[i]), Color.White);
                }
            }
        }
    }

    /// <summary>
    /// Centers a half-sized visited-path marker within a floor tile.
    /// </summary>
    /// <param name="tile">The bounds of the floor tile.</param>
    /// <returns>The bounds used to draw its visited-path marker.</returns>
    public static Rectangle TraceBounds(Rectangle tile)
    {
        var width = tile.Width / 2;
        var height = tile.Height / 2;
        return new Rectangle(tile.X + (tile.Width - width) / 2,
            tile.Y + (tile.Height - height) / 2, width, height);
    }

    /// <summary>
    /// Refreshes the floor tiles to draw for the camera's current view.
    /// </summary>
    /// <param name="gametime">Timing information for the current frame.</param>
    public void Update(GameTime gametime)
    {
        _visualAge += (float)gametime.ElapsedGameTime.TotalSeconds;
        UpdateCellsToDraw();
    }

    private void UpdateCellsToDraw()
    {
        CellsToDraw = _rHelper.GetRectanglesInViewPort(PropertyBag.Camera2D.Position, Maze.PathCells);
        //CellsToDraw = Maze.PathCells.Where(a => a.Y >= lowY && a.Y <= highY && a.X >= lowX && a.X <= highX).ToList();// && a.Y >= lowY && a.Y <= highY).ToList();
    }
}
