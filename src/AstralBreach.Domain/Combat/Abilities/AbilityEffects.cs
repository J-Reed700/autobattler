using AstralBreach.Domain.Combat.Entities;
using AstralBreach.Domain.Combat.ValueObjects;
using AstralBreach.Domain.Primitives;
using AstralBreach.Domain.Spatial;

namespace AstralBreach.Domain.Combat.Abilities;

public readonly record struct EffectExecutionContext(
    IBattleCombatContext Battle,
    Unit? SourceUnit,
    Faction SourceFaction,
    Unit? PrimaryTarget,
    HexCoord? TargetHex,
    bool IsAbilityEffect,
    HexCoord? SourceHex = null,
    int XValue = 0)
{
    public HexCoord? ResolvedSourceHex =>
        SourceHex ?? (SourceUnit is not null ? Battle.Grid.GetUnitPosition(SourceUnit.Id) : null);
}

public interface IAbilityEffectHandler
{
    string EffectKey { get; }
    void Execute(EffectSpec spec, EffectExecutionContext ctx);
}

public interface IAbilityEffectRegistry
{
    void ExecuteEffects(IReadOnlyList<EffectSpec> effects, EffectExecutionContext ctx);
}

public sealed class AbilityEffectRegistry : IAbilityEffectRegistry
{
    private readonly Dictionary<string, IAbilityEffectHandler> _handlers;

    public AbilityEffectRegistry(IEnumerable<IAbilityEffectHandler>? handlers = null)
    {
        IEnumerable<IAbilityEffectHandler> source = handlers ?? CreateDefaultHandlers();
        _handlers = source.ToDictionary(h => h.EffectKey, StringComparer.OrdinalIgnoreCase);
    }

    public void ExecuteEffects(IReadOnlyList<EffectSpec> effects, EffectExecutionContext ctx)
    {
        ArgumentNullException.ThrowIfNull(effects);
        for (int i = 0; i < effects.Count; i++)
        {
            EffectSpec spec = effects[i];
            if (_handlers.TryGetValue(spec.EffectKey, out IAbilityEffectHandler? handler))
            {
                handler.Execute(spec, ctx);
            }
        }
    }

    private static IEnumerable<IAbilityEffectHandler> CreateDefaultHandlers() =>
    [
        new DamageTargetEffect(),
        new DamageLowestHpEnemyEffect(),
        new DamageAdjacentEnemiesEffect(),
        new DamageHexLineEffect(),
        new GrantShieldSelfEffect(),
        new GrantShieldTargetEffect(),
        new GrantShieldAdjacentAlliesEffect(),
        new GrantShieldClusterEffect(),
        new GrantShieldSelfClusterEffect(),
        new HealTargetEffect(),
        new GrantManaAdjacentAlliesEffect(),
        new SiphonManaToAdjacentEffect(),
        new ApplyStatusTargetEffect(),
        new BlinkUnitEffect(),
        new SummonUnitEffect(),
        new AttachAugmentEffect(),
        new DetonateBlightTargetEffect(),
        new DetonateBlightAllEnemiesEffect(),
        new SacrificeAllyForBurstEffect(),
        new HealAllAlliesEffect(),
        new HealCommanderEffect(),
        new ApplyStatusAdjacentEnemiesEffect(),
        new ApplyStatusAllEnemiesEffect(),
        new GrantEnergyPlayerEffect(),
        new BankEnergyPlayerEffect(),
        new DrawCardsPlayerEffect(),
        new DamageCommanderSelfEffect(),
        new DamageAllEnemiesXEffect(),
        new GrantShieldAllAlliesXEffect(),
        new GrantManaAllAlliesEffect(),
        new ExecuteLowHpTargetEffect(),
        new BuffAllAlliesAttackEffect(),
        new BuffAllAlliesFluxEffect(),
        new BuffAllAlliesHasteEffect(),
        new BuffAllAlliesArmorEffect(),
        new BuffClusterArmorEffect(),
        new BuffAdjacentAlliesStatsEffect(),
        new BuffTargetAllyStatsEffect(),
        new BuffTargetAllyHasteEffect(),
        new PromoteTargetAllyEffect(),
        new FillManaTargetAllyEffect(),
        new DamageAllEnemiesEffect(),
        new StripShieldAndDamageAllEnemiesEffect(),
        new DamageTargetKillRefundEffect(),
        new DamageHexLineKillRefundEffect(),
        new CleanseAndFortifyAlliesEffect(),
        new CleanseTargetAllyEffect(),
        new DamageClusterEnemiesEffect(),
        new GainStarsPlayerEffect(),
        new ForgeConstructEffect(),
        new DamageAllEnemiesPerStarEffect(),
        new PromoteAndShieldAllyEffect(),
        new ShiftPolarityEffect(),
        new GainConduitEffect(),
        new EclipsePolarityStrikeEffect(),
        new EclipsePolarityNovaEffect(),
        new DetonatePlasmaBurnEffect(),
        new SwapAlliesAndBuffEffect(),
        new DashAndCleaveEffect(),
        new KnockbackTargetEffect(),
        new KnockbackAdjacentEnemiesEffect(),
        new PullEnemyAndExposeEffect(),
        new GrantShieldScaledByStarsEffect(),
        new DamageTargetPerShieldEffect(),
        new DamageAllEnemiesPerBlightEffect(),
        new HasteAndManaAllAlliesEffect(),
        new ShieldAllAlliesPerForgeEffect(),
        new ConduitSurgeDamageAllEffect(),
        new PullAllEnemiesToCenterEffect(),
        new BuffTargetCritAndLeechEffect()
    ];

    internal static int ComputeScaledAmount(EffectSpec spec, Unit? source)
    {
        int flux = source?.EffectiveFlux ?? 0;
        int baseAmount = spec.Amount + (int)Math.Round(flux * spec.FluxScaling);
        if (source is not null && source.Tier >= 3)
        {
            return (int)Math.Round(baseAmount * source.ApexAbilityMultiplier);
        }

        return baseAmount;
    }

    internal static List<Unit> GetLivingUnitsInRadius(IBattleCombatContext battle, Faction faction, HexCoord center, int radius) =>
        battle.GetAliveUnits(faction)
            .Where(u =>
            {
                HexCoord? pos = battle.Grid.GetUnitPosition(u.Id);
                return pos.HasValue && center.DistanceTo(pos.Value) <= radius;
            })
            .OrderBy(u => u.Id)
            .ToList();

    internal static Unit? ResolveAllyTarget(EffectExecutionContext ctx)
    {
        Unit? target = ctx.PrimaryTarget is not null && ctx.PrimaryTarget.IsAlive && ctx.PrimaryTarget.Faction == ctx.SourceFaction
            ? ctx.PrimaryTarget
            : ctx.SourceUnit;

        return target is not null && target.IsAlive && target.Faction == ctx.SourceFaction ? target : null;
    }

    internal static bool DealDamageAndApplyStatus(EffectSpec spec, EffectExecutionContext ctx, Unit victim, int amount)
    {
        DamageResult res = amount > 0
            ? ctx.Battle.DealDamage(ctx.SourceUnit?.Id, victim.Id, amount, spec.DamageType, ctx.IsAbilityEffect)
            : default;

        if (victim.IsAlive && spec.Status.HasValue && spec.StatusStacks > 0)
        {
            ctx.Battle.ApplyStatus(ctx.SourceUnit?.Id, victim.Id, spec.Status.Value, spec.StatusStacks);
        }

        return res.KilledTarget || !victim.IsAlive;
    }

    internal static void ApplyKillRefund(EffectSpec spec, EffectExecutionContext ctx, int minEnergyRefund)
    {
        if (ctx.SourceFaction != Faction.Player)
        {
            return;
        }

        int energyRefund = Math.Max(minEnergyRefund, spec.Range);
        if (energyRefund > 0)
        {
            ctx.Battle.AddPlayerEnergy(energyRefund);
        }

        if (spec.Radius > 0)
        {
            ctx.Battle.DrawPlayerCards(spec.Radius);
        }
    }
}

public sealed class DamageTargetEffect : IAbilityEffectHandler
{
    public string EffectKey => "damage_target";

    public void Execute(EffectSpec spec, EffectExecutionContext ctx)
    {
        if (ctx.PrimaryTarget is null || !ctx.PrimaryTarget.IsAlive)
        {
            return;
        }

        int amount = AbilityEffectRegistry.ComputeScaledAmount(spec, ctx.SourceUnit);
        ctx.Battle.DealDamage(ctx.SourceUnit?.Id, ctx.PrimaryTarget.Id, amount, spec.DamageType, ctx.IsAbilityEffect);
        if (spec.Status.HasValue && spec.StatusStacks > 0 && ctx.PrimaryTarget.IsAlive)
        {
            ctx.Battle.ApplyStatus(ctx.SourceUnit?.Id, ctx.PrimaryTarget.Id, spec.Status.Value, spec.StatusStacks);
        }
    }
}

public sealed class DamageLowestHpEnemyEffect : IAbilityEffectHandler
{
    public string EffectKey => "damage_lowest_hp_enemy";

    public void Execute(EffectSpec spec, EffectExecutionContext ctx)
    {
        Faction enemyFaction = ctx.SourceFaction == Faction.Player ? Faction.Enemy : Faction.Player;
        Unit? target = ctx.Battle.GetAliveUnits(enemyFaction)
            .OrderBy(u => u.CurrentHp + u.Shield)
            .ThenBy(u => u.Id)
            .FirstOrDefault();

        if (target is null)
        {
            return;
        }

        int amount = AbilityEffectRegistry.ComputeScaledAmount(spec, ctx.SourceUnit);
        ctx.Battle.DealDamage(ctx.SourceUnit?.Id, target.Id, amount, spec.DamageType, ctx.IsAbilityEffect);
        if (spec.Status.HasValue && spec.StatusStacks > 0 && target.IsAlive)
        {
            ctx.Battle.ApplyStatus(ctx.SourceUnit?.Id, target.Id, spec.Status.Value, spec.StatusStacks);
        }
    }
}

public sealed class DamageAdjacentEnemiesEffect : IAbilityEffectHandler
{
    public string EffectKey => "damage_adjacent_enemies";

    public void Execute(EffectSpec spec, EffectExecutionContext ctx)
    {
        HexCoord? origin = ctx.ResolvedSourceHex ?? ctx.TargetHex;

        if (!origin.HasValue)
        {
            return;
        }

        int radius = Math.Max(1, spec.Radius);
        int amount = AbilityEffectRegistry.ComputeScaledAmount(spec, ctx.SourceUnit);
        Faction enemyFaction = ctx.SourceFaction == Faction.Player ? Faction.Enemy : Faction.Player;

        var victims = ctx.Battle.GetAliveUnits(enemyFaction)
            .Where(u =>
            {
                HexCoord? pos = ctx.Battle.Grid.GetUnitPosition(u.Id);
                return pos.HasValue && origin.Value.DistanceTo(pos.Value) <= radius;
            })
            .OrderBy(u => u.Id)
            .ToList();

        foreach (Unit victim in victims)
        {
            ctx.Battle.DealDamage(ctx.SourceUnit?.Id, victim.Id, amount, spec.DamageType, ctx.IsAbilityEffect);
            if (spec.Status.HasValue && spec.StatusStacks > 0 && victim.IsAlive)
            {
                ctx.Battle.ApplyStatus(ctx.SourceUnit?.Id, victim.Id, spec.Status.Value, spec.StatusStacks);
            }
        }
    }
}

public sealed class DamageHexLineEffect : IAbilityEffectHandler
{
    public string EffectKey => "damage_hex_line";

    public void Execute(EffectSpec spec, EffectExecutionContext ctx)
    {
        HexCoord? origin = ctx.SourceUnit is not null
            ? ctx.Battle.Grid.GetUnitPosition(ctx.SourceUnit.Id)
            : null;
        HexCoord? targetHex = ctx.TargetHex
            ?? (ctx.PrimaryTarget is not null ? ctx.Battle.Grid.GetUnitPosition(ctx.PrimaryTarget.Id) : null);

        if (!origin.HasValue || !targetHex.HasValue || origin.Value == targetHex.Value)
        {
            return;
        }

        int amount = AbilityEffectRegistry.ComputeScaledAmount(spec, ctx.SourceUnit);
        Faction enemyFaction = ctx.SourceFaction == Faction.Player ? Faction.Enemy : Faction.Player;
        IReadOnlyList<HexCoord> line = origin.Value.GetLineTo(targetHex.Value);

        foreach (HexCoord hex in line)
        {
            if (hex == origin.Value)
            {
                continue;
            }

            UnitId? occ = ctx.Battle.Grid.GetOccupant(hex);
            if (!occ.HasValue)
            {
                continue;
            }

            Unit? victim = ctx.Battle.GetUnit(occ.Value);
            if (victim is not null && victim.IsAlive && victim.Faction == enemyFaction)
            {
                ctx.Battle.DealDamage(ctx.SourceUnit?.Id, victim.Id, amount, spec.DamageType, ctx.IsAbilityEffect);
                if (spec.Status.HasValue && spec.StatusStacks > 0 && victim.IsAlive)
                {
                    ctx.Battle.ApplyStatus(ctx.SourceUnit?.Id, victim.Id, spec.Status.Value, spec.StatusStacks);
                }
            }
        }
    }
}

public sealed class GrantShieldSelfEffect : IAbilityEffectHandler
{
    public string EffectKey => "grant_shield_self";

    public void Execute(EffectSpec spec, EffectExecutionContext ctx)
    {
        if (ctx.SourceUnit is null || !ctx.SourceUnit.IsAlive)
        {
            return;
        }

        int amount = AbilityEffectRegistry.ComputeScaledAmount(spec, ctx.SourceUnit);
        ctx.Battle.GrantShield(ctx.SourceUnit.Id, ctx.SourceUnit.Id, amount);
    }
}

public sealed class GrantShieldTargetEffect : IAbilityEffectHandler
{
    public string EffectKey => "grant_shield_target";

    public void Execute(EffectSpec spec, EffectExecutionContext ctx)
    {
        if (ctx.PrimaryTarget is null || !ctx.PrimaryTarget.IsAlive)
        {
            return;
        }

        int amount = AbilityEffectRegistry.ComputeScaledAmount(spec, ctx.SourceUnit);
        ctx.Battle.GrantShield(ctx.SourceUnit?.Id, ctx.PrimaryTarget.Id, amount);
    }
}

public sealed class GrantShieldAdjacentAlliesEffect : IAbilityEffectHandler
{
    public string EffectKey => "grant_shield_adjacent_allies";

    public void Execute(EffectSpec spec, EffectExecutionContext ctx)
    {
        HexCoord? origin = ctx.ResolvedSourceHex ?? ctx.TargetHex;

        if (!origin.HasValue)
        {
            return;
        }

        int amount = AbilityEffectRegistry.ComputeScaledAmount(spec, ctx.SourceUnit);
        var allies = ctx.Battle.Grid.GetValidNeighbors(origin.Value)
            .Select(ctx.Battle.Grid.GetOccupant)
            .Where(id => id.HasValue)
            .Select(id => ctx.Battle.GetUnit(id!.Value))
            .Where(u => u is not null && u.IsAlive && u.Faction == ctx.SourceFaction)
            .OrderBy(u => u!.Id)
            .ToList();

        foreach (Unit? ally in allies)
        {
            ctx.Battle.GrantShield(ctx.SourceUnit?.Id, ally!.Id, amount);
        }
    }
}

public sealed class GrantShieldClusterEffect : IAbilityEffectHandler
{
    public string EffectKey => "grant_shield_cluster";

    public void Execute(EffectSpec spec, EffectExecutionContext ctx)
    {
        HexCoord? center = ctx.TargetHex
            ?? (ctx.PrimaryTarget is not null ? ctx.Battle.Grid.GetUnitPosition(ctx.PrimaryTarget.Id) : null);

        if (!center.HasValue)
        {
            return;
        }

        int radius = Math.Max(1, spec.Radius);
        int amount = AbilityEffectRegistry.ComputeScaledAmount(spec, ctx.SourceUnit);
        var allies = ctx.Battle.GetAliveUnits(ctx.SourceFaction)
            .Where(u =>
            {
                HexCoord? pos = ctx.Battle.Grid.GetUnitPosition(u.Id);
                return pos.HasValue && center.Value.DistanceTo(pos.Value) <= radius;
            })
            .OrderBy(u => u.Id)
            .ToList();

        foreach (Unit ally in allies)
        {
            ctx.Battle.GrantShield(ctx.SourceUnit?.Id, ally.Id, amount);
        }
    }
}

public sealed class GrantShieldSelfClusterEffect : IAbilityEffectHandler
{
    public string EffectKey => "grant_shield_self_cluster";

    public void Execute(EffectSpec spec, EffectExecutionContext ctx)
    {
        HexCoord? center = ctx.ResolvedSourceHex ?? ctx.TargetHex;
        if (!center.HasValue)
        {
            return;
        }

        int radius = Math.Max(1, spec.Radius);
        int amount = AbilityEffectRegistry.ComputeScaledAmount(spec, ctx.SourceUnit);
        var allies = ctx.Battle.GetAliveUnits(ctx.SourceFaction)
            .Where(u =>
            {
                HexCoord? pos = ctx.Battle.Grid.GetUnitPosition(u.Id);
                return pos.HasValue && center.Value.DistanceTo(pos.Value) <= radius;
            })
            .OrderBy(u => u.Id)
            .ToList();

        foreach (Unit ally in allies)
        {
            ctx.Battle.GrantShield(ctx.SourceUnit?.Id, ally.Id, amount);
        }
    }
}

public sealed class HealTargetEffect : IAbilityEffectHandler
{
    public string EffectKey => "heal_target";

    public void Execute(EffectSpec spec, EffectExecutionContext ctx)
    {
        if (ctx.PrimaryTarget is null || !ctx.PrimaryTarget.IsAlive)
        {
            return;
        }

        int amount = AbilityEffectRegistry.ComputeScaledAmount(spec, ctx.SourceUnit);
        ctx.Battle.HealUnit(ctx.SourceUnit?.Id, ctx.PrimaryTarget.Id, amount);
    }
}

public sealed class GrantManaAdjacentAlliesEffect : IAbilityEffectHandler
{
    public string EffectKey => "grant_mana_adjacent_allies";

    public void Execute(EffectSpec spec, EffectExecutionContext ctx)
    {
        HexCoord? origin = ctx.ResolvedSourceHex ?? ctx.TargetHex;

        if (!origin.HasValue)
        {
            return;
        }

        var allies = ctx.Battle.Grid.GetValidNeighbors(origin.Value)
            .Select(ctx.Battle.Grid.GetOccupant)
            .Where(id => id.HasValue)
            .Select(id => ctx.Battle.GetUnit(id!.Value))
            .Where(u => u is not null && u.IsAlive && u.Faction == ctx.SourceFaction && u.Stats.MaxMana > 0)
            .OrderBy(u => u!.Id)
            .ToList();

        foreach (Unit? ally in allies)
        {
            ctx.Battle.GrantMana(ctx.SourceUnit?.Id, ally!.Id, spec.Amount);
        }
    }
}

public sealed class SiphonManaToAdjacentEffect : IAbilityEffectHandler
{
    public string EffectKey => "siphon_mana_to_adjacent";

    public void Execute(EffectSpec spec, EffectExecutionContext ctx)
    {
        if (ctx.PrimaryTarget is null || !ctx.PrimaryTarget.IsAlive)
        {
            return;
        }

        double drained = ctx.Battle.DrainMana(ctx.SourceUnit?.Id, ctx.PrimaryTarget.Id, spec.Amount);
        double grant = Math.Max(drained, spec.Amount * 0.5);

        Unit? commander = ctx.Battle.GetCommander(ctx.SourceFaction);
        HexCoord? anchor = commander is not null ? ctx.Battle.Grid.GetUnitPosition(commander.Id) : ctx.TargetHex;
        if (!anchor.HasValue)
        {
            return;
        }

        var allies = ctx.Battle.GetAliveUnits(ctx.SourceFaction)
            .Where(u => u.Stats.MaxMana > 0)
            .OrderBy(u =>
            {
                HexCoord? pos = ctx.Battle.Grid.GetUnitPosition(u.Id);
                return pos.HasValue ? anchor.Value.DistanceTo(pos.Value) : int.MaxValue;
            })
            .ThenBy(u => u.Id)
            .Take(2)
            .ToList();

        foreach (Unit ally in allies)
        {
            ctx.Battle.GrantMana(ctx.SourceUnit?.Id, ally.Id, grant);
        }
    }
}

public sealed class ApplyStatusTargetEffect : IAbilityEffectHandler
{
    public string EffectKey => "apply_status_target";

    public void Execute(EffectSpec spec, EffectExecutionContext ctx)
    {
        if (ctx.PrimaryTarget is null || !ctx.PrimaryTarget.IsAlive || !spec.Status.HasValue || spec.StatusStacks <= 0)
        {
            return;
        }

        ctx.Battle.ApplyStatus(ctx.SourceUnit?.Id, ctx.PrimaryTarget.Id, spec.Status.Value, spec.StatusStacks);
    }
}

public sealed class BlinkUnitEffect : IAbilityEffectHandler
{
    public string EffectKey => "blink_unit";

    public void Execute(EffectSpec spec, EffectExecutionContext ctx)
    {
        Unit? mover = ctx.PrimaryTarget ?? ctx.Battle.GetCommander(ctx.SourceFaction);
        if (mover is null || !mover.IsAlive || !ctx.TargetHex.HasValue)
        {
            return;
        }

        ctx.Battle.BlinkUnit(mover.Id, ctx.TargetHex.Value);
    }
}

public sealed class SummonUnitEffect : IAbilityEffectHandler
{
    public string EffectKey => "summon_unit";

    public void Execute(EffectSpec spec, EffectExecutionContext ctx)
    {
        if (!spec.SummonUnitDefId.HasValue)
        {
            return;
        }

        HexCoord? anchor = ctx.ResolvedSourceHex ?? ctx.TargetHex;

        if (!anchor.HasValue)
        {
            return;
        }

        int count = Math.Max(1, spec.Amount);
        for (int i = 0; i < count; i++)
        {
            ctx.Battle.SummonUnitNear(spec.SummonUnitDefId.Value, ctx.SourceFaction, anchor.Value);
        }
    }
}

public sealed class AttachAugmentEffect : IAbilityEffectHandler
{
    public string EffectKey => "attach_augment";

    public void Execute(EffectSpec spec, EffectExecutionContext ctx)
    {
        if (!spec.AugmentDefId.HasValue || ctx.PrimaryTarget is null || !ctx.PrimaryTarget.IsAlive)
        {
            return;
        }

        ctx.Battle.AttachAugment(ctx.PrimaryTarget.Id, spec.AugmentDefId.Value);
    }
}

public sealed class DetonateBlightTargetEffect : IAbilityEffectHandler
{
    public string EffectKey => "detonate_blight_target";

    public void Execute(EffectSpec spec, EffectExecutionContext ctx)
    {
        if (ctx.PrimaryTarget is null || !ctx.PrimaryTarget.IsAlive)
        {
            return;
        }

        int stacks = ctx.PrimaryTarget.Statuses.GetStacks(StatusType.Blight);
        if (stacks <= 0)
        {
            return;
        }

        HexCoord? center = ctx.Battle.Grid.GetUnitPosition(ctx.PrimaryTarget.Id) ?? ctx.TargetHex;
        int perStack = Math.Max(1, spec.Amount);
        int damage = stacks * perStack;
        ctx.PrimaryTarget.Statuses.ConsumeStacks(StatusType.Blight, stacks);

        ctx.Battle.DealDamage(ctx.SourceUnit?.Id, ctx.PrimaryTarget.Id, damage, spec.DamageType, ctx.IsAbilityEffect);

        if (spec.Radius >= 1 && center.HasValue)
        {
            int splash = Math.Max(1, damage / 2);
            Faction enemyFaction = ctx.SourceFaction == Faction.Player ? Faction.Enemy : Faction.Player;
            var adjacent = ctx.Battle.GetAliveUnits(enemyFaction)
                .Where(u => u.Id != ctx.PrimaryTarget.Id)
                .Where(u =>
                {
                    HexCoord? pos = ctx.Battle.Grid.GetUnitPosition(u.Id);
                    return pos.HasValue && center.Value.DistanceTo(pos.Value) <= spec.Radius;
                })
                .OrderBy(u => u.Id)
                .ToList();

            foreach (Unit victim in adjacent)
            {
                ctx.Battle.DealDamage(ctx.SourceUnit?.Id, victim.Id, splash, spec.DamageType, ctx.IsAbilityEffect);
            }
        }
    }
}

public sealed class DetonateBlightAllEnemiesEffect : IAbilityEffectHandler
{
    public string EffectKey => "detonate_blight_all_enemies";

    public void Execute(EffectSpec spec, EffectExecutionContext ctx)
    {
        Faction enemyFaction = ctx.SourceFaction == Faction.Player ? Faction.Enemy : Faction.Player;
        int perStack = Math.Max(1, spec.Amount);
        var afflicted = ctx.Battle.GetAliveUnits(enemyFaction)
            .Where(u => u.Statuses.GetStacks(StatusType.Blight) > 0)
            .OrderBy(u => u.Id)
            .ToList();

        foreach (Unit enemy in afflicted)
        {
            int stacks = enemy.Statuses.GetStacks(StatusType.Blight);
            int damage = stacks * perStack;
            int consume = (stacks + 1) / 2;
            enemy.Statuses.ConsumeStacks(StatusType.Blight, consume);
            ctx.Battle.DealDamage(ctx.SourceUnit?.Id, enemy.Id, damage, spec.DamageType, ctx.IsAbilityEffect);
        }
    }
}

public sealed class SacrificeAllyForBurstEffect : IAbilityEffectHandler
{
    public string EffectKey => "sacrifice_ally_for_burst";

    public void Execute(EffectSpec spec, EffectExecutionContext ctx)
    {
        if (ctx.PrimaryTarget is null || !ctx.PrimaryTarget.IsAlive ||
            ctx.PrimaryTarget.Faction != ctx.SourceFaction || ctx.PrimaryTarget.IsCommander)
        {
            return;
        }

        // Kill the sacrificed ally with lethal True damage so UnitDied / Reforming / Blight Capacitor triggers all fire.
        int lethal = ctx.PrimaryTarget.CurrentHp + ctx.PrimaryTarget.Shield + 10;
        ctx.Battle.DealDamage(ctx.SourceUnit?.Id, ctx.PrimaryTarget.Id, lethal, DamageType.True, isAbilityDamage: true);

        Unit? commander = ctx.Battle.GetCommander(ctx.SourceFaction);
        int healAmount = spec.Range > 0 ? spec.Range : 6;
        if (commander is not null && commander.IsAlive && healAmount > 0)
        {
            ctx.Battle.HealUnit(ctx.SourceUnit?.Id, commander.Id, healAmount);
        }

        Faction enemyFaction = ctx.SourceFaction == Faction.Player ? Faction.Enemy : Faction.Player;
        Unit? enemy = ctx.Battle.GetAliveUnits(enemyFaction)
            .OrderBy(u => u.CurrentHp + u.Shield)
            .ThenBy(u => u.Id)
            .FirstOrDefault();

        if (enemy is not null)
        {
            int dmg = AbilityEffectRegistry.ComputeScaledAmount(spec, ctx.SourceUnit);
            if (dmg > 0)
            {
                ctx.Battle.DealDamage(ctx.SourceUnit?.Id, enemy.Id, dmg, spec.DamageType, isAbilityDamage: true);
            }

            if (spec.Status.HasValue && spec.StatusStacks > 0 && enemy.IsAlive)
            {
                ctx.Battle.ApplyStatus(ctx.SourceUnit?.Id, enemy.Id, spec.Status.Value, spec.StatusStacks);
            }
        }
    }
}

public sealed class HealAllAlliesEffect : IAbilityEffectHandler
{
    public string EffectKey => "heal_all_allies";

    public void Execute(EffectSpec spec, EffectExecutionContext ctx)
    {
        int amount = AbilityEffectRegistry.ComputeScaledAmount(spec, ctx.SourceUnit);
        if (amount <= 0)
        {
            return;
        }

        var allies = ctx.Battle.GetAliveUnits(ctx.SourceFaction).OrderBy(u => u.Id).ToList();
        foreach (Unit ally in allies)
        {
            ctx.Battle.HealUnit(ctx.SourceUnit?.Id, ally.Id, amount);
        }
    }
}

public sealed class HealCommanderEffect : IAbilityEffectHandler
{
    public string EffectKey => "heal_commander";

    public void Execute(EffectSpec spec, EffectExecutionContext ctx)
    {
        Unit? commander = ctx.Battle.GetCommander(ctx.SourceFaction);
        if (commander is null || !commander.IsAlive)
        {
            return;
        }

        int amount = AbilityEffectRegistry.ComputeScaledAmount(spec, ctx.SourceUnit);
        if (amount > 0)
        {
            ctx.Battle.HealUnit(ctx.SourceUnit?.Id, commander.Id, amount);
        }
    }
}

public sealed class ApplyStatusAdjacentEnemiesEffect : IAbilityEffectHandler
{
    public string EffectKey => "apply_status_adjacent_enemies";

    public void Execute(EffectSpec spec, EffectExecutionContext ctx)
    {
        if (!spec.Status.HasValue || spec.StatusStacks <= 0)
        {
            return;
        }

        HexCoord? origin = ctx.ResolvedSourceHex ?? ctx.TargetHex;
        if (!origin.HasValue)
        {
            return;
        }

        int radius = Math.Max(1, spec.Radius);
        Faction enemyFaction = ctx.SourceFaction == Faction.Player ? Faction.Enemy : Faction.Player;
        var enemies = ctx.Battle.GetAliveUnits(enemyFaction)
            .Where(u =>
            {
                HexCoord? pos = ctx.Battle.Grid.GetUnitPosition(u.Id);
                return pos.HasValue && origin.Value.DistanceTo(pos.Value) <= radius;
            })
            .OrderBy(u => u.Id)
            .ToList();

        foreach (Unit enemy in enemies)
        {
            ctx.Battle.ApplyStatus(ctx.SourceUnit?.Id, enemy.Id, spec.Status.Value, spec.StatusStacks);
        }
    }
}

public sealed class ApplyStatusAllEnemiesEffect : IAbilityEffectHandler
{
    public string EffectKey => "apply_status_all_enemies";

    public void Execute(EffectSpec spec, EffectExecutionContext ctx)
    {
        if (!spec.Status.HasValue || spec.StatusStacks <= 0)
        {
            return;
        }

        Faction enemyFaction = ctx.SourceFaction == Faction.Player ? Faction.Enemy : Faction.Player;
        var enemies = ctx.Battle.GetAliveUnits(enemyFaction).OrderBy(u => u.Id).ToList();
        foreach (Unit enemy in enemies)
        {
            ctx.Battle.ApplyStatus(ctx.SourceUnit?.Id, enemy.Id, spec.Status.Value, spec.StatusStacks);
        }
    }
}

public sealed class GrantEnergyPlayerEffect : IAbilityEffectHandler
{
    public string EffectKey => "grant_energy_player";

    public void Execute(EffectSpec spec, EffectExecutionContext ctx)
    {
        if (ctx.SourceFaction == Faction.Player && spec.Amount > 0)
        {
            ctx.Battle.AddPlayerEnergy(spec.Amount);
        }
    }
}

public sealed class DrawCardsPlayerEffect : IAbilityEffectHandler
{
    public string EffectKey => "draw_cards_player";

    public void Execute(EffectSpec spec, EffectExecutionContext ctx)
    {
        if (ctx.SourceFaction == Faction.Player && spec.Amount > 0)
        {
            ctx.Battle.DrawPlayerCards(spec.Amount);
        }
    }
}

public sealed class BankEnergyPlayerEffect : IAbilityEffectHandler
{
    public string EffectKey => "bank_energy_player";

    public void Execute(EffectSpec spec, EffectExecutionContext ctx)
    {
        if (ctx.SourceFaction == Faction.Player && spec.Amount > 0)
        {
            ctx.Battle.BankPlayerEnergy(spec.Amount);
        }
    }
}

public sealed class DamageCommanderSelfEffect : IAbilityEffectHandler
{
    public string EffectKey => "damage_commander_self";

    public void Execute(EffectSpec spec, EffectExecutionContext ctx)
    {
        Unit? commander = ctx.Battle.GetCommander(ctx.SourceFaction);
        if (commander is not null && commander.IsAlive && spec.Amount > 0)
        {
            ctx.Battle.DealDamage(sourceId: null, commander.Id, spec.Amount, DamageType.True, isAbilityDamage: true);
        }
    }
}

public sealed class DamageAllEnemiesXEffect : IAbilityEffectHandler
{
    public string EffectKey => "damage_all_enemies_x";

    public void Execute(EffectSpec spec, EffectExecutionContext ctx)
    {
        int x = Math.Max(0, ctx.XValue);
        if (x <= 0)
        {
            return;
        }

        int amount = (spec.Amount * x) + (int)Math.Round((ctx.SourceUnit?.EffectiveFlux ?? 0) * spec.FluxScaling);
        Faction enemyFaction = ctx.SourceFaction == Faction.Player ? Faction.Enemy : Faction.Player;
        var enemies = ctx.Battle.GetAliveUnits(enemyFaction).OrderBy(u => u.Id).ToList();

        foreach (Unit enemy in enemies)
        {
            ctx.Battle.DealDamage(ctx.SourceUnit?.Id, enemy.Id, amount, spec.DamageType, ctx.IsAbilityEffect);
            if (spec.Status.HasValue && spec.StatusStacks > 0 && enemy.IsAlive)
            {
                ctx.Battle.ApplyStatus(ctx.SourceUnit?.Id, enemy.Id, spec.Status.Value, spec.StatusStacks);
            }
        }
    }
}

public sealed class GrantShieldAllAlliesXEffect : IAbilityEffectHandler
{
    public string EffectKey => "grant_shield_all_allies_x";

    public void Execute(EffectSpec spec, EffectExecutionContext ctx)
    {
        int x = Math.Max(0, ctx.XValue);
        if (x <= 0)
        {
            return;
        }

        int amount = (spec.Amount * x) + (int)Math.Round((ctx.SourceUnit?.EffectiveFlux ?? 0) * spec.FluxScaling);
        if (amount <= 0)
        {
            return;
        }

        var allies = ctx.Battle.GetAliveUnits(ctx.SourceFaction).OrderBy(u => u.Id).ToList();
        foreach (Unit ally in allies)
        {
            ctx.Battle.GrantShield(ctx.SourceUnit?.Id, ally.Id, amount);
        }
    }
}

public sealed class GrantManaAllAlliesEffect : IAbilityEffectHandler
{
    public string EffectKey => "grant_mana_all_allies";

    public void Execute(EffectSpec spec, EffectExecutionContext ctx)
    {
        if (spec.Amount <= 0)
        {
            return;
        }

        var allies = ctx.Battle.GetAliveUnits(ctx.SourceFaction)
            .Where(u => u.Stats.MaxMana > 0)
            .OrderBy(u => u.Id)
            .ToList();

        foreach (Unit ally in allies)
        {
            ctx.Battle.GrantMana(ctx.SourceUnit?.Id, ally.Id, spec.Amount);
        }
    }
}

public sealed class ExecuteLowHpTargetEffect : IAbilityEffectHandler
{
    public string EffectKey => "execute_low_hp_target";

    public void Execute(EffectSpec spec, EffectExecutionContext ctx)
    {
        Unit? target = ctx.PrimaryTarget;
        if (target is null || !target.IsAlive || target.Stats.MaxHp <= 0)
        {
            return;
        }

        double threshold = Math.Clamp(spec.Amount / 100.0, 0.05, 0.40);
        if (target.IsBoss)
        {
            threshold *= 0.5;
        }

        if ((double)target.CurrentHp / target.Stats.MaxHp <= threshold)
        {
            int lethal = target.CurrentHp + target.Shield + 10;
            DamageResult res = ctx.Battle.DealDamage(ctx.SourceUnit?.Id, target.Id, lethal, DamageType.True, isAbilityDamage: true);
            if ((res.KilledTarget || !target.IsAlive) && spec.Range > 0)
            {
                AbilityEffectRegistry.ApplyKillRefund(spec, ctx, minEnergyRefund: 0);
            }
        }
    }
}

public sealed class BuffAllAlliesAttackEffect : IAbilityEffectHandler
{
    public string EffectKey => "buff_all_allies_attack";

    public void Execute(EffectSpec spec, EffectExecutionContext ctx)
    {
        int amount = AbilityEffectRegistry.ComputeScaledAmount(spec, ctx.SourceUnit);
        if (amount <= 0)
        {
            return;
        }

        foreach (Unit ally in ctx.Battle.GetAliveUnits(ctx.SourceFaction).OrderBy(u => u.Id))
        {
            ctx.Battle.BuffUnitStats(ally.Id, bonusAttack: amount);
        }
    }
}

public sealed class BuffAllAlliesFluxEffect : IAbilityEffectHandler
{
    public string EffectKey => "buff_all_allies_flux";

    public void Execute(EffectSpec spec, EffectExecutionContext ctx)
    {
        int amount = AbilityEffectRegistry.ComputeScaledAmount(spec, ctx.SourceUnit);
        if (amount <= 0)
        {
            return;
        }

        foreach (Unit ally in ctx.Battle.GetAliveUnits(ctx.SourceFaction).OrderBy(u => u.Id))
        {
            ctx.Battle.BuffUnitStats(ally.Id, bonusFlux: amount);
        }
    }
}

public sealed class BuffAllAlliesHasteEffect : IAbilityEffectHandler
{
    public string EffectKey => "buff_all_allies_haste";

    public void Execute(EffectSpec spec, EffectExecutionContext ctx)
    {
        if (spec.Amount <= 0)
        {
            return;
        }

        double bonusHaste = spec.Amount / 100.0;
        foreach (Unit ally in ctx.Battle.GetAliveUnits(ctx.SourceFaction).OrderBy(u => u.Id))
        {
            ctx.Battle.BuffUnitStats(ally.Id, bonusHaste: bonusHaste);
        }
    }
}

public sealed class BuffAllAlliesArmorEffect : IAbilityEffectHandler
{
    public string EffectKey => "buff_all_allies_armor";

    public void Execute(EffectSpec spec, EffectExecutionContext ctx)
    {
        int amount = AbilityEffectRegistry.ComputeScaledAmount(spec, ctx.SourceUnit);
        if (amount <= 0)
        {
            return;
        }

        foreach (Unit ally in ctx.Battle.GetAliveUnits(ctx.SourceFaction).OrderBy(u => u.Id))
        {
            ctx.Battle.BuffUnitStats(ally.Id, bonusArmor: amount);
        }
    }
}

public sealed class BuffClusterArmorEffect : IAbilityEffectHandler
{
    public string EffectKey => "buff_cluster_armor";

    public void Execute(EffectSpec spec, EffectExecutionContext ctx)
    {
        HexCoord? center = ctx.TargetHex ?? ctx.ResolvedSourceHex;
        int amount = AbilityEffectRegistry.ComputeScaledAmount(spec, ctx.SourceUnit);
        if (!center.HasValue || amount <= 0)
        {
            return;
        }

        int radius = Math.Max(1, spec.Radius);
        List<Unit> allies = AbilityEffectRegistry.GetLivingUnitsInRadius(ctx.Battle, ctx.SourceFaction, center.Value, radius);
        foreach (Unit ally in allies)
        {
            ctx.Battle.BuffUnitStats(ally.Id, bonusArmor: amount);
        }
    }
}

public sealed class BuffAdjacentAlliesStatsEffect : IAbilityEffectHandler
{
    public string EffectKey => "buff_adjacent_allies_stats";

    public void Execute(EffectSpec spec, EffectExecutionContext ctx)
    {
        HexCoord? origin = ctx.ResolvedSourceHex ?? ctx.TargetHex;
        int bonusAttack = Math.Max(0, spec.Amount);
        int bonusFlux = Math.Max(0, spec.Range);
        if (!origin.HasValue || (bonusAttack == 0 && bonusFlux == 0))
        {
            return;
        }

        var allies = ctx.Battle.Grid.GetValidNeighbors(origin.Value)
            .Select(ctx.Battle.Grid.GetOccupant)
            .Where(id => id.HasValue)
            .Select(id => ctx.Battle.GetUnit(id!.Value))
            .Where(u => u is not null && u.IsAlive && u.Faction == ctx.SourceFaction)
            .OrderBy(u => u!.Id)
            .ToList();

        foreach (Unit? ally in allies)
        {
            ctx.Battle.BuffUnitStats(ally!.Id, bonusAttack: bonusAttack, bonusFlux: bonusFlux);
        }
    }
}

public sealed class BuffTargetAllyStatsEffect : IAbilityEffectHandler
{
    public string EffectKey => "buff_target_ally_stats";

    public void Execute(EffectSpec spec, EffectExecutionContext ctx)
    {
        Unit? target = AbilityEffectRegistry.ResolveAllyTarget(ctx);
        if (target is null)
        {
            return;
        }

        int bonusAttack = Math.Max(0, spec.Amount);
        int bonusFlux = Math.Max(0, spec.Range);
        int bonusArmor = Math.Max(0, spec.Radius);
        if (bonusAttack == 0 && bonusFlux == 0 && bonusArmor == 0)
        {
            return;
        }

        ctx.Battle.BuffUnitStats(target.Id, bonusAttack: bonusAttack, bonusFlux: bonusFlux, bonusArmor: bonusArmor);
    }
}

public sealed class BuffTargetAllyHasteEffect : IAbilityEffectHandler
{
    public string EffectKey => "buff_target_ally_haste";

    public void Execute(EffectSpec spec, EffectExecutionContext ctx)
    {
        Unit? target = AbilityEffectRegistry.ResolveAllyTarget(ctx);
        if (target is null || spec.Amount <= 0)
        {
            return;
        }

        ctx.Battle.BuffUnitStats(target.Id, bonusHaste: spec.Amount / 100.0);
    }
}

public sealed class PromoteTargetAllyEffect : IAbilityEffectHandler
{
    public string EffectKey => "promote_target_ally";

    public void Execute(EffectSpec spec, EffectExecutionContext ctx)
    {
        Unit? target = ctx.PrimaryTarget;
        if (target is null || !target.IsAlive || target.Faction != ctx.SourceFaction || target.IsCommander)
        {
            return;
        }

        ctx.Battle.PromoteUnit(target.Id);
        if (spec.Amount > 0)
        {
            ctx.Battle.GrantShield(ctx.SourceUnit?.Id, target.Id, spec.Amount);
        }
    }
}

public sealed class FillManaTargetAllyEffect : IAbilityEffectHandler
{
    public string EffectKey => "fill_mana_target_ally";

    public void Execute(EffectSpec spec, EffectExecutionContext ctx)
    {
        Unit? target = AbilityEffectRegistry.ResolveAllyTarget(ctx);
        if (target is null)
        {
            return;
        }

        if (target.Stats.MaxMana > 0 && target.Mana < target.Stats.MaxMana)
        {
            ctx.Battle.GrantMana(ctx.SourceUnit?.Id, target.Id, target.Stats.MaxMana - target.Mana);
        }

        if (spec.Amount > 0)
        {
            ctx.Battle.BuffUnitStats(target.Id, bonusFlux: spec.Amount);
        }
    }
}

public sealed class DamageAllEnemiesEffect : IAbilityEffectHandler
{
    public string EffectKey => "damage_all_enemies";

    public void Execute(EffectSpec spec, EffectExecutionContext ctx)
    {
        int amount = AbilityEffectRegistry.ComputeScaledAmount(spec, ctx.SourceUnit);
        Faction enemyFaction = ctx.SourceFaction == Faction.Player ? Faction.Enemy : Faction.Player;
        var enemies = ctx.Battle.GetAliveUnits(enemyFaction).OrderBy(u => u.Id).ToList();
        bool anyKilled = false;

        foreach (Unit enemy in enemies)
        {
            if (!enemy.IsAlive)
            {
                continue;
            }

            if (AbilityEffectRegistry.DealDamageAndApplyStatus(spec, ctx, enemy, amount))
            {
                anyKilled = true;
            }
        }

        if (anyKilled && spec.Range > 0 && ctx.SourceFaction == Faction.Player)
        {
            ctx.Battle.AddPlayerEnergy(spec.Range);
        }
    }
}

public sealed class StripShieldAndDamageAllEnemiesEffect : IAbilityEffectHandler
{
    public string EffectKey => "strip_shield_and_damage_all_enemies";

    public void Execute(EffectSpec spec, EffectExecutionContext ctx)
    {
        int amount = AbilityEffectRegistry.ComputeScaledAmount(spec, ctx.SourceUnit);
        Faction enemyFaction = ctx.SourceFaction == Faction.Player ? Faction.Enemy : Faction.Player;
        var enemies = ctx.Battle.GetAliveUnits(enemyFaction).OrderBy(u => u.Id).ToList();

        foreach (Unit enemy in enemies)
        {
            if (!enemy.IsAlive)
            {
                continue;
            }

            ctx.Battle.StripShield(enemy.Id, 0);
            AbilityEffectRegistry.DealDamageAndApplyStatus(spec, ctx, enemy, amount);
        }
    }
}

public sealed class DamageTargetKillRefundEffect : IAbilityEffectHandler
{
    public string EffectKey => "damage_target_kill_refund";

    public void Execute(EffectSpec spec, EffectExecutionContext ctx)
    {
        Unit? target = ctx.PrimaryTarget;
        if (target is null || !target.IsAlive)
        {
            return;
        }

        int amount = AbilityEffectRegistry.ComputeScaledAmount(spec, ctx.SourceUnit);
        if (AbilityEffectRegistry.DealDamageAndApplyStatus(spec, ctx, target, amount))
        {
            AbilityEffectRegistry.ApplyKillRefund(spec, ctx, minEnergyRefund: 1);
        }
    }
}

public sealed class DamageHexLineKillRefundEffect : IAbilityEffectHandler
{
    public string EffectKey => "damage_hex_line_kill_refund";

    public void Execute(EffectSpec spec, EffectExecutionContext ctx)
    {
        HexCoord? origin = ctx.SourceUnit is not null
            ? ctx.Battle.Grid.GetUnitPosition(ctx.SourceUnit.Id)
            : null;
        HexCoord? targetHex = ctx.TargetHex
            ?? (ctx.PrimaryTarget is not null ? ctx.Battle.Grid.GetUnitPosition(ctx.PrimaryTarget.Id) : null);

        if (!origin.HasValue || !targetHex.HasValue || origin.Value == targetHex.Value)
        {
            return;
        }

        int amount = AbilityEffectRegistry.ComputeScaledAmount(spec, ctx.SourceUnit);
        Faction enemyFaction = ctx.SourceFaction == Faction.Player ? Faction.Enemy : Faction.Player;
        IReadOnlyList<HexCoord> line = origin.Value.GetLineTo(targetHex.Value);
        bool anyKilled = false;

        foreach (HexCoord hex in line)
        {
            if (hex == origin.Value)
            {
                continue;
            }

            UnitId? occ = ctx.Battle.Grid.GetOccupant(hex);
            if (!occ.HasValue)
            {
                continue;
            }

            Unit? victim = ctx.Battle.GetUnit(occ.Value);
            if (victim is not null && victim.IsAlive && victim.Faction == enemyFaction &&
                AbilityEffectRegistry.DealDamageAndApplyStatus(spec, ctx, victim, amount))
            {
                anyKilled = true;
            }
        }

        if (anyKilled)
        {
            AbilityEffectRegistry.ApplyKillRefund(spec, ctx, minEnergyRefund: 1);
        }
    }
}

public sealed class CleanseAndFortifyAlliesEffect : IAbilityEffectHandler
{
    public string EffectKey => "cleanse_and_fortify_allies";

    public void Execute(EffectSpec spec, EffectExecutionContext ctx)
    {
        List<Unit> allies;
        if (spec.Radius > 0)
        {
            HexCoord? center = ctx.TargetHex ?? ctx.ResolvedSourceHex;
            if (!center.HasValue)
            {
                return;
            }

            allies = AbilityEffectRegistry.GetLivingUnitsInRadius(ctx.Battle, ctx.SourceFaction, center.Value, spec.Radius);
        }
        else
        {
            allies = ctx.Battle.GetAliveUnits(ctx.SourceFaction).OrderBy(u => u.Id).ToList();
        }

        int healAmount = spec.Amount > 0 ? AbilityEffectRegistry.ComputeScaledAmount(spec, ctx.SourceUnit) : 0;
        foreach (Unit ally in allies)
        {
            ctx.Battle.CleanseUnitStatuses(ally.Id);
            if (healAmount > 0)
            {
                ctx.Battle.HealUnit(ctx.SourceUnit?.Id, ally.Id, healAmount);
            }

            if (spec.Range > 0)
            {
                ctx.Battle.GrantShield(ctx.SourceUnit?.Id, ally.Id, spec.Range);
            }
        }
    }
}

public sealed class CleanseTargetAllyEffect : IAbilityEffectHandler
{
    public string EffectKey => "cleanse_target_ally";

    public void Execute(EffectSpec spec, EffectExecutionContext ctx)
    {
        if (ctx.PrimaryTarget is null || !ctx.PrimaryTarget.IsAlive)
        {
            return;
        }

        ctx.Battle.CleanseUnitStatuses(ctx.PrimaryTarget.Id);
    }
}

public sealed class DamageClusterEnemiesEffect : IAbilityEffectHandler
{
    public string EffectKey => "damage_cluster_enemies";

    public void Execute(EffectSpec spec, EffectExecutionContext ctx)
    {
        HexCoord? center = ctx.TargetHex ?? ctx.ResolvedSourceHex;
        if (!center.HasValue)
        {
            return;
        }

        int radius = Math.Max(1, spec.Radius);
        int amount = AbilityEffectRegistry.ComputeScaledAmount(spec, ctx.SourceUnit);
        Faction enemyFaction = ctx.SourceFaction == Faction.Player ? Faction.Enemy : Faction.Player;
        List<Unit> victims = AbilityEffectRegistry.GetLivingUnitsInRadius(ctx.Battle, enemyFaction, center.Value, radius);

        foreach (Unit victim in victims)
        {
            if (!victim.IsAlive)
            {
                continue;
            }

            AbilityEffectRegistry.DealDamageAndApplyStatus(spec, ctx, victim, amount);
        }
    }
}

public sealed class GainStarsPlayerEffect : IAbilityEffectHandler
{
    public string EffectKey => "gain_stars_player";

    public void Execute(EffectSpec spec, EffectExecutionContext ctx)
    {
        if (ctx.SourceFaction == Faction.Player && spec.Amount > 0)
        {
            ctx.Battle.AddStars(spec.Amount);
        }
    }
}

public sealed class ForgeConstructEffect : IAbilityEffectHandler
{
    private static readonly UnitDefId DefaultConstructId = new("forge_colossus_construct");

    public string EffectKey => "forge_construct";

    public void Execute(EffectSpec spec, EffectExecutionContext ctx)
    {
        UnitDefId constructId = spec.SummonUnitDefId ?? DefaultConstructId;
        int attackBonus = Math.Max(0, spec.Amount);
        int hpBonus = Math.Max(0, spec.Amount * 2);
        int shieldBonus = Math.Max(0, spec.Range);
        ctx.Battle.ForgeConstruct(constructId, attackBonus, hpBonus, shieldBonus);
    }
}

public sealed class DamageAllEnemiesPerStarEffect : IAbilityEffectHandler
{
    public string EffectKey => "damage_all_enemies_per_star";

    public void Execute(EffectSpec spec, EffectExecutionContext ctx)
    {
        int stars = ctx.Battle.Stars;
        int amount = AbilityEffectRegistry.ComputeScaledAmount(spec, ctx.SourceUnit) + (spec.Range * stars);
        if (spec.Radius > 0 && stars > 0)
        {
            ctx.Battle.TrySpendStars(stars);
        }

        if (amount <= 0)
        {
            return;
        }

        Faction enemyFaction = ctx.SourceFaction == Faction.Player ? Faction.Enemy : Faction.Player;
        var enemies = ctx.Battle.GetAliveUnits(enemyFaction).OrderBy(u => u.Id).ToList();
        foreach (Unit enemy in enemies)
        {
            if (!enemy.IsAlive)
            {
                continue;
            }

            AbilityEffectRegistry.DealDamageAndApplyStatus(spec, ctx, enemy, amount);
        }
    }
}

public sealed class PromoteAndShieldAllyEffect : IAbilityEffectHandler
{
    public string EffectKey => "promote_and_shield_ally";

    public void Execute(EffectSpec spec, EffectExecutionContext ctx)
    {
        Unit? target = AbilityEffectRegistry.ResolveAllyTarget(ctx);
        if (target is null)
        {
            return;
        }

        if (!target.IsCommander)
        {
            ctx.Battle.PromoteUnit(target.Id);
        }

        int shieldAmount = AbilityEffectRegistry.ComputeScaledAmount(spec, ctx.SourceUnit);
        if (shieldAmount > 0)
        {
            ctx.Battle.GrantShield(ctx.SourceUnit?.Id, target.Id, shieldAmount);
        }

        if (spec.Range > 0)
        {
            ctx.Battle.BuffUnitStats(target.Id, bonusHaste: spec.Range * 0.01);
        }
    }
}

public sealed class ShiftPolarityEffect : IAbilityEffectHandler
{
    public string EffectKey => "shift_polarity";

    public void Execute(EffectSpec spec, EffectExecutionContext ctx)
    {
        ctx.Battle.ShiftPolarity(Math.Max(0, spec.Amount));
    }
}

public sealed class GainConduitEffect : IAbilityEffectHandler
{
    public string EffectKey => "gain_conduit";

    public void Execute(EffectSpec spec, EffectExecutionContext ctx)
    {
        if (spec.Amount > 0)
        {
            ctx.Battle.AddConduit(spec.Amount);
        }
    }
}

public sealed class EclipsePolarityStrikeEffect : IAbilityEffectHandler
{
    public string EffectKey => "eclipse_polarity_strike";

    public void Execute(EffectSpec spec, EffectExecutionContext ctx)
    {
        int total = AbilityEffectRegistry.ComputeScaledAmount(spec, ctx.SourceUnit) + ctx.Battle.Conduit;
        if (total <= 0)
        {
            return;
        }

        if (ctx.Battle.Polarity == BattlePolarity.Solar)
        {
            Faction enemyFaction = ctx.SourceFaction == Faction.Player ? Faction.Enemy : Faction.Player;
            Unit? primaryEnemy = ctx.PrimaryTarget is not null && ctx.PrimaryTarget.IsAlive && ctx.PrimaryTarget.Faction == enemyFaction
                ? ctx.PrimaryTarget
                : ctx.Battle.GetAliveUnits(enemyFaction).OrderBy(u => u.CurrentHp + u.Shield).ThenBy(u => u.Id).FirstOrDefault();

            HexCoord? center = (primaryEnemy is not null ? ctx.Battle.Grid.GetUnitPosition(primaryEnemy.Id) : null)
                ?? ctx.TargetHex
                ?? ctx.ResolvedSourceHex;

            var victims = new List<Unit>();
            if (spec.Radius > 0 && center.HasValue)
            {
                victims.AddRange(AbilityEffectRegistry.GetLivingUnitsInRadius(ctx.Battle, enemyFaction, center.Value, spec.Radius));
                if (primaryEnemy is not null && !victims.Any(v => v.Id == primaryEnemy.Id))
                {
                    victims.Add(primaryEnemy);
                }
            }
            else if (primaryEnemy is not null)
            {
                victims.Add(primaryEnemy);
            }

            StatusType status = spec.Status ?? StatusType.PlasmaBurn;
            foreach (Unit victim in victims)
            {
                if (!victim.IsAlive)
                {
                    continue;
                }

                ctx.Battle.DealDamage(ctx.SourceUnit?.Id, victim.Id, total, DamageType.Flux, ctx.IsAbilityEffect);
                if (victim.IsAlive && spec.StatusStacks > 0)
                {
                    ctx.Battle.ApplyStatus(ctx.SourceUnit?.Id, victim.Id, status, spec.StatusStacks);
                }
            }
        }
        else
        {
            Unit? primaryAlly = ctx.PrimaryTarget is not null && ctx.PrimaryTarget.IsAlive && ctx.PrimaryTarget.Faction == ctx.SourceFaction
                ? ctx.PrimaryTarget
                : ctx.Battle.GetAliveUnits(ctx.SourceFaction).OrderBy(u => u.CurrentHp + u.Shield).ThenBy(u => u.Id).FirstOrDefault();

            HexCoord? center = (primaryAlly is not null ? ctx.Battle.Grid.GetUnitPosition(primaryAlly.Id) : null)
                ?? ctx.TargetHex
                ?? ctx.ResolvedSourceHex;

            var allies = new List<Unit>();
            if (spec.Radius > 0 && center.HasValue)
            {
                allies.AddRange(AbilityEffectRegistry.GetLivingUnitsInRadius(ctx.Battle, ctx.SourceFaction, center.Value, spec.Radius));
                if (primaryAlly is not null && !allies.Any(a => a.Id == primaryAlly.Id))
                {
                    allies.Add(primaryAlly);
                }
            }
            else if (primaryAlly is not null)
            {
                allies.Add(primaryAlly);
            }

            foreach (Unit ally in allies)
            {
                if (!ally.IsAlive)
                {
                    continue;
                }

                ctx.Battle.GrantShield(ctx.SourceUnit?.Id, ally.Id, total);
                if (spec.Range > 0 && ally.Stats.MaxMana > 0)
                {
                    ctx.Battle.GrantMana(ctx.SourceUnit?.Id, ally.Id, spec.Range);
                }
            }
        }
    }
}

public sealed class EclipsePolarityNovaEffect : IAbilityEffectHandler
{
    public string EffectKey => "eclipse_polarity_nova";

    public void Execute(EffectSpec spec, EffectExecutionContext ctx)
    {
        int total = AbilityEffectRegistry.ComputeScaledAmount(spec, ctx.SourceUnit) + ctx.Battle.Conduit;
        if (total <= 0)
        {
            return;
        }

        if (ctx.Battle.Polarity == BattlePolarity.Solar)
        {
            Faction enemyFaction = ctx.SourceFaction == Faction.Player ? Faction.Enemy : Faction.Player;
            StatusType status = spec.Status ?? StatusType.PlasmaBurn;
            var enemies = ctx.Battle.GetAliveUnits(enemyFaction).OrderBy(u => u.Id).ToList();
            foreach (Unit enemy in enemies)
            {
                if (!enemy.IsAlive)
                {
                    continue;
                }

                ctx.Battle.DealDamage(ctx.SourceUnit?.Id, enemy.Id, total, DamageType.Flux, ctx.IsAbilityEffect);
                if (enemy.IsAlive && spec.StatusStacks > 0)
                {
                    ctx.Battle.ApplyStatus(ctx.SourceUnit?.Id, enemy.Id, status, spec.StatusStacks);
                }
            }
        }
        else
        {
            var allies = ctx.Battle.GetAliveUnits(ctx.SourceFaction).OrderBy(u => u.Id).ToList();
            foreach (Unit ally in allies)
            {
                if (!ally.IsAlive)
                {
                    continue;
                }

                ctx.Battle.GrantShield(ctx.SourceUnit?.Id, ally.Id, total);
                if (spec.Range > 0 && ally.Stats.MaxMana > 0)
                {
                    ctx.Battle.GrantMana(ctx.SourceUnit?.Id, ally.Id, spec.Range);
                }
            }
        }
    }
}

public sealed class DetonatePlasmaBurnEffect : IAbilityEffectHandler
{
    public string EffectKey => "detonate_plasma_burn";

    public void Execute(EffectSpec spec, EffectExecutionContext ctx)
    {
        Faction enemyFaction = ctx.SourceFaction == Faction.Player ? Faction.Enemy : Faction.Player;
        Unit? target = ctx.PrimaryTarget is not null && ctx.PrimaryTarget.IsAlive
            ? ctx.PrimaryTarget
            : ctx.Battle.GetAliveUnits(enemyFaction)
                .Where(u => u.Statuses.GetStacks(StatusType.PlasmaBurn) > 0)
                .OrderByDescending(u => u.Statuses.GetStacks(StatusType.PlasmaBurn))
                .ThenBy(u => u.Id)
                .FirstOrDefault();

        if (target is null || !target.IsAlive)
        {
            return;
        }

        int stacks = target.Statuses.ConsumeAll(StatusType.PlasmaBurn);
        if (stacks <= 0)
        {
            return;
        }

        HexCoord? center = ctx.Battle.Grid.GetUnitPosition(target.Id) ?? ctx.TargetHex;
        int perStack = Math.Max(1, spec.Amount + (ctx.Battle.Conduit / 2));
        int damage = stacks * perStack;
        ctx.Battle.DealDamage(ctx.SourceUnit?.Id, target.Id, damage, DamageType.Flux, ctx.IsAbilityEffect);

        if (spec.Radius >= 1 && center.HasValue)
        {
            int splash = Math.Max(1, damage / 2);
            var nearby = AbilityEffectRegistry.GetLivingUnitsInRadius(ctx.Battle, enemyFaction, center.Value, spec.Radius)
                .Where(u => u.Id != target.Id)
                .ToList();

            foreach (Unit victim in nearby)
            {
                if (!victim.IsAlive)
                {
                    continue;
                }

                ctx.Battle.DealDamage(ctx.SourceUnit?.Id, victim.Id, splash, DamageType.Flux, ctx.IsAbilityEffect);
            }
        }
    }
}

public sealed class SwapAlliesAndBuffEffect : IAbilityEffectHandler
{
    public string EffectKey => "swap_allies_and_buff";

    public void Execute(EffectSpec spec, EffectExecutionContext ctx)
    {
        Unit? target = AbilityEffectRegistry.ResolveAllyTarget(ctx);
        if (target is null)
        {
            return;
        }

        Unit? commander = ctx.Battle.GetCommander(ctx.SourceFaction);
        Unit? partner = null;
        if (commander is not null && commander.IsAlive && commander.Id != target.Id)
        {
            partner = commander;
        }
        else
        {
            HexCoord? targetPos = ctx.Battle.Grid.GetUnitPosition(target.Id);
            partner = ctx.Battle.GetAliveUnits(ctx.SourceFaction)
                .Where(u => u.Id != target.Id)
                .OrderByDescending(u =>
                {
                    HexCoord? p = ctx.Battle.Grid.GetUnitPosition(u.Id);
                    return targetPos.HasValue && p.HasValue ? targetPos.Value.DistanceTo(p.Value) : -1;
                })
                .ThenBy(u => u.Id)
                .FirstOrDefault();
        }

        if (partner is null)
        {
            return;
        }

        ctx.Battle.SwapUnits(target.Id, partner.Id);

        int shieldAmount = AbilityEffectRegistry.ComputeScaledAmount(spec, ctx.SourceUnit);
        if (shieldAmount > 0)
        {
            ctx.Battle.GrantShield(ctx.SourceUnit?.Id, target.Id, shieldAmount);
            ctx.Battle.GrantShield(ctx.SourceUnit?.Id, partner.Id, shieldAmount);
        }

        if (spec.Range > 0)
        {
            ctx.Battle.BuffUnitStats(target.Id, bonusAttack: spec.Range);
            ctx.Battle.BuffUnitStats(partner.Id, bonusAttack: spec.Range);
        }
    }
}

public sealed class DashAndCleaveEffect : IAbilityEffectHandler
{
    public string EffectKey => "dash_and_cleave";

    public void Execute(EffectSpec spec, EffectExecutionContext ctx)
    {
        Unit? dasher = AbilityEffectRegistry.ResolveAllyTarget(ctx);
        if (dasher is null)
        {
            return;
        }

        HexCoord? startPos = ctx.Battle.Grid.GetUnitPosition(dasher.Id);
        if (!startPos.HasValue)
        {
            return;
        }

        Faction enemyFaction = ctx.SourceFaction == Faction.Player ? Faction.Enemy : Faction.Player;
        Unit? nearestEnemy = ctx.Battle.GetAliveUnits(enemyFaction)
            .OrderBy(e =>
            {
                HexCoord? p = ctx.Battle.Grid.GetUnitPosition(e.Id);
                return p.HasValue ? startPos.Value.DistanceTo(p.Value) : int.MaxValue;
            })
            .ThenBy(e => e.Id)
            .FirstOrDefault();

        if (nearestEnemy is not null && ctx.Battle.Grid.GetUnitPosition(nearestEnemy.Id) is HexCoord enemyPos)
        {
            ctx.Battle.DashUnitToward(dasher.Id, enemyPos, Math.Max(1, spec.Range));
        }

        HexCoord? newPos = ctx.Battle.Grid.GetUnitPosition(dasher.Id);
        if (!newPos.HasValue)
        {
            return;
        }

        int damage = AbilityEffectRegistry.ComputeScaledAmount(spec, ctx.SourceUnit);
        List<Unit> adjacentEnemies = AbilityEffectRegistry.GetLivingUnitsInRadius(ctx.Battle, enemyFaction, newPos.Value, radius: 1);
        foreach (Unit enemy in adjacentEnemies)
        {
            if (!enemy.IsAlive)
            {
                continue;
            }

            if (damage > 0)
            {
                ctx.Battle.DealDamage(dasher.Id, enemy.Id, damage, DamageType.Kinetic, ctx.IsAbilityEffect);
            }

            if (enemy.IsAlive && spec.Status.HasValue && spec.StatusStacks > 0)
            {
                ctx.Battle.ApplyStatus(dasher.Id, enemy.Id, spec.Status.Value, spec.StatusStacks);
            }
        }

        Unit? knockTarget = adjacentEnemies.FirstOrDefault(e => e.IsAlive);
        if (knockTarget is not null)
        {
            ctx.Battle.KnockbackUnit(
                dasher.Id,
                knockTarget.Id,
                newPos.Value,
                distance: 1,
                collisionDamage: damage,
                collisionStatus: spec.Status,
                collisionStatusStacks: spec.StatusStacks);
        }
    }
}

public sealed class KnockbackTargetEffect : IAbilityEffectHandler
{
    public string EffectKey => "knockback_target";

    public void Execute(EffectSpec spec, EffectExecutionContext ctx)
    {
        Unit? target = ctx.PrimaryTarget;
        if (target is null || !target.IsAlive)
        {
            return;
        }

        int collisionDamage = AbilityEffectRegistry.ComputeScaledAmount(spec, ctx.SourceUnit);
        int baseDamage = Math.Max(6, collisionDamage / 2);
        Unit? commander = ctx.Battle.GetCommander(ctx.SourceFaction);
        HexCoord awayFrom = ctx.ResolvedSourceHex
            ?? (commander is not null ? ctx.Battle.Grid.GetUnitPosition(commander.Id) : null)
            ?? HexCoord.FromOffset(0, 2);

        ctx.Battle.KnockbackUnit(
            ctx.SourceUnit?.Id,
            target.Id,
            awayFrom,
            Math.Max(1, spec.Range),
            collisionDamage,
            spec.Status,
            spec.StatusStacks);

        if (target.IsAlive)
        {
            ctx.Battle.DealDamage(ctx.SourceUnit?.Id, target.Id, baseDamage, DamageType.Kinetic, ctx.IsAbilityEffect);
        }
    }
}

public sealed class KnockbackAdjacentEnemiesEffect : IAbilityEffectHandler
{
    public string EffectKey => "knockback_adjacent_enemies";

    public void Execute(EffectSpec spec, EffectExecutionContext ctx)
    {
        HexCoord? center = ctx.TargetHex ?? ctx.ResolvedSourceHex;
        if (!center.HasValue)
        {
            return;
        }

        int radius = Math.Max(1, spec.Radius);
        int collisionDamage = AbilityEffectRegistry.ComputeScaledAmount(spec, ctx.SourceUnit);
        int baseDamage = Math.Max(6, collisionDamage / 2);
        int pushDistance = Math.Max(1, spec.Range > 0 ? spec.Range : 1);
        Faction enemyFaction = ctx.SourceFaction == Faction.Player ? Faction.Enemy : Faction.Player;

        List<Unit> victims = AbilityEffectRegistry.GetLivingUnitsInRadius(ctx.Battle, enemyFaction, center.Value, radius);
        foreach (Unit victim in victims)
        {
            if (!victim.IsAlive)
            {
                continue;
            }

            ctx.Battle.KnockbackUnit(
                ctx.SourceUnit?.Id,
                victim.Id,
                center.Value,
                pushDistance,
                collisionDamage,
                spec.Status,
                spec.StatusStacks);

            if (victim.IsAlive)
            {
                ctx.Battle.DealDamage(ctx.SourceUnit?.Id, victim.Id, baseDamage, DamageType.Kinetic, ctx.IsAbilityEffect);
            }
        }
    }
}

public sealed class PullEnemyAndExposeEffect : IAbilityEffectHandler
{
    public string EffectKey => "pull_enemy_and_expose";

    public void Execute(EffectSpec spec, EffectExecutionContext ctx)
    {
        Unit? target = ctx.PrimaryTarget;
        if (target is null || !target.IsAlive)
        {
            return;
        }

        Unit? commander = ctx.Battle.GetCommander(ctx.SourceFaction);
        HexCoord anchor = ctx.ResolvedSourceHex
            ?? (commander is not null ? ctx.Battle.Grid.GetUnitPosition(commander.Id) : null)
            ?? HexCoord.FromOffset(1, 2);

        ctx.Battle.PullUnitToward(target.Id, anchor, Math.Max(1, spec.Range));

        int damage = AbilityEffectRegistry.ComputeScaledAmount(spec, ctx.SourceUnit);
        if (target.IsAlive && damage > 0)
        {
            ctx.Battle.DealDamage(ctx.SourceUnit?.Id, target.Id, damage, DamageType.Kinetic, ctx.IsAbilityEffect);
        }

        if (target.IsAlive && spec.Status.HasValue && spec.StatusStacks > 0)
        {
            ctx.Battle.ApplyStatus(ctx.SourceUnit?.Id, target.Id, spec.Status.Value, spec.StatusStacks);
        }
    }
}

public sealed class GrantShieldScaledByStarsEffect : IAbilityEffectHandler
{
    public string EffectKey => "grant_shield_scaled_by_stars";

    public void Execute(EffectSpec spec, EffectExecutionContext ctx)
    {
        Unit? target = AbilityEffectRegistry.ResolveAllyTarget(ctx);
        if (target is null)
        {
            return;
        }

        int amount = AbilityEffectRegistry.ComputeScaledAmount(spec, ctx.SourceUnit) + (spec.Range * ctx.Battle.Stars);
        if (amount > 0)
        {
            ctx.Battle.GrantShield(ctx.SourceUnit?.Id, target.Id, amount);
        }
    }
}

public sealed class DamageTargetPerShieldEffect : IAbilityEffectHandler
{
    public string EffectKey => "damage_target_per_shield";

    public void Execute(EffectSpec spec, EffectExecutionContext ctx)
    {
        if (ctx.PrimaryTarget is null || !ctx.PrimaryTarget.IsAlive)
        {
            return;
        }

        Unit? victim;
        int shieldSource;
        if (ctx.PrimaryTarget.Faction == ctx.SourceFaction)
        {
            shieldSource = ctx.PrimaryTarget.Shield;
            HexCoord? anchorPos = ctx.Battle.Grid.GetUnitPosition(ctx.PrimaryTarget.Id) ?? ctx.TargetHex;
            Faction enemyFaction = ctx.SourceFaction == Faction.Player ? Faction.Enemy : Faction.Player;
            victim = ctx.Battle.GetAliveUnits(enemyFaction)
                .OrderBy(e =>
                {
                    HexCoord? p = ctx.Battle.Grid.GetUnitPosition(e.Id);
                    return anchorPos.HasValue && p.HasValue ? anchorPos.Value.DistanceTo(p.Value) : int.MaxValue;
                })
                .ThenBy(e => e.Id)
                .FirstOrDefault();
        }
        else
        {
            shieldSource = ctx.SourceUnit?.Shield ?? 0;
            victim = ctx.PrimaryTarget;
        }

        if (victim is null || !victim.IsAlive)
        {
            return;
        }

        double shieldRatio = spec.FluxScaling > 0.0 ? spec.FluxScaling : 0.75;
        int baseDamage = spec.Amount + (int)Math.Round(shieldSource * shieldRatio);
        if (ctx.SourceUnit is not null && ctx.SourceUnit.Tier >= 3)
        {
            baseDamage = (int)Math.Round(baseDamage * ctx.SourceUnit.ApexAbilityMultiplier);
        }

        AbilityEffectRegistry.DealDamageAndApplyStatus(spec, ctx, victim, Math.Max(0, baseDamage));
    }
}

public sealed class DamageAllEnemiesPerBlightEffect : IAbilityEffectHandler
{
    public string EffectKey => "damage_all_enemies_per_blight";

    public void Execute(EffectSpec spec, EffectExecutionContext ctx)
    {
        Faction enemyFaction = ctx.SourceFaction == Faction.Player ? Faction.Enemy : Faction.Player;
        int baseDamage = AbilityEffectRegistry.ComputeScaledAmount(spec, ctx.SourceUnit);
        int perBlight = Math.Max(1, spec.Radius);

        foreach (Unit enemy in ctx.Battle.GetAliveUnits(enemyFaction).OrderBy(u => u.Id))
        {
            if (!enemy.IsAlive)
            {
                continue;
            }

            int blightStacks = enemy.Statuses.GetStacks(StatusType.Blight);
            int totalDamage = Math.Max(0, baseDamage + (blightStacks * perBlight));
            AbilityEffectRegistry.DealDamageAndApplyStatus(spec, ctx, enemy, totalDamage);
        }
    }
}

public sealed class HasteAndManaAllAlliesEffect : IAbilityEffectHandler
{
    public string EffectKey => "haste_and_mana_all_allies";

    public void Execute(EffectSpec spec, EffectExecutionContext ctx)
    {
        double hasteBonus = Math.Max(0.0, spec.FluxScaling);
        int manaBonus = Math.Max(0, spec.Amount);
        int shieldBonus = Math.Max(0, spec.StatusStacks);

        foreach (Unit ally in ctx.Battle.GetAliveUnits(ctx.SourceFaction).OrderBy(u => u.Id))
        {
            if (!ally.IsAlive)
            {
                continue;
            }

            if (hasteBonus > 0.0)
            {
                ctx.Battle.BuffUnitStats(ally.Id, bonusHaste: hasteBonus);
            }

            if (manaBonus > 0)
            {
                ctx.Battle.GrantMana(ctx.SourceUnit?.Id, ally.Id, manaBonus);
            }

            if (shieldBonus > 0)
            {
                ctx.Battle.GrantShield(ctx.SourceUnit?.Id, ally.Id, shieldBonus);
            }
        }
    }
}

public sealed class ShieldAllAlliesPerForgeEffect : IAbilityEffectHandler
{
    public string EffectKey => "shield_all_allies_per_forge";

    public void Execute(EffectSpec spec, EffectExecutionContext ctx)
    {
        IReadOnlyList<Unit> allies = ctx.Battle.GetAliveUnits(ctx.SourceFaction);
        int totalForges = 0;
        bool hasForgeUnit = false;
        for (int i = 0; i < allies.Count; i++)
        {
            totalForges += allies[i].ForgeCount;
            if (allies[i].Definition.Traits?.Contains(UnitTrait.Forge) == true)
            {
                hasForgeUnit = true;
            }
        }

        if (totalForges == 0 && hasForgeUnit)
        {
            totalForges = 1;
        }

        int perForge = Math.Max(1, spec.Radius);
        int amount = AbilityEffectRegistry.ComputeScaledAmount(spec, ctx.SourceUnit) + (totalForges * perForge);
        if (amount <= 0)
        {
            return;
        }

        foreach (Unit ally in allies.OrderBy(u => u.Id))
        {
            if (ally.IsAlive)
            {
                ctx.Battle.GrantShield(ctx.SourceUnit?.Id, ally.Id, amount);
            }
        }
    }
}

public sealed class ConduitSurgeDamageAllEffect : IAbilityEffectHandler
{
    public string EffectKey => "conduit_surge_damage_all";

    public void Execute(EffectSpec spec, EffectExecutionContext ctx)
    {
        Faction enemyFaction = ctx.SourceFaction == Faction.Player ? Faction.Enemy : Faction.Player;
        int perConduit = Math.Max(1, spec.Radius);
        int damage = Math.Max(0, AbilityEffectRegistry.ComputeScaledAmount(spec, ctx.SourceUnit) + (ctx.Battle.Conduit * perConduit));

        foreach (Unit enemy in ctx.Battle.GetAliveUnits(enemyFaction).OrderBy(u => u.Id))
        {
            if (!enemy.IsAlive)
            {
                continue;
            }

            AbilityEffectRegistry.DealDamageAndApplyStatus(spec, ctx, enemy, damage);
        }

        ctx.Battle.ShiftPolarity();
    }
}

public sealed class PullAllEnemiesToCenterEffect : IAbilityEffectHandler
{
    public string EffectKey => "pull_all_enemies_to_center";

    public void Execute(EffectSpec spec, EffectExecutionContext ctx)
    {
        Unit? commander = ctx.Battle.GetCommander(ctx.SourceFaction);
        HexCoord center = ctx.TargetHex
            ?? ctx.ResolvedSourceHex
            ?? (commander is not null ? ctx.Battle.Grid.GetUnitPosition(commander.Id) : null)
            ?? HexCoord.FromOffset(3, 2);

        Faction enemyFaction = ctx.SourceFaction == Faction.Player ? Faction.Enemy : Faction.Player;
        int pullSteps = Math.Max(1, spec.Range);
        int damage = Math.Max(0, AbilityEffectRegistry.ComputeScaledAmount(spec, ctx.SourceUnit));

        List<Unit> enemies = ctx.Battle.GetAliveUnits(enemyFaction)
            .OrderBy(e =>
            {
                HexCoord? p = ctx.Battle.Grid.GetUnitPosition(e.Id);
                return p.HasValue ? center.DistanceTo(p.Value) : int.MaxValue;
            })
            .ThenBy(e => e.Id)
            .ToList();

        foreach (Unit enemy in enemies)
        {
            if (!enemy.IsAlive)
            {
                continue;
            }

            ctx.Battle.PullUnitToward(enemy.Id, center, pullSteps);
            if (enemy.IsAlive)
            {
                AbilityEffectRegistry.DealDamageAndApplyStatus(spec, ctx, enemy, damage);
            }
        }
    }
}

public sealed class BuffTargetCritAndLeechEffect : IAbilityEffectHandler
{
    public string EffectKey => "buff_target_crit_and_leech";

    public void Execute(EffectSpec spec, EffectExecutionContext ctx)
    {
        Unit? target = AbilityEffectRegistry.ResolveAllyTarget(ctx);
        if (target is null)
        {
            return;
        }

        int bonusAttack = Math.Max(0, spec.Amount);
        int bonusFlux = Math.Max(0, spec.Radius);
        double bonusHaste = Math.Max(0.0, spec.FluxScaling);
        if (bonusAttack > 0 || bonusFlux > 0 || bonusHaste > 0.0)
        {
            ctx.Battle.BuffUnitStats(target.Id, bonusAttack: bonusAttack, bonusFlux: bonusFlux, bonusHaste: bonusHaste);
        }

        if (spec.Range > 0)
        {
            var leechAdjustment = new TriggerDefinition(
                Id: new AugmentDefId("__inline_leech_buff"),
                Name: "Siphon Buff",
                Description: string.Empty,
                EventKind: string.Empty,
                Priority: TriggerPriority.Augment,
                OwnerOnly: true,
                AlliedOnly: false,
                Effects: [],
                BonusLeech: spec.Range / 100.0);
            target.ApplyEquipmentTriggerStats(leechAdjustment);
        }

        if (spec.StatusStacks > 0 && target.IsAlive)
        {
            ctx.Battle.GrantShield(ctx.SourceUnit?.Id, target.Id, spec.StatusStacks);
        }
    }
}
