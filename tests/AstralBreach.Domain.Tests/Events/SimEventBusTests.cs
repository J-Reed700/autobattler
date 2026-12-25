using AstralBreach.Domain.Events;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Tests.Events;

public sealed class SimEventBusTests
{
    private sealed class RecordingListener : IDomainEventListener
    {
        private readonly Action<IDomainEvent>? _onEvent;

        public RecordingListener(
            string name,
            TriggerPriority priority,
            List<string> log,
            bool isActive = true,
            Action<IDomainEvent>? onEvent = null)
        {
            Name = name;
            Priority = priority;
            IsActive = isActive;
            _log = log;
            _onEvent = onEvent;
        }

        private readonly List<string> _log;
        public string Name { get; }
        public TriggerPriority Priority { get; }
        public bool IsActive { get; set; }

        public void OnEvent(IDomainEvent domainEvent)
        {
            _log.Add($"{Name}:{DomainEventKinds.ForType(domainEvent.GetType()).Name}");
            _onEvent?.Invoke(domainEvent);
        }
    }

    /// <summary>
    /// Registers one listener per priority, with two at Status and an inactive one at Innate, in an order that is
    /// not the priority order. Returns the first Status listener.
    /// </summary>
    private static RecordingListener RegisterListenersOutOfPriorityOrder(SynchronousDomainEventBus bus, List<string> log)
    {
        var global = new RecordingListener("Global", TriggerPriority.Global, log);
        var status1 = new RecordingListener("Status1", TriggerPriority.Status, log);
        var innate = new RecordingListener("Innate", TriggerPriority.Innate, log);
        var status2 = new RecordingListener("Status2", TriggerPriority.Status, log);
        var inactive = new RecordingListener("Inactive", TriggerPriority.Innate, log, isActive: false);
        var augment = new RecordingListener("Augment", TriggerPriority.Augment, log);
        var relic = new RecordingListener("Relic", TriggerPriority.Relic, log);

        bus.RegisterListener(global);
        bus.RegisterListener(status1);
        bus.RegisterListener(innate);
        bus.RegisterListener(status2);
        bus.RegisterListener(inactive);
        bus.RegisterListener(augment);
        bus.RegisterListener(relic);
        return status1;
    }

    [Fact]
    public void FlushExecutesListenersInStrictPriorityThenRegistrationOrder()
    {
        var bus = new SynchronousDomainEventBus();
        var log = new List<string>();
        RecordingListener status1 = RegisterListenersOutOfPriorityOrder(bus, log);

        bus.Publish(new PulseStartedEvent(0, 1));
        bus.Flush();

        string[] expected =
        [
            "Innate:PulseStarted",
            "Augment:PulseStarted",
            "Status1:PulseStarted",
            "Status2:PulseStarted",
            "Relic:PulseStarted",
            "Global:PulseStarted"
        ];
        Assert.Equal(expected, log);

        log.Clear();
        bus.UnregisterListener(status1);
        bus.Publish(new PulseEndedEvent(10, 1));
        bus.Flush();

        Assert.DoesNotContain("Status1:PulseEnded", log);
        Assert.Contains("Status2:PulseEnded", log);
    }

    [Fact]
    public void FlushProcessesCascadingChainsInStrictFifoOrder()
    {
        var bus = new SynchronousDomainEventBus();
        var log = new List<string>();

        var first = new RecordingListener("A", TriggerPriority.Innate, log, onEvent: evt =>
        {
            if (evt is PulseStartedEvent)
            {
                bus.Publish(new ShieldGainedEvent(1, null, new UnitId(1), 10));
            }
        });

        var second = new RecordingListener("B", TriggerPriority.Relic, log, onEvent: evt =>
        {
            if (evt is PulseStartedEvent)
            {
                bus.Publish(new HealAppliedEvent(2, null, new UnitId(1), 5));
            }
        });

        bus.RegisterListener(first);
        bus.RegisterListener(second);
        RecordingEventListener recorded = RecordingEventListener.AttachTo(bus);

        bus.Publish(new PulseStartedEvent(0, 1));
        bus.Flush();

        // Both listeners finish PulseStarted before ShieldGained, and ShieldGained finishes before HealApplied.
        string[] expectedOrder =
            ["A:PulseStarted", "B:PulseStarted", "A:ShieldGained", "B:ShieldGained", "A:HealApplied", "B:HealApplied"];
        Assert.Equal(expectedOrder, log);
        Assert.Equal(
            [typeof(PulseStartedEvent), typeof(ShieldGainedEvent), typeof(HealAppliedEvent)],
            recorded.Events.Select(e => e.GetType()));
    }

    [Fact]
    public void FlushThrowsNamingPendingEventKindsWhenTheEventBudgetIsExhausted()
    {
        const int budget = 5;
        var bus = new SynchronousDomainEventBus(maxEventsPerFlush: budget);
        var log = new List<string>();

        // Each event re-publishes one of its own kind, so two interleaved loops keep two events queued.
        var looper = new RecordingListener("Looper", TriggerPriority.Innate, log, onEvent: evt =>
        {
            bus.Publish(evt is PulseStartedEvent
                ? new PulseStartedEvent(evt.Tick + 1, 1)
                : new ShieldGainedEvent(evt.Tick + 1, null, new UnitId(1), 1));
        });
        bus.RegisterListener(looper);
        RecordingEventListener recorded = RecordingEventListener.AttachTo(bus);
        bus.Publish(new PulseStartedEvent(0, 1));
        bus.Publish(new ShieldGainedEvent(0, null, new UnitId(1), 1));

        InvalidOperationException error = Assert.Throws<InvalidOperationException>(bus.Flush);

        Assert.Equal(budget, recorded.Events.Count);
        Assert.Contains("PulseStarted", error.Message, StringComparison.Ordinal);
        Assert.Contains("ShieldGained", error.Message, StringComparison.Ordinal);

        // Nothing was dropped: once the loop stops, the next flush delivers the events still queued.
        looper.IsActive = false;
        bus.Flush();

        IDomainEvent[] delivered = recorded.Events.Skip(budget).ToArray();
        Assert.Equal(2, delivered.Length);
        Assert.Contains(delivered, e => e is PulseStartedEvent);
        Assert.Contains(delivered, e => e is ShieldGainedEvent);
    }

    [Fact]
    public void FlushAcceptsExactlyTheEventBudget()
    {
        const int budget = 3;
        var bus = new SynchronousDomainEventBus(maxEventsPerFlush: budget);
        RecordingEventListener recorded = RecordingEventListener.AttachTo(bus);
        for (int tick = 0; tick < budget; tick++)
        {
            bus.Publish(new PulseStartedEvent(tick, 1));
        }

        bus.Flush();

        Assert.Equal(budget, recorded.Events.Count);
    }

    [Fact]
    public void ListenerRegisteredMidFlushSkipsCurrentEventAndReceivesNextQueuedEvent()
    {
        var bus = new SynchronousDomainEventBus();
        var log = new List<string>();
        var late = new RecordingListener("Late", TriggerPriority.Relic, log);

        var registrar = new RecordingListener("Registrar", TriggerPriority.Innate, log, onEvent: evt =>
        {
            if (evt is PulseStartedEvent)
            {
                bus.RegisterListener(late);
            }
        });
        bus.RegisterListener(registrar);

        // Warm the listener snapshot before the mid-flush registration.
        bus.Publish(new HealAppliedEvent(0, null, new UnitId(1), 5));
        bus.Flush();
        log.Clear();

        bus.Publish(new PulseStartedEvent(1, 1));
        bus.Publish(new PulseEndedEvent(2, 1));
        bus.Flush();

        Assert.Equal(["Registrar:PulseStarted", "Registrar:PulseEnded", "Late:PulseEnded"], log);
    }

    [Fact]
    public void ListenerUnregisteredMidFlushAfterWarmupIsSkippedForNextQueuedEvent()
    {
        var bus = new SynchronousDomainEventBus();
        var log = new List<string>();
        var removed = new RecordingListener("Removed", TriggerPriority.Relic, log);

        var remover = new RecordingListener("Remover", TriggerPriority.Innate, log, onEvent: evt =>
        {
            if (evt is ShieldGainedEvent)
            {
                bus.UnregisterListener(removed);
            }
        });
        bus.RegisterListener(remover);
        bus.RegisterListener(removed);

        // Warm the listener snapshot with an initial flush.
        bus.Publish(new PulseStartedEvent(0, 1));
        bus.Flush();
        Assert.Equal(["Remover:PulseStarted", "Removed:PulseStarted"], log);
        log.Clear();

        bus.Publish(new ShieldGainedEvent(1, null, new UnitId(1), 10));
        bus.Publish(new HealAppliedEvent(2, null, new UnitId(1), 5));
        bus.Flush();

        // Snapshot isolates the in-flight ShieldGained dispatch, then invalidates before HealApplied.
        Assert.Equal(["Remover:ShieldGained", "Removed:ShieldGained", "Remover:HealApplied"], log);
    }

    [Fact]
    public void DuplicateRegistrationAndNullUnregisterThrow()
    {
        var bus = new SynchronousDomainEventBus();
        var listener = new RecordingListener("Dup", TriggerPriority.Relic, []);
        bus.RegisterListener(listener);

        Assert.Throws<InvalidOperationException>(() => bus.RegisterListener(listener));
        Assert.Throws<ArgumentNullException>(() => bus.UnregisterListener(null!));
    }

    [Fact]
    public void TriggerPrioritiesRejectUndefinedPriority() =>
        Assert.Throws<ArgumentOutOfRangeException>(() => TriggerPriorities.Rank((TriggerPriority)99));
}
