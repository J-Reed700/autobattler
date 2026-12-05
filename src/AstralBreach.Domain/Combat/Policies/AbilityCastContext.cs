using AstralBreach.Domain.Combat.Entities;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Combat.Policies;

public sealed record AbilityCastContext(
    PositionedUnit Caster,
    IReadOnlyList<PositionedUnit> Enemies,
    IReadOnlyList<PositionedUnit> Allies,
    BattlePolarity Polarity);
