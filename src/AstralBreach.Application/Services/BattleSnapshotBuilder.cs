using AstralBreach.Application.Snapshots;
using AstralBreach.Domain.Battle;
using AstralBreach.Domain.Combat.Entities;
using AstralBreach.Domain.Combat.Policies;
using AstralBreach.Domain.Content;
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
    }

    public BattleSnapshot Build(BattleModeKind mode) =>
        new(
            Flow: new BattleFlowSnapshot(
                Mode: mode,
                Phase: _battle.Phase,
                Outcome: _battle.Outcome,
                CurrentTick: _battle.CurrentTick,
                PulseNumber: _battle.PulseNumber,
                PulseTicksRemaining: _battle.PulseTicksRemaining,
                Polarity: _battle.Polarity),
            Resources: new PlayerResourcesSnapshot(
                Energy: _battle.Energy,
                WholeEnergy: EnergyAffordability.WholeEnergy(_battle.Energy),
                MaxEnergy: _battle.MaxEnergy,
                BankedEnergy: _battle.BankedEnergyForNextPhase,
                PreserveUnspentEnergy: _battle.PreserveUnspentEnergy,
                Stars: _battle.Stars,
                Conduit: _battle.Conduit),
            Commander: new CommanderStatusSnapshot(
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
            IsBossEncounter: _battle.Encounter.IsBossEncounter,
            SectorModifier: _battle.SectorModifier,
            EnemyHpBonusPercent: (int)Math.Round((_battle.SectorScaling.EnemyHpMultiplier - 1.0) * 100.0),
            EnemyDamageBonusPercent: (int)Math.Round((_battle.SectorScaling.EnemyDamageMultiplier - 1.0) * 100.0),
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
                UnitClass: u.Definition.UnitClass,
                MovementArchetype: u.Definition.MovementArchetype,
                TargetingPriority: u.Definition.TargetingPriority,
                Traits: u.Definition.Traits,
                IsLegendaryHero: u.IsLegendaryHero),
            Condition: new UnitConditionSnapshot(
                CurrentHp: u.CurrentHp,
                Shield: u.Shield,
                Mana: u.Mana,
                IsFrozen: u.Statuses.IsFrozen,
                Statuses: new Dictionary<StatusType, int>(u.Statuses.AllStacks),
                CanReposition: _battle.CanRepositionUnit(u.Id)),
            Stats: new UnitStatsSnapshot(
                MaxHp: u.Stats.MaxHp,
                MaxMana: u.Stats.MaxMana,
                Attack: u.Stats.Attack,
                Flux: u.Stats.Flux,
                Armor: u.Stats.Armor,
                ThornsDamage: u.ThornsDamage),
            Loadout: new UnitLoadoutSnapshot(
                Tier: u.Tier,
                UnlockedTierSummary: u.UnlockedTierSummary,
                AttachedAugments: u.AttachedAugments.Select(a => a.Id).ToList(),
                EquippedItemIds: u.EquippedItems.Select(i => i.Id).ToList()));

    // A living unit always stands on the board: the aggregate places a unit before adding it and removes it
    // from the grid the moment it dies.
    private HexCoord PositionOf(Unit unit) =>
        _battle.Grid.GetUnitPosition(unit.Id) ??
        throw new InvalidOperationException($"Living unit {unit.Id} has no position on the board.");

    // Content validation guarantees that every unit and augment a card names is in the catalog, so a missing
    // one is a broken catalog and the lookup throws.
    private CardSnapshot BuildCard(CardInstance c)
    {
        UnitDefinition? deployUnit = c.Definition.DeployUnitDefId is { } unitId ? _unitCatalog[unitId] : null;
        string? augmentSlotCategory = c.Definition.AugmentDefId is { } augmentId ? _augmentCatalog[augmentId].SlotCategory : null;

        return new CardSnapshot(
            InstanceId: c.Id,
            DefId: c.Definition.Id,
            IsFractured: c.IsFractured,
            Profile: new CardProfileSnapshot(
                Name: c.Definition.Name,
                Description: c.Definition.Description,
                Rarity: c.Definition.Rarity,
                Targeting: c.Definition.Targeting()),
            Cost: new CardCostSnapshot(
                Energy: EnergyCostMapper.Of(c),
                StarCost: c.Definition.StarCost,
                HasEnoughEnergy: EnergyAffordability.CanPayFor(_battle.Energy, c.EnergyCost),
                HasEnoughStars: StarAffordability.CanPayFor(_battle.Stars, c)),
            Payload: new CardPayloadSnapshot(
                DeployUnitDefId: c.Definition.DeployUnitDefId,
                IsLegendaryHero: deployUnit is not null && deployUnit.IsLegendaryHero,
                IsReforming: deployUnit is not null && deployUnit.Reforming,
                AugmentSlotCategory: augmentSlotCategory,
                StarsGranted: c.Definition.StarsGranted),
            Loadout: new CardLoadoutSnapshot(
                UpgradeLevel: c.UpgradeLevel,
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

    private List<TraitSynergySnapshot> BuildActiveTraits(Faction side) =>
        _battle.SynergiesOf(side).Active
            .Select(t => new TraitSynergySnapshot(
                t.Trait,
                t.UniqueUnitCount,
                t.ActiveTier,
                t.NextThreshold,
                t.ActiveBonusSummary))
            .ToList();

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

        var intents = new List<EnemyIntentSnapshot>();
        foreach (Unit enemy in _battle.GetAliveUnits(Faction.Enemy).OrderBy(u => u.Id))
        {
            HexCoord enemyPos = PositionOf(enemy);
            PositionedUnit? target = playerTargets.Count > 0
                ? _targeting.SelectTarget(new PositionedUnit(enemy, enemyPos), playerTargets)
                : null;
            bool willCastAbilitySoon = enemy.Stats.MaxMana > 0 && enemy.Mana >= enemy.Stats.MaxMana * AbilityImminentManaFraction;

            intents.Add(new EnemyIntentSnapshot(
                EnemyUnitId: enemy.Id,
                EnemyPosition: enemyPos,
                TargetUnitId: target?.Unit.Id,
                TargetPosition: target?.Pos,
                PredictedDamage: enemy.EffectiveAttack,
                WillCastAbilitySoon: willCastAbilitySoon));
        }

        return intents;
    }
}
