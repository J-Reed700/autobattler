using AstralBreach.Domain.Battle;
using AstralBreach.Domain.Combat;
using AstralBreach.Domain.Combat.Abilities;
using AstralBreach.Domain.Combat.Abilities.Effects;
using AstralBreach.Domain.Combat.Entities;
using AstralBreach.Domain.Combat.ValueObjects;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Events;
using AstralBreach.Domain.Primitives;
using AstralBreach.Domain.Spatial;

namespace AstralBreach.Domain.Tests.Combat;

public sealed class AbilityEffectTests
{
    private sealed class MiniCombatContext : IBattleCombatContext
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

        public Unit AddUnit(int id, Faction faction, HexCoord pos, int maxMana = 100)
        {
            var def = new UnitDefinition(
                new UnitDefId($"u_{id}"),
                $"U{id}",
                UnitClass.Champion,
                MovementArchetype.Vanguard,
                TargetingPriority.Nearest,
                new UnitStats(100, 10, 10, 1.0, 0, maxMana, 0, 0, 1.5, 0, 3, 10),
                Reforming: false);

            var unit = new Unit(new UnitId(id), def, faction);
            _units[unit.Id] = unit;
            Assert.True(_grid.TryPlace(unit.Id, pos));
            return unit;
        }

        public Unit? GetUnit(UnitId id) => _units.TryGetValue(id, out Unit? u) ? u : null;
        public IReadOnlyList<Unit> GetAliveUnits(Faction? faction = null) =>
            _units.Values.Where(u => u.IsAlive && (!faction.HasValue || u.Faction == faction.Value)).ToList();
        public Unit? GetCommander(Faction faction) => null;

        public DamageResult DealDamage(UnitId? sourceId, UnitId targetId, int rawAmount, DamageType damageType, bool isAbilityDamage = false, bool allowCrit = false) =>
            GetUnit(targetId)?.ApplyDamage(rawAmount, damageType) ?? default;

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

        public bool BlinkUnit(UnitId unitId, HexCoord destination) => _grid.TryMove(unitId, destination);
        public Unit? SummonUnitNear(UnitDefId unitDefId, Faction faction, HexCoord anchor) => null;
        public bool AttachAugment(UnitId targetUnitId, AugmentDefId augmentDefId) => false;
        public double EnergyAdded { get; private set; }
        public int CardsDrawn { get; private set; }

        public void AddPlayerEnergy(double amount) => EnergyAdded += amount;
        public void BankPlayerEnergy(int amount) { }
        public int DrawPlayerCards(int count)
        {
            CardsDrawn += count;
            return count;
        }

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
    public void SelfCenteredAbilitiesCenterOnCasterEvenWhenTargetHexIsDistantEnemy()
    {
        var ctx = new MiniCombatContext();
        HexCoord casterPos = HexCoord.FromOffset(1, 2);
        HexCoord adjAllyPos = HexCoord.FromOffset(0, 2);
        HexCoord farEnemyPos = HexCoord.FromOffset(5, 2);
        HexCoord allyNearEnemyPos = HexCoord.FromOffset(4, 2);

        Unit caster = ctx.AddUnit(1, Faction.Player, casterPos);
        Unit adjAlly = ctx.AddUnit(2, Faction.Player, adjAllyPos);
        Unit farEnemy = ctx.AddUnit(3, Faction.Enemy, farEnemyPos);
        Unit allyNearEnemy = ctx.AddUnit(4, Faction.Player, allyNearEnemyPos);

        var registry = new AbilityEffectRegistry();
        var execCtx = new EffectExecutionContext(
            Battle: ctx,
            SourceUnit: caster,
            SourceFaction: Faction.Player,
            PrimaryTarget: farEnemy,
            TargetHex: farEnemyPos,
            IsAbilityEffect: true);

        registry.ExecuteEffects(
            [
                new EffectSpec("grant_mana_adjacent_allies", Amount: 35),
                new EffectSpec("grant_shield_self_cluster", Amount: 12, Radius: 1)
            ],
            execCtx);

        Assert.Equal(35.0, adjAlly.Mana, precision: 6);
        Assert.Equal(12, adjAlly.Shield);
        Assert.Equal(12, caster.Shield);

        // Ally standing next to the distant enemy must NOT receive self-centered caster buffs.
        Assert.Equal(0.0, allyNearEnemy.Mana, precision: 6);
        Assert.Equal(0, allyNearEnemy.Shield);
    }

    [Fact]
    public void GroundTargetedShieldClusterCentersOnChosenTargetHex()
    {
        var ctx = new MiniCombatContext();
        HexCoord commanderPos = HexCoord.FromOffset(0, 2);
        HexCoord distantClusterCenter = HexCoord.FromOffset(4, 2);
        HexCoord allyInClusterPos = HexCoord.FromOffset(4, 1);

        Unit commander = ctx.AddUnit(1, Faction.Player, commanderPos);
        Unit allyInCluster = ctx.AddUnit(2, Faction.Player, allyInClusterPos);

        var registry = new AbilityEffectRegistry();
        var execCtx = new EffectExecutionContext(
            Battle: ctx,
            SourceUnit: commander,
            SourceFaction: Faction.Player,
            PrimaryTarget: null,
            TargetHex: distantClusterCenter,
            IsAbilityEffect: true);

        registry.ExecuteEffects([new EffectSpec("grant_shield_cluster", Amount: 18, Radius: 1)], execCtx);

        Assert.Equal(18, allyInCluster.Shield);
        Assert.Equal(0, commander.Shield);
    }

    [Fact]
    public void ArmyBuffPromoteShieldStripCleanseAndKillRefundPrimitivesWorkDeterministically()
    {
        var ctx = new MiniCombatContext();
        Unit ally1 = ctx.AddUnit(1, Faction.Player, HexCoord.FromOffset(0, 2));
        Unit ally2 = ctx.AddUnit(2, Faction.Player, HexCoord.FromOffset(1, 2));
        Unit enemy1 = ctx.AddUnit(3, Faction.Enemy, HexCoord.FromOffset(4, 2));
        Unit enemy2 = ctx.AddUnit(4, Faction.Enemy, HexCoord.FromOffset(5, 2));

        enemy1.AddShield(40);
        enemy2.AddShield(25);
        ally1.Statuses.AddStacks(StatusType.Blight, 4);
        ally1.Statuses.AddStacks(StatusType.Stasis, 10);
        Assert.True(ally1.Statuses.IsFrozen);
        ally1.ApplyDamage(30, DamageType.True);

        var registry = new AbilityEffectRegistry();

        // 1. Army-wide Attack & Haste buff
        registry.ExecuteEffects(
            [
                new EffectSpec("buff_all_allies_attack", Amount: 5),
                new EffectSpec("buff_all_allies_haste", Amount: 20)
            ],
            new EffectExecutionContext(ctx, ally1, Faction.Player, null, null, true));

        Assert.Equal(15, ally1.Stats.Attack);
        Assert.Equal(15, ally2.Stats.Attack);
        Assert.Equal(1.2, ally1.Stats.Haste, precision: 3);

        // 2. Field Promotion + Fill Mana
        registry.ExecuteEffects(
            [
                new EffectSpec("promote_target_ally", Amount: 20),
                new EffectSpec("fill_mana_target_ally", Amount: 10)
            ],
            new EffectExecutionContext(ctx, ally1, Faction.Player, ally2, null, true));

        Assert.Equal(2, ally2.Tier);
        Assert.Equal(20, ally2.Shield);
        Assert.Equal(ally2.Stats.MaxMana, ally2.Mana, precision: 6);
        Assert.True(ally2.Stats.Flux >= 20);

        // 3. Cleanse & Fortify Allies
        registry.ExecuteEffects(
            [new EffectSpec("cleanse_and_fortify_allies", Amount: 20, Radius: 0, Range: 14)],
            new EffectExecutionContext(ctx, ally1, Faction.Player, null, null, true));

        Assert.Equal(0, ally1.Statuses.GetStacks(StatusType.Blight));
        Assert.Equal(0, ally1.Statuses.GetStacks(StatusType.Stasis));
        Assert.False(ally1.Statuses.IsFrozen);
        Assert.Equal(14, ally1.Shield);
        Assert.Equal(90, ally1.CurrentHp);

        // 4. Strip Shield + AoE Damage
        registry.ExecuteEffects(
            [new EffectSpec("strip_shield_and_damage_all_enemies", Amount: 20, Status: StatusType.Overload, StatusStacks: 2)],
            new EffectExecutionContext(ctx, ally1, Faction.Player, null, null, true));

        Assert.Equal(0, enemy1.Shield);
        Assert.Equal(0, enemy2.Shield);
        Assert.Equal(80, enemy1.CurrentHp);
        Assert.Equal(80, enemy2.CurrentHp);
        Assert.Equal(2, enemy1.Statuses.GetStacks(StatusType.Overload));

        // 5. Surgical Kill Refund + Draw
        registry.ExecuteEffects(
            [new EffectSpec("damage_target_kill_refund", Amount: 120, Range: 1, Radius: 1)],
            new EffectExecutionContext(ctx, ally1, Faction.Player, enemy1, null, true));

        Assert.False(enemy1.IsAlive);
        Assert.Equal(1.0, ctx.EnergyAdded, precision: 6);
        Assert.Equal(1, ctx.CardsDrawn);
    }

    [Fact]
    public void ExecutingAnUnknownEffectKeyThrowsNamingTheKey()
    {
        var ctx = new MiniCombatContext();
        Unit caster = ctx.AddUnit(1, Faction.Player, HexCoord.FromOffset(1, 2));
        var registry = new AbilityEffectRegistry();

        InvalidOperationException error = Assert.Throws<InvalidOperationException>(() => registry.ExecuteEffects(
            [new EffectSpec("not_a_real_effect", Amount: 5)],
            new EffectExecutionContext(ctx, caster, Faction.Player, null, null, true)));

        Assert.Contains("'not_a_real_effect'", error.Message, StringComparison.Ordinal);
    }

    [Fact]
    public void RegisteredEffectKeysMatchHandlerKeysIgnoringCase()
    {
        var registry = new AbilityEffectRegistry([new GrantEnergyPlayerEffect(), new DrawCardsPlayerEffect()]);

        Assert.Equal(2, registry.RegisteredEffectKeys.Count);
        Assert.Contains("grant_energy_player", registry.RegisteredEffectKeys);
        Assert.Contains("DRAW_CARDS_PLAYER", registry.RegisteredEffectKeys);
        Assert.DoesNotContain("gain_energy_player", registry.RegisteredEffectKeys);
    }
}
