using AstralBreach.Application.Snapshots;
using AstralBreach.Client.Tests.Scenes.UI.Armory;
using AstralBreach.Domain.Primitives;
using AstralBreach.TestSupport;
using static AstralBreach.Client.Tests.Scenes.UI.Armory.ArmorySamples;

namespace AstralBreach.Client.Tests.Scenes.UI.RunEnd;

/// <summary>Finished runs for the run end's tests, made from the armory's sample run.</summary>
internal sealed class RunEndSamples
{
    private readonly ArmorySamples _samples = new(ShippedContent.Catalog);

    /// <summary>The armory samples the runs are made from: the catalog and the commander.</summary>
    public ArmorySamples Content => _samples;

    /// <summary>
    /// A run of three acts ended in <paramref name="phase"/> during act <paramref name="actNumber"/>, having cleared 14
    /// floors and won 7 battles and 2 elites.
    /// </summary>
    public RunSnapshot Ended(RunPhase phase, int actNumber)
    {
        RunSnapshot run = _samples.Run(Inventory([]), armory: null);
        return run with
        {
            Phase = phase,
            Progress = run.Progress with { ActNumber = actNumber, FloorsCleared = 14, BattlesWon = 7, ElitesDefeated = 2 },
        };
    }
}
