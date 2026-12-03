using AstralBreach.Domain.Primitives;
using AstralBreach.Domain.Run;

namespace AstralBreach.Domain.Tests.Run.Rooms;

/// <summary>
/// Enchanting a card at a forge camp: units and banners can be enchanted, orders and augments cannot, and a refusal does
/// not use the visit up.
/// </summary>
public sealed class ForgeCampEnchantTests
{
    private readonly RunAggregate _run;
    private readonly RunCardId _unitRunCardId;
    private readonly RunCardId _bannerRunCardId;
    private readonly RunCardId _orderRunCardId;
    private readonly RunCardId _augmentRunCardId;

    public ForgeCampEnchantTests()
    {
        _run = ForgeCampRun.Start(TestMaps.Linear((MapNodeType.ForgeCamp, null, null)), 99UL);
        _unitRunCardId = _run.Deck[0].RunCardId;
        _bannerRunCardId = _run.Deck[1].RunCardId;
        _orderRunCardId = _run.Deck[2].RunCardId;
        _augmentRunCardId = _run.Deck[3].RunCardId;
        Assert.Equal(RunOperationError.None, _run.SelectNode(new MapNodeId(1)));
    }

    [Fact]
    public void AnOrderCannotBeEnchanted()
    {
        Assert.Equal(RunOperationError.CardCannotBeEnchanted, _run.UseForgeEnchant(_orderRunCardId, VanguardWorld.EnchantmentId));
        Assert.Null(_run.Deck[2].EnchantmentId);
        Assert.Equal(RunPhase.ForgeCamp, _run.Phase);
    }

    [Fact]
    public void AnAugmentCannotBeEnchanted()
    {
        Assert.Equal(RunOperationError.CardCannotBeEnchanted, _run.UseForgeEnchant(_augmentRunCardId, VanguardWorld.EnchantmentId));
        Assert.Null(_run.Deck[3].EnchantmentId);
        Assert.Equal(RunPhase.ForgeCamp, _run.Phase);
    }

    [Fact]
    public void ABannerCanBeEnchanted()
    {
        Assert.Equal(RunOperationError.None, _run.UseForgeEnchant(_bannerRunCardId, VanguardWorld.EnchantmentId));
        Assert.Equal(VanguardWorld.EnchantmentId, _run.Deck[1].EnchantmentId);
        Assert.Equal(RunPhase.MapNavigation, _run.Phase);
    }

    [Fact]
    public void RefusalsDoNotUseUpALaterForgeCampsVisit()
    {
        // The unit is upgraded at an earlier forge camp; the visit to this one refuses a second upgrade of it, an order
        // and an augment, and still has its enchantment to give a banner.
        RunAggregate run = ForgeCampRun.Start(TestMaps.Linear((MapNodeType.ForgeCamp, null, null), (MapNodeType.ForgeCamp, null, null)), 99UL);
        Assert.Equal(RunOperationError.None, run.SelectNode(new MapNodeId(1)));
        Assert.Equal(RunOperationError.None, run.UseForgeUpgrade(run.Deck[0].RunCardId));
        Assert.Equal(RunOperationError.None, run.SelectNode(new MapNodeId(2)));

        Assert.Equal(RunOperationError.CardAlreadyUpgraded, run.UseForgeUpgrade(run.Deck[0].RunCardId));
        Assert.Equal(RunPhase.ForgeCamp, run.Phase);
        Assert.Equal(RunOperationError.CardCannotBeEnchanted, run.UseForgeEnchant(run.Deck[2].RunCardId, VanguardWorld.EnchantmentId));
        Assert.Null(run.Deck[2].EnchantmentId);
        Assert.Equal(RunPhase.ForgeCamp, run.Phase);
        Assert.Equal(RunOperationError.CardCannotBeEnchanted, run.UseForgeEnchant(run.Deck[3].RunCardId, VanguardWorld.EnchantmentId));
        Assert.Null(run.Deck[3].EnchantmentId);
        Assert.Equal(RunPhase.ForgeCamp, run.Phase);

        Assert.Equal(RunOperationError.None, run.UseForgeEnchant(run.Deck[1].RunCardId, VanguardWorld.EnchantmentId));
        Assert.Equal(VanguardWorld.EnchantmentId, run.Deck[1].EnchantmentId);
        Assert.Equal(RunPhase.MapNavigation, run.Phase);
    }

    [Fact]
    public void AUnitCanBeEnchanted()
    {
        Assert.Equal(RunOperationError.None, _run.UseForgeEnchant(_unitRunCardId, VanguardWorld.EnchantmentId));
        Assert.Equal(VanguardWorld.EnchantmentId, _run.Deck[0].EnchantmentId);
        Assert.Equal(RunPhase.MapNavigation, _run.Phase);
    }
}
