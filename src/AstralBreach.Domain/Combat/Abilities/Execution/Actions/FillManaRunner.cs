using AstralBreach.Domain.Combat.Entities;
using AstralBreach.Domain.Content.Effects.Actions;

namespace AstralBreach.Domain.Combat.Abilities.Execution.Actions;

/// <summary>A target that uses mana is granted what it lacks of its maximum.</summary>
internal sealed class FillManaRunner : ActionRunner<FillManaAction>
{
    protected override void Apply(FillManaAction action, StepRun run, Unit target)
    {
        if (target.Stats.Mana.Max > 0 && target.Mana < target.Stats.Mana.Max)
        {
            run.Battle.GrantMana(run.Context.SourceId, target.Id, target.Stats.Mana.Max - target.Mana);
        }
    }
}
