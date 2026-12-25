using AstralBreach.Domain.Content;
using AstralBreach.Domain.Content.Stats;
using AstralBreach.Domain.Primitives;
using AstralBreach.Domain.Run;
using AstralBreach.Domain.Tests.Run;
using static AstralBreach.Domain.Tests.Systems.SystemsContent;

namespace AstralBreach.Domain.Tests.Systems;

public sealed class MerchantsCipherTests
{
    private const double CipherDiscount = 0.25;

    private static readonly ShopPricing CipherPricing = ShopPricing.For(CipherDiscount, 1.0);

    private static readonly RelicDefinition Cipher = new(
        new RelicDefId("merchants_cipher"),
        "Merchant's Cipher",
        "25% Void Market discount.",
        Rarity: RelicRarity.Common,
        Modifiers: new RelicPassiveModifiers(Run: new RelicRunModifiers(ShopDiscountPercent: CipherDiscount)), FactionTag: FactionTag.Neutral);

    private static readonly RelicDefinition StarterRelic = new(
        new RelicDefId("vanguard_core"),
        "Starter",
        "Starter",
        Rarity: RelicRarity.Starter, FactionTag: FactionTag.Neutral);

    private static readonly RelicDefinition DummyOwnedRelic = new(
        new RelicDefId("dummy_owned"),
        "Dummy Owned",
        "No discount.",
        Rarity: RelicRarity.Common, FactionTag: FactionTag.Neutral);

    [Fact]
    public void CipherTakesTwentyFivePercentOffCardRemoval()
    {
        (ShopState fullShop, ShopState discShop) = OpenShops();

        Assert.Equal(60, fullShop.CardRemovalPrice);
        Assert.Equal(45, discShop.CardRemovalPrice); // 60 * 0.75 = 45
    }

    [Fact]
    public void CipherTakesTwentyFivePercentOffEveryCardOffer()
    {
        (ShopState fullShop, ShopState discShop) = OpenShops();

        Assert.Equal(fullShop.Cards.Count, discShop.Cards.Count);
        for (int i = 0; i < fullShop.Cards.Count; i++)
        {
            int expected = CipherPricing.Price(fullShop.Cards[i].Price);
            Assert.Equal(fullShop.Cards[i].CardDefId, discShop.Cards[i].CardDefId);
            Assert.Equal(expected, discShop.Cards[i].Price);
        }
    }

    [Fact]
    public void CipherTakesTwentyFivePercentOffEveryItemOffer()
    {
        (ShopState fullShop, ShopState discShop) = OpenShops();

        Assert.NotNull(fullShop.Items);
        Assert.NotNull(discShop.Items);
        for (int i = 0; i < fullShop.Items!.Count; i++)
        {
            int expected = CipherPricing.Price(fullShop.Items[i].Price);
            Assert.Equal(fullShop.Items[i].ItemDefId, discShop.Items![i].ItemDefId);
            Assert.Equal(expected, discShop.Items[i].Price);
        }
    }

    [Fact]
    public void CipherTakesTwentyFivePercentOffEveryRelicOffer()
    {
        (ShopState fullShop, ShopState discShop) = OpenShops();

        Assert.NotEmpty(fullShop.Relics);
        Assert.NotEmpty(discShop.Relics);
        for (int i = 0; i < Math.Min(fullShop.Relics.Count, discShop.Relics.Count); i++)
        {
            if (fullShop.Relics[i].RelicDefId == discShop.Relics[i].RelicDefId)
            {
                int expected = CipherPricing.Price(fullShop.Relics[i].Price);
                Assert.Equal(expected, discShop.Relics[i].Price);
            }
        }
    }

    // Each run owns only the relic it starts with: the full-price run one with no discount, the other the cipher.
    private static (ShopState Full, ShopState Discounted) OpenShops()
    {
        IReadOnlyList<CardDefinition> cardPool = CardPool();
        var commander = new CommanderDefinition(
            new CommanderDefId("cmd_test"),
            0,
            CommanderUnitId,
            "Vaelis",
            FactionTag.Aegis,
            new CommanderBlurb("Commander", "Desc"),
            new StartingKit(StarterRelic.Id, cardPool.Take(5).Select(c => c.Id).ToList()));
        var map = new ActMap(
            1,
            1,
            1,
            [new MapNode(new MapNodeId(1), new MapNodePlacement(0, 0), MapNodeType.VoidMarket, null, null, [])],
            new MapNodeId(1));

        TestContent content = TestContent.ForRun(commander, UnitDef(CommanderUnitId, UnitClass.Commander), cardPool, RelicPool(), map).WithStockedShelves(commander.FactionTag)
            with { Items = ItemPool().ToDictionary(static item => item.Id) };
        RunAggregate fullPriceRun = TestRuns.Start(commander with { StartingKit = commander.StartingKit with { RelicId = DummyOwnedRelic.Id } }, map, 4242UL, content);
        RunAggregate discountedRun = TestRuns.Start(commander with { StartingKit = commander.StartingKit with { RelicId = Cipher.Id } }, map, 4242UL, content);

        Assert.Equal(RunOperationError.None, fullPriceRun.SelectNode(new MapNodeId(1)));
        Assert.Equal(RunOperationError.None, discountedRun.SelectNode(new MapNodeId(1)));
        return (fullPriceRun.ActiveShop!, discountedRun.ActiveShop!);
    }

    private static IReadOnlyList<RelicDefinition> RelicPool()
    {
        var poolRelic1 = new RelicDefinition(new RelicDefId("r_pool_1"), "Pool 1", "Pool 1", Rarity: RelicRarity.Common, FactionTag: FactionTag.Neutral);
        var poolRelic2 = new RelicDefinition(new RelicDefId("r_pool_2"), "Pool 2", "Pool 2", Rarity: RelicRarity.Rare, FactionTag: FactionTag.Neutral);
        return [StarterRelic, DummyOwnedRelic, Cipher, poolRelic1, poolRelic2];
    }

    private static List<CardDefinition> CardPool() => Enumerable.Range(1, 8)
        .Select(i => new CardDefinition(
            new CardDefId($"c_{i}"),
            $"Card {i}",
            "Desc",
            FactionTag.Neutral,
            new CardCost(1),
            new CardPlay(CardType.Order, CardTargetRule.None),
            Rarity: i % 2 == 0 ? CardRarity.Rare : CardRarity.Common))
        .ToList();

    private static IReadOnlyList<ItemDefinition> ItemPool() =>
    [
        new(new ItemDefId("i_1"), "Item 1", "Desc", ItemRarity.Common, new StatModifier { Attack = 2 }),
        new(new ItemDefId("i_2"), "Item 2", "Desc", ItemRarity.Rare, new StatModifier { Attack = 5 })
    ];
}
