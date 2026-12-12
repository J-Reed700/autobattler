using AstralBreach.Gate.Catalog;
using AstralBreach.Gate.Fingerprints;

namespace AstralBreach.Gate.Caching;

/// <summary>That a step passed on inputs with this fingerprint, and where and when, for whoever reads the cache by hand.</summary>
internal sealed record PassRecord(StepId Step, Fingerprint Fingerprint, DateTimeOffset Passed, TimeSpan Took, string Worktree, string Commit);
