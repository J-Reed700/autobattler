using AstralBreach.Domain.Battle.Scaling;
using AstralBreach.Domain.Battle.Setup;
using AstralBreach.Domain.Battle.Spawning;
using AstralBreach.Domain.Battle.Telemetry;
using AstralBreach.Domain.Battle.Units;
using AstralBreach.Domain.Combat;
using AstralBreach.Domain.Combat.Entities;
using AstralBreach.Domain.Combat.Statuses;
using AstralBreach.Domain.Combat.Threat;
using AstralBreach.Domain.Combat.Traits;
using AstralBreach.Domain.Combat.ValueObjects;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Content.Stats;
using AstralBreach.Domain.Deck;
using AstralBreach.Domain.Events;
using AstralBreach.Domain.Primitives;
using AstralBreach.Domain.Spatial;

namespace AstralBreach.Domain.Battle;

/// <summary>
/// Aggregate root of one Astral Breach battle, and the one way in for every command on it: the battle modes, card
/// play, the combat tick and every effect act through it. Each rule lives in a collaborator; the aggregate holds the
/// order in which the rules of a command run, and once the command is done delivers its events and judges the battle.
/// </summary>
public sealed class BattleAggregate : IBattleCombatContext
{
    public const int DefaultPulseDurationTicks = Battle.Timeline.BattleTimeline.DefaultPulseDurationTicks;
    public const int OpeningCommandEnergy = Economy.CommandEconomy.OpeningCommandEnergy;
    public const int OpeningHandDrawCount = Economy.CommandEconomy.OpeningHandDrawCount;
    public const int BaseCommandEnergy = Economy.CommandEconomy.BaseCommandEnergy;
    public const int BaseHandDrawCount = Economy.CommandEconomy.BaseHandDrawCount;
    public const int MaxShiftBuffsPerUnitPerPulse = Movement.UnitShifts.MaxBuffsPerUnitPerPulse;

    private readonly BattleServices _services;
    private readonly BattleSetup _setup;
    private readonly BattleAssembly _a;

    /// <summary>
    /// Sets the battle up and opens it: the standing triggers listen, the commander takes the field equipped, the
    /// first pulse's enemies arrive, and the opening's events are delivered.
    /// </summary>
    public BattleAggregate(BattleServices services, BattleSetup setup)
    {
        _services = services ?? throw new ArgumentNullException(nameof(services));
        _setup = setup ?? throw new ArgumentNullException(nameof(setup));
        _a = BattleAssembly.Create(this, services, setup);
        OpenBattle();
    }

    public IHexGridReadOnly Grid => _services.Grid;
    public IDeckView Deck => _services.Deck;

    /// <summary>The deck the battle itself plays cards from.</summary>
    internal DeckAggregate PlayableDeck => _services.Deck;
    public IDomainEventBus EventBus => _services.EventBus;
    public IRandomNumberGenerator Rng => _services.Rng;
    public IReadOnlyList<IStatusEffectHandler> StatusHandlers => _services.StatusHandlers;
    public EncounterDefinition Encounter => _setup.Encounter;
    public int BreachDepth => _setup.Sector.BreachDepth;
    public int ActNumber => _setup.Sector.ActNumber;
    public int FloorIndex => _setup.Sector.FloorIndex;
    public SectorModifier SectorModifier => _setup.Sector.Modifier;
    public SectorCombatScaling SectorScaling => _a.SectorScaling;
    public DoctrineDefinition? Doctrine => _setup.Doctrine;
    public UnitId PlayerCommanderId => _a.PlayerCommanderId;
    public IReadOnlyThreatTable Threat => _a.Threat;

    /// <summary>Computes the immutable causal combat telemetry summary for this battle up to the current tick.</summary>
    public BattleTelemetrySummary BuildTelemetrySummary() => _a.Telemetry.BuildSummary();

    internal void LockTarget(UnitId actorId, UnitId targetId) => _a.Threat.LockTarget(actorId, targetId);

    public int CurrentTick => _a.Timeline.CurrentTick;
    public int PulseNumber => _a.Timeline.PulseNumber;
    public int PulseTicksRemaining => _a.Timeline.PulseTicksRemaining;
    public BattlePhase Phase => _a.Timeline.Phase;
    public BattleOutcome Outcome => _a.Timeline.Outcome;
    public double Energy => _a.Economy.Energy;
    public int MaxEnergy => _a.Economy.MaxEnergy;
    public int BankedEnergyForNextPhase => _a.Economy.BankedForNextPhase;
    public bool FirstAugmentRefundUsed => _a.Economy.FirstAugmentRefundUsed;
    public int Stars => _a.Economy.Stars;
    public BattlePolarity Polarity => _a.Tide.Polarity;
    public int Conduit => _a.Tide.Conduit;
    public int ConduitOnPolarityShift => _a.Relics.ConduitOnPolarityShift;
    public bool PreserveUnspentEnergy => _a.Relics.PreserveUnspentEnergy;
    public int BonusEnergyPerPhase => _a.Relics.BonusEnergyPerPhase;
    public int BonusDrawPerPhase => _a.Relics.BonusDrawPerPhase;
    public int FirstKillEnergyBankPerPulse => _a.Relics.FirstKillEnergyBankPerPulse;
    public bool RefundFirstAugmentPerBattle => _a.Relics.RefundFirstAugmentPerBattle;
    public TraitSynergies SynergiesOf(Faction side) => _a.Synergies.For(side);
    public int TotalWaves => _a.Waves.TotalWaves;
    public int CurrentWave => _a.Waves.CurrentWave(PulseNumber);
    public int? NextWavePulse => _a.Waves.NextWavePulse;
    public int NextWaveCount => _a.Waves.NextWaveCount;
    public IReadOnlyList<EnemySpawnSpec> PendingWaveSpawns => _a.Waves.Pending;
    public IReadOnlyList<SkippedSpawn> SkippedWaveSpawns => _a.Waves.Skipped;
    public UnitId? DoctrineBearerId => _a.Waves.DoctrineBearerId;
    public bool CommanderStepAvailable => _a.CommanderStep.IsAvailable(Outcome, Phase);

    public Unit PlayerCommander => _a.Roster.Get(PlayerCommanderId);

    public Unit GetUnit(UnitId id) => _a.Roster.Get(id);

    /// <summary>
    /// How far promoted <paramref name="unit"/> shows: its own stage, and for the enemy the encounter features, at least
    /// the stage the encounter shows it at. Only the art reads it; combat reads the unit's own stage.
    /// </summary>
    public PromotionStage ShownPromotion(Unit unit)
    {
        ArgumentNullException.ThrowIfNull(unit);
        return unit.Faction switch
        {
            Faction.Player => unit.Stage,
            Faction.Enemy => EncounterTierRules.Features(Encounter.Tier, unit.Definition.Profile.UnitClass, bearsDoctrine: DoctrineBearerId == unit.Id)
                ? PromotionStages.Furthest(unit.Stage, EncounterTierRules.FeaturedStage(Encounter.Tier, ActNumber, BreachDepth, SectorModifier))
                : unit.Stage,
            _ => throw new ArgumentOutOfRangeException(nameof(unit), unit.Faction, "A unit fights for the player or the enemy.")
        };
    }

    public IReadOnlyList<Unit> LivingNeighbours(HexCoord hex, Faction faction) => _a.Roster.LivingNeighbours(hex, faction);

    /// <summary>Every unit placed, alive or dead, in id order; <see cref="GetAliveUnits"/> drops the fallen and keeps arrival order.</summary>
    public IReadOnlyList<Unit> GetAllUnits() => _a.Roster.GetAll();

    public IReadOnlyList<Unit> GetAliveUnits(Faction? faction = null) => _a.Roster.GetAlive(faction);

    /// <summary>The player's commander while it lives; the enemy's is its first living boss or commander.</summary>
    public Unit? GetCommander(Faction faction) => faction switch
    {
        Faction.Player => PlayerCommander.IsAlive ? PlayerCommander : null,
        Faction.Enemy => _a.Roster.EnemyLeader(),
        _ => throw new ArgumentOutOfRangeException(nameof(faction), faction, "A unit fights for the player or the enemy."),
    };

    public bool IsValidPlayerDeployZoneHex(HexCoord coord, UnitId? ignoringUnitId = null) => _a.Zone.Contains(coord, ignoringUnitId);
    public bool IsValidPlayerDeployHex(HexCoord coord) => _a.Zone.IsOpen(coord);
    public bool CanRepositionUnit(UnitId unitId) => _a.Repositioning.CanReposition(unitId);
    public bool IsValidRepositionDestination(UnitId unitId, HexCoord destination) => _a.Repositioning.IsValidDestination(unitId, destination);

    public bool TryRepositionUnit(UnitId unitId, HexCoord destination)
    {
        if (!_a.Repositioning.TryReposition(unitId, destination))
        {
            return false;
        }

        EvaluateOutcome();
        return true;
    }

    /// <summary>Opens a Command Phase on a battle still on: the commander may step again, and the player is dealt in.</summary>
    public void BeginCommandPhase()
    {
        if (!_a.Timeline.IsInProgress)
        {
            return;
        }

        _a.Timeline.BeginCommandPhase();
        _a.CommanderStep.Refresh();
        _a.Repositioning.ClearPhase();
        _a.Economy.BeginCommandPhase();
    }

    public void BeginClashPulse(int pulseDurationTicks)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(pulseDurationTicks);
        if (!_a.Timeline.IsInProgress)
        {
            return;
        }

        _a.Timeline.BeginClashPulse(pulseDurationTicks);
        IReadOnlyList<Unit> arrived = _a.PulseStart.Start(PlayerCommanderId);
        _a.BossPhases.ApplyActiveOrderToWave(arrived);
        _a.PulseOpening.StaggerCooldowns();
        AnnouncePulse();
    }

    /// <summary>Ends the clash and, once its end is delivered and judged, opens the next Command Phase if the battle is still on.</summary>
    public void EndClashPulse()
    {
        if (!_a.Timeline.IsInProgress)
        {
            return;
        }

        EventBus.Publish(new PulseEndedEvent(CurrentTick, PulseNumber));
        EvaluateOutcome();
        BeginCommandPhase();
    }

    /// <summary>Turns the battle into one long clash, which the player plays into with its opening energy and hand.</summary>
    public void EnterRealtimeMode(double startingEnergy)
    {
        _a.Timeline.EnterRealtime();
        _a.PulseStart.StartRealtime();
        _a.Economy.StartRealtime(startingEnergy);
        AnnouncePulse();
    }

    public void AdvanceRealtimeWavePulse()
    {
        if (!_a.Timeline.IsInProgress)
        {
            return;
        }

        _a.Timeline.AdvanceRealtimePulse();
        IReadOnlyList<Unit> arrived = _a.PulseStart.Start(PlayerCommanderId);
        _a.BossPhases.ApplyActiveOrderToWave(arrived);
        AnnouncePulse();
    }

    public void AddEnergy(double delta) => _a.Economy.Add(delta);

    public bool TrySpendEnergy(int cost)
    {
        if (cost < 0 || !EnergyAffordability.Covers(Energy, cost))
        {
            return false;
        }

        _a.Economy.Spend(cost);
        return true;
    }

    /// <summary>The commander's one step per Command Phase, while the battle is on: onto an open hex next to it.</summary>
    public bool CanMoveCommanderTo(HexCoord destination) =>
        _a.CommanderStep.CanStepTo(Outcome, Phase, _services.Grid, PlayerCommanderId, destination);

    public bool TryMoveCommanderOneHex(HexCoord destination)
    {
        HexCoord? origin = _a.CommanderStep.TryTake(Outcome, Phase, _services.Grid, PlayerCommanderId, destination);
        if (!origin.HasValue)
        {
            return false;
        }

        EventBus.Publish(new UnitMovedEvent(CurrentTick, PlayerCommanderId, origin.Value, destination));
        EvaluateOutcome();
        return true;
    }

    /// <summary>Whether the battle's unit catalog holds a unit, as content validation keeps every unit a card deploys.</summary>
    public bool HoldsUnit(UnitDefId unitDefId) => _a.Units.Contains(unitDefId);
    /// <summary>Whether the battle's augment catalog holds an augment, as content validation keeps every augment a card attaches.</summary>
    public bool HoldsAugment(AugmentDefId augmentDefId) => _a.Augments.Contains(augmentDefId);

    /// <summary>
    /// Deploys the unit a card names with the card's upgrades, starting tier, enchantment and items; null when its hex
    /// is refused. A unit missing from the catalog is a fault.
    /// </summary>
    public Unit? TryDeployUnitFromCard(
        UnitDefId unitDefId,
        Faction faction,
        HexCoord position,
        CardInstanceId sourceCardId,
        DeployedCardLoadout loadout)
    {
        ArgumentNullException.ThrowIfNull(loadout);
        Unit? unit = _a.Spawner.TrySpawn(UnitArrival.FromCard(_a.Units.Get(unitDefId), faction, position, sourceCardId, loadout.StartingTier));
        if (unit is not null)
        {
            _a.Loadouts.ApplyCard(unit, loadout.UpgradeLevel, loadout.Enchantment);
            _a.Loadouts.ApplyItems(unit, loadout.EquippedItems);
        }

        EventBus.Flush();
        return unit;
    }

    public bool TryPromoteUnit(UnitId unitId) => _a.Promotions.TryPromote(unitId);

    /// <summary>
    /// Promotes a living unit using a unit card's starting tier, upgrades, enchantment and items; false when the unit
    /// is dead or off the board.
    /// </summary>
    public bool TryPromoteUnitFromCard(UnitId unitId, DeployedCardLoadout loadout)
    {
        ArgumentNullException.ThrowIfNull(loadout);
        if (!_a.Promotions.TryPromoteFromCard(unitId, loadout.StartingTier))
        {
            return false;
        }

        Unit unit = _a.Roster.Get(unitId);
        _a.Loadouts.ApplyCard(unit, loadout.UpgradeLevel, loadout.Enchantment);
        _a.Loadouts.ApplyItems(unit, loadout.EquippedItems);
        EventBus.Flush();
        return true;
    }

    public void AdvanceTickCounters()
    {
        _a.Timeline.AdvanceTick();
        _a.Threat.DecayTick();
    }
    public bool TryMoveUnit(UnitId unitId, HexCoord destination) => _a.Movement.TryMove(unitId, destination);
    public bool TryBlinkUnit(UnitId unitId, HexCoord destination) => _a.Movement.TryBlink(unitId, destination);

    public DamageResult DealDamage(UnitId? sourceId, UnitId targetId, int rawAmount, DamageType damageType, DamageOrigin origin) =>
        _a.Damage.Deal(sourceId, targetId, rawAmount, damageType, origin);

    public void GrantShield(UnitId? sourceId, UnitId targetId, int rawAmount) => _a.Effects.GrantShield(sourceId, targetId, rawAmount);
    public void HealUnit(UnitId? sourceId, UnitId targetId, int rawAmount) => _a.Effects.Heal(sourceId, targetId, rawAmount);
    public double GrantMana(UnitId? sourceId, UnitId targetId, double amount) => _a.Effects.GrantMana(sourceId, targetId, amount);
    public double DrainMana(UnitId? sourceId, UnitId targetId, double amount) => _a.Effects.DrainMana(sourceId, targetId, amount);
    public void ApplyStatus(UnitId? sourceId, UnitId targetId, StatusType status, int stacks) => _a.Effects.ApplyStatus(sourceId, targetId, status, stacks);
    public void BuffUnitStats(UnitId targetId, StatModifier modifier) => _a.Effects.BuffStats(targetId, modifier);
    public void StripAllShield(UnitId targetId) => _a.Effects.StripAllShield(targetId);
    public void CleanseUnitStatuses(UnitId targetId) => _a.Effects.CleanseStatuses(targetId);
    public Unit? TrySummonUnitNear(UnitDefId unitDefId, Faction faction, HexCoord anchor) => _a.Summons.SummonNear(unitDefId, faction, anchor);

    public bool TryAttachAugment(UnitId targetUnitId, AugmentDefId augmentDefId) =>
        _a.Attachments.TryAttach(_a.Roster.Get(targetUnitId), augmentDefId);

    public void AddStars(int amount) => _a.Economy.AddStars(amount);

    public bool TrySpendStars(int amount)
    {
        if (amount < 0 || !StarAffordability.Covers(Stars, amount))
        {
            return false;
        }

        _a.Economy.SpendStars(amount);
        return true;
    }

    public void AddConduit(int amount) => _a.Tide.AddConduit(amount);
    public void ShiftPolarity(int bonusConduit) => _a.Tide.Shift(bonusConduit, PlayerCommanderId);
    public void NotifyUnitShifted(UnitId unitId, HexCoord from, HexCoord to, bool wasForced) => _a.Shifts.Notify(unitId, from, to, wasForced);
    public bool TrySwapUnits(UnitId unitA, UnitId unitB) => _a.Movement.TrySwap(unitA, unitB);
    public bool TryDashUnitToward(UnitId unitId, HexCoord towardHex, int maxSteps) => _a.Movement.TryDashToward(unitId, towardHex, maxSteps);

    public void KnockbackUnit(
        UnitId? sourceId,
        UnitId targetId,
        HexCoord awayFromHex,
        int distance,
        int collisionDamage,
        StatusType? collisionStatus = null,
        int collisionStatusStacks = 0) =>
        _a.Knockback.Knockback(sourceId, targetId, awayFromHex, distance, collisionDamage, collisionStatus, collisionStatusStacks);

    public bool TryPullUnitToward(UnitId targetId, HexCoord towardHex, int distance) => _a.Movement.TryPullToward(targetId, towardHex, distance);
    public void DespawnUnit(UnitId targetId) => _a.Despawner.Despawn(targetId);
    public bool TryRelocateUnit(UnitId targetId, RelocateStrategy strategy) => _a.Relocation.TryRelocate(targetId, strategy);

    public void ForgeConstruct(UnitDefId constructDefId, int attackBonus, int hpBonus, int shieldBonus) =>
        _a.Forge.Forge(constructDefId, attackBonus, hpBonus, shieldBonus, PlayerCommanderId);

    /// <summary>
    /// Deals one card to a real-time hand that has fallen short of its draw size, as the realtime clock reaches a refill.
    /// </summary>
    public void RefillRealtimeHand() => _a.Economy.RefillRealtimeHand();

    public void AddPlayerEnergy(double amount) => _a.Economy.AddPlayerEnergy(amount);
    public void BankPlayerEnergy(int amount) => _a.Economy.Bank(amount);
    public bool TryTriggerFirstAugmentRefund() => _a.Economy.TryRefundFirstAugment();
    public void DrawPlayerCards(int count) => _a.Economy.DrawCards(count);

    /// <summary>Delivers the events raised so far, then ends the battle if what they set off has lost or won it.</summary>
    public void EvaluateOutcome() => _a.EndConditions.Judge(PlayerCommander);

    /// <summary>
    /// Equips the commander and shields it with the relics', brings in the first pulse's enemies and delivers the
    /// opening's events. The commander's id is known by then, as listeners may ask for it. Every arrival and fall of
    /// a unit has counted its side's synergies already.
    /// </summary>
    private void OpenBattle()
    {
        _a.Loadouts.ApplyItems(PlayerCommander, _setup.Commander.Items);
        GrantShield(PlayerCommanderId, PlayerCommanderId, _a.Relics.StartingCommanderShield);
        _a.Waves.SpawnOpening();
        EventBus.Flush();
    }

    /// <summary>Reports the pulse open, then judges the battle once everything the pulse's start set off is delivered.</summary>
    private void AnnouncePulse()
    {
        EventBus.Publish(new PulseStartedEvent(CurrentTick, PulseNumber));
        EvaluateOutcome();
    }
}
