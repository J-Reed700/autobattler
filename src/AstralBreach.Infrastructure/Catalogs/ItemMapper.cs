using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Infrastructure.Catalogs;

/// <summary>Maps items.json to the catalog's items.</summary>
internal static class ItemMapper
{
    private const string Section = nameof(IContentDefinitions.Items);

    public static Dictionary<ItemDefId, ItemDefinition> Map(ContentLoad load) =>
        load.Entries<ItemDto>(Section)
            .Select(entry => ToDefinition(entry.Entry, entry.Fields))
            .ToDictionary(item => item.Id);

    private static ItemDefinition ToDefinition(ItemDto item, EntryFields fields) => new(
        Id: new ItemDefId(item.Id),
        Name: fields.StatedText(nameof(item.Name), item.Name),
        Description: fields.StatedText(nameof(item.Description), item.Description),
        Rarity: fields.Stated(nameof(item.Rarity), item.Rarity),
        BonusMaxHp: item.BonusMaxHp,
        BonusAttack: item.BonusAttack,
        BonusFlux: item.BonusFlux,
        BonusArmor: item.BonusArmor,
        BonusHaste: item.BonusHaste,
        BonusCritChance: item.BonusCritChance,
        BonusLeech: item.BonusLeech,
        BonusManaRegen: item.BonusManaRegen,
        StartingShield: item.StartingShield,
        StartingManaPercent: item.StartingManaPercent,
        ThornsDamage: item.ThornsDamage,
        ExecuteThresholdPercent: item.ExecuteThresholdPercent,
        GrantedAugmentId: fields.OptionalId(nameof(item.GrantedAugmentId), item.GrantedAugmentId, id => new AugmentDefId(id)));

    private sealed class ItemDto : ContentEntry
    {
        public string? Name { get; init; }
        public string? Description { get; init; }
        public ItemRarity? Rarity { get; init; }
        public int BonusMaxHp { get; init; }
        public int BonusAttack { get; init; }
        public int BonusFlux { get; init; }
        public int BonusArmor { get; init; }
        public double BonusHaste { get; init; }
        public double BonusCritChance { get; init; }
        public double BonusLeech { get; init; }
        public double BonusManaRegen { get; init; }
        public int StartingShield { get; init; }
        public double StartingManaPercent { get; init; }
        public int ThornsDamage { get; init; }
        public double ExecuteThresholdPercent { get; init; }
        public string? GrantedAugmentId { get; init; }
    }
}
