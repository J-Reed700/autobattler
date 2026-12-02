using AstralBreach.Application.Validation;
using AstralBreach.Infrastructure.Catalogs;
using AstralBreach.TestSupport;

namespace AstralBreach.Client.Tests;

/// <summary>The game's real content, read from the repository's <c>data/</c> folder and validated.</summary>
internal static class TestContent
{
    public static JsonContentCatalog LoadCatalog() =>
        ContentValidator.CreateDefault().ValidCatalog(JsonContentCatalog.LoadFromDirectory(Path.Combine(RepositoryRoot.Find(), "data")));
}
