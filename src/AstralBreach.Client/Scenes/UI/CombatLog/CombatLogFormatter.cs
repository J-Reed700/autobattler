using AstralBreach.Domain.Events;

namespace AstralBreach.Client.Scenes.UI.CombatLog;

/// <summary>What the log makes of events of type <typeparamref name="TEvent"/>.</summary>
internal abstract class CombatLogFormatter<TEvent> : ICombatLogFormatter
    where TEvent : IDomainEvent
{
    public Type EventType => typeof(TEvent);

    /// <summary>What the log makes of <paramref name="ev"/>, naming its units through <paramref name="names"/>.</summary>
    public abstract LoggedEvent Format(TEvent ev, ICombatLogNames names);

    LoggedEvent ICombatLogFormatter.Format(IDomainEvent ev, ICombatLogNames names) => Format((TEvent)ev, names);
}
