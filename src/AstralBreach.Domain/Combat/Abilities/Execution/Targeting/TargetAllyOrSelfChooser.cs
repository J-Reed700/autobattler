using AstralBreach.Domain.Combat.Entities;
using AstralBreach.Domain.Content.Effects.Targeting;

namespace AstralBreach.Domain.Combat.Abilities.Execution.Targeting;

/// <summary>The primary target if it is a living ally, else the source unit if it is a living ally.</summary>
internal sealed class TargetAllyOrSelfChooser : TargetChooser<TargetAllyOrSelfSelector>
{
    protected override IEnumerable<Unit> Choose(TargetAllyOrSelfSelector selector, StepRun run)
    {
        EffectContext context = run.Context;
        Unit? chosen = IsLivingAlly(context.PrimaryTarget, context) ? context.PrimaryTarget : context.SourceUnit;
        return IsLivingAlly(chosen, context) ? [chosen!] : [];
    }

    private static bool IsLivingAlly(Unit? unit, EffectContext context) =>
        unit is { IsAlive: true } && unit.Faction == context.SourceFaction;
}
