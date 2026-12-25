using AstralBreach.Domain.Events;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Client.Scenes.UI.Battle.Juice.Handlers;

/// <summary>
/// Damage: a shield broken when the hit took the target's last shield, plain damage otherwise, knockback collision
/// damage when a knocked unit strikes a wall or blocker, and a big hit when the player's side dealt at least
/// <see cref="BigHitDamage"/>.
/// </summary>
internal sealed class DamageDealtJuice : EventJuice<DamageDealtEvent>
{
    private const int BigHitDamage = 24;

    public override void Note(DamageDealtEvent ev, JuiceBatch batch)
    {
        batch.Mark(ev.Damage.BrokeShield ? BatchMoment.ShieldBreak : BatchMoment.Damage);

        if (ev.Damage.Origin == DamageOrigin.Collision && ev.Damage.FinalAmount > 0)
        {
            batch.Mark(BatchMoment.KnockbackCollision);
        }

        if (ev.Damage.FinalAmount >= BigHitDamage && ev.SourceId is { } source && batch.IsPlayerUnit(source))
        {
            batch.Mark(BatchMoment.BigPlayerHit);
        }
    }
}
