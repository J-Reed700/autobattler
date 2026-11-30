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
        JsonContentCatalog catalog = TestHelpers.LoadRealCatalog();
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

        BattleSession session = TestHelpers.CreateBattle(
            catalog,
            TestHelpers.VaelisSetup(TestHelpers.SkirmishEncounterId).WithDeck(deck)
                with { Seed = 555UL, Mode = BattleModeKind.RealtimeBlitz });

        BattleSnapshot initial = session.GetSnapshot();
        Assert.Equal(BattleModeKind.RealtimeBlitz, initial.Flow.Mode);
        Assert.Equal(BattlePhase.ClashPulse, initial.Flow.Phase);
        Assert.Equal(1, initial.Flow.PulseNumber);
        Assert.Equal((double)BattleAggregate.OpeningCommandEnergy, initial.Resources.Energy);
        Assert.Equal(BattleAggregate.OpeningHandDrawCount, initial.Deck.Hand.Count);

        // Tactical-only commands are rejected in Realtime Blitz.
        Assert.False(session.Execute(new MoveCommanderCommand(HexCoord.FromOffset(1, 2))).Succeeded);
        Assert.False(session.Execute(new StartClashPulseCommand()).Succeeded);

        // Instant mid-combat card play while in ClashPulse (play 2 cards so hand drops below BaseHandDrawCount=5 for auto-draw).
        List<CardSnapshot> deployCards = initial.Deck.Hand.Where(c => c.Profile.CardType == CardType.Unit && c.Cost.Energy.EffectiveCost <= 2).Take(2).ToList();
        Assert.Equal(2, deployCards.Count);
        Assert.True(session.Execute(new PlayCardCommand(deployCards[0].InstanceId, HexCoord.FromOffset(2, 2))).Succeeded);
        Assert.True(session.Execute(new PlayCardCommand(deployCards[1].InstanceId, HexCoord.FromOffset(2, 1))).Succeeded);

        BattleSnapshot afterPlay = session.GetSnapshot();
        Assert.Equal(4, afterPlay.Deck.Hand.Count);
        double energyAfterPlay = afterPlay.Resources.Energy;
        Assert.True(energyAfterPlay < BattleAggregate.OpeningCommandEnergy);

        // Advance past HandRefillIntervalTicks (60) -> Energy regenerates continuously & 1 card auto-draws.
        Assert.True(session.Execute(new AdvanceTicksCommand(61)).Succeeded);

        BattleSnapshot afterTicks = session.GetSnapshot();
        Assert.Equal(61, afterTicks.Flow.CurrentTick);
        Assert.True(afterTicks.Resources.Energy > energyAfterPlay);
        double expectedEnergy = Math.Min(
            afterTicks.Resources.MaxEnergy,
            energyAfterPlay + (61 * (RealtimeBlitzModeController.EnergyPerSecond / 20.0)));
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
        int openingPulse = session.GetSnapshot().Flow.PulseNumber;

        Assert.True(session.Execute(new AdvanceTicksCommand(pulseDurationTicks - 1)).Succeeded);
        Assert.Equal(openingPulse, session.GetSnapshot().Flow.PulseNumber);

        Assert.True(session.Execute(new AdvanceTicksCommand(1)).Succeeded);
        BattleSnapshot afterWave = session.GetSnapshot();
        Assert.Equal(BattleOutcome.InProgress, afterWave.Flow.Outcome);
        Assert.Equal(openingPulse + 1, afterWave.Flow.PulseNumber);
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
        Assert.Equal(2, afterWave.Flow.PulseNumber);
        PendingBreachSnapshot pulse3Breach = Assert.Single(afterWave.Forecast.UpcomingBreaches);
        Assert.Equal(3, pulse3Breach.SpawnPulse);
    }

    private static void RunDeterministicScript(BattleSession session)
    {
        session.Execute(new MoveCommanderCommand(HexCoord.FromOffset(1, 2)));

        BattleSnapshot snap1 = session.GetSnapshot();
        CardSnapshot? unitCard = snap1.Deck.Hand.FirstOrDefault(
            c => (c.Profile.CardType == CardType.Unit || c.Profile.CardType == CardType.Banner) && c.Cost.HasEnoughEnergy);
        if (unitCard is not null)
        {
            session.Execute(new PlayCardCommand(unitCard.InstanceId, HexCoord.FromOffset(2, 2)));
        }

        session.Execute(new StartClashPulseCommand());
        session.Execute(new AdvanceTicksCommand(70));
        session.Execute(new AdvanceTicksCommand(70));

        BattleSnapshot snap2 = session.GetSnapshot();
        if (snap2.Flow.Outcome == BattleOutcome.InProgress && snap2.Flow.Phase == BattlePhase.Command)
        {
            CardSnapshot? nextUnit = snap2.Deck.Hand.FirstOrDefault(
                c => (c.Profile.CardType == CardType.Unit || c.Profile.CardType == CardType.Banner) && c.Cost.HasEnoughEnergy);
            if (nextUnit is not null)
            {
                session.Execute(new PlayCardCommand(nextUnit.InstanceId, HexCoord.FromOffset(1, 1)));
            }

            session.Execute(new StartClashPulseCommand());
            session.Execute(new AdvanceTicksCommand(140));
        }
    }
}
