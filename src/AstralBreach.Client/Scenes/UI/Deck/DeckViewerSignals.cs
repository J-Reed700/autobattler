using AstralBreach.Domain.Primitives;

namespace AstralBreach.Client.Scenes.UI.Deck;

/// <summary>What the deck viewer tells its screen, as the screen's public events do.</summary>
/// <param name="Close">The player pressed CLOSE.</param>
/// <param name="EquipOnCard">The player equipped the armed module on the deck card with this run card id.</param>
/// <param name="UnequipFromCard">The player unequipped the item from the deck card with this run card id.</param>
/// <param name="EquipOnCommander">The player equipped the armed module on the commander.</param>
/// <param name="UnequipFromCommander">The player unequipped the item from the commander.</param>
/// <param name="DressCommander">The player dressed the commander's slot in the cosmetic, or (with null) emptied it.</param>
internal sealed record DeckViewerSignals(
    Action Close,
    Action<RunCardId, ItemDefId> EquipOnCard,
    Action<RunCardId, ItemDefId> UnequipFromCard,
    Action<ItemDefId> EquipOnCommander,
    Action<ItemDefId> UnequipFromCommander,
    Action<CommanderDefId, CosmeticSlot, CosmeticDefId?> DressCommander);
