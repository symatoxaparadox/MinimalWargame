using Microsoft.VisualStudio.TestTools.UnitTesting;
using MinimalWargame;
using MinimalWargame.Core;
using System.IO;

namespace MinimalWargame.Tests
{
    [TestClass]
    public class SerializationTests
    {
        [TestMethod]
        public void SaveAndLoad_PreservesUnitState()
        {
            var state = new GameState
            {
                Board = new Board(8, 8)
            };

            var unit = new Unit
            {
                Name = "Test",
                Faction = Faction.Red,
                MaxHealth = 10,
                CurrentHealth = 8,
                Armor = 1,
                MoveRange = 3,
                AttackRange = 2,
                AttackDamage = 4
            };

            state.Units.Add(unit);
            state.Board.PlaceUnit(unit, new Position(2, 3));
            state.RebuildAbilities();

            var storage = new JsonGameStateStorage();
            var path = Path.GetTempFileName();

            storage.Save(state, path);
            var loaded = storage.Load(path);

            File.Delete(path);

            Assert.AreEqual(state.Units.Count, loaded.Units.Count);
            Assert.AreEqual(state.Units[0].CurrentHealth, loaded.Units[0].CurrentHealth);
            Assert.AreEqual(state.Units[0].Position.X, loaded.Units[0].Position.X);
            Assert.AreEqual(state.Units[0].Position.Y, loaded.Units[0].Position.Y);
        }
    }
}
