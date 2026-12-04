using AstralBreach.Domain.Combat.Entities;
using AstralBreach.Domain.Content.Traits;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Battle;

/// <summary>Applies the Blight synergy's periodic burn damage to each afflicted side.</summary>
internal static class BlightBurn
{
    public static void OnInterval(BattleAggregate battle)
    {
        if (battle.CurrentTick % (BattleTempo.TicksPerSecond * BlightBonuses.BurnIntervalSeconds) == 0)
        {
            BurnSide(battle, Faction.Enemy);
            BurnSide(battle, Faction.Player);
        }

        battle.EventBus.Flush();
    }

    private static void BurnSide(BattleAggregate battle, Faction burning)
    {
        int blightDot = battle.SynergiesOf(burning.Opposing()).BlightDotPerStack;
        if (blightDot <= 0)
        {
            return;
        }

        foreach (Unit unit in battle.GetAliveUnits(burning).OrderBy(u => u.Id))
        {
            int stacks = unit.Statuses.GetStacks(StatusType.Blight);
            if (stacks > 0)
            {
                battle.DealDamage(sourceId: null, unit.Id, stacks * blightDot, DamageType.Flux, DamageOrigin.BlightBurn);
                unit.ConsumeStatusStacks(StatusType.Blight, BlightBonuses.StacksShedPerBurn);
            }
        }
    }
}
