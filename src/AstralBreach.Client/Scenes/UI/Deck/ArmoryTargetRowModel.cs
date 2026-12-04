using AstralBreach.Domain.Primitives;

namespace AstralBreach.Client.Scenes.UI.Deck;

/// <summary>A card that can carry gear, as a row on the armory tab.</summary>
/// <param name="Type">The card's type, which colors the row's strip.</param>
/// <param name="Name">The card's name, with its upgrade level.</param>
/// <param name="Gear">The card's gear slots.</param>
internal sealed record ArmoryTargetRowModel(CardType Type, string Name, CardGearModel Gear);
