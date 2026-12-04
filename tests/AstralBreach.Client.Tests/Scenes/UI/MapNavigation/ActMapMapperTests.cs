using AstralBreach.Application.Snapshots;
using AstralBreach.Client.Scenes.UI.MapNavigation;
using AstralBreach.Domain.Primitives;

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
    public void TheChartWipesItsSketchAndResetsDismissedOutcomeForANewRunInActOne()
    {
        var state = new ActMapState();
        RoomOutcomeSnapshot outcome = Shrine("The shrine offered a relic.");
        state.Show(_samples.Reporting(outcome));
        state.DismissToast();

        var newRun = new ActMapSource(
            _samples.Run with
            {
                Settings = _samples.Run.Settings with { RunId = new RunId("run_fresh") },
                Progress = _samples.Run.Progress with { LastOutcome = outcome }
            },
            _samples.Catalog);
        state.Show(newRun);

        ActMapModel mapped = ActMapMapper.Map(state);
        Assert.True(mapped.ClearsSketch);
        Assert.Equal("The shrine offered a relic.", mapped.Toast);
    }

    private static RoomOutcomeSnapshot Shrine(string text) => new(RoomOutcomeKind.ShrineChoice, Salvage: 0, text);

    [Fact]
    public void ARunThatReportsNoOutcomeShowsNoToast()
    {
        var state = new ActMapState();
        state.Show(_samples.Reporting(null));

        Assert.Null(ActMapMapper.Map(state).Toast);
    }

    [Fact]
    public void TheRunsLastOutcomeIsToldAsTheToast()
    {
        var state = new ActMapState();
        state.Show(_samples.Reporting(Shrine("The shrine offered a relic.")));

        Assert.Equal("The shrine offered a relic.", ActMapMapper.Map(state).Toast);
    }

    [Fact]
    public void ADismissedOutcomeStaysDismissedWhileTheRunReportsIt()
    {
        var state = new ActMapState();
        state.Show(_samples.Reporting(Shrine("The shrine offered a relic.")));
        state.DismissToast();
        state.Show(_samples.Reporting(Shrine("The shrine offered a relic.")));

        Assert.Null(ActMapMapper.Map(state).Toast);
    }

    [Fact]
    public void ANewOutcomeShowsTheToastAgainAfterOneWasDismissed()
    {
        var state = new ActMapState();
        state.Show(_samples.Reporting(Shrine("The shrine offered a relic.")));
        state.DismissToast();
        state.Show(_samples.Reporting(new RoomOutcomeSnapshot(RoomOutcomeKind.VaultGear, Salvage: 0, ResultText: "")));

        Assert.Equal("Recovered Cybernetic Gear from the Reliquary Vault.", ActMapMapper.Map(state).Toast);
    }

    [Fact]
    public void TheSameKindOfOutcomeWithAnotherAmountIsNewAfterOneWasDismissed()
    {
        var state = new ActMapState();
        state.Show(_samples.Reporting(new RoomOutcomeSnapshot(RoomOutcomeKind.VaultSalvageCache, Salvage: 10, ResultText: "")));
        state.DismissToast();
        state.Show(_samples.Reporting(new RoomOutcomeSnapshot(RoomOutcomeKind.VaultSalvageCache, Salvage: 12, ResultText: "")));

        Assert.Equal("Extracted +12 Salvage & calibrated a random deck schematic.", ActMapMapper.Map(state).Toast);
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
