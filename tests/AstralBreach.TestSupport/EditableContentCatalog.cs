using AstralBreach.Application.Ports;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.TestSupport;

/// <summary>
/// Editable catalog double shared by test suites that inject defects, drop entries, or replace definitions.
/// Every lookup throws <see cref="KeyNotFoundException"/> on a missing id.
/// </summary>
public sealed class EditableContentCatalog : IContentCatalog
{
    private readonly Dictionary<AugmentDefId, TriggerDefinition> _augments = [];
    private readonly Dictionary<UnitDefId, UnitDefinition> _units = [];
    private readonly Dictionary<CardDefId, CardDefinition> _cards = [];
    private readonly Dictionary<RelicDefId, RelicDefinition> _relics = [];
    private readonly Dictionary<EncounterDefId, EncounterDefinition> _encounters = [];
    private readonly Dictionary<CommanderDefId, CommanderDefinition> _commanders = [];
    private readonly Dictionary<EnchantmentDefId, CardEnchantmentDefinition> _enchantments = [];
    private readonly Dictionary<AnomalyEventDefId, AnomalyEventDefinition> _anomalyEvents = [];
    private readonly Dictionary<ItemDefId, ItemDefinition> _items = [];
    private readonly Dictionary<CosmeticDefId, HeroCosmeticDefinition> _cosmetics = [];
    private readonly Dictionary<DoctrineDefId, DoctrineDefinition> _doctrines = [];

    public IReadOnlyDictionary<AugmentDefId, TriggerDefinition> Augments => _augments;
    public IReadOnlyDictionary<UnitDefId, UnitDefinition> Units => _units;
    public IReadOnlyDictionary<CardDefId, CardDefinition> Cards => _cards;
    public IReadOnlyDictionary<RelicDefId, RelicDefinition> Relics => _relics;
    public IReadOnlyDictionary<EncounterDefId, EncounterDefinition> Encounters => _encounters;
    public IReadOnlyDictionary<CommanderDefId, CommanderDefinition> Commanders => _commanders;
    public IReadOnlyDictionary<EnchantmentDefId, CardEnchantmentDefinition> Enchantments => _enchantments;
    public IReadOnlyDictionary<AnomalyEventDefId, AnomalyEventDefinition> AnomalyEvents => _anomalyEvents;
    public IReadOnlyDictionary<ItemDefId, ItemDefinition> Items => _items;
    public IReadOnlyDictionary<CosmeticDefId, HeroCosmeticDefinition> Cosmetics => _cosmetics;
    public IReadOnlyDictionary<DoctrineDefId, DoctrineDefinition> Doctrines => _doctrines;

    /// <summary>Copies every table of <paramref name="source"/> so a test can edit entries safely.</summary>
    public static EditableContentCatalog CopyOf(IContentCatalog source)
    {
        ArgumentNullException.ThrowIfNull(source);
        var copy = new EditableContentCatalog();
        Copy(source.Augments, copy._augments);
        Copy(source.Units, copy._units);
        Copy(source.Cards, copy._cards);
        Copy(source.Relics, copy._relics);
        Copy(source.Encounters, copy._encounters);
        Copy(source.Commanders, copy._commanders);
        Copy(source.Enchantments, copy._enchantments);
        Copy(source.AnomalyEvents, copy._anomalyEvents);
        Copy(source.Items, copy._items);
        Copy(source.Cosmetics, copy._cosmetics);
        Copy(source.Doctrines, copy._doctrines);
        return copy;
    }

    public void Put(TriggerDefinition augment) => _augments[augment.Id] = augment;
    public void PutUnderKey(UnitDefId key, UnitDefinition unit) => _units[key] = unit;
    public void Put(CardDefinition card) => _cards[card.Id] = card;
    public void Put(EncounterDefinition encounter) => _encounters[encounter.Id] = encounter;
    public void Put(RelicDefinition relic) => _relics[relic.Id] = relic;
    public void Put(CommanderDefinition commander) => _commanders[commander.Id] = commander;
    public void Put(DoctrineDefinition doctrine) => _doctrines[doctrine.Id] = doctrine;
    public void Put(UnitDefinition unit) => _units[unit.Id] = unit;
    public void Put(ItemDefinition item) => _items[item.Id] = item;
    public void Put(AnomalyEventDefinition anomaly) => _anomalyEvents[anomaly.Id] = anomaly;
    public void Put(CardEnchantmentDefinition enchantment) => _enchantments[enchantment.Id] = enchantment;
    public void Put(HeroCosmeticDefinition cosmetic) => _cosmetics[cosmetic.Id] = cosmetic;

    public void RetainCards(Func<CardDefinition, bool> keep) => Retain(_cards, keep);
    public void RetainRelics(Func<RelicDefinition, bool> keep) => Retain(_relics, keep);
    public void RetainEncounters(Func<EncounterDefinition, bool> keep) => Retain(_encounters, keep);
    public void RetainItems(Func<ItemDefinition, bool> keep) => Retain(_items, keep);
    public void RetainCosmetics(Func<HeroCosmeticDefinition, bool> keep) => Retain(_cosmetics, keep);
    public void RetainCommanders(Func<CommanderDefinition, bool> keep) => Retain(_commanders, keep);

    /// <summary>Removes every entry whose id string appears in <paramref name="missingIds"/> across all tables.</summary>
    public void RemoveIds(IReadOnlyCollection<string> missingIds)
    {
        ArgumentNullException.ThrowIfNull(missingIds);
        if (missingIds.Count == 0)
        {
            return;
        }

        Drop(_augments, missingIds, static id => id.Value);
        Drop(_units, missingIds, static id => id.Value);
        Drop(_cards, missingIds, static id => id.Value);
        Drop(_relics, missingIds, static id => id.Value);
        Drop(_encounters, missingIds, static id => id.Value);
        Drop(_commanders, missingIds, static id => id.Value);
        Drop(_enchantments, missingIds, static id => id.Value);
        Drop(_anomalyEvents, missingIds, static id => id.Value);
        Drop(_items, missingIds, static id => id.Value);
        Drop(_cosmetics, missingIds, static id => id.Value);
        Drop(_doctrines, missingIds, static id => id.Value);
    }

    public UnitDefinition GetUnit(UnitDefId id) => Find(_units, id, "unit", id.Value);

    // AbilityIndex is Infrastructure's internal; this double has no loader, so it searches its own units.
    public AbilityDefinition GetAbility(AbilityDefId id) =>
        _units.Values.Select(unit => unit.Kit.ActiveAbility).OfType<AbilityDefinition>().SingleOrDefault(ability => ability.Id == id)
        ?? throw new KeyNotFoundException($"Unknown ability '{id.Value}'.");

    public CardDefinition GetCard(CardDefId id) => Find(_cards, id, "card", id.Value);
    public TriggerDefinition GetAugment(AugmentDefId id) => Find(_augments, id, "augment", id.Value);
    public RelicDefinition GetRelic(RelicDefId id) => Find(_relics, id, "relic", id.Value);
    public EncounterDefinition GetEncounter(EncounterDefId id) => Find(_encounters, id, "encounter", id.Value);
    public CommanderDefinition GetCommander(CommanderDefId id) => Find(_commanders, id, "commander", id.Value);
    public CardEnchantmentDefinition GetEnchantment(EnchantmentDefId id) => Find(_enchantments, id, "enchantment", id.Value);
    public AnomalyEventDefinition GetAnomalyEvent(AnomalyEventDefId id) => Find(_anomalyEvents, id, "anomaly event", id.Value);
    public ItemDefinition GetItem(ItemDefId id) => Find(_items, id, "item", id.Value);
    public HeroCosmeticDefinition GetCosmetic(CosmeticDefId id) => Find(_cosmetics, id, "cosmetic", id.Value);
    public DoctrineDefinition GetDoctrine(DoctrineDefId id) => Find(_doctrines, id, "doctrine", id.Value);

    private static void Drop<TKey, TValue>(Dictionary<TKey, TValue> table, IReadOnlyCollection<string> missingIds, Func<TKey, string> idOf)
        where TKey : notnull =>
        Retain(table, (_, key) => !missingIds.Contains(idOf(key)));

    private static void Retain<TKey, TValue>(Dictionary<TKey, TValue> table, Func<TValue, bool> keep)
        where TKey : notnull =>
        Retain(table, (value, _) => keep(value));

    private static void Retain<TKey, TValue>(Dictionary<TKey, TValue> table, Func<TValue, TKey, bool> keep)
        where TKey : notnull
    {
        foreach (TKey key in table.Where(entry => !keep(entry.Value, entry.Key)).Select(static entry => entry.Key).ToList())
        {
            table.Remove(key);
        }
    }

    private static void Copy<TKey, TValue>(IReadOnlyDictionary<TKey, TValue> source, Dictionary<TKey, TValue> target)
        where TKey : notnull
    {
        foreach (KeyValuePair<TKey, TValue> entry in source)
        {
            target.Add(entry.Key, entry.Value);
        }
    }

    private static TValue Find<TKey, TValue>(Dictionary<TKey, TValue> dictionary, TKey id, string kind, string text)
        where TKey : notnull =>
        dictionary.TryGetValue(id, out TValue? value) ? value : throw new KeyNotFoundException($"Unknown {kind} '{text}'.");
}
