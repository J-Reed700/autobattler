using AstralBreach.Client.Presentation;
using AstralBreach.Client.Scenes.Board.Lighting;
using Godot;

namespace AstralBreach.Client.Scenes.Board.Scene;

/// <summary>
/// The sky around the board: an abyssal void plane beneath the floating hex platform, drawn with the drifting astral
/// sky shader in the act's palette, and a softly tinted breach horizon in the distance when its art is present.
/// </summary>
internal sealed class SkyBackdrop
{
    private const string AstralSkyShaderPath = "res://Shaders/astral_sky.gdshader";

    private readonly Action<SkyPalette> _paint;

    private SkyBackdrop(Material voidMaterial, Action<SkyPalette> paint)
    {
        VoidMaterial = voidMaterial;
        _paint = paint;
    }

    private Material VoidMaterial { get; }

    public static SkyBackdrop AddTo(SubViewport viewport)
    {
        // Abyssal cosmic void plane beneath the floating hex platform
        var voidMesh = new PlaneMesh { Size = new Vector2(54.0f, 40.0f) };
        SkyBackdrop sky = WithVoidMaterial(ArtRegistry.LoadShaderSafe(AstralSkyShaderPath));
        viewport.AddChild(new MeshInstance3D
        {
            Name = "AbyssalVoidPlane",
            Mesh = voidMesh,
            MaterialOverride = sky.VoidMaterial,
            Position = new Vector3(0.0f, -1.6f, -1.0f)
        });

        AddHorizon(viewport);
        return sky;
    }

    /// <summary>Paints the void in <paramref name="palette"/>; without the sky shader, a flat fill of its indigo.</summary>
    public void ShowPalette(SkyPalette palette) => _paint(palette);

    private static SkyBackdrop WithVoidMaterial(Shader? skyShader)
    {
        if (skyShader is not null)
        {
            var skyMaterial = new ShaderMaterial { Shader = skyShader };
            skyMaterial.SetShaderParameter("drift_speed", 0.025f);
            skyMaterial.SetShaderParameter("nebula_intensity", 0.95f);
            skyMaterial.SetShaderParameter("star_density", 1.1f);
            skyMaterial.SetShaderParameter("uv_scale", 3.8f);
            return new SkyBackdrop(skyMaterial, palette => PaintSky(skyMaterial, palette));
        }

        var fallbackMaterial = new StandardMaterial3D
        {
            ShadingMode = BaseMaterial3D.ShadingModeEnum.Unshaded,
            AlbedoColor = BoardPalette.VoidPlaneFallback
        };
        return new SkyBackdrop(fallbackMaterial, palette => PaintFlat(fallbackMaterial, palette));
    }

    private static void PaintSky(ShaderMaterial sky, SkyPalette palette)
    {
        sky.SetShaderParameter("palette_indigo", palette.Indigo);
        sky.SetShaderParameter("palette_violet", palette.Violet);
        sky.SetShaderParameter("palette_cyan", palette.Cyan);
    }

    private static void PaintFlat(StandardMaterial3D flat, SkyPalette palette) =>
        flat.AlbedoColor = new Color(palette.Indigo.X, palette.Indigo.Y, palette.Indigo.Z, 1.0f);

    // Distant softly tinted astral breach horizon backdrop
    private static void AddHorizon(SubViewport viewport)
    {
        Texture2D? backdropTex = ArtRegistry.GetBackdrop("bg_astral_breach");
        if (backdropTex is null)
        {
            return;
        }

        var bgMat = new StandardMaterial3D
        {
            ShadingMode = BaseMaterial3D.ShadingModeEnum.Unshaded,
            Transparency = BaseMaterial3D.TransparencyEnum.Alpha,
            AlbedoTexture = backdropTex,
            AlbedoColor = BoardPalette.HorizonTint,
            CullMode = BaseMaterial3D.CullModeEnum.Disabled
        };
        viewport.AddChild(new MeshInstance3D
        {
            Name = "AstralHorizonBackdrop",
            Mesh = new QuadMesh { Size = new Vector2(36.0f, 19.0f) },
            MaterialOverride = bgMat,
            Position = new Vector3(0.0f, 1.4f, -11.5f),
            RotationDegrees = new Vector3(-18.0f, 0.0f, 0.0f)
        });
    }
}
