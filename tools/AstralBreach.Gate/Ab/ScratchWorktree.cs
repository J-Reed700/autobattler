using AstralBreach.Gate.Repository;

namespace AstralBreach.Gate.Ab;

/// <summary>
/// A detached checkout of one commit under the gate's store, for building the A/B's base side without touching any
/// checkout someone works in. One left behind by a killed run is removed before a new one is made, and the checkout
/// is removed again when disposed.
/// </summary>
internal sealed class ScratchWorktree : IDisposable
{
    private readonly GitClient _git;

    private ScratchWorktree(GitClient git, string root)
    {
        _git = git;
        Root = root;
    }

    public string Root { get; }

    public static ScratchWorktree Create(GitClient git, string root, string commit)
    {
        ArgumentNullException.ThrowIfNull(git);
        Remove(git, root);
        git.Run("worktree", "add", "--detach", root, commit);
        return new ScratchWorktree(git, root);
    }

    public void Dispose() => Remove(_git, Root);

    /// <summary>Unregisters the checkout and deletes its folder, whichever of the two a killed run left.</summary>
    private static void Remove(GitClient git, string root)
    {
        if (Directory.Exists(root))
        {
            Directory.Delete(root, recursive: true);
        }

        git.Run("worktree", "prune");
    }
}
