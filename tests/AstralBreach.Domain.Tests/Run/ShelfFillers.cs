using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Tests.Run;

/// <summary>
/// Cards that stock every Void Market shelf of a faction, as shipped content must: more units, orders and banners of
/// its own than the slots they fill, and cards of another faction for the exotic slot. A test whose pool is too thin
/// for a shop adds them, so the shop it opens has all six slots.
/// </summary>
internal static class ShelfFillers
{
    public const FactionTag ForeignFaction = FactionTag.Ossuary;
    private const int PerShelf = 3;

    public static IReadOnlyList<CardDefinition> With(IEnumerable<CardDefinition> cards, FactionTag faction)
    {
        CardDefinition[] own = [.. cards];
        return [.. own, .. Fillers(faction).Where(filler => own.All(card => card.Id != filler.Id))];
    }

    private static IEnumerable<CardDefinition> Fillers(FactionTag faction)
    {
        for (int i = 0; i < PerShelf; i++)
        {
            yield return Filler($"shelf_unit_{i}", faction, CardType.Unit);
            yield return Filler($"shelf_order_{i}", faction, CardType.Order);
            yield return Filler($"shelf_banner_{i}", faction, CardType.Banner);
            yield return Filler($"shelf_exotic_{i}", ForeignFaction, CardType.Unit);
        }
    }

    private static CardDefinition Filler(string id, FactionTag faction, CardType type) =>
        new(new CardDefId(id), id, "Shelf filler", faction, new CardCost(1), new CardPlay(type, TargetRuleOf(type), new UnitDefId("u_" + id)),
            Rarity: CardRarity.Common);

    private static CardTargetRule TargetRuleOf(CardType type) => type switch
    {
        CardType.Unit => CardTargetRule.DeployOrPromoteHex,
        CardType.Banner => CardTargetRule.EmptyDeployHex,
        CardType.Order => CardTargetRule.AnyEnemy,
        CardType.Augment => CardTargetRule.AnyAlly,
        _ => throw new ArgumentOutOfRangeException(nameof(type), type, "No such card type.")
    };
}
