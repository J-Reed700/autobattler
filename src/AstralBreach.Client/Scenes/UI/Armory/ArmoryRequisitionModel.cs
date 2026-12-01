using AstralBreach.Client.Presentation;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Client.Scenes.UI.Armory;

/// <summary>A schematic the armory offers to the deck, as its tile shows it.</summary>
/// <param name="Id">The card's id, which its DRAFT SCHEMATIC button claims.</param>
/// <param name="Face">The card's cost, badges, name and description.</param>
/// <param name="UpgradedBadge">The badge of a schematic offered upgraded, e.g. "+1 UPGRADED"; null when it isn't.</param>
/// <param name="Art">What the tile's art banner is resolved from.</param>
internal sealed record ArmoryRequisitionModel(CardDefId Id, ArmoryCardFaceModel Face, string? UpgradedBadge, CardArtSubject Art);
