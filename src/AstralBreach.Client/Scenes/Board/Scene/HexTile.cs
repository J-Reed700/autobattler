using AstralBreach.Client.Scenes.Board.Geometry;
using AstralBreach.Client.Scenes.Board.Highlight;
using AstralBreach.Domain.Primitives;
using Godot;

namespace AstralBreach.Client.Scenes.Board.Scene;

/// <summary>One hex's beveled slab, drawn with the hex tile shader or, without it, a plain metallic material.</summary>
internal sealed class HexTile
{
    private readonly ShaderMaterial? _shaderMat;
    private readonly StandardMaterial3D? _fallbackMat;

    private HexTile(HexCoord coord, ShaderMaterial? shaderMat, StandardMaterial3D? fallbackMat)
    {
        Coord = coord;
        _shaderMat = shaderMat;
        _fallbackMat = fallbackMat;
    }

    public HexCoord Coord { get; }

    public static HexTile AddTo(Node3D boardRoot, HexCoord coord, Mesh slabMesh, Shader? hexShader)
    {
        (int col, int row) = coord.ToOffset();
        ShaderMaterial? sm = null;
        StandardMaterial3D? fb = null;
        Material mat;
        if (hexShader is not null)
        {
            sm = new ShaderMaterial { Shader = hexShader };
            mat = sm;
        }
        else
        {
            fb = new StandardMaterial3D
            {
                Metallic = 0.35f,
                Roughness = 0.35f,
                EmissionEnabled = true
            };
            mat = fb;
        }

        boardRoot.AddChild(new MeshInstance3D
        {
            Name = $"Hex_{col}_{row}",
            Mesh = slabMesh,
            MaterialOverride = mat,
            Position = BoardGeometry.HexToWorld3D(coord)
        });
        return new HexTile(coord, sm, fb);
    }

    public void Show(HexTileLook look)
    {
        if (_shaderMat is not null)
        {
            _shaderMat.SetShaderParameter("base_color", look.BaseColor);
            _shaderMat.SetShaderParameter("edge_color", look.EdgeColor);
            _shaderMat.SetShaderParameter("highlight_color", look.HighlightColor);
            _shaderMat.SetShaderParameter("highlight_strength", look.HighlightStrength);
            _shaderMat.SetShaderParameter("hover_strength", look.HoverStrength);
            _shaderMat.SetShaderParameter("breach_strength", look.BreachStrength);
        }
        else if (_fallbackMat is not null)
        {
            _fallbackMat.AlbedoColor = look.FallbackAlbedo;
            _fallbackMat.Emission = look.FallbackEmission;
        }
    }
}
