using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Battle.Queries;

/// <summary>A player trait synergy count or tier change that deploying a card would trigger.</summary>
/// <param name="Trait">The trait whose count increases.</param>
/// <param name="PreviousCount">Unique living player units with this trait before deployment.</param>
/// <param name="NewCount">Unique living player units with this trait after deployment.</param>
/// <param name="PreviousTier">Active synergy tier before deployment.</param>
/// <param name="NewTier">Active synergy tier after deployment.</param>
public sealed record SynergyPreviewDelta(
    UnitTrait Trait,
    int PreviousCount,
    int NewCount,
    int PreviousTier,
    int NewTier)
{
    /// <summary>Whether this deployment crosses into a higher synergy tier.</summary>
    public bool CrossesTier => NewTier > PreviousTier;
}
