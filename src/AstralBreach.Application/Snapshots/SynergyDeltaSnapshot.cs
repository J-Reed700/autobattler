using AstralBreach.Domain.Primitives;

namespace AstralBreach.Application.Snapshots;

/// <summary>A player trait synergy count or tier increase that deploying a card would trigger.</summary>
public sealed record SynergyDeltaSnapshot(
    UnitTrait Trait,
    int PreviousCount,
    int NewCount,
    int PreviousTier,
    int NewTier)
{
    /// <summary>Whether deploying the card crosses into a higher synergy tier.</summary>
    public bool CrossesTier => NewTier > PreviousTier;
}
