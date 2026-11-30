using AstralBreach.Domain.Combat.Entities;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Combat.Abilities;

public readonly record struct EffectExecutionContext(
    IBattleCombatContext Battle,
    Unit? SourceUnit,
    Faction SourceFaction,
    Unit? PrimaryTarget,
    HexCoord? TargetHex,
    bool IsAbilityEffect,
    HexCoord? SourceHex = null,
    int XValue = 0)
{
    public HexCoord? ResolvedSourceHex =>
        SourceHex ?? (SourceUnit is not null ? Battle.Grid.GetUnitPosition(SourceUnit.Id) : null);
}
