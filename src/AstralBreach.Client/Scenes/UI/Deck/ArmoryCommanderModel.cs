using AstralBreach.Domain.Primitives;

namespace AstralBreach.Client.Scenes.UI.Deck;

/// <summary>The commander's panel on the armory tab.</summary>
/// <param name="Portrait">The commander's unit, whose portrait the panel shows where the art has one.</param>
/// <param name="Initial">The commander's initial, shown instead where the art has no portrait.</param>
/// <param name="Name">The commander's name and title.</param>
/// <param name="Slots">The commander's slots, with how many are taken out of how many.</param>
/// <param name="Mounted">The items the commander carries, in the order they were equipped.</param>
/// <param name="Offer">The armed module, offered to the commander; null when none is armed or the slots are full.</param>
internal sealed record ArmoryCommanderModel(
    UnitDefId Portrait,
    string Initial,
    string Name,
    string Slots,
    IReadOnlyList<MountedModuleModel> Mounted,
    MountOfferModel? Offer);
