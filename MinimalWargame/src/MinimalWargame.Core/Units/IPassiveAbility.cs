namespace MinimalWargame.Core;

public interface IPassiveAbility : IAbility
{
    void Apply(GameState state, Unit owner);
}
