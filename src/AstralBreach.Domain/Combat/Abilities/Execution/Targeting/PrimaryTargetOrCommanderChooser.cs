using AstralBreach.Domain.Combat.Entities;
using AstralBreach.Domain.Content.Effects.Targeting;

namespace AstralBreach.Domain.Combat.Abilities.Execution.Targeting;

/// <summary>The primary target, or the source's commander when there is none; nobody if that one is dead.</summary>
internal sealed class PrimaryTargetOrCommanderChooser : TargetChooser<PrimaryTargetOrCommanderSelector>
{
    protected override IEnumerable<Unit> Choose(PrimaryTargetOrCommanderSelector selector, StepRun run) =>
        IfAlive(run.Context.PrimaryTarget ?? run.Battle.GetCommander(run.Context.SourceFaction));
}
