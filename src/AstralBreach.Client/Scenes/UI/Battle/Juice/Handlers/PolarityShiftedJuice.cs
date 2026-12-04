using AstralBreach.Domain.Events;

namespace AstralBreach.Client.Scenes.UI.Battle.Juice.Handlers;

/// <summary>A polarity shift; the batch calls out the last one.</summary>
internal sealed class PolarityShiftedJuice : EventJuice<PolarityShiftedEvent>
{
    public override void Note(PolarityShiftedEvent ev, JuiceBatch batch) => batch.PolarityShifted(ev.NewPolarity);
}
