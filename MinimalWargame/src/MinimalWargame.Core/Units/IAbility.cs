namespace MinimalWargame.Core;

public interface IAbility
{
    string Name { get; }
    string Description { get; }
    bool IsPassive { get; }
}
