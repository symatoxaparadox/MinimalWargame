using MinimalWargame.Core;

namespace MinimalWargame.ConsoleApp;

public static class Program
{
    private const string SaveFile = "savegame.json";

    public static void Main()
    {
        GameState state;
        var storage = new JsonGameStateStorage();

        if (File.Exists(SaveFile))
        {
            Console.WriteLine("Loading game from save...");
            state = storage.Load(SaveFile);
        }
        else
        {
            Console.WriteLine("Creating new game...");
            state = CreateNewGame();
        }

        var engine = new GameEngine(state);

        while (true)
        {
            Console.WriteLine();
            PrintState(engine.State);

            if (engine.IsGameOver(out var winner))
            {
                Console.WriteLine("GAME OVER");
                if (winner.HasValue)
                    Console.WriteLine($"Winner: {winner}");
                else
                    Console.WriteLine("No winner (all dead)");
                break;
            }

            Console.WriteLine($"Current faction: {engine.State.CurrentFaction}");
            Console.WriteLine("Commands: move, attack, save, exit");
            Console.Write("> ");
            var input = Console.ReadLine();

            if (input == null) continue;
            if (input.Equals("exit", StringComparison.OrdinalIgnoreCase))
            {
                Console.WriteLine("Saving game and exiting...");
                storage.Save(engine.State, SaveFile);
                break;
            }

            if (input.Equals("save", StringComparison.OrdinalIgnoreCase))
            {
                storage.Save(engine.State, SaveFile);
                Console.WriteLine("Game saved.");
                continue;
            }

            try
            {
                HandleCommand(engine, input);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
            }
        }
    }

    private static GameState CreateNewGame()
    {
        var state = new GameState
        {
            Board = new Board(8, 8),
            CurrentFaction = Faction.Red
        };

        var red = new Unit
        {
            Name = "Red Soldier",
            Faction = Faction.Red,
            MaxHealth = 10,
            CurrentHealth = 10,
            Armor = 1,
            MoveRange = 3,
            AttackRange = 2,
            AttackDamage = 4,
            PassiveArmorBonus = 1
        };

        var blue = new Unit
        {
            Name = "Blue Soldier",
            Faction = Faction.Blue,
            MaxHealth = 10,
            CurrentHealth = 10,
            Armor = 0,
            MoveRange = 3,
            AttackRange = 2,
            AttackDamage = 4,
            PassiveArmorBonus = 0
        };

        state.Units.Add(red);
        state.Units.Add(blue);

        state.Board.PlaceUnit(red, new Position(1, 1));
        state.Board.PlaceUnit(blue, new Position(6, 6));

        state.Board.GetCell(new Position(3, 3)).Terrain = TerrainType.Obstacle;
        state.Board.GetCell(new Position(3, 4)).Terrain = TerrainType.Obstacle;
        state.Board.GetCell(new Position(4, 3)).Terrain = TerrainType.Obstacle;

        state.RebuildAbilities();

        return state;
    }


    private static void PrintBoard(GameState state)
    {
        Console.WriteLine("Board:");

        for (int y = 0; y < state.Board.Height; y++)
        {
            for (int x = 0; x < state.Board.Width; x++)
            {
                var pos = new Position(x, y);
                var cell = state.Board.GetCell(pos);

                char ch = '.';

                if (cell.Terrain == TerrainType.Obstacle)
                    ch = '#';

                if (cell.OccupyingUnit != null)
                {
                    ch = cell.OccupyingUnit.Faction == Faction.Red ? 'R' : 'B';
                }

                Console.Write(ch);
            }

            Console.WriteLine();
        }
    }

    private static void PrintState(GameState state)
    {
        PrintBoard(state);
        Console.WriteLine();

        foreach (var unit in state.Units)
        {
            Console.WriteLine(unit);
        }
    }


    private static void HandleCommand(GameEngine engine, string input)
    {
        var tokens = input.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        if (tokens.Length == 0) return;

        switch (tokens[0].ToLowerInvariant())
        {
            case "move":
                // move <unitIndex> <x> <y>
                if (tokens.Length != 4) throw new Exception("Usage: move <unitIndex> <x> <y>");

                int ui = int.Parse(tokens[1]);
                int x = int.Parse(tokens[2]);
                int y = int.Parse(tokens[3]);

                var unit = engine.State.Units[ui];
                if (unit.Faction != engine.State.CurrentFaction)
                    throw new Exception("It's not this unit's faction turn.");

                var moveCmd = new MoveUnitCommand(unit.Id, new Position(x, y));
                engine.ExecuteCommand(moveCmd);
                engine.EndTurn();
                break;

            case "attack":
                // attack <unitIndex> <targetX> <targetY>
                if (tokens.Length != 4) throw new Exception("Usage: attack <unitIndex> <x> <y>");

                int ai = int.Parse(tokens[1]);
                int tx = int.Parse(tokens[2]);
                int ty = int.Parse(tokens[3]);

                var attacker = engine.State.Units[ai];
                if (attacker.Faction != engine.State.CurrentFaction)
                    throw new Exception("It's not this unit's faction turn.");

                var cmd = new UseAbilityCommand(attacker.Id, 0, new Position(tx, ty));
                engine.ExecuteCommand(cmd);
                engine.EndTurn();
                break;

            default:
                throw new Exception("Unknown command.");
        }
    }
}
