using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Run;

/// <summary>
/// The extremes of what the paths from floor 0 to a node pass through, the node included: the fewest battles, the most
/// void markets and the most shrines. The default is the tally before floor 0, of no path at all.
/// </summary>
internal readonly record struct PathTally(int MinCombats, int MaxMarkets, int MaxShrines)
{
    public bool HasTooFewCombats => MinCombats < PathPacingConstraintRule.MinCombatsPerPath;

    public bool HasTooManyMarkets => MaxMarkets > PathPacingConstraintRule.MaxVoidMarketsPerPath;

    public bool HasTooManyShrines => MaxShrines > PathPacingConstraintRule.MaxAnomalyShrinesPerPath;

    public bool KeepsPathLimits => !HasTooFewCombats && !HasTooManyMarkets && !HasTooManyShrines;

    /// <summary>The tally of these paths continued through a node of <paramref name="nodeType"/>.</summary>
    public PathTally Counting(MapNodeType nodeType) => new(
        MinCombats + (ActMapNodeClassification.IsCombatEncounter(nodeType) ? 1 : 0),
        MaxMarkets + (nodeType == MapNodeType.VoidMarket ? 1 : 0),
        MaxShrines + (nodeType == MapNodeType.AnomalyShrine ? 1 : 0));

    /// <summary>The tally of these paths and <paramref name="other"/>'s together.</summary>
    public PathTally Or(PathTally other) => new(
        Math.Min(MinCombats, other.MinCombats),
        Math.Max(MaxMarkets, other.MaxMarkets),
        Math.Max(MaxShrines, other.MaxShrines));
}
