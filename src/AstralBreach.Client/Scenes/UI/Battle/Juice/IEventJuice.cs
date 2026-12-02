using AstralBreach.Domain.Events;

namespace AstralBreach.Client.Scenes.UI.Battle.Juice;

/// <summary>What one type of battle event adds to the juice of its batch.</summary>
internal interface IEventJuice
{
    /// <summary>The exact type of event this reads.</summary>
    Type EventType { get; }

    /// <summary>Notes what <paramref name="ev"/>, an event of <see cref="EventType"/>, did in <paramref name="batch"/>.</summary>
    void Note(IDomainEvent ev, JuiceBatch batch);
}
