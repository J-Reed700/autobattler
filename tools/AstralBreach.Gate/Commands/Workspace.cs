using System.Collections.Immutable;
using AstralBreach.Gate.Caching;
using AstralBreach.Gate.Catalog;
using AstralBreach.Gate.Coverage;
using AstralBreach.Gate.Fingerprints;
using AstralBreach.Gate.Repository;

namespace AstralBreach.Gate.Commands;

/// <summary>The checkout a command works in, its working tree as the gate reads it, and the steps that tree defines.</summary>
internal sealed record Workspace(RepositoryLayout Layout, GitClient Git, WorkingTreeSnapshot Snapshot, ImmutableArray<Step> Steps)
{
    public GateStore Store => new(Layout.CommonDirectory);

    /// <summary>Accounts for paths against this tree's steps, the inert list and the gate's own source.</summary>
    public PathClassifier Classifier() => new(Steps, InertPaths.All, GateSource.Inputs(Snapshot));

    public static Workspace Load(string startDirectory)
    {
        RepositoryLayout layout = RepositoryLayout.Discover(startDirectory);
        var git = new GitClient(layout.Root);
        WorkingTreeSnapshot snapshot = WorkingTreeSnapshot.Load(git);
        return new Workspace(layout, git, snapshot, StepCatalog.Build(snapshot, GoldenScenes.Load(layout.Root)));
    }
}
