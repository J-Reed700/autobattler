using AstralBreach.Domain.Combat.ValueObjects;
using AstralBreach.Domain.Deck;
using AstralBreach.Domain.Items;
using AstralBreach.Domain.Primitives;
using AstralBreach.Domain.Run;

namespace AstralBreach.Application.Ports;

/// <summary>
/// Application Port (DIP) providing immutable game definitions loaded from any external source (JSON, DB, or in-memory test stub).
/// </summary>
public interface IContentCatalog
{
    IReadOnlyDictionary<AugmentDefId, TriggerDefinition> Augments { get; }
    IReadOnlyDictionary<UnitDefId, UnitDefinition> Units { get; }
    IReadOnlyDictionary<CardDefId, CardDefinition> Cards { get; }
    IReadOnlyDictionary<RelicDefId, RelicDefinition> Relics { get; }
    IReadOnlyDictionary<EncounterDefId, EncounterDefinition> Encounters { get; }
    IReadOnlyDictionary<CommanderDefId, CommanderDefinition> Commanders { get; }
    IReadOnlyDictionary<EnchantmentDefId, CardEnchantmentDefinition> Enchantments { get; }
    IReadOnlyDictionary<AnomalyEventDefId, AnomalyEventDefinition> AnomalyEvents { get; }
    IReadOnlyDictionary<ItemDefId, ItemDefinition> Items { get; }
    IReadOnlyDictionary<CosmeticDefId, HeroCosmeticDefinition> Cosmetics { get; }

    UnitDefinition GetUnit(UnitDefId id);
    CardDefinition GetCard(CardDefId id);
    TriggerDefinition GetAugment(AugmentDefId id);
    RelicDefinition GetRelic(RelicDefId id);
    EncounterDefinition GetEncounter(EncounterDefId id);
    CommanderDefinition GetCommander(CommanderDefId id);
    CardEnchantmentDefinition GetEnchantment(EnchantmentDefId id);
    AnomalyEventDefinition GetAnomalyEvent(AnomalyEventDefId id);
    ItemDefinition GetItem(ItemDefId id);
    HeroCosmeticDefinition GetCosmetic(CosmeticDefId id);
}
