using AstralBreach.Domain.Primitives;
using AstralBreach.Domain.Run.Picking;

namespace AstralBreach.Domain.Run;

/// <summary>Everything a run holds between steps. Each command turns one state into the next.</summary>
internal sealed record RunState(
    RunSetup Setup,
    RunResources Resources,
    RunProgress Progress,
    RunDeck Deck,
    RunLoadout Loadout,
    CardOfferHistory Offers,
    RunPosition Position)
{
    private const ulong StepSeedMultiplier = 0x517CC1B727220A95UL;

    public int ActNumber => Position.ActNumber;

    /// <summary>
    /// The run takes its next random step: the step counter moves on, and the step draws from a seed of its own, made from
    /// the run seed, the step's number and <paramref name="salt"/>, which keeps different kinds of step apart.
    /// </summary>
    public (RunState State, DeterministicRng Rng) Step(ulong salt)
    {
        RunProgress stepped = Progress.Stepped();
        ulong stepSeed = Setup.Seed ^ ((ulong)stepped.StepCounter * StepSeedMultiplier) ^ salt;
        return (this with { Progress = stepped }, new DeterministicRng(stepSeed));
    }

    public RunState In(RunRoom room) => this with { Position = Position.In(room) };

    /// <summary>The run goes back to the map, telling what the room it left did.</summary>
    public RunState BackOnMap(string summary) => In(new MapRoom(summary));

    /// <summary>The run goes back to the map from a room that says nothing on leaving.</summary>
    public RunState BackOnMap() => In(MapRoom.Quiet);

    /// <summary>The commander's hull is gone, so the run is lost, telling what the shrine choice that lost it did, if one did.</summary>
    public RunState Lost(string? lastEventSummary) =>
        (this with { Resources = Resources with { CurrentHp = 0 } }).In(new DefeatRoom(lastEventSummary));

    public RunState Paying(int price) => this with { Resources = Resources.Paying(price) };

    public RunState Earning(int salvage) => this with { Resources = Resources.Earning(salvage) };
}
