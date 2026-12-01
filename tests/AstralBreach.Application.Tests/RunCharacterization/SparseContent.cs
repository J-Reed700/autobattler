using AstralBreach.Application.Ports;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;
using AstralBreach.Domain.Run;

namespace AstralBreach.Application.Tests.RunCharacterization;

/// <summary>
/// Builds the thin content shapes from the real content. Each keeps the run's commander alone, with its starter deck
/// and relic and all the battle content, and trims the pools the run draws its offers from. Picks are the first of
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

    // Two faction-compatible cards and two foreign ones, so the offers fall back to foreign, then starter cards; and
    // two relics a shop offers at once, so a reroll runs out and falls back, down to another commander's starter.
    private static SyntheticContentCatalog Scarce(IContentCatalog full, CommanderDefinition commander)
    {
        SyntheticContentCatalog catalog = OnlyCommander(full, commander);
        string faction = commander.FactionTag;
        string foreign = full.Cards.Values
            .Select(static card => card.FactionTag)
            .Where(tag => tag != faction && tag != FactionTags.Neutral)
            .Min(StringComparer.Ordinal)!;
        HashSet<CardDefId> cards =
        [
            .. commander.StartingKit.DeckCardIds,
            FirstCard(full, faction, CardType.Unit),
            FirstCard(full, FactionTags.Neutral, CardType.Order),
            FirstCard(full, foreign, CardType.Unit),
            FirstCard(full, foreign, CardType.Order),
        ];
        catalog.RetainCards(card => cards.Contains(card.Id));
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
        RelicPassiveModifiers modifiers = starter.Modifiers ?? new RelicPassiveModifiers();
        catalog.Put(starter with
        {
            Modifiers = modifiers with { Run = modifiers.Run with { ShopDiscountPercent = CutPriceDiscount } },
        });
        catalog.RetainItems(static item => item.Rarity == ItemRarity.Mythic);
        return catalog;
    }

    // The starter deck is cut to the run's minimum deck size, so the shops also record refusing a removal.
    private static SyntheticContentCatalog Bare(IContentCatalog full, CommanderDefinition commander)
    {
        CommanderDefinition minimalDeck = commander with
        {
            StartingKit = commander.StartingKit with { DeckCardIds = [.. commander.StartingKit.DeckCardIds.Take(RunDeck.MinimumSize)] }
        };
        SyntheticContentCatalog catalog = OnlyCommander(full, minimalDeck);
        HashSet<CardDefId> deck = [.. minimalDeck.StartingKit.DeckCardIds];
        catalog.RetainCards(card => card.Rarity == CardRarity.Starter || deck.Contains(card.Id));
        catalog.RetainRelics(relic => relic.Id == commander.StartingKit.RelicId);
        catalog.RetainItems(static _ => false);
        catalog.RetainCosmetics(static _ => false);
        return catalog;
    }

    private static SyntheticContentCatalog OnlyCommander(IContentCatalog full, CommanderDefinition commander)
    {
        SyntheticContentCatalog catalog = SyntheticContentCatalog.CopyOf(full);
        catalog.RetainCommanders(other => other.Id == commander.Id);
        catalog.Put(commander);
        return catalog;
    }

    private static CardDefId FirstCard(IContentCatalog full, string faction, CardType type) =>
        full.Cards.Values
            .Where(card => card.Rarity != CardRarity.Starter && card.FactionTag == faction && card.Play.CardType == type)
            .MinBy(static card => card.Id.Value, StringComparer.Ordinal)!.Id;

    private static RelicDefId FirstRelic(IContentCatalog full, Func<RelicDefinition, bool> kind) =>
        full.Relics.Values.Where(kind).MinBy(static relic => relic.Id.Value, StringComparer.Ordinal)!.Id;
}
