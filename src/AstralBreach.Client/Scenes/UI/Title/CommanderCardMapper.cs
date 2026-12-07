using AstralBreach.Application.Ports;
using AstralBreach.Application.Snapshots;
using AstralBreach.Client.Presentation;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Client.Scenes.UI.Title;

/// <summary>
/// Turns the catalog's commanders into the title's cards: who each commander is, their equipped cosmetics, their hull
/// and deck, the deepest breach they cleared, their description, and the relic a run with them starts with.
/// </summary>
internal static class CommanderCardMapper
{
    /// <summary>The cards of the catalog's commanders, in the order the title lists them (see <see cref="CommanderRoster"/>).</summary>
    /// <exception cref="KeyNotFoundException">The catalog lacks a commander's unit or starting relic.</exception>
    public static IReadOnlyList<CommanderCardModel> Roster(IContentCatalog catalog, RunRecordsSnapshot records) =>
        Roster(catalog, records, HeroCosmeticsSnapshot.Empty);

    /// <summary>The cards of the catalog's commanders with their live equipped <paramref name="cosmetics"/>.</summary>
    public static IReadOnlyList<CommanderCardModel> Roster(
        IContentCatalog catalog,
        RunRecordsSnapshot records,
        HeroCosmeticsSnapshot cosmetics)
    {
        ArgumentNullException.ThrowIfNull(cosmetics);
        return [.. CommanderRoster.Order(catalog).Select(commander => Card(commander, catalog, records, cosmetics))];
    }

    /// <summary>The card of <paramref name="commander"/>.</summary>
    /// <exception cref="KeyNotFoundException">The catalog lacks the commander's unit or starting relic.</exception>
    public static CommanderCardModel Card(CommanderDefinition commander, IContentCatalog catalog, RunRecordsSnapshot records) =>
        Card(commander, catalog, records, HeroCosmeticsSnapshot.Empty);

    /// <summary>The card of <paramref name="commander"/> wearing <paramref name="cosmetics"/>.</summary>
    public static CommanderCardModel Card(
        CommanderDefinition commander,
        IContentCatalog catalog,
        RunRecordsSnapshot records,
        HeroCosmeticsSnapshot cosmetics)
    {
        ArgumentNullException.ThrowIfNull(commander);
        ArgumentNullException.ThrowIfNull(catalog);
        ArgumentNullException.ThrowIfNull(records);
        ArgumentNullException.ThrowIfNull(cosmetics);
        return new CommanderCardModel(
            commander.Id,
            new CommanderIdentityModel(
                commander.UnitDefId,
                commander.FactionTag,
                commander.Name,
                commander.Blurb.Title,
                CommanderCosmeticLook.From(cosmetics, commander.Id, catalog)),
            new CommanderStatsModel(
                $"{MaxHp(commander.UnitDefId, catalog)} HP  ·  {commander.StartingKit.DeckCardIds.Count} CARDS",
                records.HighestDepthByCommander.TryGetValue(commander.Id, out int clearedDepth) ? $"  ·  CLEARED D{clearedDepth}" : null),
            commander.Blurb.Description,
            Relic(commander.StartingKit.RelicId, catalog));
    }

    /// <summary>What a card's select button reads.</summary>
    public static string SelectText(bool selected) => selected ? "SELECTED" : "SELECT COMMANDER";

    private static int MaxHp(UnitDefId unitId, IContentCatalog catalog) => catalog.GetUnit(unitId).BaseStats.MaxHp;

    private static CommanderRelicModel Relic(RelicDefId relicId, IContentCatalog catalog)
    {
        RelicDefinition relic = catalog.GetRelic(relicId);
        return new CommanderRelicModel(relic.Name, relic.Description);
    }
}
