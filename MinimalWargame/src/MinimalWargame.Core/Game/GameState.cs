using MinimalWargame.Core;
using System.Linq;

namespace MinimalWargame
{
    public class GameState
    {
        public Board Board { get; set; } = new Board();
        public List<Unit> Units { get; set; } = new();
        public int CurrentTurnIndex { get; set; }
        public Faction CurrentFaction { get; set; } = Faction.Red;

        public void RebuildAbilities()
        {
            foreach (var unit in Units)
            {
                unit.Abilities.Clear();

                // Активная способность — базовая атака
                unit.Abilities.Add(new BasicAttackAbility(unit.AttackRange));

                // Если у юнита есть пассивный бонус к броне — добавляем пассивку
                if (unit.PassiveArmorBonus > 0)
                {
                    unit.Abilities.Add(new ArmorAuraPassive());
                }

                // Применяем все пассивные способности
                foreach (var passive in unit.Abilities.OfType<IPassiveAbility>())
                {
                    passive.Apply(this, unit);
                }
            }
        }
    }
}
