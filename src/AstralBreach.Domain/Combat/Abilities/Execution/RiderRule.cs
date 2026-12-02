using AstralBreach.Domain.Combat.Entities;
using AstralBreach.Domain.Content.Effects.Riders;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Combat.Abilities.Execution;

/// <summary>
/// Applies riders of kind TRider at the points of a step they care about: whether it runs at all, before its
/// first target, on each hit, and after its last target. A rider ignores the points it does not override.
/// </summary>
internal abstract class RiderRule<TRider> : IRiderRule
    where TRider : StepRider
{
    public Type Kind => typeof(TRider);

    public bool Permits(StepRider rider, StepRun run) => Permits((TRider)rider, run);

    public void Before(StepRider rider, StepRun run) => Before((TRider)rider, run);

    public void OnHit(StepRider rider, StepRun run, UnitId? attackerId, Unit victim) =>
        OnHit((TRider)rider, run, attackerId, victim);

    public void After(StepRider rider, StepRun run) => After((TRider)rider, run);

    protected virtual bool Permits(TRider rider, StepRun run) => true;

    protected virtual void Before(TRider rider, StepRun run)
    {
    }

    protected virtual void OnHit(TRider rider, StepRun run, UnitId? attackerId, Unit victim)
    {
    }

    protected virtual void After(TRider rider, StepRun run)
    {
    }
}
