using AstralBreach.Domain.Primitives;

namespace AstralBreach.Client.Scenes.UI.Market;

/// <summary>A deck card as the Chassis Purge's picker lists it.</summary>
/// <param name="RunCardId">The card's id in the run, which its button purges.</param>
/// <param name="Label">The button's label: the card's cost and title, its type and its enchantment.</param>
/// <param name="Tooltip">The card's description.</param>
/// <param name="Portrait">The unit whose portrait the button shows; null for a card that deploys none.</param>
internal sealed record PurgeDeckCardModel(RunCardId RunCardId, string Label, string Tooltip, UnitDefId? Portrait);
