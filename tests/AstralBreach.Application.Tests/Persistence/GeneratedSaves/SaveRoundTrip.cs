using AstralBreach.Application.Ports;
using AstralBreach.Domain.Meta;
using AstralBreach.Infrastructure.Persistence;

namespace AstralBreach.Application.Tests.Persistence.GeneratedSaves;

/// <summary>Loads a save through the production repository and writes what it loaded back out.</summary>
internal static class SaveRoundTrip
{
    /// <summary>Loads <paramref name="inputPath"/>; when it loads, saves the result to <paramref name="outputPath"/>.</summary>
    /// <returns>The load status.</returns>
    public static SaveLoadStatus Resave(SaveFileKind kind, string inputPath, string outputPath) => kind switch
    {
        SaveFileKind.Run => ResaveRun(inputPath, outputPath),
        SaveFileKind.Meta => ResaveMeta(inputPath, outputPath),
        _ => throw new ArgumentOutOfRangeException(nameof(kind), kind, "Unknown save file kind.")
    };

    private static SaveLoadStatus ResaveRun(string inputPath, string outputPath)
    {
        SaveLoadResult<SavedRun> loaded = new JsonRunRepository(inputPath).Load();
        if (loaded.IsLoaded)
        {
            new JsonRunRepository(outputPath).Save(loaded.Value);
        }

        return loaded.Status;
    }

    private static SaveLoadStatus ResaveMeta(string inputPath, string outputPath)
    {
        SaveLoadResult<MetaProfile> loaded = new JsonMetaRepository(inputPath).Load();
        if (loaded.IsLoaded)
        {
            new JsonMetaRepository(outputPath).Save(loaded.Value);
        }

        return loaded.Status;
    }
}
