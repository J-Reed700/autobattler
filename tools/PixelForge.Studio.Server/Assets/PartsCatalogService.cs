using System.Text.RegularExpressions;
using PixelForge.Studio.Server.Web;

namespace PixelForge.Studio.Server.Assets;

/// <summary>
/// Scans <c>art/unitforge/harness/Parts/*.cs</c> and <c>Designs*.cs</c> to catalog reusable kit parts
/// alongside their XML summaries, configurable properties, and unit usages.
/// </summary>
public sealed partial class PartsCatalogService
{
    private readonly StudioPaths _paths;

    /// <summary>Initializes the parts kit catalog service.</summary>
    public PartsCatalogService(StudioPaths paths)
    {
        ArgumentNullException.ThrowIfNull(paths);
        _paths = paths;
    }

    /// <summary>Returns all discovered <c>IPart</c> types sorted by usage count and name.</summary>
    public IReadOnlyList<PartSummary> ListParts()
    {
        string partsDir = Path.Combine(_paths.HarnessDir, "Parts");
        if (!Directory.Exists(partsDir))
        {
            return [];
        }

        Dictionary<string, HashSet<string>> partUnits = ScanUnitPartUsages();
        List<PartSummary> list = [];

        foreach (string file in Directory.EnumerateFiles(partsDir, "*.cs").OrderBy(f => f, StringComparer.OrdinalIgnoreCase))
        {
            string source = File.ReadAllText(file);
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

        return [.. list.OrderByDescending(p => p.UsedByUnits.Count).ThenBy(p => p.Name, StringComparer.Ordinal)];
    }

    private Dictionary<string, HashSet<string>> ScanUnitPartUsages()
    {
        Dictionary<string, HashSet<string>> usageMap = new(StringComparer.Ordinal);
        Dictionary<string, List<string>> methodToUnits = ParseDesignRegistry();
        if (methodToUnits.Count == 0 || !Directory.Exists(_paths.HarnessDir))
        {
            return usageMap;
        }

        foreach (string file in Directory.EnumerateFiles(_paths.HarnessDir, "Designs*.cs"))
        {
            IndexFilePartUsages(File.ReadAllText(file), methodToUnits, usageMap);
        }

        return usageMap;
    }

    private Dictionary<string, List<string>> ParseDesignRegistry()
    {
        Dictionary<string, List<string>> map = new(StringComparer.Ordinal);
        string designsPath = Path.Combine(_paths.HarnessDir, "Designs.cs");
        if (!File.Exists(designsPath))
        {
            return map;
        }

        string text = File.ReadAllText(designsPath);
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
            string body = source[start..end];
            RecordPartsInBody(body, units, usageMap);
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
