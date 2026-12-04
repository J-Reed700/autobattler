using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Application.Ports;

/// <summary>
/// Application Port (DIP) providing immutable game definitions loaded from any external source (JSON, DB, or in-memory test stub).
/// </summary>
public interface IContentCatalog : IContentDefinitions
{
    UnitDefinition GetUnit(UnitDefId id);
    /// <summary>The active ability <paramref name="id"/>, which one unit of the content casts.</summary>
    /// <exception cref="KeyNotFoundException">No unit casts it.</exception>
    AbilityDefinition GetAbility(AbilityDefId id);
    CardDefinition GetCard(CardDefId id);
    TriggerDefinition GetAugment(AugmentDefId id);
    RelicDefinition GetRelic(RelicDefId id);
    EncounterDefinition GetEncounter(EncounterDefId id);
    CommanderDefinition GetCommander(CommanderDefId id);
    CardEnchantmentDefinition GetEnchantment(EnchantmentDefId id);
    AnomalyEventDefinition GetAnomalyEvent(AnomalyEventDefId id);
    ItemDefinition GetItem(ItemDefId id);
    HeroCosmeticDefinition GetCosmetic(CosmeticDefId id);
    DoctrineDefinition GetDoctrine(DoctrineDefId id);
}
