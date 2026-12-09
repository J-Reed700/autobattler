using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Run;

/// <summary>
/// What beating an awakened boss pays on top of its Salvage: an unowned relic, drawn with rare relics weighted above the
/// rest, or, once the run owns every relic it could be granted, Salvage in its place, as much as the lowest base price of a
/// rare relic in the Void Market.
/// </summary>
/// <param name="RelicId">The relic the bounty granted; null when it paid <see cref="Salvage"/> in the relic's place.</param>
public sealed record AwakenedBossBounty(RelicDefId? RelicId)
{
    /// <summary>The Salvage a bounty pays in place of a relic once the run owns every relic.</summary>
    public static int SalvageInPlaceOfRelic { get; } = ShopPriceRanges.ForRelic(RelicRarity.Rare).Lowest;

    /// <summary>The Salvage this bounty paid: none when it granted a relic.</summary>
    public int Salvage => RelicId is null ? SalvageInPlaceOfRelic : 0;
}
