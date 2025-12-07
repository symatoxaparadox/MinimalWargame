namespace MinimalWargame.Core;

public interface IGameStateStorage
{
    void Save(GameState state, string path);
    GameState Load(string path);
}
