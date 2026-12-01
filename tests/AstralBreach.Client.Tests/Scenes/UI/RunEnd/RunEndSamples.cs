using AstralBreach.Application.Snapshots;
using AstralBreach.Client.Tests.Scenes.UI.Armory;
using AstralBreach.Domain.Primitives;
using static AstralBreach.Client.Tests.Scenes.UI.Armory.ArmorySamples;

namespace AstralBreach.Client.Tests.Scenes.UI.RunEnd;

/// <summary>Finished runs for the run end's tests, made from the armory's sample run.</summary>
internal sealed class RunEndSamples
{
    private readonly ArmorySamples _samples = new(TestContent.LoadCatalog());

    /// <summary>The armory samples the runs are made from: the catalog and the commander.</summary>
    public ArmorySamples Content => _samples;

    /// <summary>
    /// A run of three acts ended in <paramref name="phase"/> during act <paramref name="actNumber"/>, having won 7
    /// battles and 2 elites, on a map of 6 floors with 3 nodes visited.
    /// </summary>
    public RunSnapshot Ended(RunPhase phase, int actNumber)
    {
        RunSnapshot run = _samples.Run(Inventory([]), armory: null);
        return run with
        {
            Phase = phase,
            Progress = run.Progress with { ActNumber = actNumber, BattlesWon = 7, ElitesDefeated = 2 },
            Map = run.Map with
            {
                TotalFloors = 6,
                Route = run.Map.Route with { VisitedNodeIds = [new MapNodeId(1), new MapNodeId(2), new MapNodeId(3)] }
            },
        };
    }
}
