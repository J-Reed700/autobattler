using AstralBreach.Application.Commands;
using AstralBreach.Application.Services;
using AstralBreach.Application.Snapshots;
using AstralBreach.Domain.Battle;
using AstralBreach.Domain.Primitives;
using AstralBreach.Infrastructure.Catalogs;

namespace AstralBreach.Application.Tests;

public sealed class TacticalClashFlowTests
{
    [Fact]
    public void CommandPhaseStartsWithOpeningEnergyAndHandAndPulseTwoRefillsToBasePacing()
    {
        JsonContentCatalog catalog = TestHelpers.LoadRealCatalog();
        const int startingHp = 65;

        Assert.Equal(5, BattleAggregate.OpeningCommandEnergy);
        Assert.Equal(6, BattleAggregate.OpeningHandDrawCount);
        Assert.Equal(4, BattleAggregate.BaseCommandEnergy);
        Assert.Equal(5, BattleAggregate.BaseHandDrawCount);
        Assert.Equal(100, BattleAggregate.DefaultPulseDurationTicks);

        BattleSetupConfig setup = TestHelpers.VaelisSetup(TestHelpers.SkirmishEncounterId);
        BattleSession session = TestHelpers.CreateBattle(catalog, setup with { Commander = setup.Commander with { CurrentHp = startingHp } });

        BattleSnapshot snap = session.GetSnapshot();

        Assert.Equal(BattleModeKind.TacticalClash, snap.Flow.Mode);
        Assert.Equal(BattlePhase.Command, snap.Flow.Phase);
        Assert.Equal(BattleOutcome.InProgress, snap.Flow.Outcome);
        Assert.Equal(0, snap.Flow.CurrentTick);
        Assert.Equal(0, snap.Flow.PulseNumber);
        Assert.Equal(BattleAggregate.OpeningHandDrawCount, snap.Deck.Hand.Count);
        Assert.Equal((double)BattleAggregate.OpeningCommandEnergy, snap.Resources.Energy);
        Assert.True(snap.Commander.StepAvailable);
        Assert.Equal(startingHp, snap.Commander.CurrentHp);
        Assert.Equal(88, snap.Commander.MaxHp);

        // Spend some opening Energy, run a 100-tick Clash Pulse, and verify Pulse 2 refills to 4E / 5C.
        CardSnapshot firstUnit = snap.Deck.Hand.First(c => c.Profile.CardType is CardType.Unit or CardType.Banner && c.Cost.HasEnoughEnergy);
        HexCoord deployHex = HexCoord.FromOffset(1, 2);
        Assert.True(session.Execute(new PlayCardCommand(firstUnit.InstanceId, deployHex)).Succeeded);
        Assert.True(session.Execute(new StartClashPulseCommand()).Succeeded);
        Assert.True(session.Execute(new AdvanceTicksCommand(BattleAggregate.DefaultPulseDurationTicks)).Succeeded);

        BattleSnapshot pulse2Snap = session.GetSnapshot();
        Assert.Equal(BattlePhase.Command, pulse2Snap.Flow.Phase);
        Assert.Equal(1, pulse2Snap.Flow.PulseNumber);
        Assert.Equal(BattleAggregate.DefaultPulseDurationTicks, pulse2Snap.Flow.CurrentTick);
        Assert.Equal((double)BattleAggregate.BaseCommandEnergy, pulse2Snap.Resources.Energy);
        Assert.Equal(BattleAggregate.BaseHandDrawCount, pulse2Snap.Deck.Hand.Count);
    }

    [Fact]
    public void OptionalCommanderStepCanBeSkippedToStartClashPulseDirectly()
    {
        JsonContentCatalog catalog = TestHelpers.LoadRealCatalog();
        BattleSession session = TestHelpers.CreateBattle(catalog, TestHelpers.VaelisSetup(TestHelpers.SkirmishEncounterId));

        UnitSnapshot commanderBefore = Assert.Single(
            session.GetSnapshot().Battlefield.Units,
            u => u.Profile.DefId == TestHelpers.CommanderVaelisId);

        CommandResult startResult = session.Execute(new StartClashPulseCommand());
        Assert.True(startResult.Succeeded);

        BattleSnapshot after = session.GetSnapshot();
        Assert.Equal(BattlePhase.ClashPulse, after.Flow.Phase);
        Assert.Equal(1, after.Flow.PulseNumber);
        Assert.Equal(BattleAggregate.DefaultPulseDurationTicks, after.Flow.PulseTicksRemaining);
        Assert.False(after.Commander.StepAvailable);

        UnitSnapshot commanderAfter = Assert.Single(after.Battlefield.Units, u => u.Id == commanderBefore.Id);
        Assert.Equal(commanderBefore.Position, commanderAfter.Position);
    }

    [Fact]
    public void CommanderCanStepOneAdjacentOpenHexAndSecondMoveOrTwoHexJumpIsRejected()
    {
        JsonContentCatalog catalog = TestHelpers.LoadRealCatalog();
        BattleSession session = TestHelpers.CreateBattle(catalog, TestHelpers.VaelisSetup(TestHelpers.SkirmishEncounterId));

        HexCoord startPos = Assert.Single(
            session.GetSnapshot().Battlefield.Units,
            u => u.Profile.DefId == TestHelpers.CommanderVaelisId).Position;

        // Jump 2 hexes away before stepping must be rejected.
        HexCoord twoHexesAway = HexCoord.FromOffset(2, 2);
        Assert.Equal(2, startPos.DistanceTo(twoHexesAway));
        CommandResult jumpResult = session.Execute(new MoveCommanderCommand(twoHexesAway));
        Assert.False(jumpResult.Succeeded);
        Assert.True(session.GetSnapshot().Commander.StepAvailable);

        // Moving 1 adjacent open hex succeeds (East: col 1, row 2).
        HexCoord adjacentEast = HexCoord.FromOffset(1, 2);
        Assert.Equal(1, startPos.DistanceTo(adjacentEast));
        CommandResult stepResult = session.Execute(new MoveCommanderCommand(adjacentEast));
        Assert.True(stepResult.Succeeded);

        BattleSnapshot afterStep = session.GetSnapshot();
        Assert.False(afterStep.Commander.StepAvailable);
        UnitSnapshot movedCommander = Assert.Single(
            afterStep.Battlefield.Units,
            u => u.Profile.DefId == TestHelpers.CommanderVaelisId);
        Assert.Equal(adjacentEast, movedCommander.Position);

        // Moving a 2nd time in the same Command Phase is rejected.
        CommandResult secondStep = session.Execute(new MoveCommanderCommand(startPos));
        Assert.False(secondStep.Succeeded);
    }

    [Fact]
    public void PlayingUnitCardDeploysToOpenPlayerHexAndThinsDeck()
    {
        JsonContentCatalog catalog = TestHelpers.LoadRealCatalog();
        var deck = Enumerable.Repeat(new CardDefId("card_flux_battery"), 6).ToList();
        BattleSession session = TestHelpers.CreateBattle(
            catalog,
            TestHelpers.VaelisSetup(TestHelpers.SkirmishEncounterId).WithDeck(deck));

        BattleSnapshot before = session.GetSnapshot();
        CardSnapshot unitCard = before.Deck.Hand[0];
        HexCoord targetHex = HexCoord.FromOffset(2, 2);

        // Out-of-zone hex far from Commander/Banners must be rejected.
        CommandResult invalidHexResult = session.Execute(
            new PlayCardCommand(unitCard.InstanceId, HexCoord.FromOffset(4, 2)));
        Assert.False(invalidHexResult.Succeeded);

        CommandResult deployResult = session.Execute(new PlayCardCommand(unitCard.InstanceId, targetHex));
        Assert.True(deployResult.Succeeded);
        Assert.False(deployResult.WasPromotion);
        Assert.True(deployResult.AffectedUnitId.HasValue);

        BattleSnapshot after = session.GetSnapshot();
        Assert.Equal(5, after.Deck.Hand.Count);
        Assert.Equal(1, after.Deck.DeployedPileCount);
        Assert.Equal(3.0, after.Resources.Energy);

        UnitSnapshot deployedUnit = Assert.Single(after.Battlefield.Units, u => u.Id == deployResult.AffectedUnitId!.Value);
        Assert.Equal(new UnitDefId("flux_battery"), deployedUnit.Profile.DefId);
        Assert.Equal(targetHex, deployedUnit.Position);
        Assert.Equal(1, deployedUnit.Loadout.Tier);
    }

    [Fact]
    public void PlayingDuplicateUnitCardOnMatchingAllyPromotesUnitAndExhaustsCard()
    {
        JsonContentCatalog catalog = TestHelpers.LoadRealCatalog();
        var deck = Enumerable.Repeat(new CardDefId("card_flux_battery"), 6).ToList();
        BattleSession session = TestHelpers.CreateBattle(
            catalog,
            TestHelpers.VaelisSetup(TestHelpers.SkirmishEncounterId).WithDeck(deck));

        BattleSnapshot before = session.GetSnapshot();
        CardSnapshot firstCard = before.Deck.Hand[0];
        CardSnapshot secondCard = before.Deck.Hand[1];
        HexCoord deployHex = HexCoord.FromOffset(2, 2);

        CommandResult deployResult = session.Execute(new PlayCardCommand(firstCard.InstanceId, deployHex));
        Assert.True(deployResult.Succeeded);
        UnitId unitId = deployResult.AffectedUnitId!.Value;
        int tier1MaxHp = Assert.Single(session.GetSnapshot().Battlefield.Units, u => u.Id == unitId).Stats.MaxHp;

        CommandResult promoteResult = session.Execute(new PlayCardCommand(secondCard.InstanceId, deployHex));
        Assert.True(promoteResult.Succeeded);
        Assert.True(promoteResult.WasPromotion);
        Assert.Equal(unitId, promoteResult.AffectedUnitId);

        BattleSnapshot after = session.GetSnapshot();
        Assert.Equal(1, after.Deck.DeployedPileCount);
        Assert.Equal(1, after.Deck.ExhaustedPileCount);
        Assert.Equal(1.0, after.Resources.Energy);

        UnitSnapshot promoted = Assert.Single(after.Battlefield.Units, u => u.Id == unitId);
        Assert.Equal(2, promoted.Loadout.Tier);
        Assert.True(promoted.Stats.MaxHp > tier1MaxHp);
    }

    [Fact]
    public void FullClashPulseFreezesBoardReturnsToCommandPhaseRefillsEnergyDrawsHandAndSpawnsPulseTwoReinforcements()
    {
        JsonContentCatalog catalog = TestHelpers.LoadRealCatalog();
        // 4 Bulwarks + 4 Pylons guarantees at least 1 of each in the 5-card opening hand,
        // and leaves 6 cards in the cycle after deploying 1 of each so Pulse 2 draws 5 cards.
        var deck = new List<CardDefId>
        {
            new("card_aegis_bulwark"),
            new("card_aegis_bulwark"),
            new("card_aegis_bulwark"),
            new("card_aegis_bulwark"),
            new("card_hardlight_pylon"),
            new("card_hardlight_pylon"),
            new("card_hardlight_pylon"),
            new("card_hardlight_pylon")
        };

        BattleSession session = TestHelpers.CreateBattle(
            catalog,
            TestHelpers.VaelisSetup(TestHelpers.AmbushEncounterId).WithDeck(deck)
                with { Seed = 777UL, RelicIds = [new("vanguard_core")] });

        BattleSnapshot initial = session.GetSnapshot();
        Assert.Equal(3, initial.Forecast.UpcomingBreaches.Count);
        Assert.Equal(2, initial.Forecast.UpcomingBreaches.Count(b => b.SpawnPulse == 2));
        Assert.Single(initial.Forecast.UpcomingBreaches, b => b.SpawnPulse == 3);

        // Deploy Aegis Bulwark (2) at (1, 2) and Hardlight Pylon (1) at (0, 1) adjacent to Vaelis (0, 2)
        // so Bulwark taunts Void Assassin and Vaelis survives Pulse 1.
        CardSnapshot bulwarkCard = initial.Deck.Hand.First(c => c.DefId == new CardDefId("card_aegis_bulwark"));
        CardSnapshot pylonCard = initial.Deck.Hand.First(c => c.DefId == new CardDefId("card_hardlight_pylon"));
        Assert.True(session.Execute(new PlayCardCommand(bulwarkCard.InstanceId, HexCoord.FromOffset(1, 2))).Succeeded);
        Assert.True(session.Execute(new PlayCardCommand(pylonCard.InstanceId, HexCoord.FromOffset(0, 1))).Succeeded);

        Assert.True(session.Execute(new StartClashPulseCommand()).Succeeded);
        Assert.True(session.Execute(new AdvanceTicksCommand(BattleAggregate.DefaultPulseDurationTicks)).Succeeded);

        BattleSnapshot afterPulse1 = session.GetSnapshot();
        Assert.Equal(BattlePhase.Command, afterPulse1.Flow.Phase);
        Assert.Equal(BattleOutcome.InProgress, afterPulse1.Flow.Outcome);
        Assert.Equal(BattleAggregate.DefaultPulseDurationTicks, afterPulse1.Flow.CurrentTick);
        Assert.Equal((double)BattleAggregate.BaseCommandEnergy, afterPulse1.Resources.Energy);
        Assert.Equal(BattleAggregate.BaseHandDrawCount, afterPulse1.Deck.Hand.Count);
        Assert.True(afterPulse1.Commander.StepAvailable);

        // Board is frozen in Command Phase: advancing ticks has no effect.
        ulong frozenHash = session.ComputeStateHash();
        Assert.True(session.Execute(new AdvanceTicksCommand(20)).Succeeded);
        Assert.Equal(frozenHash, session.ComputeStateHash());
        Assert.Equal(BattleAggregate.DefaultPulseDurationTicks, session.GetSnapshot().Flow.CurrentTick);

        int enemiesBeforePulse2 = afterPulse1.Battlefield.Units.Count(u => u.Faction == Faction.Enemy);

        // Starting Pulse 2 spawns the 2 scheduled Pulse-2 reinforcements, leaving only Pulse-3 breach.
        Assert.True(session.Execute(new StartClashPulseCommand()).Succeeded);

        BattleSnapshot pulse2Start = session.GetSnapshot();
        Assert.Equal(BattlePhase.ClashPulse, pulse2Start.Flow.Phase);
        Assert.Equal(2, pulse2Start.Flow.PulseNumber);
        PendingBreachSnapshot remainingBreach = Assert.Single(pulse2Start.Forecast.UpcomingBreaches);
        Assert.Equal(3, remainingBreach.SpawnPulse);
        Assert.Equal(enemiesBeforePulse2 + 2, pulse2Start.Battlefield.Units.Count(u => u.Faction == Faction.Enemy));
    }

    [Fact]
    public void ChampionDeathFracturesCard()
    {
        JsonContentCatalog catalog = TestHelpers.LoadRealCatalog();
        var deck = Enumerable.Repeat(new CardDefId("card_railgunner"), 6).ToList();

        BattleSession session = TestHelpers.CreateBattle(
            catalog,
            TestHelpers.VaelisSetup(TestHelpers.AmbushEncounterId).WithDeck(deck) with { Seed = 42UL });

        CardSnapshot card = session.GetSnapshot().Deck.Hand[0];
        CommandResult deploy = session.Execute(new PlayCardCommand(card.InstanceId, HexCoord.FromOffset(2, 1)));
        Assert.True(deploy.Succeeded);
        UnitId railgunnerId = deploy.AffectedUnitId!.Value;

        bool died = false;
        for (int pulse = 0; pulse < 4 && !died; pulse++)
        {
            if (session.GetSnapshot().Flow.Phase == BattlePhase.Command)
            {
                Assert.True(session.Execute(new StartClashPulseCommand()).Succeeded);
            }

            for (int tick = 0; tick < BattleAggregate.DefaultPulseDurationTicks; tick++)
            {
                session.Execute(new AdvanceTicksCommand(1));
                BattleSnapshot snap = session.GetSnapshot();
                if (!snap.Battlefield.Units.Any(u => u.Id == railgunnerId))
                {
                    died = true;
                    Assert.Equal(1, snap.Deck.FracturedPileCount);
                    Assert.Equal(0, snap.Deck.DeployedPileCount);
                    break;
                }

                if (snap.Flow.Phase != BattlePhase.ClashPulse)
                {
                    break;
                }
            }
        }

        Assert.True(died, "Expected deployed Champion to die during combat so Fracture could be verified.");
    }

    [Fact]
    public void SwarmReformingDeathRecyclesCardToDiscardPile()
    {
        JsonContentCatalog catalog = TestHelpers.LoadRealCatalog();
        var deck = Enumerable.Repeat(new CardDefId("card_bone_drone"), 6).ToList();

        BattleSession session = TestHelpers.CreateBattle(
            catalog,
            TestHelpers.VaelisSetup(TestHelpers.AmbushEncounterId).WithDeck(deck) with { Seed = 42UL });

        CardSnapshot droneCard = session.GetSnapshot().Deck.Hand[0];
        CommandResult deploy = session.Execute(new PlayCardCommand(droneCard.InstanceId, HexCoord.FromOffset(2, 2)));
        Assert.True(deploy.Succeeded);
        UnitId droneId = deploy.AffectedUnitId!.Value;

        Assert.True(session.Execute(new StartClashPulseCommand()).Succeeded);
        int discardedBeforeDeath = session.GetSnapshot().Deck.DiscardPileCount;

        bool died = false;
        for (int tick = 0; tick < BattleAggregate.DefaultPulseDurationTicks; tick++)
        {
            session.Execute(new AdvanceTicksCommand(1));
            BattleSnapshot snap = session.GetSnapshot();
            if (!snap.Battlefield.Units.Any(u => u.Id == droneId))
            {
                died = true;
                Assert.Equal(0, snap.Deck.FracturedPileCount);
                Assert.Equal(0, snap.Deck.DeployedPileCount);
                Assert.Equal(discardedBeforeDeath + 1, snap.Deck.DiscardPileCount);
                break;
            }
        }

        Assert.True(died, "Expected deployed Bone Drone to die during Pulse 1 so Reforming recycle could be verified.");
    }

    [Fact]
    public void UnitsDeployedThisCommandPhaseCanBeMovedAndSwappedBeforeClashStarts()
    {
        JsonContentCatalog catalog = TestHelpers.LoadRealCatalog();
        var deck = new List<CardDefId>
        {
            new("card_flux_battery"),
            new("card_flux_battery"),
            new("card_flux_battery"),
            new("card_hardlight_pylon"),
            new("card_hardlight_pylon"),
            new("card_hardlight_pylon")
        };
        BattleSession session = TestHelpers.CreateBattle(
            catalog,
            TestHelpers.VaelisSetup(TestHelpers.SkirmishEncounterId).WithDeck(deck) with { Seed = 101UL });

        BattleSnapshot initial = session.GetSnapshot();
        UnitSnapshot commander = Assert.Single(initial.Battlefield.Units, u => u.Profile.UnitClass == UnitClass.Commander);
        Assert.False(commander.Condition.CanReposition);

        CardSnapshot unitCard = initial.Deck.Hand.First(c => c.DefId == new CardDefId("card_flux_battery"));
        CardSnapshot bannerCard = initial.Deck.Hand.First(c => c.DefId == new CardDefId("card_hardlight_pylon"));

        HexCoord unitHex = HexCoord.FromOffset(1, 1);
        HexCoord bannerHex = HexCoord.FromOffset(2, 2);

        CommandResult deployUnit = session.Execute(new PlayCardCommand(unitCard.InstanceId, unitHex));
        CommandResult deployBanner = session.Execute(new PlayCardCommand(bannerCard.InstanceId, bannerHex));
        Assert.True(deployUnit.Succeeded);
        Assert.True(deployBanner.Succeeded);

        UnitId unitId = deployUnit.AffectedUnitId!.Value;
        UnitId bannerId = deployBanner.AffectedUnitId!.Value;
        double energyAfterDeploy = session.GetSnapshot().Resources.Energy;

        BattleSnapshot afterDeploy = session.GetSnapshot();
        Assert.True(Assert.Single(afterDeploy.Battlefield.Units, u => u.Id == unitId).Condition.CanReposition);
        Assert.True(Assert.Single(afterDeploy.Battlefield.Units, u => u.Id == bannerId).Condition.CanReposition);

        // Move unit freely to another open starting-zone hex at 0 energy cost.
        HexCoord openHex = HexCoord.FromOffset(1, 4);
        CommandResult moveResult = session.Execute(new RepositionUnitCommand(unitId, openHex));
        Assert.True(moveResult.Succeeded);
        Assert.Equal(energyAfterDeploy, session.GetSnapshot().Resources.Energy);
        Assert.Equal(openHex, Assert.Single(session.GetSnapshot().Battlefield.Units, u => u.Id == unitId).Position);

        // Swap two units that were both placed during this Command Phase.
        CommandResult swapResult = session.Execute(new RepositionUnitCommand(unitId, bannerHex));
        Assert.True(swapResult.Succeeded);
        BattleSnapshot afterSwap = session.GetSnapshot();
        Assert.Equal(bannerHex, Assert.Single(afterSwap.Battlefield.Units, u => u.Id == unitId).Position);
        Assert.Equal(openHex, Assert.Single(afterSwap.Battlefield.Units, u => u.Id == bannerId).Position);

        // Cannot move into enemy zone (outside player deploy zone).
        CommandResult badZoneResult = session.Execute(new RepositionUnitCommand(unitId, HexCoord.FromOffset(5, 2)));
        Assert.False(badZoneResult.Succeeded);

        // A Banner cannot walk itself into neutral col 3 using its own adjacency aura.
        Assert.True(session.Execute(new RepositionUnitCommand(bannerId, HexCoord.FromOffset(2, 4))).Succeeded);
        CommandResult bannerSelfWalk = session.Execute(new RepositionUnitCommand(bannerId, HexCoord.FromOffset(3, 4)));
        Assert.False(bannerSelfWalk.Succeeded);
    }

    [Fact]
    public void UnitsDeployedInPreviousRoundLockPositionOnceClashPulseStarts()
    {
        JsonContentCatalog catalog = TestHelpers.LoadRealCatalog();
        var deck = Enumerable.Repeat(new CardDefId("card_aegis_bulwark"), 8).ToList();
        BattleSession session = TestHelpers.CreateBattle(
            catalog,
            TestHelpers.VaelisSetup(TestHelpers.SkirmishEncounterId).WithDeck(deck) with { Seed = 303UL });

        CardSnapshot round1Card = session.GetSnapshot().Deck.Hand[0];
        CommandResult deploy1 = session.Execute(new PlayCardCommand(round1Card.InstanceId, HexCoord.FromOffset(1, 2)));
        Assert.True(deploy1.Succeeded);
        UnitId round1UnitId = deploy1.AffectedUnitId!.Value;

        Assert.True(Assert.Single(session.GetSnapshot().Battlefield.Units, u => u.Id == round1UnitId).Condition.CanReposition);

        // Starting Clash Pulse locks all units placed in Round 1.
        Assert.True(session.Execute(new StartClashPulseCommand()).Succeeded);
        Assert.False(Assert.Single(session.GetSnapshot().Battlefield.Units, u => u.Id == round1UnitId).Condition.CanReposition);
        Assert.False(session.Execute(new RepositionUnitCommand(round1UnitId, HexCoord.FromOffset(1, 4))).Succeeded);

        // Advance through Pulse 1 back to Round 2 Command Phase.
        Assert.True(session.Execute(new AdvanceTicksCommand(BattleAggregate.DefaultPulseDurationTicks)).Succeeded);
        BattleSnapshot round2Command = session.GetSnapshot();
        if (round2Command.Flow.Outcome == BattleOutcome.InProgress)
        {
            Assert.Equal(BattlePhase.Command, round2Command.Flow.Phase);

            // Round-1 survivor stays locked, while a newly placed Round-2 unit can be repositioned.
            UnitSnapshot? round1Survivor = round2Command.Battlefield.Units.FirstOrDefault(u => u.Id == round1UnitId);
            if (round1Survivor is not null)
            {
                Assert.False(round1Survivor.Condition.CanReposition);
                Assert.False(session.Execute(new RepositionUnitCommand(round1UnitId, HexCoord.FromOffset(0, 0))).Succeeded);
            }

            CardSnapshot round2Card = round2Command.Deck.Hand[0];
            HexCoord round2Start = HexCoord.FromOffset(0, 0);
            HexCoord round2Dest = HexCoord.FromOffset(0, 5);
            CommandResult deploy2 = session.Execute(new PlayCardCommand(round2Card.InstanceId, round2Start));
            Assert.True(deploy2.Succeeded);
            UnitId round2UnitId = deploy2.AffectedUnitId!.Value;

            Assert.True(Assert.Single(session.GetSnapshot().Battlefield.Units, u => u.Id == round2UnitId).Condition.CanReposition);
            Assert.True(session.Execute(new RepositionUnitCommand(round2UnitId, round2Dest)).Succeeded);
            Assert.Equal(round2Dest, Assert.Single(session.GetSnapshot().Battlefield.Units, u => u.Id == round2UnitId).Position);
        }
    }
}
