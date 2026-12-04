using AstralBreach.Domain.Events;

namespace AstralBreach.Client.Scenes.UI.Battle.Juice.Handlers;

/// <summary>A shield gained.</summary>
internal sealed class ShieldGainedJuice : EventJuice<ShieldGainedEvent>
{
    public override void Note(ShieldGainedEvent ev, JuiceBatch batch) => batch.Mark(BatchMoment.ShieldGain);
}
