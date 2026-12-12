namespace AstralBreach.Gate.Caching;

/// <summary>An entry exists but cannot be read as a pass of this step on these inputs, so it proves nothing.</summary>
internal sealed record DamagedEntry(string Path, string Problem) : CacheLookup;
