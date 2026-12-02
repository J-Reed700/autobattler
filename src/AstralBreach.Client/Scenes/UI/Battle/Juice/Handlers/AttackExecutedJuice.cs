using AstralBreach.Domain.Events;

namespace AstralBreach.Client.Scenes.UI.Battle.Juice.Handlers;

/// <summary>An attack: a crit, which is a big hit when the player's side lands it, or a plain attack.</summary>
internal sealed class AttackExecutedJuice : EventJuice<AttackExecutedEvent>
{
    public override void Note(AttackExecutedEvent ev, JuiceBatch batch)
    {
        if (!ev.IsCritical)
        {
            batch.Mark(BatchMoment.Attack);
            return;
        }

        batch.Mark(BatchMoment.Crit);
        if (batch.IsPlayerUnit(ev.AttackerId))
        {
            batch.Mark(BatchMoment.BigPlayerHit);
        }
    }
}
