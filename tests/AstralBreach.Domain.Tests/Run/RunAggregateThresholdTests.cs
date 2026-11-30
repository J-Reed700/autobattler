using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;
using AstralBreach.Domain.Run;
using AstralBreach.Domain.Tests.Run.Restore;
using static AstralBreach.Domain.Tests.Run.EdgeCaseRun;

namespace AstralBreach.Domain.Tests.Run;

/// <summary>
/// The edges of the run's costs, floors, caps and odds, where a seeded run seldom lands: each cost paid with exactly
/// enough Salvage and refused one short, the max HP floor, the boss's least heal, the rare pity's cap, the act-3 rare
/// odds, the elite trophy's odds and the shop's fallback past the faction cards. Figures are written out, not read
/// from the rules' constants, so that a changed figure fails here. A restored run is restored on a map the generator
/// makes, as every saved run is, so the shop, the shrine and the boss are reached by <see cref="RunPlayer"/>.
/// </summary>
public sealed class RunAggregateThresholdTests
{
    /// <summary>The starter deck's cards and one order of each drafted rarity.</summary>
    private static IReadOnlyList<CardDefinition> RarityPool { get; } =
    [
        .. Cards,
        OrderCard("card_common", CardRarity.Common),
        OrderCard("card_rare", CardRarity.Rare),
        OrderCard("card_heroic", CardRarity.Heroic),
    ];

    [Fact]
    public void EveryShopCostIsPaidWithExactlyThatMuchSalvageAndRefusedOneShort()
    {
        ActMap map = RestoreFixture.Map;
        RunMemento atShop = RestoreFixture.AtShop();
        ShopState shop = atShop.ActiveShop!;
        TestContent content = RestoreContent.For(map);

        AssertCostsExactly(atShop, map, content, shop.Cards[0].Price, run => run.BuyShopCard(shop.Cards[0].OfferIndex));
        AssertCostsExactly(atShop, map, content, shop.Relics[0].Price, run => run.BuyShopRelic(shop.Relics[0].OfferIndex));
        AssertCostsExactly(atShop, map, content, shop.Items[0].Price, run => run.BuyShopItem(shop.Items[0].OfferIndex));
        AssertCostsExactly(atShop, map, content, shop.RerollPrice, run => run.RerollShop(RestoreContent.Cards, RestoreContent.Relics, RestoreContent.Items));
        AssertCostsExactly(atShop, map, content, shop.CardRemovalPrice, run => run.RemoveCardAtShop(atShop.Deck[0].RunCardId));
    }

    [Fact]
    public void AShrineCostIsPaidWithExactlyThatMuchSalvageAndRefusedOneShort()
    {
        var toll = new AnomalyChoiceDefinition("Pay", "Paid.", SalvageDelta: -30);
        (RunMemento atShrine, ActMap map, TestContent content) = AtShrine(toll);

        AssertCostsExactly(atShrine, map, content, 30, run => run.ResolveAnomalyChoice(0, ShrineEvent(run, content), RestoreContent.Cards, RestoreContent.Relics));
    }

    [Fact]
    public void AShrineNeverTakesMaxHpBelowTwenty()
    {
        var drain = new AnomalyChoiceDefinition("Bleed", "Bled.", MaxHpDelta: -10);
        (RunMemento atShrine, ActMap map, TestContent content) = AtShrine(drain);
        RunAggregate run = RunAggregate.FromMemento(atShrine with { MaxHp = 25, CurrentHp = 25 }, map, content);

        Assert.Equal(RunOperationError.None, run.ResolveAnomalyChoice(0, ShrineEvent(run, content), RestoreContent.Cards, RestoreContent.Relics));

        Assert.Equal(20, run.MaxHp);
        Assert.Equal(20, run.CurrentHp);
    }

    [Fact]
    public void AShrineRemovingACardReturnsItsItemsToTheStash()
    {
        var purge = new AnomalyChoiceDefinition("Purge", "Purged.", RemoveRandomCard: true);
        (RunMemento atShrine, ActMap map, TestContent content) = AtShrine(purge);
        RunMemento geared = atShrine with
        {
            Deck = [.. atShrine.Deck.Select(static card => card with { CardDefId = RestoreContent.StarterUnit, EquippedItemIds = [RestoreContent.Item] })],
            ItemStash = [],
        };
        RunAggregate run = RunAggregate.FromMemento(geared, map, content);

        Assert.Equal(RunOperationError.None, run.ResolveAnomalyChoice(0, ShrineEvent(run, content), RestoreContent.Cards, RestoreContent.Relics));

        Assert.Equal(geared.Deck.Count - 1, run.Deck.Count);
        Assert.Equal([RestoreContent.Item], run.ItemStash);
    }

    [Fact]
    public void ABossHealsThirtyWhenHalfItsMaxHpIsLess()
    {
        ActMap map = RestoreFixture.Map;
        RunMemento onTheBoss = RunPlayer.Start(RestoreFixture.Seed, RestoreContent.CommanderUnit, breachDepth: 0)
            .SelectVia(map.GetNode(map.BossNodeId))
            .Memento();
        RunAggregate run = RestoreFixture.Restore(onTheBoss with { MaxHp = 40, CurrentHp = 40 }, map);

        Assert.Equal(RunOperationError.None, run.CompleteBattle(BattleOutcome.Victory, 5, RestoreContent.Cards, RestoreContent.Relics));

        // The boss adds 10 max HP, then heals the larger of 30 and half the new 50.
        Assert.Equal(50, run.MaxHp);
        Assert.Equal(35, run.CurrentHp);
        Assert.Equal(30, run.PendingActTransition!.HpRestored);
    }

    [Fact]
    public void TheRarePityStopsAtForty()
    {
        CardDefinition[] pool = [.. Cards, UnitCard("card_unit_a"), UnitCard("card_unit_b"), OrderCard("card_order_rare", CardRarity.Rare)];
        ActMap map = RestoreFixture.Map;
        RunAggregate run = Restore(Start(map).ToMemento() with { RarePityOffset = 39 }, map, pool);
        Assert.Equal(RunOperationError.None, run.SelectNode(FirstSkirmish(map).Id, pool, Relics, []));

        Assert.Equal(RunOperationError.None, run.CompleteBattle(BattleOutcome.Victory, 50, pool, Relics));

        // Three offers with no heroic among them lift the pity by 2 each, but it stops at 40.
        Assert.Equal(40, run.RarePityOffset);
    }

    [Theory]
    [InlineData(-1, "card_common")]
    [InlineData(0, "card_rare")]
    public void ActThreeOffersARareBelowTwentyPlusPityPlusFortySix(int rarePityOffset, string firstOffer)
    {
        // Seed 10's first rarity roll is 65: at no pity it is under 20 + 46 and rare, one point of pity less it is
        // common.
        ActMap map = RestoreFixture.MapFor(3);
        RunAggregate run = Restore(Start(map, seed: 10).ToMemento() with { RarePityOffset = rarePityOffset }, map, RarityPool);
        Assert.Equal(RunOperationError.None, run.SelectNode(FirstSkirmish(map).Id, RarityPool, Relics, []));

        Assert.Equal(RunOperationError.None, run.CompleteBattle(BattleOutcome.Victory, 50, RarityPool, Relics));

        Assert.Equal(new CardDefId(firstOffer), run.PendingReward!.CardChoices[0]);
    }

    [Theory]
    [InlineData(26UL, true)]
    [InlineData(17UL, false)]
    public void AnEliteDropsATrophyOnFourRollsInFive(ulong seed, bool drops)
    {
        // Seed 26's trophy roll lands just under 0.80 and seed 17's just over.
        var trophy = new HeroCosmeticDefinition(
            new CosmeticDefId("cos_trophy"), "Trophy", "Trophy", CosmeticSlot.Crown, CosmeticRarity.Rare, "trophy", "#000000", "#FFFFFF");
        RunAggregate run = Start(MapOf(1, MapNodeType.Elite), seed);
        Assert.Equal(RunOperationError.None, run.SelectNode(FirstRoomId, RarityPool, Relics, []));

        Assert.Equal(RunOperationError.None, run.CompleteBattle(BattleOutcome.Victory, 50, RarityPool, Relics, [], [trophy], new HashSet<CosmeticDefId>()));

        Assert.Equal(drops, run.PendingReward!.CosmeticReward is not null);
    }

    [Fact]
    public void AShopFillsAnOpenSlotWithACardOfNoFactionBeforeAStarter()
    {
        // No faction card is left for the first open slot, so it takes the one card outside every faction; drawing
        // from the whole pool instead, a common roll finds no common and could land on a starter.
        CardDefinition unaligned = OrderCard("card_unaligned", CardRarity.Rare, factionTag: "");
        CardDefinition[] pool = [.. Cards, unaligned];
        RunAggregate run = Start(MapOf(1, MapNodeType.VoidMarket));

        Assert.Equal(RunOperationError.None, run.SelectNode(FirstRoomId, pool, Relics, []));

        Assert.Equal(unaligned.Id, run.ActiveShop!.Cards[0].CardDefId);
    }

    private static void AssertCostsExactly(
        RunMemento memento, ActMap map, IContentDefinitions content, int cost, Func<RunAggregate, RunOperationError> pay)
    {
        RunAggregate oneShort = RunAggregate.FromMemento(memento with { Salvage = cost - 1 }, map, content);
        Assert.Equal(RunOperationError.InsufficientSalvage, pay(oneShort));
        Assert.Equal(cost - 1, oneShort.Salvage);

        RunAggregate exact = RunAggregate.FromMemento(memento with { Salvage = cost }, map, content);
        Assert.Equal(RunOperationError.None, pay(exact));
        Assert.Equal(0, exact.Salvage);
    }

    private static RunAggregate Restore(RunMemento memento, ActMap map, IEnumerable<CardDefinition> cards) =>
        RunAggregate.FromMemento(memento, map, TestContent.Defining(Commander, map, cards, Relics, [], []));

    /// <summary>The floor-0 skirmish in the lowest lane of <paramref name="map"/>.</summary>
    private static MapNode FirstSkirmish(ActMap map) =>
        map.Nodes.Where(static node => node.Floor == 0 && node.NodeType == MapNodeType.Skirmish).OrderBy(static node => node.Lane).First();

    /// <summary>The event of the shrine <paramref name="run"/> stands at.</summary>
    private static AnomalyEventDefinition ShrineEvent(RunAggregate run, TestContent content) => content.AnomalyEvents[run.ActiveEventId!.Value];

    /// <summary>
    /// The save of a run standing at a shrine, and what restores it: <see cref="RestoreContent"/>, with every event the
    /// map names given <paramref name="choice"/> as its one choice.
    /// </summary>
    private static (RunMemento Memento, ActMap Map, TestContent Content) AtShrine(AnomalyChoiceDefinition choice)
    {
        ActMap map = RestoreFixture.Map;
        var content = new TestContent(RestoreContent.Commander, map)
        {
            Cards = RestoreContent.CardsById,
            Relics = RestoreContent.Relics.ToDictionary(static relic => relic.Id),
            Items = RestoreContent.Items.ToDictionary(static item => item.Id),
            AnomalyEvents = map.Nodes
                .Select(static node => node.EventId).OfType<AnomalyEventDefId>().Distinct()
                .ToDictionary(static id => id, id => new AnomalyEventDefinition(id, id.Value, id.Value, [choice])),
        };
        return (RestoreFixture.AtShrine(), map, content);
    }
}
