using AstralBreach.Client.Scenes.Board.Camera;
using Godot;

namespace AstralBreach.Client.Scenes.Board.Scene;

/// <summary>The board's built 3D scene, rendered into its own viewport.</summary>
/// <param name="Viewport">The viewport the scene renders into, at its own resolution.</param>
/// <param name="Camera">The tilted battle camera.</param>
/// <param name="Backdrop">The lights, sky and monoliths around the board.</param>
/// <param name="Slabs">The hex slabs.</param>
/// <param name="StandeeLayer">Where the units' standees stand.</param>
/// <param name="VfxLayer">Where visual effects spawn.</param>
internal sealed record BoardScene(
    SubViewport Viewport,
    BoardCamera Camera,
    BoardBackdrop Backdrop,
    HexSlabs Slabs,
    Node3D StandeeLayer,
    Node3D VfxLayer);
