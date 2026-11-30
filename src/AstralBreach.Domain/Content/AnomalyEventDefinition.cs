using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Content;

public sealed record AnomalyEventDefinition(
    AnomalyEventDefId Id,
    string Title,
    string Description,
    IReadOnlyList<AnomalyChoiceDefinition> Choices);
