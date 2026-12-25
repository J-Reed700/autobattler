using AstralBreach.Application.Commands;
using AstralBreach.Application.Services;
using AstralBreach.Application.Snapshots;
using AstralBreach.Application.Tests.GoldenMaster;
using AstralBreach.Domain.Battle.Modes;
using AstralBreach.Domain.Primitives;
using AstralBreach.TestSupport;

namespace AstralBreach.Application.Tests;

/// <summary>
/// Whether the snapshot calls a hand card payable, and whether the battle then lets it be played: where Blitz
/// regeneration leaves Energy at or near a card's cost, for X-cost cards, and for cards that cost Stars.
/// </summary>
public sealed class HandAffordabilityTests
{
    private const int RailgunnerCost = 3;
    private const int BulwarkCost = 3;
    private const double EnergyPerTick = RealtimeBlitzModeController.EnergyPerSecond / BattleTempo.TicksPerSecond;

    // Blitz regenerates 13/400 Energy a tick, so 400 ticks add exactly 13 Energy in exact arithmetic but, summed as
    // doubles, can fall a few ulps short of it. Energy never comes that close to a whole number any sooner.
    private const int TicksToRegenerateThirteen = 400;

    private static readonly CardDefId RailgunnerId = new("card_railgunner");
    private static readonly CardDefId BulwarkId = new("card_aegis_bulwark");
    private static readonly CardDefId BastionProtocolId = new("card_bastion_protocol");
    private static readonly CardDefId CelestialHoardId = new("card_celestial_hoard");
    private static readonly CardDefId StarfallBarrageId = new("card_starfall_barrage");

    // A boss Vaelis can't finish in 400 ticks, and HP enough that it can't finish him either.
    private static readonly EncounterDefId LongBlitzEncounterId = new("enc_act3_boss_apex_leviathan");
    private const int UnfallingCommanderHp = 100_000;

    [Fact]
    public void ABlitzHandCardBecomesPayableTheTickEnergyReachesItsCost()
    {
        BattleSession session = CreateBlitz([.. Enumerable.Repeat(BattleDeckCard.Unmodified(RailgunnerId), 6)]);
        Assert.True(session.Execute(new PlayCardCommand(InHand(session.GetSnapshot(), RailgunnerId).InstanceId, HexCoord.FromOffset(1, 1))).Succeeded);

        BattleSnapshot before = session.GetSnapshot();
        BattleSnapshot after = before;
        for (int tick = 0; tick < 100 && !InHand(after, RailgunnerId).Cost.HasEnoughEnergy; tick++)
        {
            before = after;
            Assert.True(session.Execute(new AdvanceTicksCommand(1)).Succeeded);
            after = session.GetSnapshot();
        }

        Assert.Equal(RailgunnerCost, InHand(before, RailgunnerId).Cost.Energy.EffectiveCost);
        Assert.InRange(before.Resources.Energy, RailgunnerCost - EnergyPerTick, RailgunnerCost);
        Assert.False(InHand(before, RailgunnerId).Cost.HasEnoughEnergy);
        Assert.Equal(RailgunnerCost - 1, before.Resources.WholeEnergy);

        Assert.True(InHand(after, RailgunnerId).Cost.HasEnoughEnergy);
        Assert.Equal(RailgunnerCost, after.Resources.WholeEnergy);
    }

    [Fact]
    public void EnergyARoundingErrorShortOfAWholeNumberCountsAsThatNumber()
    {
        BattleSnapshot snapshot = BlitzRegeneratedToARoundingErrorShortOfABulwark().GetSnapshot();

        AssertARoundingErrorShortOf(BulwarkCost, snapshot.Resources.Energy);
        Assert.Equal(BulwarkCost, snapshot.Resources.WholeEnergy);
        Assert.True(InHand(snapshot, BulwarkId).Cost.HasEnoughEnergy);
    }

    [Fact]
    public void ACardEnergyIsARoundingErrorShortOfPlaysAndSpendsItsCost()
    {
        BattleSession session = BlitzRegeneratedToARoundingErrorShortOfABulwark();
        BattleSnapshot before = session.GetSnapshot();
        AssertARoundingErrorShortOf(BulwarkCost, before.Resources.Energy);

        Deploy(session, InHand(before, BulwarkId));

        BattleSnapshot after = session.GetSnapshot();
        Assert.Equal(0.0, after.Resources.Energy);
        Assert.DoesNotContain(after.Deck.Hand, c => c.InstanceId == InHand(before, BulwarkId).InstanceId);
    }

    [Fact]
    public void AnXCostCardUnderOneEnergyIsPayableOnlyWhenUpgraded()
    {
        BattleSession session = CreateBlitz(
        [
            BattleDeckCard.Unmodified(BastionProtocolId),
            BattleDeckCard.Unmodified(BastionProtocolId),
            new BattleDeckCard(BastionProtocolId, UpgradeLevel: 1, PromotionTiers.Base, EnchantmentId: null, EquippedItemIds: [])
        ]);

        // An X-cost card spends all the whole Energy, so this leaves none, and a few ticks regenerate a fraction of one.
        Assert.True(session.Execute(new PlayCardCommand(BastionProtocol(session.GetSnapshot(), upgradeLevel: 0).InstanceId, null)).Succeeded);
        Assert.True(session.Execute(new AdvanceTicksCommand(10)).Succeeded);

        BattleSnapshot snapshot = session.GetSnapshot();
        Assert.InRange(snapshot.Resources.Energy, EnergyPerTick, 1.0 - EnergyPerTick);
        Assert.Equal(0, snapshot.Resources.WholeEnergy);
        Assert.False(BastionProtocol(snapshot, upgradeLevel: 0).Cost.HasEnoughEnergy);
        Assert.True(BastionProtocol(snapshot, upgradeLevel: 1).Cost.HasEnoughEnergy);
    }

    [Fact]
    public void AnEmberCostCardIsPayableOnlyOnceThePlayerHasItsEmbers()
    {
        BattleSession session = TestHelpers.CreateBattle(
            ShippedContent.Catalog,
            TestHelpers.VaelisSetup(TestHelpers.SkirmishEncounterId).WithDeck([CelestialHoardId, StarfallBarrageId]));
        BattleSnapshot before = session.GetSnapshot();
        CardSnapshot unpaid = InHand(before, StarfallBarrageId);
        Assert.True(before.Resources.Embers < unpaid.Cost.EmberCost);
        Assert.True(unpaid.Cost.HasEnoughEnergy);
        Assert.False(unpaid.Cost.HasEnoughEmbers);
        Assert.False(unpaid.Cost.IsAffordable);

        // Celestial Hoard grants the two Stars Starfall Barrage costs.
        Assert.True(session.Execute(new PlayCardCommand(InHand(before, CelestialHoardId).InstanceId, null)).Succeeded);

        BattleSnapshot after = session.GetSnapshot();
        CardSnapshot paid = InHand(after, StarfallBarrageId);
        Assert.Equal(paid.Cost.EmberCost, after.Resources.Embers);
        Assert.True(paid.Cost.HasEnoughEmbers);
        Assert.True(paid.Cost.IsAffordable);
    }

    // Five Bulwarks deployed on these whole seconds keep Energy under its cap for all 400 ticks, and leave the 5 Energy
    // the battle opens with plus the 13 regenerated, less the 15 spent, a few ulps short of the sixth Bulwark's cost.
    private static BattleSession BlitzRegeneratedToARoundingErrorShortOfABulwark()
    {
        BattleSetupConfig setup = BlitzSetup(LongBlitzEncounterId, [.. Enumerable.Repeat(BattleDeckCard.Unmodified(BulwarkId), 6)]) with
        {
            Commander = new BattleCommanderSetup(TestHelpers.CommanderVaelisId, UnfallingCommanderHp, UnfallingCommanderHp, EquippedItemIds: [])
        };
        BattleSession session = TestHelpers.CreateBattle(ShippedContent.Catalog, setup);
        int bulwarkCost = InHand(session.GetSnapshot(), BulwarkId).Cost.Energy.EffectiveCost;
        Assert.True(bulwarkCost == BulwarkCost, $"Aegis Bulwark costs {bulwarkCost}; these deploy ticks are timed for a cost of {BulwarkCost}.");
        int[] deployTicks = [0, 40, 200, 340, 380];
        int tick = 0;
        foreach (int deployTick in deployTicks)
        {
            AdvanceTicks(session, deployTick - tick);
            Deploy(session, InHand(session.GetSnapshot(), BulwarkId));
            tick = deployTick;
        }

        AdvanceTicks(session, TicksToRegenerateThirteen - tick);
        Assert.Equal(BattleOutcome.InProgress, session.GetSnapshot().Flow.Outcome);
        return session;
    }

    private static BattleSession CreateBlitz(IReadOnlyList<BattleDeckCard> deck) =>
        TestHelpers.CreateBattle(ShippedContent.Catalog, BlitzSetup(TestHelpers.SkirmishEncounterId, deck));

    private static BattleSetupConfig BlitzSetup(EncounterDefId encounterId, IReadOnlyList<BattleDeckCard> deck) =>
        TestHelpers.VaelisSetup(encounterId) with { Deck = deck, Mode = BattleModeKind.RealtimeBlitz };

    private static void AdvanceTicks(BattleSession session, int ticks)
    {
        if (ticks > 0)
        {
            Assert.True(session.Execute(new AdvanceTicksCommand(ticks)).Succeeded);
        }
    }

    private static void Deploy(BattleSession session, CardSnapshot card)
    {
        foreach (HexCoord? target in TargetCandidates.For(card, session.GetSnapshot(), session))
        {
            if (session.Execute(new PlayCardCommand(card.InstanceId, target)).Succeeded)
            {
                return;
            }
        }

        Assert.Fail($"No hex took {card.Profile.Name} with {session.GetSnapshot().Resources.Energy:R} Energy.");
    }

    private static void AssertARoundingErrorShortOf(int whole, double energy)
    {
        Assert.True(energy < whole, $"Energy {energy:R} is not short of {whole}.");
        Assert.True(whole - energy < 1e-12, $"Energy {energy:R} is more than a rounding error short of {whole}.");
    }

    private static CardSnapshot InHand(BattleSnapshot snapshot, CardDefId cardId) =>
        snapshot.Deck.Hand.First(c => c.DefId == cardId);

    private static CardSnapshot BastionProtocol(BattleSnapshot snapshot, int upgradeLevel) =>
        snapshot.Deck.Hand.First(c => c.DefId == BastionProtocolId && c.Loadout.UpgradeLevel == upgradeLevel);
}
