namespace AstralBreach.Infrastructure.Catalogs;

/// <summary>Checks the IDs a content file gives its entries, before the entries are mapped.</summary>
internal static class ContentFileIds
{
    /// <exception cref="InvalidDataException">An ID is blank or repeated; the message names the file.</exception>
    public static void Check(string path, IEnumerable<string?> ids)
    {
        // Mapping into dictionaries would silently keep only the last entry for a repeated ID.
        var seenIds = new HashSet<string>(StringComparer.Ordinal);
        foreach (string? id in ids)
        {
            // A blank ID names nothing. The ID type refuses it too, but only this check knows which file it is in.
            if (string.IsNullOrWhiteSpace(id))
            {
                throw new InvalidDataException($"Blank id in content file {path}.");
            }

            if (!seenIds.Add(id))
            {
                throw new InvalidDataException($"Duplicate id '{id}' in content file {path}.");
            }
        }
    }
}
