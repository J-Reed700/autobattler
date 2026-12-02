using Godot;

namespace AstralBreach.Client.Scenes.UI.CardFace;

/// <summary>The golden pill of a card that costs Stars.</summary>
/// <param name="Text">The Star cost.</param>
/// <param name="Accent">The pill's border and text: gold, or red when the player lacks the Stars.</param>
/// <param name="Fill">The pill's fill, matching its accent.</param>
internal readonly record struct CardStarCost(string Text, Color Accent, Color Fill);
