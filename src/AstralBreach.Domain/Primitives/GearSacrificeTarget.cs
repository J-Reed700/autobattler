namespace AstralBreach.Domain.Primitives;

/// <summary>Identifies one owned Cybernetic Gear item to permanently smelt for a Forge Ascension tribute.</summary>
public sealed record GearSacrificeTarget
{
    private GearSacrificeTarget(GearSacrificeSource source, ItemDefId itemId, RunCardId? cardId)
    {
        Source = source;
        ItemId = itemId;
        CardId = cardId;
    }

    public GearSacrificeSource Source { get; }

    public ItemDefId ItemId { get; }

    public RunCardId? CardId { get; }

    public static GearSacrificeTarget FromStash(ItemDefId itemId) => new(GearSacrificeSource.Stash, itemId, cardId: null);

    public static GearSacrificeTarget FromCommander(ItemDefId itemId) => new(GearSacrificeSource.Commander, itemId, cardId: null);

    public static GearSacrificeTarget FromCard(RunCardId cardId, ItemDefId itemId) => new(GearSacrificeSource.DeckCard, itemId, cardId);
}
