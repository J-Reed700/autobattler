using AstralBreach.Client.Presentation;
using AstralBreach.Domain.Primitives;
using Godot;

namespace AstralBreach.Client.Scenes.UI.MapNavigation;

/// <summary>The act map's own colors, beside the ones it shares through <see cref="AstralPalette"/>.</summary>
internal static class ActMapPalette
{
    /// <summary>The shadow the header bar casts over the chart.</summary>
    public static readonly Color HeaderShadow = new(0f, 0f, 0f, 0.50f);

    /// <summary>The act eyebrow's ink: the act's <paramref name="accent"/>, faded 35% of the way to the secondary text.</summary>
    public static Color ActEyebrow(Color accent) => accent.Lerp(AstralPalette.TextSecondary, 0.35f);

    /// <summary>
    /// The edge of a relic chip of <paramref name="rarity"/>. The header's own reading of rarity: the other screens color
    /// a relic by <see cref="RelicRarityColor"/>.
    /// </summary>
    public static Color RelicEdge(RelicRarity rarity) => rarity switch
    {
        RelicRarity.Boss => AstralPalette.EnemyAccent,
        RelicRarity.Rare => AstralPalette.AccentBrass,
        RelicRarity.Common => AstralPalette.PlayerAccent,
        RelicRarity.Starter => AstralPalette.HairlineStrong,
        _ => throw new ArgumentOutOfRangeException(nameof(rarity), rarity, "Not a relic rarity."),
    };

    /// <summary>The ink of a node's status line, in its dossier.</summary>
    public static Color Status(ChartNodeStatus status) => status switch
    {
        ChartNodeStatus.Enterable => AstralPalette.AccentBrass,
        ChartNodeStatus.Current => AstralPalette.TextPrimary,
        ChartNodeStatus.Cleared => AstralPalette.HpGreen,
        ChartNodeStatus.Locked => AstralPalette.TextDim,
        _ => throw new ArgumentOutOfRangeException(nameof(status), status, "Not a node status."),
    };
}
