using AstralBreach.Domain.Content;
using AstralBreach.Domain.Events;

namespace AstralBreach.Domain.Tests.Events;

public sealed class DomainEventKindsTests
{
    private static IEnumerable<Type> PublishedEventTypes() =>
        typeof(IDomainEvent).Assembly.GetTypes()
            .Where(type => type is { IsAbstract: false, IsInterface: false } && typeof(IDomainEvent).IsAssignableFrom(type));

    [Fact]
    public void EveryPublishedEventHasExactlyOneKind()
    {
        Assert.Equal(
            PublishedEventTypes().Select(type => type.Name).Order(),
            DomainEventKinds.All.Select(kind => kind.EventType.Name).Order());
    }

    [Fact]
    public void AKindIsNamedByItsEventTypeWithoutTheSuffix()
    {
        Assert.True(DomainEventKinds.TryParse("UnitDied", out DomainEventKind kind));
        Assert.Equal(typeof(UnitDiedEvent), kind.EventType);
        Assert.Same(kind, DomainEventKinds.For<UnitDiedEvent>());
    }

    [Theory]
    [InlineData("UnitExploded")]
    [InlineData("unitdied")]
    [InlineData("")]
    public void ANameThatNoEventHasIsNoKind(string name)
    {
        Assert.False(DomainEventKinds.TryParse(name, out _));
    }

    [Fact]
    public void AKindThatIsAboutNoUnitRefusesToNameOne()
    {
        DomainEventKind pulse = DomainEventKinds.For<PulseStartedEvent>();

        Assert.False(DomainEventKinds.HasActor(pulse));
        Assert.Throws<InvalidOperationException>(() => DomainEventKinds.ActorOf(pulse, new PulseStartedEvent(0, 1)));
        Assert.Null(DomainEventKinds.TargetOf(pulse, new PulseStartedEvent(0, 1)));
    }
}
