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

    public int CurrentTick => 1;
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

    /// <summary>Every status applied, in order, with the unit it is credited to.</summary>
    public List<(UnitId? Source, UnitId Target, StatusType Status, int Stacks)> StatusesApplied { get; } = [];

    /// <summary>Runs after each hit lands, given the unit hit.</summary>
    public Action<Unit>? OnDamage { get; set; }

    /// <summary>A plain unit with 10 attack and 10 flux, and 100 health unless <paramref name="maxHp"/> says otherwise.</summary>
    public Unit AddUnit(int id, Faction faction, HexCoord pos, int maxMana = 100, int maxHp = 100)
    {
        var def = new UnitDefinition(
            new UnitDefId($"u_{id}"),
            $"U{id}",
            new UnitProfile(UnitClass.Champion, MovementArchetype.Vanguard, TargetingPriority.Nearest),
            new UnitStats(maxHp, new UnitOffense(10, 10, 1.0, 0, 1.5), 0, new UnitMana(maxMana, 0), 0, 3, 10),
            Reforming: false,
            new UnitKit(InnateTriggers: []));

        var unit = new Unit(new UnitId(id), def, faction);
        _units[unit.Id] = unit;
        Assert.True(_grid.TryPlace(unit.Id, pos));
        return unit;
    }

    public Unit? GetUnit(UnitId id) => _units.TryGetValue(id, out Unit? u) ? u : null;

    public IReadOnlyList<Unit> GetAliveUnits(Faction? faction = null) =>
        _units.Values.Where(u => u.IsAlive && (!faction.HasValue || u.Faction == faction.Value)).ToList();

    public Unit? GetCommander(Faction faction) => null;

    public DamageResult DealDamage(UnitId? sourceId, UnitId targetId, int rawAmount, DamageType damageType, bool isAbilityDamage = false, bool allowCrit = false)
    {
        Unit? target = GetUnit(targetId);
        DamageResult result = target?.ApplyDamage(rawAmount, damageType) ?? default;
        Hits.Add((sourceId, targetId, rawAmount));
        if (target is not null)
        {
            OnDamage?.Invoke(target);
        }

        return result;
    }

    public int GrantShield(UnitId? sourceId, UnitId targetId, int rawAmount) =>
        GetUnit(targetId)?.AddShield(rawAmount) ?? 0;

    public int HealUnit(UnitId? sourceId, UnitId targetId, int rawAmount) =>
        GetUnit(targetId)?.Heal(rawAmount) ?? 0;

    public double GrantMana(UnitId? sourceId, UnitId targetId, double amount) =>
        GetUnit(targetId)?.AddMana(amount) ?? 0.0;

    public double DrainMana(UnitId? sourceId, UnitId targetId, double amount) =>
        GetUnit(targetId)?.DrainMana(amount) ?? 0.0;

    public void ApplyStatus(UnitId? sourceId, UnitId targetId, StatusType status, int stacks)
    {
        StatusesApplied.Add((sourceId, targetId, status, stacks));
        GetUnit(targetId)?.Statuses.AddStacks(status, stacks);
    }

    public bool BlinkUnit(UnitId unitId, HexCoord destination) => _grid.TryMove(unitId, destination);

    public Unit? SummonUnitNear(UnitDefId unitDefId, Faction faction, HexCoord anchor) => null;

    public void AddPlayerEnergy(double amount) => EnergyAdded += amount;

    public void BankPlayerEnergy(int amount)
    {
    }

    public int DrawPlayerCards(int count)
    {
        CardsDrawn += count;
        return count;
    }

    public void BuffUnitStats(UnitId targetId, StatModifier modifier) =>
        GetUnit(targetId)?.ApplyStatModifier(modifier);

    public bool PromoteUnit(UnitId unitId)
    {
        Unit? unit = GetUnit(unitId);
        if (unit is null || !unit.IsAlive)
        {
            return false;
        }

        unit.Promote();
        return true;
    }

    public int StripShield(UnitId targetId, int maxAmount = 0) =>
        GetUnit(targetId)?.StripShield(maxAmount) ?? 0;

    public void CleanseUnitStatuses(UnitId targetId) =>
        GetUnit(targetId)?.CleanseNegativeStatuses();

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

    public void ShiftPolarity(int bonusConduit = 0)
    {
        Polarity = Polarity == BattlePolarity.Solar ? BattlePolarity.Umbral : BattlePolarity.Solar;
        Conduit += Math.Max(0, bonusConduit);
    }

    public bool SwapUnits(UnitId unitA, UnitId unitB) => _grid.TrySwap(unitA, unitB);

    public bool DashUnitToward(UnitId unitId, HexCoord towardHex, int maxSteps) => false;

    public int KnockbackUnit(UnitId? sourceId, UnitId targetId, HexCoord awayFromHex, int distance, int collisionDamage, StatusType? collisionStatus = null, int collisionStatusStacks = 0) => 0;

    public bool PullUnitToward(UnitId targetId, HexCoord towardHex, int distance) => false;

    public Unit? ForgeConstruct(UnitDefId constructDefId, int attackBonus, int hpBonus, int shieldBonus) => null;
}
