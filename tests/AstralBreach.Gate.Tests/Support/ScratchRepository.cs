using AstralBreach.Gate.Repository;

namespace AstralBreach.Gate.Tests.Support;

/// <summary>
/// A throwaway git repository in a temporary folder, on a branch named after the gate's trunk, with signing and
/// hooks off so the machine's own git settings cannot change what a test sees.
/// </summary>
internal sealed class ScratchRepository : IDisposable
{
    private ScratchRepository(string root)
    {
        Root = root;
        Git = new GitClient(root);
    }

    public string Root { get; }

    public GitClient Git { get; }

    public static ScratchRepository Create()
    {
        var repository = new ScratchRepository(Directory.CreateTempSubdirectory("astral-gate-tests.").FullName);
        repository.Git.Run("init", "--quiet", "--initial-branch", ChangeSet.Trunk);
        repository.Git.Run("config", "user.name", "Gate Tests");
        repository.Git.Run("config", "user.email", "gate-tests@example.invalid");
        repository.Git.Run("config", "commit.gpgsign", "false");
        repository.Git.Run("config", "core.hooksPath", "/dev/null");
        repository.Git.Run("config", "core.autocrlf", "false");
        return repository;
    }

    public void Write(string path, string text)
    {
        string full = Path.Combine(Root, path);
        Directory.CreateDirectory(Path.GetDirectoryName(full)!);
        File.WriteAllText(full, text);
    }

    public void Delete(string path) => File.Delete(Path.Combine(Root, path));

    /// <summary>Stages everything and commits it.</summary>
    public void Commit(string message)
    {
        Git.Run("add", "--all");
        Git.Run("commit", "--quiet", "--message", message);
    }

    public WorkingTreeSnapshot Snapshot() => WorkingTreeSnapshot.Load(Git);

    public void Dispose() => Directory.Delete(Root, recursive: true);
}
