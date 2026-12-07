using System.Collections.Immutable;
using AstralBreach.Application.Services;
using AstralBreach.Application.Snapshots;
using AstralBreach.Client.Presentation;
using AstralBreach.Client.Scenes.Board.Geometry;
using AstralBreach.Client.Scenes.Board.Highlight;
using AstralBreach.Domain.Primitives;
using Godot;

namespace AstralBreach.Client.Scenes.Board.Scene;

/// <summary>The board's hex slabs, one per hex, sharing one beveled prism mesh.</summary>
internal sealed class HexSlabs
{
    private readonly ImmutableArray<HexTile> _tiles;

    private HexSlabs(ImmutableArray<HexTile> tiles)
    {
        _tiles = tiles;
    }

    public static HexSlabs AddTo(SubViewport viewport)
    {
        var boardRoot = new Node3D { Name = "HexBoardSlabs" };
        viewport.AddChild(boardRoot);

        var slabMesh = new ArrayMesh();
        slabMesh.AddSurfaceFromArrays(Mesh.PrimitiveType.Triangles, MeshArrays());
        Shader hexShader = ClientShaders.HexTile;

        return new HexSlabs([.. BattleFactory.Board.Hexes.Select(coord => HexTile.AddTo(boardRoot, coord, slabMesh, hexShader))]);
    }

    private static Godot.Collections.Array MeshArrays() =>
        BeveledHexPrism.Arrays(BoardGeometry.SlabOuterRadius, BoardGeometry.SlabTopRadius, BoardGeometry.SlabHeight);

    /// <summary>Lights each slab for <paramref name="highlighter"/>'s selection, the hovered hex, breaches due, and commander consecration.</summary>
    public void Show(HexHighlighter highlighter, HexCoord? hovered, BattleSnapshot? snapshot, Color? commanderConsecrationColor)
    {
        HexCoord? commanderHex = snapshot?.CommanderUnit?.Position;
        foreach (HexTile tile in _tiles)
        {
            bool breachIncoming = snapshot is not null && snapshot.Forecast.UpcomingBreaches.Any(b => b.Position == tile.Coord);
            HexConsecration consecration = commanderConsecrationColor is { } color && commanderHex == tile.Coord
                ? new HexConsecration(color, 1.0f)
                : HexConsecration.None;
            tile.Show(HexTileLook.For(
                tile.Coord,
                highlighter.Classify(tile.Coord),
                hovered.HasValue && hovered.Value == tile.Coord,
                breachIncoming,
                consecration));
        }
    }
}
