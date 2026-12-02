using AstralBreach.Application.Services;
using AstralBreach.Domain.Primitives;
using AstralBreach.Infrastructure.Catalogs;
using AstralBreach.Infrastructure.Persistence;

namespace AstralBreach.Application.Tests.Persistence.SaveSweep;

/// <summary>
/// One player's runs, played in turn against one meta save kept the way the client keeps it: each finished run is
/// recorded, then the player dresses a commander in a cosmetic they own or takes one off. The meta save is reloaded
/// and checked (<see cref="MetaSaveCheck"/>) after each.
/// </summary>
internal sealed class SweepPlayer(IReadOnlyList<SweepRun> runs, JsonContentCatalog catalog, SweepReach reach)
{
    private const string MetaFileName = "meta.json";
    private const string RunFileName = "run.json";

    public void Play(string directory)
    {
        string metaPath = Path.Combine(directory, MetaFileName);
        MetaProgression meta = MetaProgression.Load(new JsonMetaRepository(metaPath), catalog).Progression;
        var sweep = new RunSweep(catalog, reach);
        for (int index = 0; index < runs.Count; index++)
        {
            RunSession ended = sweep.Play(runs[index], meta, Path.Combine(directory, RunFileName));
            meta.RecordFinishedRun(ended, DateTimeOffset.UnixEpoch.AddDays(index));
            ReloadMeta(meta, metaPath, $"{runs[index]}: after the run was recorded");
            Dress(meta, index);
            ReloadMeta(meta, metaPath, $"{runs[index]}: after a commander was dressed");
        }
    }

    /// <summary>Puts an owned cosmetic on a commander, and every third time takes it off again, the slot left empty.</summary>
    private void Dress(MetaProgression meta, int index)
    {
        IReadOnlyList<CosmeticDefId> owned = [.. meta.GetSnapshot().Cosmetics.UnlockedIds.OrderBy(static id => id.Value, StringComparer.Ordinal)];
        if (owned.Count == 0)
        {
            return;
        }

        IReadOnlyList<CommanderDefId> commanders = [.. catalog.Commanders.Keys.OrderBy(static id => id.Value, StringComparer.Ordinal)];
        CommanderDefId commander = commanders[index % commanders.Count];
        CosmeticDefId cosmetic = owned[index % owned.Count];
        meta.EquipCosmetic(commander, cosmetic);
        if (index % 3 == 2)
        {
            meta.ClearCosmetic(commander, catalog.GetCosmetic(cosmetic).Slot);
        }
    }

    private void ReloadMeta(MetaProgression meta, string metaPath, string when)
    {
        try
        {
            MetaSaveCheck.Reload(meta, metaPath, catalog);
        }
        catch (Exception failure)
        {
            throw new InvalidOperationException($"{when}, the meta save failed: {failure.Message}", failure);
        }

        reach.MetaSaveRestored();
    }
}
