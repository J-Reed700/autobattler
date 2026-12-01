using Godot;

namespace AstralBreach.Client.Scenes.UI.CardFace;

/// <summary>The parts a card widget shows its look on, built once it enters the tree.</summary>
/// <param name="TopStrip">The 2px category strip along the card's top.</param>
/// <param name="Header">The header row.</param>
/// <param name="Body">The body under the header.</param>
/// <param name="Footer">The footer row.</param>
internal sealed record CardFaceParts(ColorRect TopStrip, CardHeaderRow Header, CardBodyStack Body, CardFooterRow Footer);
