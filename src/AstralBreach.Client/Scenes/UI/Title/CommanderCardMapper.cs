using AstralBreach.Application.Ports;
using AstralBreach.Application.Snapshots;
using AstralBreach.Client.Presentation;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Client.Scenes.UI.Title;

/// <summary>
/// Turns the catalog's commanders into the title's cards: who each commander is, their hull and deck, the deepest
/// breach they cleared, their description, and the relic a run with them starts with.
/// </summary>
internal static class CommanderCardMapper
{
    // The hull a card shows for a commander whose unit the catalog lacks.
    private const int UnknownUnitMaxHp = 75;

    /// <summary>The cards of the catalog's commanders, in the order the title lists them (see <see cref="CommanderRoster"/>).</summary>
    public static IReadOnlyList<CommanderCardModel> Roster(IContentCatalog catalog, RunRecordsSnapshot records) =>
        [.. CommanderRoster.Order(catalog).Select(commander => Card(commander, catalog, records))];

    /// <summary>
    /// The card of <paramref name="commander"/>. A unit the catalog lacks reads as 75 HP, and a relic it lacks by its
    /// id with no description.
    /// </summary>
    public static CommanderCardModel Card(CommanderDefinition commander, IContentCatalog catalog, RunRecordsSnapshot records)
    {
        ArgumentNullException.ThrowIfNull(commander);
        ArgumentNullException.ThrowIfNull(catalog);
        ArgumentNullException.ThrowIfNull(records);
        return new CommanderCardModel(
            commander.Id,
            new CommanderIdentityModel(
                commander.UnitDefId,
                NameInitialText.For(commander.Name),
                commander.FactionTag,
                commander.Name,
                commander.Title),
            new CommanderStatsModel(
                $"{MaxHp(commander.UnitDefId, catalog)} HP  ·  {commander.StartingKit.DeckCardIds.Count} CARDS",
                records.HighestDepthByCommander.TryGetValue(commander.Id, out int clearedDepth) ? $"  ·  CLEARED D{clearedDepth}" : null),
            commander.Description,
            Relic(commander.StartingKit.RelicId, catalog));
    }

    /// <summary>What a card's select button reads.</summary>
    public static string SelectText(bool selected) => selected ? "SELECTED" : "SELECT COMMANDER";

    private static int MaxHp(UnitDefId unitId, IContentCatalog catalog) =>
        catalog.Units.TryGetValue(unitId, out UnitDefinition? unit)
            ? unit.BaseStats.MaxHp
            : UnknownUnitMaxHp;

    private static CommanderRelicModel Relic(RelicDefId relicId, IContentCatalog catalog) =>
        catalog.Relics.TryGetValue(relicId, out RelicDefinition? relic)
            ? new CommanderRelicModel(relic.Name, relic.Description)
            : new CommanderRelicModel(relicId.Value, string.Empty);
}
