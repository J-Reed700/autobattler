using AstralBreach.Application.Ports;

namespace AstralBreach.Application.Tests;

/// <summary>Keeps the latest save in memory, for tests that persist a run but don't exercise the file format.</summary>
internal sealed class InMemoryRunRepository : IRunRepository
{
    private SavedRun? _saved;

    public void Save(SavedRun savedRun) => _saved = savedRun;

    public SaveLoadResult<SavedRun> Load() =>
        _saved is null ? SaveLoadResult.NotFound<SavedRun>() : SaveLoadResult.Loaded(_saved);

    public void DeleteSave() => _saved = null;
}
