using AstralBreach.Application.Commands;
using AstralBreach.Application.Snapshots;
using AstralBreach.Domain.Battle;
using AstralBreach.Domain.Battle.Modes;
using AstralBreach.Domain.Combat.Entities;
using AstralBreach.Domain.Combat.Policies;
using AstralBreach.Domain.Combat.ValueObjects;
using AstralBreach.Domain.Deck;
using AstralBreach.Domain.Events;
using AstralBreach.Domain.Primitives;
using AstralBreach.Domain.Spatial;

namespace AstralBreach.Application.Services;

/// <summary>
/// Thin Application Facade wrapping BattleAggregate and IBattleModeController for UI clients and integration tests.
/// </summary>
public sealed class BattleSession
{
    private readonly ITargetingPolicyResolver _targetingResolver;
    private readonly IReadOnlyDictionary<UnitDefId, UnitDefinition>? _unitCatalog;
    private readonly IReadOnlyDictionary<AugmentDefId, TriggerDefinition>? _augmentCatalog;

    public BattleSession(
        BattleAggregate battle,
        IBattleModeController modeController,
        ITargetingPolicyResolver? targetingResolver = null,
        IReadOnlyDictionary<UnitDefId, UnitDefinition>? unitCatalog = null,
        IReadOnlyDictionary<AugmentDefId, TriggerDefinition>? augmentCatalog = null)
    {
        Battle = battle ?? throw new ArgumentNullException(nameof(battle));
        ModeController = modeController ?? throw new ArgumentNullException(nameof(modeController));
        _targetingResolver = targetingResolver ?? new TargetingPolicyResolver();
        _unitCatalog = unitCatalog;
        _augmentCatalog = augmentCatalog;
        ModeController.Initialize(Battle);
    }

    public BattleAggregate Battle { get; }
    public IBattleModeController ModeController { get; }

    public CommandResult Execute(PlayCardCommand command)
    {
        CardPlayOutcome outcome = ModeController.PlayCard(Battle, command.CardId, command.TargetHex);
        return outcome.Success
            ? CommandResult.Ok(outcome.AffectedUnitId, outcome.WasPromotion)
            : CommandResult.Fail(outcome.ErrorMessage ?? "Card play rejected.");
    }

    public CommandResult Execute(MoveCommanderCommand command)
    {
        bool moved = ModeController.TryMoveCommander(Battle, command.TargetHex);
        return moved
            ? CommandResult.Ok(Battle.PlayerCommanderId)
            : CommandResult.Fail("Commander cannot step to that hex (must be Command Phase, adjacent open hex, unused step).");
    }

    public CommandResult Execute(RepositionUnitCommand command)
    {
        bool moved = ModeController.TryRepositionUnit(Battle, command.UnitId, command.TargetHex);
        return moved
            ? CommandResult.Ok(command.UnitId)
            : CommandResult.Fail("Unit can only be moved to an open deploy hex or swapped with another unit placed this round.");
    }

    public CommandResult Execute(StartClashPulseCommand _)
    {
        bool started = ModeController.StartClashPulse(Battle);
        return started
            ? CommandResult.Ok()
            : CommandResult.Fail("Cannot start Clash Pulse in the current phase or mode.");
    }

    public CommandResult Execute(AdvanceTicksCommand command)
    {
        if (command.TickCount < 0)
        {
            return CommandResult.Fail("TickCount cannot be negative.");
        }

        ModeController.AdvanceTicks(Battle, command.TickCount);
        return CommandResult.Ok();
    }

    public IReadOnlyList<IDomainEvent> DrainVisualEvents() => Battle.EventBus.DrainPendingVisualEvents();

    public ulong ComputeStateHash() => StateHasher.ComputeHash(Battle);

    public BattleSnapshot GetSnapshot()
    {
        Unit commander = Battle.PlayerCommander;

        var units = Battle.GetAliveUnits()
            .OrderBy(u => u.Id)
            .Select(u => new UnitSnapshot(
                Id: u.Id,
                DefId: u.Definition.Id,
                Name: u.Definition.Name,
                Faction: u.Faction,
                UnitClass: u.Definition.UnitClass,
                MovementArchetype: u.Definition.MovementArchetype,
                TargetingPriority: u.Definition.TargetingPriority,
                Position: Battle.Grid.GetUnitPosition(u.Id) ?? new HexCoord(0, 0),
                Tier: u.Tier,
                CurrentHp: u.CurrentHp,
                MaxHp: u.Stats.MaxHp,
                Shield: u.Shield,
                Mana: u.Mana,
                MaxMana: u.Stats.MaxMana,
                IsFrozen: u.Statuses.IsFrozen,
                Statuses: new Dictionary<StatusType, int>(u.Statuses.AllStacks),
                AttachedAugments: u.AttachedAugments.Select(a => a.Id).ToList(),
                IsLegendaryHero: u.IsLegendaryHero,
                Traits: u.Definition.Traits,
                EquippedItemIds: u.EquippedItems.Select(i => i.Id).ToList(),
                ThornsDamage: u.ThornsDamage,
                CanReposition: Battle.CanRepositionUnit(u.Id),
                UnlockedTierSummary: u.UnlockedTierSummary,
                Attack: u.Stats.Attack,
                Flux: u.Stats.Flux,
                Armor: u.Stats.Armor))
            .ToList();

        var hand = Battle.Deck.Hand
            .Select(c =>
            {
                UnitDefinition? deployUnit = c.Definition.DeployUnitDefId.HasValue &&
                    _unitCatalog is not null &&
                    _unitCatalog.TryGetValue(c.Definition.DeployUnitDefId.Value, out UnitDefinition? unitDef)
                        ? unitDef
                        : null;

                string? augmentSlotCategory = c.Definition.AugmentDefId.HasValue &&
                    _augmentCatalog is not null &&
                    _augmentCatalog.TryGetValue(c.Definition.AugmentDefId.Value, out TriggerDefinition? augDef)
                        ? augDef.SlotCategory
                        : null;

                return new CardSnapshot(
                    InstanceId: c.Id,
                    DefId: c.Definition.Id,
                    Name: c.Definition.Name,
                    Description: c.Definition.Description,
                    CardType: c.Definition.CardType,
                    EffectiveCost: c.EffectiveCost,
                    TargetRule: c.Definition.TargetRule,
                    DeployUnitDefId: c.Definition.DeployUnitDefId,
                    IsFractured: c.IsFractured,
                    UpgradeLevel: c.UpgradeLevel,
                    EnchantmentId: c.Enchantment?.Id,
                    EnchantmentName: c.Enchantment?.Name,
                    IsXCost: c.Definition.IsXCost,
                    Rarity: c.Definition.Rarity,
                    IsLegendaryHero: deployUnit?.IsLegendaryHero ?? false,
                    IsReforming: deployUnit?.Reforming ?? false,
                    EquippedItemIds: c.EquippedItems.Select(i => i.Id).ToList(),
                    StarCost: c.Definition.StarCost,
                    StarsGranted: c.Definition.StarsGranted,
                    AugmentSlotCategory: augmentSlotCategory);
            })
            .ToList();

        var breaches = Battle.PendingWaveSpawns
            .Select(s => new PendingBreachSnapshot(
                s.UnitDefId,
                HexCoord.FromOffset(s.Col, s.Row),
                s.SpawnPulse))
            .ToList();

        var activeTraits = Battle.ActivePlayerTraits
            .Select(t => new TraitSynergySnapshot(
                t.Trait,
                t.UniqueUnitCount,
                t.ActiveTier,
                t.NextThreshold,
                t.ActiveBonusSummary))
            .ToList();

        var enemyIntents = BuildEnemyIntents();

        return new BattleSnapshot(
            Mode: ModeController.ModeKind,
            Phase: Battle.Phase,
            Outcome: Battle.Outcome,
            CurrentTick: Battle.CurrentTick,
            PulseNumber: Battle.PulseNumber,
            PulseTicksRemaining: Battle.PulseTicksRemaining,
            Energy: Battle.Energy,
            MaxEnergy: Battle.MaxEnergy,
            CommanderStepAvailable: Battle.Phase == BattlePhase.Command && !Battle.CommanderStepUsedThisPhase,
            CommanderHp: commander.CurrentHp,
            CommanderMaxHp: commander.Stats.MaxHp,
            DrawPileCount: Battle.Deck.DrawPile.Count,
            DiscardPileCount: Battle.Deck.DiscardPile.Count,
            DeployedPileCount: Battle.Deck.DeployedPile.Count,
            FracturedPileCount: Battle.Deck.FracturedPile.Count,
            ExhaustedPileCount: Battle.Deck.ExhaustedPile.Count,
            Hand: hand,
            Units: units,
            UpcomingBreaches: breaches,
            EnemyIntents: enemyIntents,
            BankedEnergy: Battle.BankedEnergyForNextPhase,
            PreserveUnspentEnergy: Battle.PreserveUnspentEnergy,
            TotalWaves: Battle.TotalWaves,
            CurrentWave: Battle.CurrentWave,
            NextWavePulse: Battle.NextWavePulse,
            NextWaveCount: Battle.NextWaveCount,
            ActiveTraits: activeTraits,
            SectorModifier: Battle.SectorModifier,
            EnemyHpBonusPercent: (int)Math.Round((Battle.SectorScaling.EnemyHpMultiplier - 1.0) * 100.0),
            EnemyDamageBonusPercent: (int)Math.Round((Battle.SectorScaling.EnemyDamageMultiplier - 1.0) * 100.0),
            Stars: Battle.Stars,
            Polarity: Battle.Polarity,
            Conduit: Battle.Conduit);
    }

    private List<EnemyIntentSnapshot> BuildEnemyIntents()
    {
        var playerTargets = new List<(Unit Unit, HexCoord Pos)>();
        foreach (Unit playerUnit in Battle.GetAliveUnits(Faction.Player))
        {
            HexCoord? pos = Battle.Grid.GetUnitPosition(playerUnit.Id);
            if (pos.HasValue)
            {
                playerTargets.Add((playerUnit, pos.Value));
            }
        }

        var intents = new List<EnemyIntentSnapshot>();
        foreach (Unit enemy in Battle.GetAliveUnits(Faction.Enemy).OrderBy(u => u.Id))
        {
            HexCoord? enemyPos = Battle.Grid.GetUnitPosition(enemy.Id);
            if (!enemyPos.HasValue)
            {
                continue;
            }

            Unit? target = playerTargets.Count > 0
                ? _targetingResolver.SelectTarget(enemy, enemyPos.Value, playerTargets)
                : null;
            HexCoord? targetPos = target is not null ? Battle.Grid.GetUnitPosition(target.Id) : null;
            bool willCastAbilitySoon = enemy.Stats.MaxMana > 0 && enemy.Mana >= enemy.Stats.MaxMana * 0.70;

            intents.Add(new EnemyIntentSnapshot(
                EnemyUnitId: enemy.Id,
                EnemyPosition: enemyPos.Value,
                TargetUnitId: target?.Id,
                TargetPosition: targetPos,
                PredictedDamage: enemy.EffectiveAttack,
                WillCastAbilitySoon: willCastAbilitySoon));
        }

        return intents;
    }
}
