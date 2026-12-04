using AstralBreach.Domain.Events;

namespace AstralBreach.Client.Scenes.UI.Battle.Juice.Handlers;

/// <summary>An ability cast.</summary>
internal sealed class AbilityCastJuice : EventJuice<AbilityCastEvent>
{
    public override void Note(AbilityCastEvent ev, JuiceBatch batch) => batch.Mark(BatchMoment.Cast);
}
