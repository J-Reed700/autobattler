using AstralBreach.Domain.Content.Effects.Riders;

namespace AstralBreach.Domain.Combat.Abilities.Execution.Riders;

/// <summary>After the last target, the battle's polarity shifts.</summary>
internal sealed class ShiftPolarityAfterRule : RiderRule<ShiftPolarityAfterRider>
{
    protected override void After(ShiftPolarityAfterRider rider, StepRun run) =>
        run.Battle.ShiftPolarity(rider.BonusConduit);
}
