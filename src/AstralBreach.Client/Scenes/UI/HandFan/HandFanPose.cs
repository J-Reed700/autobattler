using Godot;

namespace AstralBreach.Client.Scenes.UI.HandFan;

/// <summary>Where one card stands in the fan, which the card glides toward.</summary>
/// <param name="Position">The card's top-left corner, in the hand's own coordinates.</param>
/// <param name="Rotation">The card's tilt, in radians.</param>
/// <param name="ZIndex">How far forward the card draws: its place in the hand, or in front of them all when lifted.</param>
/// <param name="Scale">The scale the card's spring settles at.</param>
internal readonly record struct HandFanPose(Vector2 Position, float Rotation, int ZIndex, float Scale)
{
    /// <summary>The scale of a card neither hovered nor selected.</summary>
    public const float RestScale = 1.00f;
}
