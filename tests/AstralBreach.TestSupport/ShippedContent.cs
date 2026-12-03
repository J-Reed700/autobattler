using AstralBreach.Application.Validation;
using AstralBreach.Infrastructure.Catalogs;

namespace AstralBreach.TestSupport;

/// <summary>The game's real content: the repository's <c>data/</c> folder, loaded and validated once for every test project.</summary>
public static class ShippedContent
{
    /// <summary>The folder the loader reads the content files from.</summary>
    public static string DataDirectory => Path.Combine(RepositoryRoot.Find(), "data");

    /// <summary>The shipped catalog, which the validator has found clean. It is immutable, so tests share it.</summary>
    public static JsonContentCatalog Catalog { get; } = ContentValidator.CreateDefault().ValidCatalog(JsonContentCatalog.LoadFromDirectory(DataDirectory));
}
