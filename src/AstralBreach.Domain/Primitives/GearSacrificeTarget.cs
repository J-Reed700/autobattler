namespace AstralBreach.Domain.Primitives;

/// <summary>Identifies one owned Cybernetic Gear item to permanently smelt for a Forge Ascension tribute.</summary>
public sealed record GearSacrificeTarget(GearSacrificeSource Source, ItemDefId ItemId, RunCardId? CardId)
{
    public static GearSacrificeTarget FromStash(ItemDefId itemId) => new(GearSacrificeSource.Stash, itemId, CardId: null);

    public static GearSacrificeTarget FromCommander(ItemDefId itemId) => new(GearSacrificeSource.Commander, itemId, CardId: null);

    public static GearSacrificeTarget FromCard(RunCardId cardId, ItemDefId itemId) => new(GearSacrificeSource.DeckCard, itemId, cardId);
}
