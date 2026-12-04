using System.Text.RegularExpressions;
using PixelForge.Studio.Server.Rendering;
using PixelForge.Studio.Server.Web;

namespace PixelForge.Studio.Server.Assets;

/// <summary>
/// Scans and caches <c>art/unitforge/harness/Parts/*.cs</c> and <c>Designs*.cs</c> to catalog reusable kit parts
/// alongside their XML summaries, configurable properties, and unit usages.
/// </summary>
public sealed partial class PartsCatalogService : IDisposable
{
    private readonly StudioPaths _paths;
    private readonly SemaphoreSlim _cacheLock = new(1, 1);
    private IReadOnlyList<PartSummary>? _cached;

    /// <summary>Initializes the parts kit catalog service.</summary>
    public PartsCatalogService(StudioPaths paths, HarnessAssemblyHost harness)
    {
        ArgumentNullException.ThrowIfNull(paths);
        ArgumentNullException.ThrowIfNull(harness);
        _paths = paths;
        harness.Reloaded += Invalidate;
    }

    /// <summary>Invalidates the cached parts catalog.</summary>
    public void Invalidate() => Volatile.Write(ref _cached, null);

    /// <inheritdoc />
    public void Dispose() => _cacheLock.Dispose();

    /// <summary>Returns all discovered <c>IPart</c> types asynchronously sorted by usage count and name.</summary>
    public async Task<IReadOnlyList<PartSummary>> ListPartsAsync(CancellationToken cancellationToken = default)
    {
        IReadOnlyList<PartSummary>? snapshot = Volatile.Read(ref _cached);
        if (snapshot is not null)
        {
            return snapshot;
        }

        await _cacheLock.WaitAsync(cancellationToken).ConfigureAwait(false);
        try
        {
            snapshot = Volatile.Read(ref _cached);
            if (snapshot is not null)
            {
                return snapshot;
            }

            IReadOnlyList<PartSummary> loaded = await BuildPartsAsync(cancellationToken).ConfigureAwait(false);
            Volatile.Write(ref _cached, loaded);
            return loaded;
        }
        finally
        {
            _cacheLock.Release();
        }
    }

    private async Task<IReadOnlyList<PartSummary>> BuildPartsAsync(CancellationToken cancellationToken)
    {
        string partsDir = Path.Combine(_paths.HarnessDir, "Parts");
        if (!Directory.Exists(partsDir))
        {
            return [];
        }

        Dictionary<string, HashSet<string>> partUnits = await ScanUnitPartUsagesAsync(cancellationToken).ConfigureAwait(false);
        List<PartSummary> list = [];

        foreach (string file in Directory.EnumerateFiles(partsDir, "*.cs").OrderBy(f => f, StringComparer.OrdinalIgnoreCase))
        {
            string source = await File.ReadAllTextAsync(file, cancellationToken).ConfigureAwait(false);
            AddPartsFromFile(file, source, partUnits, list);
        }

        return [.. list.OrderByDescending(p => p.UsedByUnits.Count).ThenBy(p => p.Name, StringComparer.Ordinal)];
    }

    private static void AddPartsFromFile(
        string file,
        string source,
        Dictionary<string, HashSet<string>> partUnits,
        List<PartSummary> list)
    {
        foreach (Match match in PartTypeRegex().Matches(source))
        {
            string name = match.Groups["name"].Value;
            string summary = ExtractXmlSummary(source, match.Index);
            IReadOnlyList<string> props = ExtractProperties(source, match.Index);
            List<string> units = partUnits.TryGetValue(name, out HashSet<string>? set)
                ? [.. set.OrderBy(u => u, StringComparer.Ordinal)]
                : [];

            list.Add(new PartSummary
            {
                Name = name,
                FileName = Path.GetFileName(file),
                Summary = summary,
                Properties = props,
                UsedByUnits = units,
                Snippet = $"u.With(new {name}())",
            });
        }
    }

    private async Task<Dictionary<string, HashSet<string>>> ScanUnitPartUsagesAsync(CancellationToken cancellationToken)
    {
        Dictionary<string, HashSet<string>> usageMap = new(StringComparer.Ordinal);
        Dictionary<string, List<string>> methodToUnits = await ParseDesignRegistryAsync(cancellationToken).ConfigureAwait(false);
        if (methodToUnits.Count == 0 || !Directory.Exists(_paths.HarnessDir))
        {
            return usageMap;
        }

        foreach (string file in Directory.EnumerateFiles(_paths.HarnessDir, "Designs*.cs"))
        {
            string source = await File.ReadAllTextAsync(file, cancellationToken).ConfigureAwait(false);
            IndexFilePartUsages(source, methodToUnits, usageMap);
        }

        return usageMap;
    }

    private async Task<Dictionary<string, List<string>>> ParseDesignRegistryAsync(CancellationToken cancellationToken)
    {
        Dictionary<string, List<string>> map = new(StringComparer.Ordinal);
        string designsPath = Path.Combine(_paths.HarnessDir, "Designs.cs");
        if (!File.Exists(designsPath))
        {
            return map;
        }

        string text = await File.ReadAllTextAsync(designsPath, cancellationToken).ConfigureAwait(false);
        foreach (Match m in RegistryEntryRegex().Matches(text))
        {
            string unitId = m.Groups["unit"].Value;
            string method = m.Groups["method"].Value;
            if (!map.TryGetValue(method, out List<string>? list))
            {
                list = [];
                map[method] = list;
            }

            if (!list.Contains(unitId, StringComparer.Ordinal))
            {
                list.Add(unitId);
            }
        }

        return map;
    }

    private static void IndexFilePartUsages(
        string source,
        Dictionary<string, List<string>> methodToUnits,
        Dictionary<string, HashSet<string>> usageMap)
    {
        List<Match> headers = [.. MethodHeaderRegex().Matches(source).Cast<Match>()];
        for (int i = 0; i < headers.Count; i++)
        {
            string method = headers[i].Groups["name"].Value;
            if (!methodToUnits.TryGetValue(method, out List<string>? units))
            {
                continue;
            }

            int start = headers[i].Index;
            int end = i + 1 < headers.Count ? headers[i + 1].Index : source.Length;
            RecordPartsInBody(source[start..end], units, usageMap);
        }
    }

    private static void RecordPartsInBody(
        string body,
        List<string> units,
        Dictionary<string, HashSet<string>> usageMap)
    {
        foreach (Match partMatch in NewPartRegex().Matches(body))
        {
            string partName = partMatch.Groups["type"].Value;
            if (!usageMap.TryGetValue(partName, out HashSet<string>? set))
            {
                set = new HashSet<string>(StringComparer.Ordinal);
                usageMap[partName] = set;
            }

            foreach (string unitId in units)
            {
                set.Add(unitId);
            }
        }
    }

    private static string ExtractXmlSummary(string source, int typeIndex)
    {
        string prefix = source[..typeIndex];
        int lastSummaryClose = prefix.LastIndexOf("</summary>", StringComparison.Ordinal);
        if (lastSummaryClose < 0 || typeIndex - lastSummaryClose > 400)
        {
            return string.Empty;
        }

        int summaryOpen = prefix.LastIndexOf("<summary>", lastSummaryClose, StringComparison.Ordinal);
        if (summaryOpen < 0)
        {
            return string.Empty;
        }

        string raw = prefix[(summaryOpen + "<summary>".Length)..lastSummaryClose];
        IEnumerable<string> lines = raw.Split('\n').Select(l => l.Trim().TrimStart('/').Trim());
        return string.Join(' ', lines.Where(l => l.Length > 0));
    }

    private static List<string> ExtractProperties(string source, int typeIndex)
    {
        int end = Math.Min(source.Length, typeIndex + 2600);
        string slice = source[typeIndex..end];
        List<string> props = [];
        foreach (Match m in PropertyRegex().Matches(slice))
        {
            string entry = $"{m.Groups["ptype"].Value} {m.Groups["pname"].Value}";
            if (!props.Contains(entry, StringComparer.Ordinal))
            {
                props.Add(entry);
            }

            if (props.Count >= 10)
            {
                break;
            }
        }

        return props;
    }

    [GeneratedRegex(@"public\s+(?:sealed\s+)?(?:record|class)\s+(?<name>[A-Z]\w*)\b[^;{]*:\s*[^{;]*\bIPart\b")]
    private static partial Regex PartTypeRegex();

    [GeneratedRegex(@"\[""(?<unit>[^""]+)""\]\s*=\s*(?:_\s*=>\s*)?(?<method>[A-Z]\w*)")]
    private static partial Regex RegistryEntryRegex();

    [GeneratedRegex(@"(?:private|public|internal)\s+static\s+UnitBuild\s+(?<name>[A-Z]\w*)\s*\(")]
    private static partial Regex MethodHeaderRegex();

    [GeneratedRegex(@"\bnew\s+(?<type>[A-Z][A-Za-z0-9_]*)\s*(?:\(|\{)")]
    private static partial Regex NewPartRegex();

    [GeneratedRegex(@"^\s*public\s+(?<ptype>[A-Za-z0-9_<>\[\]?]+)\s+(?<pname>[A-Z]\w*)\s*\{\s*get;", RegexOptions.Multiline)]
    private static partial Regex PropertyRegex();
}
