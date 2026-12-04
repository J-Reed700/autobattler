using AstralBreach.Application.Ports;
using AstralBreach.Application.Validation;
using AstralBreach.Infrastructure.Catalogs;

namespace AstralBreach.TestSupport;

/// <summary>The game's real content: the repository's <c>data/</c> folder, loaded and validated once for every test project.</summary>
public static class ShippedContent
{
    private static readonly (JsonContentCatalog Catalog, IReadOnlyDictionary<string, string> Sources) Validated = LoadValid();

    /// <summary>The folder the loader reads the content files from.</summary>
    public static string DataDirectory => Path.Combine(RepositoryRoot.Find(), "data");

    /// <summary>The shipped catalog, which the validator has found clean. It is immutable, so tests share it.</summary>
    public static JsonContentCatalog Catalog => Validated.Catalog;

    /// <summary>Where the loader reads each section of the shipped content from.</summary>
    public static IReadOnlyDictionary<string, string> Sources => Validated.Sources;

    private static (JsonContentCatalog Catalog, IReadOnlyDictionary<string, string> Sources) LoadValid()
    {
        LoadedContent<JsonContentCatalog> loaded = JsonContentCatalog.LoadFromDirectory(DataDirectory);
        return (ContentValidator.CreateDefault().ValidCatalog(loaded), loaded.Sources);
    }
}
