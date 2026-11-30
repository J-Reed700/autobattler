using AstralBreach.Application.Ports;
using AstralBreach.Application.Validation;
using AstralBreach.Infrastructure.Catalogs;
using AstralBreach.TestSupport;

namespace AstralBreach.BalanceRunner.Tests.Support;

/// <summary>The content the game ships, loaded and validated once for the tests that look scenarios up in it.</summary>
internal static class ShippedCatalog
{
    public static readonly IContentCatalog Instance =
        ContentValidator.CreateDefault().ValidCatalog(JsonContentCatalog.LoadFromDirectory(Path.Combine(RepositoryRoot.Find(), "data")));
}
