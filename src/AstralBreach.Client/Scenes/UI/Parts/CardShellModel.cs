using Godot;

namespace AstralBreach.Client.Scenes.UI.Parts;

/// <summary>How an offer's or a card's shell is drawn.</summary>
/// <param name="Accent">The color of the strip over the shell's content.</param>
/// <param name="MinSize">The least size of the shell.</param>
/// <param name="Width">How the shell sits in its row.</param>
/// <param name="Padding">How far the content stands from the shell's edge.</param>
/// <param name="State">Whether the shell holds something to take.</param>
internal sealed record CardShellModel(
    Color Accent,
    Vector2 MinSize,
    CardShellWidth Width,
    CardShellPadding Padding,
    CardShellState State);
