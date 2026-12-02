using AstralBreach.Domain.Content.Effects.Riders;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Combat.Abilities.Execution.Riders;

/// <summary>After the last target, if a hit of the step left a unit dead, the player gains energy and draws cards.</summary>
internal sealed class RewardOnKillRule : RiderRule<RewardOnKillRider>
{
    protected override void After(RewardOnKillRider rider, StepRun run)
    {
        if (!run.AnyKilled || run.Context.SourceFaction != Faction.Player)
        {
            return;
        }

        if (rider.Energy > 0)
        {
            run.Battle.AddPlayerEnergy(rider.Energy);
        }

        if (rider.Cards > 0)
        {
            run.Battle.DrawPlayerCards(rider.Cards);
        }
    }
}
