using AstralBreach.Domain.Battle.Augments;
using AstralBreach.Domain.Battle.Damage;
using AstralBreach.Domain.Battle.Deployment;
using AstralBreach.Domain.Battle.Economy;
using AstralBreach.Domain.Battle.Movement;
using AstralBreach.Domain.Battle.Outcome;
using AstralBreach.Domain.Battle.Polarity;
using AstralBreach.Domain.Battle.Pulses;
using AstralBreach.Domain.Battle.Scaling;
using AstralBreach.Domain.Battle.Setup;
using AstralBreach.Domain.Battle.Spawning;
using AstralBreach.Domain.Battle.Timeline;
using AstralBreach.Domain.Battle.Units;
using AstralBreach.Domain.Combat;
using AstralBreach.Domain.Combat.Entities;
using AstralBreach.Domain.Combat.Statuses;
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
    public const int DefaultPulseDurationTicks = BattleTimeline.DefaultPulseDurationTicks;
    public const int OpeningCommandEnergy = CommandEconomy.OpeningCommandEnergy;
    public const int OpeningHandDrawCount = CommandEconomy.OpeningHandDrawCount;
    public const int BaseCommandEnergy = CommandEconomy.BaseCommandEnergy;
    public const int BaseHandDrawCount = CommandEconomy.BaseHandDrawCount;
    public const int MaxShiftBuffsPerUnitPerPulse = UnitShifts.MaxBuffsPerUnitPerPulse;

    private readonly BattleServices _services;
    private readonly BattleSetup _setup;
    private readonly BattleTimeline _timeline = new();
    private readonly CommanderStep _commanderStep = new();
    private readonly BattleRoster _roster;
    private readonly BattleSynergies _synergies;
    private readonly UnitEffects _effects;
    private readonly RelicPassives _relics;
    private readonly CommandEconomy _economy;
    private readonly PolarityTide _tide;
    private readonly PlayerDeployZone _zone;
    private readonly Repositioning _repositioning;
    private readonly UnitCatalog _units;
    private readonly AugmentCatalog _augments;
    private readonly UnitSpawner _spawner;
    private readonly UnitSummons _summons;
    private readonly EnemyWaves _waves;
    private readonly UnitPromotions _promotions;
    private readonly AugmentAttachments _attachments;
    private readonly UnitLoadouts _loadouts;
    private readonly ForgeConstructs _forge;
    private readonly UnitShifts _shifts;
    private readonly UnitMovement _movement;
    private readonly DamageResolver _damage;
    private readonly UnitKnockback _knockback;
    private readonly PulseOpening _pulseOpening;
    private readonly PulseStart _pulseStart;
    private readonly EndConditions _endConditions;

    /// <summary>
    /// Sets the battle up and opens it: the standing triggers listen, the commander takes the field equipped, the
    /// first pulse's enemies arrive, and the opening's events are delivered.
    /// </summary>
    public BattleAggregate(BattleServices services, BattleSetup setup)
    {
        _services = services ?? throw new ArgumentNullException(nameof(services));
        _setup = setup ?? throw new ArgumentNullException(nameof(setup));
        IDomainEventBus bus = services.EventBus;
        _roster = new BattleRoster(services.Grid);
        _synergies = new BattleSynergies(_roster);
        var reaches = new FoeReaches(_roster);
        _effects = new UnitEffects(_roster, _synergies, _timeline, bus);
        _relics = RelicPassives.Of(setup.Relics, CommandEconomy.DefaultMaxEnergy);
        _economy = new CommandEconomy(_relics, _roster, _timeline, services.Deck, services.Rng);
        _tide = new PolarityTide(_relics, _roster, _synergies, reaches, _effects, _timeline, bus);
        _zone = new PlayerDeployZone(_roster);
        _repositioning = new Repositioning(_roster, _zone, _timeline, bus);
        var scaling = new SectorSpawnScaling(setup.Sector, setup.Encounter.IsEliteOrBoss);
        SectorScaling = scaling.ForBattle;
        var triggers = new BattleTriggers(this, services.EffectExecutor, bus);
        _spawner = new UnitSpawner(_roster, scaling, triggers, _repositioning, _synergies, _timeline, bus);
        _units = new UnitCatalog(setup.UnitCatalog);
        _summons = new UnitSummons(_units, _roster, _spawner);
        var doctrine = new EncounterDoctrine(setup.Doctrine, setup.Encounter.Spawns);
        _waves = new EnemyWaves(setup.Encounter.Spawns, setup.Sector.DepthModifiers, doctrine, _units, _roster, _spawner);
        var swarm = new SwarmSummons(_synergies, _summons, _units);
        _augments = new AugmentCatalog(setup.AugmentCatalog);
        var fitter = new AugmentFitter(triggers);
        _promotions = new UnitPromotions(_augments, fitter, _roster, _timeline, bus);
        _attachments = new AugmentAttachments(_augments, fitter, _effects, _synergies, _promotions, _timeline, bus);
        _loadouts = new UnitLoadouts(_effects, _attachments);
        _forge = new ForgeConstructs(_units, _roster, _zone, _spawner, _effects, _synergies, _promotions);
        _shifts = new UnitShifts(_roster, _synergies, _effects, _timeline, bus);
        _movement = new UnitMovement(_roster, _shifts, _timeline, bus);
        var deaths = new UnitDeaths(_roster, _repositioning, _economy, swarm, _synergies, _timeline, bus);
        _damage = new DamageResolver(_roster, new DamageBonuses(_synergies, services.Rng), _effects, deaths, _timeline, bus);
        _knockback = new UnitKnockback(_roster, _synergies, _shifts, _effects, _damage);
        _pulseOpening = new PulseOpening(setup.Encounter.IsBossEncounter, SectorScaling, _roster, _synergies, reaches, _effects, _timeline);
        _pulseStart = new PulseStart([_economy, swarm, _shifts], _tide, _economy, _synergies, _waves, _pulseOpening, _timeline);
        _endConditions = new EndConditions(setup.Encounter.IsBossEncounter, _roster, _waves, _timeline, bus);
        triggers.RegisterStanding(services.StatusHandlers, setup.Relics);
        PlayerCommanderId = _spawner.DeployCommander(setup.Commander, _zone.CommanderStart).Id;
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
    public SectorCombatScaling SectorScaling { get; }
    public DoctrineDefinition? Doctrine => _setup.Doctrine;
    public UnitId PlayerCommanderId { get; }

    public int CurrentTick => _timeline.CurrentTick;
    public int PulseNumber => _timeline.PulseNumber;
    public int PulseTicksRemaining => _timeline.PulseTicksRemaining;
    public BattlePhase Phase => _timeline.Phase;
    public BattleOutcome Outcome => _timeline.Outcome;
    public double Energy => _economy.Energy;
    public int MaxEnergy => _economy.MaxEnergy;
    public int BankedEnergyForNextPhase => _economy.BankedForNextPhase;
    public bool FirstAugmentRefundUsed => _economy.FirstAugmentRefundUsed;
    public int Stars => _economy.Stars;
    public BattlePolarity Polarity => _tide.Polarity;
    public int Conduit => _tide.Conduit;
    public int ConduitOnPolarityShift => _relics.ConduitOnPolarityShift;
    public bool PreserveUnspentEnergy => _relics.PreserveUnspentEnergy;
    public int BonusEnergyPerPhase => _relics.BonusEnergyPerPhase;
    public int BonusDrawPerPhase => _relics.BonusDrawPerPhase;
    public int FirstKillEnergyBankPerPulse => _relics.FirstKillEnergyBankPerPulse;
    public bool RefundFirstAugmentPerBattle => _relics.RefundFirstAugmentPerBattle;
    public TraitSynergies SynergiesOf(Faction side) => _synergies.For(side);
    public int TotalWaves => _waves.TotalWaves;
    public int CurrentWave => _waves.CurrentWave(PulseNumber);
    public int? NextWavePulse => _waves.NextWavePulse;
    public int NextWaveCount => _waves.NextWaveCount;
    public IReadOnlyList<EnemySpawnSpec> PendingWaveSpawns => _waves.Pending;
    public IReadOnlyList<SkippedSpawn> SkippedWaveSpawns => _waves.Skipped;
    public UnitId? DoctrineBearerId => _waves.DoctrineBearerId;
    public bool CommanderStepAvailable => _commanderStep.IsAvailable(Outcome, Phase);

    public Unit PlayerCommander => _roster.Get(PlayerCommanderId);

    public Unit GetUnit(UnitId id) => _roster.Get(id);
    public IReadOnlyList<Unit> LivingNeighbours(HexCoord hex, Faction faction) => _roster.LivingNeighbours(hex, faction);

    /// <summary>Every unit placed, alive or dead, in id order; <see cref="GetAliveUnits"/> drops the fallen and keeps arrival order.</summary>
    public IReadOnlyList<Unit> GetAllUnits() => _roster.GetAll();

    public IReadOnlyList<Unit> GetAliveUnits(Faction? faction = null) => _roster.GetAlive(faction);

    /// <summary>The player's commander while it lives; the enemy's is its first living boss or commander.</summary>
    public Unit? GetCommander(Faction faction) => faction switch
    {
        Faction.Player => PlayerCommander.IsAlive ? PlayerCommander : null,
        Faction.Enemy => _roster.EnemyLeader(),
        _ => throw new ArgumentOutOfRangeException(nameof(faction), faction, "A unit fights for the player or the enemy."),
    };

    public bool IsValidPlayerDeployZoneHex(HexCoord coord, UnitId? ignoringUnitId = null) => _zone.Contains(coord, ignoringUnitId);
    public bool IsValidPlayerDeployHex(HexCoord coord) => _zone.IsOpen(coord);
    public bool CanRepositionUnit(UnitId unitId) => _repositioning.CanReposition(unitId);
    public bool IsValidRepositionDestination(UnitId unitId, HexCoord destination) => _repositioning.IsValidDestination(unitId, destination);

    public bool TryRepositionUnit(UnitId unitId, HexCoord destination)
    {
        if (!_repositioning.TryReposition(unitId, destination))
        {
            return false;
        }

        EvaluateOutcome();
        return true;
    }

    /// <summary>Opens a Command Phase on a battle still on: the commander may step again, and the player is dealt in.</summary>
    public void BeginCommandPhase()
    {
        if (!_timeline.IsInProgress)
        {
            return;
        }

        _timeline.BeginCommandPhase();
        _commanderStep.Refresh();
        _repositioning.ClearPhase();
        _economy.BeginCommandPhase();
    }

    public void BeginClashPulse(int pulseDurationTicks)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(pulseDurationTicks);
        if (!_timeline.IsInProgress)
        {
            return;
        }

        _timeline.BeginClashPulse(pulseDurationTicks);
        _pulseStart.Start(PlayerCommanderId);
        _pulseOpening.StaggerCooldowns();
        AnnouncePulse();
    }

    /// <summary>Ends the clash and, once its end is delivered and judged, opens the next Command Phase if the battle is still on.</summary>
    public void EndClashPulse()
    {
        if (!_timeline.IsInProgress)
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
        _timeline.EnterRealtime();
        _pulseStart.StartRealtime();
        _economy.StartRealtime(startingEnergy);
        AnnouncePulse();
    }

    public void AdvanceRealtimeWavePulse()
    {
        if (!_timeline.IsInProgress)
        {
            return;
        }

        _timeline.AdvanceRealtimePulse();
        _pulseStart.Start(PlayerCommanderId);
        AnnouncePulse();
    }

    public void AddEnergy(double delta) => _economy.Add(delta);

    public bool TrySpendEnergy(int cost)
    {
        if (cost < 0 || !EnergyAffordability.Covers(Energy, cost))
        {
            return false;
        }

        _economy.Spend(cost);
        return true;
    }

    /// <summary>The commander's one step per Command Phase, while the battle is on: onto an open hex next to it.</summary>
    public bool CanMoveCommanderTo(HexCoord destination) =>
        _commanderStep.CanStepTo(Outcome, Phase, _services.Grid, PlayerCommanderId, destination);

    public bool TryMoveCommanderOneHex(HexCoord destination)
    {
        HexCoord? origin = _commanderStep.TryTake(Outcome, Phase, _services.Grid, PlayerCommanderId, destination);
        if (!origin.HasValue)
        {
            return false;
        }

        EventBus.Publish(new UnitMovedEvent(CurrentTick, PlayerCommanderId, origin.Value, destination));
        EvaluateOutcome();
        return true;
    }

    /// <summary>Whether the battle's unit catalog holds a unit, as content validation keeps every unit a card deploys.</summary>
    public bool HoldsUnit(UnitDefId unitDefId) => _units.Contains(unitDefId);
    /// <summary>Whether the battle's augment catalog holds an augment, as content validation keeps every augment a card attaches.</summary>
    public bool HoldsAugment(AugmentDefId augmentDefId) => _augments.Contains(augmentDefId);

    /// <summary>
    /// Deploys the unit a card names with the card's upgrades, enchantment and items; null when its hex is refused. A
    /// unit missing from the catalog is a fault.
    /// </summary>
    public Unit? TryDeployUnitFromCard(
        UnitDefId unitDefId, Faction faction, HexCoord position, CardInstanceId sourceCardId,
        int cardUpgradeLevel, CardEnchantmentDefinition? enchantment, IReadOnlyList<ItemDefinition> equippedItems)
    {
        Unit? unit = _spawner.TrySpawn(UnitArrival.FromCard(_units.Get(unitDefId), faction, position, sourceCardId));
        if (unit is not null)
        {
            _loadouts.ApplyCard(unit, cardUpgradeLevel, enchantment);
            _loadouts.ApplyItems(unit, equippedItems);
        }

        EventBus.Flush();
        return unit;
    }

    public bool TryPromoteUnit(UnitId unitId) => _promotions.TryPromote(unitId);
    public void AdvanceTickCounters() => _timeline.AdvanceTick();
    public bool TryMoveUnit(UnitId unitId, HexCoord destination) => _movement.TryMove(unitId, destination);
    public bool TryBlinkUnit(UnitId unitId, HexCoord destination) => _movement.TryBlink(unitId, destination);

    public DamageResult DealDamage(UnitId? sourceId, UnitId targetId, int rawAmount, DamageType damageType, DamageOrigin origin) =>
        _damage.Deal(sourceId, targetId, rawAmount, damageType, origin);

    public void GrantShield(UnitId? sourceId, UnitId targetId, int rawAmount) => _effects.GrantShield(sourceId, targetId, rawAmount);
    public void HealUnit(UnitId? sourceId, UnitId targetId, int rawAmount) => _effects.Heal(sourceId, targetId, rawAmount);
    public double GrantMana(UnitId? sourceId, UnitId targetId, double amount) => _effects.GrantMana(sourceId, targetId, amount);
    public double DrainMana(UnitId? sourceId, UnitId targetId, double amount) => _effects.DrainMana(sourceId, targetId, amount);
    public void ApplyStatus(UnitId? sourceId, UnitId targetId, StatusType status, int stacks) => _effects.ApplyStatus(sourceId, targetId, status, stacks);
    public void BuffUnitStats(UnitId targetId, StatModifier modifier) => _effects.BuffStats(targetId, modifier);
    public void StripAllShield(UnitId targetId) => _effects.StripAllShield(targetId);
    public void CleanseUnitStatuses(UnitId targetId) => _effects.CleanseStatuses(targetId);
    public Unit? TrySummonUnitNear(UnitDefId unitDefId, Faction faction, HexCoord anchor) => _summons.SummonNear(unitDefId, faction, anchor);

    public bool TryAttachAugment(UnitId targetUnitId, AugmentDefId augmentDefId) =>
        _attachments.TryAttach(_roster.Get(targetUnitId), augmentDefId);

    public void AddStars(int amount) => _economy.AddStars(amount);

    public bool TrySpendStars(int amount)
    {
        if (amount < 0 || !StarAffordability.Covers(Stars, amount))
        {
            return false;
        }

        _economy.SpendStars(amount);
        return true;
    }

    public void AddConduit(int amount) => _tide.AddConduit(amount);
    public void ShiftPolarity(int bonusConduit) => _tide.Shift(bonusConduit, PlayerCommanderId);
    public void NotifyUnitShifted(UnitId unitId, HexCoord from, HexCoord to, bool wasForced) => _shifts.Notify(unitId, from, to, wasForced);
    public bool TrySwapUnits(UnitId unitA, UnitId unitB) => _movement.TrySwap(unitA, unitB);
    public bool TryDashUnitToward(UnitId unitId, HexCoord towardHex, int maxSteps) => _movement.TryDashToward(unitId, towardHex, maxSteps);

    public void KnockbackUnit(
        UnitId? sourceId,
        UnitId targetId,
        HexCoord awayFromHex,
        int distance,
        int collisionDamage,
        StatusType? collisionStatus = null,
        int collisionStatusStacks = 0) =>
        _knockback.Knockback(sourceId, targetId, awayFromHex, distance, collisionDamage, collisionStatus, collisionStatusStacks);

    public bool TryPullUnitToward(UnitId targetId, HexCoord towardHex, int distance) => _movement.TryPullToward(targetId, towardHex, distance);

    public void ForgeConstruct(UnitDefId constructDefId, int attackBonus, int hpBonus, int shieldBonus) =>
        _forge.Forge(constructDefId, attackBonus, hpBonus, shieldBonus, PlayerCommanderId);

    /// <summary>
    /// Deals one card to a real-time hand that has fallen short of its draw size, as the realtime clock reaches a refill.
    /// </summary>
    public void RefillRealtimeHand() => _economy.RefillRealtimeHand();

    public void AddPlayerEnergy(double amount) => _economy.AddPlayerEnergy(amount);
    public void BankPlayerEnergy(int amount) => _economy.Bank(amount);
    public bool TryTriggerFirstAugmentRefund() => _economy.TryRefundFirstAugment();
    public void DrawPlayerCards(int count) => _economy.DrawCards(count);

    /// <summary>Delivers the events raised so far, then ends the battle if what they set off has lost or won it.</summary>
    public void EvaluateOutcome() => _endConditions.Judge(PlayerCommander);

    /// <summary>
    /// Equips the commander and shields it with the relics', brings in the first pulse's enemies and delivers the
    /// opening's events. The commander's id is known by then, as listeners may ask for it. Every arrival and fall of
    /// a unit has counted its side's synergies already.
    /// </summary>
    private void OpenBattle()
    {
        _loadouts.ApplyItems(PlayerCommander, _setup.Commander.Items);
        GrantShield(PlayerCommanderId, PlayerCommanderId, _relics.StartingCommanderShield);
        _waves.SpawnOpening();
        EventBus.Flush();
    }

    /// <summary>Reports the pulse open, then judges the battle once everything the pulse's start set off is delivered.</summary>
    private void AnnouncePulse()
    {
        EventBus.Publish(new PulseStartedEvent(CurrentTick, PulseNumber));
        EvaluateOutcome();
    }
}
