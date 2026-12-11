using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Run;

/// <summary>One choice of the open anomaly shrine together with whether the run can take it right now.</summary>
/// <param name="Index">The choice's zero-based index in the anomaly event.</param>
/// <param name="Choice">The choice definition.</param>
/// <param name="Refusal">Why the run cannot take this choice right now, or null when selectable.</param>
public sealed record ShrineChoiceAvailability(
    int Index,
    AnomalyChoiceDefinition Choice,
    ShrineChoiceRefusal? Refusal);
