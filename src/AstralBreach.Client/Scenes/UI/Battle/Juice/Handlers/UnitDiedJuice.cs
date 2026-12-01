using AstralBreach.Domain.Events;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Client.Scenes.UI.Battle.Juice.Handlers;

/// <summary>A death, which counts toward the kill streak when an enemy died.</summary>
internal sealed class UnitDiedJuice : EventJuice<UnitDiedEvent>
{
    public override void Note(UnitDiedEvent ev, JuiceBatch batch)
    {
        batch.Mark(BatchMoment.Death);
        if (ev.Faction == Faction.Enemy)
        {
            batch.CountKill();
        }
    }
}
