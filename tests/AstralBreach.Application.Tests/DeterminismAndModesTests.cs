using AstralBreach.Application.Commands;
using AstralBreach.Application.Services;
using AstralBreach.Application.Snapshots;
using AstralBreach.Domain.Battle;
using AstralBreach.Domain.Battle.Modes;
using AstralBreach.Domain.Events;
using AstralBreach.Domain.Primitives;
using AstralBreach.Infrastructure.Catalogs;

namespace AstralBreach.Application.Tests;

public sealed class DeterminismAndModesTests
{
    [Fact]
    public void IdenticalSeedAndCommandsProduceIdenticalStateHashesAndEventHistoryAcrossPulses()
    {
        JsonContentCatalog catalog = TestHelpers.LoadRealCatalog();
        const ulong seed = 424242UL;
        IReadOnlyList<RelicDefId> relics = [new("vanguard_core"), new("void_reaper")];

        BattleSession sessionA = TestHelpers.CreateBattle(
            catalog,
            TestHelpers.VaelisSetup(TestHelpers.AmbushEncounterId) with { Seed = seed, RelicIds = relics });
        BattleSession sessionB = TestHelpers.CreateBattle(
            catalog,
            TestHelpers.VaelisSetup(TestHelpers.AmbushEncounterId) with { Seed = seed, RelicIds = relics });

        Assert.Equal(sessionA.ComputeStateHash(), sessionB.ComputeStateHash());

        RunDeterministicScript(sessionA);
        RunDeterministicScript(sessionB);

        Assert.Equal(sessionA.ComputeStateHash(), sessionB.ComputeStateHash());

        // Nothing drains the visual buffer during the script, so it holds every event since battle creation.
        IReadOnlyList<IDomainEvent> eventsA = sessionA.DrainVisualEvents();
        IReadOnlyList<IDomainEvent> eventsB = sessionB.DrainVisualEvents();

        Assert.NotEmpty(eventsA);
        Assert.Equal(eventsA.Count, eventsB.Count);
        for (int i = 0; i < eventsA.Count; i++)
        {
            Assert.Equal(eventsA[i], eventsB[i]);
        }
    }

    [Fact]
    public void DifferentSeedsProduceDifferentOpeningHandsAndStateHashes()
    {
        JsonContentCatalog catalog = TestHelpers.LoadRealCatalog();

        BattleSession sessionA = TestHelpers.CreateBattle(
            catalog,
            TestHelpers.VaelisSetup(TestHelpers.SkirmishEncounterId) with { Seed = 1001UL });
        BattleSession sessionB = TestHelpers.CreateBattle(
            catalog,
            TestHelpers.VaelisSetup(TestHelpers.SkirmishEncounterId) with { Seed = 9999UL });

        Assert.NotEqual(sessionA.ComputeStateHash(), sessionB.ComputeStateHash());

        List<CardDefId> handA = sessionA.GetSnapshot().Deck.Hand.Select(c => c.DefId).ToList();
        List<CardDefId> handB = sessionB.GetSnapshot().Deck.Hand.Select(c => c.DefId).ToList();
        Assert.False(handA.SequenceEqual(handB));
    }

    [Fact]
    public void RealtimeBlitzStartsInClashPulseRegeneratesEnergyAllowsMidCombatPlayAndAutoDraws()
    {
        BattleSession session = StartRealtimeBlitzBattle();

        BattleSnapshot initial = session.GetSnapshot();
        Assert.Equal(BattleModeKind.RealtimeBlitz, initial.Flow.Mode);
        Assert.Equal(BattlePhase.ClashPulse, initial.Flow.Phase);
        Assert.Equal(1, initial.Flow.Pulse.Number);
        Assert.Equal((double)BattleAggregate.OpeningCommandEnergy, initial.Resources.Energy);
        Assert.Equal(BattleAggregate.OpeningHandDrawCount, initial.Deck.Hand.Count);

        // Tactical-only commands are rejected in Realtime Blitz.
        Assert.False(session.Execute(new MoveCommanderCommand(HexCoord.FromOffset(1, 2))).Succeeded);
        Assert.False(session.Execute(new StartClashPulseCommand()).Succeeded);

        PlayTwoCheapUnitsMidCombat(session, initial);

        BattleSnapshot afterPlay = session.GetSnapshot();
        Assert.Equal(4, afterPlay.Deck.Hand.Count);
        double energyAfterPlay = afterPlay.Resources.Energy;
        Assert.True(energyAfterPlay < BattleAggregate.OpeningCommandEnergy);

        // The hand refills while the tick counter reads HandRefillIntervalTicks, so the card arrives on the tick after that many.
        Assert.True(session.Execute(new AdvanceTicksCommand(RealtimeBlitzModeController.HandRefillIntervalTicks)).Succeeded);
        Assert.Equal(4, session.GetSnapshot().Deck.Hand.Count);

        Assert.True(session.Execute(new AdvanceTicksCommand(1)).Succeeded);

        AssertEnergyRegeneratedAndOneCardAutoDrew(session.GetSnapshot(), energyAfterPlay);
    }

    private static BattleSession StartRealtimeBlitzBattle()
    {
        var deck = new List<CardDefId>
        {
            new("card_aegis_bulwark"),
            new("card_flux_battery"),
            new("card_bone_drone"),
            new("card_hardlight_pylon"),
            new("card_railgunner"),
            new("card_bone_drone"),
            new("card_flux_battery"),
            new("card_aegis_dome")
        };

        return TestHelpers.CreateBattle(
            TestHelpers.LoadRealCatalog(),
            TestHelpers.VaelisSetup(TestHelpers.SkirmishEncounterId).WithDeck(deck)
                with { Seed = 555UL, Mode = BattleModeKind.RealtimeBlitz });
    }

    /// <summary>
    /// Instant mid-combat card play while in ClashPulse. Playing 2 cards drops the hand below BaseHandDrawCount,
    /// which is what lets a card auto-draw later.
    /// </summary>
    private static void PlayTwoCheapUnitsMidCombat(BattleSession session, BattleSnapshot initial)
    {
        List<CardSnapshot> deployCards = initial.Deck.Hand
            .Where(c => c.Profile.CardType == CardType.Unit && c.Cost.Energy.EffectiveCost <= 2)
            .Take(2)
            .ToList();
        Assert.Equal(2, deployCards.Count);
        Assert.True(session.Execute(new PlayCardCommand(deployCards[0].InstanceId, HexCoord.FromOffset(2, 2))).Succeeded);
        Assert.True(session.Execute(new PlayCardCommand(deployCards[1].InstanceId, HexCoord.FromOffset(2, 1))).Succeeded);
    }

    /// <summary>One tick past HandRefillIntervalTicks: Energy has regenerated continuously and one card has auto-drawn.</summary>
    private static void AssertEnergyRegeneratedAndOneCardAutoDrew(BattleSnapshot afterTicks, double energyAfterPlay)
    {
        const int ticksAdvanced = RealtimeBlitzModeController.HandRefillIntervalTicks + 1;
        Assert.Equal(ticksAdvanced, afterTicks.Flow.CurrentTick);
        Assert.True(afterTicks.Resources.Energy > energyAfterPlay);
        double expectedEnergy = Math.Min(
            afterTicks.Resources.MaxEnergy,
            energyAfterPlay + (ticksAdvanced * (RealtimeBlitzModeController.EnergyPerSecond / BattleAggregate.TicksPerSecond)));
        Assert.Equal(expectedEnergy, afterTicks.Resources.Energy, precision: 6);
        Assert.Equal(5, afterTicks.Deck.Hand.Count);
    }

    [Fact]
    public void RealtimeBlitzSpacesItsWavesByThePulseLengthItIsSetUpWith()
    {
        const int pulseDurationTicks = 40;
        BattleSession session = TestHelpers.CreateBattle(
            TestHelpers.LoadRealCatalog(),
            TestHelpers.VaelisSetup(TestHelpers.SkirmishEncounterId)
                with { Mode = BattleModeKind.RealtimeBlitz, PulseDurationTicks = pulseDurationTicks });
        int openingPulse = session.GetSnapshot().Flow.Pulse.Number;

        Assert.True(session.Execute(new AdvanceTicksCommand(pulseDurationTicks - 1)).Succeeded);
        Assert.Equal(openingPulse, session.GetSnapshot().Flow.Pulse.Number);

        Assert.True(session.Execute(new AdvanceTicksCommand(1)).Succeeded);
        BattleSnapshot afterWave = session.GetSnapshot();
        Assert.Equal(BattleOutcome.InProgress, afterWave.Flow.Outcome);
        Assert.Equal(openingPulse + 1, afterWave.Flow.Pulse.Number);
    }

    [Fact]
    public void RealtimeBlitzAdvancesWaveClockAndSpawnsScheduledPulseTwoReinforcements()
    {
        JsonContentCatalog catalog = TestHelpers.LoadRealCatalog();
        var deck = new List<CardDefId>
        {
            new("card_aegis_bulwark"),
            new("card_aegis_bulwark"),
            new("card_aegis_bulwark"),
            new("card_hardlight_pylon"),
            new("card_hardlight_pylon"),
            new("card_hardlight_pylon")
        };
        BattleSession session = TestHelpers.CreateBattle(
            catalog,
            TestHelpers.VaelisSetup(TestHelpers.AmbushEncounterId).WithDeck(deck)
                with { Seed = 888UL, Mode = BattleModeKind.RealtimeBlitz, RelicIds = [new("vanguard_core")] });

        // Deploy Bulwark in front of Vaelis + Hardlight Pylon adjacent so Commander survives past tick 140.
        BattleSnapshot start = session.GetSnapshot();
        CardSnapshot bulwark = start.Deck.Hand.First(c => c.DefId == new CardDefId("card_aegis_bulwark"));
        CardSnapshot pylon = start.Deck.Hand.First(c => c.DefId == new CardDefId("card_hardlight_pylon"));
        Assert.True(session.Execute(new PlayCardCommand(bulwark.InstanceId, HexCoord.FromOffset(1, 2))).Succeeded);
        Assert.True(session.Execute(new PlayCardCommand(pylon.InstanceId, HexCoord.FromOffset(0, 1))).Succeeded);
        Assert.Equal(3, session.GetSnapshot().Forecast.UpcomingBreaches.Count);

        Assert.True(session.Execute(new AdvanceTicksCommand(BattleAggregate.DefaultPulseDurationTicks)).Succeeded);

        BattleSnapshot afterWave = session.GetSnapshot();
        Assert.Equal(BattleOutcome.InProgress, afterWave.Flow.Outcome);
        Assert.Equal(2, afterWave.Flow.Pulse.Number);
        PendingBreachSnapshot pulse3Breach = Assert.Single(afterWave.Forecast.UpcomingBreaches);
        Assert.Equal(3, pulse3Breach.SpawnPulse);
    }

    private static void RunDeterministicScript(BattleSession session)
    {
        Assert.True(session.Execute(new MoveCommanderCommand(HexCoord.FromOffset(1, 2))).Succeeded);

        BattleSnapshot snap1 = session.GetSnapshot();
        CardSnapshot unitCard = FirstAffordableUnitOrBanner(snap1);
        Assert.True(session.Execute(new PlayCardCommand(unitCard.InstanceId, HexCoord.FromOffset(2, 2))).Succeeded);

        Assert.True(session.Execute(new StartClashPulseCommand()).Succeeded);
        Assert.True(session.Execute(new AdvanceTicksCommand(70)).Succeeded);
        Assert.True(session.Execute(new AdvanceTicksCommand(70)).Succeeded);

        BattleSnapshot snap2 = session.GetSnapshot();
        Assert.Equal(BattleOutcome.InProgress, snap2.Flow.Outcome);
        Assert.Equal(BattlePhase.Command, snap2.Flow.Phase);
        CardSnapshot nextUnit = FirstAffordableUnitOrBanner(snap2);
        Assert.True(session.Execute(new PlayCardCommand(nextUnit.InstanceId, HexCoord.FromOffset(1, 1))).Succeeded);

        Assert.True(session.Execute(new StartClashPulseCommand()).Succeeded);
        Assert.True(session.Execute(new AdvanceTicksCommand(140)).Succeeded);
    }

    private static CardSnapshot FirstAffordableUnitOrBanner(BattleSnapshot snapshot) =>
        snapshot.Deck.Hand.First(
            c => (c.Profile.CardType == CardType.Unit || c.Profile.CardType == CardType.Banner) && c.Cost.HasEnoughEnergy);
}
