using AstralBreach.Application.Snapshots;
using AstralBreach.Client.Scenes.Board.Camera;
using Godot;

namespace AstralBreach.Client.Scenes.Board.Overlay;

/// <summary>One paint of the tactical overlay: what it draws onto, with what font, for which snapshot and moment.</summary>
/// <param name="Canvas">Where this paint draws.</param>
/// <param name="Font">The font every overlay label uses.</param>
/// <param name="Snapshot">The battle as the board shows it.</param>
/// <param name="Projection">Maps scene points to the overlay's pixels.</param>
/// <param name="AnimTime">How long the board has been shown, which pulses and dashes animate by.</param>
internal sealed record OverlayFrame(
    IBoardCanvas Canvas,
    Font Font,
    BattleSnapshot Snapshot,
    BoardProjection Projection,
    float AnimTime)
{
    public bool TryProject(Vector3 worldPos, out Vector2 screenPos) => Projection.TryProject(worldPos, out screenPos);
}
