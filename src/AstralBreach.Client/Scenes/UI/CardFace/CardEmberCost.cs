using Godot;

namespace AstralBreach.Client.Scenes.UI.CardFace;

/// <summary>The golden pill of a card that costs Embers.</summary>
/// <param name="Text">The Ember cost.</param>
/// <param name="Accent">The pill's border and text: gold, or red when the player lacks the Embers.</param>
/// <param name="Fill">The pill's fill, matching its accent.</param>
internal readonly record struct CardEmberCost(string Text, Color Accent, Color Fill);
