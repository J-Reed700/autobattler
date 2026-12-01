using AstralBreach.Domain.Events;

namespace AstralBreach.Client.Scenes.UI.Battle.Juice.Handlers;

/// <summary>A promotion, and the tier it reached.</summary>
internal sealed class UnitPromotedJuice : EventJuice<UnitPromotedEvent>
{
    public override void Note(UnitPromotedEvent ev, JuiceBatch batch)
    {
        batch.Mark(BatchMoment.Promote);
        batch.Promoted(ev.NewTier);
    }
}
