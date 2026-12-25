using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Application.Snapshots;

/// <summary>One choice of the active anomaly shrine together with whether the Domain allows taking it right now.</summary>
/// <param name="Index">Zero-based index of the choice in the event.</param>
/// <param name="Definition">The choice's content definition.</param>
/// <param name="Refusal">Why the run cannot take this choice right now, or null when selectable.</param>
/// <param name="SalvageAffordable">Whether the run currently holds enough Salvage for this choice's cost.</param>
public sealed record AnomalyChoiceSnapshot(
    int Index,
    AnomalyChoiceDefinition Definition,
    ShrineChoiceRefusal? Refusal,
    bool SalvageAffordable)
{
    /// <summary>Whether the run can take this choice right now.</summary>
    public bool CanChoose => Refusal is null;
}
