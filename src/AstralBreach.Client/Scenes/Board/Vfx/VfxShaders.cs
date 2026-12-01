using AstralBreach.Client.Presentation;
using Godot;

namespace AstralBreach.Client.Scenes.Board.Vfx;

/// <summary>
/// The shaders strike effects draw with, loaded when the board is built. A shader that fails to load stays missing,
/// since <see cref="ClientShaders"/> remembers the failure, and its effects fall back to a plain glow.
/// </summary>
internal sealed class VfxShaders
{
    public Shader? SlashArc { get; } = ClientShaders.VfxSlashArc;

    /// <summary>The ribbon shader both beams and bolts draw with.</summary>
    public Shader? EnergyBeam { get; } = ClientShaders.VfxEnergyBeam;

    public Shader? ImpactBurst { get; } = ClientShaders.VfxImpactBurst;
}
