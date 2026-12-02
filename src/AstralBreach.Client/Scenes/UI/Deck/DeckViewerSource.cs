using AstralBreach.Application.Ports;
using AstralBreach.Application.Snapshots;

namespace AstralBreach.Client.Scenes.UI.Deck;

/// <summary>What the deck viewer was last asked to show.</summary>
/// <param name="Run">The run whose deck, armory and relics it shows.</param>
/// <param name="Catalog">The game's content.</param>
/// <param name="Cosmetics">The Hero cosmetics the player owns and wears.</param>
internal sealed record DeckViewerSource(RunSnapshot Run, IContentCatalog Catalog, HeroCosmeticsSnapshot Cosmetics);
