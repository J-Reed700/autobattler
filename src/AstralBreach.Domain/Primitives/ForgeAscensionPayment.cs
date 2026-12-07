namespace AstralBreach.Domain.Primitives;

/// <summary>
/// The player's chosen payment option from the Forge Camp's offered Ascension tributes, plus the sacrifice asset
/// required by that tribute (if any). Resource-only tributes (Salvage / Blood Tithe) use <see cref="ResourceOnly"/>.
/// </summary>
public sealed record ForgeAscensionPayment(
    ForgeAscensionTributeKind Tribute,
    RunCardId? SacrificeCardId,
    GearSacrificeTarget? SacrificeGear,
    RelicDefId? SacrificeRelicId)
{
    public static ForgeAscensionPayment ResourceOnly(ForgeAscensionTributeKind tribute) => new(tribute, null, null, null);

    public static ForgeAscensionPayment WithCard(ForgeAscensionTributeKind tribute, RunCardId cardId) => new(tribute, cardId, null, null);

    public static ForgeAscensionPayment WithGear(ForgeAscensionTributeKind tribute, GearSacrificeTarget gear) => new(tribute, null, gear, null);

    public static ForgeAscensionPayment WithRelic(ForgeAscensionTributeKind tribute, RelicDefId relicId) => new(tribute, null, null, relicId);
}
