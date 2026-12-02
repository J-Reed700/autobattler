using AstralBreach.Domain.Combat.Entities;
using AstralBreach.Domain.Content.Effects.Targeting;

namespace AstralBreach.Domain.Combat.Abilities.Execution.Targeting;

/// <summary>The primary target if it is a living ally other than a commander.</summary>
internal sealed class TargetNonCommanderAllyChooser : TargetChooser<TargetNonCommanderAllySelector>
{
    protected override IEnumerable<Unit> Choose(TargetNonCommanderAllySelector selector, StepRun run)
    {
        Unit? primary = run.Context.PrimaryTarget;
        return primary is { IsAlive: true, IsCommander: false } && primary.Faction == run.Context.SourceFaction
            ? [primary]
            : [];
    }
}
