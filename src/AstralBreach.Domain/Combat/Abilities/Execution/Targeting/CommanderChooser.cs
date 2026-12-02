using AstralBreach.Domain.Combat.Entities;
using AstralBreach.Domain.Content.Effects.Targeting;

namespace AstralBreach.Domain.Combat.Abilities.Execution.Targeting;

/// <summary>The source's living commander.</summary>
internal sealed class CommanderChooser : TargetChooser<CommanderSelector>
{
    protected override IEnumerable<Unit> Choose(CommanderSelector selector, StepRun run) =>
        IfAlive(run.Battle.GetCommander(run.Context.SourceFaction));
}
