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
    public static string GetActTitle(int actNumber) => actNumber switch
    {
        2 => "THE SUNKEN FORGE-SPIRE",
        3 => "THE SINGULARITY SANCTUM",
        _ => "THE ASTRAL PERIMETER"
    };

    public static string GetActSubtitle(int actNumber) => actNumber switch
    {
        2 => "Molten Obsidian Reactor",
        3 => "Event Horizon Throne",
        _ => "Outer Citadel Breach"
    };

    public static string GetActBackdropKey(int actNumber) => actNumber switch
    {
        2 => "bg_act2_forge_spire",
        3 => "bg_act3_singularity",
        _ => "bg_act_map"
    };

    public static Color GetActAccent(int actNumber) => actNumber switch
    {
        2 => AstralPalette.AccentBrass,
        3 => AstralPalette.FluxViolet,
        _ => AstralPalette.PlayerAccent
    };

    public static Color GetActAtmosphereTint(int actNumber) => actNumber switch
    {
        2 => new Color(0.16f, 0.08f, 0.04f, 1.0f),
        3 => new Color(0.11f, 0.05f, 0.16f, 1.0f),
        _ => new Color(0.05f, 0.09f, 0.16f, 1.0f)
    };

    public static Color GetFolioPaperLight(int actNumber) => actNumber switch
    {
        2 => new Color(0.83f, 0.72f, 0.54f, 1.0f),
        3 => new Color(0.79f, 0.76f, 0.82f, 1.0f),
        _ => new Color(0.84f, 0.77f, 0.62f, 1.0f)
    };

    public static Color GetFolioPaperDark(int actNumber) => actNumber switch
    {
        2 => new Color(0.59f, 0.45f, 0.30f, 1.0f),
        3 => new Color(0.55f, 0.50f, 0.62f, 1.0f),
        _ => new Color(0.67f, 0.57f, 0.41f, 1.0f)
    };

    public static Color GetFolioEdgeTint(int actNumber) => actNumber switch
    {
        2 => new Color(0.19f, 0.11f, 0.08f, 1.0f),
        3 => new Color(0.14f, 0.10f, 0.20f, 1.0f),
        _ => new Color(0.16f, 0.14f, 0.12f, 1.0f)
    };

    public static Color GetFolioInkColor(int actNumber) => actNumber switch
    {
        2 => new Color(0.22f, 0.13f, 0.09f, 1.0f),
        3 => new Color(0.16f, 0.12f, 0.22f, 1.0f),
        _ => new Color(0.18f, 0.14f, 0.11f, 1.0f)
    };

    public static Color GetNodeColor(MapNodeType type) => type switch
    {
        MapNodeType.Skirmish => AstralPalette.PlayerAccent,
        MapNodeType.Elite => AstralPalette.FluxViolet,
        MapNodeType.ForgeCamp => new Color(0.95f, 0.56f, 0.24f, 1.0f),
        MapNodeType.VoidMarket => AstralPalette.ChronoEmerald,
        MapNodeType.AnomalyShrine => AstralPalette.ReefOrchid,
        MapNodeType.TreasureVault => AstralPalette.AccentBrassBright,
        MapNodeType.ArmoryRelay => AstralPalette.ShieldCyan,
        MapNodeType.Boss => AstralPalette.EnemyAccent,
        _ => AstralPalette.TextSecondary
    };

    public static string GetNodeIconKey(MapNodeType type) => type switch
    {
        MapNodeType.Skirmish => "map_icon_skirmish",
        MapNodeType.Elite => "map_icon_elite",
        MapNodeType.ForgeCamp => "map_icon_forge",
        MapNodeType.VoidMarket => "map_icon_market",
        MapNodeType.AnomalyShrine => "map_icon_shrine",
        MapNodeType.TreasureVault => "map_icon_vault",
        MapNodeType.ArmoryRelay => "map_icon_armory",
        _ => "map_icon_elite"
    };

    public static string FormatNodeType(MapNodeType type) => type switch
    {
        MapNodeType.Skirmish => "SKIRMISH",
        MapNodeType.Elite => "ELITE",
        MapNodeType.ForgeCamp => "FORGE",
        MapNodeType.VoidMarket => "MARKET",
        MapNodeType.AnomalyShrine => "SHRINE",
        MapNodeType.TreasureVault => "VAULT",
        MapNodeType.ArmoryRelay => "ARMORY",
        MapNodeType.Boss => "BOSS",
        _ => type.ToString().ToUpperInvariant()
    };

    public static Color GetModifierColor(SectorModifier modifier) => modifier switch
    {
        SectorModifier.Overclocked => AstralPalette.EnemyAccent,
        SectorModifier.BountySignal or SectorModifier.FluxSurge => AstralPalette.AccentBrass,
        _ => AstralPalette.PlayerAccent
    };

    public static (string Title, int StartFloor, int EndFloor) GetSectorSpan(int actNumber, int spanIndex)
    {
        string title = actNumber switch
        {
            2 => GetAct2SpanTitle(spanIndex),
            3 => GetAct3SpanTitle(spanIndex),
            _ => GetAct1SpanTitle(spanIndex)
        };

        return spanIndex switch
        {
            0 => (title, 0, 2),
            1 => (title, 3, 5),
            2 => (title, 6, 6),
            3 => (title, 7, 9),
            4 => (title, 10, 10),
            _ => (title, 11, 11)
        };
    }

    private static string GetAct1SpanTitle(int spanIndex) => spanIndex switch
    {
        0 => "PERIMETER",
        1 => "OUTER BREACH",
        2 => "VAULT",
        3 => "CITADEL APPROACH",
        4 => "FORGE",
        _ => "SANCTUM"
    };

    private static string GetAct2SpanTitle(int spanIndex) => spanIndex switch
    {
        0 => "SLAG INTAKE",
        1 => "CONDUIT RING",
        2 => "VAULT",
        3 => "REACTOR CORE",
        4 => "FORGE",
        _ => "CRUCIBLE"
    };

    private static string GetAct3SpanTitle(int spanIndex) => spanIndex switch
    {
        0 => "HORIZON EDGE",
        1 => "RIFT DRIFT",
        2 => "VAULT",
        3 => "COLLAPSE FRONT",
        4 => "FORGE",
        _ => "SINGULARITY"
    };
}
