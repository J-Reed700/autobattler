using System.Collections.Immutable;
using AstralBreach.Application.Snapshots;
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
    public static readonly Color FolioRosetteFill = new(0.76f, 0.55f, 0.18f, 0.55f);
    public static readonly Color FolioFloorActiveInk = new(0.62f, 0.15f, 0.12f, 0.94f);
    public static readonly Color FolioFloorBossInk = new(0.56f, 0.14f, 0.16f, 0.85f);
    public static readonly Color LegendPanelBg = new(0.065f, 0.055f, 0.050f, 0.94f);
    public static readonly Color LegendSwatchInactiveBorder = new(0.20f, 0.20f, 0.22f, 0.9f);
    public static readonly Color LegendPillPinnedBg = new(0.24f, 0.18f, 0.10f, 0.96f);
    public static readonly Color LegendPillHoveredBg = new(0.16f, 0.14f, 0.12f, 0.92f);
    public static readonly Color MedallionDimModulate = new(1f, 1f, 1f, 0.62f);
    public static readonly Color MedallionVisitedRim = new(0.62f, 0.24f, 0.22f, 0.90f);
    public static readonly Color MedallionLiveRimBlend = new(0.24f, 0.18f, 0.12f);
    public static readonly Color MedallionDeadRim = new(0.36f, 0.30f, 0.24f, 0.55f);
    public static readonly Color MedallionWaxCheckInk = new(0.96f, 0.91f, 0.83f, 1.0f);
    public static readonly Color MedallionWaxSealBg = new(0.54f, 0.14f, 0.14f, 0.98f);
    public static readonly Color EmbarkBrassRing = new(0.76f, 0.54f, 0.14f, 0.85f);
    public static readonly Color BossSanctumCrimson = new(0.66f, 0.14f, 0.16f, 1.0f);
    public static readonly Color BossSanctumBrassRing = new(0.76f, 0.54f, 0.16f, 0.52f);
    public static readonly Color TrailTraversedGlow = new(0.54f, 0.12f, 0.12f, 1.0f);
    public static readonly Color TrailTraversedStroke = new(0.56f, 0.11f, 0.11f, 1.0f);
    public static readonly Color TrailTraversedWaxDot = new(0.84f, 0.62f, 0.20f, 1.0f);
    public static readonly Color TrailPreviewGlow = new(0.88f, 0.60f, 0.14f, 0.38f);
    public static readonly Color TrailPreviewStroke = new(0.76f, 0.20f, 0.12f, 0.96f);
    public static readonly Color TrailPreviewMote = new(1.0f, 0.88f, 0.56f, 1.0f);
    public static readonly Color TrailReachableGlow = new(0.86f, 0.60f, 0.14f, 1.0f);
    public static readonly Color TrailReachableStroke = new(0.74f, 0.46f, 0.08f, 1.0f);
    public static readonly Color TrailReachableMote = new(1.0f, 0.85f, 0.42f, 1.0f);
    public static readonly Color HaloApexCrimson = new(0.76f, 0.16f, 0.16f, 1.0f);
    public static readonly Color HaloReachableRing = new(0.78f, 0.22f, 0.12f, 0.85f);
    public static readonly Color HaloReachablePulse = new(0.86f, 0.62f, 0.16f, 1.0f);
    public static readonly Color HaloCurrentFocus = new(0.68f, 0.14f, 0.14f, 0.90f);
    public static readonly Color HaloHoveredFocus = new(0.24f, 0.18f, 0.12f, 0.85f);
    public static readonly Color HaloFilterInner = new(0.92f, 0.68f, 0.18f, 1.0f);
    public static readonly Color HaloFilterOuter = new(0.74f, 0.22f, 0.14f, 1.0f);

    // The theme of each act, from the first to the last: an act number past them is a mistake, not the first act.
    private static readonly ImmutableArray<StarChartAct> Acts =
    [
        new StarChartAct(
            "THE ASTRAL PERIMETER",
            "Outer Citadel Breach",
            "bg_act_map",
            AstralPalette.PlayerAccent,
            new FolioPalette(
                new Color(0.84f, 0.77f, 0.62f, 1.0f),
                new Color(0.67f, 0.57f, 0.41f, 1.0f),
                new Color(0.16f, 0.14f, 0.12f, 1.0f),
                new Color(0.18f, 0.14f, 0.11f, 1.0f)),
            ["PERIMETER", "OUTER BREACH", "VAULT", "CITADEL APPROACH", "FORGE", "SANCTUM"]),
        new StarChartAct(
            "THE SUNKEN FORGE-SPIRE",
            "Molten Obsidian Reactor",
            "bg_act2_forge_spire",
            AstralPalette.AccentBrass,
            new FolioPalette(
                new Color(0.83f, 0.72f, 0.54f, 1.0f),
                new Color(0.59f, 0.45f, 0.30f, 1.0f),
                new Color(0.19f, 0.11f, 0.08f, 1.0f),
                new Color(0.22f, 0.13f, 0.09f, 1.0f)),
            ["SLAG INTAKE", "CONDUIT RING", "VAULT", "REACTOR CORE", "FORGE", "CRUCIBLE"]),
        new StarChartAct(
            "THE SINGULARITY SANCTUM",
            "Event Horizon Throne",
            "bg_act3_singularity",
            AstralPalette.FluxViolet,
            new FolioPalette(
                new Color(0.79f, 0.76f, 0.82f, 1.0f),
                new Color(0.55f, 0.50f, 0.62f, 1.0f),
                new Color(0.14f, 0.10f, 0.20f, 1.0f),
                new Color(0.16f, 0.12f, 0.22f, 1.0f)),
            ["HORIZON EDGE", "RIFT DRIFT", "VAULT", "COLLAPSE FRONT", "FORGE", "SINGULARITY"]),
        new StarChartAct(
            "THE MYTHIC BREACH",
            "Colossal Rift Lair",
            "bg_act4_mythic_breach",
            AstralPalette.EnemyAccent,
            new FolioPalette(
                new Color(0.80f, 0.72f, 0.72f, 1.0f),
                new Color(0.54f, 0.40f, 0.42f, 1.0f),
                new Color(0.22f, 0.08f, 0.10f, 1.0f),
                new Color(0.24f, 0.09f, 0.11f, 1.0f)),
            ["BREACH PREP", "VANGUARD", "MYTHIC LAIR"]),
        new StarChartAct(
            "THE VOID DIMENSION",
            "Beyond the Astral Horizon",
            "bg_act5_void_dimension",
            new Color(0.84f, 0.32f, 0.96f, 1.0f),
            new FolioPalette(
                new Color(0.76f, 0.68f, 0.84f, 1.0f),
                new Color(0.42f, 0.30f, 0.54f, 1.0f),
                new Color(0.16f, 0.05f, 0.24f, 1.0f),
                new Color(0.18f, 0.07f, 0.26f, 1.0f)),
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
        _ => throw new ArgumentOutOfRangeException(nameof(type), type, "Not a node type.")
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
        // The art has no boss emblem, so a boss node wears the elite one; this is a choice, not a fallback.
        MapNodeType.Boss => "map_icon_elite",
        _ => throw new ArgumentOutOfRangeException(nameof(type), type, "Not a node type.")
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

    public static Color WithAlpha(Color color, float alpha) => new(color.R, color.G, color.B, alpha);

    public static Color GetSketchInkColor(SketchInk ink) => ink switch
    {
        SketchInk.CrimsonWax => new(0.72f, 0.16f, 0.16f, 0.88f),
        SketchInk.BurnishedGold => new(0.78f, 0.54f, 0.12f, 0.90f),
        SketchInk.DeepIndigo => new(0.14f, 0.28f, 0.48f, 0.88f),
        _ => throw new ArgumentOutOfRangeException(nameof(ink), ink, "Not a sketch ink."),
    };

    public static Color GetSketchSwatchColor(SketchInk ink) => ink switch
    {
        SketchInk.CrimsonWax => new(0.76f, 0.20f, 0.20f, 1.0f),
        SketchInk.BurnishedGold => new(0.84f, 0.62f, 0.20f, 1.0f),
        SketchInk.DeepIndigo => new(0.26f, 0.48f, 0.78f, 1.0f),
        _ => throw new ArgumentOutOfRangeException(nameof(ink), ink, "Not a sketch ink."),
    };

    public static Color GetModifierColor(SectorModifier modifier) => modifier switch
    {
        SectorModifier.Overclocked => AstralPalette.EnemyAccent,
        SectorModifier.BountySignal or SectorModifier.FluxSurge => AstralPalette.AccentBrass,
        SectorModifier.IonStorm or SectorModifier.ReinforcedPerimeter or SectorModifier.GravityWell => AstralPalette.PlayerAccent,
        _ => throw new ArgumentOutOfRangeException(nameof(modifier), modifier, "Not a visible sector modifier."),
    };

    public static int GetSectorSpanCount(int actNumber) => Of(actNumber).SpanTitles.Length;

    public static (string Title, int StartFloor, int EndFloor) GetSectorSpan(int actNumber, int spanIndex)
    {
        ImmutableArray<string> titles = Of(actNumber).SpanTitles;
        if (spanIndex < 0 || spanIndex >= titles.Length)
        {
            throw new ArgumentOutOfRangeException(nameof(spanIndex), spanIndex, "Not a sector span.");
        }

        string title = titles[spanIndex];
        if (titles.Length == 3 || actNumber == 5)
        {
            return (title, spanIndex, spanIndex);
        }

        return spanIndex switch
        {
            0 => (title, 0, 2),
            1 => (title, 3, ActMapSnapshot.VaultFloor - 1),
            2 => (title, ActMapSnapshot.VaultFloor, ActMapSnapshot.VaultFloor),
            3 => (title, ActMapSnapshot.VaultFloor + 1, ActMapSnapshot.ForgeFloor - 1),
            4 => (title, ActMapSnapshot.ForgeFloor, ActMapSnapshot.ForgeFloor),
            5 => (title, ActMapSnapshot.BossFloor, ActMapSnapshot.BossFloor),
            _ => throw new ArgumentOutOfRangeException(nameof(spanIndex), spanIndex, "Not a sector span."),
        };
    }

    private static StarChartAct Of(int actNumber) => actNumber >= 1 && actNumber <= Acts.Length
        ? Acts[actNumber - 1]
        : throw new ArgumentOutOfRangeException(nameof(actNumber), actNumber, $"Not an act; the acts are 1 to {Acts.Length}.");
}
