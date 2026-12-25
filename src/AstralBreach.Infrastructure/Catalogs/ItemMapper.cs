using AstralBreach.Domain.Content;
using AstralBreach.Domain.Content.Stats;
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
        Name: fields.NonBlankText(nameof(item.Name), item.Name),
        Description: fields.NonBlankText(nameof(item.Description), item.Description),
        Rarity: fields.Stated(nameof(item.Rarity), item.Rarity),
        StatBonuses: new StatModifier
        {
            MaxHp = item.BonusMaxHp,
            Attack = item.BonusAttack,
            Flux = item.BonusFlux,
            Armor = item.BonusArmor,
            Haste = item.BonusHaste,
            CritChance = item.BonusCritChance,
            Leech = item.BonusLeech,
            ManaRegen = item.BonusManaRegen
        },
        Opening: new LoadoutOpening(
            StartingShield: item.StartingShield,
            StartingManaPercent: item.StartingManaPercent,
            GrantedAugmentId: fields.OptionalId(nameof(item.GrantedAugmentId), item.GrantedAugmentId, id => new AugmentDefId(id))),
        Passives: new ItemPassives(ThornsDamage: item.ThornsDamage, ExecuteThresholdPercent: item.ExecuteThresholdPercent))
    {
        ArtKind = fields.Stated(nameof(item.ArtKind), item.ArtKind)
    };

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
        public CardArtKind? ArtKind { get; init; }
    }
}
