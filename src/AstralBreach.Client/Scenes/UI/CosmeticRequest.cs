using AstralBreach.Application.Ports;
using AstralBreach.Application.Services;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Client.Scenes.UI;

/// <summary>
/// A screen's request to dress a commander, as the screens' equip event carries it: a slot and the cosmetic to put in
/// it, or no cosmetic to empty it. The cosmetic's definition decides its slot, so the slot the screen names is only a
/// cross-check.
/// </summary>
internal static class CosmeticRequest
{
    /// <exception cref="InvalidOperationException">
    /// The screen named a slot the cosmetic isn't made for, which is a bug in the screen.
    /// </exception>
    public static void Apply(MetaProgression meta, IContentCatalog catalog, CommanderDefId commanderId, CosmeticSlot slot, CosmeticDefId? cosmeticId)
    {
        if (cosmeticId is not { } wornId)
        {
            meta.ClearCosmetic(commanderId, slot);
            return;
        }

        CosmeticSlot madeFor = catalog.GetCosmetic(wornId).Slot;
        if (madeFor != slot)
        {
            throw new InvalidOperationException($"A screen asked to put {wornId} in the {slot} slot, but it is made for the {madeFor} slot.");
        }

        meta.EquipCosmetic(commanderId, wornId);
    }
}
