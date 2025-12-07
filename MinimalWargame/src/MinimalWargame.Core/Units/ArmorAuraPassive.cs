using MinimalWargame.Core;

namespace MinimalWargame
{
    public class ArmorAuraPassive : IPassiveAbility
    {
        public string Name => "Armor Aura";
        public string Description => "Gives +1 armor to the owner.";
        public bool IsPassive => true;

        public void Apply(GameState state, Unit owner)
        {
            owner.Armor += 1;
        }
    }
}
