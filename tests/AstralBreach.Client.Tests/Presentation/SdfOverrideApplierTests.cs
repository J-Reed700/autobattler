using AstralBreach.Client.Presentation;
using PixelForge.Imaging;

namespace AstralBreach.Client.Tests.Presentation;

public sealed class SdfOverrideApplierTests
{
    [Fact]
    public void ApplyIfPresentNoOpsCleanlyWhenOverrideFileIsMissing()
    {
        WithTempDir(tempDir =>
        {
            var canvas = new PixelCanvas(8, 8);
            canvas[2, 3] = new Rgba32(10, 20, 30, 255);

            bool applied = SdfOverrideApplier.ApplyIfPresent(canvas, "emblem", "nonexistent", "default", tempDir);
            Assert.False(applied);
            Assert.Equal(new Rgba32(10, 20, 30, 255), canvas[2, 3]);
        });
    }

    [Fact]
    public void ApplyIfPresentAppliesSixCharAndHexAlias()
    {
        WithTempDir(tempDir =>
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
                      "opacity": 1.0,
                      "blendMode": "normal",
                      "pixels": [
                        { "x": 1, "y": 1, "rgba": "#ff8020" },
                        { "x": 2, "y": 2, "hex": "#112233cc" }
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
            Assert.Equal(new Rgba32(0xff, 0x80, 0x20, 0xff), canvas[1, 1]);
            Assert.Equal(new Rgba32(0x11, 0x22, 0x33, 0xcc), canvas[2, 2]);
        });
    }

    [Fact]
    public void ApplyIfPresentThrowsOnInvalidAlphaHex()
    {
        WithTempDir(tempDir =>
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
                      "opacity": 1.0,
                      "blendMode": "normal",
                      "pixels": [{ "x": 3, "y": 3, "rgba": "#ff8020zz" }]
                    }
                  ]
                }
              }
            }
            """;
            File.WriteAllText(Path.Combine(tempDir, "emblem_map_icon_shop.pfo.json"), json);

            var canvas = new PixelCanvas(8, 8);
            Assert.Throws<InvalidDataException>(() =>
                SdfOverrideApplier.ApplyIfPresent(canvas, "emblem", "map_icon_shop", "default", tempDir));
        });
    }

    [Fact]
    public void ApplyIfPresentThrowsWhenExplicitRootIsMissing()
    {
        string missingDir = Path.Combine(Path.GetTempPath(), $"pfo-missing-{Guid.NewGuid():N}");
        var canvas = new PixelCanvas(8, 8);

        Assert.Throws<DirectoryNotFoundException>(() =>
            SdfOverrideApplier.ApplyIfPresent(canvas, "emblem", "map_icon_shop", "default", missingDir));
    }

    private const string BackdropBlendJson = """
        {
          "schemaVersion": 1,
          "assetKind": "backdrop",
          "unitId": "bg_void",
          "tiers": {
            "near": {
              "rgbaLayers": [
                {
                  "id": "hidden",
                  "visible": false,
                  "opacity": 1.0,
                  "blendMode": "normal",
                  "pixels": [{ "x": 0, "y": 0, "rgba": "#ffffff" }]
                },
                {
                  "id": "mult",
                  "visible": true,
                  "opacity": 1.0,
                  "blendMode": "multiply",
                  "pixels": [{ "x": 1, "y": 1, "rgba": "#808080" }]
                },
                {
                  "id": "add",
                  "visible": true,
                  "opacity": 1.0,
                  "blendMode": "add",
                  "pixels": [{ "x": 2, "y": 2, "rgba": "#141414" }]
                },
                {
                  "id": "screen",
                  "visible": true,
                  "opacity": 0.5,
                  "blendMode": "screen",
                  "pixels": [{ "x": 3, "y": 3, "rgba": "#646464" }]
                }
              ]
            }
          }
        }
        """;

    [Fact]
    public void ApplyIfPresentRespectsBlendModesVisibilityOpacityAndNonDefaultTiers()
    {
        WithTempDir(tempDir =>
        {
            File.WriteAllText(Path.Combine(tempDir, "backdrop_bg_void.pfo.json"), BackdropBlendJson);

            var canvas = new PixelCanvas(8, 8);
            canvas[0, 0] = new Rgba32(10, 20, 30, 255);
            canvas[1, 1] = new Rgba32(200, 100, 50, 255);
            canvas[2, 2] = new Rgba32(100, 120, 140, 255);
            canvas[3, 3] = new Rgba32(100, 100, 100, 255);

            bool applied = SdfOverrideApplier.ApplyIfPresent(canvas, "backdrop", "bg_void", "near", tempDir);

            Assert.True(applied);
            Assert.Equal(new Rgba32(10, 20, 30, 255), canvas[0, 0]);
            Assert.InRange(canvas[1, 1].R, (byte)99, (byte)102);
            Assert.Equal(new Rgba32(120, 140, 160, 255), canvas[2, 2]);
            Assert.InRange(canvas[3, 3].R, (byte)148, (byte)153);
        });
    }

    [Fact]
    public void ApplyIfPresentThrowsOnUnknownBlendMode()
    {
        WithTempDir(tempDir =>
        {
            string json = """
            {
              "schemaVersion": 1,
              "assetKind": "emblem",
              "unitId": "map_icon_shop",
              "tiers": {
                "default": {
                  "rgbaLayers": [
                    {
                      "id": "bad",
                      "visible": true,
                      "opacity": 1.0,
                      "blendMode": "overlay_unknown",
                      "pixels": [{ "x": 1, "y": 1, "rgba": "#ffffff" }]
                    }
                  ]
                }
              }
            }
            """;
            File.WriteAllText(Path.Combine(tempDir, "emblem_map_icon_shop.pfo.json"), json);

            var canvas = new PixelCanvas(8, 8);
            Assert.Throws<InvalidDataException>(() =>
                SdfOverrideApplier.ApplyIfPresent(canvas, "emblem", "map_icon_shop", "default", tempDir));
        });
    }

    [Theory]
    [InlineData("../evil", "shop")]
    [InlineData("emblem.bad", "shop")]
    [InlineData("emblem/sub", "shop")]
    [InlineData("emblem", "../secret")]
    [InlineData("emblem", "bad.key")]
    [InlineData("emblem", "a\\b")]
    public void ApplyIfPresentRejectsPathTraversalOnKindAndKey(string kind, string key)
    {
        WithTempDir(tempDir =>
        {
            var canvas = new PixelCanvas(8, 8);
            Assert.Throws<ArgumentException>(() =>
                SdfOverrideApplier.ApplyIfPresent(canvas, kind, key, "default", tempDir));
        });
    }

    private static void WithTempDir(Action<string> action)
    {
        string tempDir = Path.Combine(Path.GetTempPath(), $"pfo-test-{Guid.NewGuid():N}");
        Directory.CreateDirectory(tempDir);
        try
        {
            action(tempDir);
        }
        finally
        {
            Directory.Delete(tempDir, recursive: true);
        }
    }
}
