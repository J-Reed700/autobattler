using Godot;

namespace AstralBreach.Client.Scenes.Board.Vfx;

/// <summary>
/// A shader effect's material: the effect's own shader when it loaded, else a plain additive glow in the effect's color
/// that fades out as the effect plays.
/// </summary>
internal sealed class VfxMaterial
{
    private readonly StandardMaterial3D? _fallback;
    private readonly Color _color;

    private VfxMaterial(Material material, ShaderMaterial? shader, StandardMaterial3D? fallback, Color color)
    {
        Material = material;
        Shader = shader;
        _fallback = fallback;
        _color = color;
    }

    public Material Material { get; }

    /// <summary>The shader material, or null when the effect fell back to the plain glow.</summary>
    public ShaderMaterial? Shader { get; }

    public static VfxMaterial Create(Shader? shader, Color color, int renderPriority)
    {
        if (shader is not null)
        {
            var shaderMat = new ShaderMaterial
            {
                Shader = shader,
                RenderPriority = renderPriority
            };
            return new VfxMaterial(shaderMat, shaderMat, null, color);
        }

        var fallbackMat = new StandardMaterial3D
        {
            ShadingMode = BaseMaterial3D.ShadingModeEnum.Unshaded,
            Transparency = BaseMaterial3D.TransparencyEnum.Alpha,
            BlendMode = BaseMaterial3D.BlendModeEnum.Add,
            CullMode = BaseMaterial3D.CullModeEnum.Disabled,
            EmissionEnabled = true,
            Emission = color,
            EmissionEnergyMultiplier = 1.8f,
            AlbedoColor = color,
            RenderPriority = renderPriority
        };
        return new VfxMaterial(fallbackMat, null, fallbackMat, color);
    }

    /// <summary>Shows the effect <paramref name="progress"/> of the way through, from 0 to 1.</summary>
    public void ShowProgress(float progress)
    {
        Shader?.SetShaderParameter("progress", progress);
        if (_fallback is not null)
        {
            float alpha = 1.0f - progress;
            _fallback.AlbedoColor = new Color(_color.R, _color.G, _color.B, alpha);
        }
    }
}
