using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Content.Promotions;

/// <summary>What a unit gains on reaching tier 2, beyond the flat promotion bonus: one stat of its movement archetype.</summary>
public readonly record struct VeteranBonus
{
    private readonly int _whole;
    private readonly double _fraction;

    private VeteranBonus(VeteranBonusKind kind, int whole, double fraction)
    {
        Kind = kind;
        _whole = whole;
        _fraction = fraction;
    }

    /// <summary>The stat the bonus raises.</summary>
    public VeteranBonusKind Kind { get; }

    /// <summary>True for the kinds counted in whole points (thorns, range, Max HP); false for those counted as a fraction.</summary>
    public bool IsWhole => Kind is VeteranBonusKind.Thorns or VeteranBonusKind.Range or VeteranBonusKind.MaxHp;

    /// <summary>How much it raises thorns, range or Max HP by.</summary>
    /// <exception cref="InvalidOperationException">The bonus is a fraction; read <see cref="Fraction"/>.</exception>
    public int Whole => IsWhole ? _whole : throw new InvalidOperationException($"A {Kind} bonus is a fraction, not a whole amount.");

    /// <summary>How much it raises leech, the execute threshold or haste by.</summary>
    /// <exception cref="InvalidOperationException">The bonus is a whole amount; read <see cref="Whole"/>.</exception>
    public double Fraction => !IsWhole ? _fraction : throw new InvalidOperationException($"A {Kind} bonus is a whole amount, not a fraction.");

    /// <summary>The Veteran bonus of units that move as <paramref name="archetype"/>.</summary>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="archetype"/> is not a <see cref="MovementArchetype"/> member.</exception>
    public static VeteranBonus For(MovementArchetype archetype) => archetype switch
    {
        MovementArchetype.Bulwark => Of(VeteranBonusKind.Thorns, 6),
        MovementArchetype.Vanguard => Of(VeteranBonusKind.Leech, 0.12),
        MovementArchetype.Skirmisher => Of(VeteranBonusKind.Range, 1),
        MovementArchetype.PhaseStalker => Of(VeteranBonusKind.ExecuteThreshold, 0.15),
        MovementArchetype.Swarm => Of(VeteranBonusKind.Haste, 0.15),
        MovementArchetype.Anchor => Of(VeteranBonusKind.MaxHp, 25),
        _ => throw new ArgumentOutOfRangeException(nameof(archetype), archetype, "Undefined movement archetype.")
    };

    private static VeteranBonus Of(VeteranBonusKind kind, int whole) => new(kind, whole, 0.0);

    private static VeteranBonus Of(VeteranBonusKind kind, double fraction) => new(kind, 0, fraction);
}
