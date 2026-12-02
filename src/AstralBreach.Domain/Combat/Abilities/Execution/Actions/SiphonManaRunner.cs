using AstralBreach.Domain.Combat.Entities;
using AstralBreach.Domain.Content.Effects.Actions;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Combat.Abilities.Execution.Actions;

/// <summary>
/// Drains mana from the target, then grants what was drained (at least MinimumGrant) to each of the allies that
/// use mana nearest the point, up to Recipients of them. Without a point, nobody is granted any.
/// </summary>
internal sealed class SiphonManaRunner : ActionRunner<SiphonManaAction>
{
    protected override void Apply(SiphonManaAction action, StepRun run, Unit target)
    {
        EffectContext context = run.Context;
        double drained = run.Battle.DrainMana(context.SourceId, target.Id, action.ManaDrained);
        double grant = Math.Max(drained, action.MinimumGrant);
        if (run.Resolve(action.RecipientsNear) is not HexCoord near)
        {
            return;
        }

        List<Unit> recipients =
        [
            .. UnitQueries.NearestFirst(run.Battle, context.SourceFaction, near)
                .Where(ally => ally.Stats.Mana.Max > 0)
                .Take(action.Recipients),
        ];
        foreach (Unit ally in recipients)
        {
            run.Battle.GrantMana(context.SourceId, ally.Id, grant);
        }
    }
}
