using System.Collections.Immutable;

namespace AstralBreach.Domain.Content;

/// <summary>
/// The order content is drawn in: by ID, compared ordinally. A seeded pick indexes into a pool, so the pool's order
/// decides what a seed draws; a fixed order keeps a seed drawing the same whatever order the content was loaded in.
/// </summary>
public static class ContentOrder
{
    public static ImmutableArray<T> ById<T>(IEnumerable<T> definitions, Func<T, string> idValue) =>
        [.. definitions.OrderBy(idValue, StringComparer.Ordinal)];
}
