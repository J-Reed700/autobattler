using AstralBreach.Application.Ports;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;
using AstralBreach.TestSupport;

namespace AstralBreach.BalanceRunner.Tests.Support;

/// <summary>
/// A catalog wrapping <see cref="EditableContentCatalog"/> that drops listed content ids and optionally adds or replaces
/// commanders and cards. Dropped ids vanish from every dictionary as well as lookups.
/// </summary>
internal sealed class ModifiedCatalog : IContentCatalog
{
    private readonly EditableContentCatalog _inner;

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
        _inner = EditableContentCatalog.CopyOf(inner);
        _inner.RemoveIds(missingIds);
        foreach (CommanderDefinition replacement in replacedCommanders)
        {
            _inner.Put(replacement);
        }

        foreach (CardDefinition replacement in replacedCards)
        {
            _inner.Put(replacement);
        }
    }

    public IReadOnlyDictionary<AugmentDefId, TriggerDefinition> Augments => _inner.Augments;
    public IReadOnlyDictionary<UnitDefId, UnitDefinition> Units => _inner.Units;
    public IReadOnlyDictionary<CardDefId, CardDefinition> Cards => _inner.Cards;
    public IReadOnlyDictionary<RelicDefId, RelicDefinition> Relics => _inner.Relics;
    public IReadOnlyDictionary<EncounterDefId, EncounterDefinition> Encounters => _inner.Encounters;
    public IReadOnlyDictionary<CommanderDefId, CommanderDefinition> Commanders => _inner.Commanders;
    public IReadOnlyDictionary<EnchantmentDefId, CardEnchantmentDefinition> Enchantments => _inner.Enchantments;
    public IReadOnlyDictionary<AnomalyEventDefId, AnomalyEventDefinition> AnomalyEvents => _inner.AnomalyEvents;
    public IReadOnlyDictionary<ItemDefId, ItemDefinition> Items => _inner.Items;
    public IReadOnlyDictionary<CosmeticDefId, HeroCosmeticDefinition> Cosmetics => _inner.Cosmetics;
    public IReadOnlyDictionary<DoctrineDefId, DoctrineDefinition> Doctrines => _inner.Doctrines;

    public UnitDefinition GetUnit(UnitDefId id) => _inner.GetUnit(id);
    public AbilityDefinition GetAbility(AbilityDefId id) => _inner.GetAbility(id);
    public CardDefinition GetCard(CardDefId id) => _inner.GetCard(id);
    public TriggerDefinition GetAugment(AugmentDefId id) => _inner.GetAugment(id);
    public RelicDefinition GetRelic(RelicDefId id) => _inner.GetRelic(id);
    public EncounterDefinition GetEncounter(EncounterDefId id) => _inner.GetEncounter(id);
    public CommanderDefinition GetCommander(CommanderDefId id) => _inner.GetCommander(id);
    public CardEnchantmentDefinition GetEnchantment(EnchantmentDefId id) => _inner.GetEnchantment(id);
    public AnomalyEventDefinition GetAnomalyEvent(AnomalyEventDefId id) => _inner.GetAnomalyEvent(id);
    public ItemDefinition GetItem(ItemDefId id) => _inner.GetItem(id);
    public HeroCosmeticDefinition GetCosmetic(CosmeticDefId id) => _inner.GetCosmetic(id);
    public DoctrineDefinition GetDoctrine(DoctrineDefId id) => _inner.GetDoctrine(id);
}
