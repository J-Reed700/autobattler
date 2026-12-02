using AstralBreach.Domain.Combat.Entities;
using AstralBreach.Domain.Content.Effects.Targeting;

namespace AstralBreach.Domain.Combat.Abilities.Execution.Targeting;

/// <summary>The side's living unit with the lowest share of its Max HP left.</summary>
internal sealed class LowestHealthRatioChooser : TargetChooser<LowestHealthRatioSelector>
{
    protected override IEnumerable<Unit> Choose(LowestHealthRatioSelector selector, StepRun run) =>
        IfAlive(UnitQueries.LowestHealthRatio(run.Battle, run.Context.FactionOf(selector.Side)));
}
