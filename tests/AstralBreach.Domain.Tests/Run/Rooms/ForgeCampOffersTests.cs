using System.Collections.Immutable;
using AstralBreach.Domain.Primitives;
using AstralBreach.Domain.Run;
using AstralBreach.Domain.Tests.Run.Restore;
using static AstralBreach.Domain.Tests.Run.Rooms.ForgeCampFixture;

namespace AstralBreach.Domain.Tests.Run.Rooms;

/// <summary>Which tributes a forge camp can offer: only the ones the run holds an asset to pay, for a unit that can still ascend.</summary>
public sealed class ForgeCampOffersTests
{
    private const int Steps = 60;

    private static readonly ImmutableArray<ForgeAscensionTributeKind> ResourceTributes =
        [ForgeAscensionTributeKind.AstralBullion, ForgeAscensionTributeKind.BloodTithe];

    private static CardDefId Unit => RestoreContent.StarterUnit;

    private static CardDefId Order => RestoreContent.StarterOrder;

    private static CardDefId Banner => RestoreContent.StarterBanner;

    [Fact]
    public void ADeckOfTwoOrMoreUnitsOffersCannibalismButNoLiquidation()
    {
        IReadOnlySet<ForgeAscensionTributeKind> offered = OfferedFor(DeckOf(Unit, Unit, Unit, Unit, Unit));

        Assert.True(offered.SetEquals([.. ResourceTributes, ForgeAscensionTributeKind.UnitCannibalize]), Describe(offered));
    }

    [Fact]
    public void ALoneUnitHasNoOtherUnitToCannibalizeButCanBeLiquidatedForAnotherCard()
    {
        IReadOnlySet<ForgeAscensionTributeKind> offered = OfferedFor(DeckOf(Unit, Order, Order, Order, Order));

        Assert.True(offered.SetEquals([.. ResourceTributes, ForgeAscensionTributeKind.TacticalLiquidation]), Describe(offered));
    }

    [Fact]
    public void ADeckAtItsMinimumSizeOffersNoCardTribute()
    {
        IReadOnlySet<ForgeAscensionTributeKind> offered = OfferedFor(DeckOf(Unit, Unit, Order, Banner));

        Assert.True(offered.SetEquals(ResourceTributes), Describe(offered));
    }

    /// <summary>A forge camp with only the tributes that destroy nothing to offer offers every one of them.</summary>
    [Fact]
    public void AForgeCampThatCanOfferOnlyResourceTributesOffersTheMinimumCount()
    {
        IReadOnlySet<ForgeAscensionTributeKind> offered = OfferedFor(DeckOf(Unit, Unit, Order, Banner));

        Assert.Equal(ForgeCampState.MinimumTributeOfferCount, offered.Count);
    }

    [Fact]
    public void AnUpgradedOtherCardOffersThePurge()
    {
        IReadOnlySet<ForgeAscensionTributeKind> offered = OfferedFor(DeckOf(Unit, Unit, Unit, Unit, Unit).WithUpgradedCard(1));

        Assert.True(
            offered.SetEquals([.. ResourceTributes, ForgeAscensionTributeKind.UnitCannibalize, ForgeAscensionTributeKind.OverclockedPurge]),
            Describe(offered));
    }

    [Fact]
    public void TheOnlyUpgradedCardCannotPayForItsOwnAscension()
    {
        RunDeck deck = DeckOf(Unit, Unit, Unit, Unit, Unit).WithUpgradedCard(0).WithStartingTier(PromotionTiers.Apex, 1, 2, 3, 4);

        IReadOnlySet<ForgeAscensionTributeKind> offered = OfferedFor(deck);

        Assert.True(offered.SetEquals([.. ResourceTributes, ForgeAscensionTributeKind.UnitCannibalize]), Describe(offered));
    }

    [Fact]
    public void WhenNoUnitCanAscendNoTributeThatDestroysAnAssetIsOffered()
    {
        RunDeck deck = DeckOf(Unit, Order, Order, Order, Order).WithUpgradedCard(1).WithStartingTier(PromotionTiers.Apex, 0);

        IReadOnlySet<ForgeAscensionTributeKind> offered = OfferedFor(deck, _ => new RunLoadout([RestoreContent.StartingRelic, ExtraRelicId], [GearItemId], []));

        Assert.True(offered.SetEquals(ResourceTributes), Describe(offered));
    }

    [Fact]
    public void GearInTheStashOnTheCommanderOrOnACardOffersSmelting()
    {
        RunDeck minimum = DeckOf(Unit, Unit, Order, Banner);
        RunLoadout stash = new([RestoreContent.StartingRelic], [GearItemId], []);
        RunLoadout commander = new([RestoreContent.StartingRelic], [], [GearItemId]);
        RunLoadout none = new([RestoreContent.StartingRelic], [], []);

        Assert.Contains(ForgeAscensionTributeKind.GearSmelt, OfferedFor(minimum, _ => stash));
        Assert.Contains(ForgeAscensionTributeKind.GearSmelt, OfferedFor(minimum, _ => commander));
        Assert.Contains(ForgeAscensionTributeKind.GearSmelt, OfferedFor(minimum.WithGearOnCard(0), _ => none));
        Assert.DoesNotContain(ForgeAscensionTributeKind.GearSmelt, OfferedFor(minimum, _ => none));
    }

    [Fact]
    public void OnlyARelicBesidesTheStartingRelicOffersDismantling()
    {
        RunDeck minimum = DeckOf(Unit, Unit, Order, Banner);

        Assert.Contains(
            ForgeAscensionTributeKind.RelicOffering,
            OfferedFor(minimum, _ => new RunLoadout([RestoreContent.StartingRelic, ExtraRelicId], [], [])));
        Assert.DoesNotContain(
            ForgeAscensionTributeKind.RelicOffering,
            OfferedFor(minimum, _ => new RunLoadout([RestoreContent.StartingRelic], [], [])));
    }

    private static IReadOnlySet<ForgeAscensionTributeKind> OfferedFor(RunDeck deck, Func<RunLoadout, RunLoadout>? loadout = null) =>
        OfferedAcross(
            RestoreFixture.Started().WithDeck(_ => deck).WithLoadout(owned => (loadout ?? WithoutAssets)(owned)),
            Steps);

    private static RunLoadout WithoutAssets(RunLoadout owned) => new([owned.StartingRelic], [], []);

    private static RunDeck DeckOf(params CardDefId[] cards) => RunDeck.Starting(cards);

    private static string Describe(IReadOnlySet<ForgeAscensionTributeKind> offered) => string.Join(", ", offered.Order());
}
