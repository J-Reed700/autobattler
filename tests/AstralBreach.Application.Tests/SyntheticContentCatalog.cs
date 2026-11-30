using AstralBreach.Application.Ports;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Application.Tests;

/// <summary>
/// Editable catalog for validator tests, so a test can inject exactly the defects it checks for.
/// </summary>
internal sealed class SyntheticContentCatalog : IContentCatalog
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

    /// <summary>Copies every table of <paramref name="source"/> so a test can replace single entries.</summary>
    public static SyntheticContentCatalog CopyOf(IContentCatalog source)
    {
        var copy = new SyntheticContentCatalog();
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
        return copy;
    }

    public void Put(TriggerDefinition augment) => _augments[augment.Id] = augment;
    public void PutUnderKey(UnitDefId key, UnitDefinition unit) => _units[key] = unit;
    public void Put(CardDefinition card) => _cards[card.Id] = card;
    public void Put(EncounterDefinition encounter) => _encounters[encounter.Id] = encounter;
    public void Put(CommanderDefinition commander) => _commanders[commander.Id] = commander;

    public UnitDefinition GetUnit(UnitDefId id) => _units[id];
    public CardDefinition GetCard(CardDefId id) => _cards[id];
    public TriggerDefinition GetAugment(AugmentDefId id) => _augments[id];
    public RelicDefinition GetRelic(RelicDefId id) => _relics[id];
    public EncounterDefinition GetEncounter(EncounterDefId id) => _encounters[id];
    public CommanderDefinition GetCommander(CommanderDefId id) => _commanders[id];
    public CardEnchantmentDefinition GetEnchantment(EnchantmentDefId id) => _enchantments[id];
    public AnomalyEventDefinition GetAnomalyEvent(AnomalyEventDefId id) => _anomalyEvents[id];
    public ItemDefinition GetItem(ItemDefId id) => _items[id];
    public HeroCosmeticDefinition GetCosmetic(CosmeticDefId id) => _cosmetics[id];

    private static void Copy<TKey, TValue>(IReadOnlyDictionary<TKey, TValue> source, Dictionary<TKey, TValue> target)
        where TKey : notnull
    {
        foreach (KeyValuePair<TKey, TValue> entry in source)
        {
            target.Add(entry.Key, entry.Value);
        }
    }
}
