using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;
using AstralBreach.Domain.Run;

namespace AstralBreach.Domain.Tests.Run;

/// <summary>What a run's Breach Depth does to its starting economy, its commander's Max HP and its Void Market's prices.</summary>
public sealed class BreachDepthRunTests
{
    private const ulong Seed = 0xABCDUL;

    private readonly CommanderDefinition _commander = VanguardWorld.Commander();

    [Fact]
    public void ADepthZeroRunStartsWithTheFullMaxHpAndStartingSalvage()
    {
        RunAggregate depth0 = StartAtDepth(0);

        Assert.Equal(0, depth0.BreachDepth);
        Assert.Equal(100, depth0.MaxHp);
        Assert.Equal(80, depth0.Salvage);
    }

    [Fact]
    public void ADepthThreeRunStartsWithLessSalvageAndTheFullMaxHp()
    {
        RunAggregate depth3 = StartAtDepth(3);

        Assert.Equal(3, depth3.BreachDepth);
        Assert.Equal(100, depth3.MaxHp);
        Assert.Equal(65, depth3.Salvage);
    }

    [Fact]
    public void ADepthFiveRunStartsWithLessMaxHpAndSalvage()
    {
        RunAggregate depth5 = StartAtDepth(5);

        Assert.Equal(5, depth5.BreachDepth);
        Assert.Equal(90, depth5.MaxHp);
        Assert.Equal(90, depth5.CurrentHp);
        Assert.Equal(65, depth5.Salvage);
    }

    [Fact]
    public void DepthThreeRaisesTheCardRemovalPriceFifteenPercent()
    {
        RunAggregate depth0 = StartAtDepth(0);
        RunAggregate depth3 = StartAtDepth(3);
        Assert.Equal(RunOperationError.None, depth0.SelectNode(new MapNodeId(1)));
        Assert.Equal(RunOperationError.None, depth3.SelectNode(new MapNodeId(1)));

        Assert.NotNull(depth0.ActiveShop);
        Assert.NotNull(depth3.ActiveShop);
        Assert.Equal(ShopPricing.CardRemovalBasePrice, depth0.ActiveShop!.CardRemovalPrice);
        Assert.Equal(69, depth3.ActiveShop!.CardRemovalPrice); // 60 * 1.15 = 69
    }

    [Fact]
    public void DepthThreeRaisesEveryCardPriceFifteenPercent()
    {
        RunAggregate depth0 = StartAtDepth(0);
        RunAggregate depth3 = StartAtDepth(3);
        Assert.Equal(RunOperationError.None, depth0.SelectNode(new MapNodeId(1)));
        Assert.Equal(RunOperationError.None, depth3.SelectNode(new MapNodeId(1)));

        ShopPricing depthThreePricing = ShopPricing.For(0.0, BreachDepthModifiers.ForDepth(3).ShopPriceMultiplier);
        for (int i = 0; i < depth0.ActiveShop!.Cards.Count; i++)
        {
            int expectedScaled = depthThreePricing.Price(depth0.ActiveShop.Cards[i].Price);
            Assert.Equal(expectedScaled, depth3.ActiveShop!.Cards[i].Price);
        }
    }

    private RunAggregate StartAtDepth(int breachDepth)
    {
        ActMap map = TestMaps.Linear((MapNodeType.VoidMarket, null, null));
        return RunAggregate.StartNew(_commander, BattleModeKind.TacticalClash, Seed, breachDepth, map, VanguardWorld.Content(_commander, map), TestRuns.Stamp);
    }
}
