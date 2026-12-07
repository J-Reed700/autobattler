using AstralBreach.Client.Presentation;
using AstralBreach.Domain.Content;

namespace AstralBreach.Client.Scenes.UI.Parts;

/// <summary>Words and styles a cosmetic's card, the one the deck viewer's and the title's wardrobes both show.</summary>
internal static class CosmeticCardMapper
{
    /// <summary>The card of <paramref name="cosmetic"/>, which stands at <paramref name="wear"/> on its shelf.</summary>
    public static CosmeticCardModel For(HeroCosmeticDefinition cosmetic, WardrobeWear wear, bool isNew = false)
    {
        ArgumentNullException.ThrowIfNull(cosmetic);
        return new CosmeticCardModel(
            cosmetic.Id,
            WardrobeShelf.Request(cosmetic, wear),
            new CosmeticCardLook(
                cosmetic.Slot,
                cosmetic.Look.Style,
                CosmeticColor.Primary(cosmetic),
                CosmeticColor.Secondary(cosmetic),
                cosmetic.Rarity,
                cosmetic.Acquisition.SetId),
            new CosmeticCardCopy(
                $"{cosmetic.Name} · {BadgeText.For(cosmetic.Rarity)}",
                CosmeticText.SetNameCaps(cosmetic.Acquisition.SetId),
                wear == WardrobeWear.Locked ? CosmeticText.LockedDescription(cosmetic.Acquisition.Unlock) : cosmetic.Description),
            wear,
            isNew);
    }
}
