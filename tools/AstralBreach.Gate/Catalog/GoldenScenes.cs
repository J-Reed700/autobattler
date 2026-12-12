using System.Collections.Immutable;
using AstralBreach.Gate.Repository;

namespace AstralBreach.Gate.Catalog;

/// <summary>
/// Asks the client goldens script, which owns where scenes and goldens live, for its scenes, so the gate makes one
/// step of each and a new scene is checked without anyone listing it.
/// </summary>
internal static class GoldenScenes
{
    private const string ListOption = "--list";

    public static ImmutableArray<GoldenScene> Load(string repositoryRoot) =>
        Parse(CapturedProcess.Run("bash", repositoryRoot, [GodotScripts.ClientGoldens, ListOption]));

    /// <summary>Reads the script's listing: one "&lt;Scene&gt;\t&lt;golden path&gt;" line per scene.</summary>
    public static ImmutableArray<GoldenScene> Parse(string listing)
    {
        ArgumentNullException.ThrowIfNull(listing);
        ImmutableArray<GoldenScene> scenes = [.. listing.Split('\n', StringSplitOptions.RemoveEmptyEntries).Select(Scene)];
        return scenes.IsEmpty ? throw new GateException($"{GodotScripts.ClientGoldens} {ListOption} named no scenes.") : scenes;
    }

    private static GoldenScene Scene(string line)
    {
        string[] fields = line.Split('\t');
        return fields.Length == 2 && fields[0].Length > 0 && fields[1].Length > 0
            ? new GoldenScene(fields[0], fields[1])
            : throw new GateException($"{GodotScripts.ClientGoldens} {ListOption} printed '{line}', not '<Scene>\\t<golden path>'.");
    }
}
