namespace AstralBreach.Domain.Run;

/// <summary>What one tribute costs to ascend a unit to <paramref name="TargetTier"/>, and what the run is left with.</summary>
/// <param name="TargetTier">The starting tier the ascension raises a unit to.</param>
/// <param name="Cost">What the tribute takes from the run's resources.</param>
/// <param name="CanAffordResources">Whether the run's resources cover <paramref name="Cost"/>.</param>
/// <param name="ResourcesAfter">The run's resources once the cost is paid; see <see cref="ForgeAscensionCost.Paid"/>.</param>
public sealed record ForgeAscensionQuote(int TargetTier, ForgeAscensionCost Cost, bool CanAffordResources, RunResources ResourcesAfter);
