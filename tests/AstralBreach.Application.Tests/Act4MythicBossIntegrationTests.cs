using System.Collections.Immutable;
using AstralBreach.Domain.Battle;
using AstralBreach.Domain.Battle.Setup;
using AstralBreach.Domain.Combat.Abilities;
using AstralBreach.Domain.Combat.Entities;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Deck;
using AstralBreach.Domain.Events;
using AstralBreach.Domain.Primitives;
using AstralBreach.Domain.Spatial;
using AstralBreach.Infrastructure.Catalogs;
using AstralBreach.TestSupport;

namespace AstralBreach.Application.Tests;

/// <summary>
/// End-to-end integration tests for all three Act 4 Colossal Mythic Boss encounters on Colossal9x7, verifying each
/// boss's signature linked raid mechanic directly against shipped JSON content.
/// </summary>
public sealed class Act4MythicBossIntegrationTests
{
    private readonly JsonContentCatalog _catalog = ShippedContent.Catalog;

    [Fact]
    public void SolMawClutchEggHatchesAfterTwoPulsesViaNonKillDespawnWithoutKillEnergy()
    {
        BattleAggregate battle = OpenMythicBossBattle("enc_act4_boss_sol_maw", out List<IDomainEvent> events, withKillEnergyRelic: true);
        Unit solMaw = Assert.Single(battle.GetAliveUnits(Faction.Enemy), static u => u.IsBoss);
        Assert.Equal(BattlefieldLayouts.ColossalColumns, battle.Grid.Columns);
        Assert.Equal(BattlefieldLayouts.ColossalRows, battle.Grid.Rows);
        Assert.Equal(4, battle.Grid.OccupiedHexesOf(solMaw.Id).Length);

        battle.BeginClashPulse(BattleAggregate.DefaultPulseDurationTicks);
        DealToHpRatio(battle, solMaw, 0.65);

        List<Unit> eggs = battle.GetAliveUnits(Faction.Enemy)
            .Where(static u => u.Definition.Id == new UnitDefId("mythic_clutch_egg"))
            .ToList();
        // Phase 2 summons 2 Clutch Eggs and surges Wave 2 (which brings 1 additional Clutch Egg).
        Assert.Equal(3, eggs.Count);
        int whelpsBefore = CountAlive(battle, "mythic_ember_whelp");
        events.Clear();

        // Pulse 1 after spawn: egg countdown 1/2 (still alive, no hatch yet).
        battle.EndClashPulse();
        battle.BeginClashPulse(BattleAggregate.DefaultPulseDurationTicks);
        Assert.All(eggs, static egg => Assert.True(egg.IsAlive));
        Assert.Equal(whelpsBefore, CountAlive(battle, "mythic_ember_whelp"));

        // Pulse 2 after spawn: all 3 eggs cleanly despawn without UnitDiedEvent or kill bounty, hatching 6 whelps total.
        battle.EndClashPulse();
        battle.BeginClashPulse(BattleAggregate.DefaultPulseDurationTicks);
        Assert.All(eggs, static egg => Assert.True(egg.IsDespawned && !egg.IsAlive));
        Assert.DoesNotContain(events.OfType<UnitDiedEvent>(), e => eggs.Any(egg => egg.Id == e.UnitId));
        Assert.Equal(3, events.OfType<UnitDespawnedEvent>().Count(e => eggs.Any(egg => egg.Id == e.UnitId)));
        Assert.Equal(0, battle.BankedEnergyForNextPhase);
        Assert.Equal(whelpsBefore + 6, CountAlive(battle, "mythic_ember_whelp"));
    }

    [Fact]
    public void KillingMalakorRitualAcolyteShattersPhylacteryWardShield()
    {
        BattleAggregate battle = OpenMythicBossBattle("enc_act4_boss_malakor", out List<IDomainEvent> events);
        Unit malakor = Assert.Single(battle.GetAliveUnits(Faction.Enemy), static u => u.IsBoss);
        Assert.Equal(4, battle.Grid.OccupiedHexesOf(malakor.Id).Length);

        battle.BeginClashPulse(BattleAggregate.DefaultPulseDurationTicks);
        DealToHpRatio(battle, malakor, 0.65);
        battle.EventBus.Flush();

        Assert.True(malakor.Shield >= 240);
        Unit acolyte = battle.GetAliveUnits(Faction.Enemy)
            .First(static u => u.Definition.Id == new UnitDefId("mythic_ritual_acolyte"));
        events.Clear();

        battle.DealDamage(battle.PlayerCommanderId, acolyte.Id, acolyte.CurrentHp + acolyte.Shield + 50, DamageType.True, DamageOrigin.Ability);
        battle.EventBus.Flush();

        Assert.False(acolyte.IsAlive);
        // Innate Phylactery Fracture strips the 240 Ward to 0 before Doctrine-priority Martyr's Wake grants post-shatter shield.
        int postShatterShield = events.OfType<ShieldGainedEvent>()
            .Where(e => e.TargetId == malakor.Id)
            .Sum(static e => e.Amount);
        Assert.Equal(postShatterShield, malakor.Shield);
        Assert.True(malakor.Shield < 240);
    }

    [Fact]
    public void CharybdisTendrilDeathDealsTrueFeedbackAndDrainsManaAndPhaseThreeRelocatesCleanly()
    {
        BattleAggregate battle = OpenMythicBossBattle("enc_act4_boss_charybdis", out List<IDomainEvent> events);
        Unit charybdis = Assert.Single(battle.GetAliveUnits(Faction.Enemy), static u => u.IsBoss);
        HexCoord initialAnchor = battle.Grid.GetUnitPosition(charybdis.Id)!.Value;
        Assert.Equal(HexCoord.FromOffset(6, 3), initialAnchor);
        Assert.Equal(4, battle.Grid.OccupiedHexesOf(charybdis.Id).Length);

        // Give Charybdis mana and kill the opening Abyssal Tendril -> 85 True damage & -25 Mana feedback.
        battle.BeginClashPulse(BattleAggregate.DefaultPulseDurationTicks);
        battle.GrantMana(sourceId: null, charybdis.Id, 60);
        int hpBefore = charybdis.CurrentHp;
        double manaBefore = charybdis.Mana;
        Unit tendril = battle.GetAliveUnits(Faction.Enemy)
            .First(static u => u.Definition.Id == new UnitDefId("mythic_abyssal_tendril"));
        events.Clear();

        battle.DealDamage(battle.PlayerCommanderId, tendril.Id, tendril.CurrentHp + tendril.Shield + 50, DamageType.True, DamageOrigin.Ability);
        battle.EventBus.Flush();

        Assert.False(tendril.IsAlive);
        Assert.Equal(hpBefore - 85, charybdis.CurrentHp);
        Assert.Contains(events.OfType<ManaChangedEvent>(), e => e.TargetId == charybdis.Id && e.Delta == -25);
        Assert.True(charybdis.Mana < manaBefore);

        // Push Charybdis below 35% to trigger Phase 3 (Abyssal Submerge) relocation toward densest enemy row.
        DeployPlayerUnitsInRow(battle, row: 0, columns: [1, 2, 3]);
        DealToHpRatio(battle, charybdis, 0.30);
        battle.EventBus.Flush();

        HexCoord relocatedAnchor = battle.Grid.GetUnitPosition(charybdis.Id)!.Value;
        Assert.NotEqual(initialAnchor, relocatedAnchor);
        Assert.Contains(events.OfType<UnitBlinkedEvent>(), e => e.UnitId == charybdis.Id && e.To == relocatedAnchor);
        AssertNoOverlappingFootprints(battle);
    }

    private BattleAggregate OpenMythicBossBattle(
        string encounterId,
        out List<IDomainEvent> recorded,
        bool withKillEnergyRelic = false)
    {
        EncounterDefinition encounter = _catalog.GetEncounter(new EncounterDefId(encounterId));
        CommanderDefinition commander = _catalog.Commanders.Values.First();
        var rng = new DeterministicRng(42UL);
        var bus = new SynchronousDomainEventBus();
        var events = new List<IDomainEvent>();
        bus.RegisterListener(new EventCollector(events));

        IReadOnlyList<RelicDefinition> relics = withKillEnergyRelic
            ? [FirstKillBountyRelic()]
            : [];
        DoctrineDefinition? doctrine = encounter.DoctrineId is { } docId
            ? _catalog.Doctrines[docId]
            : null;

        var battle = new BattleAggregate(
            new BattleServices(
                new BattlefieldGrid(encounter.BoardLayout),
                new DeckAggregate([], rng),
                bus,
                rng,
                new EffectExecutor(),
                []),
            new BattleSetup(
                encounter,
                new BattleSector(4, 2, BreachDepth: 0, SectorModifier.None),
                new BattleCommander(_catalog.GetUnit(commander.UnitDefId), 200, 200, []),
                relics,
                _catalog.Units,
                _catalog.Augments,
                doctrine));

        recorded = events;
        return battle;
    }

    private void DeployPlayerUnitsInRow(BattleAggregate battle, int row, int[] columns)
    {
        UnitDefinition trooper = _catalog.GetUnit(new UnitDefId("breach_trooper"));
        foreach (int col in columns)
        {
            HexCoord hex = HexCoord.FromOffset(col, row);
            if (!battle.Grid.IsOccupied(hex))
            {
                battle.TrySummonUnitNear(trooper.Id, Faction.Player, hex);
            }
        }
    }

    private static void DealToHpRatio(BattleAggregate battle, Unit boss, double targetRatio)
    {
        int targetHp = (int)Math.Floor(boss.Stats.MaxHp * targetRatio);
        int damage = boss.CurrentHp + boss.Shield - targetHp;
        if (damage > 0)
        {
            battle.DealDamage(battle.PlayerCommanderId, boss.Id, damage, DamageType.True, DamageOrigin.Ability);
        }
    }

    private static int CountAlive(BattleAggregate battle, string unitDefId) =>
        battle.GetAliveUnits(Faction.Enemy).Count(u => u.Definition.Id == new UnitDefId(unitDefId));

    private static void AssertNoOverlappingFootprints(BattleAggregate battle)
    {
        var seen = new HashSet<HexCoord>();
        foreach (Unit unit in battle.GetAliveUnits())
        {
            ImmutableArray<HexCoord> occupied = battle.Grid.OccupiedHexesOf(unit.Id);
            Assert.Equal(UnitFootprints.HexCount(unit.Definition.Profile.Footprint), occupied.Length);
            foreach (HexCoord hex in occupied)
            {
                Assert.True(seen.Add(hex), $"Hex {hex} is occupied by more than one living unit.");
                Assert.Equal(unit.Id, battle.Grid.GetOccupant(hex));
            }
        }
    }

    private static RelicDefinition FirstKillBountyRelic() => new(
        new RelicDefId("zz_first_kill_bounty"),
        "Bounty",
        "Banks 2 energy on first kill.",
        FactionTag.Neutral,
        Trigger: null,
        Rarity: RelicRarity.Common,
        Modifiers: new RelicPassiveModifiers(Command: new RelicCommandModifiers(FirstKillEnergyBankPerPulse: 2)));

    private sealed class EventCollector(List<IDomainEvent> events) : IDomainEventListener
    {
        public TriggerPriority Priority => TriggerPriority.Global;
        public bool IsActive => true;
        public void OnEvent(IDomainEvent domainEvent) => events.Add(domainEvent);
    }
}
