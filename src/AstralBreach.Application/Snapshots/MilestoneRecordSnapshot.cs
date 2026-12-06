using AstralBreach.Domain.Primitives;

namespace AstralBreach.Application.Snapshots;

/// <summary>Lifetime personal-best milestone record with its holder and optional inspectable run ID.</summary>
public sealed record MilestoneRecordSnapshot(
    int Value,
    CommanderDefId CommanderId,
    string CommanderName,
    int BreachDepth,
    RunId? InspectableRunId);
