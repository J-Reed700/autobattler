namespace AstralBreach.Gate.Caching;

/// <summary>The step passed on these inputs before.</summary>
internal sealed record CacheHit(PassRecord Pass) : CacheLookup;
