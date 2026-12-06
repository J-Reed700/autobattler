using System.Text.Json;
using AstralBreach.Client.Presentation;
using AstralBreach.TestSupport;

namespace AstralBreach.Client.Tests.Presentation;

/// <summary>The unit forge's export manifest, as the client ships it, against the baked files beside it.</summary>
public sealed class BakedUnitManifestTests
{
    private const string ResPrefix = "res://";

    private static readonly string ClientDirectory = Path.Combine(RepositoryRoot.Find(), "src", "AstralBreach.Client");

    [Fact]
    public void EveryUnitTheManifestNamesHasItsThreePortraitsAndItsStripUnderExactlyItsId()
    {
        // Listed by name, not probed with File.Exists, which ignores case on macOS and would pass a file Linux misses.
        string unitsDirectory = Path.GetDirectoryName(OnDisk(UnitForgeAssetPaths.ManifestResPath))!;
        HashSet<string> files = Directory.GetFiles(unitsDirectory).Select(Path.GetFileName).ToHashSet(StringComparer.Ordinal)!;

        IReadOnlyList<string> ids = ManifestIds();

        Assert.NotEmpty(ids);
        Assert.All(ids, id => Assert.All(
            [.. Enumerable.Range(1, 3).Select(tier => UnitForgeAssetPaths.PortraitResPath(id, tier)), UnitForgeAssetPaths.StripResPath(id)],
            resPath => Assert.Contains(Path.GetFileName(OnDisk(resPath)), files)));
    }

    [Fact]
    public void EveryUnitTheManifestNamesHasItsThreeCutoutsUnderExactlyItsId()
    {
        string unitsDirectory = Path.GetDirectoryName(OnDisk(UnitForgeAssetPaths.ManifestResPath))!;
        HashSet<string> files = Directory.GetFiles(unitsDirectory).Select(Path.GetFileName).ToHashSet(StringComparer.Ordinal)!;

        IReadOnlyList<string> ids = ManifestIds();

        Assert.NotEmpty(ids);
        Assert.All(ids, id => Assert.All(
            Enumerable.Range(1, 3).Select(tier => UnitForgeAssetPaths.CutoutResPath(id, tier)),
            resPath => Assert.Contains(Path.GetFileName(OnDisk(resPath)), files)));
    }

    [Fact]
    public void TheManifestNamesEachUnitOnceRegardlessOfCase()
    {
        IReadOnlyList<string> ids = ManifestIds();

        Assert.Equal(ids.Count, ids.Distinct(StringComparer.OrdinalIgnoreCase).Count());
    }

    [Fact]
    public void TheManifestMatchesShippedContentUnitsOneToOneWithNoOrphanedPngs()
    {
        HashSet<string> expected = ShippedContent.Catalog.Units.Keys.Select(id => id.Value).ToHashSet(StringComparer.Ordinal);
        HashSet<string> actual = ManifestIds().ToHashSet(StringComparer.Ordinal);

        Assert.Empty(expected.Except(actual, StringComparer.Ordinal));
        Assert.Empty(actual.Except(expected, StringComparer.Ordinal));

        string unitsDirectory = Path.GetDirectoryName(OnDisk(UnitForgeAssetPaths.ManifestResPath))!;
        HashSet<string> expectedFiles = actual
            .SelectMany(id => Enumerable.Range(1, 3)
                .Select(tier => Path.GetFileName(OnDisk(UnitForgeAssetPaths.PortraitResPath(id, tier))))
                .Concat(Enumerable.Range(1, 3)
                    .Select(tier => Path.GetFileName(OnDisk(UnitForgeAssetPaths.CutoutResPath(id, tier)))))
                .Append(Path.GetFileName(OnDisk(UnitForgeAssetPaths.StripResPath(id)))))
            .ToHashSet(StringComparer.Ordinal);
        string[] actualPngs = [.. Directory.GetFiles(unitsDirectory, "*.png").Select(Path.GetFileName).OfType<string>()];
        Assert.All(actualPngs, file => Assert.Contains(file, expectedFiles));
    }

    private static IReadOnlyList<string> ManifestIds()
    {
        using JsonDocument manifest = JsonDocument.Parse(File.ReadAllText(OnDisk(UnitForgeAssetPaths.ManifestResPath)));
        return [.. manifest.RootElement.GetProperty("units").EnumerateArray().Select(unit => unit.GetProperty("unitId").GetString()!)];
    }

    private static string OnDisk(string resPath) => Path.Combine(ClientDirectory, resPath[ResPrefix.Length..]);
}
