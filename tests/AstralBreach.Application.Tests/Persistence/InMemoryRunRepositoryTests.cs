using AstralBreach.Application.Ports;
using AstralBreach.Application.Services;
using AstralBreach.Domain.Primitives;
using AstralBreach.Infrastructure.Catalogs;
using AstralBreach.Infrastructure.Persistence;
using AstralBreach.TestSupport;

namespace AstralBreach.Application.Tests.Persistence;

public sealed class InMemoryRunRepositoryTests
{
    [Fact]
    public void ASavedRunLoadsBack()
    {
        SavedRun saved = AStartedRun();
        var repository = new InMemoryRunRepository();

        repository.Save(saved);
        SaveLoadResult<SavedRun> result = repository.Load();

        Assert.True(result.IsLoaded, result.Diagnostic);
        Assert.Same(saved, result.Value);
        Assert.Same(saved, repository.Latest);
    }

    [Fact]
    public void ADeletedSaveIsNotFound()
    {
        InMemoryRunRepository repository = InMemoryRunRepository.Holding(AStartedRun());

        repository.DeleteSave();

        Assert.Equal(SaveLoadStatus.NotFound, repository.Load().Status);
    }

    [Fact]
    public void AnEmptyStoreIsNotFoundAndHasNoLatestSave()
    {
        var repository = new InMemoryRunRepository();

        Assert.Equal(SaveLoadStatus.NotFound, repository.Load().Status);
        Assert.Throws<InvalidOperationException>(() => repository.Latest);
    }

    private static SavedRun AStartedRun()
    {
        JsonContentCatalog catalog = ShippedContent.Catalog;
        var store = new InMemoryRunRepository();
        _ = RunSession.StartNewRun(
            new NewRunRequest(new CommanderDefId("vaelis"), BattleModeKind.TacticalClash, Seed: 4242UL, BreachDepth: 0),
            catalog,
            new BattleFactory(catalog),
            store);
        return store.Latest;
    }
}
