using AstralBreach.Domain.Primitives;

namespace AstralBreach.Client.Presentation;

/// <summary>
/// What a card's art is resolved from, as <see cref="ArtLibrary.ResolveCardArtwork"/> takes it: the card's type,
/// the unit it deploys, and the name and description an Order's art is keyed on.
/// </summary>
/// <param name="Type">The card's type.</param>
/// <param name="DeployUnit">The unit the card deploys, whose portrait is its art; null for a card that deploys none.</param>
/// <param name="Name">The name the art is keyed on; null when there is none.</param>
/// <param name="Description">The description the art is keyed on; null when there is none.</param>
/// <param name="StartingStage">The promotion stage whose portrait to show for a Unit card (defaults to Base).</param>
public sealed record CardArtSubject(
    CardType Type,
    UnitDefId? DeployUnit,
    string? Name,
    string? Description,
    PromotionStage StartingStage = PromotionStage.Base);
