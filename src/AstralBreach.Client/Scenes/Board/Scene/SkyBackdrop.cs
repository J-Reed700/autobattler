using AstralBreach.Client.Presentation;
using AstralBreach.Client.Scenes.Board.Lighting;
using Godot;

namespace AstralBreach.Client.Scenes.Board.Scene;

/// <summary>
/// The sky around the board: an abyssal void plane beneath the floating hex platform, drawn with the drifting astral
/// sky shader in the act's palette.
/// </summary>
internal sealed class SkyBackdrop
{
    private SkyBackdrop(ShaderMaterial voidMaterial)
    {
        VoidMaterial = voidMaterial;
    }

    private ShaderMaterial VoidMaterial { get; }

    public static SkyBackdrop AddTo(SubViewport viewport)
    {
        // Abyssal cosmic void plane beneath the floating hex platform
        var voidMesh = new PlaneMesh { Size = new Vector2(54.0f, 40.0f) };
        SkyBackdrop sky = WithVoidMaterial(ClientShaders.AstralSky);
        viewport.AddChild(new MeshInstance3D
        {
            Name = "AbyssalVoidPlane",
            Mesh = voidMesh,
            MaterialOverride = sky.VoidMaterial,
            Position = new Vector3(0.0f, -1.6f, -1.0f)
        });

        return sky;
    }

    /// <summary>Paints the void in <paramref name="palette"/>.</summary>
    public void ShowPalette(SkyPalette palette)
    {
        VoidMaterial.SetShaderParameter("palette_indigo", palette.Indigo);
        VoidMaterial.SetShaderParameter("palette_violet", palette.Violet);
        VoidMaterial.SetShaderParameter("palette_cyan", palette.Cyan);
    }

    private static SkyBackdrop WithVoidMaterial(Shader skyShader)
    {
        var skyMaterial = new ShaderMaterial { Shader = skyShader };
        skyMaterial.SetShaderParameter("drift_speed", 0.025f);
        skyMaterial.SetShaderParameter("nebula_intensity", 0.95f);
        skyMaterial.SetShaderParameter("star_density", 1.1f);
        skyMaterial.SetShaderParameter("uv_scale", 3.8f);
        return new SkyBackdrop(skyMaterial);
    }
}
