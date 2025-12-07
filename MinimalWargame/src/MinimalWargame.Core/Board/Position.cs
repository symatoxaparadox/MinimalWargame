namespace MinimalWargame.Core;

public class Position
{
    public int X { get; set; }
    public int Y { get; set; }

    public Position() { }

    public Position(int x, int y)
    {
        X = x;
        Y = y;
    }

    public int DistanceTo(Position other)
    {
        return Math.Abs(X - other.X) + Math.Abs(Y - other.Y);
    }

    public override string ToString() => $"({X},{Y})";
}
