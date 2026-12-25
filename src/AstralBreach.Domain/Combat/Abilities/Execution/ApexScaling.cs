using AstralBreach.Domain.Combat.Entities;

namespace AstralBreach.Domain.Combat.Abilities.Execution;

/// <summary>
/// What a source's abilities deal: the amount times the source's apex multiplier, rounded. The unit's multiplier
/// is 1 below the apex tier, so which tiers scale is decided by the unit alone.
/// </summary>
internal static class ApexScaling
{
    /// <summary>Base plus value times ratio, rounded; then the source's apex multiplier.</summary>
    public static int Scaled(Unit? source, int baseAmount, int value, double ratio) =>
        Scaled(baseAmount, value, ratio, source?.ApexAbilityMultiplier ?? 1.0);

    /// <summary>Base plus value times ratio, rounded; then <paramref name="apexMultiplier"/>, rounded.</summary>
    public static int Scaled(int baseAmount, int value, double ratio, double apexMultiplier) =>
        (int)Math.Round((baseAmount + (int)Math.Round(value * ratio)) * apexMultiplier);
}
