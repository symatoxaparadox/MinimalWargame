namespace MinimalWargame.Core;

public class GameEngine
{
    public GameState State { get; private set; }

    public GameEngine(GameState initialState)
    {
        State = initialState;
        State.RebuildAbilities();
    }

    public void ExecuteCommand(IGameCommand command)
    {
        command.Execute(State);
    }

    public void EndTurn()
    {
        State.CurrentTurnIndex++;
        State.CurrentFaction = State.CurrentFaction == Faction.Red
            ? Faction.Blue
            : Faction.Red;
    }

    public bool IsGameOver(out Faction? winner)
    {
        bool redAlive = State.Units.Any(u => u.Faction == Faction.Red && u.IsAlive);
        bool blueAlive = State.Units.Any(u => u.Faction == Faction.Blue && u.IsAlive);

        if (redAlive && blueAlive)
        {
            winner = null;
            return false;
        }

        if (redAlive)
        {
            winner = Faction.Red;
            return true;
        }

        if (blueAlive)
        {
            winner = Faction.Blue;
            return true;
        }

        winner = null;
        return true; // все умерли :)
    }
}
