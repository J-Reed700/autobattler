using System.Text.Json;
using AstralBreach.Application.Ports;
using AstralBreach.Application.Services;
using AstralBreach.Application.Snapshots;
using AstralBreach.Infrastructure.Catalogs;
using AstralBreach.Infrastructure.Persistence;

namespace AstralBreach.Application.Tests.Persistence.SaveSweep;

/// <summary>
/// Restores the save a run has just written the way Continue does, and checks that it is the run that wrote it.
/// </summary>
internal sealed class RunSaveCheck(JsonContentCatalog catalog)
{
    private static readonly JsonSerializerOptions SnapshotOptions = new() { Converters = { new EventKindNameConverter() } };

    private readonly BattleFactory _battleFactory = new(catalog);

    /// <summary>
    /// Inspect and Resume both load the save; the resumed run shows everything the live one shows, battle included; and
    /// saving it writes the same bytes again.
    /// </summary>
    /// <param name="live">The run that wrote the save.</param>
    /// <param name="shown">What <paramref name="live"/> shows.</param>
    /// <param name="savePath">Where the save is.</param>
    /// <returns>The resumed run, which the sweep plays on, so every later save comes from a restored run.</returns>
    public RunSession Restore(RunSession live, RunSnapshot shown, string savePath)
    {
        ArgumentNullException.ThrowIfNull(live);
        string written = File.ReadAllText(savePath);
        SaveLoadResult<ResumableRun> inspected = SavedRunResumer.Inspect(catalog, _battleFactory, new JsonRunRepository(savePath));
        Assert.True(inspected.IsLoaded, $"Inspect refused the save: {inspected.Status}: {inspected.Diagnostic}");
        SaveLoadResult<RunSession> resumed = SavedRunResumer.Resume(catalog, _battleFactory, new JsonRunRepository(savePath), TestHelpers.NewPlayer(catalog));
        Assert.True(resumed.IsLoaded, $"Resume refused the save: {resumed.Status}: {resumed.Diagnostic}");

        // Compared as JSON because Assert.Equivalent's reflection walk tripled the sweep's time.
        RunSession restored = resumed.Value!;
        Assert.Equal(JsonSerializer.Serialize(shown, SnapshotOptions), JsonSerializer.Serialize(restored.GetSnapshot(), SnapshotOptions));
        Assert.Equal(live.ActiveBattle?.ComputeStateHash(), restored.ActiveBattle?.ComputeStateHash());
        restored.Save();
        Assert.True(string.Equals(written, File.ReadAllText(savePath), StringComparison.Ordinal), "The resumed run saved different bytes.");
        return restored;
    }
}
