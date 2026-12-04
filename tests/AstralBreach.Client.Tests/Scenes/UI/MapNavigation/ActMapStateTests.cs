using AstralBreach.Application.Snapshots;
using AstralBreach.Client.Scenes.UI.MapNavigation;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Client.Tests.Scenes.UI.MapNavigation;

public sealed class ActMapStateTests
{
    private readonly ActMapSamples _samples = new();

    [Fact]
    public void BeforeItIsShownARunItHasNoSource()
    {
        var state = new ActMapState();

        Assert.False(state.HasSource);
        Assert.Throws<InvalidOperationException>(() => state.Source);
        Assert.Throws<InvalidOperationException>(state.DismissToast);
    }

    [Fact]
    public void ItKeepsTheRunItWasLastShown()
    {
        var state = new ActMapState();
        state.Show(_samples.Source);

        Assert.True(state.HasSource);
        Assert.Same(_samples.Run, state.Source.Run);
    }

    [Fact]
    public void TheFirstShowStartsNoNewAct()
    {
        var state = new ActMapState();
        state.Show(_samples.InAct(1));

        Assert.False(state.ShowsNewAct);
    }

    [Fact]
    public void ShowingTheSameActAgainStartsNoNewAct()
    {
        var state = new ActMapState();
        state.Show(_samples.InAct(2));
        state.Show(_samples.InAct(2));

        Assert.False(state.ShowsNewAct);
    }

    [Fact]
    public void ShowingAnotherActStartsANewOneUntilTheNextShowOfTheSameAct()
    {
        var state = new ActMapState();
        state.Show(_samples.InAct(1));
        state.Show(_samples.InAct(2));

        Assert.True(state.ShowsNewAct);

        state.Show(_samples.InAct(2));

        Assert.False(state.ShowsNewAct);
    }

    [Fact]
    public void DismissingTheToastRemembersTheOutcomeTheRunReports()
    {
        var state = new ActMapState();
        var outcome = new RoomOutcomeSnapshot(RoomOutcomeKind.VaultRelic, Salvage: 0, ResultText: "");
        state.Show(_samples.Reporting(outcome));
        state.DismissToast();

        Assert.Equal(outcome, state.DismissedOutcome);
    }

    [Fact]
    public void StartingANewRunInTheSameActClearsSketchesAndDismissedToast()
    {
        var state = new ActMapState();
        var outcome = new RoomOutcomeSnapshot(RoomOutcomeKind.VaultRelic, Salvage: 0, ResultText: "");
        state.Show(_samples.Reporting(outcome));
        state.DismissToast();

        var secondRun = new ActMapSource(
            _samples.Run with { Settings = _samples.Run.Settings with { RunId = new RunId("run_second") } },
            _samples.Catalog);
        state.Show(secondRun);

        Assert.True(state.ShowsNewAct);
        Assert.Null(state.DismissedOutcome);

        state.Show(secondRun);

        Assert.False(state.ShowsNewAct);
    }
}
