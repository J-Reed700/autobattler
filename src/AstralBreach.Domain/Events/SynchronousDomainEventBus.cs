using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Events;

/// <summary>
/// Deterministic synchronous FIFO Domain Event Bus.
/// Listeners execute in strict (Priority, RegistrationOrder) order. A single flush processes at most
/// <see cref="MaxEventsPerFlush"/> events so a runaway trigger loop fails instead of hanging the tick.
/// </summary>
public sealed class SynchronousDomainEventBus : IDomainEventBus
{
    private sealed record ListenerRegistration(long Sequence, IDomainEventListener Listener);

    private readonly List<ListenerRegistration> _listeners = [];
    private readonly Queue<IDomainEvent> _queue = new();
    private ListenerRegistration[]? _listenerSnapshot;
    private long _nextSequence;
    private bool _isFlushing;

    // A legitimate cascade can be large: a run with several relics and items reaches ~90 events in one
    // flush at pulse start. The budget sits an order of magnitude above that so it only trips on a
    // runaway trigger loop, never on real play.
    public const int DefaultMaxEventsPerFlush = 1024;

    public SynchronousDomainEventBus(int maxEventsPerFlush = DefaultMaxEventsPerFlush)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(maxEventsPerFlush);
        MaxEventsPerFlush = maxEventsPerFlush;
    }

    public int MaxEventsPerFlush { get; }

    public void RegisterListener(IDomainEventListener listener)
    {
        ArgumentNullException.ThrowIfNull(listener);
        if (_listeners.Any(r => ReferenceEquals(r.Listener, listener)))
        {
            throw new InvalidOperationException("Listener is already registered on this event bus.");
        }

        _listeners.Add(new ListenerRegistration(_nextSequence++, listener));
        _listeners.Sort(static (a, b) =>
        {
            int prio = TriggerPriorities.Rank(a.Listener.Priority).CompareTo(TriggerPriorities.Rank(b.Listener.Priority));
            return prio != 0 ? prio : a.Sequence.CompareTo(b.Sequence);
        });
        _listenerSnapshot = null;
    }

    public void UnregisterListener(IDomainEventListener listener)
    {
        ArgumentNullException.ThrowIfNull(listener);
        if (_listeners.RemoveAll(r => ReferenceEquals(r.Listener, listener)) > 0)
        {
            _listenerSnapshot = null;
        }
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
            while (_queue.Count > 0)
            {
                if (processedCount == MaxEventsPerFlush)
                {
                    throw new InvalidOperationException(DescribeExhaustedBudget());
                }

                IDomainEvent current = _queue.Dequeue();
                processedCount++;

                // Reuse the listener snapshot until registrations change so mid-flush edits never affect the active dispatch.
                ListenerRegistration[] snapshot = _listenerSnapshot ??= [.. _listeners];
                for (int i = 0; i < snapshot.Length; i++)
                {
                    if (snapshot[i].Listener.IsActive)
                    {
                        snapshot[i].Listener.OnEvent(current);
                    }
                }
            }
        }
        finally
        {
            _isFlushing = false;
        }
    }

    // Pending events stay queued: dropping them would silently skip game effects.
    private string DescribeExhaustedBudget()
    {
        IEnumerable<string> pendingKinds = _queue
            .GroupBy(e => DomainEventKinds.ForType(e.GetType()).Name, StringComparer.Ordinal)
            .Select(g => $"{g.Key} x{g.Count()}");
        return $"Event flush processed {MaxEventsPerFlush} events with {_queue.Count} still queued " +
               $"(likely a trigger loop). Pending: {string.Join(", ", pendingKinds)}.";
    }
}
