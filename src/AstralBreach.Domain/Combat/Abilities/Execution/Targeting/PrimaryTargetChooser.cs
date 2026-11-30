using AstralBreach.Domain.Combat.Entities;
using AstralBreach.Domain.Content.Effects.Targeting;

namespace AstralBreach.Domain.Combat.Abilities.Execution.Targeting;

/// <summary>The primary target while it lives, whichever side it is on.</summary>
internal sealed class PrimaryTargetChooser : TargetChooser<PrimaryTargetSelector>
{
    protected override IEnumerable<Unit> Choose(PrimaryTargetSelector selector, StepRun run) =>
        IfAlive(run.Context.PrimaryTarget);
}
