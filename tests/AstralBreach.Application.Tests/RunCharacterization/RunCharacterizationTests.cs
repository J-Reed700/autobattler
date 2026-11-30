using AstralBreach.Application.Ports;
using AstralBreach.Application.Services;
using AstralBreach.Application.Tests.Persistence;
using AstralBreach.Domain.Primitives;
using AstralBreach.Infrastructure.Catalogs;
using AstralBreach.Infrastructure.Persistence;
using AstralBreach.TestSupport;

namespace AstralBreach.Application.Tests.RunCharacterization;

/// <summary>
/// Characterization golden for the run: seeded runs of every commander, over both modes, every Breach Depth and
/// every kind of cosmetic ownership, and over thin content, played through <see cref="RunSession"/> as the game plays them. The explorer
/// reaches every command and choice, and issues the refusals each one has, recording after every command its result
/// and each value it changed in the saved run. Regenerate with ASTRAL_UPDATE_GOLDEN=1 only when a behavior change is
/// intended.
/// </summary>
public sealed class RunCharacterizationTests
{
    private const string SaveFileName = "run.json";

    [Fact]
    public void EveryRunCommandAndRefusalPlaysOutAsRecorded()
    {
        JsonContentCatalog fullContent = TestHelpers.LoadRealCatalog();
        var lines = new List<string>();
        using var saves = new TempSaveDirectory();
        string savePath = saves.PathFor(SaveFileName);
        // Each phase is probed with the other phases' commands once, in the first run that reaches it.
        var probedPhases = new HashSet<RunPhase>();

        foreach (CharacterizedRun run in CharacterizedRuns.All)
        {
            IContentCatalog catalog = run.ContentFrom(fullContent);
            var repository = new JsonRunRepository(savePath);
            RunSession session = RunSession.StartNewRun(run.Request, catalog, new BattleFactory(catalog), repository);
            lines.Add(run.Header);
            var recorder = new RunRecorder(session, catalog, repository, savePath, lines);
            new RunExplorer(new ExplorationContext(recorder, catalog, run), probedPhases).Play();
            repository.DeleteSave();
        }

        GoldenFile.AssertMatches("AstralBreach.Application.Tests", "run-characterization", lines);
    }
}
