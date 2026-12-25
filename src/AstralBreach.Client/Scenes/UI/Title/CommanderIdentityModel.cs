using AstralBreach.Client.Presentation;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Client.Scenes.UI.Title;

/// <summary>Who a commander's card says the commander is.</summary>
/// <param name="Unit">The unit the commander fights as, whose portrait the card shows.</param>
/// <param name="FactionTag">The commander's faction, which colors the card and names the faction above the name.</param>
/// <param name="Name">The commander's name.</param>
/// <param name="Title">The title under the commander's name.</param>
/// <param name="Cosmetics">The commander's equipped cosmetics for portrait framing.</param>
internal sealed record CommanderIdentityModel(
    UnitDefId Unit,
    FactionTag FactionTag,
    string Name,
    string Title,
    CommanderCosmeticLook Cosmetics);
