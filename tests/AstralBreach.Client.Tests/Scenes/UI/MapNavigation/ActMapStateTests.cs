using AstralBreach.Client.Scenes.UI.MapNavigation;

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
    public void DismissingTheToastRemembersTheEventTheRunReports()
    {
        var state = new ActMapState();
        state.Show(_samples.Reporting("A relic was found."));
        state.DismissToast();

        Assert.Equal("A relic was found.", state.DismissedSummary);
    }
}
