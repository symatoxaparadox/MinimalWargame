namespace MinimalWargame.Core;

public class Cell
{
    public Position Position { get; set; } = new Position();
    public TerrainType Terrain { get; set; } = TerrainType.Plain;

    // Один юнит на клетку
    public Unit? OccupyingUnit { get; set; }
}
