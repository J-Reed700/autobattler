using AstralBreach.Client.Presentation;
using Godot;

namespace AstralBreach.Client.Scenes.Board.Highlight;

/// <summary>The subtle cosmetic consecration glow beneath the player commander's hex, or <see cref="None"/>.</summary>
internal readonly record struct HexConsecration(Color Color, float Strength)
{
    public static HexConsecration None { get; } = new(AstralPalette.PlayerAccent, 0.0f);
}
