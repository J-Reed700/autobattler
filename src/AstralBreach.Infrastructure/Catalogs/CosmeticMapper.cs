using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Infrastructure.Catalogs;

/// <summary>Maps cosmetics.json to the catalog's hero cosmetics.</summary>
internal static class CosmeticMapper
{
    private const string Section = nameof(IContentDefinitions.Cosmetics);

    public static Dictionary<CosmeticDefId, HeroCosmeticDefinition> Map(ContentLoad load) =>
        load.Entries<CosmeticDto>(Section)
            .Select(entry => ToDefinition(entry.Entry, entry.Fields))
            .ToDictionary(cosmetic => cosmetic.Id);

    private static HeroCosmeticDefinition ToDefinition(CosmeticDto cosmetic, EntryFields fields) => new(
        Id: new CosmeticDefId(cosmetic.Id),
        Name: fields.StatedText(nameof(cosmetic.Name), cosmetic.Name),
        Description: fields.StatedText(nameof(cosmetic.Description), cosmetic.Description),
        Slot: fields.Stated(nameof(cosmetic.Slot), cosmetic.Slot),
        Rarity: fields.Stated(nameof(cosmetic.Rarity), cosmetic.Rarity),
        Look: new CosmeticLook(
            VisualStyleKey: fields.StatedText(nameof(cosmetic.VisualStyleKey), cosmetic.VisualStyleKey),
            PrimaryColorHex: fields.StatedText(nameof(cosmetic.PrimaryColorHex), cosmetic.PrimaryColorHex),
            SecondaryColorHex: fields.StatedText(nameof(cosmetic.SecondaryColorHex), cosmetic.SecondaryColorHex)),
        SourceHint: fields.NonBlankText(nameof(cosmetic.SourceHint), cosmetic.SourceHint));

    private sealed class CosmeticDto : ContentEntry
    {
        public string? Name { get; init; }
        public string? Description { get; init; }
        public CosmeticSlot? Slot { get; init; }
        public CosmeticRarity? Rarity { get; init; }
        public string? VisualStyleKey { get; init; }
        public string? PrimaryColorHex { get; init; }
        public string? SecondaryColorHex { get; init; }
        public string? SourceHint { get; init; }
    }
}
