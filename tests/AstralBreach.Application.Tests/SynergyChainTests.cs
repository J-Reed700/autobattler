using AstralBreach.Application.Commands;
using AstralBreach.Application.Services;
using AstralBreach.Application.Snapshots;
using AstralBreach.Domain.Battle;
using AstralBreach.Domain.Battle.Modes;
using AstralBreach.Domain.Events;
using AstralBreach.Domain.Primitives;
using AstralBreach.Domain.Spatial;
using AstralBreach.Infrastructure.Catalogs;

namespace AstralBreach.Application.Tests;

public sealed class SynergyChainTests
{
    [Fact]
    public void VaelisBulwarkHardlightLinkAndShieldReflectSynergyChainTriggersOnAbilityCast()
    {
        JsonContentCatalog catalog = TestHelpers.LoadRealCatalog();
        var deck = new List<CardDefId>
        {
            new("card_aegis_bulwark"),
            new("card_hardlight_link"),
            new("card_shield_reflect"),
            new("card_phase_step"),
            new("card_mana_relay")
        };

        // Use 60-tick pulses in Skirmish so Pulse 1 establishes frontline engagement before Bulwark's
        // first cast, and Pulse 2 attaches Shield Reflect while Vaelis stands adjacent to Bulwark.
        var factory = new BattleFactory(catalog);
        var session = factory.CreateBattle(new BattleSetupConfig(
            EncounterId: TestHelpers.SkirmishEncounterId,
            CommanderUnitId: TestHelpers.CommanderVaelisId,
            CommanderCurrentHp: 80,
            DeckCardIds: deck,
            Seed: 2026UL,
            Mode: BattleModeKind.TacticalClash,
            PulseDurationTicks: 60));

        // Pulse 1 Command Phase (3 Energy): deploy Aegis Bulwark (2) at (2,2), attach Hardlight Link (1),
        // and step Vaelis to (1,2).
        BattleSnapshot snap1 = session.GetSnapshot();
        CardSnapshot bulwarkCard = snap1.Hand.First(c => c.DefId == new CardDefId("card_aegis_bulwark"));
        CardSnapshot hardlightLinkCard = snap1.Hand.First(c => c.DefId == new CardDefId("card_hardlight_link"));

        HexCoord bulwarkDeployHex = HexCoord.FromOffset(2, 2);
        CommandResult deployResult = session.Execute(new PlayCardCommand(bulwarkCard.InstanceId, bulwarkDeployHex));
        Assert.True(deployResult.Succeeded);
        UnitId bulwarkId = deployResult.AffectedUnitId!.Value;

        Assert.True(session.Execute(new PlayCardCommand(hardlightLinkCard.InstanceId, bulwarkDeployHex)).Succeeded);
        Assert.True(session.Execute(new MoveCommanderCommand(HexCoord.FromOffset(1, 2))).Succeeded);

        Assert.True(session.Execute(new StartClashPulseCommand()).Succeeded);
        Assert.True(session.Execute(new AdvanceTicksCommand(60)).Succeeded);

        // Pulse 2 Command Phase (3 Energy): attach Shield Reflect (2) to Bulwark and Phase Step (1) Vaelis
        // adjacent to Bulwark if not already adjacent.
        BattleSnapshot snap2 = session.GetSnapshot();
        Assert.Equal(BattlePhase.Command, snap2.Phase);
        UnitSnapshot bulwarkAfterPulse1 = Assert.Single(snap2.Units, u => u.Id == bulwarkId);

        CardSnapshot shieldReflectCard = snap2.Hand.First(c => c.DefId == new CardDefId("card_shield_reflect"));
        Assert.True(
            session.Execute(new PlayCardCommand(shieldReflectCard.InstanceId, bulwarkAfterPulse1.Position)).Succeeded);

        UnitSnapshot vaelis = Assert.Single(snap2.Units, u => u.DefId == TestHelpers.CommanderVaelisId);
        if (vaelis.Position.DistanceTo(bulwarkAfterPulse1.Position) != 1)
        {
            List<UnitSnapshot> enemies = snap2.Units.Where(u => u.Faction == Faction.Enemy).ToList();
            HexCoord? openAdjacent = session.Battle.Grid
                .GetValidNeighbors(bulwarkAfterPulse1.Position)
                .Where(h => !session.Battle.Grid.IsOccupied(h))
                .OrderBy(h => enemies.Min(e => h.DistanceTo(e.Position)))
                .Cast<HexCoord?>()
                .FirstOrDefault();

            if (openAdjacent.HasValue)
            {
                CardSnapshot phaseStepCard = snap2.Hand.First(c => c.DefId == new CardDefId("card_phase_step"));
                Assert.True(session.Execute(new PlayCardCommand(phaseStepCard.InstanceId, openAdjacent.Value)).Succeeded);
            }
        }

        _ = session.DrainVisualEvents();

        bool chainObserved = false;
        for (int pulse = 0; pulse < 3 && !chainObserved; pulse++)
        {
            if (session.GetSnapshot().Phase == BattlePhase.Command)
            {
                Assert.True(session.Execute(new StartClashPulseCommand()).Succeeded);
            }

            for (int tick = 0; tick < 60; tick++)
            {
                session.Execute(new AdvanceTicksCommand(1));
                IReadOnlyList<IDomainEvent> tickEvents = session.DrainVisualEvents();

                bool castOccurred = tickEvents
                    .OfType<AbilityCastEvent>()
                    .Any(e =>
                        e.CasterId == bulwarkId &&
                        e.AbilityId == new AbilityDefId("ab_aegis_bastion"));

                if (castOccurred)
                {
                    // Base 15 Shield boosted by Aegis Tier 1 (+25%) => 19 Shield.
                    bool hardlightLinkTriggered = tickEvents
                        .OfType<ShieldGainedEvent>()
                        .Any(e => e.SourceId == bulwarkId && e.TargetId != bulwarkId && e.Amount == 19);

                    List<DamageDealtEvent> fluxSplashHits = tickEvents
                        .OfType<DamageDealtEvent>()
                        .Where(e =>
                            e.SourceId == bulwarkId &&
                            e.DamageType == DamageType.Flux &&
                            e.IsAbilityDamage &&
                            e.FinalAmount >= 10)
                        .ToList();

                    Assert.True(hardlightLinkTriggered, "Expected Hardlight Link to grant 19 Shield (15 + 25% Aegis T1) to an adjacent ally.");
                    Assert.True(
                        fluxSplashHits.Count >= 2,
                        $"Expected both Hardlight Bastion and Shield Reflect to deal Flux damage (observed {fluxSplashHits.Count} hits).");

                    chainObserved = true;
                    break;
                }

                if (session.GetSnapshot().Phase != BattlePhase.ClashPulse)
                {
                    break;
                }
            }
        }

        Assert.True(chainObserved, "Expected Aegis Bulwark to cast Hardlight Bastion with both augments attached.");
    }

    [Fact]
    public void StasisBoltAppliesTenStasisAndFreezesEnemyImmediately()
    {
        JsonContentCatalog catalog = TestHelpers.LoadRealCatalog();
        var deck = Enumerable.Repeat(new CardDefId("card_stasis_bolt"), 8).ToList();

        BattleSession session = TestHelpers.CreateVaelisSession(
            catalog,
            TestHelpers.SkirmishEncounterId,
            deckCardIds: deck);

        BattleSnapshot before = session.GetSnapshot();
        CardSnapshot stasisCard = before.Hand[0];
        UnitSnapshot targetEnemy = before.Units.First(u => u.Faction == Faction.Enemy);
        _ = session.DrainVisualEvents();

        int expectedDamage = 24 + (int)Math.Round(session.Battle.PlayerCommander.EffectiveFlux * 0.6);

        CommandResult result = session.Execute(new PlayCardCommand(stasisCard.InstanceId, targetEnemy.Position));
        Assert.True(result.Succeeded);
        Assert.Equal(targetEnemy.Id, result.AffectedUnitId);

        BattleSnapshot afterCast = session.GetSnapshot();
        UnitSnapshot frozenEnemy = Assert.Single(afterCast.Units, u => u.Id == targetEnemy.Id);
        Assert.True(frozenEnemy.IsFrozen);
        Assert.Equal(targetEnemy.CurrentHp - expectedDamage, frozenEnemy.CurrentHp);
        // Stasis Bolt now costs 1 Energy and cycles by drawing 1 card.
        Assert.Equal(before.Energy - 1.0, afterCast.Energy, precision: 6);
        Assert.Equal(before.Hand.Count, afterCast.Hand.Count);

        IReadOnlyList<IDomainEvent> events = session.DrainVisualEvents();
        StatusAppliedEvent statusEvent = Assert.Single(events.OfType<StatusAppliedEvent>());
        Assert.Equal(StatusType.Stasis, statusEvent.Status);
        Assert.Equal(10, statusEvent.StacksAdded);
        Assert.True(statusEvent.TriggeredFreeze);

        // Start Clash Pulse and advance 10 ticks: frozen enemy remains immobilized at its position.
        Assert.True(session.Execute(new StartClashPulseCommand()).Succeeded);
        Assert.True(session.Execute(new AdvanceTicksCommand(10)).Succeeded);

        UnitSnapshot afterTicks = Assert.Single(session.GetSnapshot().Units, u => u.Id == targetEnemy.Id);
        Assert.True(afterTicks.IsFrozen);
        Assert.Equal(targetEnemy.Position, afterTicks.Position);
    }

    [Fact]
    public void PhaseStepBlinksCommanderToAnyOpenHexOnBoard()
    {
        JsonContentCatalog catalog = TestHelpers.LoadRealCatalog();
        var deck = Enumerable.Repeat(new CardDefId("card_phase_step"), 6).ToList();

        BattleSession session = TestHelpers.CreateVaelisSession(
            catalog,
            TestHelpers.SkirmishEncounterId,
            deckCardIds: deck);

        BattleSnapshot before = session.GetSnapshot();
        CardSnapshot phaseStepCard = before.Hand[0];
        UnitSnapshot commanderBefore = Assert.Single(before.Units, u => u.DefId == TestHelpers.CommanderVaelisId);
        UnitSnapshot occupiedEnemy = before.Units.First(u => u.Faction == Faction.Enemy);

        // Cannot blink onto an occupied hex.
        Assert.False(session.Execute(new PlayCardCommand(phaseStepCard.InstanceId, occupiedEnemy.Position)).Succeeded);

        // Blink across the midline to an open hex outside starting zone.
        HexCoord destination = HexCoord.FromOffset(3, 2);
        Assert.True(commanderBefore.Position.DistanceTo(destination) > 1);

        _ = session.DrainVisualEvents();
        CommandResult result = session.Execute(new PlayCardCommand(phaseStepCard.InstanceId, destination));
        Assert.True(result.Succeeded);

        UnitSnapshot commanderAfter = Assert.Single(
            session.GetSnapshot().Units,
            u => u.DefId == TestHelpers.CommanderVaelisId);
        Assert.Equal(destination, commanderAfter.Position);

        UnitBlinkedEvent blinkEvent = Assert.Single(session.DrainVisualEvents().OfType<UnitBlinkedEvent>());
        Assert.Equal(commanderBefore.Id, blinkEvent.UnitId);
        Assert.Equal(commanderBefore.Position, blinkEvent.From);
        Assert.Equal(destination, blinkEvent.To);
    }

    [Fact]
    public void BossEncounterEndsInImmediateVictoryWhenObsidianWardenDiesWithMinionsRemaining()
    {
        JsonContentCatalog catalog = TestHelpers.LoadRealCatalog();
        var deck = new List<CardDefId>
        {
            new("card_aegis_bulwark"),
            new("card_aegis_bulwark"),
            new("card_hardlight_pylon"),
            new("card_flux_battery"),
            new("card_siphon_surge"),
            new("card_aegis_dome"),
            new("card_stasis_bolt"),
            new("card_orbital_lance"),
            new("card_orbital_lance"),
            new("card_orbital_lance")
        };

        BattleSession session = TestHelpers.CreateVaelisSession(
            catalog,
            TestHelpers.BossEncounterId,
            deckCardIds: deck,
            seed: 101UL,
            relicIds: [new("vanguard_core"), new("astral_capacitor"), new("void_reaper")]);

        var bossDefId = new UnitDefId("obsidian_warden");
        var bulwarkDefId = new UnitDefId("aegis_bulwark");
        var pylonDefId = new UnitDefId("hardlight_pylon");
        var batteryDefId = new UnitDefId("flux_battery");
        var siphonDefId = new CardDefId("card_siphon_surge");
        var domeDefId = new CardDefId("card_aegis_dome");
        var lanceDefId = new CardDefId("card_orbital_lance");
        var stasisDefId = new CardDefId("card_stasis_bolt");

        // Step Vaelis off row 2 immediately so Obsidian Warden's hex-line beam cannot snipe him through Bulwark.
        session.Execute(new MoveCommanderCommand(HexCoord.FromOffset(0, 1)));

        for (int pulse = 0; pulse < 12; pulse++)
        {
            BattleSnapshot snap = session.GetSnapshot();
            if (snap.Outcome != BattleOutcome.InProgress)
            {
                break;
            }

            if (snap.Phase == BattlePhase.Command)
            {
                // 1. Deploy/promote Bulwark so one guards Vaelis against Void Assassin and frontline holds.
                CardSnapshot? bulwarkCard = snap.Hand.FirstOrDefault(c => c.DeployUnitDefId == bulwarkDefId);
                if (bulwarkCard is not null && snap.Energy >= bulwarkCard.EffectiveCost)
                {
                    List<UnitSnapshot> bulwarks = snap.Units
                        .Where(u => u.Faction == Faction.Player && u.DefId == bulwarkDefId)
                        .ToList();
                    UnitSnapshot vaelisNow = snap.Units.First(u => u.DefId == TestHelpers.CommanderVaelisId);

                    if (bulwarks.Count == 0)
                    {
                        session.Execute(new PlayCardCommand(bulwarkCard.InstanceId, HexCoord.FromOffset(1, 2)));
                    }
                    else if (bulwarks.Count == 1)
                    {
                        HexCoord? guardHex = session.Battle.Grid.GetValidNeighbors(vaelisNow.Position)
                            .Where(h => !session.Battle.Grid.IsOccupied(h) && session.Battle.IsValidPlayerDeployHex(h))
                            .Cast<HexCoord?>()
                            .FirstOrDefault();
                        if (guardHex.HasValue)
                        {
                            session.Execute(new PlayCardCommand(bulwarkCard.InstanceId, guardHex.Value));
                        }
                        else
                        {
                            session.Execute(new PlayCardCommand(bulwarkCard.InstanceId, bulwarks[0].Position));
                        }
                    }
                    else
                    {
                        session.Execute(new PlayCardCommand(bulwarkCard.InstanceId, bulwarks[0].Position));
                    }
                }

                // 2. Deploy Pylon or Flux Battery adjacent to Vaelis.
                snap = session.GetSnapshot();
                CardSnapshot? supportCard = snap.Hand.FirstOrDefault(
                    c => c.DeployUnitDefId == pylonDefId || c.DeployUnitDefId == batteryDefId);
                if (supportCard is not null && snap.Energy >= supportCard.EffectiveCost)
                {
                    HexCoord vaelisPos = snap.Units.First(u => u.DefId == TestHelpers.CommanderVaelisId).Position;
                    HexCoord? openAdj = session.Battle.Grid.GetValidNeighbors(vaelisPos)
                        .Where(h => !session.Battle.Grid.IsOccupied(h) && session.Battle.IsValidPlayerDeployHex(h))
                        .Cast<HexCoord?>()
                        .FirstOrDefault();
                    if (openAdj.HasValue)
                    {
                        session.Execute(new PlayCardCommand(supportCard.InstanceId, openAdj.Value));
                    }
                }

                // 3. Shield Vaelis with Aegis Dome if hurt; siphon Boss mana if available.
                snap = session.GetSnapshot();
                UnitSnapshot vaelis = snap.Units.First(u => u.DefId == TestHelpers.CommanderVaelisId);
                if (vaelis.CurrentHp < 65)
                {
                    CardSnapshot? dome = snap.Hand.FirstOrDefault(c => c.DefId == domeDefId);
                    if (dome is not null && snap.Energy >= dome.EffectiveCost)
                    {
                        session.Execute(new PlayCardCommand(dome.InstanceId, vaelis.Position));
                    }
                }

                snap = session.GetSnapshot();
                UnitSnapshot? boss = snap.Units.FirstOrDefault(u => u.DefId == bossDefId);
                CardSnapshot? siphon = snap.Hand.FirstOrDefault(c => c.DefId == siphonDefId);
                if (boss is not null && siphon is not null && snap.Energy >= siphon.EffectiveCost)
                {
                    session.Execute(new PlayCardCommand(siphon.InstanceId, boss.Position));
                }

                // 4. Fire Orbital Lance / Stasis Bolt directly at Obsidian Warden.
                snap = session.GetSnapshot();
                boss = snap.Units.FirstOrDefault(u => u.DefId == bossDefId);
                CardSnapshot? lance = snap.Hand.FirstOrDefault(c => c.DefId == lanceDefId);
                if (boss is not null && lance is not null && snap.Energy >= lance.EffectiveCost)
                {
                    session.Execute(new PlayCardCommand(lance.InstanceId, boss.Position));
                }
                else
                {
                    CardSnapshot? stasis = snap.Hand.FirstOrDefault(c => c.DefId == stasisDefId);
                    if (boss is not null && stasis is not null && snap.Energy >= stasis.EffectiveCost)
                    {
                        session.Execute(new PlayCardCommand(stasis.InstanceId, boss.Position));
                    }
                }

                if (session.GetSnapshot().Outcome != BattleOutcome.InProgress)
                {
                    break;
                }

                Assert.True(session.Execute(new StartClashPulseCommand()).Succeeded);
            }

            for (int tick = 0; tick < BattleAggregate.DefaultPulseDurationTicks; tick++)
            {
                session.Execute(new AdvanceTicksCommand(1));
                if (session.GetSnapshot().Outcome != BattleOutcome.InProgress ||
                    session.GetSnapshot().Phase != BattlePhase.ClashPulse)
                {
                    break;
                }
            }
        }

        BattleSnapshot finalSnap = session.GetSnapshot();
        Assert.Equal(BattleOutcome.Victory, finalSnap.Outcome);
        Assert.Equal(BattlePhase.Ended, finalSnap.Phase);
        Assert.DoesNotContain(finalSnap.Units, u => u.DefId == bossDefId);
        Assert.Contains(finalSnap.Units, u => u.Faction == Faction.Enemy);
    }

    [Fact]
    public void FluxBatteryCapacitorSurgeFeedsManaToAdjacentAllies()
    {
        JsonContentCatalog catalog = TestHelpers.LoadRealCatalog();
        var deck = new List<CardDefId>
        {
            new("card_flux_battery"),
            new("card_railgunner"),
            new("card_aegis_bulwark"),
            new("card_bone_drone"),
            new("card_hardlight_pylon")
        };

        BattleSession session = TestHelpers.CreateVaelisSession(
            catalog,
            TestHelpers.SkirmishEncounterId,
            deckCardIds: deck,
            seed: 404UL);

        BattleSnapshot snap = session.GetSnapshot();
        CardSnapshot batteryCard = snap.Hand.First(c => c.DefId == new CardDefId("card_flux_battery"));
        CardSnapshot railCard = snap.Hand.First(c => c.DefId == new CardDefId("card_railgunner"));

        // Deploy Flux Battery at (2, 2) and Railgunner adjacent at (1, 2) so Railgunner stays adjacent as it advances.
        CommandResult batRes = session.Execute(new PlayCardCommand(batteryCard.InstanceId, HexCoord.FromOffset(2, 2)));
        CommandResult railRes = session.Execute(new PlayCardCommand(railCard.InstanceId, HexCoord.FromOffset(1, 2)));
        Assert.True(batRes.Succeeded);
        Assert.True(railRes.Succeeded);
        UnitId batteryId = batRes.AffectedUnitId!.Value;
        UnitId railId = railRes.AffectedUnitId!.Value;

        Assert.True(session.Execute(new StartClashPulseCommand()).Succeeded);
        _ = session.DrainVisualEvents();

        bool manaFedToRailgunner = false;
        for (int pulse = 0; pulse < 2 && !manaFedToRailgunner; pulse++)
        {
            if (session.GetSnapshot().Phase == BattlePhase.Command)
            {
                Assert.True(session.Execute(new StartClashPulseCommand()).Succeeded);
            }

            for (int tick = 0; tick < BattleAggregate.DefaultPulseDurationTicks; tick++)
            {
                session.Execute(new AdvanceTicksCommand(1));
                IReadOnlyList<IDomainEvent> events = session.DrainVisualEvents();
                if (events.OfType<ManaChangedEvent>().Any(e => e.SourceId == batteryId && e.TargetId == railId && e.Delta > 0))
                {
                    manaFedToRailgunner = true;
                    break;
                }

                if (session.GetSnapshot().Phase != BattlePhase.ClashPulse)
                {
                    break;
                }
            }
        }

        Assert.True(manaFedToRailgunner, "Expected Flux Battery's Capacitor Surge to feed Mana directly to adjacent Railgunner.");
    }
}
