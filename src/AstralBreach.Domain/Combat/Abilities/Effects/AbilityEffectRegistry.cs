using System.Collections.Frozen;
using AstralBreach.Domain.Combat.Entities;
using AstralBreach.Domain.Combat.ValueObjects;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Combat.Abilities.Effects;

public sealed class AbilityEffectRegistry : IAbilityEffectRegistry
{
    private readonly Dictionary<string, IAbilityEffectHandler> _handlers;

    public AbilityEffectRegistry(IEnumerable<IAbilityEffectHandler>? handlers = null)
    {
        IEnumerable<IAbilityEffectHandler> source = handlers ?? CreateDefaultHandlers();
        _handlers = source.ToDictionary(h => h.EffectKey, StringComparer.OrdinalIgnoreCase);
        RegisteredEffectKeys = _handlers.Keys.ToFrozenSet(StringComparer.OrdinalIgnoreCase);
    }

    public IReadOnlySet<string> RegisteredEffectKeys { get; }

    public void ExecuteEffects(IReadOnlyList<EffectSpec> effects, EffectExecutionContext ctx)
    {
        ArgumentNullException.ThrowIfNull(effects);
        for (int i = 0; i < effects.Count; i++)
        {
            EffectSpec spec = effects[i];
            if (!_handlers.TryGetValue(spec.EffectKey, out IAbilityEffectHandler? handler))
            {
                throw new InvalidOperationException($"No effect handler is registered for effect key '{spec.EffectKey}'.");
            }

            handler.Execute(spec, ctx);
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
