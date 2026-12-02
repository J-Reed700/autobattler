using AstralBreach.Domain.Content.Effects;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Content;

public sealed record AbilityDefinition(
    AbilityDefId Id,
    string Name,
    string Description,
    IReadOnlyList<EffectStep> Effects);
