namespace AstralBreach.Domain.Content.Promotions;

/// <summary>What a unit gains on reaching tier 3, beyond the flat promotion bonus.</summary>
/// <param name="AbilityMultiplier">What the unit's ability damage and healing is multiplied by.</param>
/// <param name="CritChance">The crit chance the unit gains.</param>
/// <param name="Armor">The armor the unit gains.</param>
public readonly record struct ApexBonus(double AbilityMultiplier, double CritChance, int Armor)
{
    /// <summary>The Apex bonus every unit gains.</summary>
    public static ApexBonus Standard { get; } = new(AbilityMultiplier: 1.35, CritChance: 0.10, Armor: 2);
}
