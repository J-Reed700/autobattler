using System.Collections.Immutable;
using AstralBreach.Domain.Primitives;
using AstralBreach.Domain.Run;
using AstralBreach.Domain.Tests.Run.Restore;
using static AstralBreach.Domain.Tests.Run.Rooms.ForgeCampFixture;

namespace AstralBreach.Domain.Tests.Run.Rooms;

/// <summary>The open forge camp's tributes, priced by the rules for the run as it stands.</summary>
public sealed class ForgeCampPricingTests
{
    private static readonly ImmutableArray<ForgeAscensionTributeKind> AllTributes = [.. Enum.GetValues<ForgeAscensionTributeKind>()];

    [Fact]
    public void EveryOfferedTributeIsPricedAtBothTiersByTheRules()
    {
        foreach (ForgeAscensionTributeKind tribute in AllTributes)
        {
            ForgeAscensionOffer offer = AtForgeWithTribute(tribute, salvage: 1000).FirstOffer();
            Assert.Equal(tribute, offer.Tribute);
            Assert.Equal(ForgeAscensionRules.CostOf(offer.Tribute, PromotionTiers.Veteran), offer.VeteranQuote.Cost);
            Assert.Equal(ForgeAscensionRules.CostOf(offer.Tribute, PromotionTiers.Apex), offer.ApexQuote.Cost);
            Assert.Equal(PromotionTiers.Veteran, offer.VeteranQuote.TargetTier);
            Assert.Equal(PromotionTiers.Apex, offer.ApexQuote.TargetTier);
        }
    }

    [Fact]
    public void OnlyUnitsThatCanStillAscendAreTargetsEachQuotedForItsNextTier()
    {
        RunAggregate run = AtForgeWithTribute(
            ForgeAscensionTributeKind.AstralBullion,
            salvage: 1000,
            deckTransform: deck => deck.StarterCardsOnly().WithStartingTier(PromotionTiers.Veteran, 1).WithStartingTier(PromotionTiers.Apex, 2));

        IReadOnlyList<ForgeAscensionTarget> targets = run.FirstOffer().Targets;

        Assert.Equal([run.Deck[0].RunCardId, run.Deck[1].RunCardId, run.Deck[3].RunCardId], targets.Select(target => target.CardId));
        Assert.Equal(
            [PromotionTiers.Veteran, PromotionTiers.Apex, PromotionTiers.Veteran],
            targets.Select(target => target.Quote.TargetTier));
    }

    [Fact]
    public void ASalvageQuoteIsAffordableExactlyWhenTheSalvageCoversIt()
    {
        int price = ForgeAscensionRules.SalvageCost(ForgeAscensionTributeKind.AstralBullion, PromotionTiers.Veteran);

        ForgeAscensionTarget exact = FirstTarget(AtForgeWithTribute(ForgeAscensionTributeKind.AstralBullion, salvage: price));
        ForgeAscensionTarget short1 = FirstTarget(AtForgeWithTribute(ForgeAscensionTributeKind.AstralBullion, salvage: price - 1));

        Assert.True(exact.Quote.CanAffordResources);
        Assert.True(exact.CanAscendNow);
        Assert.False(short1.Quote.CanAffordResources);
        Assert.False(short1.CanAscendNow);
    }

    [Fact]
    public void AQuoteSaysWhatThePaymentLeavesTheRun()
    {
        int salvage = ForgeAscensionRules.SalvageCost(ForgeAscensionTributeKind.BloodTithe, PromotionTiers.Veteran) + 33;
        RunAggregate run = AtForgeWithTribute(ForgeAscensionTributeKind.BloodTithe, salvage, currentHp: 70);
        RunResources before = new(run.CurrentHp, run.MaxHp, run.Salvage);

        ForgeAscensionTarget target = FirstTarget(run);
        RunResources predicted = target.Quote.ResourcesAfter;
        Assert.Equal(RunOperationError.None, run.UseForgeAscend(target.CardId, ForgeAscensionPayment.ResourceOnly(ForgeAscensionTributeKind.BloodTithe)));

        Assert.Equal(new RunResources(run.CurrentHp, run.MaxHp, run.Salvage), predicted);
        Assert.NotEqual(before, predicted);
    }

    [Fact]
    public void ATributeThatNeedsAHullTheCommanderLacksCannotAscendNow()
    {
        int salvage = ForgeAscensionRules.SalvageCost(ForgeAscensionTributeKind.BloodTithe, PromotionTiers.Veteran);
        int hull = ForgeAscensionRules.HullHpCost(ForgeAscensionTributeKind.BloodTithe, PromotionTiers.Veteran);

        ForgeAscensionTarget target = FirstTarget(AtForgeWithTribute(ForgeAscensionTributeKind.BloodTithe, salvage, currentHp: hull));

        Assert.False(target.Quote.CanAffordResources);
        Assert.False(target.CanAscendNow);
    }

    [Fact]
    public void ACardTributeListsTheCardsItCanDestroyExceptTheTarget()
    {
        RunAggregate run = AtForgeWithTribute(ForgeAscensionTributeKind.UnitCannibalize, salvage: 1000, deckTransform: static deck => deck.StarterCardsOnly());

        ForgeAscensionTarget target = FirstTarget(run);

        Assert.Equal(ForgeSacrificeKind.Card, run.FirstOffer().Sacrifice);
        Assert.Equal([run.Deck[1].RunCardId, run.Deck[2].RunCardId, run.Deck[3].RunCardId], target.CardSacrifices);
        Assert.True(target.CanAscendNow);
    }

    [Fact]
    public void ADeckAtItsMinimumSizeOffersNoCardToDestroyAndCannotAscendNow()
    {
        RunAggregate run = AtForgeWithTribute(
            ForgeAscensionTributeKind.UnitCannibalize,
            salvage: 1000,
            deckTransform: deck => deck with { Cards = [.. deck.Cards.Take(RunDeck.MinimumSize)] });

        ForgeAscensionTarget target = FirstTarget(run);

        Assert.Empty(target.CardSacrifices);
        Assert.False(target.CanAscendNow);
    }

    [Fact]
    public void AGearTributeListsEveryDistinctGearItemWhereItIsHeldAndNoCardSacrifice()
    {
        RunAggregate run = AtForgeWithTribute(
            ForgeAscensionTributeKind.GearSmelt,
            salvage: 1000,
            deckTransform: deck => deck.WithGearOnCard(0));

        ForgeAscensionOffer offer = run.FirstOffer();

        Assert.Equal(
            [
                GearSacrificeTarget.FromStash(GearItemId),
                GearSacrificeTarget.FromCommander(GearItemId),
                GearSacrificeTarget.FromCard(run.Deck[0].RunCardId, GearItemId)
            ],
            offer.EligibleGear);
        Assert.Empty(offer.EligibleRelics);
        Assert.Empty(FirstTarget(run).CardSacrifices);
    }

    [Fact]
    public void ARelicTributeListsEveryRelicButTheStartingRelic()
    {
        RunAggregate run = AtForgeWithTribute(ForgeAscensionTributeKind.RelicOffering, salvage: 1000);

        ForgeAscensionOffer offer = run.FirstOffer();

        Assert.Equal([ExtraRelicId], offer.EligibleRelics);
        Assert.Empty(offer.EligibleGear);
    }

    [Fact]
    public void ATributeWithNoAssetToDestroyCannotAscendNow()
    {
        RunAggregate run = AtForgeWith(
            [ForgeAscensionTributeKind.RelicOffering],
            memento => memento.WithLoadout(loadout => loadout with { Relics = [loadout.StartingRelic] }).WithResources(r => r with { Salvage = 1000 }));

        ForgeAscensionTarget target = FirstTarget(run);

        Assert.True(target.Quote.CanAffordResources);
        Assert.False(target.CanAscendNow);
    }

    [Fact]
    public void ARunNotAtAForgeHasNoOffers()
    {
        RunAggregate run = RunOnTheMap();

        Assert.Throws<InvalidOperationException>(() => run.OpenForgeAscensionOffers());
    }

    private static ForgeAscensionTarget FirstTarget(RunAggregate run) =>
        run.FirstOffer().Targets[0];

    private static RunAggregate RunOnTheMap() => RestoreFixture.Restore(RestoreFixture.Started(), RestoreFixture.Map);
}
