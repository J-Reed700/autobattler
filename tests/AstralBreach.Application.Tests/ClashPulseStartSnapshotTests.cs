using AstralBreach.Application.Commands;
using AstralBreach.Application.Services;
using AstralBreach.Domain.Primitives;
using AstralBreach.Infrastructure.Catalogs;
using AstralBreach.TestSupport;

namespace AstralBreach.Application.Tests;

/// <summary>
/// The battle's snapshot says whether a clash pulse would start now, as the battle's mode judges it, so a screen
/// offers the clash exactly when the battle would start it.
/// </summary>
public sealed class ClashPulseStartSnapshotTests
{
    private readonly JsonContentCatalog _catalog = ShippedContent.Catalog;

    [Fact]
    public void ATacticalCommandPhaseCanStartAClashAndTheRunningClashCannotStartAnother()
    {
        BattleSession battle = TestHelpers.CreateBattle(_catalog, TestHelpers.VaelisSetup(TestHelpers.SkirmishEncounterId));

        Assert.True(battle.GetSnapshot().Flow.Pulse.CanStart);
        Assert.True(battle.Execute(new StartClashPulseCommand()).Succeeded);

        Assert.False(battle.GetSnapshot().Flow.Pulse.CanStart);
        Assert.Equal(BattleCommandError.ClashPulseNotAllowed, battle.Execute(new StartClashPulseCommand()).Error);
    }

    [Fact]
    public void ABlitzNeverStartsAClash()
    {
        BattleSession battle = TestHelpers.CreateBattle(
            _catalog,
            TestHelpers.VaelisSetup(TestHelpers.SkirmishEncounterId) with { Mode = BattleModeKind.RealtimeBlitz });

        Assert.False(battle.GetSnapshot().Flow.Pulse.CanStart);
        Assert.Equal(BattleCommandError.ClashPulseNotAllowed, battle.Execute(new StartClashPulseCommand()).Error);
    }
}
