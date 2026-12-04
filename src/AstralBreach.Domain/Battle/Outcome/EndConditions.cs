using AstralBreach.Domain.Battle.Spawning;
using AstralBreach.Domain.Battle.Timeline;
using AstralBreach.Domain.Battle.Units;
using AstralBreach.Domain.Combat.Entities;
using AstralBreach.Domain.Events;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Battle.Outcome;

/// <summary>
/// Decides when the battle is over: lost when the player's commander falls; won when a boss fight's boss falls, or
/// when every enemy of any other fight has fallen and no wave is still to come.
/// </summary>
internal sealed class EndConditions(
    bool isBossEncounter,
    BattleRoster roster,
    EnemyWaves waves,
    BattleTimeline timeline,
    IDomainEventBus bus)
{
    /// <summary>
    /// Delivers the events raised so far, so that everything they set off has happened, then ends a battle still on
    /// when it is lost or won and delivers the end, which reports the commander's HP left.
    /// </summary>
    public void Judge(Unit commander)
    {
        bus.Flush();
        Evaluate(commander);
        bus.Flush();
    }

    private void Evaluate(Unit commander)
    {
        if (!timeline.IsInProgress)
        {
            return;
        }

        if (!commander.IsAlive)
        {
            End(BattleOutcome.Defeat, commanderHpLeft: 0);
        }
        else if (EnemyIsBeaten())
        {
            End(BattleOutcome.Victory, commander.CurrentHp);
        }
    }

    private bool EnemyIsBeaten() => isBossEncounter
        ? !roster.GetAlive(Faction.Enemy).Any(unit => unit.IsBoss) && !waves.HasPendingBoss
        : roster.GetAlive(Faction.Enemy).Count == 0 && !waves.AnyPending;

    private void End(BattleOutcome outcome, int commanderHpLeft)
    {
        timeline.End(outcome);
        bus.Publish(new BattleEndedEvent(timeline.CurrentTick, outcome, commanderHpLeft));
    }
}
