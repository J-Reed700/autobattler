using AstralBreach.Application.Ports;
using AstralBreach.Application.Services;
using AstralBreach.Infrastructure.Catalogs;
using AstralBreach.Infrastructure.Persistence;

namespace AstralBreach.Application.Tests.Persistence.GeneratedSaves;

/// <summary>Restores a run save file the way the title screen (Inspect) and its Continue button (Resume) do.</summary>
internal static class RunSaveRestore
{
    public static SaveLoadResult<ResumableRun> Inspect(JsonContentCatalog catalog, string path) =>
        SavedRunResumer.Inspect(catalog, new BattleFactory(catalog), new JsonRunRepository(path));

    public static SaveLoadResult<RunSession> Resume(JsonContentCatalog catalog, string path) =>
        SavedRunResumer.Resume(catalog, new BattleFactory(catalog), new JsonRunRepository(path), TestHelpers.NewPlayer(catalog));
}
