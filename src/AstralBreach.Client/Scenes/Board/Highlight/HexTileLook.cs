using AstralBreach.Application.Services;
using AstralBreach.Client.Presentation;
using AstralBreach.Domain.Primitives;
using Godot;

namespace AstralBreach.Client.Scenes.Board.Highlight;

/// <summary>
/// How one hex slab looks: its starting zone's face and edge colors, how strongly the selection's highlight, the
/// pointer and an incoming breach light it, and any commander cosmetic consecration glow.
/// </summary>
internal readonly record struct HexTileLook(
    Color BaseColor,
    Color EdgeColor,
    Color HighlightColor,
    float HighlightStrength,
    float HoverStrength,
    float BreachStrength,
    HexConsecration Consecration)
{
    private const float LitHighlightStrength = 0.88f;

    // An unlit slab shows no highlight, but the shader still takes a color for it.
    private static readonly Color UnlitHighlight = AstralPalette.PlayerAccent;

    public static HexTileLook For(
        HexCoord hex,
        HexHighlightKind highlight,
        bool hovered,
        bool breachIncoming,
        HexConsecration consecration)
    {
        (Color baseColor, Color edgeColor) = ZoneColors(hex);
        bool lit = highlight != HexHighlightKind.None;
        return new HexTileLook(
            baseColor,
            edgeColor,
            lit ? HexHighlightColors.For(highlight).Slab : UnlitHighlight,
            lit ? LitHighlightStrength : 0.0f,
            hovered ? 1.0f : 0.0f,
            breachIncoming ? 1.0f : 0.0f,
            consecration);
    }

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
