using System.Collections.Immutable;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;
using AstralBreach.Domain.Run;
using AstralBreach.Domain.Run.Picking;

namespace AstralBreach.Domain.Tests.Run;

/// <summary>
/// Each relic and item draw that asks <see cref="RarerDrops"/> whether to lean rarer leans rarer in the first act that does
/// and not in the last act that doesn't. Hero trophies are asked in <see cref="CosmeticDropLeansTests"/> and
/// <see cref="CosmeticDropEconomyTests"/>. The acts come from the owner, so the tests hold whatever act it names.
/// </summary>
public sealed class RarerDropsCallersTests
{
    private const int Seeds = 1000;

    private static readonly ImmutableArray<int> Acts = [.. Enumerable.Range(RunActs.First, RunActs.Total)];
    private static readonly int PlainAct = Acts.Last(static act => !RarerDrops.LeanIn(act));
    private static readonly int RarerAct = Acts.First(static act => RarerDrops.LeanIn(act));

    private static readonly ImmutableArray<CardDefinition> CardPool =
    [
        .. EdgeCaseRun.Cards,
        EdgeCaseRun.OrderCard("card_common", CardRarity.Common),
        EdgeCaseRun.OrderCard("card_rare", CardRarity.Rare),
        EdgeCaseRun.OrderCard("card_heroic", CardRarity.Heroic),
    ];

    private static readonly ImmutableArray<RelicDefinition> RelicPool =
    [
        .. EdgeCaseRun.Relics,
        .. Enumerable.Range(0, 3).Select(static i => Relic($"relic_common_{i}", RelicRarity.Common)),
        .. Enumerable.Range(0, 3).Select(static i => Relic($"relic_rare_{i}", RelicRarity.Rare)),
    ];

    private static readonly ImmutableArray<ItemDefinition> ItemPool =
    [
        .. Enumerable.Range(0, 3).Select(static i => Item($"item_common_{i}", ItemRarity.Common)),
        .. Enumerable.Range(0, 3).Select(static i => Item($"item_rare_{i}", ItemRarity.Rare)),
        .. Enumerable.Range(0, 3).Select(static i => Item($"item_mythic_{i}", ItemRarity.Mythic)),
    ];

    [Fact]
    public void AnItemDrawPrefersHighRarityWhereverDropsLeanRarer()
    {
        foreach (int act in Acts)
        {
            Assert.Equal(RarerDrops.LeanIn(act), new ItemDraw(DropLean.Ordinary, act).PreferHighRarity);
        }
    }

    [Fact]
    public void AnEliteOffersMoreRareRelicsWhereDropsLeanRarer() =>
        AssertLeansRarer(RareRelicsOf(EliteRelicIn));

    [Fact]
    public void TheVoidMarketStocksMoreRareRelicsWhereDropsLeanRarer() =>
        AssertLeansRarer(RareRelicsOf(MarketRelicsIn));

    [Fact]
    public void TheVaultOffersMoreRareRelicsWhereDropsLeanRarer() =>
        AssertLeansRarer(RareRelicsOf(VaultRelicIn));

    [Fact]
    public void TheVaultOffersMoreMythicItemsWhereDropsLeanRarer() =>
        AssertLeansRarer(MythicVaultItems);

    private static void AssertLeansRarer(Func<int, int> countIn)
    {
        int plain = countIn(PlainAct);
        int rarer = countIn(RarerAct);

        Assert.True(rarer >= plain + (Seeds / 5), $"{rarer} rarer-act draws against {plain} plain-act draws.");
    }

    private static Func<int, int> RareRelicsOf(Func<int, ulong, IEnumerable<RelicDefId>> relicsIn) => act =>
        Enumerable.Range(1, Seeds).Sum(seed => relicsIn(act, (ulong)seed).Count(static id => id.Value.StartsWith("relic_rare", StringComparison.Ordinal)));

    private static int MythicVaultItems(int act) =>
        Enumerable.Range(1, Seeds).Count(seed => VaultIn(act, (ulong)seed).OfferedItemId!.Value.Value.StartsWith("item_mythic", StringComparison.Ordinal));

    private static IEnumerable<RelicDefId> EliteRelicIn(int act, ulong seed)
    {
        ActMap map = EdgeCaseRun.MapOf(act, MapNodeType.Elite);
        RunAggregate run = EdgeCaseRun.Start(map, ContentFor(map), seed);
        Assert.Equal(RunOperationError.None, run.SelectNode(EdgeCaseRun.FirstRoomId));
        Assert.Equal(RunOperationError.None, run.CompleteBattle(BattleOutcome.Victory, 50, new HashSet<CosmeticDefId>()));
        return [run.PendingReward!.MajorSpoils.Relic!.Value];
    }

    private static IEnumerable<RelicDefId> MarketRelicsIn(int act, ulong seed)
    {
        ActMap map = EdgeCaseRun.MapOf(act, MapNodeType.VoidMarket);
        RunAggregate run = EdgeCaseRun.Start(map, ContentFor(map), seed);
        Assert.Equal(RunOperationError.None, run.SelectNode(EdgeCaseRun.FirstRoomId));
        return run.ActiveShop!.Relics.Select(static offer => offer.RelicDefId);
    }

    private static IEnumerable<RelicDefId> VaultRelicIn(int act, ulong seed) => [VaultIn(act, seed).OfferedRelicId!.Value];

    private static VaultCacheState VaultIn(int act, ulong seed)
    {
        ActMap map = EdgeCaseRun.MapOf(act, MapNodeType.TreasureVault);
        RunAggregate run = EdgeCaseRun.Start(map, ContentFor(map), seed);
        Assert.Equal(RunOperationError.None, run.SelectNode(EdgeCaseRun.FirstRoomId));
        return run.ActiveVault!;
    }

    private static TestContent ContentFor(ActMap map) =>
        (EdgeCaseRun.ContentFor(map, CardPool) with
        {
            Relics = RelicPool.ToDictionary(static relic => relic.Id),
            Items = ItemPool.ToDictionary(static item => item.Id),
        }).WithStockedShelves(EdgeCaseRun.Commander.FactionTag);

    private static RelicDefinition Relic(string id, RelicRarity rarity) =>
        new(new RelicDefId(id), id, "A relic for tests.", FactionTags.Neutral, Trigger: null, rarity);

    private static ItemDefinition Item(string id, ItemRarity rarity) => new(new ItemDefId(id), id, "An item for tests.", rarity);
}
