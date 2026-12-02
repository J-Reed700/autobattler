using AstralBreach.Client.Scenes.UI.MapNavigation;

namespace AstralBreach.Client.Tests.Scenes.UI.MapNavigation;

public sealed class ActMapMapperTests
{
    private readonly ActMapSamples _samples = new();

    [Fact]
    public void TheChartKeepsItsSketchOnTheFirstShowAndOnTheSameActAgain()
    {
        var state = new ActMapState();
        state.Show(_samples.InAct(1));

        Assert.False(ActMapMapper.Map(state).ClearsSketch);

        state.Show(_samples.InAct(1));

        Assert.False(ActMapMapper.Map(state).ClearsSketch);
    }

    [Fact]
    public void TheChartWipesItsSketchWhenTheRunMovesToAnotherAct()
    {
        var state = new ActMapState();
        state.Show(_samples.InAct(1));
        state.Show(_samples.InAct(2));

        Assert.True(ActMapMapper.Map(state).ClearsSketch);
    }

    [Fact]
    public void ARunThatReportsNoEventShowsNoToast()
    {
        var state = new ActMapState();
        state.Show(_samples.Reporting(null));

        Assert.Null(ActMapMapper.Map(state).Toast);
    }

    [Fact]
    public void ABlankEventShowsNoToast()
    {
        var state = new ActMapState();
        state.Show(_samples.Reporting("   "));

        Assert.Null(ActMapMapper.Map(state).Toast);
    }

    [Fact]
    public void TheRunsLastEventIsTheToast()
    {
        var state = new ActMapState();
        state.Show(_samples.Reporting("The shrine offered a relic."));

        Assert.Equal("The shrine offered a relic.", ActMapMapper.Map(state).Toast);
    }

    [Fact]
    public void ADismissedEventStaysDismissedWhileTheRunReportsIt()
    {
        var state = new ActMapState();
        state.Show(_samples.Reporting("The shrine offered a relic."));
        state.DismissToast();
        state.Show(_samples.Reporting("The shrine offered a relic."));

        Assert.Null(ActMapMapper.Map(state).Toast);
    }

    [Fact]
    public void ANewEventShowsTheToastAgainAfterOneWasDismissed()
    {
        var state = new ActMapState();
        state.Show(_samples.Reporting("The shrine offered a relic."));
        state.DismissToast();
        state.Show(_samples.Reporting("The vault opened."));

        Assert.Equal("The vault opened.", ActMapMapper.Map(state).Toast);
    }

    [Fact]
    public void TheComparisonOfEventsKeepsTheirCase()
    {
        var state = new ActMapState();
        state.Show(_samples.Reporting("the vault opened."));
        state.DismissToast();
        state.Show(_samples.Reporting("The vault opened."));

        Assert.Equal("The vault opened.", ActMapMapper.Map(state).Toast);
    }

    [Theory]
    [InlineData(1, "bg_act_map")]
    [InlineData(2, "bg_act2_forge_spire")]
    [InlineData(3, "bg_act3_singularity")]
    public void TheActPicksItsBackdrop(int act, string expected)
    {
        var state = new ActMapState();
        state.Show(new ActMapSource(_samples.Run with { Progress = _samples.Run.Progress with { ActNumber = act } }, _samples.Catalog));

        Assert.Equal(expected, ActMapMapper.Map(state).Backdrop);
    }

    [Fact]
    public void MappingBeforeTheMapIsShownARunFails()
    {
        Assert.Throws<InvalidOperationException>(() => ActMapMapper.Map(new ActMapState()));
    }
}
