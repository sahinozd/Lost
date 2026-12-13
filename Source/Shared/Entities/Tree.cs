using System;
using System.Collections.Generic;
using System.Linq;
using Lost.Shared.Helper;
using Lost.Shared.Level;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Lost.Shared.Entities;

public class Tree : BaseEntity
{
    private RectangleArrayHelper _rHelper;
    private LevelType _levelType;

    /// <summary>
    /// Prepares the level's wall textures and tile bounds.
    /// </summary>
    /// <param name="propertyBag">The shared game state, assets and services.</param>
    /// <param name="maze">The maze whose cells, positions and bounds are used.</param>
    /// <param name="levelType">The level whose assets or state are requested.</param>
    public Tree(GamePropertyBag propertyBag, Maze maze, LevelType levelType)
        : base(propertyBag, maze)
    {
        _levelType = levelType;
        Initialize();
    }

    public static int DrawOffset { get; private set; }

    public static int DrawSizeAddition
    {
        get;
        private set;
    }

    public List<Rectangle> CellsToDraw { get; set; }
    public List<Rectangle> CellsToDrawOriginal { get; set; }

    private void Initialize()
    {
        CellsToDraw = new List<Rectangle>();
        CellsToDrawOriginal = new List<Rectangle>();
        Texture = GetTexture();
        _rHelper = new RectangleArrayHelper(Maze.DefaultHorizontalCellSize, Maze.DefaultVerticalCellSize, Maze.HorizontalCells, Maze.VerticalCells);
    }
    private Texture2D GetTexture()
    {
        var tmp = PropertyBag.Content.Tree;

        switch (_levelType)
        {
            case LevelType.Level1:
            case LevelType.Level9:
            case LevelType.LevelRandom:
                DrawOffset = 22;
                DrawSizeAddition = 45;
                break;
            case LevelType.Level2:
                tmp = PropertyBag.Content.Wall;
                DrawOffset = 0;
                DrawSizeAddition = 0;
                break;
            case LevelType.Level3:
            case LevelType.Level7:
                tmp = PropertyBag.Content.Wall;
                DrawOffset = 0;
                DrawSizeAddition = 0;
                break;
            case LevelType.Level4:
                tmp = PropertyBag.Content.Tree2;
                DrawOffset = 22;
                DrawSizeAddition = 45;
                break;
            case LevelType.Level5:
                tmp = PropertyBag.Content.Wall;
                DrawOffset = 0;
                DrawSizeAddition = 0;
                break;
            case LevelType.Level6:
            case LevelType.Level8:
                tmp = PropertyBag.Content.Wall;
                DrawOffset = 0;
                DrawSizeAddition = 0;
                break;

            case LevelType.None:
                break;
        }

        return tmp;
    }

    /// <summary>
    /// Draws the visible walls that have not been dissolved into paths.
    /// </summary>
    public void Draw()
    {
        var masonry = DrawOffset == 0;
        var tint = _levelType == LevelType.Level3 || _levelType == LevelType.Level7
            ? new Color(180, 193, 230)
            : _levelType == LevelType.Level5 ? new Color(225, 195, 158) : Color.White;
        for (var i = 0; i < CellsToDraw.Count; i++)
        {
            var cell = CellsToDraw[i];
            PropertyBag.SpriteBatch.Draw(Texture, cell, tint);
            if (!masonry)
            {
                continue;
            }

            var x = cell.X / Maze.DefaultHorizontalCellSize;
            var y = cell.Y / Maze.DefaultVerticalCellSize;
            if (IsPath(x, y - 1))
            {
                PropertyBag.SpriteBatch.Draw(PropertyBag.Content.UiPixel, new Rectangle(cell.X, cell.Y, cell.Width, 6), Color.LightSlateGray);
            }

            if (IsPath(x, y + 1))
            {
                PropertyBag.SpriteBatch.Draw(PropertyBag.Content.UiPixel, new Rectangle(cell.X, cell.Bottom - 8, cell.Width, 8), Color.Black * 0.85f);
            }

            if (IsPath(x - 1, y))
            {
                PropertyBag.SpriteBatch.Draw(PropertyBag.Content.UiPixel, new Rectangle(cell.X, cell.Y, 5, cell.Height), Color.Black * 0.65f);
            }

            if (IsPath(x + 1, y))
            {
                PropertyBag.SpriteBatch.Draw(PropertyBag.Content.UiPixel, new Rectangle(cell.Right - 5, cell.Y, 5, cell.Height), Color.Black * 0.65f);
            }
            if ((x * 7 + y * 11) % 9 == 0)
            {
                DrawLandmark(cell);
            }
        }
    }

    private void DrawLandmark(Rectangle cell)
    {
        var pixel = PropertyBag.Content.UiPixel;
        var batch = PropertyBag.SpriteBatch;
        var center = cell.Center.X;
        if (_levelType == LevelType.Level3)
        {
            var stone = new Color(105, 121, 119);
            batch.Draw(pixel, new Rectangle(center - 18, cell.Y + 25, 36, 48), stone);
            batch.Draw(pixel, new Rectangle(center - 12, cell.Y + 19, 24, 6), stone);
            batch.Draw(pixel, new Rectangle(center - 2, cell.Y + 34, 4, 22), Color.LightSlateGray);
            batch.Draw(pixel, new Rectangle(center - 9, cell.Y + 40, 18, 4), Color.LightSlateGray);
        }
        else if (_levelType == LevelType.Level5)
        {
            var gold = new Color(182, 146, 93);
            batch.Draw(pixel, new Rectangle(center - 3, cell.Y + 22, 6, 48), gold);
            batch.Draw(pixel, new Rectangle(center - 14, cell.Y + 34, 28, 6), gold);
        }
        else if (_levelType == LevelType.Level8)
        {
            var ember = new Color(148, 79, 125);
            batch.Draw(pixel, new Rectangle(center - 20, cell.Y + 35, 40, 3), ember);
            batch.Draw(pixel, new Rectangle(center - 3, cell.Y + 24, 6, 28), ember);
        }
    }

    private bool IsPath(int x, int y)
    {
        return x >= 0 && y >= 0 && x < Maze.HorizontalCells && y < Maze.VerticalCells &&
            Maze.Cells[x, y].Value == 0;
    }

    /// <summary>
    /// Refreshes the wall tiles to draw for the camera's current view.
    /// </summary>
    /// <param name="gametime">Timing information for the current frame.</param>
    public void Update(GameTime gametime)
    {
        UpdateCellsToDraw();
    }

    private void UpdateCellsToDraw()
    {
        var lowX = Convert.ToInt32(Math.Ceiling(PropertyBag.Camera2D.Position.X - (float)GameConstants.DefaultWidth / 2 - Maze.DefaultHorizontalCellSize));
        var highX = Convert.ToInt32(Math.Ceiling(PropertyBag.Camera2D.Position.X + (float)GameConstants.DefaultWidth / 2));
        var lowY = Convert.ToInt32(Math.Ceiling(PropertyBag.Camera2D.Position.Y - (float)GameConstants.DefaultHeight / 2 - Maze.DefaultVerticalCellSize));
        var highY = Convert.ToInt32(Math.Ceiling(PropertyBag.Camera2D.Position.Y + (float)GameConstants.DefaultHeight / 2));

        var tmp = _rHelper.GetRectanglesInViewPort(PropertyBag.Camera2D.Position, Maze.TreeCells).Where(a => a.Y >= lowY && a.Y <= highY && a.X >= lowX && a.X <= highX).ToList();
        CellsToDraw = tmp.Where(a => a.Y >= lowY && a.Y <= highY && a.X >= lowX && a.X <= highX).Select(
            b =>
            {
                b.X -= DrawOffset;
                b.Y -= DrawOffset;
                b.Width += DrawSizeAddition;
                b.Height += DrawSizeAddition;
                return b;
            }).ToList();

        CellsToDrawOriginal = tmp.Where(a => a.Y >= lowY && a.Y <= highY && a.X >= lowX && a.X <= highX).ToList();
    }
}
