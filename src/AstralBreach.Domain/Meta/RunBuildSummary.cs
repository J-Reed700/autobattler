using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Meta;

/// <summary>The relics and final deck cards carried by a completed expedition.</summary>
/// <param name="RelicIds">Relics recovered during the expedition, in acquisition order.</param>
/// <param name="DeckCardIds">Card definition IDs in the final deck.</param>
public sealed record RunBuildSummary(IReadOnlyList<RelicDefId> RelicIds, IReadOnlyList<CardDefId> DeckCardIds)
{
    public static RunBuildSummary Empty { get; } = new([], []);

    public bool Equals(RunBuildSummary? other) =>
        other is not null &&
        RelicIds.SequenceEqual(other.RelicIds) &&
        DeckCardIds.SequenceEqual(other.DeckCardIds);

    public override int GetHashCode()
    {
        var hash = new HashCode();
        foreach (RelicDefId relic in RelicIds)
        {
            hash.Add(relic);
        }

        foreach (CardDefId card in DeckCardIds)
        {
            hash.Add(card);
        }

        return hash.ToHashCode();
    }
}
