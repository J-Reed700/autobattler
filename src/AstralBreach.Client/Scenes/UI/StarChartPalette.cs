using AstralBreach.Client.Presentation;
using AstralBreach.Domain.Primitives;
using Godot;

namespace AstralBreach.Client.Scenes.UI;

/// <summary>Colors specific to the Celestial Astrolabe star-chart folio, medallions, trails, halos, and inks.</summary>
internal static class StarChartPalette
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

    public static readonly Color Act5VoidAccent = new(0.84f, 0.32f, 0.96f, 1.0f);
    public static readonly Color ForgeCampNode = new(0.95f, 0.56f, 0.24f, 1.0f);

    public static readonly FolioPalette Act1Folio = new(
        new Color(0.84f, 0.77f, 0.62f, 1.0f),
        new Color(0.67f, 0.57f, 0.41f, 1.0f),
        new Color(0.16f, 0.14f, 0.12f, 1.0f),
        new Color(0.18f, 0.14f, 0.11f, 1.0f));

    public static readonly FolioPalette Act2Folio = new(
        new Color(0.83f, 0.72f, 0.54f, 1.0f),
        new Color(0.59f, 0.45f, 0.30f, 1.0f),
        new Color(0.19f, 0.11f, 0.08f, 1.0f),
        new Color(0.22f, 0.13f, 0.09f, 1.0f));

    public static readonly FolioPalette Act3Folio = new(
        new Color(0.79f, 0.76f, 0.82f, 1.0f),
        new Color(0.55f, 0.50f, 0.62f, 1.0f),
        new Color(0.14f, 0.10f, 0.20f, 1.0f),
        new Color(0.16f, 0.12f, 0.22f, 1.0f));

    public static readonly FolioPalette Act4Folio = new(
        new Color(0.80f, 0.72f, 0.72f, 1.0f),
        new Color(0.54f, 0.40f, 0.42f, 1.0f),
        new Color(0.22f, 0.08f, 0.10f, 1.0f),
        new Color(0.24f, 0.09f, 0.11f, 1.0f));

    public static readonly FolioPalette Act5Folio = new(
        new Color(0.76f, 0.68f, 0.84f, 1.0f),
        new Color(0.42f, 0.30f, 0.54f, 1.0f),
        new Color(0.16f, 0.05f, 0.24f, 1.0f),
        new Color(0.18f, 0.07f, 0.26f, 1.0f));

    public static readonly Color InkCrimsonWax = new(0.72f, 0.16f, 0.16f, 0.88f);
    public static readonly Color InkBurnishedGold = new(0.78f, 0.54f, 0.12f, 0.90f);
    public static readonly Color InkDeepIndigo = new(0.14f, 0.28f, 0.48f, 0.88f);
    public static readonly Color SwatchCrimsonWax = new(0.76f, 0.20f, 0.20f, 1.0f);
    public static readonly Color SwatchBurnishedGold = new(0.84f, 0.62f, 0.20f, 1.0f);
    public static readonly Color SwatchDeepIndigo = new(0.26f, 0.48f, 0.78f, 1.0f);

    public static Color ForNode(MapNodeType type) => type switch
    {
        MapNodeType.Skirmish => AstralPalette.PlayerAccent,
        MapNodeType.Elite => AstralPalette.FluxViolet,
        MapNodeType.ForgeCamp => ForgeCampNode,
        MapNodeType.VoidMarket => AstralPalette.ChronoEmerald,
        MapNodeType.AnomalyShrine => AstralPalette.ReefOrchid,
        MapNodeType.TreasureVault => AstralPalette.AccentBrassBright,
        MapNodeType.ArmoryRelay => AstralPalette.ShieldCyan,
        MapNodeType.Boss => AstralPalette.EnemyAccent,
        _ => throw new ArgumentOutOfRangeException(nameof(type), type, "Not a node type.")
    };
}
