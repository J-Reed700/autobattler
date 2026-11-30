namespace AstralBreach.Infrastructure.Persistence;

/// <summary>Maps lists of save DTOs to the Domain.</summary>
internal static class SaveDtoLists
{
    /// <summary>
    /// The serializer's null checks stop at members, so a null element (e.g. <c>"deck": [null]</c>) reaches the
    /// mapper and is rejected here, where it is reported as a corrupt save instead of failing mid-run.
    /// </summary>
    /// <exception cref="InvalidDataException">The list contains a null element.</exception>
    public static List<T> ToDomain<TDto, T>(IReadOnlyList<TDto?> items, Func<TDto, T> toDomain, string listName)
        where TDto : class
    {
        ArgumentNullException.ThrowIfNull(items);
        ArgumentNullException.ThrowIfNull(toDomain);
        var mapped = new List<T>(items.Count);
        foreach (TDto? item in items)
        {
            mapped.Add(item is null
                ? throw new InvalidDataException($"Save has a null entry in {listName}.")
                : toDomain(item));
        }

        return mapped;
    }
}
