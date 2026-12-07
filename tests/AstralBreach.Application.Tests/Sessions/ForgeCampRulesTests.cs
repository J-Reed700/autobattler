using AstralBreach.Application.Services;
using AstralBreach.Application.Snapshots;
using AstralBreach.Domain.Primitives;
using AstralBreach.Domain.Run;
using AstralBreach.Infrastructure.Persistence;

namespace AstralBreach.Application.Tests.Sessions;

/// <summary>
/// The deck's snapshot carries the run's answer to the forge's enchant and ascension rules, so the forge screen asks
/// none of its own.
/// </summary>
public sealed class ForgeCampRulesTests : IClassFixture<RealContentFixture>
{
    private const ulong Seed = 20261201UL;

    private readonly RealContentFixture _content;

    public ForgeCampRulesTests(RealContentFixture content) => _content = content;

    [Fact]
    public void EachDeckCardSaysWhetherTheForgeBindsAnEnchantmentToIt()
    {
        IReadOnlyList<RunCardSnapshot> deck = AtForge().GetSnapshot().Inventory.Deck;
        EnchantmentDefId enchantment = _content.Catalog.Enchantments.Keys.First();

        Assert.Contains(deck, static card => card.Forge.CanTakeEnchantment);
        Assert.Contains(deck, static card => !card.Forge.CanTakeEnchantment);
        Assert.All(deck, card => Assert.Equal(
            card.Forge.CanTakeEnchantment ? RunOperationError.None : RunOperationError.CardCannotBeEnchanted,
            AtForge().UseForgeEnchant(card.RunCardId, enchantment).Error));
    }

    [Fact]
    public void AscendingAUnitAtForgePersistsStartingTierAcrossSaveAndResume()
    {
        var repository = new InMemoryRunRepository();
        RunSession session = AtForge(repository, salvage: 500);
        RunSnapshot open = session.GetSnapshot();
        Assert.NotNull(open.PhaseState.ActiveForge);
        ForgeCampSnapshot forge = open.PhaseState.ActiveForge!;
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

    // The seeded run resumed at a forge camp, saved afresh each time so that every action is the forge's first.
    private RunSession AtForge(InMemoryRunRepository? repository = null, int? salvage = null)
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
                            Forge = new ForgeCampState(
                                [ForgeAscensionTributeKind.AstralBullion, ForgeAscensionTributeKind.BloodTithe, ForgeAscensionTributeKind.UnitCannibalize])
                        }
                    }
                }
            });
        return _content.Resume(repository);
    }
}
