using AstralBreach.Domain.Events;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Client.Scenes.UI.Battle.Juice.Handlers;

/// <summary>A promotion, and the stage it reached.</summary>
internal sealed class UnitPromotedJuice : EventJuice<UnitPromotedEvent>
{
    public override void Note(UnitPromotedEvent ev, JuiceBatch batch)
    {
        batch.Mark(BatchMoment.Promote);
        batch.Promoted(PromotionTiers.StageOf(ev.NewTier));
    }
}
