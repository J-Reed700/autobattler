using AstralBreach.Audio.Cues;
using AstralBreach.Client.Presentation.Audio;

namespace AstralBreach.Client.Tests.Presentation.Audio;

public sealed class SfxPlayPlannerTests
{
    private readonly List<SfxPlayPlan> _plans = [];
    private readonly HashSet<int> _busyVoices = [];
    private long _nowMs = 50_000;

    [Theory]
    [InlineData(SfxCueId.Attack, -8.0f)]
    [InlineData(SfxCueId.Promote, -7.0f)]
    [InlineData(SfxCueId.UiClick, -12.0f)]
    public void APlayUsesItsCuesVolume(SfxCueId id, float volumeDb)
    {
        SfxPlayPlanner planner = NewPlanner();

        Plan(planner, id);

        Assert.Equal(volumeDb, Assert.Single(_plans).VolumeDb);
    }

    [Fact]
    public void AReplayInsideTheCuesCooldownIsDropped()
    {
        SfxPlayPlanner planner = NewPlanner();
        Plan(planner, SfxCueId.Attack);

        _nowMs += 44;
        Plan(planner, SfxCueId.Attack);
        _nowMs += 1;
        Plan(planner, SfxCueId.Attack);

        Assert.Equal(2, _plans.Count);
    }

    [Fact]
    public void ADroppedPlayHasNoPlan()
    {
        SfxPlayPlanner planner = NewPlanner();
        Plan(planner, SfxCueId.Attack);

        Assert.Null(planner.Plan(SfxCueId.Attack, _busyVoices.Contains));
    }

    [Fact]
    public void ADroppedPlayClaimsNoVoiceAndDrawsNoPitch()
    {
        SfxPlayPlanner planner = NewPlanner();
        Plan(planner, SfxCueId.Attack);
        Plan(planner, SfxCueId.Attack);

        Plan(planner, SfxCueId.Damage);

        Assert.Equal(1, _plans[1].Voice);
        Assert.Equal(SfxPitchJitterTests.ExpectedScalesAt8Percent[1], _plans[1].PitchScale);
    }

    [Fact]
    public void AnUnjitteredCuePlaysAtItsRecordedPitch()
    {
        SfxPlayPlanner planner = NewPlanner();

        Plan(planner, SfxCueId.Promote);

        Assert.Equal(1.0f, Assert.Single(_plans).PitchScale);
    }

    [Fact]
    public void JitteredPlaysTakeOneDrawEachFromTheSeededSequence()
    {
        SfxPlayPlanner planner = NewPlanner();

        Plan(planner, SfxCueId.Attack);
        _nowMs += 1_000;
        Plan(planner, SfxCueId.Attack);
        Plan(planner, SfxCueId.Damage);

        Assert.Equal(SfxPitchJitterTests.ExpectedScalesAt8Percent.Take(3), _plans.Select(p => p.PitchScale));
    }

    [Fact]
    public void VoicesRotateThroughTheWholePoolThenTheOldestIsStolen()
    {
        SfxPlayPlanner planner = NewPlanner();

        for (int i = 0; i <= 12; i++)
        {
            Plan(planner, SfxCueId.Attack);
            _busyVoices.Add(_plans[^1].Voice);
            _nowMs += 1_000;
        }

        Assert.Equal([0, 1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11, 0], _plans.Select(p => p.Voice));
    }

    [Fact]
    public void ThePlanNamesTheCueItPlays()
    {
        SfxPlayPlanner planner = NewPlanner();

        Plan(planner, SfxCueId.ShieldBreak);

        Assert.Equal(SfxCueId.ShieldBreak, Assert.Single(_plans).Cue);
    }

    private SfxPlayPlanner NewPlanner() =>
        new(new SfxCooldownGate(() => _nowMs), SfxPitchJitter.SeededFrom(SfxPitchJitterTests.CharacterizedTick));

    private void Plan(SfxPlayPlanner planner, SfxCueId id)
    {
        if (planner.Plan(id, _busyVoices.Contains) is SfxPlayPlan plan)
        {
            _plans.Add(plan);
        }
    }
}
