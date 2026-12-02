namespace AstralBreach.Domain.Content;

/// <summary>A unit's mana: how much fills its cast, and how fast it fills.</summary>
/// <param name="Max">The mana that fills the unit's cast; 0 for a unit that has no cast.</param>
/// <param name="Regen">The mana the unit gains each second.</param>
public readonly record struct UnitMana(int Max, double Regen)
{
    /// <summary>
    /// The mana with <paramref name="bonus"/> added to its regeneration, which never falls below none. A unit that has
    /// no cast gains no mana, so a bonus leaves its regeneration as it is.
    /// </summary>
    public UnitMana WithRegenBonus(double bonus) => Max <= 0 ? this : this with { Regen = Math.Max(0.0, Regen + bonus) };
}
