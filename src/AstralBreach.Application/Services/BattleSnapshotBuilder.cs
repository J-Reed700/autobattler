using System.Collections.Frozen;
using AstralBreach.Application.Snapshots;
using AstralBreach.Domain.Battle;
using AstralBreach.Domain.Battle.Damage;
using AstralBreach.Domain.Battle.Modes;
using AstralBreach.Domain.Combat.Entities;
using AstralBreach.Domain.Combat.Policies;
using AstralBreach.Domain.Combat.Traits;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Content.Traits;
using AstralBreach.Domain.Deck;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Application.Services;

/// <summary>
/// Projects the live battle into the immutable <see cref="BattleSnapshot"/> that clients render and tools
/// read. A pure query: it reads the aggregate and never changes it.
/// </summary>
internal sealed class BattleSnapshotBuilder
{
    // An enemy this close to a full mana bar is flagged as about to cast its ability.
    private const double AbilityImminentManaFraction = 0.70;

    private readonly BattleAggregate _battle;
    private readonly ITargetingPolicy _targeting;
    private readonly IReadOnlyDictionary<UnitDefId, UnitDefinition> _unitCatalog;
    private readonly IReadOnlyDictionary<AugmentDefId, TriggerDefinition> _augmentCatalog;
    private readonly string _playerSwarmSummonName;
    private readonly string _enemySwarmSummonName;

    public BattleSnapshotBuilder(
        BattleAggregate battle,
        ITargetingPolicy targeting,
        IReadOnlyDictionary<UnitDefId, UnitDefinition> unitCatalog,
        IReadOnlyDictionary<AugmentDefId, TriggerDefinition> augmentCatalog)
    {
        _battle = battle ?? throw new ArgumentNullException(nameof(battle));
        _targeting = targeting ?? throw new ArgumentNullException(nameof(targeting));
        _unitCatalog = unitCatalog ?? throw new ArgumentNullException(nameof(unitCatalog));
        _augmentCatalog = augmentCatalog ?? throw new ArgumentNullException(nameof(augmentCatalog));
        _playerSwarmSummonName = SwarmSummonUnits.Of(_unitCatalog.Values, Faction.Player).Name;
        _enemySwarmSummonName = SwarmSummonUnits.Of(_unitCatalog.Values, Faction.Enemy).Name;
    }

    /// <summary>The battle as it stands, fought in <paramref name="mode"/>.</summary>
    public BattleSnapshot Build(IBattleModeController mode) =>
        new(
            Flow: new BattleFlowSnapshot(
                Mode: mode.ModeKind,
                Phase: _battle.Phase,
                Outcome: _battle.Outcome,
                CurrentTick: _battle.CurrentTick,
                Pulse: new BattlePulseSnapshot(
                    Number: _battle.PulseNumber,
                    TicksRemaining: _battle.PulseTicksRemaining,
                    CanStart: mode.CanStartClashPulse(_battle)),
                Polarity: _battle.Polarity,
                CanPlayCards: mode.CanPlayCards(_battle)),
            Resources: new PlayerResourcesSnapshot(
                Energy: _battle.Energy,
                WholeEnergy: EnergyAffordability.WholeEnergy(_battle.Energy),
                MaxEnergy: _battle.MaxEnergy,
                BankedEnergy: _battle.BankedEnergyForNextPhase,
                PreserveUnspentEnergy: _battle.PreserveUnspentEnergy,
                Stars: _battle.Stars,
                Conduit: _battle.Conduit),
            Commander: new CommanderStatusSnapshot(
                UnitId: _battle.PlayerCommanderId,
                CurrentHp: _battle.PlayerCommander.CurrentHp,
                MaxHp: _battle.PlayerCommander.Stats.MaxHp,
                StepAvailable: _battle.CommanderStepAvailable),
            Deck: BuildDeck(),
            Battlefield: BuildBattlefield(),
            Forecast: new EnemyForecastSnapshot(
                EnemyIntents: BuildEnemyIntents(),
                UpcomingBreaches: BuildUpcomingBreaches(),
                TotalWaves: _battle.TotalWaves,
                CurrentWave: _battle.CurrentWave,
                NextWavePulse: _battle.NextWavePulse,
                NextWaveCount: _battle.NextWaveCount),
            Encounter: BuildEncounter());

    private BattlefieldSnapshot BuildBattlefield() =>
        new(
            Units: _battle.GetAliveUnits().OrderBy(u => u.Id).Select(BuildUnit).ToList(),
            ActiveTraits: BuildActiveTraits(Faction.Player),
            EnemyActiveTraits: BuildActiveTraits(Faction.Enemy));

    private EncounterSnapshot BuildEncounter() =>
        new(
            Name: _battle.Encounter.Name,
            Tier: _battle.Encounter.Tier,
            IsBoss: _battle.Encounter.IsBoss,
            Sector: SectorModifierRules.For(_battle.SectorModifier),
            EnemyHpBonusPercent: (int)Math.Round((_battle.SectorScaling.EnemyStats.HpMultiplier - 1.0) * 100.0),
            EnemyDamageBonusPercent: (int)Math.Round((_battle.SectorScaling.EnemyStats.DamageMultiplier - 1.0) * 100.0),
            Doctrine: BuildDoctrine());

    private DeckSnapshot BuildDeck() =>
        new(
            Hand: _battle.Deck.Hand.Select(BuildCard).ToList(),
            DrawPileCount: _battle.Deck.DrawPile.Count,
            DiscardPileCount: _battle.Deck.DiscardPile.Count,
            DeployedPileCount: _battle.Deck.DeployedPile.Count,
            FracturedPileCount: _battle.Deck.FracturedPile.Count,
            ExhaustedPileCount: _battle.Deck.ExhaustedPile.Count);

    private UnitSnapshot BuildUnit(Unit u) =>
        new(
            Id: u.Id,
            Faction: u.Faction,
            Position: PositionOf(u),
            Profile: new UnitProfileSnapshot(
                DefId: u.Definition.Id,
                Name: u.Definition.Name,
                UnitClass: u.Definition.Profile.UnitClass,
                Behavior: new UnitBehaviorSnapshot(u.MovementArchetype, u.TargetingPriority),
                Traits: u.Definition.Profile.Traits,
                IsLegendaryHero: u.IsLegendaryHero,
                Footprint: _battle.Grid.FootprintOf(u.Id)),
            Condition: new UnitConditionSnapshot(
                CurrentHp: u.CurrentHp,
                Shield: u.Shield,
                Mana: u.Mana,
                IsFrozen: u.Statuses.IsFrozen,
                Statuses: u.Statuses.AllStacks.ToFrozenDictionary(),
                CanReposition: _battle.CanRepositionUnit(u.Id),
                BossPhase: BuildBossPhase(u)),
            Stats: BuildStats(u),
            Loadout: BuildLoadout(u));

    private static UnitStatsSnapshot BuildStats(Unit u) =>
        new(
            MaxHp: u.Stats.MaxHp,
            MaxMana: u.Stats.Mana.Max,
            Attack: u.Stats.Offense.Attack,
            Flux: u.Stats.Offense.Flux,
            Armor: u.Stats.Armor,
            ThornsDamage: u.ThornsDamage,
            Strike: new UnitStrikeSnapshot(Range: u.Stats.Range, Haste: u.Stats.Offense.Haste));

    private static UnitLoadoutSnapshot BuildLoadout(Unit u)
    {
        UnitStats baseline = u.TierBaseline;
        return new UnitLoadoutSnapshot(
            Tier: u.Tier,
            UnlockedTierBonuses: u.UnlockedTierBonuses,
            TierBaseline: new UnitTierBaselineSnapshot(
                Attack: baseline.Offense.Attack,
                Flux: baseline.Offense.Flux,
                Armor: baseline.Armor,
                Range: baseline.Range,
                Haste: baseline.Offense.Haste),
            AttachedAugments: u.AttachedAugments.Select(a => a.Id).ToList(),
            EquippedItemIds: u.EquippedItems.Select(i => i.Id).ToList());
    }

    private static BossPhaseSnapshot? BuildBossPhase(Unit u)
    {
        IReadOnlyList<BossPhaseDefinition> phases = u.Definition.Kit.Phases;
        if (phases.Count == 0)
        {
            return null;
        }

        BossPhaseDefinition? next = u.NextPhase;
        return new BossPhaseSnapshot(
            PhaseNumber: u.ActivePhaseIndex + 1,
            TotalPhases: phases.Count + 1,
            ActivePhaseName: u.ActivePhase?.Name,
            NextThresholdPercent: next?.HpThresholdPercent,
            NextPhaseName: next?.Name,
            Thresholds: phases.Select(p => p.HpThresholdPercent).ToList(),
            ActiveAbility: u.ActiveAbility);
    }

    // A living unit always stands on the board: the aggregate places a unit before adding it and removes it
    // from the grid the moment it dies.
    private HexCoord PositionOf(Unit unit) =>
        _battle.Grid.GetUnitPosition(unit.Id) ??
        throw new InvalidOperationException($"Living unit {unit.Id} has no position on the board.");

    // Content validation guarantees that every unit and augment a card names is in the catalog, so a missing
    // one is a broken catalog and the lookup throws.
    private CardSnapshot BuildCard(CardInstance c)
    {
        UnitDefinition? deployUnit = c.Definition.Play.DeployUnitDefId is { } unitId ? _unitCatalog[unitId] : null;
        ArmamentSlot? augmentSlot = c.Definition.Play.AugmentDefId is { } augmentId ? _augmentCatalog[augmentId].Attachment.Slot : null;

        return new CardSnapshot(
            InstanceId: c.Id,
            DefId: c.Definition.Id,
            IsFractured: c.IsFractured,
            Profile: new CardProfileSnapshot(
                Name: c.Definition.Name,
                Description: c.Definition.Description,
                Rarity: c.Definition.Rarity,
                IsHero: c.Definition.IsHero(_unitCatalog),
                Targeting: c.Definition.Play.Targeting()),
            Cost: new CardCostSnapshot(
                Energy: EnergyCostMapper.Of(c),
                StarCost: c.Definition.Cost.Stars,
                HasEnoughEnergy: EnergyAffordability.CanPayFor(_battle.Energy, c.EnergyCost),
                HasEnoughStars: StarAffordability.CanPayFor(_battle.Stars, c),
                CanPayHealthCost: HealthAffordability.CanPayFor(_battle.PlayerCommander.CurrentHp, c)),
            Payload: new CardPayloadSnapshot(
                DeployUnitDefId: c.Definition.Play.DeployUnitDefId,
                IsLegendaryHero: deployUnit is not null && deployUnit.Profile.IsLegendaryHero,
                IsReforming: deployUnit is not null && deployUnit.Reforming,
                AugmentSlot: augmentSlot,
                StarsGranted: c.Definition.Play.StarsGranted),
            Loadout: new CardLoadoutSnapshot(
                UpgradeLevel: c.UpgradeLevel,
                StartingTier: c.StartingTier,
                EnchantmentId: c.Enchantment?.Id,
                EnchantmentName: c.Enchantment?.Name,
                EquippedItemIds: c.EquippedItems.Select(i => i.Id).ToList()));
    }

    private List<PendingBreachSnapshot> BuildUpcomingBreaches() =>
        _battle.PendingWaveSpawns
            .Select(s => new PendingBreachSnapshot(
                s.UnitDefId,
                HexCoord.FromOffset(s.Col, s.Row),
                s.SpawnPulse))
            .ToList();

    private List<TraitSynergySnapshot> BuildActiveTraits(Faction side)
    {
        IReadOnlyList<ActiveTraitSynergy> active = _battle.SynergiesOf(side).Active;
        if (active.Count == 0)
        {
            return [];
        }

        var figures = new TraitSynergyFigures(
            TraitSynergyService.Tier1Threshold,
            TraitSynergyService.Tier2Threshold,
            BlightBonuses.BurnIntervalSeconds,
            BlightBonuses.StacksShedPerBurn,
            side == Faction.Player ? _playerSwarmSummonName : _enemySwarmSummonName);
        return [.. active.Select(t => new TraitSynergySnapshot(t.Trait, t.UniqueUnitCount, t.ActiveTier, t.NextThreshold, t.Bonuses, figures))];
    }

    private DoctrineSnapshot? BuildDoctrine() =>
        _battle.Doctrine is DoctrineDefinition doctrine
            ? new DoctrineSnapshot(
                doctrine.Name,
                doctrine.Description,
                _battle.DoctrineBearerId,
                IsInForce: _battle.DoctrineBearerId is UnitId bearer && _battle.GetUnit(bearer) is { IsAlive: true })
            : null;

    private List<EnemyIntentSnapshot> BuildEnemyIntents()
    {
        List<PositionedUnit> playerTargets =
            _battle.GetAliveUnits(Faction.Player).Select(u => new PositionedUnit(u, PositionOf(u))).ToList();

        TraitSynergies enemySynergies = _battle.SynergiesOf(Faction.Enemy);
        var intents = new List<EnemyIntentSnapshot>();
        foreach (Unit enemy in _battle.GetAliveUnits(Faction.Enemy).OrderBy(u => u.Id))
        {
            HexCoord enemyPos = PositionOf(enemy);
            TargetSelection? selection = playerTargets.Count > 0
                ? _targeting.SelectTarget(new TargetingContext(new PositionedUnit(enemy, enemyPos), playerTargets, _battle.Threat))
                : null;
            bool willCastAbilitySoon = enemy.Stats.Mana.Max > 0 && enemy.Mana >= enemy.Stats.Mana.Max * AbilityImminentManaFraction;

            intents.Add(new EnemyIntentSnapshot(
                EnemyUnitId: enemy.Id,
                EnemyPosition: enemyPos,
                TargetUnitId: selection?.Target.Unit.Id,
                TargetPosition: selection?.Target.Pos,
                PredictedDamage: BasicAttackDamage.For(enemy, enemySynergies),
                WillCastAbilitySoon: willCastAbilitySoon,
                Reason: selection?.Reason));
        }

        return intents;
    }
}
