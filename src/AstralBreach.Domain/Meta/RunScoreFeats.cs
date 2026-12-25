using System.Collections.Immutable;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Meta;

/// <summary>The canonical list of expedition tactical feats in display order.</summary>
public static class RunScoreFeats
{
    /// <summary>Every tactical feat kind, in the order the scoring rubric presents them.</summary>
    public static ImmutableArray<RunScoreFeatKind> All { get; } =
    [
        RunScoreFeatKind.ApexDepthClear,
        RunScoreFeatKind.UnbrokenHull,
        RunScoreFeatKind.EliteHunter,
        RunScoreFeatKind.LeanDoctrine,
        RunScoreFeatKind.RelicSovereign,
        RunScoreFeatKind.MasterForged,
        RunScoreFeatKind.BlitzCommander,
        RunScoreFeatKind.VaultTycoon
    ];
}
