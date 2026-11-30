using AstralBreach.Application.Services;
using AstralBreach.Client.Presentation;
using AstralBreach.Domain.Primitives;
using Godot;

namespace AstralBreach.Client.Scenes.Board.Highlight;

/// <summary>
/// How one hex slab looks: its starting zone's face and edge colors, and how strongly the selection's highlight, the
/// pointer and an incoming breach light it. The hex tile shader takes these as they are; the plain material a slab
/// falls back to without the shader blends them into <see cref="FallbackAlbedo"/> and <see cref="FallbackEmission"/>.
/// </summary>
internal readonly record struct HexTileLook(
    Color BaseColor,
    Color EdgeColor,
    Color HighlightColor,
    float HighlightStrength,
    float HoverStrength,
    float BreachStrength)
{
    private const float LitHighlightStrength = 0.88f;

    // An unlit slab shows no highlight, but the shader still takes a color for it.
    private static readonly Color UnlitHighlight = AstralPalette.PlayerAccent;

    public static HexTileLook For(HexCoord hex, HexHighlightKind highlight, bool hovered, bool breachIncoming)
    {
        (Color baseColor, Color edgeColor) = ZoneColors(hex);
        bool lit = highlight != HexHighlightKind.None;
        return new HexTileLook(
            baseColor,
            edgeColor,
            lit ? HexHighlightColors.For(highlight).Slab : UnlitHighlight,
            lit ? LitHighlightStrength : 0.0f,
            hovered ? 1.0f : 0.0f,
            breachIncoming ? 1.0f : 0.0f);
    }

    public Color FallbackAlbedo
    {
        get
        {
            Color albedo = BaseColor;
            if (HighlightStrength > 0.0f)
            {
                albedo = albedo.Lerp(HighlightColor, 0.32f);
            }

            if (BreachStrength > 0.0f)
            {
                albedo = albedo.Lerp(AstralPalette.BreachWarning, 0.35f);
            }

            return HoverStrength > 0.0f ? albedo.Lerp(Colors.White, 0.28f) : albedo;
        }
    }

    // The strongest cue wins the glow: the pointer over a breach over the highlight over the zone's own edge.
    public Color FallbackEmission =>
        HoverStrength > 0.0f ? AstralPalette.HoverOutline * 0.8f
        : BreachStrength > 0.0f ? AstralPalette.BreachWarning * 0.85f
        : HighlightStrength > 0.0f ? HighlightColor * 0.65f
        : EdgeColor * 0.25f;

    private static (Color BaseColor, Color EdgeColor) ZoneColors(HexCoord hex)
    {
        if (BattleFactory.Board.IsInStartingZone(Faction.Player, hex))
        {
            return (BoardPalette.PlayerZoneBase, BoardPalette.PlayerZoneEdge);
        }

        if (BattleFactory.Board.IsInStartingZone(Faction.Enemy, hex))
        {
            return (BoardPalette.EnemyZoneBase, BoardPalette.EnemyZoneEdge);
        }

        return (BoardPalette.NeutralZoneBase, BoardPalette.NeutralZoneEdge);
    }
}
