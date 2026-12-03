namespace AstralBreach.Application.Rules;

/// <summary>What Blight does.</summary>
/// <param name="HealingMultiplier">What the healing and Shield the afflicted unit gains is multiplied by.</param>
/// <param name="DetonationDamagePerStack">The Flux damage each stack deals to adjacent allies when the unit dies.</param>
/// <param name="TraitBurnIntervalSeconds">The seconds between the burns of the Blight trait's synergy.</param>
/// <param name="TraitStacksShedPerBurn">The stacks each of those burns sheds.</param>
public sealed record BlightFigures(double HealingMultiplier, int DetonationDamagePerStack, int TraitBurnIntervalSeconds, int TraitStacksShedPerBurn);
