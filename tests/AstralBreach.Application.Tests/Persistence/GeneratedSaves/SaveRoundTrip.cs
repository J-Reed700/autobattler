using AstralBreach.Application.Ports;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Meta;
using AstralBreach.Infrastructure.Persistence;

namespace AstralBreach.Application.Tests.Persistence.GeneratedSaves;

/// <summary>Loads a save through the production repository and writes what it loaded back out.</summary>
internal static class SaveRoundTrip
{
    /// <summary>
    /// Loads <paramref name="inputPath"/>; when it loads, saves the result to <paramref name="outputPath"/>. A meta
    /// profile loads against <paramref name="content"/>, the commanders and cosmetics it may name.
    /// </summary>
    /// <returns>The load status.</returns>
    public static SaveLoadStatus Resave(SaveFileKind kind, string inputPath, string outputPath, IContentDefinitions content) => kind switch
    {
        SaveFileKind.Run => ResaveRun(inputPath, outputPath),
        SaveFileKind.Meta => ResaveMeta(inputPath, outputPath, content),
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

    private static SaveLoadStatus ResaveMeta(string inputPath, string outputPath, IContentDefinitions content)
    {
        SaveLoadResult<MetaProfile> loaded = new JsonMetaRepository(inputPath).Load(content);
        if (loaded.IsLoaded)
        {
            new JsonMetaRepository(outputPath).Save(loaded.Value);
        }

        return loaded.Status;
    }
}
