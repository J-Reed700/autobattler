using AstralBreach.Domain.Content;
using AstralBreach.Domain.Content.Stats;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Infrastructure.Catalogs;

/// <summary>Maps enchantments.json to the catalog's card enchantments.</summary>
internal static class EnchantmentMapper
{
    private const string Section = nameof(IContentDefinitions.Enchantments);

    public static Dictionary<EnchantmentDefId, CardEnchantmentDefinition> Map(ContentLoad load) =>
        load.Entries<EnchantmentDto>(Section)
            .Select(entry => ToDefinition(entry.Entry, entry.Fields))
            .ToDictionary(enchantment => enchantment.Id);

    private static CardEnchantmentDefinition ToDefinition(EnchantmentDto enchantment, EntryFields fields) => new(
        Id: new EnchantmentDefId(enchantment.Id),
        Name: fields.NonBlankText(nameof(enchantment.Name), enchantment.Name),
        Description: fields.NonBlankText(nameof(enchantment.Description), enchantment.Description),
        StatBonuses: new StatModifier
        {
            MaxHp = enchantment.BonusMaxHp,
            Attack = enchantment.BonusAttack,
            Flux = enchantment.BonusFlux,
            Armor = enchantment.BonusArmor,
            Haste = enchantment.BonusHaste,
            Leech = enchantment.BonusLeech
        },
        Opening: new LoadoutOpening(
            StartingShield: enchantment.StartingShield,
            GrantedAugmentId: fields.OptionalId(nameof(enchantment.GrantedAugmentId), enchantment.GrantedAugmentId, id => new AugmentDefId(id))));

    private sealed class EnchantmentDto : ContentEntry
    {
        public string? Name { get; init; }
        public string? Description { get; init; }
        public int BonusMaxHp { get; init; }
        public int BonusAttack { get; init; }
        public int BonusFlux { get; init; }
        public int BonusArmor { get; init; }
        public double BonusHaste { get; init; }
        public double BonusLeech { get; init; }
        public int StartingShield { get; init; }
        public string? GrantedAugmentId { get; init; }
    }
}
