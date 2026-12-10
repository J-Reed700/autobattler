using AstralBreach.Application.Commands;
using AstralBreach.Application.Services;
using AstralBreach.Application.Snapshots;
using AstralBreach.Domain.Battle;
using AstralBreach.Domain.Content.Effects.Actions;
using AstralBreach.Domain.Content.Effects.Amounts;
using AstralBreach.Domain.Events;
using AstralBreach.Domain.Primitives;
using AstralBreach.Infrastructure.Catalogs;
using AstralBreach.TestSupport;

namespace AstralBreach.Application.Tests;

public sealed class SynergyChainTests
{
    [Fact]
    public void VaelisBulwarkHardlightLinkAndShieldReflectSynergyChainTriggersOnAbilityCast()
    {
        // Use 60-tick pulses in Skirmish so Pulse 1 establishes frontline engagement before Bulwark's
        // first cast, and Pulse 2 attaches Shield Reflect while Vaelis stands adjacent to Bulwark.
        const int pulseTicks = 60;
        BattleDriver battle = StartHardlightBastionBattle(pulseTicks);

        UnitId bulwarkId = DeployBulwarkWithHardlightLinkAndStepVaelis(battle);
        battle.StartClashPulse();
        battle.Advance(pulseTicks);

        AttachShieldReflectAndKeepVaelisBesideBulwark(battle, bulwarkId);
        _ = battle.DrainVisualEvents();

        IReadOnlyList<IDomainEvent>? castTick = battle.AdvanceClashUntilEvents(
            maxPulses: 3,
            pulseTicks,
            events => events.OfType<AbilityCastEvent>().Any(e => e.CasterId == bulwarkId && e.AbilityId == new AbilityDefId("ab_aegis_bastion")));

        Assert.True(castTick is not null, "Expected Aegis Bulwark to cast Hardlight Bastion with both augments attached.");

        // Base 15 Shield boosted by Aegis Tier 1 (+25%) => 19 Shield.
        bool hardlightLinkTriggered = castTick
            .OfType<ShieldGainedEvent>()
            .Any(e => e.SourceId == bulwarkId && e.TargetId != bulwarkId && e.Amount == 19);

        Assert.True(hardlightLinkTriggered, "Expected Hardlight Link to grant 19 Shield (15 + 25% Aegis T1) to an adjacent ally.");
        AssertBastionShockwaveAndShieldReflectBothHit(castTick, bulwarkId);
    }

    /// <summary>Hardlight Bastion's own Flux shockwave hits adjacent enemies, and Shield Reflect's Flux proc lands on each of them too.</summary>
    private static void AssertBastionShockwaveAndShieldReflectBothHit(IReadOnlyList<IDomainEvent> castTick, UnitId bulwarkId)
    {
        int shieldReflectDamage = ShippedContent.Catalog
            .GetAugment(new AugmentDefId("aug_shield_reflect"))
            .Reaction!.Effects.SelectMany(step => step.Flatten())
            .OfType<DamageAction>()
            .Select(a => a.Amount)
            .OfType<FluxScaledAmount>()
            .Single()
            .Base;
        List<DamageDealtEvent> fluxSplashHits = castTick
            .OfType<DamageDealtEvent>()
            .Where(e =>
                e.SourceId == bulwarkId &&
                e.Damage.DamageType == DamageType.Flux &&
                e.Damage.IsAbilityDamage &&
                e.Damage.FinalAmount >= shieldReflectDamage)
            .ToList();

        Assert.True(
            fluxSplashHits.Count >= 2,
            $"Expected both Hardlight Bastion and Shield Reflect to deal Flux damage (observed {fluxSplashHits.Count} hits).");

        // Every surviving adjacent enemy receives both Hardlight Bastion's Flux shockwave and Shield Reflect's Flux
        // proc (a critical Shield Reflect hit can finish off a low-HP foe before the shockwave lands).
        Dictionary<UnitId, int> hitsByTarget = fluxSplashHits
            .GroupBy(e => e.TargetId)
            .ToDictionary(g => g.Key, g => g.Count());
        Assert.NotEmpty(hitsByTarget);
        Assert.Contains(fluxSplashHits, e => e.Damage.FinalAmount == shieldReflectDamage);
        Assert.Contains(hitsByTarget, pair => pair.Value >= 2);
    }

    private static BattleDriver StartHardlightBastionBattle(int pulseDurationTicks)
    {
        var deck = new List<CardDefId>
        {
            new("card_aegis_bulwark"),
            new("card_hardlight_link"),
            new("card_shield_reflect"),
            new("card_phase_step"),
            new("card_mana_relay")
        };

        var factory = new BattleFactory(ShippedContent.Catalog);
        return new BattleDriver(factory.CreateBattle(
            TestHelpers.StandardSetup(TestHelpers.SkirmishEncounterId, TestHelpers.CommanderVaelisId, commanderHp: 80, deck, seed: 2026UL)
                with { PulseDurationTicks = pulseDurationTicks }));
    }

    /// <summary>
    /// Pulse 1 Command Phase (3 Energy): deploys Aegis Bulwark (2) at (2,2), attaches Hardlight Link (1) to it and
    /// steps Vaelis to (1,2). Returns the Bulwark's id.
    /// </summary>
    private static UnitId DeployBulwarkWithHardlightLinkAndStepVaelis(BattleDriver battle)
    {
        BattleSnapshot opening = battle.Snapshot();
        CardSnapshot bulwarkCard = BattleSnapshotLookup.HandCard(opening, new CardDefId("card_aegis_bulwark"));
        CardSnapshot hardlightLinkCard = BattleSnapshotLookup.HandCard(opening, new CardDefId("card_hardlight_link"));

        HexCoord bulwarkDeployHex = HexCoord.FromOffset(2, 2);
        UnitId bulwarkId = battle.PlayForUnit(bulwarkCard, bulwarkDeployHex);

        battle.PlayAndAssertSucceeded(hardlightLinkCard, bulwarkDeployHex);
        Assert.True(battle.MoveCommander(HexCoord.FromOffset(1, 2)).Succeeded);
        return bulwarkId;
    }

    /// <summary>
    /// Pulse 2 Command Phase (3 Energy): attaches Shield Reflect (1) to Bulwark and Phase Steps (1) Vaelis next to
    /// Bulwark, which he is not beside yet.
    /// </summary>
    private static void AttachShieldReflectAndKeepVaelisBesideBulwark(BattleDriver battle, UnitId bulwarkId)
    {
        BattleSnapshot snap = battle.Snapshot();
        Assert.Equal(BattlePhase.Command, snap.Flow.Phase);
        UnitSnapshot bulwark = BattleSnapshotLookup.Unit(snap, bulwarkId);

        CardSnapshot shieldReflectCard = BattleSnapshotLookup.HandCard(snap, new CardDefId("card_shield_reflect"));
        battle.PlayAndAssertSucceeded(shieldReflectCard, bulwark.Position);

        Assert.NotEqual(1, BattleSnapshotLookup.PlayerCommander(snap).Position.DistanceTo(bulwark.Position));

        HexCoord? openAdjacent = OpenHexBesideTowardEnemies(battle.Session, snap, bulwark.Position);
        Assert.NotNull(openAdjacent);
        battle.PlayAndAssertSucceeded(BattleSnapshotLookup.HandCard(snap, new CardDefId("card_phase_step")), openAdjacent.Value);
    }

    /// <summary>The unoccupied in-bounds hex beside <paramref name="center"/> that is closest to any enemy.</summary>
    private static HexCoord? OpenHexBesideTowardEnemies(BattleSession session, BattleSnapshot snap, HexCoord center)
    {
        List<UnitSnapshot> enemies = snap.Battlefield.Units.Where(u => u.Faction == Faction.Enemy).ToList();
        return center.GetNeighbors()
            .Where(session.Board.IsInBounds)
            .Where(h => snap.Battlefield.UnitAt(h) is null)
            .OrderBy(h => enemies.Min(e => h.DistanceTo(e.Position)))
            .Cast<HexCoord?>()
            .FirstOrDefault();
    }

    [Fact]
    public void StasisBoltAppliesTenStasisAndFreezesEnemyImmediately()
    {
        JsonContentCatalog catalog = ShippedContent.Catalog;
        var deck = Enumerable.Repeat(new CardDefId("card_stasis_bolt"), 8).ToList();

        BattleSession session = TestHelpers.CreateBattle(
            catalog,
            TestHelpers.VaelisSetup(TestHelpers.SkirmishEncounterId).WithDeck(deck));

        BattleSnapshot before = session.GetSnapshot();
        CardSnapshot stasisCard = before.Deck.Hand[0];
        UnitSnapshot targetEnemy = before.Battlefield.Units.First(u => u.Faction == Faction.Enemy);
        _ = session.DrainVisualEvents();
        int expectedDamage = ExpectedStasisBoltDamage(catalog, before);

        CommandResult result = session.Execute(new PlayCardCommand(stasisCard.InstanceId, targetEnemy.Position));
        Assert.True(result.Succeeded);
        Assert.Equal(targetEnemy.Id, result.AffectedUnitId);

        BattleSnapshot afterCast = session.GetSnapshot();
        UnitSnapshot frozenEnemy = Assert.Single(afterCast.Battlefield.Units, u => u.Id == targetEnemy.Id);
        Assert.True(frozenEnemy.Condition.IsFrozen);
        Assert.Equal(targetEnemy.Condition.CurrentHp - expectedDamage, frozenEnemy.Condition.CurrentHp);
        // Stasis Bolt now costs 1 Energy and cycles by drawing 1 card.
        Assert.Equal(before.Resources.Energy - 1.0, afterCast.Resources.Energy, precision: 6);
        Assert.Equal(before.Deck.Hand.Count, afterCast.Deck.Hand.Count);

        IReadOnlyList<IDomainEvent> events = session.DrainVisualEvents();
        StatusAppliedEvent statusEvent = Assert.Single(events.OfType<StatusAppliedEvent>());
        Assert.Equal(StatusType.Stasis, statusEvent.Status);
        Assert.Equal(10, statusEvent.StacksAdded);
        Assert.True(statusEvent.TriggeredFreeze);

        // Start Clash Pulse and advance 10 ticks: frozen enemy remains immobilized at its position.
        Assert.True(session.Execute(new StartClashPulseCommand()).Succeeded);
        Assert.True(session.Execute(new AdvanceTicksCommand(10)).Succeeded);

        UnitSnapshot afterTicks = Assert.Single(session.GetSnapshot().Battlefield.Units, u => u.Id == targetEnemy.Id);
        Assert.True(afterTicks.Condition.IsFrozen);
        Assert.Equal(targetEnemy.Position, afterTicks.Position);
    }

    private static int ExpectedStasisBoltDamage(JsonContentCatalog catalog, BattleSnapshot before)
    {
        FluxScaledAmount damageAmount = catalog.GetCard(new CardDefId("card_stasis_bolt"))
            .Play.OrderEffectParts().OfType<DamageAction>().Select(a => a.Amount).OfType<FluxScaledAmount>().Single();
        int commanderFlux = before.Battlefield.Units.Single(u => u.Profile.UnitClass == UnitClass.Commander).Stats.Flux;
        return damageAmount.Base + (int)Math.Round(commanderFlux * damageAmount.FluxRatio);
    }

    [Fact]
    public void PhaseStepBlinksCommanderToAnyOpenHexOnBoard()
    {
        JsonContentCatalog catalog = ShippedContent.Catalog;
        var deck = Enumerable.Repeat(new CardDefId("card_phase_step"), 6).ToList();

        BattleSession session = TestHelpers.CreateBattle(
            catalog,
            TestHelpers.VaelisSetup(TestHelpers.SkirmishEncounterId).WithDeck(deck));

        BattleSnapshot before = session.GetSnapshot();
        CardSnapshot phaseStepCard = before.Deck.Hand[0];
        UnitSnapshot commanderBefore = Assert.Single(before.Battlefield.Units, u => u.Profile.DefId == TestHelpers.CommanderVaelisId);
        UnitSnapshot occupiedEnemy = before.Battlefield.Units.First(u => u.Faction == Faction.Enemy);

        // Cannot blink onto an occupied hex.
        Assert.False(session.Execute(new PlayCardCommand(phaseStepCard.InstanceId, occupiedEnemy.Position)).Succeeded);

        // Blink across the midline to an open hex outside starting zone.
        HexCoord destination = HexCoord.FromOffset(3, 2);
        Assert.True(commanderBefore.Position.DistanceTo(destination) > 1);

        _ = session.DrainVisualEvents();
        CommandResult result = session.Execute(new PlayCardCommand(phaseStepCard.InstanceId, destination));
        Assert.True(result.Succeeded);

        UnitSnapshot commanderAfter = Assert.Single(
            session.GetSnapshot().Battlefield.Units,
            u => u.Profile.DefId == TestHelpers.CommanderVaelisId);
        Assert.Equal(destination, commanderAfter.Position);

        UnitBlinkedEvent blinkEvent = Assert.Single(session.DrainVisualEvents().OfType<UnitBlinkedEvent>());
        Assert.Equal(commanderBefore.Id, blinkEvent.UnitId);
        Assert.Equal(commanderBefore.Position, blinkEvent.From);
        Assert.Equal(destination, blinkEvent.To);
    }

    [Fact]
    public void BossEncounterEndsInImmediateVictoryWhenObsidianWardenDiesWithMinionsRemaining()
    {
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

        BattleSession session = TestHelpers.CreateBattle(
            ShippedContent.Catalog,
            TestHelpers.VaelisSetup(TestHelpers.BossEncounterId).WithDeck(deck)
                with { Seed = 101UL, RelicIds = [new("vanguard_core"), new("astral_capacitor"), new("void_reaper")] });

        var assault = new ObsidianWardenAssault(new BattleDriver(session));
        assault.Fight(maxPulses: 12);

        BattleSnapshot finalSnap = session.GetSnapshot();
        Assert.Equal(BattleOutcome.Victory, finalSnap.Flow.Outcome);
        Assert.Equal(BattlePhase.Ended, finalSnap.Flow.Phase);
        Assert.DoesNotContain(finalSnap.Battlefield.Units, u => u.Profile.DefId == assault.BossDefId);
        Assert.Contains(finalSnap.Battlefield.Units, u => u.Faction == Faction.Enemy);
    }

    [Fact]
    public void FluxBatteryCapacitorSurgeFeedsManaToAdjacentAllies()
    {
        var deck = new List<CardDefId>
        {
            new("card_flux_battery"),
            new("card_railgunner"),
            new("card_aegis_bulwark"),
            new("card_bone_drone"),
            new("card_hardlight_pylon")
        };

        var battle = new BattleDriver(TestHelpers.CreateBattle(
            ShippedContent.Catalog,
            TestHelpers.VaelisSetup(TestHelpers.SkirmishEncounterId).WithDeck(deck) with { Seed = 404UL }));

        BattleSnapshot snap = battle.Snapshot();
        CardSnapshot batteryCard = BattleSnapshotLookup.HandCard(snap, new CardDefId("card_flux_battery"));
        CardSnapshot railCard = BattleSnapshotLookup.HandCard(snap, new CardDefId("card_railgunner"));

        // Deploy Flux Battery at (2, 2) and Railgunner adjacent at (1, 2) so Railgunner stays adjacent as it advances.
        CommandResult batRes = battle.Play(batteryCard, HexCoord.FromOffset(2, 2));
        CommandResult railRes = battle.Play(railCard, HexCoord.FromOffset(1, 2));
        Assert.True(batRes.Succeeded);
        Assert.True(railRes.Succeeded);
        UnitId batteryId = batRes.AffectedUnitId!.Value;
        UnitId railId = railRes.AffectedUnitId!.Value;

        battle.StartClashPulse();
        _ = battle.DrainVisualEvents();

        IReadOnlyList<IDomainEvent>? feedTick = battle.AdvanceClashUntilEvents(
            maxPulses: 2,
            BattleAggregate.DefaultPulseDurationTicks,
            events => events.OfType<ManaChangedEvent>().Any(e => e.SourceId == batteryId && e.TargetId == railId && e.Delta > 0));

        Assert.True(feedTick is not null, "Expected Flux Battery's Capacitor Surge to feed Mana directly to adjacent Railgunner.");
    }
}
