using System.Globalization;
using AstralBreach.Art.Units;
using AstralBreach.Art.Units.Profile;
using PixelForge.Composition;
using PixelForge.Imaging;

namespace AstralBreach.Art.Sheet;

/// <summary>Measures pixel coverage, silhouette island count, and pairwise IoU uniqueness across a faction/roster.</summary>
internal static class SilhouetteAnalyzer
{
    public static (float Coverage, int TopRow, int Islands) Measure(PixelCanvas sprite)
    {
        int opaque = 0;
        int topRow = 0;
        for (int y = 0; y < sprite.Height; y++)
        {
            for (int x = 0; x < sprite.Width; x++)
            {
                if (sprite[x, y].A != 0)
                {
                    opaque++;
                    if (y == 0)
                    {
                        topRow++;
                    }
                }
            }
        }

        return (opaque / (float)(sprite.Width * sprite.Height), topRow, CountIslands(sprite));
    }

    public static float ComputeIoU(PixelCanvas a, PixelCanvas b)
    {
        int w = Math.Min(a.Width, b.Width);
        int h = Math.Min(a.Height, b.Height);
        int inter = 0;
        int union = 0;
        for (int y = 0; y < h; y++)
        {
            for (int x = 0; x < w; x++)
            {
                bool oa = a[x, y].A != 0;
                bool ob = b[x, y].A != 0;
                if (oa && ob)
                {
                    inter++;
                }

                if (oa || ob)
                {
                    union++;
                }
            }
        }

        return union == 0 ? 0f : inter / (float)union;
    }

    public static void AnalyzeRoster(IReadOnlyList<string> ids, string outDir)
    {
        if (ids.Count == 0)
        {
            Console.WriteLine("Roster is empty.");
            return;
        }

        var sprites = ids.ToDictionary(id => id, id => UnitPortraitRenderer.RenderSprite(id));
        List<(string A, string B, float Iou)> intraPairs = CollectIntraFactionPairs(ids, sprites);
        intraPairs.Sort((x, y) => y.Iou.CompareTo(x.Iou));

        float meanPeak = MeanPeakIoU(ids, intraPairs);
        Console.WriteLine(string.Create(CultureInfo.InvariantCulture, $"Roster size: {ids.Count}, intra-faction pairs: {intraPairs.Count}, mean nearest-peer IoU: {meanPeak:F3}"));
        foreach ((string a, string b, float iou) in intraPairs.Take(20))
        {
            Console.WriteLine(string.Create(CultureInfo.InvariantCulture, $"  IoU {iou:F3} : {a}  <->  {b}"));
        }

        List<PixelCanvas> tiles = [];
        foreach ((string a, string b, _) in intraPairs.Take(10))
        {
            tiles.Add(ComposePortrait(a, sprites[a]).Upscale(2));
            tiles.Add(ComposePortrait(b, sprites[b]).Upscale(2));
        }

        if (tiles.Count > 0)
        {
            Directory.CreateDirectory(outDir);
            string path = Path.Combine(outDir, "clones.png");
            File.WriteAllBytes(path, PngEncoder.Encode(ContactSheet.Build(tiles, 4)));
            Console.WriteLine($"Wrote top clone pairs sheet -> {path}");
        }
    }

    private static PixelCanvas ComposePortrait(string unitId, PixelCanvas sprite)
    {
        UnitArtProfile profile = UnitProfileResolver.Resolve(unitId);
        UnitArtRecipe recipe = UnitArtCatalog.For(unitId, profile);
        FactionLook look = FactionLook.For(profile.Faction);
        return PortraitComposer.Compose(sprite, look.Backdrop, look.Energy, recipe.Backdrop, groundShadow: true);
    }

    private static List<(string A, string B, float Iou)> CollectIntraFactionPairs(
        IReadOnlyList<string> ids,
        Dictionary<string, PixelCanvas> sprites)
    {
        var factions = ids.ToDictionary(id => id, id => UnitProfileResolver.Resolve(id).Faction, StringComparer.Ordinal);
        var pairs = new List<(string A, string B, float Iou)>();
        for (int i = 0; i < ids.Count; i++)
        {
            UnitFaction fi = factions[ids[i]];
            for (int j = i + 1; j < ids.Count; j++)
            {
                if (factions[ids[j]] != fi)
                {
                    continue;
                }

                pairs.Add((ids[i], ids[j], ComputeIoU(sprites[ids[i]], sprites[ids[j]])));
            }
        }

        return pairs;
    }

    private static float MeanPeakIoU(IReadOnlyList<string> ids, List<(string A, string B, float Iou)> intraPairs)
    {
        var peaks = ids.ToDictionary(id => id, _ => 0f, StringComparer.Ordinal);
        foreach ((string a, string b, float iou) in intraPairs)
        {
            peaks[a] = MathF.Max(peaks[a], iou);
            peaks[b] = MathF.Max(peaks[b], iou);
        }

        return peaks.Values.Average();
    }

    private static int CountIslands(PixelCanvas sprite)
    {
        var seen = new bool[sprite.Width, sprite.Height];
        int islands = 0;
        for (int y = 0; y < sprite.Height; y++)
        {
            for (int x = 0; x < sprite.Width; x++)
            {
                if (sprite[x, y].A != 0 && !seen[x, y])
                {
                    islands++;
                    Flood(sprite, seen, x, y);
                }
            }
        }

        return islands;
    }

    private static void Flood(PixelCanvas sprite, bool[,] seen, int sx, int sy)
    {
        var stack = new Stack<(int X, int Y)>();
        stack.Push((sx, sy));
        seen[sx, sy] = true;
        while (stack.TryPop(out (int X, int Y) p))
        {
            for (int dy = -1; dy <= 1; dy++)
            {
                for (int dx = -1; dx <= 1; dx++)
                {
                    int nx = p.X + dx;
                    int ny = p.Y + dy;
                    if (nx >= 0 && ny >= 0 && nx < sprite.Width && ny < sprite.Height && !seen[nx, ny] && sprite[nx, ny].A != 0)
                    {
                        seen[nx, ny] = true;
                        stack.Push((nx, ny));
                    }
                }
            }
        }
    }
}
