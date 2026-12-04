using Godot;

namespace AstralBreach.Client.Scenes.Board.Vfx;

/// <summary>A shader effect's material: the effect's own shader, whose "progress" runs from 0 to 1 as the effect plays.</summary>
internal sealed class VfxMaterial
{
    private VfxMaterial(ShaderMaterial material)
    {
        Material = material;
    }

    public ShaderMaterial Material { get; }

    public static VfxMaterial Create(Shader shader, int renderPriority) =>
        new(new ShaderMaterial { Shader = shader, RenderPriority = renderPriority });

    /// <summary>Shows the effect <paramref name="progress"/> of the way through, from 0 to 1.</summary>
    public void ShowProgress(float progress) => Material.SetShaderParameter("progress", progress);
}
