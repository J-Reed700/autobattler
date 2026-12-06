using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Meta;

/// <summary>Snapshot of the expedition that established a lifetime personal milestone.</summary>
public sealed record CareerMilestone(
    int Value,
    RunId RunId,
    CommanderDefId CommanderId,
    int BreachDepth,
    int Score);
