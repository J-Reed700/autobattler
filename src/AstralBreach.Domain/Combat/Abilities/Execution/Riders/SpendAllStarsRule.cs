using AstralBreach.Domain.Content.Effects.Riders;

namespace AstralBreach.Domain.Combat.Abilities.Execution.Riders;

/// <summary>Before the first target, the stars the step started with are spent.</summary>
internal sealed class SpendAllStarsRule : RiderRule<SpendAllStarsRider>
{
    protected override void Before(SpendAllStarsRider rider, StepRun run)
    {
        if (run.StartStars > 0)
        {
            run.Battle.TrySpendStars(run.StartStars);
        }
    }
}
