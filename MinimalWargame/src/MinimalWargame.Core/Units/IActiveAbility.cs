namespace MinimalWargame.Core;

public interface IActiveAbility : IAbility
{
    int Range { get; }

    bool CanUse(GameState state, Unit user, Position target);
    void Use(GameState state, Unit user, Position target);
}
