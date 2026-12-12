namespace AstralBreach.Gate.Caching;

/// <summary>
/// Where the gate keeps what outlives a run, inside the git directory every worktree shares: recorded passes, the
/// machine's slot files, build locks, cached A/B reports and A/B scratch worktrees. Nothing here is tracked, so the
/// gate changes no file a commit could carry.
/// </summary>
internal sealed class GateStore(string commonDirectory)
{
    public string Root { get; } = Path.Combine(commonDirectory, "astral-gate");

    public string Passes => Path.Combine(Root, "passes");

    public string Slots => Path.Combine(Root, "slots");

    public string Locks => Path.Combine(Root, "locks");

    public string AbReports => Path.Combine(Root, "ab");

    public string AbWorktrees => Path.Combine(Root, "worktrees");
}
