using AstralBreach.Domain.Primitives;

namespace AstralBreach.Client.Scenes.UI.Title;

/// <summary>Who a commander's card says the commander is.</summary>
/// <param name="Unit">The unit the commander fights as, whose portrait the card shows.</param>
/// <param name="Initials">What the portrait's frame shows when the unit has no portrait, e.g. "V".</param>
/// <param name="FactionTag">The commander's faction, which colors the card and names the faction above the name.</param>
/// <param name="Name">The commander's name.</param>
/// <param name="Title">The title under the commander's name.</param>
internal sealed record CommanderIdentityModel(UnitDefId Unit, string Initials, string FactionTag, string Name, string Title);
