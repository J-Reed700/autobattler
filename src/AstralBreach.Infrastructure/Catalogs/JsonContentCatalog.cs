using AstralBreach.Application.Ports;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Infrastructure.Catalogs;

/// <summary>
/// Infrastructure Adapter loading declarative game content from JSON files, one file per catalog section, each
/// mapped by its own mapper. What a file cannot turn into definitions comes back as problems with the catalog, for
/// the content validator to report alongside its own checks.
/// </summary>
public sealed class JsonContentCatalog : IContentCatalog
{
    private JsonContentCatalog()
    {
    }

    public required IReadOnlyDictionary<AugmentDefId, TriggerDefinition> Augments { get; init; }
    public required IReadOnlyDictionary<UnitDefId, UnitDefinition> Units { get; init; }
    /// <summary>The units' active abilities, by id.</summary>
    public required IReadOnlyDictionary<AbilityDefId, AbilityDefinition> Abilities { get; init; }
    public required IReadOnlyDictionary<CardDefId, CardDefinition> Cards { get; init; }
    public required IReadOnlyDictionary<RelicDefId, RelicDefinition> Relics { get; init; }
    public required IReadOnlyDictionary<EncounterDefId, EncounterDefinition> Encounters { get; init; }
    public required IReadOnlyDictionary<CommanderDefId, CommanderDefinition> Commanders { get; init; }
    public required IReadOnlyDictionary<EnchantmentDefId, CardEnchantmentDefinition> Enchantments { get; init; }
    public required IReadOnlyDictionary<AnomalyEventDefId, AnomalyEventDefinition> AnomalyEvents { get; init; }
    public required IReadOnlyDictionary<ItemDefId, ItemDefinition> Items { get; init; }
    public required IReadOnlyDictionary<CosmeticDefId, HeroCosmeticDefinition> Cosmetics { get; init; }
    public required IReadOnlyDictionary<DoctrineDefId, DoctrineDefinition> Doctrines { get; init; }

    public UnitDefinition GetUnit(UnitDefId id) =>
        Units.TryGetValue(id, out UnitDefinition? def) ? def : throw new KeyNotFoundException($"Unknown unit '{id}'.");

    public AbilityDefinition GetAbility(AbilityDefId id) =>
        Abilities.TryGetValue(id, out AbilityDefinition? def) ? def : throw new KeyNotFoundException($"Unknown ability '{id}'.");

    public CardDefinition GetCard(CardDefId id) =>
        Cards.TryGetValue(id, out CardDefinition? def) ? def : throw new KeyNotFoundException($"Unknown card '{id}'.");

    public TriggerDefinition GetAugment(AugmentDefId id) =>
        Augments.TryGetValue(id, out TriggerDefinition? def) ? def : throw new KeyNotFoundException($"Unknown augment '{id}'.");

    public RelicDefinition GetRelic(RelicDefId id) =>
        Relics.TryGetValue(id, out RelicDefinition? def) ? def : throw new KeyNotFoundException($"Unknown relic '{id}'.");

    public EncounterDefinition GetEncounter(EncounterDefId id) =>
        Encounters.TryGetValue(id, out EncounterDefinition? def) ? def : throw new KeyNotFoundException($"Unknown encounter '{id}'.");

    public CommanderDefinition GetCommander(CommanderDefId id) =>
        Commanders.TryGetValue(id, out CommanderDefinition? def) ? def : throw new KeyNotFoundException($"Unknown commander '{id}'.");

    public CardEnchantmentDefinition GetEnchantment(EnchantmentDefId id) =>
        Enchantments.TryGetValue(id, out CardEnchantmentDefinition? def) ? def : throw new KeyNotFoundException($"Unknown enchantment '{id}'.");

    public AnomalyEventDefinition GetAnomalyEvent(AnomalyEventDefId id) =>
        AnomalyEvents.TryGetValue(id, out AnomalyEventDefinition? def) ? def : throw new KeyNotFoundException($"Unknown anomaly event '{id}'.");

    public ItemDefinition GetItem(ItemDefId id) =>
        Items.TryGetValue(id, out ItemDefinition? def) ? def : throw new KeyNotFoundException($"Unknown item '{id}'.");

    public HeroCosmeticDefinition GetCosmetic(CosmeticDefId id) =>
        Cosmetics.TryGetValue(id, out HeroCosmeticDefinition? def) ? def : throw new KeyNotFoundException($"Unknown cosmetic '{id}'.");

    public DoctrineDefinition GetDoctrine(DoctrineDefId id) =>
        Doctrines.TryGetValue(id, out DoctrineDefinition? def) ? def : throw new KeyNotFoundException($"Unknown doctrine '{id}'.");

    /// <summary>
    /// Loads every content file. A defect in a file's entries comes back as a problem with the catalog, for the
    /// content validator; only a file, or an entry in it, that cannot be read at all stops the load.
    /// </summary>
    /// <exception cref="DirectoryNotFoundException">The directory is missing.</exception>
    /// <exception cref="FileNotFoundException">A content file is missing.</exception>
    /// <exception cref="InvalidDataException">A content file, or an entry in it, cannot be read (see <see cref="ContentFiles.ReadList{T}"/>).</exception>
    public static LoadedContent<JsonContentCatalog> LoadFromDirectory(string dataDirectory)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(dataDirectory);
        if (!Directory.Exists(dataDirectory))
        {
            throw new DirectoryNotFoundException($"Content data directory not found: {dataDirectory}");
        }

        var load = new ContentLoad(dataDirectory);
        Dictionary<AugmentDefId, TriggerDefinition> augments = AugmentMapper.Map(load);
        Dictionary<UnitDefId, UnitDefinition> units = UnitMapper.Map(load, augments);
        var catalog = new JsonContentCatalog
        {
            Augments = augments,
            Units = units,
            Abilities = AbilityIndex.Of(units.Values, load),
            Cards = CardMapper.Map(load),
            Relics = RelicMapper.Map(load, augments),
            Encounters = EncounterMapper.Map(load),
            Commanders = CommanderMapper.Map(load),
            Enchantments = EnchantmentMapper.Map(load),
            AnomalyEvents = AnomalyEventMapper.Map(load),
            Items = ItemMapper.Map(load),
            Cosmetics = CosmeticMapper.Map(load),
            Doctrines = DoctrineMapper.Map(load, augments)
        };
        return new LoadedContent<JsonContentCatalog>(catalog, load.Problems, ContentFiles.BySection);
    }
}
