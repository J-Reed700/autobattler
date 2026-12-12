using System.Collections.Immutable;

namespace AstralBreach.Gate.Coverage;

/// <summary>A path steps read, with the claims of those the change reaches: it selects each of them.</summary>
internal sealed record ClaimedPath(string Path, ImmutableArray<Claim> Claims) : PathCoverage(Path);
