using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Content;

/// <summary>
/// Every content definition, by ID: what restored state is checked against, so a reference to content this build no
/// longer has is refused when the state is restored rather than failing mid-play.
/// </summary>
public interface IContentDefinitions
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
}
