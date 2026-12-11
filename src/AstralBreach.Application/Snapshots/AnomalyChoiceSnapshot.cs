using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Application.Snapshots;

/// <summary>One choice of the active anomaly shrine together with whether the Domain allows taking it right now.</summary>
/// <param name="Index">Zero-based index of the choice in the event.</param>
/// <param name="Definition">The choice's content definition.</param>
/// <param name="Refusal">Why the run cannot take this choice right now, or null when selectable.</param>
public sealed record AnomalyChoiceSnapshot(
    int Index,
    AnomalyChoiceDefinition Definition,
    ShrineChoiceRefusal? Refusal)
{
    /// <summary>Whether the run can take this choice right now.</summary>
    public bool CanChoose => Refusal is null;
}
