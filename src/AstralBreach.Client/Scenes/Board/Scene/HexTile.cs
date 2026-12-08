using AstralBreach.Client.Scenes.Board.Geometry;
using AstralBreach.Client.Scenes.Board.Highlight;
using AstralBreach.Domain.Primitives;
using Godot;

namespace AstralBreach.Client.Scenes.Board.Scene;

/// <summary>One hex's beveled slab, drawn with the hex tile shader.</summary>
internal sealed class HexTile
{
    private readonly ShaderMaterial _shaderMat;

    private HexTile(HexCoord coord, ShaderMaterial shaderMat)
    {
        Coord = coord;
        _shaderMat = shaderMat;
    }

    public HexCoord Coord { get; }

    public static HexTile AddTo(Node3D boardRoot, HexCoord coord, Mesh slabMesh, Shader hexShader, BoardSpace space)
    {
        (int col, int row) = coord.ToOffset();
        var material = new ShaderMaterial { Shader = hexShader };

        boardRoot.AddChild(new MeshInstance3D
        {
            Name = $"Hex_{col}_{row}",
            Mesh = slabMesh,
            MaterialOverride = material,
            Position = space.HexToWorld3D(coord)
        });
        return new HexTile(coord, material);
    }

    public void Show(HexTileLook look)
    {
        _shaderMat.SetShaderParameter("base_color", look.BaseColor);
        _shaderMat.SetShaderParameter("edge_color", look.EdgeColor);
        _shaderMat.SetShaderParameter("highlight_color", look.HighlightColor);
        _shaderMat.SetShaderParameter("highlight_strength", look.HighlightStrength);
        _shaderMat.SetShaderParameter("hover_strength", look.HoverStrength);
        _shaderMat.SetShaderParameter("breach_strength", look.BreachStrength);
        _shaderMat.SetShaderParameter("commander_consecrate_color", look.Consecration.Color);
        _shaderMat.SetShaderParameter("commander_consecrate_strength", look.Consecration.Strength);
    }
}
