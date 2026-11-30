using AstralBreach.Application.Ports;
using AstralBreach.Application.Tests.Persistence.GeneratedSaves;

namespace AstralBreach.Application.Tests.Persistence;

/// <summary>
/// Fitness test for "a bad save is reported, never thrown" (ARCHITECTURE.md §2), at the repositories. Every
/// kind of structural and value damage <see cref="JsonTreeVariants"/> knows, on every generic path of the
/// generated saves, must load to a result without throwing; and a damaged file that loads must save without
/// throwing to a file that loads too, because a save the game accepts must never turn into one it rejects
/// (and, for the meta profile, moves aside, losing all progress) on the next save.
/// </summary>
public sealed class DamagedSaveTests : IDisposable
{
    private const string VariantFileName = "variant.json";
    private const string ResavedFileName = "resaved.json";
    private const string ReloadedFileName = "reloaded.json";

    private readonly TempSaveDirectory _directory = new();

    public void Dispose() => _directory.Dispose();

    /// <summary>
    /// One variant per file kind and damage shape: the same damage on every element of a list, or in every
    /// save, exercises the same reader code, and keeping them all would take ten times as long.
    /// </summary>
    public static TheoryData<string, string> Variants()
    {
        var data = new TheoryData<string, string>();
        var seen = new HashSet<(SaveFileKind Kind, string Shape)>();
        foreach (GeneratedSave save in GeneratedSaveSet.All)
        {
            foreach (JsonTreeVariant variant in JsonTreeVariants.All(save.Root()))
            {
                if (seen.Add((save.Kind, variant.Shape)))
                {
                    data.Add(save.Name, variant.Name);
                }
            }
        }

        return data;
    }

    [Theory]
    [MemberData(nameof(Variants))]
    public void DamagedSaveIsReportedAndWhatLoadsResavesLoadably(string saveName, string variant)
    {
        GeneratedSave save = GeneratedSaveSet.Named(saveName);
        string input = _directory.PathFor(VariantFileName);
        string resaved = _directory.PathFor(ResavedFileName);
        File.WriteAllText(input, JsonTreeVariants.Apply(save.Root(), variant).ToJsonString());

        // Resave loads and saves only what loaded; a throw from either fails the row.
        SaveLoadStatus status = SaveRoundTrip.Resave(save.Kind, input, resaved);

        if (status == SaveLoadStatus.Loaded)
        {
            Assert.Equal(SaveLoadStatus.Loaded, SaveRoundTrip.Resave(save.Kind, resaved, _directory.PathFor(ReloadedFileName)));
        }
    }
}
