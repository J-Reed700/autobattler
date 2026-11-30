using AstralBreach.Infrastructure.Persistence;

namespace AstralBreach.Application.Tests.Persistence;

/// <summary>
/// A run save file in a directory of its own: the repository a session saves through, and fresh repositories over the
/// same file, as after the game is closed and opened again.
/// </summary>
internal sealed class RunSaveFile : IDisposable
{
    private readonly TempSaveDirectory _directory = new();

    public RunSaveFile()
    {
        FilePath = _directory.PathFor("run_save.json");
        Repository = new JsonRunRepository(FilePath);
    }

    public string FilePath { get; }

    public JsonRunRepository Repository { get; }

    public bool Exists => File.Exists(FilePath);

    public JsonRunRepository Reopen() => new(FilePath);

    public void Dispose() => _directory.Dispose();
}
