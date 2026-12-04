using AstralBreach.Domain.Events;

namespace AstralBreach.Client.Scenes.UI.Battle.Juice;

/// <summary>What events of type <typeparamref name="TEvent"/> add to the juice of their batch.</summary>
internal abstract class EventJuice<TEvent> : IEventJuice
    where TEvent : IDomainEvent
{
    public Type EventType => typeof(TEvent);

    /// <summary>Notes what <paramref name="ev"/> did in <paramref name="batch"/>.</summary>
    public abstract void Note(TEvent ev, JuiceBatch batch);

    void IEventJuice.Note(IDomainEvent ev, JuiceBatch batch) => Note((TEvent)ev, batch);
}
