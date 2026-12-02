using AstralBreach.Domain.Primitives;

namespace AstralBreach.Application.Tests.Playthrough;

/// <summary>A seed whose first act has a route through every kind of room, and that route.</summary>
internal sealed record FullRunPlan(ulong Seed, IReadOnlyList<MapNodeId> FirstActPath);
