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
            _log.Add($"{Name}:{domainEvent.EventKind}");
            _onEvent?.Invoke(domainEvent);
        }
    }

    [Fact]
    public void FlushExecutesListenersInStrictPriorityThenRegistrationOrder()
    {
        var bus = new SynchronousDomainEventBus();
        var log = new List<string>();

        var global = new RecordingListener("Global", TriggerPriority.Global, log);
        var status1 = new RecordingListener("Status1", TriggerPriority.Status, log);
        var innate = new RecordingListener("Innate", TriggerPriority.Innate, log);
        var status2 = new RecordingListener("Status2", TriggerPriority.Status, log);
        var inactive = new RecordingListener("Inactive", TriggerPriority.Innate, log, isActive: false);
        var augment = new RecordingListener("Augment", TriggerPriority.Augment, log);
        var relic = new RecordingListener("Relic", TriggerPriority.Relic, log);

        // Register out of priority order.
        bus.RegisterListener(global);
        bus.RegisterListener(status1);
        bus.RegisterListener(innate);
        bus.RegisterListener(status2);
        bus.RegisterListener(inactive);
        bus.RegisterListener(augment);
        bus.RegisterListener(relic);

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
    public void DrainPendingVisualEventsReturnsEachFlushedEventOnce()
    {
        var bus = new SynchronousDomainEventBus();

        bus.Publish(new PulseStartedEvent(0, 1));
        bus.Publish(new ShieldGainedEvent(1, null, new UnitId(1), 15));
        bus.Flush();

        IReadOnlyList<IDomainEvent> firstDrain = bus.DrainPendingVisualEvents();
        Assert.Equal(2, firstDrain.Count);
        Assert.IsType<PulseStartedEvent>(firstDrain[0]);
        Assert.IsType<ShieldGainedEvent>(firstDrain[1]);

        Assert.Empty(bus.DrainPendingVisualEvents());

        bus.Publish(new PulseEndedEvent(20, 1));
        bus.Flush();

        IReadOnlyList<IDomainEvent> secondDrain = bus.DrainPendingVisualEvents();
        IDomainEvent single = Assert.Single(secondDrain);
        Assert.IsType<PulseEndedEvent>(single);
    }
}
