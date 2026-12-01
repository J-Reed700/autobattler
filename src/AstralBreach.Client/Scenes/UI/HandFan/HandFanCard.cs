namespace AstralBreach.Client.Scenes.UI.HandFan;

/// <summary>What the fan needs to know of one card in the hand.</summary>
/// <param name="IsSelected">Whether the card is the one the player picked to play.</param>
/// <param name="IsHovered">Whether the pointer rests on the card.</param>
internal readonly record struct HandFanCard(bool IsSelected, bool IsHovered);
