using AstralBreach.Gate.Repository;
using AstralBreach.Gate.Tests.Support;

namespace AstralBreach.Gate.Tests.Repository;

public sealed class SnapshotTests
{
    [Fact]
    public void TheWorkingTreeHoldsTrackedAndUntrackedFilesButNotIgnoredOnes()
    {
        using var repository = ScratchRepository.Create();
        repository.Write(".gitignore", "bin/\n");
        repository.Write("src/a.cs", "a");
        repository.Commit("start");
        repository.Write("src/new.cs", "new");
        repository.Write("src/bin/output.dll", "built");

        WorkingTreeSnapshot snapshot = repository.Snapshot();

        Assert.Equal<string>([".gitignore", "src/a.cs", "src/new.cs"], snapshot.Paths);
    }

    [Fact]
    public void ADeletedTrackedFileIsAbsent()
    {
        using var repository = ScratchRepository.Create();
        repository.Write("a.txt", "a");
        repository.Write("b.txt", "b");
        repository.Commit("start");
        repository.Delete("a.txt");

        Assert.Equal<string>(["b.txt"], repository.Snapshot().Paths);
    }

    [Fact]
    public void ACommitHoldsTheSameBlobsAndTextAsTheTreeItWasMadeFrom()
    {
        using var repository = ScratchRepository.Create();
        repository.Write("src/a.cs", "class A {}\n");
        repository.Commit("start");
        string head = repository.Git.Run("rev-parse", "HEAD").Trim();

        CommitSnapshot commit = CommitSnapshot.Load(repository.Git, head);

        Assert.Equal(repository.Snapshot().BlobOf("src/a.cs"), commit.BlobOf("src/a.cs"));
        Assert.Equal("class A {}\n", commit.ReadText("src/a.cs"));
    }

    [Fact]
    public void FilesUnderAFolderExcludeASiblingThatSharesItsPrefix()
    {
        MemorySnapshot snapshot = MemorySnapshot.Of(("src/App/a.cs", "a"), ("src/App.Tests/b.cs", "b"), ("src/App/sub/c.cs", "c"));

        Assert.Equal(["src/App/a.cs", "src/App/sub/c.cs"], snapshot.FilesUnder("src/App"));
        Assert.Equal(["src/App/a.cs"], snapshot.FilesIn("src/App"));
    }

    [Fact]
    public void AChangeSetHoldsCommittedUncommittedDeletedAndUntrackedPathsAndHowEachChanged()
    {
        using var repository = ScratchRepository.Create();
        repository.Write("kept.txt", "kept");
        repository.Write("edited.txt", "before");
        repository.Write("deleted.txt", "gone soon");
        repository.Write("committed.txt", "before");
        repository.Commit("start");
        repository.Git.Run("checkout", "--quiet", "-b", "feature");
        repository.Write("committed.txt", "after");
        repository.Write("added.txt", "new on the branch");
        repository.Commit("on the branch");
        repository.Write("edited.txt", "after");
        repository.Delete("deleted.txt");
        repository.Write("untracked.txt", "new");

        ChangeSet changes = ChangeSet.Of(repository.Git);

        Assert.Equal<PathChange>(
            [
                new("added.txt", ChangeKind.Added),
                new("committed.txt", ChangeKind.Edited),
                new("deleted.txt", ChangeKind.Deleted),
                new("edited.txt", ChangeKind.Edited),
                new("untracked.txt", ChangeKind.Added),
            ],
            changes.Changes);
        Assert.Equal(repository.Git.Run("rev-parse", ChangeSet.Trunk).Trim(), changes.BaseCommit);
    }

    [Fact]
    public void AChangeSetFallsBackToOriginMainWhenLocalMainIsMissing()
    {
        using var repository = ScratchRepository.Create();
        repository.Write("base.txt", "base");
        repository.Commit("start");
        string remoteCommit = repository.Git.Run("rev-parse", "HEAD").Trim();
        repository.Git.Run("update-ref", $"refs/remotes/{ChangeSet.RemoteTrunk}", remoteCommit);
        repository.Git.Run("checkout", "--quiet", "-b", "feature");
        repository.Git.Run("branch", "-D", ChangeSet.Trunk);
        repository.Write("added.txt", "new");
        repository.Commit("feature commit");

        ChangeSet changes = ChangeSet.Of(repository.Git);

        Assert.Equal(remoteCommit, changes.BaseCommit);
        Assert.Equal<PathChange>([new("added.txt", ChangeKind.Added)], changes.Changes);
    }

    [Fact]
    public void AChangeSetUsesOriginMainWhenLocalMainIsBehindOriginMain()
    {
        using var repository = ScratchRepository.Create();
        repository.Write("old.txt", "old");
        repository.Commit("old main");
        repository.Git.Run("checkout", "--quiet", "-b", "feature");
        repository.Write("upstream.txt", "upstream");
        repository.Commit("origin main commit");
        string remoteCommit = repository.Git.Run("rev-parse", "HEAD").Trim();
        repository.Git.Run("update-ref", $"refs/remotes/{ChangeSet.RemoteTrunk}", remoteCommit);
        repository.Write("mine.txt", "mine");
        repository.Commit("feature commit");

        ChangeSet changes = ChangeSet.Of(repository.Git);

        Assert.Equal(remoteCommit, changes.BaseCommit);
        Assert.Equal<PathChange>([new("mine.txt", ChangeKind.Added)], changes.Changes);
    }

    [Fact]
    public void AChangeSetUsesOriginMainWhenLocalMainEqualsHead()
    {
        using var repository = ScratchRepository.Create();
        repository.Write("base.txt", "base");
        repository.Commit("base");
        string remoteCommit = repository.Git.Run("rev-parse", "HEAD").Trim();
        repository.Git.Run("update-ref", $"refs/remotes/{ChangeSet.RemoteTrunk}", remoteCommit);
        repository.Write("on-main.txt", "direct");
        repository.Commit("direct commit on main");

        ChangeSet changes = ChangeSet.Of(repository.Git);

        Assert.Equal(remoteCommit, changes.BaseCommit);
        Assert.Equal<PathChange>([new("on-main.txt", ChangeKind.Added)], changes.Changes);
    }

    [Fact]
    public void AChangeSetThrowsWhenNeitherMainNorOriginMainExists()
    {
        using var repository = ScratchRepository.Create();
        repository.Write("a.txt", "a");
        repository.Commit("start");
        repository.Git.Run("checkout", "--quiet", "-b", "feature");
        repository.Git.Run("branch", "-D", ChangeSet.Trunk);

        Assert.Throws<GateException>(() => ChangeSet.Of(repository.Git));
    }
}
