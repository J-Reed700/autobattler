namespace AstralBreach.Infrastructure.Catalogs;

/// <summary>Checks the IDs a content file gives its entries, before the entries are mapped.</summary>
internal static class ContentFileIds
{
    /// <exception cref="InvalidDataException">
    /// An ID is blank or repeated; the message names the file and the entry by its JSON path, e.g. <c>$[5]</c>.
    /// </exception>
    public static void Check(string path, IReadOnlyList<string?> ids)
    {
        // Mapping into dictionaries would silently keep only the last entry for a repeated ID.
        var firstIndexOf = new Dictionary<string, int>(StringComparer.Ordinal);
        for (int i = 0; i < ids.Count; i++)
        {
            string? id = ids[i];

            // A blank ID names nothing. The ID type refuses it too, but only this check knows which file it is in.
            if (string.IsNullOrWhiteSpace(id))
            {
                throw new InvalidDataException($"Blank id in content file {path} at $[{i}].");
            }

            if (!firstIndexOf.TryAdd(id, i))
            {
                throw new InvalidDataException(
                    $"Duplicate id '{id}' in content file {path} at $[{i}]; the entry at $[{firstIndexOf[id]}] has it too.");
            }
        }
    }
}
