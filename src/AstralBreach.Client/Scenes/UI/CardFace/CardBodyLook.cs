namespace AstralBreach.Client.Scenes.UI.CardFace;

/// <summary>The card's body, under its header.</summary>
/// <param name="Name">The card's name, with its upgrade.</param>
/// <param name="Loadout">The gear and enchantment line, or null for a card with neither.</param>
/// <param name="Description">The description, as BBCode with its keywords linked.</param>
/// <param name="DescriptionSize">The font size the description is set in.</param>
internal sealed record CardBodyLook(string Name, CardLine? Loadout, CardLine Description, int DescriptionSize);
