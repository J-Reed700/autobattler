using AstralBreach.Application.Ports;
using AstralBreach.Domain.Run;

namespace AstralBreach.Application.Services;

/// <summary>
/// The single rule for whether a saved run can be continued. <see cref="Resume(IContentCatalog, BattleFactory, IRunRepository)"/> goes through
/// <see cref="Inspect"/>, so a Continue button enabled by Inspect can't then fail on click.
/// </summary>
public static class SavedRunResumer
{
    /// <summary>
    /// Reads the save and checks it against the current build without starting anything.
    /// Never throws for a missing, outdated, damaged or content-mismatched save.
    /// </summary>
    public static SaveLoadResult<ResumableRun> Inspect(IContentCatalog catalog, IRunRepository repository)
    {
        ArgumentNullException.ThrowIfNull(catalog);
        ArgumentNullException.ThrowIfNull(repository);

        SaveLoadResult<SavedRun> load = repository.Load();
        if (!load.IsLoaded)
        {
            return load.AsFailure<ResumableRun>();
        }

        return SavedRunCompatibility.FindProblem(load.Value, catalog) is { } problem
            ? problem.ToResult<ResumableRun>()
            : SaveLoadResult.Loaded(new ResumableRun(load.Value));
    }

    /// <summary>Resumes the saved run on the map stored with it.</summary>
    public static SaveLoadResult<RunSession> Resume(IContentCatalog catalog, BattleFactory battleFactory, IRunRepository repository) =>
        Resume(catalog, battleFactory, repository, new ActMapGenerator());

    /// <summary>
    /// Resumes the saved run on the map stored with it; <paramref name="mapGenerator"/> only builds later acts.
    /// </summary>
    internal static SaveLoadResult<RunSession> Resume(
        IContentCatalog catalog,
        BattleFactory battleFactory,
        IRunRepository repository,
        IActMapGenerator mapGenerator)
    {
        ArgumentNullException.ThrowIfNull(battleFactory);
        ArgumentNullException.ThrowIfNull(mapGenerator);

        SaveLoadResult<ResumableRun> inspection = Inspect(catalog, repository);
        if (!inspection.IsLoaded)
        {
            return inspection.AsFailure<RunSession>();
        }

        RunSession session = RunSession.Restore(
            inspection.Value.SavedRun,
            catalog,
            battleFactory,
            mapGenerator,
            repository);
        return SaveLoadResult.Loaded(session);
    }
}
