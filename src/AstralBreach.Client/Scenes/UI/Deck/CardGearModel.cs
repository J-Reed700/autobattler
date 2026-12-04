using AstralBreach.Domain.Primitives;

namespace AstralBreach.Client.Scenes.UI.Deck;

/// <summary>A deck card's gear slots, as its tile on the deck tab and its row on the armory tab show them.</summary>
/// <param name="RunCardId">The card's id in the run, which its equip and unequip buttons name.</param>
/// <param name="Header">The slots' heading, with how many are taken out of how many.</param>
/// <param name="Mounted">The items the card carries, in the order they were equipped.</param>
/// <param name="Offer">The armed module, offered to the card; null when none is armed or the card's slots are full.</param>
internal sealed record CardGearModel(RunCardId RunCardId, string Header, IReadOnlyList<MountedModuleModel> Mounted, MountOfferModel? Offer);
