namespace MinimalWargame.Core;

public class BasicAttackAbility : IActiveAbility
{
    public string Name => "Basic Attack";
    public string Description => "Deals damage to one enemy unit in range.";
    public bool IsPassive => false;

    public int Range { get; }

    public BasicAttackAbility(int range)
    {
        Range = range;
    }

    public bool CanUse(GameState state, Unit user, Position target)
    {
        if (!state.Board.IsInside(target))
            return false;

        var distance = user.Position.DistanceTo(target);
        if (distance > Range) return false;

        var cell = state.Board.GetCell(target);
        var targetUnit = cell.OccupyingUnit;
        return targetUnit is { IsAlive: true } enemy &&
               enemy.Faction != user.Faction;
    }

    public void Use(GameState state, Unit user, Position target)
    {
        if (!CanUse(state, user, target))
            throw new InvalidOperationException("Ability cannot be used on this target.");

        var cell = state.Board.GetCell(target);
        var enemy = cell.OccupyingUnit!;
        enemy.TakeDamage(user.AttackDamage);
    }
}
