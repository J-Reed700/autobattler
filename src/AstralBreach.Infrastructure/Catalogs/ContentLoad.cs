using AstralBreach.Application.Ports;
using AstralBreach.Infrastructure.Catalogs.Effects;

namespace AstralBreach.Infrastructure.Catalogs;

/// <summary>
/// One load of the content files in a directory. The section mappers read their files through it, and every
/// problem they find, in their entries' fields or effect lists, is collected here in the order found, so the load
/// reports them all at once.
/// </summary>
internal sealed class ContentLoad
{
    private readonly string _directory;
    private readonly List<ContentProblem> _problems = [];

    public ContentLoad(string directory)
    {
        _directory = directory;
        Effects = new EffectJsonReader(_problems);
    }

    /// <summary>Every problem the mappers have found so far.</summary>
    public IReadOnlyList<ContentProblem> Problems => _problems;

    /// <summary>Reads the effect lists of the entries, reporting into this load's problems.</summary>
    public EffectJsonReader Effects { get; }

    /// <summary>Records a problem discovered during this load.</summary>
    public void Report(ContentProblemKind kind, string at, string value) => _problems.Add(new ContentProblem(kind, at, value));

    /// <summary>
    /// The entries of the file that fills <paramref name="section"/>, in file order, each with its fields, which
    /// report into this load's problems under the entry's location, e.g. <c>cards.json: Cards[card_x]</c>, starting
    /// with the keys the entry does not have.
    /// </summary>
    /// <exception cref="FileNotFoundException">The file is missing.</exception>
    /// <exception cref="InvalidDataException">The file, or an entry in it, cannot be read (see <see cref="ContentFiles.ReadList{T}"/>).</exception>
    public IEnumerable<(TEntry Entry, EntryFields Fields)> Entries<TEntry>(string section)
        where TEntry : ContentEntry =>
        ContentFiles.ReadList<TEntry>(Path.Combine(_directory, ContentFiles.BySection[section]))
            .Select(entry => (entry, EntryFields.Of(ContentFiles.Owner(section, entry.Id), entry, _problems)));
}
