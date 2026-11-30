using AstralBreach.Infrastructure.Catalogs;
using AstralBreach.TestSupport;

namespace AstralBreach.Client.Tests;

/// <summary>The game's real content, read from the repository's <c>data/</c> folder.</summary>
internal static class TestContent
{
    public static JsonContentCatalog LoadCatalog() => JsonContentCatalog.LoadFromDirectory(Path.Combine(RepositoryRoot.Find(), "data"));
}
