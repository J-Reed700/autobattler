using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Content.Promotions;

/// <summary>What a unit gains on reaching tier 2, beyond the flat promotion bonus: one stat of its movement archetype.</summary>
/// <param name="Kind">The stat the bonus raises.</param>
/// <param name="Amount">How much it raises it by: a whole amount for thorns, range and Max HP, a fraction for the rest.</param>
public readonly record struct VeteranBonus(VeteranBonusKind Kind, double Amount)
{
    /// <summary>The Veteran bonus of units that move as <paramref name="archetype"/>.</summary>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="archetype"/> is not a <see cref="MovementArchetype"/> member.</exception>
    public static VeteranBonus For(MovementArchetype archetype) => archetype switch
    {
        MovementArchetype.Bulwark => new(VeteranBonusKind.Thorns, 6),
        MovementArchetype.Vanguard => new(VeteranBonusKind.Leech, 0.12),
        MovementArchetype.Skirmisher => new(VeteranBonusKind.Range, 1),
        MovementArchetype.PhaseStalker => new(VeteranBonusKind.ExecuteThreshold, 0.15),
        MovementArchetype.Swarm => new(VeteranBonusKind.Haste, 0.15),
        MovementArchetype.Anchor => new(VeteranBonusKind.MaxHp, 25),
        _ => throw new ArgumentOutOfRangeException(nameof(archetype), archetype, "Undefined movement archetype.")
    };
}
