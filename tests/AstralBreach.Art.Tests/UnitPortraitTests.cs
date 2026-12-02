using System.Text.Json;
using AstralBreach.Art.Units;
using PixelForge.Imaging;

namespace AstralBreach.Art.Tests;

/// <summary>
/// Every unit in the game data renders, fills its frame sensibly and renders identically every time. The camera
/// frames the body, so a wide plinth may run off the sides and bottom; nothing may touch the top.
/// </summary>
public sealed class UnitPortraitTests
{
    public static TheoryData<string> UnitIds()
    {
        string root = RepositoryRoot();
        using JsonDocument units = JsonDocument.Parse(File.ReadAllText(Path.Combine(root, "data", "units.json")));
        var data = new TheoryData<string>();
        foreach (JsonElement unit in units.RootElement.EnumerateArray())
        {
            data.Add(unit.GetProperty("id").GetString()!);
        }

        return data;
    }

    [Theory]
    [MemberData(nameof(UnitIds))]
    public void SpriteFillsTheFrameWithoutCroppingTheTop(string unitId)
    {
        PixelCanvas sprite = UnitPortraitRenderer.RenderSprite(unitId);
        (int opaque, int topRow) = Coverage(sprite);
        Assert.InRange(opaque / (float)(sprite.Width * sprite.Height), 0.08f, 0.8f);
        Assert.Equal(0, topRow);
    }

    [Fact]
    public void RenderingIsDeterministic()
    {
        byte[] first = UnitPortraitRenderer.RenderPortrait("aegis_bulwark").ToRgbaBytes();
        byte[] second = UnitPortraitRenderer.RenderPortrait("aegis_bulwark").ToRgbaBytes();
        Assert.Equal(first, second);
    }

    [Fact]
    public void PortraitIsFullyOpaque()
    {
        PixelCanvas portrait = UnitPortraitRenderer.RenderPortrait("commander_vexia");
        Assert.Equal(portrait.Width * portrait.Height, Coverage(portrait).Opaque);
    }

    [Fact]
    public void StripIsWideOpaqueAndKeepsTheFigureCentred()
    {
        PixelCanvas strip = UnitPortraitRenderer.RenderStrip("commander_vexia");
        Assert.Equal((UnitPortraitRenderer.StripWidth, UnitPortraitRenderer.StripHeight), (strip.Width, strip.Height));
        Assert.All(Enumerable.Range(0, strip.Height), y => Assert.True(strip[0, y].IsOpaque && strip[strip.Width - 1, y].IsOpaque));
        Assert.NotEqual(strip[0, strip.Height / 2], strip[strip.Width / 2, strip.Height / 2]);
    }

    [Fact]
    public void UnknownIdsStillRender()
    {
        Assert.True(Coverage(UnitPortraitRenderer.RenderSprite("not_a_real_unit")).Opaque > 0);
    }

    private static (int Opaque, int TopRow) Coverage(PixelCanvas canvas)
    {
        int opaque = 0;
        int topRow = 0;
        for (int y = 0; y < canvas.Height; y++)
        {
            for (int x = 0; x < canvas.Width; x++)
            {
                if (canvas[x, y].A == 0)
                {
                    continue;
                }

                opaque++;
                topRow += y == 0 ? 1 : 0;
            }
        }

        return (opaque, topRow);
    }

    private static string RepositoryRoot()
    {
        for (DirectoryInfo? dir = new(AppContext.BaseDirectory); dir is not null; dir = dir.Parent)
        {
            if (File.Exists(Path.Combine(dir.FullName, "AstralBreach.slnx")))
            {
                return dir.FullName;
            }
        }

        throw new DirectoryNotFoundException("AstralBreach.slnx not found.");
    }
}
