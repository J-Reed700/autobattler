using AstralBreach.Application.Ports;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.BalanceRunner.Tests.Support;

/// <summary>
/// A catalog wrapping <see cref="IContentCatalog"/> that drops listed content ids and optionally adds or replaces
/// commanders and cards. Dropped ids vanish from every dictionary as well as lookups, so code that filters on
/// <c>ContainsKey</c> cannot still see them.
/// </summary>
internal sealed class ModifiedCatalog : IContentCatalog
{
    public ModifiedCatalog(IContentCatalog inner, params string[] missingIds)
        : this(inner, missingIds, replacedCommanders: [], replacedCards: [])
    {
    }

    public ModifiedCatalog(IContentCatalog inner, IReadOnlyCollection<string> missingIds, IReadOnlyCollection<CommanderDefinition> replacedCommanders)
        : this(inner, missingIds, replacedCommanders, replacedCards: [])
    {
    }

    public ModifiedCatalog(
        IContentCatalog inner,
        IReadOnlyCollection<string> missingIds,
        IReadOnlyCollection<CommanderDefinition> replacedCommanders,
        IReadOnlyCollection<CardDefinition> replacedCards)
    {
        Augments = Drop(inner.Augments, missingIds, id => id.Value);
        Units = Drop(inner.Units, missingIds, id => id.Value);
        Dictionary<CardDefId, CardDefinition> cards = Drop(inner.Cards, missingIds, id => id.Value);
        foreach (CardDefinition replacement in replacedCards)
        {
            cards[replacement.Id] = replacement;
        }

        Cards = cards;
        Relics = Drop(inner.Relics, missingIds, id => id.Value);
        Encounters = Drop(inner.Encounters, missingIds, id => id.Value);
        Enchantments = Drop(inner.Enchantments, missingIds, id => id.Value);
        AnomalyEvents = Drop(inner.AnomalyEvents, missingIds, id => id.Value);
        Items = Drop(inner.Items, missingIds, id => id.Value);
        Cosmetics = Drop(inner.Cosmetics, missingIds, id => id.Value);
        Doctrines = Drop(inner.Doctrines, missingIds, id => id.Value);

        Dictionary<CommanderDefId, CommanderDefinition> commanders = Drop(inner.Commanders, missingIds, id => id.Value);
        foreach (CommanderDefinition replacement in replacedCommanders)
        {
            commanders[replacement.Id] = replacement;
        }

        Commanders = commanders;
    }

    public IReadOnlyDictionary<AugmentDefId, TriggerDefinition> Augments { get; }
    public IReadOnlyDictionary<UnitDefId, UnitDefinition> Units { get; }
    public IReadOnlyDictionary<CardDefId, CardDefinition> Cards { get; }
    public IReadOnlyDictionary<RelicDefId, RelicDefinition> Relics { get; }
    public IReadOnlyDictionary<EncounterDefId, EncounterDefinition> Encounters { get; }
    public IReadOnlyDictionary<CommanderDefId, CommanderDefinition> Commanders { get; }
    public IReadOnlyDictionary<EnchantmentDefId, CardEnchantmentDefinition> Enchantments { get; }
    public IReadOnlyDictionary<AnomalyEventDefId, AnomalyEventDefinition> AnomalyEvents { get; }
    public IReadOnlyDictionary<ItemDefId, ItemDefinition> Items { get; }
    public IReadOnlyDictionary<CosmeticDefId, HeroCosmeticDefinition> Cosmetics { get; }
    public IReadOnlyDictionary<DoctrineDefId, DoctrineDefinition> Doctrines { get; }

    public UnitDefinition GetUnit(UnitDefId id) => Find(Units, id, "unit", id.Value);

    // AbilityIndex is Infrastructure's internal; this double has no loader, so it searches its own units.
    public AbilityDefinition GetAbility(AbilityDefId id) =>
        Units.Values.Select(unit => unit.Kit.ActiveAbility).OfType<AbilityDefinition>().SingleOrDefault(ability => ability.Id == id)
        ?? throw new KeyNotFoundException($"Unknown ability '{id.Value}'.");

    public CardDefinition GetCard(CardDefId id) => Find(Cards, id, "card", id.Value);

    public TriggerDefinition GetAugment(AugmentDefId id) => Find(Augments, id, "augment", id.Value);

    public RelicDefinition GetRelic(RelicDefId id) => Find(Relics, id, "relic", id.Value);

    public EncounterDefinition GetEncounter(EncounterDefId id) => Find(Encounters, id, "encounter", id.Value);

    public CommanderDefinition GetCommander(CommanderDefId id) => Find(Commanders, id, "commander", id.Value);

    public CardEnchantmentDefinition GetEnchantment(EnchantmentDefId id) => Find(Enchantments, id, "enchantment", id.Value);

    public AnomalyEventDefinition GetAnomalyEvent(AnomalyEventDefId id) => Find(AnomalyEvents, id, "anomaly event", id.Value);

    public ItemDefinition GetItem(ItemDefId id) => Find(Items, id, "item", id.Value);

    public HeroCosmeticDefinition GetCosmetic(CosmeticDefId id) => Find(Cosmetics, id, "cosmetic", id.Value);

    public DoctrineDefinition GetDoctrine(DoctrineDefId id) => Find(Doctrines, id, "doctrine", id.Value);

    private static Dictionary<TKey, TValue> Drop<TKey, TValue>(
        IReadOnlyDictionary<TKey, TValue> source,
        IReadOnlyCollection<string> missingIds,
        Func<TKey, string> idOf)
        where TKey : notnull =>
        source.Where(pair => !missingIds.Contains(idOf(pair.Key))).ToDictionary(pair => pair.Key, pair => pair.Value);

    private static TValue Find<TKey, TValue>(IReadOnlyDictionary<TKey, TValue> dictionary, TKey id, string kind, string text)
        where TKey : notnull =>
        dictionary.TryGetValue(id, out TValue? value) ? value : throw new KeyNotFoundException($"Unknown {kind} '{text}'.");
}
