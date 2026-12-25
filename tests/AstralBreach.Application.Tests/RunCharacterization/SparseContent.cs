using AstralBreach.Application.Ports;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;
using AstralBreach.Domain.Run;
using AstralBreach.TestSupport;

namespace AstralBreach.Application.Tests.RunCharacterization;

/// <summary>
/// Builds the thin content shapes from the real content. Each keeps the run's commander alone, with its starter deck
/// and relic and all the battle content, and trims the relic and item pools the run draws its offers from. Picks are the first of
/// their kind in id order, so the shapes stay put while the content doesn't change.
/// </summary>
internal static class SparseContent
{
    // Over the run's 50% cap, so the shops record the clamp.
    private const double CutPriceDiscount = 0.6;

    public static IContentCatalog Shape(IContentCatalog full, ContentShape shape, CommanderDefId commanderId)
    {
        ArgumentNullException.ThrowIfNull(full);
        CommanderDefinition commander = full.GetCommander(commanderId);
        return shape switch
        {
            ContentShape.Full => full,
            ContentShape.Scarce => Scarce(full, commander),
            ContentShape.Bare => Bare(full, commander),
            _ => throw new ArgumentOutOfRangeException(nameof(shape), shape, "No such content shape."),
        };
    }

    // Two relics a shop offers at once, so a reroll runs out and falls back, down to another commander's starter. The
    // cards stay whole: a shop's shelves must always be stocked, so thinning them is not a shape a run can be in.
    private static EditableContentCatalog Scarce(IContentCatalog full, CommanderDefinition commander)
    {
        EditableContentCatalog catalog = OnlyCommander(full, commander);
        FactionTag faction = commander.FactionTag;
        FactionTag foreign = full.Relics.Values
            .Select(static relic => relic.FactionTag)
            .Where(tag => tag != faction && tag != FactionTag.Neutral)
            .OrderBy(static tag => tag.ToString(), StringComparer.Ordinal)
            .First();
        HashSet<RelicDefId> relics =
        [
            commander.StartingKit.RelicId,
            FirstRelic(full, relic => relic.Rarity == RelicRarity.Common && relic.FactionTag == faction),
            FirstRelic(full, relic => relic.Rarity == RelicRarity.Common && relic.FactionTag == foreign),
            FirstRelic(full, relic => relic.Rarity == RelicRarity.Rare && relic.FactionTag == foreign),
            FirstRelic(full, relic => relic.Rarity == RelicRarity.Starter && relic.Id != commander.StartingKit.RelicId),
        ];
        catalog.RetainRelics(relic => relics.Contains(relic.Id));
        RelicDefinition starter = full.GetRelic(commander.StartingKit.RelicId);
        RelicPassiveModifiers modifiers = starter.Modifiers;
        catalog.Put(starter with
        {
            Modifiers = modifiers with { Run = modifiers.Run with { ShopDiscountPercent = CutPriceDiscount } },
        });
        catalog.RetainItems(static item => item.Rarity == ItemRarity.Mythic);
        return catalog;
    }

    // The starter deck is cut to the run's minimum deck size, so the shops also record refusing a removal.
    private static EditableContentCatalog Bare(IContentCatalog full, CommanderDefinition commander)
    {
        CommanderDefinition minimalDeck = commander with
        {
            StartingKit = commander.StartingKit with { DeckCardIds = [.. commander.StartingKit.DeckCardIds.Take(RunDeck.MinimumSize)] }
        };
        EditableContentCatalog catalog = OnlyCommander(full, minimalDeck);
        catalog.RetainRelics(relic => relic.Id == commander.StartingKit.RelicId);
        catalog.RetainItems(static _ => false);
        catalog.RetainCosmetics(static _ => false);
        return catalog;
    }

    private static EditableContentCatalog OnlyCommander(IContentCatalog full, CommanderDefinition commander)
    {
        EditableContentCatalog catalog = EditableContentCatalog.CopyOf(full);
        catalog.RetainCommanders(other => other.Id == commander.Id);
        catalog.Put(commander);
        return catalog;
    }

    private static RelicDefId FirstRelic(IContentCatalog full, Func<RelicDefinition, bool> kind) =>
        full.Relics.Values.Where(kind).MinBy(static relic => relic.Id.Value, StringComparer.Ordinal)!.Id;
}
