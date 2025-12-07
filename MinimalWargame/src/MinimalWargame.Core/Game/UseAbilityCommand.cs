namespace MinimalWargame.Core;

public class UseAbilityCommand : IGameCommand
{
    public Guid UnitId { get; }
    public int AbilityIndex { get; }
    public Position Target { get; }

    public UseAbilityCommand(Guid unitId, int abilityIndex, Position target)
    {
        UnitId = unitId;
        AbilityIndex = abilityIndex;
        Target = target;
    }

    public void Execute(GameState state)
    {
        var unit = state.Units.Single(u => u.Id == UnitId);
        if (!unit.IsAlive)
            throw new InvalidOperationException("Dead unit cannot use abilities.");

        var ability = unit.Abilities[AbilityIndex] as IActiveAbility
                      ?? throw new InvalidOperationException("Ability is not active.");

        ability.Use(state, unit, Target);
    }
}
