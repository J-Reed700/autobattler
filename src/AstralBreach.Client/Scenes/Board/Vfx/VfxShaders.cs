using AstralBreach.Client.Presentation;
using Godot;

namespace AstralBreach.Client.Scenes.Board.Vfx;

/// <summary>
/// The shaders strike effects draw with, loaded when the board is built. A shader that fails to load stays missing,
/// since <see cref="ArtRegistry"/> remembers the failure, and its effects fall back to a plain glow.
/// </summary>
internal sealed class VfxShaders
{
    private const string SlashArcPath = "res://Shaders/vfx_slash_arc.gdshader";
    private const string EnergyBeamPath = "res://Shaders/vfx_energy_beam.gdshader";
    private const string ImpactBurstPath = "res://Shaders/vfx_impact_burst.gdshader";

    public Shader? SlashArc { get; } = ArtRegistry.LoadShaderSafe(SlashArcPath);

    /// <summary>The ribbon shader both beams and bolts draw with.</summary>
    public Shader? EnergyBeam { get; } = ArtRegistry.LoadShaderSafe(EnergyBeamPath);

    public Shader? ImpactBurst { get; } = ArtRegistry.LoadShaderSafe(ImpactBurstPath);
}
