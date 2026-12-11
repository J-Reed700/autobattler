using AstralBreach.Domain.Content;

namespace AstralBreach.Application.Snapshots;

/// <summary>The open anomaly shrine event together with the Domain's eligibility answer for each of its choices.</summary>
/// <param name="Definition">The anomaly event's content definition.</param>
/// <param name="Choices">Each choice in order with its refusal status computed by the Domain.</param>
public sealed record AnomalyEventSnapshot(
    AnomalyEventDefinition Definition,
    IReadOnlyList<AnomalyChoiceSnapshot> Choices);
