using Microsoft.VisualStudio.TestTools.UnitTesting;
using MinimalWargame;
using MinimalWargame.Core;
using System;

namespace MinimalWargame.Tests
{
    [TestClass]
    public class MovementTests
    {
        [TestMethod]
        public void MoveUnit_WithinMoveRange_ChangesPosition()
        {
            var state = new GameState
            {
                Board = new Board(5, 5)
            };

            var unit = new Unit
            {
                Name = "Test",
                Faction = Faction.Red,
                MaxHealth = 10,
                CurrentHealth = 10,
                Armor = 0,
                MoveRange = 3,
                AttackRange = 1,
                AttackDamage = 3
            };

            state.Units.Add(unit);
            state.Board.PlaceUnit(unit, new Position(0, 0));
            state.RebuildAbilities();

            var engine = new GameEngine(state);
            var cmd = new MoveUnitCommand(unit.Id, new Position(2, 1));
            engine.ExecuteCommand(cmd);

            Assert.AreEqual(2, unit.Position.X);
            Assert.AreEqual(1, unit.Position.Y);
        }

        [TestMethod]
        [ExpectedException(typeof(InvalidOperationException))]
        public void MoveUnit_TooFar_Throws()
        {
            var state = new GameState
            {
                Board = new Board(5, 5)
            };

            var unit = new Unit
            {
                Name = "Test",
                Faction = Faction.Red,
                MaxHealth = 10,
                CurrentHealth = 10,
                Armor = 0,
                MoveRange = 1,
                AttackRange = 1,
                AttackDamage = 3
            };

            state.Units.Add(unit);
            state.Board.PlaceUnit(unit, new Position(0, 0));
            state.RebuildAbilities();

            var engine = new GameEngine(state);
            // Двигаем дальше, чем MoveRange — должен быть Exception
            var cmd = new MoveUnitCommand(unit.Id, new Position(3, 0));
            engine.ExecuteCommand(cmd);
        }
    }
}
