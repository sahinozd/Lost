using Lost.Shared.Entities;
using Lost.Shared.Helper.ResolutionIndependentRenderer;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Lost.Tests;

public class MazeMovementTests
{
    [Fact]
    public void OpenPathMovesWithoutSnappingToCellCenter()
    {
        var maze = CreateMaze();
        var camera = new Camera2D(null!) { Position = new Vector2(180, 160) };

        maze.Move(default(Viewport), camera, Direction.Left, Rectangle.Empty, []);

        Assert.Equal(new Vector2(184, 160), camera.Position);
    }

    [Theory]
    [InlineData(160, 164)]
    [InlineData(178, 180)]
    public void BlockedTurnMovesSmoothlyTowardAlignment(int y, int expected)
    {
        var maze = CreateMaze();
        var camera = new Camera2D(null!) { Position = new Vector2(180, y) };
        var trees = new List<Rectangle> { new(240, 120, 120, 120) };

        maze.Move(default(Viewport), camera, Direction.Left, Rectangle.Empty, trees);

        Assert.Equal(new Vector2(180, expected), camera.Position);
    }

    [Fact]
    public void BlockedTurnDoesNotMoveIntoAnotherWall()
    {
        var maze = CreateMaze();
        var camera = new Camera2D(null!) { Position = new Vector2(180, 160) };
        var trees = new List<Rectangle>
        {
            new(240, 120, 120, 120),
            new(120, 220, 120, 120)
        };

        maze.Move(default(Viewport), camera, Direction.Left, Rectangle.Empty, trees);

        Assert.Equal(new Vector2(180, 160), camera.Position);
    }

    private static Maze CreateMaze()
    {
        var cells = new MazeCell[3, 3];
        for (var x = 0; x < 3; x++)
        {
            for (var y = 0; y < 3; y++)
            {
                cells[x, y] = new MazeCell();
            }
        }

        return new Maze(cells, 4);
    }
}
