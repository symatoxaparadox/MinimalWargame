using System.Text.Json.Serialization;

namespace MinimalWargame.Core;

public class Unit
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Name { get; set; } = string.Empty;
    public Faction Faction { get; set; }

    public Position Position { get; set; } = new Position();

    public int MaxHealth { get; set; }
    public int CurrentHealth { get; set; }

    public int Armor { get; set; }
    public int MoveRange { get; set; }
    public int AttackRange { get; set; }
    public int AttackDamage { get; set; }

    /// <summary>
    /// Пример пассивной способности: бонус к броне.
    /// </summary>
    public int PassiveArmorBonus { get; set; }

    [JsonIgnore] // коллекцию способностей не сериализуем, их можно восстановить по типу юнита
    public List<IAbility> Abilities { get; } = new();

    public bool IsAlive => CurrentHealth > 0;

    public void ApplyPassiveEffects()
    {
        Armor += PassiveArmorBonus;
    }

    public void TakeDamage(int amount)
    {
        int effectiveDamage = Math.Max(amount - Armor, 0);
        CurrentHealth = Math.Max(CurrentHealth - effectiveDamage, 0);
    }

    public override string ToString()
        => $"{Name} ({Faction}) HP: {CurrentHealth}/{MaxHealth} Pos: {Position}";
}
