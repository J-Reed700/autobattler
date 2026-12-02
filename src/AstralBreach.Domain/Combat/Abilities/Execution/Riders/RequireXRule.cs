using AstralBreach.Domain.Content.Effects.Riders;

namespace AstralBreach.Domain.Combat.Abilities.Execution.Riders;

/// <summary>The step runs only when at least 1 X was spent.</summary>
internal sealed class RequireXRule : RiderRule<RequireXRider>
{
    protected override bool Permits(RequireXRider rider, StepRun run) => run.Context.XValue >= 1;
}
