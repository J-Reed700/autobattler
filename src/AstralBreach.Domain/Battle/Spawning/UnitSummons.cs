using AstralBreach.Domain.Battle.Units;
using AstralBreach.Domain.Combat.Entities;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Battle.Spawning;

/// <summary>Calls a unit onto the board near a hex, for an effect or a synergy.</summary>
internal sealed class UnitSummons(UnitCatalog units, BattleRoster roster, UnitSpawner spawner)
{
    /// <summary>The summoned unit on the open hex nearest <paramref name="anchor"/>; with no open hex on the board the summons fizzles.</summary>
    public Unit? SummonNear(UnitDefId unitDefId, Faction faction, HexCoord anchor)
    {
        UnitDefinition definition = units.Get(unitDefId);
        HexCoord? hex = roster.Grid.FindNearestOpenAnchor(anchor, definition.Profile.Footprint);
        return hex.HasValue ? spawner.TrySpawn(UnitArrival.Fresh(definition, faction, hex.Value)) : null;
    }
}
