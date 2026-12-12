using System.Collections.Immutable;
using System.Text.RegularExpressions;

namespace AstralBreach.Gate.Ab;

/// <summary>
/// Reads the balance runner's Markdown report. Headings give each table its section; the wall-clock time a heading
/// ends with (", 54.13s)") is dropped, since it is the one thing two identical runs never share. A table row whose
/// cell count differs from its header's is malformed and throws.
/// </summary>
internal static partial class BalanceReportParser
{
    private const string TopHeading = "# ";
    private const string SubHeading = "## ";

    public static BalanceReport Parse(string markdown)
    {
        ArgumentNullException.ThrowIfNull(markdown);
        string[] lines = markdown.ReplaceLineEndings("\n").Split('\n');
        var tables = ImmutableArray.CreateBuilder<ReportTable>();
        var notes = ImmutableArray.CreateBuilder<ReportNote>();
        string top = "";
        string sub = "";
        int index = 0;
        while (index < lines.Length)
        {
            string line = lines[index].Trim();
            if (line.StartsWith(SubHeading, StringComparison.Ordinal))
            {
                sub = WithoutTiming(line[SubHeading.Length..]);
            }
            else if (line.StartsWith(TopHeading, StringComparison.Ordinal))
            {
                (top, sub) = (WithoutTiming(line[TopHeading.Length..]), "");
            }
            else if (IsRow(line))
            {
                index = ReadTable(lines, index, Section(top, sub), tables);
                continue;
            }
            else if (line.Length > 0)
            {
                notes.Add(new ReportNote(Section(top, sub), line));
            }

            index++;
        }

        return new BalanceReport(tables.ToImmutable(), notes.ToImmutable());
    }

    /// <summary>Reads the table starting at <paramref name="start"/> and returns the index of the line after it.</summary>
    private static int ReadTable(string[] lines, int start, string section, ImmutableArray<ReportTable>.Builder tables)
    {
        ImmutableArray<string> header = Cells(lines[start]);
        if (start + 1 >= lines.Length || !Cells(lines[start + 1]).All(cell => Separator().IsMatch(cell)))
        {
            throw new GateException($"The report's table under '{section}' has no separator row after its header.");
        }

        var rows = ImmutableArray.CreateBuilder<ImmutableArray<string>>();
        int index = start + 2;
        for (; index < lines.Length && IsRow(lines[index].Trim()); index++)
        {
            ImmutableArray<string> row = Cells(lines[index]);
            rows.Add(row.Length == header.Length
                ? row
                : throw new GateException($"A row of the report's table under '{section}' has {row.Length} cells, not {header.Length}: {lines[index]}"));
        }

        tables.Add(new ReportTable(section, header, rows.ToImmutable()));
        return index;
    }

    private static bool IsRow(string line) => line.StartsWith('|');

    private static ImmutableArray<string> Cells(string line)
    {
        string trimmed = line.Trim();
        return [.. trimmed[1..^1].Split('|').Select(cell => cell.Trim())];
    }

    private static string Section(string top, string sub) => sub.Length == 0 ? top : $"{top} › {sub}";

    private static string WithoutTiming(string heading) => Timing().Replace(heading, ")");

    [GeneratedRegex(@",\s*\d+(?:\.\d+)?s\)")]
    private static partial Regex Timing();

    [GeneratedRegex("^:?-+:?$")]
    private static partial Regex Separator();
}
