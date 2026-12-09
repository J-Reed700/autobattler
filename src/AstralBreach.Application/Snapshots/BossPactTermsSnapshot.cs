using AstralBreach.Domain.Content;
using AstralBreach.Domain.Run;

namespace AstralBreach.Application.Snapshots;

/// <summary>
/// The terms of the Awakened Boss pact: the sector an awakened boss fights in, and the Salvage its bounty pays in a
/// relic's place once the run owns every relic it could be granted.
/// </summary>
/// <param name="Sector">The sector an awakened boss fights in.</param>
/// <param name="SalvageInPlaceOfRelic">The Salvage the bounty pays when no relic is left to grant.</param>
public sealed record BossPactTermsSnapshot(SectorModifierRule Sector, int SalvageInPlaceOfRelic)
{
    /// <summary>The terms the Domain's pact sets.</summary>
    internal static BossPactTermsSnapshot OfThePact { get; } = new(BossPact.Sector, AwakenedBossBounty.SalvageInPlaceOfRelic);
}
