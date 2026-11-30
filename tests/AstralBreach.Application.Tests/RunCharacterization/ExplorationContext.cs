using AstralBreach.Application.Ports;
using AstralBreach.Application.Services;
using AstralBreach.Application.Snapshots;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Application.Tests.RunCharacterization;

/// <summary>What every room visit of a characterized run works with: the recorder, the content and the run's setup.</summary>
internal sealed class ExplorationContext
{
    public ExplorationContext(RunRecorder recorder, IContentCatalog catalog, CharacterizedRun run)
    {
        ArgumentNullException.ThrowIfNull(recorder);
        ArgumentNullException.ThrowIfNull(catalog);
        ArgumentNullException.ThrowIfNull(run);
        Recorder = recorder;
        Catalog = catalog;
        Run = run;
        OwnedCosmetics = run.OwnedCosmetics(catalog);
        Picks = new ContentPicks(catalog);
    }

    public RunRecorder Recorder { get; }

    public IContentCatalog Catalog { get; }

    public CharacterizedRun Run { get; }

    public IReadOnlySet<CosmeticDefId> OwnedCosmetics { get; }

    public ContentPicks Picks { get; }

    public RunSession Session => Recorder.Session;

    public RunSnapshot Snapshot() => Recorder.Session.GetSnapshot();
}
