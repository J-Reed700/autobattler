using AstralBreach.Domain.Primitives;

namespace AstralBreach.Application.Snapshots;

/// <summary>Relics and deck card IDs carried at expedition completion.</summary>
public sealed record RunBuildSnapshot(
    IReadOnlyList<RelicDefId> RelicIds,
    IReadOnlyList<CardDefId> DeckCardIds);
