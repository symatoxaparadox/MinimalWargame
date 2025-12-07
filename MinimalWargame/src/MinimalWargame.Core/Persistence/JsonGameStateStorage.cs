using System.Text.Json;

namespace MinimalWargame.Core;

public class JsonGameStateStorage : IGameStateStorage
{
    private readonly JsonSerializerOptions _options;

    public JsonGameStateStorage()
    {
        _options = new JsonSerializerOptions
        {
            WriteIndented = true
        };
    }

    public void Save(GameState state, string path)
    {
        var json = JsonSerializer.Serialize(state, _options);
        File.WriteAllText(path, json);
    }

    public GameState Load(string path)
    {
        var json = File.ReadAllText(path);
        var state = JsonSerializer.Deserialize<GameState>(json, _options)
                    ?? throw new InvalidOperationException("Failed to deserialize game state.");

        state.RebuildAbilities();
        return state;
    }
}
