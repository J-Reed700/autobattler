using Godot;

namespace AstralBreach.Client.Scenes.UI.CardFace;

/// <summary>The card's Energy gem.</summary>
/// <param name="Text">The Energy cost.</param>
/// <param name="MinimumSize">The gem's size: wider for a cost of more than one character.</param>
/// <param name="FontSize">The cost's font size: smaller for a cost of more than one character.</param>
/// <param name="Ink">The cost's color: red when the player lacks the Energy.</param>
/// <param name="HasEnoughEnergy">Whether the player has the Energy, which picks the gem's own look.</param>
internal readonly record struct CardCostGem(string Text, Vector2 MinimumSize, int FontSize, Color Ink, bool HasEnoughEnergy);
