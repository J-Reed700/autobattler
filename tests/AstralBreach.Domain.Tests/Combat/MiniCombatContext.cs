using AstralBreach.Domain.Battle;
using AstralBreach.Domain.Combat;
using AstralBreach.Domain.Combat.Entities;
using AstralBreach.Domain.Combat.ValueObjects;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Content.Stats;
using AstralBreach.Domain.Events;
using AstralBreach.Domain.Primitives;
using AstralBreach.Domain.Spatial;

namespace AstralBreach.Domain.Tests.Combat;

/// <summary>
/// A small battle for running effects directly: units on a grid, damage and statuses applied to the units
/// themselves, and the player resources counted. It records every hit and status in order, and OnDamage lets a
/// test change the battle part way through a step, the moment a hit lands.
/// </summary>
internal sealed class MiniCombatContext : IBattleCombatContext
{
    private readonly Dictionary<UnitId, Unit> _units = [];
    private readonly BattlefieldGrid _grid = new();
    private readonly SynchronousDomainEventBus _bus = new();
    private readonly DeterministicRng _rng = new(1);

    public int CurrentTick { get; set; } = 1;
    public int Stars { get; private set; }
    public BattlePolarity Polarity { get; private set; } = BattlePolarity.Solar;
    public int Conduit { get; private set; }
    public IHexGridReadOnly Grid => _grid;
    public IDomainEventBus EventBus => _bus;
    public IRandomNumberGenerator Rng => _rng;
    public double EnergyAdded { get; private set; }
    public int CardsDrawn { get; private set; }

    /// <summary>Every hit dealt, in order, with its source and the amount asked for.</summary>
    public List<(UnitId? Source, UnitId Target, int Amount)> Hits { get; } = [];

    /// <summary>Every hit dealt, in order, with everything asked for.</summary>
    public List<(UnitId? SourceId, UnitId TargetId, int RawAmount, DamageType DamageType, DamageOrigin Origin)> DamageCalls { get; } = [];

    /// <summary>Every dash asked for, in order; the dash itself never moves the unit.</summary>
    public List<(UnitId UnitId, HexCoord Toward, int MaxSteps)> DashCalls { get; } = [];

    /// <summary>Every knockback asked for, in order, with its source; the knockback itself never moves the unit.</summary>
    public List<(UnitId? SourceId, UnitId TargetId)> KnockbackCalls { get; } = [];

    /// <summary>Every status applied, in order, with the unit it is credited to.</summary>
    public List<(UnitId? Source, UnitId Target, StatusType Status, int Stacks)> StatusesApplied { get; } = [];

    /// <summary>Runs after each hit lands, given the unit hit.</summary>
    public Action<Unit>? OnDamage { get; set; }

    /// <summary>A plain unit with 10 attack and 10 flux, and 100 health unless <paramref name="maxHp"/> says otherwise.</summary>
    public Unit AddUnit(int id, Faction faction, HexCoord pos, int maxMana = 100, int maxHp = 100, int armor = 0)
    {
        var def = new UnitDefinition(
            new UnitDefId($"u_{id}"),
            $"U{id}",
            new UnitProfile(UnitClass.Champion, MovementArchetype.Vanguard, TargetingPriority.Nearest, Traits: []),
            new UnitStats(maxHp, new UnitOffense(10, 10, 1.0, 0, 1.5), armor, new UnitMana(maxMana, 0), 0, 3, 10),
            Reforming: false,
            new UnitKit(InnateTriggers: []));

        var unit = new Unit(new UnitId(id), def, faction);
        _units[unit.Id] = unit;
        Assert.True(_grid.TryPlace(unit.Id, pos));
        return unit;
    }

    public Unit GetUnit(UnitId id) => _units[id];

    public IReadOnlyList<Unit> LivingNeighbours(HexCoord hex, Faction faction) => FactionNeighbours.Living(_grid, GetUnit, hex, faction);

    public IReadOnlyList<Unit> GetAliveUnits(Faction? faction = null) =>
        _units.Values.Where(u => u.IsAlive && (!faction.HasValue || u.Faction == faction.Value)).ToList();

    public Unit? GetCommander(Faction faction) => _units.Values.FirstOrDefault(u => u.IsCommander && u.Faction == faction);

    public void RemoveFromGrid(UnitId unitId) => _grid.Remove(unitId);

    public DamageResult DealDamage(UnitId? sourceId, UnitId targetId, int rawAmount, DamageType damageType, DamageOrigin origin)
    {
        Unit target = GetUnit(targetId);
        DamageResult result = target.ApplyDamage(rawAmount, damageType);
        Hits.Add((sourceId, targetId, rawAmount));
        DamageCalls.Add((sourceId, targetId, rawAmount, damageType, origin));
        _bus.Publish(new DamageDealtEvent(
            CurrentTick,
            sourceId,
            targetId,
            _grid.GetUnitPosition(targetId) ?? throw new InvalidOperationException($"Unit {targetId.Value} was hit while off the board."),
            new LandedDamage(result.FinalAmount, result.ShieldAbsorbed, result.HpDamage, damageType, origin, false, result.BrokeShield)));
        OnDamage?.Invoke(target);
        return result;
    }

    public void GrantShield(UnitId? sourceId, UnitId targetId, int rawAmount) => GetUnit(targetId).AddShield(rawAmount);

    public void HealUnit(UnitId? sourceId, UnitId targetId, int rawAmount) => GetUnit(targetId).Heal(rawAmount);

    public double GrantMana(UnitId? sourceId, UnitId targetId, double amount) =>
        GetUnit(targetId).AddMana(amount);

    public double DrainMana(UnitId? sourceId, UnitId targetId, double amount) =>
        GetUnit(targetId).DrainMana(amount);

    public void ApplyStatus(UnitId? sourceId, UnitId targetId, StatusType status, int stacks)
    {
        StatusesApplied.Add((sourceId, targetId, status, stacks));
        GetUnit(targetId).AddStatusStacks(status, stacks);
    }

    public bool TryBlinkUnit(UnitId unitId, HexCoord destination) => _grid.TryMove(unitId, destination);

    public Unit? TrySummonUnitNear(UnitDefId unitDefId, Faction faction, HexCoord anchor) => null;

    public void AddPlayerEnergy(double amount) => EnergyAdded += amount;

    public void BankPlayerEnergy(int amount)
    {
    }

    public void DrawPlayerCards(int count) => CardsDrawn += count;

    public void BuffUnitStats(UnitId targetId, StatModifier modifier) =>
        GetUnit(targetId).ApplyStatModifier(modifier);

    public bool TryPromoteUnit(UnitId unitId)
    {
        Unit unit = GetUnit(unitId);
        if (!unit.IsAlive)
        {
            return false;
        }

        unit.Promote();
        return true;
    }

    public void StripAllShield(UnitId targetId) => GetUnit(targetId).StripAllShield();

    public void CleanseUnitStatuses(UnitId targetId) =>
        GetUnit(targetId).CleanseNegativeStatuses();

    public void AddStars(int amount) => Stars += Math.Max(0, amount);

    public bool TrySpendStars(int amount)
    {
        if (amount < 0 || !StarAffordability.Covers(Stars, amount))
        {
            return false;
        }

        Stars -= amount;
        return true;
    }

    public void AddConduit(int amount) => Conduit += Math.Max(0, amount);

    public void ShiftPolarity(int bonusConduit)
    {
        Polarity = Polarity == BattlePolarity.Solar ? BattlePolarity.Umbral : BattlePolarity.Solar;
        Conduit += Math.Max(0, bonusConduit);
    }

    public bool TrySwapUnits(UnitId unitA, UnitId unitB) => _grid.TrySwap(unitA, unitB);

    public bool TryDashUnitToward(UnitId unitId, HexCoord towardHex, int maxSteps)
    {
        DashCalls.Add((unitId, towardHex, maxSteps));
        return false;
    }

    public void KnockbackUnit(UnitId? sourceId, UnitId targetId, HexCoord awayFromHex, int distance, int collisionDamage, StatusType? collisionStatus = null, int collisionStatusStacks = 0) =>
        KnockbackCalls.Add((sourceId, targetId));

    public bool TryPullUnitToward(UnitId targetId, HexCoord towardHex, int distance) => throw MovesNoUnits();

    public bool DespawnUnit(UnitId targetId)
    {
        Unit target = GetUnit(targetId);
        if (!target.IsAlive)
        {
            return false;
        }

        target.MarkDespawned();
        _grid.Remove(targetId);
        return true;
    }

    public bool TryRelocateUnit(UnitId targetId, RelocateStrategy strategy, HexCoord? destination = null)
    {
        if (strategy == RelocateStrategy.TargetHex && destination.HasValue)
        {
            return _grid.TryMove(targetId, destination.Value);
        }

        return false;
    }

    public void ForgeConstruct(UnitDefId constructDefId, int attackBonus, int hpBonus, int shieldBonus) =>
        throw new NotSupportedException("MiniCombatContext forges no constructs.");

    private static NotSupportedException MovesNoUnits() => new("MiniCombatContext does not move units.");
}
