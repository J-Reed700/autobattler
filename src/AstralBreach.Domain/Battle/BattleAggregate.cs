using AstralBreach.Domain.Battle.Scaling;
using AstralBreach.Domain.Combat;
using AstralBreach.Domain.Combat.Abilities;
using AstralBreach.Domain.Combat.Entities;
using AstralBreach.Domain.Combat.Statuses;
using AstralBreach.Domain.Combat.Traits;
using AstralBreach.Domain.Combat.ValueObjects;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Deck;
using AstralBreach.Domain.Events;
using AstralBreach.Domain.Primitives;
using AstralBreach.Domain.Spatial;

namespace AstralBreach.Domain.Battle;

/// <summary>
/// Aggregate Root for a single Astral Breach battle.
/// Owns Grid, Units, Deck, Energy, Phase, Outcome, and implements IBattleCombatContext for domain services.
/// </summary>
public sealed class BattleAggregate : IBattleCombatContext
{
    public const int TicksPerSecond = 20;
    public const int DefaultPulseDurationTicks = 100; // 5.0 seconds at 20Hz
    public const int OpeningCommandEnergy = 5;
    public const int OpeningHandDrawCount = 6;
    public const int BaseCommandEnergy = 4;
    public const int BaseHandDrawCount = 5;
    public const int DefaultMaxEnergy = 10;
    public const int MaxShiftBuffsPerUnitPerPulse = 4;

    private static readonly AugmentDefId Tier3ApexSurgeId = new("tier3_apex_surge");

    private readonly Dictionary<UnitId, Unit> _units = [];
    private readonly List<UnitId> _unitInsertionOrder = [];
    private readonly HashSet<UnitId> _deployedThisCommandPhase = [];
    private readonly Dictionary<UnitId, int> _shiftBuffsThisPulse = [];
    private readonly IReadOnlyDictionary<UnitDefId, UnitDefinition> _unitCatalog;
    private readonly IReadOnlyDictionary<AugmentDefId, TriggerDefinition> _augmentCatalog;
    private readonly IAbilityEffectRegistry _effectRegistry;
    private readonly List<EnemySpawnSpec> _pendingWaveSpawns = [];
    private IReadOnlyList<ActiveTraitSynergy> _activePlayerTraits = [];
    private int _nextUnitIdValue = 1;
    private bool _isRealtimeMode;
    private bool _firstKillEnergyBankedThisPulse;
    private int _swarmDronesSpawnedThisPulse;
    private bool _resolvingThorns;

    public BattleAggregate(
        BattlefieldGrid grid,
        DeckAggregate deck,
        IDomainEventBus eventBus,
        IRandomNumberGenerator rng,
        IAbilityEffectRegistry effectRegistry,
        IReadOnlyList<IStatusEffectHandler> statusHandlers,
        IReadOnlyDictionary<UnitDefId, UnitDefinition> unitCatalog,
        IReadOnlyDictionary<AugmentDefId, TriggerDefinition> augmentCatalog,
        EncounterDefinition encounter,
        UnitDefinition commanderDef,
        int commanderStartingHp,
        IReadOnlyList<RelicDefinition>? relics = null,
        int? commanderMaxHpOverride = null,
        IReadOnlyList<ItemDefinition>? commanderItems = null,
        int breachDepth = 0,
        int actNumber = 1,
        int floorIndex = 0,
        SectorModifier sectorModifier = SectorModifier.None)
    {
        GridMutable = grid ?? throw new ArgumentNullException(nameof(grid));
        Deck = deck ?? throw new ArgumentNullException(nameof(deck));
        EventBus = eventBus ?? throw new ArgumentNullException(nameof(eventBus));
        Rng = rng ?? throw new ArgumentNullException(nameof(rng));
        _effectRegistry = effectRegistry ?? throw new ArgumentNullException(nameof(effectRegistry));
        StatusHandlers = statusHandlers ?? throw new ArgumentNullException(nameof(statusHandlers));
        _unitCatalog = unitCatalog ?? throw new ArgumentNullException(nameof(unitCatalog));
        _augmentCatalog = augmentCatalog ?? throw new ArgumentNullException(nameof(augmentCatalog));
        Encounter = encounter ?? throw new ArgumentNullException(nameof(encounter));
        ArgumentNullException.ThrowIfNull(commanderDef);

        BreachDepth = Math.Clamp(breachDepth, BreachDepthModifiers.MinBreachDepth, BreachDepthModifiers.MaxBreachDepth);
        ActNumber = Math.Max(1, actNumber);
        FloorIndex = Math.Max(0, floorIndex);
        SectorModifier = sectorModifier;
        bool encounterIsEliteOrBoss = Encounter.IsBossEncounter || Encounter.Tier is EncounterTier.Elite or EncounterTier.Boss;
        SectorScaling = SectorScalingPolicy.Compute(ActNumber, FloorIndex, encounterIsEliteOrBoss, SectorModifier, BreachDepth);
        BreachDepthModifiers depthMods = BreachDepthModifiers.ForDepth(BreachDepth);

        EventBus.RegisterListener(new StatusEventListener(this, StatusHandlers));

        int startingCommanderShield = 0;
        if (relics is not null)
        {
            foreach (RelicDefinition relic in relics)
            {
                if (relic.Trigger is not null)
                {
                    EventBus.RegisterListener(new DomainTriggerListener(this, _effectRegistry, relic.Trigger, null, Faction.Player));
                }

                if (relic.Modifiers is not null)
                {
                    RelicPassiveModifiers m = relic.Modifiers;
                    BonusEnergyPerPhase += m.BonusEnergyPerPhase;
                    BonusDrawPerPhase += m.BonusDrawPerPhase;
                    MaxEnergy = Math.Max(1, MaxEnergy + m.BonusMaxEnergy);
                    PreserveUnspentEnergy |= m.PreserveUnspentEnergy;
                    FirstKillEnergyBankPerPulse += m.FirstKillEnergyBankPerPulse;
                    RefundFirstAugmentPerBattle |= m.RefundFirstAugmentPerBattle;
                    startingCommanderShield += m.StartingCommanderShield;
                    Stars += Math.Max(0, m.StartingStars);
                    Conduit += Math.Max(0, m.StartingConduit);
                    ConduitOnPolarityShift += Math.Max(0, m.ConduitOnPolarityShift);
                }
            }
        }

        // Deploy player Commander on back-left anchor hex (col 0, row 2).
        HexCoord commanderStart = HexCoord.FromOffset(0, Math.Clamp(GridMutable.Rows / 2, 0, GridMutable.Rows - 1));
        Unit? commander = SpawnUnitInternal(commanderDef, Faction.Player, commanderStart, null, commanderStartingHp, commanderMaxHpOverride);
        PlayerCommanderId = commander?.Id ?? throw new InvalidOperationException("Failed to place Player Commander.");

        ApplyItemsToUnit(commander, commanderItems);
        if (startingCommanderShield > 0)
        {
            GrantShield(commander.Id, commander.Id, startingCommanderShield);
        }

        // Spawn Pulse-1 enemies and queue future breach spawns.
        foreach (EnemySpawnSpec spawn in encounter.Spawns)
        {
            if (spawn.SpawnPulse <= 1)
            {
                if (_unitCatalog.TryGetValue(spawn.UnitDefId, out UnitDefinition? enemyDef))
                {
                    HexCoord pos = HexCoord.FromOffset(spawn.Col, spawn.Row);
                    if (GridMutable.IsOccupied(pos))
                    {
                        pos = GridMutable.FindNearestOpenHex(pos) ?? pos;
                    }

                    SpawnUnitInternal(enemyDef, Faction.Enemy, pos, null, null);
                }
            }
            else
            {
                EnemySpawnSpec adjusted = depthMods.WavePulseReduction > 0 && spawn.SpawnPulse >= 3
                    ? spawn with { SpawnPulse = Math.Max(2, spawn.SpawnPulse - depthMods.WavePulseReduction) }
                    : spawn;
                _pendingWaveSpawns.Add(adjusted);
            }
        }

        TotalWaves = _pendingWaveSpawns.Count > 0
            ? Math.Max(1, _pendingWaveSpawns.Max(s => s.SpawnPulse))
            : 1;

        RecomputePlayerTraits();
        EventBus.Flush();
    }

    public BattlefieldGrid GridMutable { get; }
    public IHexGridReadOnly Grid => GridMutable;
    public DeckAggregate Deck { get; }
    public IDomainEventBus EventBus { get; }
    public IRandomNumberGenerator Rng { get; }
    public IReadOnlyList<IStatusEffectHandler> StatusHandlers { get; }
    public EncounterDefinition Encounter { get; }
    public int BreachDepth { get; }
    public int ActNumber { get; }
    public int FloorIndex { get; }
    public SectorModifier SectorModifier { get; }
    public SectorCombatScaling SectorScaling { get; }
    public UnitId PlayerCommanderId { get; }

    public int CurrentTick { get; private set; }
    public int PulseNumber { get; private set; }
    public int PulseTicksRemaining { get; private set; }
    public double Energy { get; private set; }
    public int MaxEnergy { get; private set; } = DefaultMaxEnergy;
    public int Stars { get; private set; }
    public BattlePolarity Polarity { get; private set; } = BattlePolarity.Solar;
    public int Conduit { get; private set; }
    public int ConduitOnPolarityShift { get; private set; }
    public int BankedEnergyForNextPhase { get; private set; }
    public bool PreserveUnspentEnergy { get; private set; }
    public int BonusEnergyPerPhase { get; private set; }
    public int BonusDrawPerPhase { get; private set; }
    public int FirstKillEnergyBankPerPulse { get; private set; }
    public bool RefundFirstAugmentPerBattle { get; private set; }
    public bool FirstAugmentRefundUsed { get; private set; }
    public IReadOnlyList<ActiveTraitSynergy> ActivePlayerTraits => _activePlayerTraits;
    public int TotalWaves { get; }
    public int CurrentWave => Math.Max(1, Math.Min(TotalWaves, Math.Max(1, PulseNumber)));
    public int? NextWavePulse => _pendingWaveSpawns.Count > 0 ? _pendingWaveSpawns.Min(s => s.SpawnPulse) : null;
    public int NextWaveCount => NextWavePulse is int next ? _pendingWaveSpawns.Count(s => s.SpawnPulse == next) : 0;
    public bool CommanderStepUsedThisPhase { get; private set; }
    public BattlePhase Phase { get; private set; } = BattlePhase.Command;
    public BattleOutcome Outcome { get; private set; } = BattleOutcome.InProgress;
    public IReadOnlyList<EnemySpawnSpec> PendingWaveSpawns => _pendingWaveSpawns;

    public Unit PlayerCommander => _units[PlayerCommanderId];

    public Unit? GetUnit(UnitId id) => _units.TryGetValue(id, out Unit? u) ? u : null;

    public IReadOnlyList<Unit> GetAliveUnits(Faction? faction = null)
    {
        var list = new List<Unit>(_unitInsertionOrder.Count);
        for (int i = 0; i < _unitInsertionOrder.Count; i++)
        {
            Unit unit = _units[_unitInsertionOrder[i]];
            if (unit.IsAlive && (!faction.HasValue || unit.Faction == faction.Value))
            {
                list.Add(unit);
            }
        }

        return list;
    }

    public Unit? GetCommander(Faction faction)
    {
        if (faction == Faction.Player)
        {
            return PlayerCommander.IsAlive ? PlayerCommander : null;
        }

        return GetAliveUnits(Faction.Enemy).FirstOrDefault(u => u.IsBoss || u.IsCommander);
    }

    public bool IsValidPlayerDeployZoneHex(HexCoord coord, UnitId? ignoringUnitId = null)
    {
        if (!GridMutable.IsInBounds(coord))
        {
            return false;
        }

        if (GridMutable.IsInStartingZone(Faction.Player, coord))
        {
            return true;
        }

        // Dynamic mid-battle deployment: adjacent to Player Commander or any other allied Banner/Anchor.
        foreach (UnitId adjId in GridMutable.GetAdjacentUnitIds(coord))
        {
            if (ignoringUnitId.HasValue && adjId == ignoringUnitId.Value)
            {
                continue;
            }

            Unit? adj = GetUnit(adjId);
            if (adj is not null && adj.IsAlive && adj.Faction == Faction.Player &&
                (adj.IsCommander || adj.Definition.UnitClass == UnitClass.Banner))
            {
                return true;
            }
        }

        return false;
    }

    public bool IsValidPlayerDeployHex(HexCoord coord) =>
        !GridMutable.IsOccupied(coord) && IsValidPlayerDeployZoneHex(coord);

    public bool CanRepositionUnit(UnitId unitId)
    {
        if (Outcome != BattleOutcome.InProgress || Phase != BattlePhase.Command || !_deployedThisCommandPhase.Contains(unitId))
        {
            return false;
        }

        Unit? unit = GetUnit(unitId);
        return unit is not null &&
               unit.IsAlive &&
               unit.Faction == Faction.Player &&
               !unit.IsCommander &&
               GridMutable.GetUnitPosition(unitId).HasValue;
    }

    public bool IsValidRepositionDestination(UnitId unitId, HexCoord destination)
    {
        if (!CanRepositionUnit(unitId) || !GridMutable.IsInBounds(destination))
        {
            return false;
        }

        HexCoord? origin = GridMutable.GetUnitPosition(unitId);
        if (!origin.HasValue || origin.Value == destination)
        {
            return false;
        }

        UnitId? occupantId = GridMutable.GetOccupant(destination);
        if (!occupantId.HasValue)
        {
            return IsValidPlayerDeployZoneHex(destination, ignoringUnitId: unitId);
        }

        if (occupantId.Value != unitId && CanRepositionUnit(occupantId.Value))
        {
            return IsValidPlayerDeployZoneHex(destination, ignoringUnitId: unitId) &&
                   IsValidPlayerDeployZoneHex(origin.Value, ignoringUnitId: occupantId.Value);
        }

        return false;
    }

    public bool TryRepositionUnit(UnitId unitId, HexCoord destination)
    {
        if (!IsValidRepositionDestination(unitId, destination))
        {
            return false;
        }

        HexCoord origin = GridMutable.GetUnitPosition(unitId)!.Value;
        UnitId? occupantId = GridMutable.GetOccupant(destination);

        if (!occupantId.HasValue)
        {
            if (!GridMutable.TryMove(unitId, destination))
            {
                return false;
            }

            EventBus.Publish(new UnitMovedEvent(CurrentTick, unitId, origin, destination));
            EventBus.Flush();
            return true;
        }

        UnitId otherId = occupantId.Value;
        if (!GridMutable.TrySwap(unitId, otherId))
        {
            return false;
        }

        EventBus.Publish(new UnitMovedEvent(CurrentTick, unitId, origin, destination));
        EventBus.Publish(new UnitMovedEvent(CurrentTick, otherId, destination, origin));
        EventBus.Flush();
        return true;
    }

    public void BeginCommandPhase(int? energyRefill = null, int? drawCount = null)
    {
        if (Outcome != BattleOutcome.InProgress)
        {
            return;
        }

        Phase = BattlePhase.Command;
        bool isOpening = PulseNumber == 0;
        int baseEnergy = energyRefill ?? (isOpening ? OpeningCommandEnergy : BaseCommandEnergy);
        int baseDraw = drawCount ?? (isOpening ? OpeningHandDrawCount : BaseHandDrawCount);

        int unitEnergyBonus = 0;
        IReadOnlyList<Unit> allies = GetAliveUnits(Faction.Player);
        for (int i = 0; i < allies.Count; i++)
        {
            unitEnergyBonus += allies[i].Definition.CommandPhaseEnergyBonus;
        }

        double carried = PreserveUnspentEnergy ? Energy : 0.0;
        Energy = Math.Clamp(carried + baseEnergy + BonusEnergyPerPhase + BankedEnergyForNextPhase + unitEnergyBonus, 0.0, MaxEnergy);
        BankedEnergyForNextPhase = 0;
        CommanderStepUsedThisPhase = false;
        _deployedThisCommandPhase.Clear();
        Deck.DiscardHand();
        Deck.Draw(baseDraw + BonusDrawPerPhase, Rng);
    }

    public void BeginClashPulse(int pulseDurationTicks = DefaultPulseDurationTicks)
    {
        if (Outcome != BattleOutcome.InProgress)
        {
            return;
        }

        PulseNumber++;
        PulseTicksRemaining = pulseDurationTicks;
        Phase = BattlePhase.ClashPulse;
        _deployedThisCommandPhase.Clear();
        _firstKillEnergyBankedThisPulse = false;
        _swarmDronesSpawnedThisPulse = 0;
        _shiftBuffsThisPulse.Clear();

        if (PulseNumber > 1)
        {
            ShiftPolarity();
        }

        int forgePulseStars = TraitSynergyService.GetForgePulseStars(_activePlayerTraits);
        if (forgePulseStars > 0)
        {
            AddStars(forgePulseStars);
        }

        SpawnScheduledReinforcements(PulseNumber);
        ApplySpireEscalation();
        ApplyPulseStartTraitEffects();
        ApplyPulseStartSectorModifierEffects();

        // Natural staggered opening cadence (0.30s - 0.65s) so units do not simultaneously lurch 1 hex on tick 1.
        foreach (Unit unit in GetAliveUnits())
        {
            if (unit.MoveCooldownTicks <= 0)
            {
                unit.MoveCooldownTicks = 6 + ((unit.Id.Value * 3) % 8);
            }

            if (unit.AttackCooldownTicks <= 0.0)
            {
                unit.AttackCooldownTicks = 4 + (unit.Id.Value % 4);
            }
        }

        EventBus.Publish(new PulseStartedEvent(CurrentTick, PulseNumber));
        EventBus.Flush();
    }

    public void EndClashPulse()
    {
        if (Outcome != BattleOutcome.InProgress)
        {
            return;
        }

        EventBus.Publish(new PulseEndedEvent(CurrentTick, PulseNumber));
        EventBus.Flush();
        BeginCommandPhase();
    }

    public void EnterRealtimeMode(double startingEnergy = 5.0)
    {
        _isRealtimeMode = true;
        PulseNumber = 1;
        Phase = BattlePhase.ClashPulse;
        _deployedThisCommandPhase.Clear();
        _firstKillEnergyBankedThisPulse = false;
        _swarmDronesSpawnedThisPulse = 0;
        _shiftBuffsThisPulse.Clear();
        int forgePulseStars = TraitSynergyService.GetForgePulseStars(_activePlayerTraits);
        if (forgePulseStars > 0)
        {
            AddStars(forgePulseStars);
        }

        Energy = Math.Clamp(startingEnergy + BonusEnergyPerPhase, 0.0, MaxEnergy);
        Deck.Draw(OpeningHandDrawCount + BonusDrawPerPhase, Rng);
        EventBus.Publish(new PulseStartedEvent(CurrentTick, PulseNumber));
        EventBus.Flush();
    }

    public void AdvanceRealtimeWavePulse()
    {
        if (Outcome != BattleOutcome.InProgress)
        {
            return;
        }

        PulseNumber++;
        _firstKillEnergyBankedThisPulse = false;
        _swarmDronesSpawnedThisPulse = 0;
        _shiftBuffsThisPulse.Clear();
        if (PulseNumber > 1)
        {
            ShiftPolarity();
        }

        int forgePulseStars = TraitSynergyService.GetForgePulseStars(_activePlayerTraits);
        if (forgePulseStars > 0)
        {
            AddStars(forgePulseStars);
        }

        SpawnScheduledReinforcements(PulseNumber);
        ApplySpireEscalation();
        ApplyPulseStartTraitEffects();
        ApplyPulseStartSectorModifierEffects();
        EventBus.Publish(new PulseStartedEvent(CurrentTick, PulseNumber));
        EventBus.Flush();
    }

    public void AddEnergy(double delta)
    {
        Energy = Math.Clamp(Energy + delta, 0.0, MaxEnergy);
    }

    public bool TrySpendEnergy(int cost)
    {
        if (cost < 0 || Energy + 1e-9 < cost)
        {
            return false;
        }

        Energy -= cost;
        return true;
    }

    public bool TryMoveCommanderOneHex(HexCoord destination)
    {
        if (Outcome != BattleOutcome.InProgress || Phase != BattlePhase.Command || CommanderStepUsedThisPhase)
        {
            return false;
        }

        Unit commander = PlayerCommander;
        HexCoord? origin = GridMutable.GetUnitPosition(commander.Id);
        if (!origin.HasValue || origin.Value.DistanceTo(destination) != 1)
        {
            return false;
        }

        if (!GridMutable.TryMove(commander.Id, destination))
        {
            return false;
        }

        CommanderStepUsedThisPhase = true;
        EventBus.Publish(new UnitMovedEvent(CurrentTick, commander.Id, origin.Value, destination));
        EventBus.Flush();
        return true;
    }

    public Unit? DeployUnitFromCard(
        UnitDefId unitDefId,
        Faction faction,
        HexCoord position,
        CardInstanceId sourceCardId,
        int cardUpgradeLevel = 0,
        CardEnchantmentDefinition? enchantment = null,
        IReadOnlyList<ItemDefinition>? equippedItems = null)
    {
        if (!_unitCatalog.TryGetValue(unitDefId, out UnitDefinition? def))
        {
            return null;
        }

        Unit? unit = SpawnUnitInternal(def, faction, position, sourceCardId, null);
        if (unit is not null)
        {
            if (cardUpgradeLevel > 0)
            {
                unit.ApplyCardUpgradeStats(cardUpgradeLevel);
            }

            if (enchantment is not null)
            {
                unit.ApplyEnchantmentStats(enchantment);
                if (enchantment.StartingShield > 0)
                {
                    GrantShield(unit.Id, unit.Id, enchantment.StartingShield);
                }

                if (enchantment.GrantedAugmentId.HasValue)
                {
                    AttachAugment(unit.Id, enchantment.GrantedAugmentId.Value);
                }
            }

            ApplyItemsToUnit(unit, equippedItems);
        }

        EventBus.Flush();
        return unit;
    }

    public bool PromoteUnit(UnitId unitId)
    {
        Unit? unit = GetUnit(unitId);
        HexCoord? pos = GridMutable.GetUnitPosition(unitId);
        if (unit is null || !unit.IsAlive || !pos.HasValue)
        {
            return false;
        }

        unit.Promote();

        if (unit.Tier == 2)
        {
            if (unit.Definition.Tier2UnlockTriggerId is AugmentDefId customTier2 &&
                _augmentCatalog.ContainsKey(customTier2))
            {
                AttachTierTriggerSilently(unit, customTier2);
            }
            else if (GetDefaultTier2TriggerId(unit.Definition.MovementArchetype) is AugmentDefId defaultTier2)
            {
                AttachTierTriggerSilently(unit, defaultTier2);
            }
        }
        else if (unit.Tier == 3)
        {
            AttachTierTriggerSilently(unit, Tier3ApexSurgeId);
        }

        EventBus.Publish(new UnitPromotedEvent(CurrentTick, unit.Id, unit.Tier, pos.Value));
        EventBus.Flush();
        return true;
    }

    public void AdvanceTickCounters()
    {
        CurrentTick++;
        if (PulseTicksRemaining > 0)
        {
            PulseTicksRemaining--;
        }
    }

    public bool MoveUnit(UnitId unitId, HexCoord destination)
    {
        HexCoord? origin = GridMutable.GetUnitPosition(unitId);
        if (!origin.HasValue || !GridMutable.TryMove(unitId, destination))
        {
            return false;
        }

        EventBus.Publish(new UnitMovedEvent(CurrentTick, unitId, origin.Value, destination));
        return true;
    }

    public bool BlinkUnit(UnitId unitId, HexCoord destination)
    {
        HexCoord? origin = GridMutable.GetUnitPosition(unitId);
        if (!origin.HasValue || !GridMutable.TryMove(unitId, destination))
        {
            return false;
        }

        EventBus.Publish(new UnitBlinkedEvent(CurrentTick, unitId, origin.Value, destination));
        return true;
    }

    public DamageResult DealDamage(
        UnitId? sourceId,
        UnitId targetId,
        int rawAmount,
        DamageType damageType,
        bool isAbilityDamage = false,
        bool allowCrit = false)
    {
        Unit? target = GetUnit(targetId);
        if (target is null || !target.IsAlive || rawAmount <= 0)
        {
            return new DamageResult(rawAmount, 0, 0, 0, false, false);
        }

        Unit? source = sourceId.HasValue ? GetUnit(sourceId.Value) : null;
        bool isCrit = false;
        int adjustedRaw = rawAmount;

        if (isAbilityDamage && damageType == DamageType.Flux && source is not null && source.Faction == Faction.Player)
        {
            double fluxMult = TraitSynergyService.GetFluxMultiplier(_activePlayerTraits);
            if (source.Tier >= 2)
            {
                fluxMult *= TraitSynergyService.GetForgeTier2OffenseMultiplier(_activePlayerTraits);
            }

            if (fluxMult > 1.0)
            {
                adjustedRaw = (int)Math.Round(adjustedRaw * fluxMult);
            }
        }

        if (allowCrit && source is not null)
        {
            double critChance = source.Stats.CritChance;
            double critMultiplier = Math.Max(1.0, source.Stats.CritMultiplier);
            if (source.Faction == Faction.Player)
            {
                critChance = Math.Clamp(critChance + TraitSynergyService.GetBonusCritChance(_activePlayerTraits), 0.0, 1.0);
                critMultiplier += TraitSynergyService.GetBonusCritMultiplier(_activePlayerTraits);
            }

            if (critChance > 0.0 && Rng.NextDouble() < critChance)
            {
                isCrit = true;
                adjustedRaw = (int)Math.Round(adjustedRaw * critMultiplier);
            }
        }

        HexCoord targetPos = GridMutable.GetUnitPosition(targetId) ?? new HexCoord(0, 0);
        DamageResult result = target.ApplyDamage(adjustedRaw, damageType, isCrit);
        if (result.FinalAmount > 0)
        {
            EventBus.Publish(new DamageDealtEvent(
                CurrentTick,
                sourceId,
                targetId,
                targetPos,
                result.FinalAmount,
                result.ShieldAbsorbed,
                result.HpDamage,
                damageType,
                isAbilityDamage));

            // Taking damage generates a small burst of Mana (classic auto-battler rhythm).
            if (target.IsAlive && target.Stats.MaxMana > 0)
            {
                GrantMana(sourceId, targetId, Math.Min(12.0, result.FinalAmount * 0.25));
            }

            // Leech heals attacker based on final damage dealt.
            if (source is not null && source.IsAlive && source.Stats.Leech > 0.0)
            {
                int leechHeal = (int)Math.Floor(result.FinalAmount * source.Stats.Leech);
                if (leechHeal > 0)
                {
                    HealUnit(source.Id, source.Id, leechHeal);
                }
            }

            if (target.IsCommander && result.HpDamage > 0)
            {
                EventBus.Publish(new CommanderDamagedEvent(CurrentTick, target.Id, result.HpDamage, target.CurrentHp));
            }
        }

        if (!_resolvingThorns && !isAbilityDamage && target.ThornsDamage > 0 &&
            source is not null && source.IsAlive && source.Faction != target.Faction)
        {
            try
            {
                _resolvingThorns = true;
                DealDamage(target.Id, source.Id, target.ThornsDamage, DamageType.Flux, isAbilityDamage: true);
            }
            finally
            {
                _resolvingThorns = false;
            }
        }

        if (target.IsAlive && source is not null && source.Faction != target.Faction &&
            source.ExecuteThresholdPercent > 0.0 && target.Stats.MaxHp > 0)
        {
            double threshold = target.IsBoss ? source.ExecuteThresholdPercent * 0.5 : source.ExecuteThresholdPercent;
            if ((double)target.CurrentHp / target.Stats.MaxHp <= threshold)
            {
                int lethal = target.CurrentHp + target.Shield + 10;
                DealDamage(source.Id, target.Id, lethal, DamageType.True, isAbilityDamage: true);
            }
        }

        if (result.KilledTarget)
        {
            HandleUnitDeath(target, sourceId);
        }

        return result;
    }

    public int GrantShield(UnitId? sourceId, UnitId targetId, int rawAmount)
    {
        Unit? target = GetUnit(targetId);
        if (target is null || !target.IsAlive || rawAmount <= 0)
        {
            return 0;
        }

        int scaledAmount = target.Faction == Faction.Player
            ? (int)Math.Round(rawAmount * TraitSynergyService.GetShieldMultiplier(_activePlayerTraits))
            : rawAmount;

        int added = target.AddShield(scaledAmount);
        if (added > 0)
        {
            EventBus.Publish(new ShieldGainedEvent(CurrentTick, sourceId, targetId, added));
        }

        return added;
    }

    public int HealUnit(UnitId? sourceId, UnitId targetId, int rawAmount)
    {
        Unit? target = GetUnit(targetId);
        if (target is null || !target.IsAlive)
        {
            return 0;
        }

        int healed = target.Heal(rawAmount);
        if (healed > 0)
        {
            EventBus.Publish(new HealAppliedEvent(CurrentTick, sourceId, targetId, healed));
        }

        return healed;
    }

    public double GrantMana(UnitId? sourceId, UnitId targetId, double amount)
    {
        Unit? target = GetUnit(targetId);
        if (target is null || !target.IsAlive)
        {
            return 0.0;
        }

        double delta = target.AddMana(amount);
        if (delta > 0.0)
        {
            EventBus.Publish(new ManaChangedEvent(CurrentTick, sourceId, targetId, delta, target.Mana));
        }

        return delta;
    }

    public double DrainMana(UnitId? sourceId, UnitId targetId, double amount)
    {
        Unit? target = GetUnit(targetId);
        if (target is null || !target.IsAlive)
        {
            return 0.0;
        }

        double drained = target.DrainMana(amount);
        if (drained > 0.0)
        {
            EventBus.Publish(new ManaChangedEvent(CurrentTick, sourceId, targetId, -drained, target.Mana));
        }

        return drained;
    }

    public void ApplyStatus(UnitId? sourceId, UnitId targetId, StatusType status, int stacks)
    {
        Unit? target = GetUnit(targetId);
        if (target is null || !target.IsAlive || stacks <= 0)
        {
            return;
        }

        bool triggeredFreeze = target.Statuses.AddStacks(status, stacks);
        EventBus.Publish(new StatusAppliedEvent(CurrentTick, sourceId, targetId, status, stacks, triggeredFreeze));
    }

    public void BuffUnitStats(
        UnitId targetId,
        int bonusAttack = 0,
        int bonusFlux = 0,
        int bonusArmor = 0,
        double bonusHaste = 0.0,
        int bonusMaxHp = 0)
    {
        Unit? target = GetUnit(targetId);
        if (target is null || !target.IsAlive)
        {
            return;
        }

        target.ApplyCombatBuff(bonusAttack, bonusFlux, bonusArmor, bonusHaste, bonusMaxHp);
    }

    public int StripShield(UnitId targetId, int maxAmount = 0)
    {
        Unit? target = GetUnit(targetId);
        if (target is null || !target.IsAlive)
        {
            return 0;
        }

        return target.StripShield(maxAmount);
    }

    public void CleanseUnitStatuses(UnitId targetId)
    {
        Unit? target = GetUnit(targetId);
        if (target is null || !target.IsAlive)
        {
            return;
        }

        target.CleanseNegativeStatuses();
    }

    public Unit? SummonUnitNear(UnitDefId unitDefId, Faction faction, HexCoord anchor)
    {
        if (!_unitCatalog.TryGetValue(unitDefId, out UnitDefinition? def))
        {
            return null;
        }

        HexCoord? dest = GridMutable.FindNearestOpenHex(anchor);
        if (!dest.HasValue)
        {
            return null;
        }

        return SpawnUnitInternal(def, faction, dest.Value, null, null);
    }

    public bool AttachAugment(UnitId targetUnitId, AugmentDefId augmentDefId)
    {
        Unit? target = GetUnit(targetUnitId);
        if (target is null || !target.IsAlive || !_augmentCatalog.TryGetValue(augmentDefId, out TriggerDefinition? trigger))
        {
            return false;
        }

        target.AttachAugment(trigger);
        target.ApplyEquipmentTriggerStats(trigger);

        if (!string.IsNullOrWhiteSpace(trigger.EventKind) && trigger.Effects.Count > 0)
        {
            EventBus.RegisterListener(new DomainTriggerListener(this, _effectRegistry, trigger, target.Id, target.Faction));
        }

        if (trigger.GrantShieldOnAttach > 0)
        {
            GrantShield(target.Id, target.Id, trigger.GrantShieldOnAttach);
        }

        if (target.Faction == Faction.Player)
        {
            int forgeShield = TraitSynergyService.GetForgeArmamentShield(_activePlayerTraits);
            if (forgeShield > 0)
            {
                GrantShield(target.Id, target.Id, forgeShield);
            }
        }

        if (trigger.PromotesTargetOnAttach)
        {
            PromoteUnit(target.Id);
        }

        EventBus.Publish(new AugmentAttachedEvent(CurrentTick, target.Id, augmentDefId));
        return true;
    }

    public void AddStars(int amount)
    {
        if (amount > 0)
        {
            Stars += amount;
        }
    }

    public bool TrySpendStars(int amount)
    {
        if (amount < 0 || Stars < amount)
        {
            return false;
        }

        Stars -= amount;
        return true;
    }

    public void AddConduit(int amount)
    {
        if (amount > 0)
        {
            Conduit += amount;
        }
    }

    public void ShiftPolarity(int bonusConduit = 0)
    {
        Polarity = Polarity == BattlePolarity.Solar ? BattlePolarity.Umbral : BattlePolarity.Solar;

        int conduitGain = Math.Max(0, bonusConduit) +
                          ConduitOnPolarityShift +
                          TraitSynergyService.GetEclipseShiftConduit(_activePlayerTraits);
        if (conduitGain > 0)
        {
            Conduit += conduitGain;
        }

        if (Polarity == BattlePolarity.Solar)
        {
            int solarBurn = TraitSynergyService.GetEclipseTier2SolarBurn(_activePlayerTraits);
            if (solarBurn > 0)
            {
                foreach (Unit enemy in GetAliveUnits(Faction.Enemy).OrderBy(u => u.Id))
                {
                    ApplyStatus(PlayerCommanderId, enemy.Id, StatusType.PlasmaBurn, solarBurn);
                }
            }
        }
        else
        {
            int umbralShield = TraitSynergyService.GetEclipseTier2UmbralShield(_activePlayerTraits);
            if (umbralShield > 0)
            {
                foreach (Unit ally in GetAliveUnits(Faction.Player).OrderBy(u => u.Id))
                {
                    GrantShield(PlayerCommanderId, ally.Id, umbralShield);
                }
            }
        }

        EventBus.Publish(new PolarityShiftedEvent(CurrentTick, Polarity, Conduit));
    }

    public void NotifyUnitShifted(UnitId unitId, HexCoord from, HexCoord to, bool wasForced)
    {
        if (from == to)
        {
            return;
        }

        EventBus.Publish(new UnitShiftedEvent(CurrentTick, unitId, from, to, wasForced));
        ApplyKineticShiftBonus(unitId);
    }

    public bool SwapUnits(UnitId unitA, UnitId unitB)
    {
        if (unitA == unitB)
        {
            return false;
        }

        Unit? a = GetUnit(unitA);
        Unit? b = GetUnit(unitB);
        HexCoord? posA = GridMutable.GetUnitPosition(unitA);
        HexCoord? posB = GridMutable.GetUnitPosition(unitB);
        if (a is null || !a.IsAlive || b is null || !b.IsAlive || !posA.HasValue || !posB.HasValue)
        {
            return false;
        }

        if (!GridMutable.TrySwap(unitA, unitB))
        {
            return false;
        }

        NotifyUnitShifted(unitA, posA.Value, posB.Value, wasForced: false);
        NotifyUnitShifted(unitB, posB.Value, posA.Value, wasForced: false);
        return true;
    }

    public bool DashUnitToward(UnitId unitId, HexCoord towardHex, int maxSteps)
    {
        Unit? unit = GetUnit(unitId);
        HexCoord? origin = GridMutable.GetUnitPosition(unitId);
        if (unit is null || !unit.IsAlive || !origin.HasValue || maxSteps <= 0)
        {
            return false;
        }

        HexCoord current = origin.Value;
        for (int step = 0; step < maxSteps; step++)
        {
            if (current == towardHex)
            {
                break;
            }

            HexCoord? bestNext = FindBestOpenStepToward(current, towardHex);
            if (!bestNext.HasValue || !GridMutable.TryMove(unitId, bestNext.Value))
            {
                break;
            }

            current = bestNext.Value;
        }

        if (current == origin.Value)
        {
            return false;
        }

        NotifyUnitShifted(unitId, origin.Value, current, wasForced: false);
        return true;
    }

    public int KnockbackUnit(
        UnitId? sourceId,
        UnitId targetId,
        HexCoord awayFromHex,
        int distance,
        int collisionDamage,
        StatusType? collisionStatus = null,
        int collisionStatusStacks = 0)
    {
        Unit? target = GetUnit(targetId);
        HexCoord? origin = GridMutable.GetUnitPosition(targetId);
        if (target is null || !target.IsAlive || !origin.HasValue || distance <= 0)
        {
            return 0;
        }

        HexCoord pushDir = ResolvePushDirection(awayFromHex, origin.Value, target.Faction);
        HexCoord current = origin.Value;
        int collisions = 0;
        UnitId? collidedUnitId = null;

        for (int step = 0; step < distance; step++)
        {
            HexCoord nextHex = current.Add(pushDir);
            if (!GridMutable.IsInBounds(nextHex))
            {
                collisions++;
                break;
            }

            UnitId? occupantId = GridMutable.GetOccupant(nextHex);
            if (occupantId.HasValue)
            {
                collidedUnitId = occupantId.Value;
                collisions++;
                break;
            }

            if (!GridMutable.TryMove(targetId, nextHex))
            {
                collisions++;
                break;
            }

            current = nextHex;
        }

        if (current != origin.Value)
        {
            NotifyUnitShifted(targetId, origin.Value, current, wasForced: true);
        }

        if (collisions > 0)
        {
            Unit? source = sourceId.HasValue ? GetUnit(sourceId.Value) : null;
            bool isPlayerSource = (source is not null && source.Faction == Faction.Player) ||
                                  (source is null && target.Faction == Faction.Enemy);
            double mult = isPlayerSource
                ? TraitSynergyService.GetKineticCollisionDamageMultiplier(_activePlayerTraits)
                : 1.0;
            int scaledCollision = collisionDamage > 0
                ? (int)Math.Round(collisionDamage * mult)
                : 0;

            if (scaledCollision > 0 && target.IsAlive)
            {
                DealDamage(sourceId, target.Id, scaledCollision, DamageType.Kinetic, isAbilityDamage: true);
            }

            if (collisionStatus.HasValue && collisionStatusStacks > 0 && target.IsAlive)
            {
                ApplyStatus(sourceId, target.Id, collisionStatus.Value, collisionStatusStacks);
            }

            if (collidedUnitId.HasValue)
            {
                Unit? blocker = GetUnit(collidedUnitId.Value);
                if (blocker is not null && blocker.IsAlive)
                {
                    if (scaledCollision > 0)
                    {
                        DealDamage(sourceId, blocker.Id, scaledCollision, DamageType.Kinetic, isAbilityDamage: true);
                    }

                    if (collisionStatus.HasValue && collisionStatusStacks > 0 && blocker.IsAlive)
                    {
                        ApplyStatus(sourceId, blocker.Id, collisionStatus.Value, collisionStatusStacks);
                    }
                }
            }
        }

        return collisions;
    }

    public bool PullUnitToward(UnitId targetId, HexCoord towardHex, int distance)
    {
        Unit? target = GetUnit(targetId);
        HexCoord? origin = GridMutable.GetUnitPosition(targetId);
        if (target is null || !target.IsAlive || !origin.HasValue || distance <= 0)
        {
            return false;
        }

        HexCoord current = origin.Value;
        for (int step = 0; step < distance; step++)
        {
            if (current == towardHex)
            {
                break;
            }

            HexCoord? bestNext = FindBestOpenStepToward(current, towardHex);
            if (!bestNext.HasValue || !GridMutable.TryMove(targetId, bestNext.Value))
            {
                break;
            }

            current = bestNext.Value;
        }

        if (current == origin.Value)
        {
            return false;
        }

        NotifyUnitShifted(targetId, origin.Value, current, wasForced: true);
        return true;
    }

    public Unit? ForgeConstruct(UnitDefId constructDefId, int attackBonus, int hpBonus, int shieldBonus)
    {
        Unit? existing = GetAliveUnits(Faction.Player)
            .Where(u => u.Definition.Id == constructDefId)
            .OrderBy(u => u.Id)
            .FirstOrDefault();

        int forgeTraitShield = TraitSynergyService.GetForgeArmamentShield(_activePlayerTraits);
        int totalShield = Math.Max(0, shieldBonus) + forgeTraitShield;

        if (existing is null)
        {
            if (!_unitCatalog.TryGetValue(constructDefId, out UnitDefinition? constructDef))
            {
                return null;
            }

            HexCoord commanderPos = GridMutable.GetUnitPosition(PlayerCommanderId)
                ?? HexCoord.FromOffset(0, Math.Clamp(GridMutable.Rows / 2, 0, GridMutable.Rows - 1));

            HexCoord? spawnHex = FindNearestOpenPlayerDeployHex(commanderPos)
                ?? GridMutable.FindNearestOpenHex(commanderPos);
            if (!spawnHex.HasValue)
            {
                return null;
            }

            Unit? summoned = SpawnUnitInternal(constructDef, Faction.Player, spawnHex.Value, null, null);
            if (summoned is null)
            {
                return null;
            }

            if (totalShield > 0)
            {
                GrantShield(PlayerCommanderId, summoned.Id, totalShield);
            }

            return summoned;
        }

        BuffUnitStats(existing.Id, bonusAttack: Math.Max(0, attackBonus), bonusMaxHp: Math.Max(0, hpBonus));
        if (totalShield > 0)
        {
            GrantShield(PlayerCommanderId, existing.Id, totalShield);
        }

        existing.RecordForge();
        if (existing.ForgeCount > 0 && existing.ForgeCount % 2 == 0)
        {
            PromoteUnit(existing.Id);
        }

        return existing;
    }

    public void AddPlayerEnergy(double amount)
    {
        if (amount <= 0.0)
        {
            return;
        }

        if (Phase == BattlePhase.Command || _isRealtimeMode)
        {
            AddEnergy(amount);
        }
        else
        {
            BankedEnergyForNextPhase = Math.Min(MaxEnergy, BankedEnergyForNextPhase + (int)Math.Ceiling(amount));
        }
    }

    public void BankPlayerEnergy(int amount)
    {
        if (amount <= 0)
        {
            return;
        }

        if (_isRealtimeMode)
        {
            AddEnergy(amount);
        }
        else
        {
            BankedEnergyForNextPhase = Math.Min(MaxEnergy, BankedEnergyForNextPhase + amount);
        }
    }

    public bool TryTriggerFirstAugmentRefund()
    {
        if (!RefundFirstAugmentPerBattle || FirstAugmentRefundUsed)
        {
            return false;
        }

        FirstAugmentRefundUsed = true;
        AddPlayerEnergy(1);
        DrawPlayerCards(1);
        return true;
    }

    public void MarkFirstAugmentRefundUsed() => TryTriggerFirstAugmentRefund();

    public void RecomputePlayerTraits()
    {
        _activePlayerTraits = TraitSynergyService.ComputeActiveTraits(GetAliveUnits(Faction.Player));
    }

    public int DrawPlayerCards(int count)
    {
        if (count <= 0)
        {
            return 0;
        }

        return Deck.Draw(count, Rng).Count;
    }

    public void EvaluateOutcome()
    {
        if (Outcome != BattleOutcome.InProgress)
        {
            return;
        }

        if (!PlayerCommander.IsAlive)
        {
            Outcome = BattleOutcome.Defeat;
            Phase = BattlePhase.Ended;
            EventBus.Publish(new BattleEndedEvent(CurrentTick, Outcome, 0));
            return;
        }

        bool bossAlive = Encounter.IsBossEncounter && GetAliveUnits(Faction.Enemy).Any(u => u.IsBoss);
        if (Encounter.IsBossEncounter && !bossAlive)
        {
            Outcome = BattleOutcome.Victory;
            Phase = BattlePhase.Ended;
            EventBus.Publish(new BattleEndedEvent(CurrentTick, Outcome, PlayerCommander.CurrentHp));
            return;
        }

        bool anyEnemiesAlive = GetAliveUnits(Faction.Enemy).Count > 0;
        if (!anyEnemiesAlive && _pendingWaveSpawns.Count == 0)
        {
            Outcome = BattleOutcome.Victory;
            Phase = BattlePhase.Ended;
            EventBus.Publish(new BattleEndedEvent(CurrentTick, Outcome, PlayerCommander.CurrentHp));
        }
    }

    private Unit? SpawnUnitInternal(
        UnitDefinition def,
        Faction faction,
        HexCoord position,
        CardInstanceId? sourceCardId,
        int? startingHp,
        int? maxHpOverride = null)
    {
        var unitId = new UnitId(_nextUnitIdValue++);
        if (!GridMutable.TryPlace(unitId, position))
        {
            return null;
        }

        UnitStats? statsOverride = ComputeUnitSpawnStatsOverride(def, faction);

        var unit = new Unit(unitId, def, faction, sourceCardId, startingHp, maxHpOverride, statsOverride);
        _units[unitId] = unit;
        _unitInsertionOrder.Add(unitId);

        if (def.InnateTriggers is not null)
        {
            foreach (TriggerDefinition innate in def.InnateTriggers)
            {
                EventBus.RegisterListener(new DomainTriggerListener(this, _effectRegistry, innate, unit.Id, faction));
            }
        }

        if (faction == Faction.Player)
        {
            if (!unit.IsCommander && Phase == BattlePhase.Command && Outcome == BattleOutcome.InProgress)
            {
                _deployedThisCommandPhase.Add(unit.Id);
            }

            RecomputePlayerTraits();
        }
        else if (faction == Faction.Enemy)
        {
            int enemyShield = SectorScaling.EnemyStartingShieldFlat +
                              (int)Math.Round(unit.Stats.MaxHp * SectorScaling.EnemyStartingShieldPercent);
            if (enemyShield > 0)
            {
                unit.AddShield(enemyShield);
            }
        }

        EventBus.Publish(new UnitDeployedEvent(CurrentTick, unit.Id, def.Id, faction, position));
        return unit;
    }

    private UnitStats? ComputeUnitSpawnStatsOverride(UnitDefinition def, Faction faction)
    {
        if (faction == Faction.Player)
        {
            if (SectorScaling.PlayerOffenseMultiplier <= 1.0)
            {
                return null;
            }

            UnitStats ps = def.BaseStats;
            return ps with
            {
                Attack = ps.Attack > 0 ? Math.Max(1, (int)Math.Round(ps.Attack * SectorScaling.PlayerOffenseMultiplier)) : ps.Attack,
                Flux = ps.Flux > 0 ? Math.Max(1, (int)Math.Round(ps.Flux * SectorScaling.PlayerOffenseMultiplier)) : ps.Flux
            };
        }

        bool isEliteOrBoss = def.UnitClass == UnitClass.Boss ||
                             Encounter.IsBossEncounter ||
                             Encounter.Tier is EncounterTier.Elite or EncounterTier.Boss;
        SectorCombatScaling scaling = SectorScalingPolicy.Compute(ActNumber, FloorIndex, isEliteOrBoss, SectorModifier, BreachDepth);

        bool needsScaling = Math.Abs(scaling.EnemyHpMultiplier - 1.0) > 0.0001 ||
                            Math.Abs(scaling.EnemyDamageMultiplier - 1.0) > 0.0001 ||
                            scaling.EnemyBonusArmor > 0 ||
                            scaling.EnemyBonusHaste > 0.0 ||
                            scaling.EliteBossCooldownMultiplier < 1.0;

        if (!needsScaling)
        {
            return null;
        }

        UnitStats s = def.BaseStats;
        int scaledMaxHp = Math.Max(1, (int)Math.Round(s.MaxHp * scaling.EnemyHpMultiplier));
        int scaledAttack = s.Attack > 0
            ? Math.Max(1, (int)Math.Round(s.Attack * scaling.EnemyDamageMultiplier))
            : s.Attack;
        int scaledFlux = s.Flux > 0
            ? Math.Max(1, (int)Math.Round(s.Flux * scaling.EnemyDamageMultiplier))
            : s.Flux;
        int scaledArmor = s.Armor + scaling.EnemyBonusArmor;

        double scaledHaste = s.Haste + scaling.EnemyBonusHaste;
        if (isEliteOrBoss && scaling.EliteBossCooldownMultiplier is > 0.0 and < 1.0 && scaledHaste > 0.0)
        {
            double baseTicks = TicksPerSecond / scaledHaste;
            double targetTicks = Math.Max(6.0, baseTicks * scaling.EliteBossCooldownMultiplier);
            scaledHaste = Math.Max(scaledHaste, Math.Round(TicksPerSecond / targetTicks, 3));
        }

        return s with
        {
            MaxHp = scaledMaxHp,
            Attack = scaledAttack,
            Flux = scaledFlux,
            Armor = scaledArmor,
            Haste = Math.Round(scaledHaste, 3)
        };
    }

    private void ApplyPulseStartSectorModifierEffects()
    {
        if (SectorScaling.PulseStartManaBonus > 0)
        {
            foreach (Unit unit in GetAliveUnits())
            {
                if (unit.Stats.MaxMana > 0)
                {
                    GrantMana(unit.Id, unit.Id, SectorScaling.PulseStartManaBonus);
                }
            }
        }

        if (PulseNumber == 1 && SectorScaling.OpeningFrontlineStasis > 0)
        {
            foreach (Unit unit in GetAliveUnits())
            {
                if (unit.IsCommander)
                {
                    continue;
                }

                HexCoord? pos = GridMutable.GetUnitPosition(unit.Id);
                if (pos.HasValue)
                {
                    (int col, _) = pos.Value.ToOffset();
                    if (col is >= 2 and <= 4)
                    {
                        ApplyStatus(unit.Id, unit.Id, StatusType.Stasis, SectorScaling.OpeningFrontlineStasis);
                    }
                }
            }
        }
    }

    private void HandleUnitDeath(Unit deadUnit, UnitId? killerId)
    {
        HexCoord lastPos = GridMutable.GetUnitPosition(deadUnit.Id) ?? new HexCoord(0, 0);
        GridMutable.Remove(deadUnit.Id);
        _deployedThisCommandPhase.Remove(deadUnit.Id);

        if (deadUnit.Faction == Faction.Player && deadUnit.SourceCardId.HasValue)
        {
            Deck.HandleDeployedUnitDeath(deadUnit.Id, deadUnit.Definition.Reforming);
        }

        if (deadUnit.Faction == Faction.Enemy && FirstKillEnergyBankPerPulse > 0 && !_firstKillEnergyBankedThisPulse)
        {
            _firstKillEnergyBankedThisPulse = true;
            BankPlayerEnergy(FirstKillEnergyBankPerPulse);
        }

        if (deadUnit.Faction == Faction.Player)
        {
            if (!string.Equals(deadUnit.Definition.Id.Value, "bone_drone", StringComparison.Ordinal))
            {
                int cap = TraitSynergyService.GetSwarmDeathDroneCapPerPulse(_activePlayerTraits);
                if (_swarmDronesSpawnedThisPulse < cap && _unitCatalog.ContainsKey(new UnitDefId("bone_drone")))
                {
                    _swarmDronesSpawnedThisPulse++;
                    SummonUnitNear(new UnitDefId("bone_drone"), Faction.Player, lastPos);
                }
            }

            RecomputePlayerTraits();
        }

        EventBus.Publish(new UnitDiedEvent(CurrentTick, deadUnit.Id, killerId, deadUnit.Faction, lastPos));
    }

    private void ApplyItemsToUnit(Unit unit, IReadOnlyList<ItemDefinition>? items)
    {
        if (items is null || items.Count == 0)
        {
            return;
        }

        for (int i = 0; i < items.Count; i++)
        {
            ItemDefinition item = items[i];
            unit.ApplyItem(item);
            if (item.StartingShield > 0)
            {
                GrantShield(unit.Id, unit.Id, item.StartingShield);
            }

            if (item.GrantedAugmentId.HasValue)
            {
                AttachAugment(unit.Id, item.GrantedAugmentId.Value);
            }
        }
    }

    private void ApplyPulseStartTraitEffects()
    {
        int teamShield = TraitSynergyService.GetPulseStartTeamShield(_activePlayerTraits);
        if (teamShield > 0)
        {
            foreach (Unit ally in GetAliveUnits(Faction.Player))
            {
                GrantShield(PlayerCommanderId, ally.Id, teamShield);
            }
        }

        int enemyStasis = TraitSynergyService.GetChronoPulseStartEnemyStasis(_activePlayerTraits);
        if (enemyStasis > 0)
        {
            foreach (Unit enemy in GetAliveUnits(Faction.Enemy))
            {
                ApplyStatus(PlayerCommanderId, enemy.Id, StatusType.Stasis, enemyStasis);
            }
        }
    }

    private void SpawnScheduledReinforcements(int pulseNumber)
    {
        for (int i = _pendingWaveSpawns.Count - 1; i >= 0; i--)
        {
            EnemySpawnSpec spawn = _pendingWaveSpawns[i];
            if (spawn.SpawnPulse > pulseNumber)
            {
                continue;
            }

            _pendingWaveSpawns.RemoveAt(i);
            if (_unitCatalog.TryGetValue(spawn.UnitDefId, out UnitDefinition? def))
            {
                HexCoord preferred = HexCoord.FromOffset(spawn.Col, spawn.Row);
                HexCoord? dest = GridMutable.IsOccupied(preferred)
                    ? GridMutable.FindNearestOpenHex(preferred)
                    : preferred;

                if (dest.HasValue)
                {
                    SpawnUnitInternal(def, Faction.Enemy, dest.Value, null, null);
                }
            }
        }
    }

    private void ApplySpireEscalation()
    {
        int threshold = Encounter.IsBossEncounter ? 5 : 4;
        if (PulseNumber < threshold)
        {
            return;
        }

        int stacks = PulseNumber - threshold + 1;
        double mult = 1.0 + (stacks * 0.15);
        foreach (Unit enemy in GetAliveUnits(Faction.Enemy))
        {
            enemy.SetEscalationMultiplier(mult);
        }
    }

    private void ApplyKineticShiftBonus(UnitId unitId)
    {
        Unit? unit = GetUnit(unitId);
        if (unit is null || !unit.IsAlive || unit.Faction != Faction.Player)
        {
            return;
        }

        int shiftShield = TraitSynergyService.GetKineticShiftShield(_activePlayerTraits);
        int shiftAtk = TraitSynergyService.GetKineticShiftAttack(_activePlayerTraits);
        if (shiftShield <= 0 && shiftAtk <= 0)
        {
            return;
        }

        _shiftBuffsThisPulse.TryGetValue(unitId, out int count);
        if (count >= MaxShiftBuffsPerUnitPerPulse)
        {
            return;
        }

        _shiftBuffsThisPulse[unitId] = count + 1;
        if (shiftShield > 0)
        {
            GrantShield(unit.Id, unit.Id, shiftShield);
        }

        if (shiftAtk > 0)
        {
            BuffUnitStats(unit.Id, bonusAttack: shiftAtk);
        }
    }

    private void AttachTierTriggerSilently(Unit unit, AugmentDefId triggerId)
    {
        if (!_augmentCatalog.TryGetValue(triggerId, out TriggerDefinition? trigger))
        {
            return;
        }

        for (int i = 0; i < unit.AttachedAugments.Count; i++)
        {
            if (unit.AttachedAugments[i].Id == triggerId)
            {
                return;
            }
        }

        unit.AttachAugment(trigger);
        unit.ApplyEquipmentTriggerStats(trigger);
        if (!string.IsNullOrWhiteSpace(trigger.EventKind) && trigger.Effects.Count > 0)
        {
            EventBus.RegisterListener(new DomainTriggerListener(this, _effectRegistry, trigger, unit.Id, unit.Faction));
        }
    }

    private static AugmentDefId? GetDefaultTier2TriggerId(MovementArchetype archetype) => archetype switch
    {
        MovementArchetype.Bulwark => new AugmentDefId("tier2_bulwark_bastion"),
        MovementArchetype.Vanguard => new AugmentDefId("tier2_vanguard_cleave"),
        MovementArchetype.Skirmisher => new AugmentDefId("tier2_skirmisher_volley"),
        MovementArchetype.PhaseStalker => new AugmentDefId("tier2_stalker_ambush"),
        MovementArchetype.Swarm => new AugmentDefId("tier2_swarm_brood"),
        MovementArchetype.Anchor => new AugmentDefId("tier2_banner_overdrive"),
        _ => null
    };

    private HexCoord? FindBestOpenStepToward(HexCoord current, HexCoord towardHex)
    {
        int currentDist = current.DistanceTo(towardHex);
        HexCoord? best = null;
        int bestDist = currentDist;

        foreach (HexCoord neighbor in GridMutable.GetValidNeighbors(current))
        {
            if (GridMutable.IsOccupied(neighbor))
            {
                continue;
            }

            int dist = neighbor.DistanceTo(towardHex);
            if (dist < bestDist ||
                (dist == bestDist && dist < currentDist && best.HasValue && neighbor.CompareTo(best.Value) < 0))
            {
                best = neighbor;
                bestDist = dist;
            }
        }

        return best;
    }

    private static HexCoord ResolvePushDirection(HexCoord awayFromHex, HexCoord targetHex, Faction targetFaction)
    {
        if (awayFromHex == targetHex)
        {
            return targetFaction == Faction.Enemy ? new HexCoord(1, 0) : new HexCoord(-1, 0);
        }

        int dq = targetHex.Q - awayFromHex.Q;
        int dr = targetHex.R - awayFromHex.R;
        int ds = targetHex.S - awayFromHex.S;

        HexCoord bestDir = HexCoord.Directions[0];
        int bestDot = int.MinValue;
        for (int i = 0; i < HexCoord.Directions.Length; i++)
        {
            HexCoord dir = HexCoord.Directions[i];
            int dot = (dq * dir.Q) + (dr * dir.R) + (ds * dir.S);
            if (dot > bestDot)
            {
                bestDot = dot;
                bestDir = dir;
            }
        }

        return bestDir;
    }

    private HexCoord? FindNearestOpenPlayerDeployHex(HexCoord anchor)
    {
        HexCoord? best = null;
        int bestDist = int.MaxValue;

        foreach (HexCoord hex in GridMutable.AllHexes)
        {
            if (!IsValidPlayerDeployHex(hex))
            {
                continue;
            }

            int dist = anchor.DistanceTo(hex);
            if (dist < bestDist ||
                (dist == bestDist && best.HasValue && hex.CompareTo(best.Value) < 0))
            {
                best = hex;
                bestDist = dist;
            }
        }

        return best;
    }
}
