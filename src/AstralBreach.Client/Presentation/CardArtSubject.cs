using AstralBreach.Domain.Primitives;

namespace AstralBreach.Client.Presentation;

/// <summary>
/// What a card's art is resolved from, as <see cref="ArtLibrary.ResolveCardArtwork"/> takes it: the card's type,
/// the unit it deploys (for Unit and Banner cards), the diorama art kind (for Order and Augment cards), and the
/// promotion stage whose portrait to show for a deployed unit.
/// </summary>
/// <param name="Type">The card's type.</param>
/// <param name="DeployUnit">The unit the card deploys, whose portrait is its art; null for a card that deploys none.</param>
/// <param name="ArtKind">The diorama art kind for an Order or Augment card; null for a Unit or Banner card.</param>
/// <param name="StartingStage">The promotion stage whose portrait to show for a Unit card.</param>
public sealed record CardArtSubject(
    CardType Type,
    UnitDefId? DeployUnit,
    CardArtKind? ArtKind,
    PromotionStage StartingStage);
