using AstralBreach.Client.Presentation;
using AstralBreach.Domain.Content;

namespace AstralBreach.Client.Scenes.UI.Parts;

/// <summary>Words a cosmetic's card, the one the deck viewer's and the title's wardrobes both show.</summary>
internal static class CosmeticCardMapper
{
    /// <summary>The card of <paramref name="cosmetic"/>, which stands at <paramref name="wear"/> on its shelf.</summary>
    public static CosmeticCardModel For(HeroCosmeticDefinition cosmetic, WardrobeWear wear)
    {
        ArgumentNullException.ThrowIfNull(cosmetic);
        return new CosmeticCardModel(
            cosmetic.Slot,
            WardrobeShelf.Request(cosmetic, wear),
            cosmetic.Look.PrimaryColorHex,
            cosmetic.Rarity,
            $"{cosmetic.Name} · {BadgeText.For(cosmetic.Rarity)}",
            wear == WardrobeWear.Locked ? $"LOCKED — {cosmetic.SourceHint}" : cosmetic.Description,
            wear);
    }
}
