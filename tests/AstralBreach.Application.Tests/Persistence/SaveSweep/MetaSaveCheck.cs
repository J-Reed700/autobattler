using AstralBreach.Application.Ports;
using AstralBreach.Application.Services;
using AstralBreach.Domain.Meta;
using AstralBreach.Infrastructure.Persistence;

namespace AstralBreach.Application.Tests.Persistence.SaveSweep;

/// <summary>Loads the meta save the way the game does at startup, and checks that it is the progress that was saved.</summary>
internal static class MetaSaveCheck
{
    /// <summary>
    /// The save loads, shows what <paramref name="live"/> shows, and saving what loaded writes the same bytes again.
    /// </summary>
    public static void Reload(MetaProgression live, string metaPath, IContentCatalog catalog)
    {
        ArgumentNullException.ThrowIfNull(live);
        var repository = new JsonMetaRepository(metaPath);
        string written = File.ReadAllText(metaPath);
        MetaProgressionLoad load = MetaProgression.Load(repository, catalog);
        Assert.True(load.SaveStatus == SaveLoadStatus.Loaded, $"The meta save was refused: {load.SaveStatus}: {load.Diagnostic}");
        Assert.Equivalent(live.GetSnapshot(), load.Progression.GetSnapshot(), strict: true);

        MetaProfile loaded = repository.Load(catalog).Value!;
        repository.Save(loaded);
        Assert.True(string.Equals(written, File.ReadAllText(metaPath), StringComparison.Ordinal), "The loaded profile saved different bytes.");
    }
}
