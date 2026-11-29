using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Events;

public interface IDomainEventListener
{
    TriggerPriority Priority { get; }
    bool IsActive { get; }
    void OnEvent(IDomainEvent domainEvent);
}

public interface IDomainEventBus
{
    IReadOnlyList<IDomainEvent> EventHistory { get; }
    int MaxChainDepth { get; }
    void RegisterListener(IDomainEventListener listener);
    void UnregisterListener(IDomainEventListener listener);
    void Publish(IDomainEvent domainEvent);
    void Flush();
    IReadOnlyList<IDomainEvent> DrainPendingVisualEvents();
}

/// <summary>
/// Deterministic synchronous FIFO Domain Event Bus.
/// Listeners execute in strict (Priority, RegistrationOrder) order, with an infinite-loop chain guard.
/// </summary>
public sealed class SynchronousDomainEventBus : IDomainEventBus
{
    private sealed record ListenerRegistration(long Sequence, IDomainEventListener Listener);

    private readonly List<ListenerRegistration> _listeners = [];
    private readonly Queue<IDomainEvent> _queue = new();
    private readonly List<IDomainEvent> _history = [];
    private readonly List<IDomainEvent> _visualBuffer = [];
    private long _nextSequence;
    private bool _isFlushing;

    public SynchronousDomainEventBus(int maxChainDepth = 64)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(maxChainDepth);
        MaxChainDepth = maxChainDepth;
    }

    public int MaxChainDepth { get; }
    public IReadOnlyList<IDomainEvent> EventHistory => _history;

    public void RegisterListener(IDomainEventListener listener)
    {
        ArgumentNullException.ThrowIfNull(listener);
        _listeners.Add(new ListenerRegistration(_nextSequence++, listener));
        _listeners.Sort(static (a, b) =>
        {
            int prio = a.Listener.Priority.CompareTo(b.Listener.Priority);
            return prio != 0 ? prio : a.Sequence.CompareTo(b.Sequence);
        });
    }

    public void UnregisterListener(IDomainEventListener listener)
    {
        _listeners.RemoveAll(r => ReferenceEquals(r.Listener, listener));
    }

    public void Publish(IDomainEvent domainEvent)
    {
        ArgumentNullException.ThrowIfNull(domainEvent);
        _queue.Enqueue(domainEvent);
    }

    public void Flush()
    {
        if (_isFlushing)
        {
            return;
        }

        _isFlushing = true;
        try
        {
            int processedCount = 0;
            while (_queue.Count > 0 && processedCount < MaxChainDepth)
            {
                IDomainEvent current = _queue.Dequeue();
                processedCount++;

                _history.Add(current);
                _visualBuffer.Add(current);

                // Snapshot active listeners to safely tolerate mid-flush registrations/removals.
                var snapshot = _listeners.ToArray();
                for (int i = 0; i < snapshot.Length; i++)
                {
                    if (snapshot[i].Listener.IsActive)
                    {
                        snapshot[i].Listener.OnEvent(current);
                    }
                }
            }

            // Discard overflow if a runaway combo hits MaxChainDepth so tick never hangs.
            if (processedCount >= MaxChainDepth)
            {
                _queue.Clear();
            }
        }
        finally
        {
            _isFlushing = false;
        }
    }

    public IReadOnlyList<IDomainEvent> DrainPendingVisualEvents()
    {
        if (_visualBuffer.Count == 0)
        {
            return [];
        }

        IDomainEvent[] drained = _visualBuffer.ToArray();
        _visualBuffer.Clear();
        return drained;
    }
}
