using System.Globalization;
using System.Text;
using AstralBreach.Architecture.Tests.Rules;
using AstralBreach.Architecture.Tests.Scanning.Model;

namespace AstralBreach.Architecture.Tests.Ratchet;

/// <summary>
/// Human-readable output: a per-rule summary (current vs baseline) for the test log, and a report file
/// listing the worst offenders, written to <c>TestResults/architecture-report.txt</c> (gitignored).
/// </summary>
internal static class ArchitectureReport
{
    public const string RelativePath = "TestResults/architecture-report.txt";
    private const int TopCount = 25;

    public static string Summary(ArchitectureScan scan)
    {
        ArgumentNullException.ThrowIfNull(scan);
        var text = new StringBuilder();
        AppendInvariant(text, $"{"Rule",-22} {"Current",8} {"Baseline",9} {"New",5} {"Stale",6}");
        foreach (string rule in RuleNames.All)
        {
            AppendInvariant(text, $"{rule,-22} {scan.ViolationsOf(rule).Count(),8} {scan.BaselineOf(rule).Count(),9} {scan.NewViolations(rule).Count,5} {scan.StaleEntries(rule).Count,6}");
        }

        AppendInvariant(text, $"{"Total",-22} {scan.Violations.Count,8} {scan.BaselineEntries.Count,9}");
        AppendInvariant(text, $"Scanned {scan.Tree.Files.Count} files, {scan.Tree.Files.Sum(f => f.LineCount)} lines, {scan.Tree.Files.Sum(f => f.Bodies.Count)} bodies.");
        return text.ToString();
    }

    public static string Write(ArchitectureScan scan)
    {
        ArgumentNullException.ThrowIfNull(scan);
        string path = Path.Combine(scan.RepositoryRoot, RelativePath);
        Directory.CreateDirectory(Path.GetDirectoryName(path)!);
        File.WriteAllText(path, Build(scan));
        return path;
    }

    public static string Build(ArchitectureScan scan)
    {
        ArgumentNullException.ThrowIfNull(scan);
        IReadOnlyList<ParsedSourceFile> files = scan.Tree.Files;
        var bodies = files.SelectMany(f => f.Bodies.Select(b => (File: f, Body: b))).ToList();
        var text = new StringBuilder();
        AppendInvariant(text, $"Astral Breach architecture report (limits: file {ArchitectureLimits.MaxFileLines}, body {ArchitectureLimits.MaxBodyLines}, complexity {ArchitectureLimits.MaxCyclomaticComplexity}, parameters {ArchitectureLimits.MaxParameters})");
        Append(text, string.Empty);
        text.Append(Summary(scan));

        Section(text, "Largest files (lines)", files.OrderByDescending(f => f.LineCount).Take(TopCount)
            .Select(f => Row(f.LineCount, f.RelativePath)));
        Section(text, "Longest bodies (lines)", bodies.OrderByDescending(b => b.Body.LineCount).Take(TopCount)
            .Select(b => Row(b.Body.LineCount, $"{b.File.RelativePath}:{b.Body.StartLine}  {b.Body.Key}")));
        Section(text, "Highest cyclomatic complexity", bodies.OrderByDescending(b => b.Body.Complexity).Take(TopCount)
            .Select(b => Row(b.Body.Complexity, $"{b.File.RelativePath}:{b.Body.StartLine}  {b.Body.Key}")));
        Section(text, "Most parameters", files.SelectMany(f => f.ParameterLists.Select(p => (File: f, List: p)))
            .OrderByDescending(p => p.List.Count).Take(TopCount)
            .Select(p => Row(p.List.Count, $"{p.File.RelativePath}:{p.List.Owner.Line}  {p.List.Key}")));

        foreach (string rule in RuleNames.All)
        {
            Section(text, $"{rule} violations", scan.ViolationsOf(rule).OrderBy(v => v.Key, StringComparer.Ordinal)
                .Select(v => $"  {v.Key}\n      {v.Location}  {v.Detail}"));
        }

        return text.ToString();
    }

    private static string Row(int value, string what) => string.Create(CultureInfo.InvariantCulture, $"  {value,5}  {what}");

    private static void Section(StringBuilder text, string title, IEnumerable<string> rows)
    {
        Append(text, string.Empty);
        AppendInvariant(text, $"== {title} ==");
        foreach (string row in rows)
        {
            Append(text, row);
        }
    }

    private static void AppendInvariant(StringBuilder text, FormattableString line) =>
        text.Append(line.ToString(CultureInfo.InvariantCulture)).Append('\n');

    private static void Append(StringBuilder text, string line) => text.Append(line).Append('\n');
}
