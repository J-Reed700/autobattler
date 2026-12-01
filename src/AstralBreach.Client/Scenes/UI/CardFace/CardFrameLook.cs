using Godot;

namespace AstralBreach.Client.Scenes.UI.CardFace;

/// <summary>The card's frame: its shell, the strip along its top, its body behind the art and its overall tint.</summary>
/// <param name="TypeColor">The color of the card's type, or of its augment's slot category.</param>
/// <param name="IsAffordable">Whether the player can pay for the card now.</param>
/// <param name="IsHero">Whether the card is a hero's: a legendary hero or a heroic card.</param>
/// <param name="Strip">The strip's color: the type color, darkened when the card can't be paid for.</param>
/// <param name="Body">The body's color behind the art.</param>
/// <param name="Modulate">The tint over the whole card: greyed when it can't be paid for.</param>
internal sealed record CardFrameLook(Color TypeColor, bool IsAffordable, bool IsHero, Color Strip, Color Body, Color Modulate);
