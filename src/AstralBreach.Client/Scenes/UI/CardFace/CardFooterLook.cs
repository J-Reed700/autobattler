namespace AstralBreach.Client.Scenes.UI.CardFace;

/// <summary>The card's footer row.</summary>
/// <param name="Cue">The cue saying what playing the card does, or why it can't be played.</param>
/// <param name="EmbersGranted">The Embers the card grants, or null for a card that grants none.</param>
internal sealed record CardFooterLook(CardLine Cue, string? EmbersGranted);
