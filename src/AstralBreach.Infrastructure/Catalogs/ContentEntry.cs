namespace AstralBreach.Infrastructure.Catalogs;

/// <summary>
/// An entry of a content file, as the serializer reads it: every entry is known by its ID. An entry without one
/// cannot be placed in the catalog, so a left-out ID stops the read, naming the file and the entry's JSON path, as
/// <see cref="ContentFileIds"/> does for a blank or repeated one. Every other key is read as nullable, so its
/// mapper reports one left out as a problem.
/// </summary>
internal abstract class ContentEntry : KeyCheckedObject
{
    public required string Id { get; init; }
}
