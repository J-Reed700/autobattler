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
        if (node.EncounterId is { } encounterId)
        {
            return Battle(node.Threat, catalog.GetEncounter(encounterId));
        }

        if (node.EventId is { } eventId)
        {
            AnomalyEventDefinition anomaly = catalog.GetAnomalyEvent(eventId);
            return new SectorPreview(anomaly.Title, anomaly.Description);
        }

        // A battle without an encounter or a shrine without an event can't be in a map: the map is checked against that on
        // its way in, so it is broken content.
        if (node.NodeType is MapNodeType.Skirmish or MapNodeType.Elite or MapNodeType.Boss)
        {
            throw new InvalidOperationException($"{node.NodeType} node {node.Id.Value} has no encounter.");
        }

        if (node.NodeType == MapNodeType.AnomalyShrine)
        {
            throw new InvalidOperationException($"{node.NodeType} node {node.Id.Value} has no event.");
        }

        return Room(node.NodeType, source.Run);
    }

    /// <summary>The preview of a battle against <paramref name="encounter"/> in a sector of <paramref name="threat"/>.</summary>
    internal static SectorPreview Battle(SectorThreatSnapshot threat, EncounterDefinition encounter)
    {
        // The waves the battle brings, which the run's breach depth hastens, as the snapshot counts them.
        int waveCount = threat.TotalWaves;
        string waveTag = $" • {waveCount} {(waveCount == 1 ? "Wave" : "Waves")}";
        string hostileLabel = $"{encounter.Spawns.Count} {(encounter.Spawns.Count == 1 ? "Hostile" : "Hostiles")}";
        return new SectorPreview($"{encounter.Name}{waveTag}", $"{hostileLabel} • {ThreatSummary(threat)}{ModifierSuffix(threat.Sector, encounter.IsBoss)}");
    }

    private static SectorPreview Room(MapNodeType nodeType, RunSnapshot run) => nodeType switch
    {
        MapNodeType.ForgeCamp => new("Astral Forge Camp", ForgeCampText.MapPreview(run.Commander.ForgeRest, run.Inventory.Deck)),
        MapNodeType.VoidMarket => new("Void Market Outpost", "Spend Salvage on Cards, Relics, or Card Purging."),
        MapNodeType.TreasureVault => new(
            "Reliquary Vault",
            $"Guaranteed Mid-Act Spoils — Choose 1: Cybernetic Gear, an Ancient Relic, or a {SalvageCacheText.MapPreviewName(run.Inventory.Deck)}."),
        MapNodeType.ArmoryRelay => new(
            "Armory Relay Outpost",
            "Tactical Logistics — Draft 1 of 2 Cybernetic Gear, Requisition a High-Tier Schematic, or Replicate a Card from your Deck."),
        _ => throw new ArgumentOutOfRangeException(nameof(nodeType), nodeType, "Not a node type with a room to preview.")
    };

    // The sector's scaling of the enemies' HP and attack, as signed percentages.
    // Uses Math.Round rather than FigureText.PercentOver because SectorScalingPolicy produces fractional multipliers (e.g. 0.015 per floor).
    private static string ThreatSummary(SectorThreatSnapshot threat)
    {
        int hpPct = (int)Math.Round((threat.EnemyHpMultiplier - 1.0) * 100.0);
        int atkPct = (int)Math.Round((threat.EnemyDamageMultiplier - 1.0) * 100.0);
        return $"Threat {(hpPct >= 0 ? "+" : string.Empty)}{hpPct}% HP / {(atkPct >= 0 ? "+" : string.Empty)}{atkPct}% ATK";
    }

    private static string ModifierSuffix(SectorModifierRule sector, bool isBoss)
    {
        if (sector.Modifier == SectorModifier.None)
        {
            return ".";
        }

        SectorModifierInfo modInfo = SectorModifierInfo.For(sector);
        string rewardBonus = isBoss && sector.IsApex
            ? BossAwakeningText.BossOverclockRewardBonus(sector)
            : modInfo.RewardBonus;
        return $" — {modInfo.Title}: {modInfo.CombatRule} Reward: {rewardBonus}";
    }
}
