using AstralBreach.Domain.Events;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Application.Services;

/// <summary>
/// Records every event the battle's bus dispatches so the client can replay them as visuals, and the
/// golden master can trace them, after each command. The domain bus stays free of presentation buffering.
/// <para>
/// Registered by <see cref="BattleFactory"/> on the fresh bus before the battle aggregate is built, with
/// the lowest priority value: the bus orders listeners by (priority, registration order), so this listener
/// is first in line for every event and sees exactly the dispatch sequence, setup events included.
/// </para>
/// </summary>
internal sealed class BattleEventRecorder : IDomainEventListener
{
    private readonly List<IDomainEvent> _recorded = [];

    public TriggerPriority Priority => TriggerPriority.Innate;

    public bool IsActive => true;

    public void OnEvent(IDomainEvent domainEvent) => _recorded.Add(domainEvent);

    /// <summary>Returns the events recorded since the previous drain, oldest first, and forgets them.</summary>
    public IReadOnlyList<IDomainEvent> Drain()
    {
        if (_recorded.Count == 0)
        {
            return [];
        }

        IDomainEvent[] drained = [.. _recorded];
        _recorded.Clear();
        return drained;
    }
}
