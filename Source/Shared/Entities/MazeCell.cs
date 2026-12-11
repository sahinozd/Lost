namespace Lost.Shared.Entities;

public class MazeCell
{
    public int X { get; set; }
    public int Y { get; set; }

    public bool IsVisited { get; set; }
    public int Value { get; set; }
}
