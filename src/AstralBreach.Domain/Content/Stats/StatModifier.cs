namespace AstralBreach.Domain.Content.Stats;

/// <summary>
/// Additive changes to a unit's stats; a stat left unset does not change, so the default changes nothing. A combat
/// buff from an effect is one of these, and so are the stat bonuses an item, an enchantment or an attached trigger
/// grants.
/// </summary>
public readonly record struct StatModifier
{
    public int MaxHp { get; init; }

    public int Attack { get; init; }

    public int Flux { get; init; }

    public int Armor { get; init; }

    public double Haste { get; init; }

    public double CritChance { get; init; }

    public double Leech { get; init; }

    public double ManaRegen { get; init; }

    public int Range { get; init; }
}
