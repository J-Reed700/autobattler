using AstralBreach.Client.Presentation;
using AstralBreach.Client.Scenes.Board.Standees.Cosmetics;
using Godot;

namespace AstralBreach.Client.Scenes.Board.Standees.Look;

/// <summary>The frame shader parameters painted onto a standee card, or <see cref="None"/> when unframed.</summary>
internal readonly record struct CardFramePaint(int StyleCode, Color Primary, Color Secondary, float SetResonance)
{
    public static CardFramePaint None { get; } = new(0, AstralPalette.Gold, AstralPalette.Gold, 0.0f);

    public static CardFramePaint Of(FrameCosmeticLook? frame, float setResonance) => frame is { } f
        ? new(f.StyleCode, f.Primary, f.Secondary, setResonance)
        : None;
}
