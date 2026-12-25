using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Infrastructure.Catalogs;

/// <summary>Maps commanders.json to the catalog's commanders.</summary>
internal static class CommanderMapper
{
    private const string Section = nameof(IContentDefinitions.Commanders);

    public static Dictionary<CommanderDefId, CommanderDefinition> Map(ContentLoad load) =>
        load.Entries<CommanderDto>(Section)
            .Select(entry => ToDefinition(entry.Entry, entry.Fields))
            .ToDictionary(commander => commander.Id);

    private static CommanderDefinition ToDefinition(CommanderDto commander, EntryFields fields) => new(
        Id: new CommanderDefId(commander.Id),
        RosterOrder: fields.Stated(nameof(commander.RosterOrder), commander.RosterOrder),
        UnitDefId: fields.Id(nameof(commander.UnitDefId), commander.UnitDefId, id => new UnitDefId(id)),
        Name: fields.NonBlankText(nameof(commander.Name), commander.Name),
        FactionTag: fields.Stated(nameof(commander.FactionTag), commander.FactionTag),
        Blurb: new CommanderBlurb(
            fields.NonBlankText(nameof(commander.Title), commander.Title),
            fields.NonBlankText(nameof(commander.Description), commander.Description)),
        StartingKit: new StartingKit(
            RelicId: fields.Id(nameof(commander.StartingRelicId), commander.StartingRelicId, id => new RelicDefId(id)),
            DeckCardIds: fields.Ids(nameof(commander.StarterDeckCardIds), commander.StarterDeckCardIds, id => new CardDefId(id))));

    private sealed class CommanderDto : ContentEntry
    {
        public int? RosterOrder { get; init; }
        public string? UnitDefId { get; init; }
        public string? Name { get; init; }
        public string? Title { get; init; }
        public FactionTag? FactionTag { get; init; }
        public string? Description { get; init; }
        public string? StartingRelicId { get; init; }
        public List<string>? StarterDeckCardIds { get; init; }
    }
}
