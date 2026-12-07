using AstralBreach.Application.Ports;
using AstralBreach.Application.Snapshots;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Client.Scenes.UI.MapNavigation;

/// <summary>
/// The squad a node's dossier shows: each unit its encounter spawns, once, and the boss among them. Content makes
/// every boss encounter field a unit of the boss class, so a boss is named only by its class.
/// </summary>
internal static class SquadMapper
{
    /// <summary>The squad of <paramref name="node"/>'s encounter; an empty one for a node without one.</summary>
    public static SquadPreview Map(MapNodeSnapshot node, IContentCatalog catalog)
    {
        ArgumentNullException.ThrowIfNull(node);
        ArgumentNullException.ThrowIfNull(catalog);
        if (node.EncounterId is not { } encounterId)
        {
            return new SquadPreview(null, null, null, []);
        }

        EncounterDefinition enc = catalog.GetEncounter(encounterId);

        UnitDefId? bossId = null;
        string? bossName = null;
        UnitDefId? doctrineBearerId = null;
        var seen = new HashSet<UnitDefId>();
        var squad = new List<UnitDefId>();

        foreach (EnemySpawnSpec spawn in enc.Spawns)
        {
            if (seen.Add(spawn.UnitDefId))
            {
                squad.Add(spawn.UnitDefId);
            }

            if (!doctrineBearerId.HasValue && spawn.IsDoctrineBearer)
            {
                doctrineBearerId = spawn.UnitDefId;
            }

            UnitDefinition def = catalog.GetUnit(spawn.UnitDefId);
            if (!bossId.HasValue && def.Profile.UnitClass == UnitClass.Boss)
            {
                bossId = spawn.UnitDefId;
                bossName = def.Name;
            }
        }

        UnitDefId? featuredId = enc.IsBoss ? bossId : doctrineBearerId;
        return new SquadPreview(bossName, bossId, featuredId, squad);
    }
}
