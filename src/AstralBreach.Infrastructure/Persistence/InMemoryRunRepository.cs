using AstralBreach.Application.Ports;

namespace AstralBreach.Infrastructure.Persistence;

/// <summary>
/// An <see cref="IRunRepository"/> that keeps the run's latest save in memory. It never writes a file, so a golden or a
/// test can persist a run without touching the player's data or exercising the file format.
/// </summary>
public sealed class InMemoryRunRepository : IRunRepository
{
    private SavedRun? _saved;

    /// <summary>The run's latest save.</summary>
    /// <exception cref="InvalidOperationException">The run has saved nothing, or deleted its save.</exception>
    public SavedRun Latest => _saved ?? throw new InvalidOperationException("The repository holds no save.");

    /// <summary>A repository already holding <paramref name="saved"/>, for a session to continue from.</summary>
    public static InMemoryRunRepository Holding(SavedRun saved)
    {
        ArgumentNullException.ThrowIfNull(saved);
        var repository = new InMemoryRunRepository();
        repository.Save(saved);
        return repository;
    }

    public void Save(SavedRun savedRun)
    {
        ArgumentNullException.ThrowIfNull(savedRun);
        _saved = savedRun;
    }

    public SaveLoadResult<SavedRun> Load() =>
        _saved is { } saved ? SaveLoadResult.Loaded(saved) : SaveLoadResult.NotFound<SavedRun>();

    public void DeleteSave() => _saved = null;
}
