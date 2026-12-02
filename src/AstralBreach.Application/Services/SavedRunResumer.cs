using AstralBreach.Application.Ports;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;
using AstralBreach.Domain.Run;
using AstralBreach.Domain.Run.MapGeneration;

namespace AstralBreach.Application.Services;

/// <summary>
/// The single rule for whether a saved run can be continued. <see cref="Inspect"/> performs exactly the restore
/// <see cref="Resume(IContentCatalog, BattleFactory, IRunRepository, MetaProgression)"/> performs, battle included, and
/// discards it, so a Continue button enabled by Inspect can't then fail on click.
/// </summary>
public static class SavedRunResumer
{
    /// <summary>
    /// Restores the save as <see cref="Resume(IContentCatalog, BattleFactory, IRunRepository, MetaProgression)"/> would,
    /// then discards the session, changing nothing. Never throws for a missing, outdated, damaged or content-mismatched save.
    /// </summary>
    public static SaveLoadResult<ResumableRun> Inspect(IContentCatalog catalog, BattleFactory battleFactory, IRunRepository repository)
    {
        SaveLoadResult<RunSession> restore = Restore(catalog, battleFactory, repository, new ActMapGenerator(ActMapRuleValidator.ForPlayableMaps()));
        return restore.IsLoaded ? SaveLoadResult.Loaded(new ResumableRun()) : restore.AsFailure<ResumableRun>();
    }

    /// <summary>
    /// Resumes the saved run on the map stored with it, and collects into <paramref name="meta"/> the cosmetic the run's
    /// last fight dropped (<see cref="MetaProgression.CollectDrop"/>). The run is saved before the profile, so a crash
    /// between the two saves, or a profile set aside as unusable, can leave the run showing a drop the player doesn't own.
    /// </summary>
    public static SaveLoadResult<RunSession> Resume(
        IContentCatalog catalog,
        BattleFactory battleFactory,
        IRunRepository repository,
        MetaProgression meta) =>
        Resume(catalog, battleFactory, repository, meta, new ActMapGenerator(ActMapRuleValidator.ForPlayableMaps()));

    /// <summary>
    /// Resumes the saved run as <see cref="Resume(IContentCatalog, BattleFactory, IRunRepository, MetaProgression)"/>
    /// does; <paramref name="mapGenerator"/> only builds later acts.
    /// </summary>
    internal static SaveLoadResult<RunSession> Resume(
        IContentCatalog catalog,
        BattleFactory battleFactory,
        IRunRepository repository,
        MetaProgression meta,
        IActMapGenerator mapGenerator)
    {
        ArgumentNullException.ThrowIfNull(meta);
        SaveLoadResult<RunSession> resume = Restore(catalog, battleFactory, repository, mapGenerator);
        if (resume.IsLoaded)
        {
            meta.CollectDrop(resume.Value);
        }

        return resume;
    }

    /// <summary>
    /// The repository only knows the file is valid JSON of the right schema; the Domain restore knows whether the state
    /// is one the game can reach and whether its content still exists.
    /// </summary>
    private static SaveLoadResult<RunSession> Restore(
        IContentCatalog catalog,
        BattleFactory battleFactory,
        IRunRepository repository,
        IActMapGenerator mapGenerator)
    {
        ArgumentNullException.ThrowIfNull(catalog);
        ArgumentNullException.ThrowIfNull(battleFactory);
        ArgumentNullException.ThrowIfNull(repository);
        ArgumentNullException.ThrowIfNull(mapGenerator);

        SaveLoadResult<SavedRun> load = repository.Load();
        if (!load.IsLoaded)
        {
            return load.AsFailure<RunSession>();
        }

        try
        {
            return SaveLoadResult.Loaded(RunSession.Restore(load.Value, catalog, battleFactory, mapGenerator, repository));
        }
        catch (UnreachableStateException ex)
        {
            return SaveLoadResult.Unusable<RunSession>(SaveLoadStatus.Corrupt, ex.Message);
        }
        catch (UnknownContentException ex)
        {
            return SaveLoadResult.Unusable<RunSession>(SaveLoadStatus.Incompatible, ex.Message);
        }
    }
}
