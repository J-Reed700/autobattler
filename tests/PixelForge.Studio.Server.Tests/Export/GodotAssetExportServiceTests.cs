using PixelForge.Studio.Server.Export;

namespace PixelForge.Studio.Server.Tests.Export;

/// <summary>The files an export lists: one per output of the pack, for every unit.</summary>
public sealed class GodotAssetExportServiceTests
{
    [Fact]
    public void EveryUnitsFilesAreListedInPackOrder()
    {
        SpriteManifestUnit[] units = [UnitWithAllFiles("knight"), UnitWithAllFiles("archer")];

        List<string> files = GodotAssetExportService.CollectOrderedFiles(units);

        Assert.Equal(
            [.. units.SelectMany(unit => GodotPackLayout.Outputs.Select(output => unit.Files[output.ManifestKey]))],
            files);
    }

    [Fact]
    public void AUnitMissingAFileOfThePackIsReported()
    {
        SpriteManifestUnit complete = UnitWithAllFiles("knight");
        string missingKey = GodotPackLayout.Outputs[0].ManifestKey;
        var missing = new SpriteManifestUnit
        {
            UnitId = "archer",
            Files = complete.Files.Where(file => file.Key != missingKey).ToDictionary(file => file.Key, file => file.Value),
        };

        Assert.Throws<InvalidDataException>(() => GodotAssetExportService.CollectOrderedFiles([complete, missing]));
    }

    private static SpriteManifestUnit UnitWithAllFiles(string unitId) => new()
    {
        UnitId = unitId,
        Files = GodotPackLayout.Outputs.ToDictionary(output => output.ManifestKey, output => $"{unitId}_{output.ManifestKey}.png"),
    };
}
