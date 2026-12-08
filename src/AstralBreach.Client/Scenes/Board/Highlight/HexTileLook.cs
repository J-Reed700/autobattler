using AstralBreach.Application.Snapshots;
using AstralBreach.Client.Presentation;
using AstralBreach.Domain.Primitives;
using Godot;

namespace AstralBreach.Client.Scenes.Board.Highlight;

/// <summary>
/// How one hex slab looks: its starting zone's face and edge colors (or the colossal footprint's tint where a multi-hex
/// boss stands), how strongly the selection's highlight, the pointer and an incoming breach light it, and any commander
/// cosmetic consecration glow. The hex tile shader takes these as they are.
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
        BattleBoardSnapshot board,
        HexCoord hex,
        HexHighlightKind highlight,
        bool hovered,
        bool breachIncoming,
        bool colossalOccupied,
        HexConsecration consecration)
    {
        ArgumentNullException.ThrowIfNull(board);
        (Color baseColor, Color edgeColor) = colossalOccupied
            ? (BoardPalette.ColossalFootprintBase, BoardPalette.ColossalFootprintEdge)
            : ZoneColors(board, hex);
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

    private static (Color BaseColor, Color EdgeColor) ZoneColors(BattleBoardSnapshot board, HexCoord hex)
    {
        if (board.IsInStartingZone(Faction.Player, hex))
        {
            return (BoardPalette.PlayerZoneBase, BoardPalette.PlayerZoneEdge);
        }

        if (board.IsInStartingZone(Faction.Enemy, hex))
        {
            return (BoardPalette.EnemyZoneBase, BoardPalette.EnemyZoneEdge);
        }

        return (BoardPalette.NeutralZoneBase, BoardPalette.NeutralZoneEdge);
    }
}
