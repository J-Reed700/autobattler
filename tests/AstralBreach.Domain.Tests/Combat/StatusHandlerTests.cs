using AstralBreach.Domain.Battle;
using AstralBreach.Domain.Combat;
using AstralBreach.Domain.Combat.Entities;
using AstralBreach.Domain.Combat.Statuses;
using AstralBreach.Domain.Combat.ValueObjects;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Events;
using AstralBreach.Domain.Primitives;
using AstralBreach.Domain.Spatial;

namespace AstralBreach.Domain.Tests.Combat;

public sealed class StatusHandlerTests
{
    private sealed class FakeBattleCombatContext : IBattleCombatContext
    {
        private readonly Dictionary<UnitId, Unit> _units = [];
        private readonly BattlefieldGrid _grid = new();
        private readonly SynchronousDomainEventBus _eventBus = new();
        private readonly DeterministicRng _rng = new(42);

        public List<(UnitId? SourceId, UnitId TargetId, int RawAmount, DamageType DamageType, bool IsAbilityDamage)> DamageCalls { get; } = [];

        public int CurrentTick { get; set; }
        public int Stars { get; private set; }
        public BattlePolarity Polarity { get; private set; } = BattlePolarity.Solar;
        public int Conduit { get; private set; }
        public IHexGridReadOnly Grid => _grid;
        public IDomainEventBus EventBus => _eventBus;
        public IRandomNumberGenerator Rng => _rng;

        public Unit AddUnit(int id, Faction faction, HexCoord pos, int maxHp = 100, int armor = 0)
        {
            var def = new UnitDefinition(
                new UnitDefId($"unit_{id}"),
                $"Unit {id}",
                UnitClass.Champion,
                MovementArchetype.Vanguard,
                TargetingPriority.Nearest,
                new UnitStats(maxHp, 15, 10, 1.0, armor, 100, 5.0, 0.0, 1.5, 0.0, 1, 10),
                Reforming: false);

            var unit = new Unit(new UnitId(id), def, faction);
            _units[unit.Id] = unit;
            Assert.True(_grid.TryPlace(unit.Id, pos));
            return unit;
        }

        public Unit? GetUnit(UnitId id) => _units.TryGetValue(id, out Unit? unit) ? unit : null;

        public IReadOnlyList<Unit> GetAliveUnits(Faction? faction = null) =>
            _units.Values
                .Where(u => u.IsAlive && (!faction.HasValue || u.Faction == faction.Value))
                .ToList();

        public Unit? GetCommander(Faction faction) =>
            _units.Values.FirstOrDefault(u => u.IsCommander && u.Faction == faction);

        public DamageResult DealDamage(
            UnitId? sourceId,
            UnitId targetId,
            int rawAmount,
            DamageType damageType,
            bool isAbilityDamage = false,
            bool allowCrit = false)
        {
            DamageCalls.Add((sourceId, targetId, rawAmount, damageType, isAbilityDamage));
            Unit? target = GetUnit(targetId);
            if (target is null)
            {
                return new DamageResult(rawAmount, 0, 0, 0, false, false);
            }

            DamageResult result = target.ApplyDamage(rawAmount, damageType);
            _eventBus.Publish(new DamageDealtEvent(
                CurrentTick,
                sourceId,
                targetId,
                _grid.GetUnitPosition(targetId) ?? new HexCoord(0, 0),
                result.FinalAmount,
                result.ShieldAbsorbed,
                result.HpDamage,
                damageType,
                isAbilityDamage));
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

        public void ApplyStatus(UnitId? sourceId, UnitId targetId, StatusType status, int stacks) =>
            GetUnit(targetId)?.Statuses.AddStacks(status, stacks);

        public bool BlinkUnit(UnitId unitId, HexCoord destination) =>
            _grid.TryMove(unitId, destination);

        public void RemoveFromGrid(UnitId unitId) => _grid.Remove(unitId);

        public Unit? SummonUnitNear(UnitDefId unitDefId, Faction faction, HexCoord anchor) => null;

        public bool AttachAugment(UnitId targetUnitId, AugmentDefId augmentDefId) => false;

        public void AddPlayerEnergy(double amount) { }

        public void BankPlayerEnergy(int amount) { }

        public int DrawPlayerCards(int count) => 0;

        public void BuffUnitStats(UnitId targetId, int bonusAttack = 0, int bonusFlux = 0, int bonusArmor = 0, double bonusHaste = 0.0, int bonusMaxHp = 0) =>
            GetUnit(targetId)?.ApplyCombatBuff(bonusAttack, bonusFlux, bonusArmor, bonusHaste, bonusMaxHp);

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

    [Fact]
    public void PlasmaBurnHandlerTicksEvery20TicksDealsFluxDamageAndDecaysOneStack()
    {
        var context = new FakeBattleCombatContext();
        Unit target = context.AddUnit(1, Faction.Enemy, HexCoord.FromOffset(4, 2), maxHp: 100, armor: 10);
        target.Statuses.AddStacks(StatusType.PlasmaBurn, 4);

        var handler = new PlasmaBurnHandler();

        // Tick 0 and non-multiples of 20 do not trigger.
        handler.OnTick(context, target, tick: 0);
        handler.OnTick(context, target, tick: 19);
        Assert.Empty(context.DamageCalls);
        Assert.Equal(4, target.Statuses.GetStacks(StatusType.PlasmaBurn));

        // Tick 20 deals 4 * 3 = 12 Flux damage (ignores Armor) and decays to 3 stacks.
        handler.OnTick(context, target, tick: 20);
        Assert.Single(context.DamageCalls);
        Assert.Equal(12, context.DamageCalls[0].RawAmount);
        Assert.Equal(DamageType.Flux, context.DamageCalls[0].DamageType);
        Assert.Equal(88, target.CurrentHp);
        Assert.Equal(3, target.Statuses.GetStacks(StatusType.PlasmaBurn));

        // Tick 40 deals 3 * 3 = 9 Flux damage and decays to 2 stacks.
        handler.OnTick(context, target, tick: 40);
        Assert.Equal(2, context.DamageCalls.Count);
        Assert.Equal(9, context.DamageCalls[1].RawAmount);
        Assert.Equal(79, target.CurrentHp);
        Assert.Equal(2, target.Statuses.GetStacks(StatusType.PlasmaBurn));
    }

    [Fact]
    public void RiftBleedHandlerTriggersTrueDamageOnMoveAndAttack()
    {
        var context = new FakeBattleCombatContext();
        Unit afflicted = context.AddUnit(1, Faction.Enemy, HexCoord.FromOffset(4, 2), maxHp: 100, armor: 20);
        Unit defender = context.AddUnit(2, Faction.Player, HexCoord.FromOffset(2, 2), maxHp: 100);
        afflicted.Statuses.AddStacks(StatusType.RiftBleed, 3);

        var handler = new RiftBleedHandler();

        handler.OnDomainEvent(context, new UnitMovedEvent(10, afflicted.Id, HexCoord.FromOffset(4, 2), HexCoord.FromOffset(3, 2)));
        handler.OnDomainEvent(context, new AttackExecutedEvent(15, afflicted.Id, defender.Id, Damage: 20, IsCritical: false));

        Assert.Equal(2, context.DamageCalls.Count);
        Assert.Equal(6, context.DamageCalls[0].RawAmount); // 3 stacks * 2 True damage, decays to 2
        Assert.Equal(4, context.DamageCalls[1].RawAmount); // 2 stacks * 2 True damage, decays to 1
        Assert.All(context.DamageCalls, call =>
        {
            Assert.Equal(afflicted.Id, call.TargetId);
            Assert.Equal(DamageType.True, call.DamageType);
        });
        // True damage ignores the unit's 20 Armor: 100 - 6 - 4 = 90, and 1 stack remains.
        Assert.Equal(90, afflicted.CurrentHp);
        Assert.Equal(1, afflicted.Statuses.GetStacks(StatusType.RiftBleed));
    }

    [Fact]
    public void OverloadHandlerConsumesStacksOnAbilityDamageAndArcsToUpTo2AdjacentAllies()
    {
        var context = new FakeBattleCombatContext();
        HexCoord center = HexCoord.FromOffset(4, 2);
        Unit caster = context.AddUnit(1, Faction.Player, HexCoord.FromOffset(1, 2));
        Unit primaryTarget = context.AddUnit(2, Faction.Enemy, center, maxHp: 100);
        primaryTarget.Statuses.AddStacks(StatusType.Overload, 2); // 2 * 8 = 16 arc damage

        // Place 3 adjacent Enemy allies around primaryTarget (sorted by UnitId -> 3, 4 hit; 5 skipped).
        List<HexCoord> neighbors = context.Grid.GetValidNeighbors(center).ToList();
        Unit adjEnemyA = context.AddUnit(3, Faction.Enemy, neighbors[0], maxHp: 100);
        Unit adjEnemyB = context.AddUnit(4, Faction.Enemy, neighbors[1], maxHp: 100);
        Unit adjEnemyC = context.AddUnit(5, Faction.Enemy, neighbors[2], maxHp: 100);
        // Adjacent unit of opposite faction should never be hit by Overload arc.
        Unit adjPlayer = context.AddUnit(6, Faction.Player, neighbors[3], maxHp: 100);

        var handler = new OverloadHandler();

        // Non-ability damage must NOT consume Overload or arc.
        handler.OnDomainEvent(context, new DamageDealtEvent(5, caster.Id, primaryTarget.Id, center, 10, 0, 10, DamageType.Kinetic, IsAbilityDamage: false));
        Assert.Equal(2, primaryTarget.Statuses.GetStacks(StatusType.Overload));
        Assert.Empty(context.DamageCalls);

        // Ability damage consumes Overload and arcs to lowest-ID 2 adjacent allies,
        // even if the primary target was already removed from the grid upon dying.
        handler.OnDomainEvent(context, new DamageDealtEvent(6, caster.Id, primaryTarget.Id, center, 20, 0, 20, DamageType.Flux, IsAbilityDamage: true));

        Assert.Equal(0, primaryTarget.Statuses.GetStacks(StatusType.Overload));
        Assert.Equal(2, context.DamageCalls.Count);
        Assert.Equal(adjEnemyA.Id, context.DamageCalls[0].TargetId);
        Assert.Equal(adjEnemyB.Id, context.DamageCalls[1].TargetId);
        Assert.All(context.DamageCalls, c =>
        {
            Assert.Equal(16, c.RawAmount);
            Assert.Equal(DamageType.Flux, c.DamageType);
            Assert.False(c.IsAbilityDamage);
        });
        Assert.Equal(84, adjEnemyA.CurrentHp);
        Assert.Equal(84, adjEnemyB.CurrentHp);
        Assert.Equal(100, adjEnemyC.CurrentHp);
        Assert.Equal(100, adjPlayer.CurrentHp);
    }

    [Fact]
    public void OverloadHandlerStillArcsWhenTriggeringAbilityKillsAndRemovesPrimaryTargetFromGrid()
    {
        var context = new FakeBattleCombatContext();
        HexCoord center = HexCoord.FromOffset(4, 2);
        Unit caster = context.AddUnit(1, Faction.Player, HexCoord.FromOffset(1, 2));
        Unit primaryTarget = context.AddUnit(2, Faction.Enemy, center, maxHp: 10);
        primaryTarget.Statuses.AddStacks(StatusType.Overload, 2);

        List<HexCoord> neighbors = context.Grid.GetValidNeighbors(center).ToList();
        Unit adjEnemy = context.AddUnit(3, Faction.Enemy, neighbors[0], maxHp: 100);

        // Simulate lethal ability hit removing target from grid BEFORE EventBus flushes DamageDealtEvent.
        primaryTarget.ApplyDamage(50, DamageType.Flux);
        context.RemoveFromGrid(primaryTarget.Id);

        var handler = new OverloadHandler();
        handler.OnDomainEvent(context, new DamageDealtEvent(6, caster.Id, primaryTarget.Id, center, 50, 0, 10, DamageType.Flux, IsAbilityDamage: true));

        Assert.Equal(84, adjEnemy.CurrentHp);
    }

    [Fact]
    public void BlightHandlerDetonatesOnDeathDamagingAdjacentAlliesOnly()
    {
        var context = new FakeBattleCombatContext();
        HexCoord deathPos = HexCoord.FromOffset(4, 2);
        Unit dyingUnit = context.AddUnit(1, Faction.Enemy, deathPos, maxHp: 100);
        dyingUnit.Statuses.AddStacks(StatusType.Blight, 5); // 5 * 3 = 15 Flux detonation

        List<HexCoord> neighbors = context.Grid.GetValidNeighbors(deathPos).ToList();
        Unit adjAllyA = context.AddUnit(2, Faction.Enemy, neighbors[0], maxHp: 100);
        Unit adjAllyB = context.AddUnit(3, Faction.Enemy, neighbors[1], maxHp: 100);
        Unit adjEnemy = context.AddUnit(4, Faction.Player, neighbors[2], maxHp: 100);
        Unit distantAlly = context.AddUnit(5, Faction.Enemy, HexCoord.FromOffset(6, 5), maxHp: 100);

        var listener = new StatusEventListener(context, [new BlightHandler()]);
        context.EventBus.RegisterListener(listener);

        context.EventBus.Publish(new UnitDiedEvent(30, dyingUnit.Id, adjEnemy.Id, dyingUnit.Faction, deathPos));
        context.EventBus.Flush();

        Assert.Equal(0, dyingUnit.Statuses.GetStacks(StatusType.Blight));
        Assert.Equal(2, context.DamageCalls.Count);
        Assert.Equal(85, adjAllyA.CurrentHp);
        Assert.Equal(85, adjAllyB.CurrentHp);
        Assert.Equal(100, adjEnemy.CurrentHp);
        Assert.Equal(100, distantAlly.CurrentHp);
    }
}
