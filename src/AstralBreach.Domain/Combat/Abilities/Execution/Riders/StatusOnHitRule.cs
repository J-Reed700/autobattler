using AstralBreach.Domain.Combat.Entities;
using AstralBreach.Domain.Content.Effects.Riders;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Combat.Abilities.Execution.Riders;

/// <summary>Each unit a hit leaves alive gets the status, from the hit's attacker.</summary>
internal sealed class StatusOnHitRule : RiderRule<StatusOnHitRider>
{
    protected override void OnHit(StatusOnHitRider rider, StepRun run, UnitId? attackerId, Unit victim)
    {
        if (victim.IsAlive)
        {
            run.Battle.ApplyStatus(attackerId, victim.Id, rider.Status, rider.Stacks);
        }
    }
}
