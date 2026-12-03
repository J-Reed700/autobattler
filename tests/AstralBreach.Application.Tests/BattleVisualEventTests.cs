using AstralBreach.Application.Commands;
using AstralBreach.Application.Services;
using AstralBreach.Domain.Events;
using AstralBreach.Infrastructure.Catalogs;
using AstralBreach.TestSupport;

namespace AstralBreach.Application.Tests;

public sealed class BattleVisualEventTests
{
    [Fact]
    public void DrainVisualEventsReturnsEachDispatchedEventOnceIncludingBattleSetup()
    {
        JsonContentCatalog catalog = ShippedContent.Catalog;
        BattleSession session = TestHelpers.CreateBattle(catalog, TestHelpers.VaelisSetup(TestHelpers.SkirmishEncounterId));

        // The aggregate's constructor flushes a deploy event for the commander and every opening enemy.
        IReadOnlyList<IDomainEvent> setup = session.DrainVisualEvents();
        Assert.Equal(session.GetSnapshot().Battlefield.Units.Count, setup.OfType<UnitDeployedEvent>().Count());
        Assert.Empty(session.DrainVisualEvents());

        Assert.True(session.Execute(new StartClashPulseCommand()).Succeeded);

        IReadOnlyList<IDomainEvent> pulse = session.DrainVisualEvents();
        Assert.Single(pulse.OfType<PulseStartedEvent>());
        Assert.Empty(session.DrainVisualEvents());
    }
}
