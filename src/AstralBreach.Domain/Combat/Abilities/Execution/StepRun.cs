using AstralBreach.Domain.Combat.Entities;
using AstralBreach.Domain.Combat.ValueObjects;
using AstralBreach.Domain.Content.Effects.Amounts;
using AstralBreach.Domain.Content.Effects.Riders;
using AstralBreach.Domain.Content.Effects.Targeting;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Combat.Abilities.Execution;

/// <summary>
/// One run of a targeted step. It keeps what the step started with (the stars, the conduit and each hex point
/// once resolved), computes amounts, and passes every hit to the step's riders.
/// </summary>
internal sealed class StepRun
{
    private readonly EffectKinds _kinds;
    private readonly IReadOnlyList<StepRider> _riders;
    private readonly Dictionary<HexPoint, HexCoord?> _points = new(ReferenceEqualityComparer.Instance);

    public StepRun(EffectContext context, IReadOnlyList<StepRider> riders, EffectKinds kinds)
    {
        Context = context;
        _riders = riders;
        _kinds = kinds;
        StartEmbers = context.Battle.Embers;
        StartConduit = context.Battle.Conduit;
    }

    public EffectContext Context { get; }

    public IBattleCombatContext Battle => Context.Battle;

    public int StartEmbers { get; }

    public int StartConduit { get; }

    /// <summary>Whether a hit of this step has left a unit dead.</summary>
    public bool AnyKilled { get; private set; }

    public int Evaluate(Amount amount, Unit target) => _kinds.Amounts.For(amount).Evaluate(amount, this, target);

    /// <summary>The point's hex, resolved the first time the step asks and the same for the rest of the step.</summary>
    public HexCoord? Resolve(HexPoint point)
    {
        if (!_points.TryGetValue(point, out HexCoord? hex))
        {
            hex = Context.Resolve(point);
            _points[point] = hex;
        }

        return hex;
    }

    public bool Permitted() => _riders.All(rider => _kinds.Riders.For(rider).Permits(rider, this));

    public void Before()
    {
        foreach (StepRider rider in _riders)
        {
            _kinds.Riders.For(rider).Before(rider, this);
        }
    }

    public void After()
    {
        foreach (StepRider rider in _riders)
        {
            _kinds.Riders.For(rider).After(rider, this);
        }
    }

    /// <summary>
    /// Hits the victim for amount, with the attacker as the damage's source. A hit of 0 or less deals no damage
    /// but is still a hit: the step's riders see it either way.
    /// </summary>
    public void Strike(UnitId? attackerId, Unit victim, int amount, DamageType damageType)
    {
        DamageResult result = amount > 0
            ? Battle.DealDamage(attackerId, victim.Id, amount, damageType, DamageOrigin.Ability)
            : default;
        foreach (StepRider rider in _riders)
        {
            _kinds.Riders.For(rider).OnHit(rider, this, attackerId, victim);
        }

        AnyKilled = AnyKilled || result.KilledTarget || !victim.IsAlive;
    }
}
