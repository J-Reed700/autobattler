using System.Collections.Immutable;
using AstralBreach.Client.Presentation;
using AstralBreach.Domain.Primitives;
using Godot;

namespace AstralBreach.Client.Scenes.UI;

/// <summary>
/// Act-specific atmospheric color palettes, node emblem mappings, and sector span labels
/// for the Celestial Astrolabe Star-Chart.
/// </summary>
internal static class StarChartTheme
{
    // The theme of each act, from the first to the last: an act number past them is a mistake, not the first act.
    private static readonly ImmutableArray<StarChartAct> Acts =
    [
        new StarChartAct(
            "THE ASTRAL PERIMETER",
            "Outer Citadel Breach",
            "bg_act_map",
            AstralPalette.PlayerAccent,
            StarChartPalette.Act1Folio,
            ["PERIMETER", "OUTER BREACH", "VAULT", "CITADEL APPROACH", "FOUNDRY", "SANCTUM"]),
        new StarChartAct(
            "THE SUNKEN FORGE-SPIRE",
            "Molten Obsidian Reactor",
            "bg_act2_forge_spire",
            AstralPalette.AccentBrass,
            StarChartPalette.Act2Folio,
            ["SLAG INTAKE", "CONDUIT RING", "VAULT", "REACTOR CORE", "FOUNDRY", "CRUCIBLE"]),
        new StarChartAct(
            "THE SINGULARITY SANCTUM",
            "Event Horizon Throne",
            "bg_act3_singularity",
            AstralPalette.FluxViolet,
            StarChartPalette.Act3Folio,
            ["HORIZON EDGE", "RIFT DRIFT", "VAULT", "COLLAPSE FRONT", "FOUNDRY", "SINGULARITY"]),
        new StarChartAct(
            "THE MYTHIC BREACH",
            "Colossal Rift Lair",
            "bg_act4_mythic_breach",
            AstralPalette.EnemyAccent,
            StarChartPalette.Act4Folio,
            ["BREACH PREP", "VANGUARD", "MYTHIC LAIR"]),
        new StarChartAct(
            "THE VOID DIMENSION",
            "Beyond the Astral Horizon",
            "bg_act5_void_dimension",
            StarChartPalette.Act5VoidAccent,
            StarChartPalette.Act5Folio,
            ["VOID PREP", "OUTER RIFT", "CHASM FORK", "SANCTUM", "VANGUARD", "LEVIATHAN"])
    ];

    public static string GetActTitle(int actNumber) => Of(actNumber).Title;

    public static string GetActSubtitle(int actNumber) => Of(actNumber).Subtitle;

    public static string GetActBackdropKey(int actNumber) => Of(actNumber).BackdropKey;

    public static Color GetActAccent(int actNumber) => Of(actNumber).Accent;

    public static Color GetFolioPaperLight(int actNumber) => Of(actNumber).Folio.PaperLight;

    public static Color GetFolioPaperDark(int actNumber) => Of(actNumber).Folio.PaperDark;

    public static Color GetFolioEdgeTint(int actNumber) => Of(actNumber).Folio.EdgeTint;

    public static Color GetFolioInkColor(int actNumber) => Of(actNumber).Folio.Ink;

    public static Color GetNodeColor(MapNodeType type) => StarChartPalette.ForNode(type);

    public static string GetNodeIconKey(MapNodeType type) => type switch
    {
        MapNodeType.Skirmish => "map_icon_skirmish",
        MapNodeType.Elite => "map_icon_elite",
        MapNodeType.ForgeCamp => "map_icon_forge",
        MapNodeType.VoidMarket => "map_icon_market",
        MapNodeType.AnomalyShrine => "map_icon_shrine",
        MapNodeType.TreasureVault => "map_icon_vault",
        MapNodeType.ArmoryRelay => "map_icon_armory",
        // The art has no boss emblem, so a boss node wears the elite one; this is a choice, not a fallback.
        MapNodeType.Boss => "map_icon_elite",
        _ => throw new ArgumentOutOfRangeException(nameof(type), type, "Not a node type.")
    };

    public static string FormatNodeType(MapNodeType type) => type switch
    {
        MapNodeType.Skirmish => "SKIRMISH",
        MapNodeType.Elite => "ELITE",
        MapNodeType.ForgeCamp => "FOUNDRY",
        MapNodeType.VoidMarket => "MARKET",
        MapNodeType.AnomalyShrine => "SHRINE",
        MapNodeType.TreasureVault => "VAULT",
        MapNodeType.ArmoryRelay => "ARMORY",
        MapNodeType.Boss => "BOSS",
        _ => throw new ArgumentOutOfRangeException(nameof(type), type, "Not a node type.")
    };

    /// <summary>The width of a node's medallion, which a trail stops half of at its rim.</summary>
    public static float GetNodeDiameter(MapNodeType type) => type switch
    {
        MapNodeType.Boss => 114f,
        MapNodeType.Elite => 64f,
        MapNodeType.Skirmish or MapNodeType.ForgeCamp or MapNodeType.VoidMarket or MapNodeType.AnomalyShrine
            or MapNodeType.TreasureVault or MapNodeType.ArmoryRelay => 54f,
        _ => throw new ArgumentOutOfRangeException(nameof(type), type, "Not a node type.")
    };

    public static float GetNodeRadius(MapNodeType type) => GetNodeDiameter(type) / 2f;

    public static Color WithAlpha(Color color, float alpha) => AstralPalette.WithAlpha(color, alpha);

    public static Color GetSketchInkColor(SketchInk ink) => ink switch
    {
        SketchInk.CrimsonWax => StarChartPalette.InkCrimsonWax,
        SketchInk.BurnishedGold => StarChartPalette.InkBurnishedGold,
        SketchInk.DeepIndigo => StarChartPalette.InkDeepIndigo,
        _ => throw new ArgumentOutOfRangeException(nameof(ink), ink, "Not a sketch ink."),
    };

    public static Color GetSketchSwatchColor(SketchInk ink) => ink switch
    {
        SketchInk.CrimsonWax => StarChartPalette.SwatchCrimsonWax,
        SketchInk.BurnishedGold => StarChartPalette.SwatchBurnishedGold,
        SketchInk.DeepIndigo => StarChartPalette.SwatchDeepIndigo,
        _ => throw new ArgumentOutOfRangeException(nameof(ink), ink, "Not a sketch ink."),
    };

    public static Color GetModifierColor(SectorModifier modifier) => modifier switch
    {
        SectorModifier.Overclocked => AstralPalette.EnemyAccent,
        SectorModifier.BountySignal or SectorModifier.FluxSurge => AstralPalette.AccentBrass,
        SectorModifier.IonStorm or SectorModifier.ReinforcedPerimeter or SectorModifier.GravityWell => AstralPalette.PlayerAccent,
        _ => throw new ArgumentOutOfRangeException(nameof(modifier), modifier, "Not a visible sector modifier."),
    };

    public static ImmutableArray<string> GetSectorTitles(int actNumber) => Of(actNumber).SpanTitles;

    private static StarChartAct Of(int actNumber) => actNumber >= 1 && actNumber <= Acts.Length
        ? Acts[actNumber - 1]
        : throw new ArgumentOutOfRangeException(nameof(actNumber), actNumber, $"Not an act; the acts are 1 to {Acts.Length}.");
}
