using Microsoft.VisualStudio.TestTools.UnitTesting;
using MinimalWargame;
using MinimalWargame.Core;

namespace MinimalWargame.Tests
{
    [TestClass]
    public class CombatTests
    {
        [TestMethod]
        public void BasicAttack_ReducesTargetHealth_WithArmor()
        {
            var state = new GameState
            {
                Board = new Board(5, 5)
            };

            var attacker = new Unit
            {
                Name = "Attacker",
                Faction = Faction.Red,
                MaxHealth = 10,
                CurrentHealth = 10,
                Armor = 0,
                MoveRange = 0,
                AttackRange = 2,
                AttackDamage = 4
            };

            var defender = new Unit
            {
                Name = "Defender",
                Faction = Faction.Blue,
                MaxHealth = 10,
                CurrentHealth = 10,
                Armor = 1, // броня
                MoveRange = 0,
                AttackRange = 1,
                AttackDamage = 2
            };

            state.Units.Add(attacker);
            state.Units.Add(defender);

            state.Board.PlaceUnit(attacker, new Position(0, 0));
            state.Board.PlaceUnit(defender, new Position(1, 0));

            state.RebuildAbilities();

            var engine = new GameEngine(state);
            var cmd = new UseAbilityCommand(attacker.Id, 0, new Position(1, 0)); // 0 — BasicAttackAbility
            engine.ExecuteCommand(cmd);

            // Урон 4, броня 1 => проходящий урон 3 => HP 10 - 3 = 7
            Assert.AreEqual(7, defender.CurrentHealth);
        }
    }
}
