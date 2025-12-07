namespace MinimalWargame.Core;

public interface IGameCommand
{
    void Execute(GameState state);
}
