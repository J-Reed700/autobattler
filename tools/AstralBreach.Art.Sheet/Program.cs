using System.Diagnostics;
using System.Globalization;
using System.Text.Json;
using AstralBreach.Art.Backdrops;
using AstralBreach.Art.Props.Banners;
using AstralBreach.Art.Props.Emblems;
using AstralBreach.Art.Units;
using PixelForge.Imaging;

namespace AstralBreach.Art.Sheet;

/// <summary>
/// Renders contact sheets of every unit portrait, emblem, card, strip and backdrop for a visual check, or with a mode
/// flag builds review pages, inspects one unit, or looks for clones across the roster.
/// </summary>
internal static class Program
{
    private static int Main(string[] args)
    {
        if (args.Length < 1)
        {
            Console.Error.WriteLine("usage: <out-dir> [id-filter] [scale] | --inspect <unit-id> <out-dir> | --clones <out-dir> | --review-pages <out-dir> [per-page] [filter]");
            return 2;
        }

        return args[0] switch
        {
            "--review-pages" => ReviewPages(args),
            "--inspect" => Inspect(args),
            "--clones" => Clones(args),
            string flag when flag.StartsWith("--", StringComparison.Ordinal) => UnknownFlag(flag),
            _ => ContactSheets(args),
        };
    }

    private static int UnknownFlag(string flag)
    {
        Console.Error.WriteLine($"Unknown option '{flag}'.");
        Console.Error.WriteLine("usage: <out-dir> [id-filter] [scale] | --inspect <unit-id> <out-dir> | --clones <out-dir> | --review-pages <out-dir> [per-page] [filter]");
        return 2;
    }

    private static int ReviewPages(string[] args)
    {
        if (args.Length < 2)
        {
            Console.Error.WriteLine("usage: --review-pages <out-dir> [per-page] [filter]");
            return 2;
        }

        int perPage = args.Length > 2 ? int.Parse(args[2], CultureInfo.InvariantCulture) : 4;
        string pageFilter = args.Length > 3 ? args[3] : string.Empty;
        ReviewPageBuilder.BuildPages(ReadUnitIds(string.Empty), args[1], perPage, pageFilter);
        return 0;
    }

    private static int Inspect(string[] args)
    {
        if (args.Length < 3)
        {
            Console.Error.WriteLine("usage: --inspect <unit-id> <out-dir>");
            return 2;
        }

        UnitInspector.Inspect(args[1], ReadUnitIds(string.Empty), args[2]);
        return 0;
    }

    private static int Clones(string[] args)
    {
        if (args.Length < 2)
        {
            Console.Error.WriteLine("usage: --clones <out-dir>");
            return 2;
        }

        SilhouetteAnalyzer.AnalyzeRoster(ReadUnitIds(string.Empty), args[1]);
        return 0;
    }

    private static int ContactSheets(string[] args)
    {
        string outDir = args[0];
        string filter = args.Length > 1 ? args[1] : string.Empty;
        int scale = args.Length > 2 ? int.Parse(args[2], CultureInfo.InvariantCulture) : 2;
        Directory.CreateDirectory(outDir);

        List<string> ids = ReadUnitIds(filter);
        RenderUnits(outDir, ids, scale);
        RenderProps(outDir, ids, scale);
        return 0;
    }

    private static List<string> ReadUnitIds(string filter)
    {
        string repoRoot = FindRepoRoot(AppContext.BaseDirectory);
        using JsonDocument units = JsonDocument.Parse(File.ReadAllText(Path.Combine(repoRoot, "data", "units.json")));
        return [.. units.RootElement.EnumerateArray().Select(u => u.GetProperty("id").GetString()!).Where(id => id.Contains(filter, StringComparison.OrdinalIgnoreCase))];
    }

    private static void RenderUnits(string outDir, List<string> ids, int scale)
    {
        var timer = Stopwatch.StartNew();
        var tiles = new List<PixelCanvas>();
        foreach (string id in ids)
        {
            PixelCanvas portrait = UnitPortraitRenderer.RenderPortrait(id);
            tiles.Add(portrait.Upscale(scale));
        }

        if (tiles.Count == 0)
        {
            Console.WriteLine("0 units matched; skipped units.png");
            return;
        }

        string outPath = Path.Combine(outDir, "units.png");
        File.WriteAllBytes(outPath, PngEncoder.Encode(ContactSheet.Build(tiles, Math.Min(10, tiles.Count))));
        Console.WriteLine(string.Create(CultureInfo.InvariantCulture, $"{ids.Count} units in {timer.ElapsedMilliseconds} ms -> {outPath}"));
        Console.WriteLine(string.Join(", ", ids));
    }

    private static void RenderProps(string outDir, List<string> ids, int scale)
    {
        List<PixelCanvas> emblems = [.. MapEmblemRenderer.KnownKeys.Select(k => MapEmblemRenderer.Render(k).Upscale(scale * 2))];
        File.WriteAllBytes(Path.Combine(outDir, "emblems.png"), PngEncoder.Encode(ContactSheet.Build(emblems, emblems.Count)));
        List<PixelCanvas> cards = [.. CardArtRenderer.KnownKeys.Select(k => CardArtRenderer.Render(k).Upscale(scale * 2))];
        File.WriteAllBytes(Path.Combine(outDir, "cards.png"), PngEncoder.Encode(ContactSheet.Build(cards, 2)));
        List<PixelCanvas> strips = [.. CardArtRenderer.KnownKeys.Select(k => CardArtRenderer.Render(k, CardArtFormat.Strip).Upscale(scale * 2))];
        strips.AddRange(ids.Take(6).Select(id => UnitPortraitRenderer.RenderStrip(id).Upscale(scale * 2)));
        File.WriteAllBytes(Path.Combine(outDir, "strips.png"), PngEncoder.Encode(ContactSheet.Build(strips, 2)));
        var backdropTimer = Stopwatch.StartNew();
        List<PixelCanvas> backdrops = [.. BackdropRenderer.KnownKeys.Select(k => BackdropRenderer.Render(k).Flatten().Upscale(scale))];
        File.WriteAllBytes(Path.Combine(outDir, "backdrops.png"), PngEncoder.Encode(ContactSheet.Build(backdrops, 2)));

        Console.WriteLine($"backdrops in {backdropTimer.ElapsedMilliseconds} ms");
        Console.WriteLine($"emblems: {string.Join(", ", MapEmblemRenderer.KnownKeys)}; cards: {string.Join(", ", CardArtRenderer.KnownKeys)}");
    }

    private static string FindRepoRoot(string start)
    {
        for (DirectoryInfo? dir = new(start); dir is not null; dir = dir.Parent)
        {
            if (File.Exists(Path.Combine(dir.FullName, "AstralBreach.slnx")))
            {
                return dir.FullName;
            }
        }

        throw new DirectoryNotFoundException("AstralBreach.slnx not found above " + start);
    }
}
