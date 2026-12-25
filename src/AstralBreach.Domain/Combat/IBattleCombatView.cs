using AstralBreach.Domain.Combat.Entities;
using AstralBreach.Domain.Primitives;
using AstralBreach.Domain.Spatial;

namespace AstralBreach.Domain.Combat;

/// <summary>Read-only battle state visible to ability effects and trigger rules.</summary>
public interface IBattleCombatView : IUnitQueryContext
{
    int Embers { get; }
    BattlePolarity Polarity { get; }
    int Conduit { get; }
    IHexGridReadOnly Grid { get; }
    IReadOnlyList<Unit> GetAliveUnits(Faction? faction = null);
    Unit? GetCommander(Faction faction);
}
