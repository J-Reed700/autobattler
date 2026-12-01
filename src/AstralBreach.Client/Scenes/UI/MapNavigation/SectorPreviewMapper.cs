using AstralBreach.Application.Ports;
using AstralBreach.Application.Snapshots;
using AstralBreach.Client.Presentation;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Client.Scenes.UI.MapNavigation;

/// <summary>
/// What a node's dossier previews: the encounter's name, waves, hostiles, threat and sector modifier for a battle, the
/// event's title and description for a shrine, and what the room offers for the rest.
/// </summary>
internal static class SectorPreviewMapper
{
    /// <summary>The preview of <paramref name="node"/> on the run <paramref name="source"/> holds.</summary>
    public static SectorPreview Map(MapNodeSnapshot node, ActMapSource source)
    {
        ArgumentNullException.ThrowIfNull(node);
        ArgumentNullException.ThrowIfNull(source);
        IContentCatalog catalog = source.Catalog;
        if (node.EncounterId.HasValue && catalog.Encounters.TryGetValue(node.EncounterId.Value, out EncounterDefinition? encounter))
        {
            return Battle(node.Threat, encounter);
        }

        if (node.EventId.HasValue && catalog.AnomalyEvents.TryGetValue(node.EventId.Value, out AnomalyEventDefinition? anomaly))
        {
            string detail = string.IsNullOrWhiteSpace(anomaly.Description) ? "Unresolved Astral Anomaly signal." : anomaly.Description;
            return new SectorPreview(anomaly.Title, detail);
        }

        bool isCombatNode = node.NodeType is MapNodeType.Skirmish or MapNodeType.Elite or MapNodeType.Boss;
        return isCombatNode ? UnnamedBattle(node.NodeType, node.Threat) : Room(node.NodeType, source.Run);
    }

    /// <summary>The preview of a battle against <paramref name="encounter"/> in a sector of <paramref name="threat"/>.</summary>
    internal static SectorPreview Battle(SectorThreatSnapshot threat, EncounterDefinition encounter)
    {
        int waveCount = encounter.Spawns.Count > 0 ? Math.Max(1, encounter.Spawns.Max(static s => s.SpawnPulse)) : 0;
        string waveTag = waveCount > 0 ? $" • {waveCount} {(waveCount == 1 ? "Wave" : "Waves")}" : string.Empty;
        string hostileLabel = $"{encounter.Spawns.Count} {(encounter.Spawns.Count == 1 ? "Hostile" : "Hostiles")}";
        return new SectorPreview($"{encounter.Name}{waveTag}", $"{hostileLabel} • {ThreatSummary(threat)}{ModifierSuffix(threat.Modifier)}");
    }

    private static SectorPreview UnnamedBattle(MapNodeType nodeType, SectorThreatSnapshot threat)
    {
        string headline = nodeType switch
        {
            MapNodeType.Boss => "Sanctum Breach Boss",
            MapNodeType.Elite => "Elite Sector Engagement",
            _ => "Hostile Skirmish Sector"
        };
        return new SectorPreview(headline, $"{ThreatSummary(threat)}{ModifierSuffix(threat.Modifier)}");
    }

    private static SectorPreview Room(MapNodeType nodeType, RunSnapshot run) => nodeType switch
    {
        MapNodeType.ForgeCamp => new("Astral Forge Camp", ForgeCampText.MapPreview(run.Commander.ForgeRest, run.Inventory.Deck)),
        MapNodeType.VoidMarket => new("Void Market Outpost", "Spend Salvage on Cards, Relics, or Card Purging."),
        MapNodeType.AnomalyShrine => new("Astral Anomaly Shrine", "Uncover a random Astral Anomaly with high-risk rewards."),
        MapNodeType.TreasureVault => new(
            "Reliquary Vault",
            $"Guaranteed Mid-Act Spoils — Choose 1: Cybernetic Gear, an Ancient Relic, or a {SalvageCacheText.MapPreviewName(run.Inventory.Deck)}."),
        MapNodeType.ArmoryRelay => new(
            "Armory Relay Outpost",
            "Tactical Logistics — Draft 1 of 2 Cybernetic Gear, Requisition a High-Tier Schematic, or Replicate a Card from your Deck."),
        _ => new("Unknown Sector Signal", "Uncharted astral signature.")
    };

    // The sector's scaling of the enemies' HP and attack, as signed percentages.
    private static string ThreatSummary(SectorThreatSnapshot threat)
    {
        int hpPct = (int)Math.Round((threat.EnemyHpMultiplier - 1.0) * 100.0);
        int atkPct = (int)Math.Round((threat.EnemyDamageMultiplier - 1.0) * 100.0);
        return $"Threat {(hpPct >= 0 ? "+" : string.Empty)}{hpPct}% HP / {(atkPct >= 0 ? "+" : string.Empty)}{atkPct}% ATK";
    }

    private static string ModifierSuffix(SectorModifier modifier)
    {
        if (modifier == SectorModifier.None)
        {
            return ".";
        }

        SectorModifierInfo modInfo = SectorModifierInfo.For(modifier);
        return $" — {modInfo.Title}: {modInfo.CombatRule} Reward: {modInfo.RewardBonus}";
    }
}
