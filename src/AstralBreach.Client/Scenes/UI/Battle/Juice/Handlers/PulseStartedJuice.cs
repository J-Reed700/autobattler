using AstralBreach.Domain.Events;

namespace AstralBreach.Client.Scenes.UI.Battle.Juice.Handlers;

/// <summary>A new clash pulse: the kill streak starts again.</summary>
internal sealed class PulseStartedJuice : EventJuice<PulseStartedEvent>
{
    public override void Note(PulseStartedEvent ev, JuiceBatch batch) => batch.RestartStreak();
}
