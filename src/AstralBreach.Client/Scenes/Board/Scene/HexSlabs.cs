using System.Collections.Immutable;
using AstralBreach.Application.Snapshots;
using AstralBreach.Client.Presentation;
using AstralBreach.Client.Scenes.Board.Geometry;
using AstralBreach.Client.Scenes.Board.Highlight;
using AstralBreach.Domain.Primitives;
using Godot;

namespace AstralBreach.Client.Scenes.Board.Scene;

/// <summary>The board's hex slabs, one per hex, sharing one beveled prism mesh and rebuilt if the battle's layout changes.</summary>
internal sealed class HexSlabs
{
    private readonly Node3D _boardRoot;
    private readonly Mesh _slabMesh;
    private readonly Shader _hexShader;
    private BoardSpace _space;
    private ImmutableArray<HexTile> _tiles;

    private HexSlabs(Node3D boardRoot, Mesh slabMesh, Shader hexShader, BoardSpace space, ImmutableArray<HexTile> tiles)
    {
        _boardRoot = boardRoot;
        _slabMesh = slabMesh;
        _hexShader = hexShader;
        _space = space;
        _tiles = tiles;
    }

    public static HexSlabs AddTo(SubViewport viewport, BoardSpace space)
    {
        var boardRoot = new Node3D { Name = "HexBoardSlabs" };
        viewport.AddChild(boardRoot);

        var slabMesh = new ArrayMesh();
        slabMesh.AddSurfaceFromArrays(Mesh.PrimitiveType.Triangles, MeshArrays());
        Shader hexShader = ClientShaders.HexTile;
        ImmutableArray<HexTile> tiles = BuildTiles(boardRoot, slabMesh, hexShader, space);
        return new HexSlabs(boardRoot, slabMesh, hexShader, space, tiles);
    }

    /// <summary>Replaces the slab meshes to match <paramref name="space"/>'s layout (for example, 9x7 Colossal arenas).</summary>
    public void Rebuild(BoardSpace space)
    {
        ArgumentNullException.ThrowIfNull(space);
        foreach (Node child in _boardRoot.GetChildren())
        {
            _boardRoot.RemoveChild(child);
            child.QueueFree();
        }

        _space = space;
        _tiles = BuildTiles(_boardRoot, _slabMesh, _hexShader, space);
    }

    private static ImmutableArray<HexTile> BuildTiles(Node3D boardRoot, Mesh slabMesh, Shader hexShader, BoardSpace space) =>
        [.. space.Board.Hexes.Select(coord => HexTile.AddTo(boardRoot, coord, slabMesh, hexShader, space))];

    private static Godot.Collections.Array MeshArrays() =>
        BeveledHexPrism.Arrays(BoardGeometry.SlabOuterRadius, BoardGeometry.SlabTopRadius, BoardGeometry.SlabHeight);

    /// <summary>
    /// Lights each slab for <paramref name="highlighter"/>'s selection, the hovered hex (or the whole colossal footprint),
    /// the breaches due, and the commander's consecration.
    /// </summary>
    public void Show(HexHighlighter highlighter, HexCoord? hovered, BattleSnapshot? snapshot, Color? commanderConsecrationColor)
    {
        UnitSnapshot? hoveredColossal = hovered.HasValue && snapshot is not null
            ? snapshot.Battlefield.UnitAt(hovered.Value) is { } u && UnitFootprints.IsMultiHex(u.Footprint) ? u : null
            : null;
        HashSet<HexCoord>? colossalHexes = CollectColossalHexes(snapshot);
        HexCoord? commanderHex = snapshot?.CommanderUnit?.Position;

        foreach (HexTile tile in _tiles)
        {
            bool breachIncoming = snapshot is not null && snapshot.Forecast.UpcomingBreaches.Any(b => b.Position == tile.Coord);
            bool isHovered = (hovered.HasValue && hovered.Value == tile.Coord)
                || (hoveredColossal is not null && hoveredColossal.OccupiedHexes.Contains(tile.Coord));
            bool colossalOccupied = colossalHexes is not null && colossalHexes.Contains(tile.Coord);
            HexConsecration consecration = commanderConsecrationColor is { } color && commanderHex == tile.Coord
                ? new HexConsecration(color, 1.0f)
                : HexConsecration.None;
            tile.Show(HexTileLook.For(
                _space.Board,
                tile.Coord,
                highlighter.Classify(tile.Coord),
                isHovered,
                breachIncoming,
                colossalOccupied,
                consecration));
        }
    }

    private static HashSet<HexCoord>? CollectColossalHexes(BattleSnapshot? snapshot)
    {
        if (snapshot is null)
        {
            return null;
        }

        HashSet<HexCoord>? hexes = null;
        foreach (UnitSnapshot unit in snapshot.Battlefield.Units)
        {
            if (!UnitFootprints.IsMultiHex(unit.Footprint))
            {
                continue;
            }

            hexes ??= [];
            foreach (HexCoord hex in unit.OccupiedHexes)
            {
                hexes.Add(hex);
            }
        }

        return hexes;
    }
}
