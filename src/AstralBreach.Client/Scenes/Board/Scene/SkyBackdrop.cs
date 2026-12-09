using AstralBreach.Client.Presentation;
using AstralBreach.Client.Scenes.Board.Geometry;
using AstralBreach.Client.Scenes.Board.Lighting;
using AstralBreach.Domain.Primitives;
using Godot;

namespace AstralBreach.Client.Scenes.Board.Scene;

/// <summary>
/// The sky around the board: an abyssal void plane beneath the floating hex platform, drawn with the drifting astral
/// sky shader in the act's palette.
/// </summary>
internal sealed class SkyBackdrop
{
    private const float BaseWidth = 54.0f;
    private const float BaseHeight = 40.0f;

    private readonly PlaneMesh _voidMesh;

    private SkyBackdrop(ShaderMaterial voidMaterial, PlaneMesh voidMesh)
    {
        VoidMaterial = voidMaterial;
        _voidMesh = voidMesh;
    }

    private ShaderMaterial VoidMaterial { get; }

    public static SkyBackdrop AddTo(SubViewport viewport, BoardSpace space)
    {
        // Abyssal cosmic void plane beneath the floating hex platform
        var voidMesh = new PlaneMesh { Size = PlaneSizeFor(space) };
        SkyBackdrop sky = WithVoidMaterial(ClientShaders.AstralSky, voidMesh);
        viewport.AddChild(new MeshInstance3D
        {
            Name = "AbyssalVoidPlane",
            Mesh = voidMesh,
            MaterialOverride = sky.VoidMaterial,
            Position = new Vector3(0.0f, -1.6f, -1.0f)
        });

        return sky;
    }

    /// <summary>Scales the sky plane proportionally for arenas larger than 7x6 so distant edges stay covered.</summary>
    public void Reframe(BoardSpace space) => _voidMesh.Size = PlaneSizeFor(space);

    /// <summary>Paints the void in <paramref name="palette"/>.</summary>
    public void ShowPalette(SkyPalette palette)
    {
        VoidMaterial.SetShaderParameter("palette_indigo", palette.Indigo);
        VoidMaterial.SetShaderParameter("palette_violet", palette.Violet);
        VoidMaterial.SetShaderParameter("palette_cyan", palette.Cyan);
    }

    private static Vector2 PlaneSizeFor(BoardSpace space)
    {
        float colScale = (float)space.Board.Columns / BattlefieldLayouts.StandardColumns;
        float rowScale = (float)space.Board.Rows / BattlefieldLayouts.StandardRows;
        float scale = MathF.Max(1.0f, MathF.Max(colScale, rowScale));
        return new Vector2(BaseWidth * scale, BaseHeight * scale);
    }

    private static SkyBackdrop WithVoidMaterial(Shader skyShader, PlaneMesh voidMesh)
    {
        var skyMaterial = new ShaderMaterial { Shader = skyShader };
        skyMaterial.SetShaderParameter("drift_speed", 0.025f);
        skyMaterial.SetShaderParameter("nebula_intensity", 0.95f);
        skyMaterial.SetShaderParameter("star_density", 1.1f);
        skyMaterial.SetShaderParameter("uv_scale", 3.8f);
        return new SkyBackdrop(skyMaterial, voidMesh);
    }
}
