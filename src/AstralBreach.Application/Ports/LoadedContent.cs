namespace AstralBreach.Application.Ports;

/// <summary>
/// What loading content produced: the catalog, what the source could not turn into definitions, and where each
/// section of the catalog was read from. A definition with a load problem is loaded without the broken part, so
/// the catalog is held back: only the content validator reads it, and hands it out once it finds it clean.
/// </summary>
public sealed class LoadedContent<TCatalog>
    where TCatalog : IContentCatalog
{
    /// <param name="catalog">The definitions that loaded.</param>
    /// <param name="problems">What the source could not load, such as an effect field it does not know.</param>
    /// <param name="sources">
    /// Where each section came from, by its <see cref="Domain.Content.IContentDefinitions"/> property name, e.g.
    /// <c>Cards</c> to <c>cards.json</c>; every problem location starts with it.
    /// </param>
    public LoadedContent(TCatalog catalog, IReadOnlyList<ContentProblem> problems, IReadOnlyDictionary<string, string> sources)
    {
        ArgumentNullException.ThrowIfNull(catalog);
        Catalog = catalog;
        Problems = problems ?? throw new ArgumentNullException(nameof(problems));
        Sources = sources ?? throw new ArgumentNullException(nameof(sources));
    }

    /// <summary>What the source could not load, such as an effect field it does not know.</summary>
    public IReadOnlyList<ContentProblem> Problems { get; }

    /// <summary>Where each section came from, by its property name; every problem location starts with it.</summary>
    public IReadOnlyDictionary<string, string> Sources { get; }

    /// <summary>
    /// The definitions that loaded, possibly without broken parts. Internal so that nothing outside the
    /// validator's assembly can run on them unchecked; the game takes them from
    /// <see cref="Validation.ContentValidator.ValidCatalog{TCatalog}"/>.
    /// </summary>
    internal TCatalog Catalog { get; }
}
