using System.Collections.Generic;
using Microsoft.Xna.Framework;

namespace Lost.Shared.Helper;

public class RectangleArrayHelper
{
    private readonly int _defaultHorizontalCellSize;
    private readonly int _defaultVerticalCellSize;
    private readonly int _height;
    private readonly int _width;

    /// <summary>
    /// Stores the tile sizes and grid dimensions used to select nearby rectangles.
    /// </summary>
    /// <param name="xCellSize">The width of each tile in world units.</param>
    /// <param name="yCellSize">The height of each tile in world units.</param>
    /// <param name="width">The number of columns in the maze or tile grid.</param>
    /// <param name="height">The number of rows in the maze or tile grid.</param>
    public RectangleArrayHelper(int xCellSize, int yCellSize, int width, int height)
    {
        _defaultHorizontalCellSize = xCellSize;
        _defaultVerticalCellSize = yCellSize;
        _width = width;
        _height = height;
    }

    /// <summary>
    /// Returns rectangles near the camera position for drawing or collision checks.
    /// </summary>
    /// <param name="pos">The camera position in world coordinates.</param>
    /// <param name="arr">The tile rectangle grid, with empty rectangles ignored.</param>
    /// <returns>Nearby nonempty rectangles, including a small margin beyond the visible area.</returns>
    public List<Rectangle> GetRectanglesInViewPort(Vector2 pos, Rectangle[,] arr)
    {
        var constants = new GameConstants();
        var curX = (int)pos.X / _defaultHorizontalCellSize;
        var curY = (int)pos.Y / _defaultVerticalCellSize;
        const int extra = 2;

        var transWidth = ((constants.DefaultWidth / 2) / _defaultHorizontalCellSize);
        var transHeight = ((constants.DefaultHeight / 2) / _defaultVerticalCellSize);
        var lowX = (curX - transWidth - extra) < 0 ? 0 : (curX - transWidth - extra);
        var highX = curX + transWidth + extra > _width ? _width : curX + transWidth + extra;
        var lowY = (curY - transHeight - extra) < 0 ? 0 : (curY - transHeight - extra);
        var highY = curY + transHeight + extra > _height ? _height : curY + transHeight + extra;

        var r = new List<Rectangle>();
        for (var i = lowX; i < highX; i++)
        {
            for (var j = lowY; j < highY; j++)
            {
                if (arr[i, j] != Rectangle.Empty)
                {
                    r.Add(arr[i, j]);
                }
            }
        }
        return r;
    }
}
