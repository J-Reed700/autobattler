using AstralBreach.Domain.Combat.Entities;
using AstralBreach.Domain.Content.Effects.Targeting;

namespace AstralBreach.Domain.Combat.Abilities.Execution.Targeting;

/// <summary>The source unit while it lives.</summary>
internal sealed class SelfChooser : TargetChooser<SelfSelector>
{
    protected override IEnumerable<Unit> Choose(SelfSelector selector, StepRun run) => IfAlive(run.Context.SourceUnit);
}
