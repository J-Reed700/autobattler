using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;
using AstralBreach.Domain.Run;

namespace AstralBreach.Domain.Tests.Run;

/// <summary>
/// The content a test run is restored against: the definitions the test built, plus a stand-in for each encounter and
/// event its maps name, since the restore only checks that those exist.
/// </summary>
internal sealed class TestContent : IContentDefinitions
{
    public TestContent(CommanderDefinition commander, params ActMap[] maps)
    {
        Commanders = new Dictionary<CommanderDefId, CommanderDefinition> { [commander.Id] = commander };
        MapNode[] nodes = [.. maps.SelectMany(static map => map.Nodes)];
        Encounters = nodes
            .Select(static node => node.EncounterId).OfType<EncounterDefId>().Distinct()
            .ToDictionary(static id => id, static id => new EncounterDefinition(id, id.Value, IsBossEncounter: false, Spawns: []));
        AnomalyEvents = nodes
            .Select(static node => node.EventId).OfType<AnomalyEventDefId>().Distinct()
            .ToDictionary(static id => id, static id => new AnomalyEventDefinition(id, id.Value, id.Value, Choices: []));
    }

    /// <summary>
    /// Content defining the test's cards and relics, with a stand-in for each of <paramref name="items"/> and
    /// <paramref name="enchantments"/>, since the restore only checks that those exist.
    /// </summary>
    public static TestContent Defining(
        CommanderDefinition commander,
        ActMap map,
        IEnumerable<CardDefinition> cards,
        IEnumerable<RelicDefinition> relics,
        IEnumerable<ItemDefId> items,
        IEnumerable<EnchantmentDefId> enchantments) => new(commander, map)
    {
        Cards = cards.ToDictionary(static card => card.Id),
        Relics = relics.ToDictionary(static relic => relic.Id),
        Items = items.Distinct().ToDictionary(static id => id, static id => new ItemDefinition(id, id.Value, id.Value)),
        Enchantments = enchantments.Distinct().ToDictionary(static id => id, static id => new CardEnchantmentDefinition(id, id.Value, id.Value))
    };

    public IReadOnlyDictionary<AugmentDefId, TriggerDefinition> Augments { get; init; } = new Dictionary<AugmentDefId, TriggerDefinition>();
    public IReadOnlyDictionary<UnitDefId, UnitDefinition> Units { get; init; } = new Dictionary<UnitDefId, UnitDefinition>();
    public IReadOnlyDictionary<CardDefId, CardDefinition> Cards { get; init; } = new Dictionary<CardDefId, CardDefinition>();
    public IReadOnlyDictionary<RelicDefId, RelicDefinition> Relics { get; init; } = new Dictionary<RelicDefId, RelicDefinition>();
    public IReadOnlyDictionary<EncounterDefId, EncounterDefinition> Encounters { get; }
    public IReadOnlyDictionary<CommanderDefId, CommanderDefinition> Commanders { get; }
    public IReadOnlyDictionary<EnchantmentDefId, CardEnchantmentDefinition> Enchantments { get; init; } = new Dictionary<EnchantmentDefId, CardEnchantmentDefinition>();
    public IReadOnlyDictionary<AnomalyEventDefId, AnomalyEventDefinition> AnomalyEvents { get; init; }
    public IReadOnlyDictionary<ItemDefId, ItemDefinition> Items { get; init; } = new Dictionary<ItemDefId, ItemDefinition>();
    public IReadOnlyDictionary<CosmeticDefId, HeroCosmeticDefinition> Cosmetics { get; init; } = new Dictionary<CosmeticDefId, HeroCosmeticDefinition>();
}
