using AstralBreach.Domain.Content.Effects.Riders;

namespace AstralBreach.Domain.Combat.Abilities.Execution.Riders;

/// <summary>Before the first target, the Embers the step started with are spent.</summary>
internal sealed class SpendAllEmbersRule : RiderRule<SpendAllEmbersRider>
{
    protected override void Before(SpendAllEmbersRider rider, StepRun run)
    {
        if (run.StartEmbers > 0 && !run.Battle.TrySpendEmbers(run.StartEmbers))
        {
            throw new InvalidOperationException($"Could not spend {run.StartEmbers} Embers captured at step start.");
        }
    }
}
