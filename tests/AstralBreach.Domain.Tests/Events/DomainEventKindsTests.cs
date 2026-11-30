using AstralBreach.Domain.Events;

namespace AstralBreach.Domain.Tests.Events;

public sealed class DomainEventKindsTests
{
    [Fact]
    public void DiscoverIncludesTheKindDeclaredByEachEventType()
    {
        IReadOnlySet<string> kinds = DomainEventKinds.Discover();

        IDomainEvent[] samples =
        [
            default(UnitDeployedEvent),
            default(UnitDiedEvent),
            default(AttackExecutedEvent),
            default(PulseStartedEvent),
            default(PolarityShiftedEvent),
            default(UnitShiftedEvent)
        ];
        foreach (IDomainEvent sample in samples)
        {
            Assert.Contains(sample.EventKind, kinds);
        }
    }

    [Fact]
    public void DiscoverMatchesKindsIgnoringCaseLikeTriggerDispatch()
    {
        IReadOnlySet<string> kinds = DomainEventKinds.Discover();

        Assert.Contains("unitdied", kinds);
        Assert.DoesNotContain("UnitExploded", kinds);
        Assert.DoesNotContain(string.Empty, kinds);
    }
}
