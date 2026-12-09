using AstralBreach.Domain.Primitives;
using AstralBreach.Domain.Run;
using AstralBreach.TestSupport;
using static AstralBreach.Domain.Tests.Run.Rooms.ForgeCampFixture;

namespace AstralBreach.Domain.Tests.Run.Rooms;

/// <summary>A sacrifice the run can't make is refused, and a refused ascension costs the run nothing.</summary>
public sealed class ForgeCampSacrificeTests
{
    private static readonly ItemDefId OtherItem = new("item_scope");

    private static readonly int GearSalvage = ForgeAscensionRules.SalvageCost(ForgeAscensionTributeKind.GearSmelt, PromotionTiers.Veteran);

    private static readonly int RelicSalvage = ForgeAscensionRules.SalvageCost(ForgeAscensionTributeKind.RelicOffering, PromotionTiers.Veteran);

    [Theory]
    [InlineData(GearSacrificeSource.Stash)]
    [InlineData(GearSacrificeSource.Commander)]
    public void GearTheRunDoesNotHoldWhereItIsNamedIsRefused(GearSacrificeSource source)
    {
        RunAggregate run = AtForgeWithTribute(ForgeAscensionTributeKind.GearSmelt, GearSalvage);
        var missing = new GearSacrificeTarget(source, OtherItem, CardId: null);

        AssertRefusedAndNothingPaid(run, ForgeAscensionPayments.WithGear(ForgeAscensionTributeKind.GearSmelt, missing), RunOperationError.InvalidSacrificeGear);
    }

    [Fact]
    public void GearOnACardThatIsNotInTheDeckIsRefused()
    {
        RunAggregate run = AtForgeWithTribute(ForgeAscensionTributeKind.GearSmelt, GearSalvage);
        GearSacrificeTarget missingCard = GearSacrificeTarget.FromCard(new RunCardId(9999), GearItemId);

        AssertRefusedAndNothingPaid(run, ForgeAscensionPayments.WithGear(ForgeAscensionTributeKind.GearSmelt, missingCard), RunOperationError.InvalidSacrificeGear);
    }

    [Fact]
    public void GearACardDoesNotCarryIsRefused()
    {
        RunAggregate run = AtForgeWithTribute(ForgeAscensionTributeKind.GearSmelt, GearSalvage);
        GearSacrificeTarget notOnCard = GearSacrificeTarget.FromCard(run.Deck[1].RunCardId, GearItemId);

        AssertRefusedAndNothingPaid(run, ForgeAscensionPayments.WithGear(ForgeAscensionTributeKind.GearSmelt, notOnCard), RunOperationError.InvalidSacrificeGear);
    }

    [Fact]
    public void GearNamedWithoutACardOnADeckCardIsRefused()
    {
        RunAggregate run = AtForgeWithTribute(ForgeAscensionTributeKind.GearSmelt, GearSalvage);
        var noCard = new GearSacrificeTarget(GearSacrificeSource.DeckCard, GearItemId, CardId: null);

        AssertRefusedAndNothingPaid(run, ForgeAscensionPayments.WithGear(ForgeAscensionTributeKind.GearSmelt, noCard), RunOperationError.InvalidSacrificeGear);
    }

    [Fact]
    public void SmeltingStashGearRemovesOnlyOneCopy()
    {
        RunAggregate run = AtForgeWith(
            [ForgeAscensionTributeKind.GearSmelt],
            memento =>
            {
                RunMemento rich = WithRichLoadout(memento);
                return rich with
                {
                    Loadout = rich.Loadout with { ItemStash = [GearItemId, GearItemId] },
                    Resources = rich.Resources with { Salvage = GearSalvage }
                };
            });

        Assert.Equal(
            RunOperationError.None,
            run.UseForgeAscend(
                run.Deck[0].RunCardId,
                ForgeAscensionPayments.WithGear(ForgeAscensionTributeKind.GearSmelt, GearSacrificeTarget.FromStash(GearItemId))));
        Assert.Equal([GearItemId], run.ItemStash);
        Assert.Equal([GearItemId], run.CommanderEquippedItemIds);
    }

    [Fact]
    public void SmeltingOneOfTwoCopiesOnTheCommanderLeavesTheOther()
    {
        RunAggregate run = AtForgeWith(
            [ForgeAscensionTributeKind.GearSmelt],
            memento => WithRichLoadout(memento) with
            {
                Loadout = WithRichLoadout(memento).Loadout with { CommanderItems = [GearItemId, GearItemId] },
                Resources = memento.Resources with { Salvage = GearSalvage }
            });

        Assert.Equal(
            RunOperationError.None,
            run.UseForgeAscend(
                run.Deck[0].RunCardId,
                ForgeAscensionPayments.WithGear(ForgeAscensionTributeKind.GearSmelt, GearSacrificeTarget.FromCommander(GearItemId))));
        Assert.Equal([GearItemId], run.CommanderEquippedItemIds);
    }

    [Fact]
    public void SmeltingOneOfTwoCopiesOnACardLeavesTheOther()
    {
        RunAggregate run = AtForgeWith(
            [ForgeAscensionTributeKind.GearSmelt],
            memento =>
            {
                RunMemento rich = WithRichLoadout(memento);
                return rich with
                {
                    Deck = rich.Deck.Replacing(rich.Deck.Cards[1] with { EquippedItemIds = [GearItemId, GearItemId] }),
                    Resources = rich.Resources with { Salvage = GearSalvage }
                };
            });
        RunCardEntry holder = run.Deck[1];

        Assert.Equal(
            RunOperationError.None,
            run.UseForgeAscend(
                run.Deck[0].RunCardId,
                ForgeAscensionPayments.WithGear(ForgeAscensionTributeKind.GearSmelt, GearSacrificeTarget.FromCard(holder.RunCardId, GearItemId))));
        Assert.Equal([GearItemId], run.Deck.Single(card => card.RunCardId == holder.RunCardId).EquippedItemIds);
    }

    [Fact]
    public void ARelicTheRunDoesNotOwnIsRefused()
    {
        RunAggregate run = AtForgeWithTribute(ForgeAscensionTributeKind.RelicOffering, RelicSalvage);
        var unowned = new RelicDefId("relic_unowned");

        AssertRefusedAndNothingPaid(run, ForgeAscensionPayments.WithRelic(ForgeAscensionTributeKind.RelicOffering, unowned), RunOperationError.InvalidSacrificeRelic);
    }

    [Fact]
    public void TheStartingRelicIsProtected()
    {
        RunAggregate run = AtForgeWithTribute(ForgeAscensionTributeKind.RelicOffering, RelicSalvage);

        AssertRefusedAndNothingPaid(
            run,
            ForgeAscensionPayments.WithRelic(ForgeAscensionTributeKind.RelicOffering, run.Relics[0]),
            RunOperationError.StarterRelicProtected);
    }

    private static void AssertRefusedAndNothingPaid(RunAggregate run, ForgeAscensionPayment payment, RunOperationError expected)
    {
        int salvage = run.Salvage;
        RunCardEntry target = run.Deck[0];

        Assert.Equal(expected, run.UseForgeAscend(target.RunCardId, payment));

        Assert.Equal(salvage, run.Salvage);
        Assert.Equal(target, run.Deck[0]);
        Assert.Equal(RunPhase.ForgeCamp, run.Phase);
    }
}
