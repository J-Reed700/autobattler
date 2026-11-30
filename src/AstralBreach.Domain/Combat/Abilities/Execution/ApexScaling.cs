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
        Apply(source, baseAmount + (int)Math.Round(value * ratio));

    private static int Apply(Unit? source, int amount) =>
        source is null ? amount : (int)Math.Round(amount * source.ApexAbilityMultiplier);
}
