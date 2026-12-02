using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;
using AstralBreach.Domain.Run;
using AstralBreach.Domain.Tests.Run.Restore;
using static AstralBreach.Domain.Tests.Run.EdgeCaseRun;
using static AstralBreach.Domain.Tests.Run.TestRuns;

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
        ShopState shop = atShop.Position.Room.ActiveShop!;
        TestContent content = RestoreContent.For(map);

        AssertCostsExactly(atShop, map, content, shop.Cards[0].Price, run => run.BuyShopCard(shop.Cards[0].OfferIndex));
        AssertCostsExactly(atShop, map, content, shop.Relics[0].Price, run => run.BuyShopRelic(shop.Relics[0].OfferIndex));
        AssertCostsExactly(atShop, map, content, shop.Items[0].Price, run => run.BuyShopItem(shop.Items[0].OfferIndex));
        AssertCostsExactly(atShop, map, content, shop.RerollPrice, static run => run.RerollShop());
        AssertCostsExactly(atShop, map, content, shop.CardRemovalPrice, run => run.RemoveCardAtShop(atShop.Deck.Cards[0].RunCardId));
    }

    [Fact]
    public void AShrineCostIsPaidWithExactlyThatMuchSalvageAndRefusedOneShort()
    {
        var toll = new AnomalyChoiceDefinition("Pay", "Paid.", new AnomalyResourceChange(SalvageDelta: -30));
        (RunMemento atShrine, ActMap map, TestContent content) = AtShrine(toll);

        AssertCostsExactly(atShrine, map, content, 30, static run => run.ResolveAnomalyChoice(0));
    }

    [Fact]
    public void AShrineNeverTakesMaxHpBelowTwenty()
    {
        var drain = new AnomalyChoiceDefinition("Bleed", "Bled.", new AnomalyResourceChange(MaxHpDelta: -10));
        (RunMemento atShrine, ActMap map, TestContent content) = AtShrine(drain);
        RunAggregate run = RunAggregate.FromMemento(atShrine.WithResources(static resources => resources with { MaxHp = 25, CurrentHp = 25 }), map, content);

        Assert.Equal(RunOperationError.None, run.ResolveAnomalyChoice(0));

        Assert.Equal(20, run.MaxHp);
        Assert.Equal(20, run.CurrentHp);
    }

    [Fact]
    public void AShrineRemovingACardReturnsItsItemsToTheStash()
    {
        var purge = new AnomalyChoiceDefinition("Purge", "Purged.", Deck: new AnomalyDeckChange(RemoveRandomCard: true));
        (RunMemento atShrine, ActMap map, TestContent content) = AtShrine(purge);
        RunMemento geared = atShrine
            .WithDeck(static deck => deck with
            {
                Cards = [.. deck.Cards.Select(static card => card with { CardDefId = RestoreContent.StarterUnit, EquippedItemIds = [RestoreContent.Item] })],
            })
            .WithLoadout(static loadout => loadout with { ItemStash = [] });
        RunAggregate run = RunAggregate.FromMemento(geared, map, content);

        Assert.Equal(RunOperationError.None, run.ResolveAnomalyChoice(0));

        Assert.Equal(geared.Deck.Cards.Length - 1, run.Deck.Count);
        Assert.Equal([RestoreContent.Item], run.ItemStash);
    }

    [Fact]
    public void ABossHealsThirtyWhenHalfItsMaxHpIsLess()
    {
        ActMap map = RestoreFixture.Map;
        RunMemento onTheBoss = RunPlayer.Start(RestoreFixture.Seed, RestoreContent.CommanderUnit, breachDepth: 0)
            .SelectVia(map.GetNode(map.BossNodeId))
            .Memento();
        RunAggregate run = RestoreFixture.Restore(onTheBoss.WithResources(static resources => resources with { MaxHp = 40, CurrentHp = 40 }), map);

        Assert.Equal(RunOperationError.None, run.CompleteBattle(BattleOutcome.Victory, 5, NoCosmetics));

        // The boss adds 10 max HP, then heals the larger of 30 and half the new 50.
        Assert.Equal(50, run.MaxHp);
        Assert.Equal(35, run.CurrentHp);
        Assert.Equal(30, run.PendingActTransition!.Awards.HpRestored);
    }

    [Fact]
    public void TheRarePityStopsAtForty()
    {
        CardDefinition[] pool = [.. Cards, UnitCard("card_unit_a"), UnitCard("card_unit_b"), OrderCard("card_order_rare", CardRarity.Rare)];
        ActMap map = RestoreFixture.Map;
        RunAggregate run = Restored(map, pool, seed: 0x5EEDUL, rarePityOffset: 39);
        Assert.Equal(RunOperationError.None, run.SelectNode(FirstSkirmish(map).Id));

        Assert.Equal(RunOperationError.None, run.CompleteBattle(BattleOutcome.Victory, 50, NoCosmetics));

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
        RunAggregate run = Restored(map, RarityPool, seed: 10, rarePityOffset);
        Assert.Equal(RunOperationError.None, run.SelectNode(FirstSkirmish(map).Id));

        Assert.Equal(RunOperationError.None, run.CompleteBattle(BattleOutcome.Victory, 50, NoCosmetics));

        Assert.Equal(new CardDefId(firstOffer), run.PendingReward!.CardDraft.Choices[0]);
    }

    [Theory]
    [InlineData(26UL, true)]
    [InlineData(17UL, false)]
    public void AnEliteDropsATrophyOnFourRollsInFive(ulong seed, bool drops)
    {
        // Seed 26's trophy roll lands just under 0.80 and seed 17's just over.
        var trophy = new HeroCosmeticDefinition(
            new CosmeticDefId("cos_trophy"),
            "Trophy",
            "Trophy",
            CosmeticSlot.Crown,
            CosmeticRarity.Rare,
            new CosmeticLook("trophy", "#000000", "#FFFFFF"),
            "Elite & Boss Trophy Drop");
        ActMap map = MapOf(1, MapNodeType.Elite);
        TestContent content = ContentFor(map, RarityPool) with { Cosmetics = new Dictionary<CosmeticDefId, HeroCosmeticDefinition> { [trophy.Id] = trophy } };
        RunAggregate run = Start(map, content, seed);
        Assert.Equal(RunOperationError.None, run.SelectNode(FirstRoomId));

        Assert.Equal(RunOperationError.None, run.CompleteBattle(BattleOutcome.Victory, 50, NoCosmetics));

        Assert.Equal(drops, run.PendingReward!.CosmeticReward is not null);
    }

    [Fact]
    public void AShopFillsAnOpenSlotWithAnotherFactionsCardBeforeAStarter()
    {
        // Three cards stock three slots, short of the exotic one, and no card of the commander's faction is left for the
        // first, so it takes the other faction's card; drawing from the whole pool instead, a common roll finds no
        // common and could land on a starter.
        CardDefinition foreign = OrderCard("card_foreign", CardRarity.Rare, factionTag: "aegis");
        ActMap map = MapOf(1, MapNodeType.VoidMarket);
        RunAggregate run = Start(map, ContentFor(map, [.. Cards, foreign]));

        Assert.Equal(RunOperationError.None, run.SelectNode(FirstRoomId));

        Assert.Equal(foreign.Id, run.ActiveShop!.Cards[0].CardDefId);
    }

    private static void AssertCostsExactly(
        RunMemento memento, ActMap map, IContentDefinitions content, int cost, Func<RunAggregate, RunOperationError> pay)
    {
        RunAggregate oneShort = RunAggregate.FromMemento(memento.WithResources(resources => resources with { Salvage = cost - 1 }), map, content);
        Assert.Equal(RunOperationError.InsufficientSalvage, pay(oneShort));
        Assert.Equal(cost - 1, oneShort.Salvage);

        RunAggregate exact = RunAggregate.FromMemento(memento.WithResources(resources => resources with { Salvage = cost }), map, content);
        Assert.Equal(RunOperationError.None, pay(exact));
        Assert.Equal(0, exact.Salvage);
    }

    /// <summary>The floor-0 skirmish in the lowest lane of <paramref name="map"/>.</summary>
    private static MapNode FirstSkirmish(ActMap map) =>
        map.Nodes.Where(static node => node.Placement.Floor == 0 && node.NodeType == MapNodeType.Skirmish).OrderBy(static node => node.Placement.Lane).First();

    /// <summary>A run started on <paramref name="map"/> drawing from <paramref name="cards"/>, restored at another rare pity.</summary>
    private static RunAggregate Restored(ActMap map, IEnumerable<CardDefinition> cards, ulong seed, int rarePityOffset)
    {
        TestContent content = ContentFor(map, cards);
        RunMemento started = Start(map, content, seed).ToMemento();
        return RunAggregate.FromMemento(started.WithOffers(offers => offers with { RarePityOffset = rarePityOffset }), map, content);
    }

    /// <summary>
    /// The save of a run standing at a shrine, and what restores it: <see cref="RestoreContent"/>, with every event
    /// given <paramref name="choice"/> as its one choice.
    /// </summary>
    private static (RunMemento Memento, ActMap Map, TestContent Content) AtShrine(AnomalyChoiceDefinition choice)
    {
        ActMap map = RestoreFixture.Map;
        TestContent content = RestoreContent.For(map).WithEvents(RestoreContent.Events.Select(anomalyEvent => anomalyEvent with { Choices = [choice] }));
        return (RestoreFixture.AtShrine(), map, content);
    }
}
