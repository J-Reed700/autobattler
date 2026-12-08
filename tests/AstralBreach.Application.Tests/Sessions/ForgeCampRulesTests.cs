using System.Collections.Immutable;
using AstralBreach.Application.Services;
using AstralBreach.Application.Snapshots;
using AstralBreach.Domain.Primitives;
using AstralBreach.Domain.Run;
using AstralBreach.Infrastructure.Persistence;
using AstralBreach.TestSupport;

namespace AstralBreach.Application.Tests.Sessions;

/// <summary>
/// The deck's snapshot carries the run's answer to the forge's enchant and ascension rules, so the forge screen asks
/// none of its own.
/// </summary>
public sealed class ForgeCampRulesTests : IClassFixture<RealContentFixture>
{
    private const ulong Seed = 20261201UL;

    private static readonly ImmutableArray<ForgeAscensionTributeKind> ThreeTributes =
        [ForgeAscensionTributeKind.AstralBullion, ForgeAscensionTributeKind.BloodTithe, ForgeAscensionTributeKind.UnitCannibalize];

    private readonly RealContentFixture _content;

    public ForgeCampRulesTests(RealContentFixture content) => _content = content;

    [Fact]
    public void EachDeckCardSaysWhetherTheForgeBindsAnEnchantmentToIt()
    {
        IReadOnlyList<RunCardSnapshot> deck = AtForge(ThreeTributes).GetSnapshot().Inventory.Deck;
        EnchantmentDefId enchantment = _content.Catalog.Enchantments.Keys.First();

        Assert.Contains(deck, static card => card.Forge.CanTakeEnchantment);
        Assert.Contains(deck, static card => !card.Forge.CanTakeEnchantment);
        Assert.All(deck, card => Assert.Equal(
            card.Forge.CanTakeEnchantment ? RunOperationError.None : RunOperationError.CardCannotBeEnchanted,
            AtForge(ThreeTributes).UseForgeEnchant(card.RunCardId, enchantment).Error));
    }

    [Fact]
    public void AscendingAUnitAtForgePersistsStartingTierAcrossSaveAndResume()
    {
        var repository = new InMemoryRunRepository();
        RunSession session = AtForge(ThreeTributes, repository, salvage: 500);
        RunSnapshot open = session.GetSnapshot();
        Assert.NotNull(open.PhaseState.Stops.ActiveForge);
        ForgeCampSnapshot forge = open.PhaseState.Stops.ActiveForge!;
        Assert.Equal(ForgeCampState.TributeOfferCount, forge.AscensionOffers.Count);
        ForgeAscensionOfferSnapshot bullion = forge.AscensionOffers.Single(o => o.Tribute == ForgeAscensionTributeKind.AstralBullion);

        ForgeAscensionOptionSnapshot target = Assert.Single(bullion.AscensionOptions.Take(1));
        Assert.True(target.CanAscendNow);
        Assert.Equal(
            RunOperationError.None,
            session.UseForgeAscend(target.TargetCardId, ForgeAscensionPayment.ResourceOnly(ForgeAscensionTributeKind.AstralBullion)).Error);

        RunSession resumed = _content.Resume(repository);
        RunCardSnapshot persisted = resumed.GetSnapshot().Inventory.Deck.Single(c => c.RunCardId == target.TargetCardId);
        Assert.Equal(PromotionTiers.Veteran, persisted.Loadout.StartingTier);
    }

    [Fact]
    public void TheSnapshotOffersExactlyTheTributesTheForgeRolledAndNoMore()
    {
        IReadOnlyList<ForgeAscensionTributeKind> rolled = [.. ForgeCamps.Offering(ForgeAscensionTributeKind.BloodTithe).AscensionTributes];

        RunSnapshot open = AtForge(rolled).GetSnapshot();

        Assert.Equal(rolled, open.PhaseState.Stops.ActiveForge!.AscensionOffers.Select(static offer => offer.Tribute));
    }

    [Fact]
    public void EachPriceCarriesTheResourcesItsPaymentLeavesAndWhetherTheRunCanPayIt()
    {
        RunSession session = AtForge(ThreeTributes, new InMemoryRunRepository(), salvage: 500);
        RunSnapshot open = session.GetSnapshot();
        ForgeAscensionTierPriceSnapshot price = open.PhaseState.Stops.ActiveForge!.AscensionOffers
            .Single(offer => offer.Tribute == ForgeAscensionTributeKind.BloodTithe).VeteranPrice;

        Assert.True(price.CanAffordResources);
        Assert.Equal(open.Inventory.Salvage - price.SalvageCost, price.ResourcesAfter.Salvage);
        Assert.Equal(open.Commander.MaxHp - price.MaxHpCost, price.ResourcesAfter.MaxHp);
        Assert.Equal(open.Commander.CurrentHp - price.HullHpCost, price.ResourcesAfter.HullHp);
        ForgeAscensionOptionSnapshot target = open.PhaseState.Stops.ActiveForge!.AscensionOffers
            .Single(offer => offer.Tribute == ForgeAscensionTributeKind.BloodTithe).AscensionOptions[0];
        Assert.Equal(RunOperationError.None, session.UseForgeAscend(target.TargetCardId, ForgeAscensionPayment.ResourceOnly(ForgeAscensionTributeKind.BloodTithe)).Error);
        RunCommanderSnapshot after = session.GetSnapshot().Commander;
        Assert.Equal(price.ResourcesAfter, new ForgeAscensionResourcesSnapshot(session.GetSnapshot().Inventory.Salvage, after.CurrentHp, after.MaxHp));
    }

    [Fact]
    public void EachOfferSaysWhatKindOfAssetItDestroys()
    {
        IReadOnlyList<ForgeAscensionOfferSnapshot> offers = AtForge(ThreeTributes).GetSnapshot().PhaseState.Stops.ActiveForge!.AscensionOffers;

        Assert.Equal(ForgeSacrificeKind.None, offers.Single(o => o.Tribute == ForgeAscensionTributeKind.AstralBullion).Sacrifices.Required);
        Assert.Equal(ForgeSacrificeKind.Card, offers.Single(o => o.Tribute == ForgeAscensionTributeKind.UnitCannibalize).Sacrifices.Required);
        Assert.All(offers, offer => Assert.Equal(ForgeAscensionTributeKinds.DestroysNothing(offer.Tribute), offer.Sacrifices.DestroysNothing));
    }

    // The seeded run resumed at a forge camp, saved afresh each time so that every action is the forge's first.
    private RunSession AtForge(IReadOnlyList<ForgeAscensionTributeKind> tributes, InMemoryRunRepository? repository = null, int? salvage = null)
    {
        repository ??= new InMemoryRunRepository();
        _content.StartRun(repository, Seed);
        TestHelpers.SaveRunEnteringRoom(
            repository,
            MapNodeType.ForgeCamp,
            (m, _) => m with
            {
                Resources = salvage is int s ? m.Resources with { Salvage = s } : m.Resources,
                Position = m.Position with
                {
                    Phase = RunPhase.ForgeCamp,
                    Room = m.Position.Room with
                    {
                        Stops = m.Position.Room.Stops with
                        {
                            Forge = new ForgeCampState(tributes)
                        }
                    }
                }
            });
        return _content.Resume(repository);
    }
}
