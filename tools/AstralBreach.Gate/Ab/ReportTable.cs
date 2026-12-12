using System.Collections.Immutable;

namespace AstralBreach.Gate.Ab;

/// <summary>A table of the balance report: the section it sits in, its header and its rows of cells.</summary>
internal sealed record ReportTable(string Section, ImmutableArray<string> Header, ImmutableArray<ImmutableArray<string>> Rows)
{
    /// <summary>What names the table in both reports: its section without timings, and its columns.</summary>
    public string Identity => $"{Section} [{string.Join(" | ", Header)}]";

    public int ColumnOf(string name) => Header.IndexOf(name);
}
