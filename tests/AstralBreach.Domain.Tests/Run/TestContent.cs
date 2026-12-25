using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;
using AstralBreach.Domain.Run;

namespace AstralBreach.Domain.Tests.Run;

/// <summary>
/// The content a test run is played and restored against: the definitions the test built, plus a stand-in for each
/// encounter and event its maps name, since the run only checks that those exist.
/// </summary>
internal sealed record TestContent : IContentDefinitions
{
    public TestContent(CommanderDefinition commander, params ActMap[] maps)
    {
        Commanders = new Dictionary<CommanderDefId, CommanderDefinition> { [commander.Id] = commander };
        MapNode[] nodes = [.. maps.SelectMany(static map => map.Nodes)];
        Encounters = nodes
            .Select(static node => node.EncounterId).OfType<EncounterDefId>().Distinct()
            .ToDictionary(static id => id, static id => new EncounterDefinition(id, id.Value, Spawns: [], BattlefieldLayout.Standard7x6));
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

    /// <summary>Content a run of <paramref name="commander"/> starts on: its unit, and the test's cards and relics.</summary>
    public static TestContent ForRun(
        CommanderDefinition commander,
        UnitDefinition commanderUnit,
        IEnumerable<CardDefinition> cards,
        IEnumerable<RelicDefinition> relics,
        params ActMap[] maps) => new TestContent(commander, maps)
    {
        Cards = cards.ToDictionary(static card => card.Id),
        Relics = relics.ToDictionary(static relic => relic.Id),
    }.WithUnit(commanderUnit);

    /// <summary>
    /// This content with the cards that stock every shelf of <paramref name="faction"/>'s shop added (see
    /// <see cref="ShelfFillers"/>), for a test that opens a shop the pool it chose is too thin to fill.
    /// </summary>
    public TestContent WithStockedShelves(FactionTag faction) =>
        this with { Cards = ShelfFillers.With(Cards.Values, faction).ToDictionary(static card => card.Id) };

    /// <summary>This content defining <paramref name="unit"/> too, as a run's commander needs its unit to start.</summary>
    public TestContent WithUnit(UnitDefinition unit) =>
        this with { Units = new Dictionary<UnitDefId, UnitDefinition>(Units) { [unit.Id] = unit } };

    /// <summary>This content defining <paramref name="encounters"/> in place of their stand-ins.</summary>
    public TestContent WithEncounters(IEnumerable<EncounterDefinition> encounters) =>
        this with { Encounters = Replacing(Encounters, encounters, static encounter => encounter.Id) };

    /// <summary>This content with <paramref name="commander"/> defined beside the commanders it has.</summary>
    public TestContent WithCommander(CommanderDefinition commander) =>
        this with { Commanders = Commanders.Values.Append(commander).ToDictionary(static defined => defined.Id) };

    /// <summary>This content defining <paramref name="events"/> in place of their stand-ins, as a shrine answers from its event's choices.</summary>
    public TestContent WithEvents(IEnumerable<AnomalyEventDefinition> events) =>
        this with { AnomalyEvents = Replacing(AnomalyEvents, events, static anomalyEvent => anomalyEvent.Id) };

    public IReadOnlyDictionary<AugmentDefId, TriggerDefinition> Augments { get; init; } = new Dictionary<AugmentDefId, TriggerDefinition>();
    public IReadOnlyDictionary<UnitDefId, UnitDefinition> Units { get; init; } = new Dictionary<UnitDefId, UnitDefinition>();
    public IReadOnlyDictionary<CardDefId, CardDefinition> Cards { get; init; } = new Dictionary<CardDefId, CardDefinition>();
    public IReadOnlyDictionary<RelicDefId, RelicDefinition> Relics { get; init; } = new Dictionary<RelicDefId, RelicDefinition>();
    public IReadOnlyDictionary<EncounterDefId, EncounterDefinition> Encounters { get; init; }
    public IReadOnlyDictionary<CommanderDefId, CommanderDefinition> Commanders { get; init; }
    public IReadOnlyDictionary<EnchantmentDefId, CardEnchantmentDefinition> Enchantments { get; init; } = new Dictionary<EnchantmentDefId, CardEnchantmentDefinition>();
    public IReadOnlyDictionary<AnomalyEventDefId, AnomalyEventDefinition> AnomalyEvents { get; init; }
    public IReadOnlyDictionary<ItemDefId, ItemDefinition> Items { get; init; } = new Dictionary<ItemDefId, ItemDefinition>();
    public IReadOnlyDictionary<CosmeticDefId, HeroCosmeticDefinition> Cosmetics { get; init; } = new Dictionary<CosmeticDefId, HeroCosmeticDefinition>();
    public IReadOnlyDictionary<DoctrineDefId, DoctrineDefinition> Doctrines { get; init; } = new Dictionary<DoctrineDefId, DoctrineDefinition>();

    private static Dictionary<TId, TDefinition> Replacing<TId, TDefinition>(
        IReadOnlyDictionary<TId, TDefinition> standIns, IEnumerable<TDefinition> definitions, Func<TDefinition, TId> idOf)
        where TId : notnull
    {
        var defined = new Dictionary<TId, TDefinition>(standIns);
        foreach (TDefinition definition in definitions)
        {
            defined[idOf(definition)] = definition;
        }

        return defined;
    }
}
