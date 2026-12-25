using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Infrastructure.Catalogs;

/// <summary>
/// Maps doctrines.json to the catalog's doctrines. Each names its triggers by ID; one that names no trigger is
/// reported and left out, and whether each named trigger is a doctrine trigger is the content validator's check.
/// </summary>
internal static class DoctrineMapper
{
    private const string Section = nameof(IContentDefinitions.Doctrines);

    public static Dictionary<DoctrineDefId, DoctrineDefinition> Map(ContentLoad load, IReadOnlyDictionary<AugmentDefId, TriggerDefinition> triggers) =>
        load.Entries<DoctrineDto>(Section)
            .Select(entry => ToDefinition(entry.Entry, entry.Fields, triggers))
            .ToDictionary(doctrine => doctrine.Id);

    private static DoctrineDefinition ToDefinition(DoctrineDto doctrine, EntryFields fields, IReadOnlyDictionary<AugmentDefId, TriggerDefinition> triggers) => new(
        Id: new DoctrineDefId(doctrine.Id),
        Name: fields.NonBlankText(nameof(doctrine.Name), doctrine.Name),
        Description: fields.NonBlankText(nameof(doctrine.Description), doctrine.Description),
        Triggers: fields.ResolveAll(nameof(doctrine.TriggerIds), doctrine.TriggerIds, id => new AugmentDefId(id), triggers));

    private sealed class DoctrineDto : ContentEntry
    {
        public string? Name { get; init; }
        public string? Description { get; init; }
        public List<string>? TriggerIds { get; init; }
    }
}
