using AstralBreach.Client.Presentation;

namespace AstralBreach.Client.Scenes.UI.Market;

/// <summary>A schematic offer's art, name and description.</summary>
/// <param name="Art">What the offer's art banner is resolved from.</param>
/// <param name="Name">The card's name with its upgrade level, e.g. "Mana Relay +1".</param>
/// <param name="Upgraded">Whether the offer comes upgraded, which colors its name.</param>
/// <param name="Description">The card's description, with its glossary terms.</param>
internal sealed record MarketCardFaceModel(CardArtSubject Art, string Name, bool Upgraded, string Description);
