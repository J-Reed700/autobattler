using PixelForge.Studio.Server.Imaging;
using PixelForge.Studio.Server.PixelOverrides;
using PixelForge.Studio.Server.Web;

namespace PixelForge.Studio.Server.Tests.PixelOverrides;

/// <summary>Tests for override persistence, SDF tier migration, and RGBA blending.</summary>
public sealed class OverrideRoundTripTests : IDisposable
{
    private readonly string _tempRoot;
    private readonly StudioPaths _paths;
    private readonly OverrideStore _store;
    private readonly OverrideMigrator _migrator;

    /// <summary>Initializes an isolated temp directory for override store tests.</summary>
    public OverrideRoundTripTests()
    {
        _tempRoot = Path.Combine(Path.GetTempPath(), $"pfs_pfo_{Guid.NewGuid():N}");
        Directory.CreateDirectory(Path.Combine(_tempRoot, "art", "unitforge", "overrides"));
        Directory.CreateDirectory(Path.Combine(_tempRoot, "data", "art_overrides"));
        _paths = new StudioPaths(_tempRoot);
        _store = new OverrideStore(_paths);
        _migrator = new OverrideMigrator(_store);
    }

    /// <summary>Removes temporary override test files.</summary>
    public void Dispose()
    {
        if (Directory.Exists(_tempRoot))
        {
            Directory.Delete(_tempRoot, recursive: true);
        }
    }

    /// <summary>Round-trips SDF backdrop overrides while preserving sky/far/near tiers.</summary>
    [Fact]
    public void StoreAndMigratorPreserveBackdropSdfTiers()
    {
        OverrideDocument doc = new()
        {
            AssetKind = "backdrop",
            UnitId = "void_arena",
            Tiers = new(StringComparer.OrdinalIgnoreCase)
            {
                ["near"] = new PfoTierData
                {
                    CanvasSize = new CanvasSize(64, 64),
                    RgbaLayers =
                    [
                        new PfoRgbaLayer
                        {
                            Pixels = [new PfoRgbaPixel { X = 10, Y = 12, Rgba = "#112233ff" }],
                        },
                    ],
                },
            },
        };

        _store.Save("void_arena", doc, "backdrop");
        OverrideDocument? aligned = _migrator.AlignTier(
            "void_arena",
            new AlignOverridesRequest { Tier = "near", Dx = 2, Dy = -3 },
            "backdrop");

        Assert.NotNull(aligned);
        Assert.True(aligned.Tiers.ContainsKey("near"));
        Assert.False(aligned.Tiers.ContainsKey("standard"));
        PfoRgbaPixel shifted = Assert.Single(aligned.Tiers["near"].RgbaLayers[0].Pixels);
        Assert.Equal(12, shifted.X);
        Assert.Equal(9, shifted.Y);
    }

    /// <summary>Round-trips nullable posePhase on UnitForge overrides.</summary>
    [Fact]
    public void StorePreservesNullablePosePhase()
    {
        OverrideDocument doc = new()
        {
            AssetKind = "unitforge",
            UnitId = "knight",
            ProceduralTweaks = new PfoProceduralTweaks { ExtraYawDeg = 15, PosePhase = null, LightMood = "Dramatic" },
        };

        _store.Save("knight", doc, "unitforge");
        OverrideDocument? reloaded = _store.Load("knight", "unitforge");

        Assert.NotNull(reloaded?.ProceduralTweaks);
        Assert.Null(reloaded.ProceduralTweaks.PosePhase);
        Assert.Equal(15f, reloaded.ProceduralTweaks.ExtraYawDeg);
    }

    /// <summary>Validates hex parsing, screen alias blending, and unknown blend mode rejection.</summary>
    [Fact]
    public void RgbaBlendingHandlesScreenRejectsBadAlphaAndUnknownModes()
    {
        Assert.False(RgbaBlending.TryParseHexRgba("#112233ZZ", out _, out _, out _, out _));
        Assert.True(RgbaBlending.TryParseHexRgba("#11223380", out byte r, out byte g, out byte b, out byte a));
        Assert.Equal((0x11, 0x22, 0x33, 0x80), (r, g, b, a));

        byte[] buf = [40, 50, 60, 255];
        RgbaBlending.BlendHexPixel(buf, 1, 0, 0, "#102030ff", 1f, "screen");
        Assert.Equal((byte)(40 + 0x10), buf[0]);
        Assert.Equal((byte)(50 + 0x20), buf[1]);

        Assert.Throws<InvalidDataException>(() => RgbaBlending.NormalizeBlendMode("overlay"));
    }
}
