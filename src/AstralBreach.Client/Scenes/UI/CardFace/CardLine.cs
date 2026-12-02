using Godot;

namespace AstralBreach.Client.Scenes.UI.CardFace;

/// <summary>A line of text on a card, in its ink.</summary>
/// <param name="Text">The words, or BBCode where the label shows BBCode.</param>
/// <param name="Ink">The color the words are written in.</param>
internal readonly record struct CardLine(string Text, Color Ink);
