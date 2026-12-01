using AstralBreach.Application.Ports;
using AstralBreach.Application.Snapshots;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Client.Scenes.UI.MapNavigation;

/// <summary>
/// The squad a node's dossier shows: each unit its encounter spawns, once, and the boss among them. A boss node whose
/// encounter fields no unit of the boss class shows its first unit as the boss.
/// </summary>
internal static class SquadMapper
{
    /// <summary>The squad of <paramref name="node"/>'s encounter; an empty one for a node without one.</summary>
    public static SquadPreview Map(MapNodeSnapshot node, IContentCatalog catalog)
    {
        ArgumentNullException.ThrowIfNull(node);
        ArgumentNullException.ThrowIfNull(catalog);
        if (!node.EncounterId.HasValue || !catalog.Encounters.TryGetValue(node.EncounterId.Value, out EncounterDefinition? enc))
        {
            return new SquadPreview(null, null, []);
        }

        UnitDefId? bossId = null;
        string? bossName = null;
        var seen = new HashSet<UnitDefId>();
        var squad = new List<UnitDefId>();

        foreach (EnemySpawnSpec spawn in enc.Spawns)
        {
            if (seen.Add(spawn.UnitDefId))
            {
                squad.Add(spawn.UnitDefId);
            }

            if (!bossId.HasValue && catalog.Units.TryGetValue(spawn.UnitDefId, out UnitDefinition? def) && def.Profile.UnitClass == UnitClass.Boss)
            {
                bossId = spawn.UnitDefId;
                bossName = def.Name;
            }
        }

        if (node.NodeType == MapNodeType.Boss && !bossId.HasValue && squad.Count > 0)
        {
            bossId = squad[0];
            bossName = catalog.Units.TryGetValue(bossId.Value, out UnitDefinition? lead) ? lead.Name : enc.Name;
        }

        return new SquadPreview(bossName, bossId, squad);
    }
}
