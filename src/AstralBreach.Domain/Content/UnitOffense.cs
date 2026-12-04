using AstralBreach.Domain.Content.Stats;

namespace AstralBreach.Domain.Content;

/// <summary>How hard and how often a unit strikes: the power of its attacks and abilities, its haste, and its critical hits.</summary>
/// <param name="Attack">The power of the unit's attacks.</param>
/// <param name="Flux">The power of the unit's abilities.</param>
/// <param name="Haste">The unit's attacks per second; 0 for a unit that never attacks.</param>
/// <param name="CritChance">The chance, from 0 to 1, that an attack is a critical hit.</param>
/// <param name="CritMultiplier">What a critical hit multiplies the attack's damage by.</param>
public readonly record struct UnitOffense(int Attack, int Flux, double Haste, double CritChance, double CritMultiplier)
{
    /// <summary>The least haste a stat change or a slow leaves a unit that attacks.</summary>
    public const double MinimumHaste = 0.1;

    /// <summary>The least a critical hit multiplies its damage by: a critical hit never hits softer than a normal one.</summary>
    public const double MinimumCritMultiplier = 1.0;

    /// <summary>The decimal places a stat change keeps haste to: a thousandth.</summary>
    public const int HasteDecimals = 3;

    /// <summary>Rounds <paramref name="haste"/> to the precision the game keeps haste in.</summary>
    public static double RoundHaste(double haste) => Math.Round(haste, HasteDecimals);

    /// <summary>
    /// Whether the haste is in its range: at least 0.1 and to a thousandth, as a stat change keeps it, or 0 for a unit
    /// with no attack, which never attacks.
    /// </summary>
    public bool IsHasteInRange =>
        Haste == 0.0 ? Attack == 0 : Haste >= MinimumHaste && RoundHaste(Haste) == Haste;

    /// <summary>
    /// The offense with <paramref name="modifier"/>'s bonuses added. Power never falls below none and crit chance
    /// stays a chance; a unit that never attacks keeps its haste, and a slowing bonus leaves one that does still
    /// attacking.
    /// </summary>
    public UnitOffense With(StatModifier modifier) => this with
    {
        Attack = Math.Max(0, Attack + modifier.Attack),
        Flux = Math.Max(0, Flux + modifier.Flux),
        Haste = Haste <= 0.0 ? Haste : RoundHaste(Math.Max(MinimumHaste, Haste + modifier.Haste)),
        CritChance = Math.Clamp(CritChance + modifier.CritChance, 0.0, 1.0)
    };
}
