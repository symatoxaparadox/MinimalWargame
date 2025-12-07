namespace MinimalWargame.Core;

public class MoveUnitCommand : IGameCommand
{
    public Guid UnitId { get; }
    public Position Target { get; }

    public MoveUnitCommand(Guid unitId, Position target)
    {
        UnitId = unitId;
        Target = target;
    }

    public void Execute(GameState state)
    {
        var unit = state.Units.Single(u => u.Id == UnitId);
        if (!unit.IsAlive)
            throw new InvalidOperationException("Dead unit cannot move.");

        if (!state.Board.IsInside(Target))
            throw new InvalidOperationException("Target is outside the board.");

        var distance = unit.Position.DistanceTo(Target);
        if (distance > unit.MoveRange)
            throw new InvalidOperationException("Target is too far.");

        var targetCell = state.Board.GetCell(Target);
        if (targetCell.Terrain == TerrainType.Obstacle)
            throw new InvalidOperationException("Target cell is blocked.");

        if (targetCell.OccupyingUnit != null)
            throw new InvalidOperationException("Target cell is occupied.");

        state.Board.MoveUnit(unit, Target);
    }
}
