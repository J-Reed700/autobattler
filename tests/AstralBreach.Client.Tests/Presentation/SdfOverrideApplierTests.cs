using AstralBreach.Client.Presentation;
using PixelForge.Imaging;

namespace AstralBreach.Client.Tests.Presentation;

public sealed class SdfOverrideApplierTests
{
    [Fact]
    public void ApplyIfPresentNoOpsCleanlyWhenOverrideFileIsMissing()
    {
        string tempDir = Path.Combine(Path.GetTempPath(), $"pfo-missing-{Guid.NewGuid():N}");
        Directory.CreateDirectory(tempDir);
        try
        {
            var canvas = new PixelCanvas(8, 8);
            canvas[2, 3] = new Rgba32(10, 20, 30, 255);

            bool applied = SdfOverrideApplier.ApplyIfPresent(canvas, "emblem", "nonexistent", "default", tempDir);
            Assert.False(applied);
            Assert.Equal(new Rgba32(10, 20, 30, 255), canvas[2, 3]);
        }
        finally
        {
            Directory.Delete(tempDir, recursive: true);
        }
    }

    [Fact]
    public void ApplyIfPresentAppliesVisibleRgbaOverridePixels()
    {
        string tempDir = Path.Combine(Path.GetTempPath(), $"pfo-valid-{Guid.NewGuid():N}");
        Directory.CreateDirectory(tempDir);
        try
        {
            string json = """
            {
              "schemaVersion": 1,
              "assetKind": "emblem",
              "unitId": "map_icon_shop",
              "tiers": {
                "standard": {
                  "rgbaLayers": [
                    {
                      "id": "rgba-1",
                      "name": "Polish",
                      "visible": true,
                      "locked": false,
                      "opacity": 1.0,
                      "blendMode": "normal",
                      "pixels": [
                        { "x": 3, "y": 4, "rgba": "#ff8020ff" }
                      ]
                    }
                  ]
                }
              }
            }
            """;
            File.WriteAllText(Path.Combine(tempDir, "emblem_map_icon_shop.pfo.json"), json);

            var canvas = new PixelCanvas(8, 8);
            bool applied = SdfOverrideApplier.ApplyIfPresent(canvas, "emblem", "map_icon_shop", "default", tempDir);

            Assert.True(applied);
            Assert.Equal(new Rgba32(0xff, 0x80, 0x20, 0xff), canvas[3, 4]);
        }
        finally
        {
            Directory.Delete(tempDir, recursive: true);
        }
    }
}
