using AstralBreach.Domain.Events;

namespace AstralBreach.Client.Scenes.UI.Battle.Juice.Handlers;

/// <summary>
/// Damage: a shield broken when the hit was absorbed and left the target without one, plain damage otherwise, and a
/// big hit when the player's side dealt at least <see cref="BigHitDamage"/>.
/// </summary>
internal sealed class DamageDealtJuice : EventJuice<DamageDealtEvent>
{
    private const int BigHitDamage = 24;

    public override void Note(DamageDealtEvent ev, JuiceBatch batch)
    {
        bool shieldBroke = ev.Damage.ShieldAbsorbed > 0 && batch.IsShieldDepleted(ev.TargetId);
        batch.Mark(shieldBroke ? BatchMoment.ShieldBreak : BatchMoment.Damage);

        if (ev.Damage.FinalAmount >= BigHitDamage && ev.SourceId is { } source && batch.IsPlayerUnit(source))
        {
            batch.Mark(BatchMoment.BigPlayerHit);
        }
    }
}
