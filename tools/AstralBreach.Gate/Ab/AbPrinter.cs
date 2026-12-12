using System.Collections.Immutable;

namespace AstralBreach.Gate.Ab;

/// <summary>Writes an A/B comparison for a person: what changed row by row, every rating flip, and the difficulty spread on each side.</summary>
internal sealed class AbPrinter(TextWriter output)
{
    public void Differences(ReportDifferences differences)
    {
        ArgumentNullException.ThrowIfNull(differences);
        if (differences.None)
        {
            output.WriteLine("Identical: every row of every table matches, timings aside.");
            return;
        }

        RowSection("Changed rows", differences.Changed.Select(change => (change.Row, $": {string.Join(", ", change.Cells)}")));
        RowSection("Rating flips", differences.Flips.Select(flip => (flip.Row, $": {flip.Cell}")));
        RowSection("Rows only in the base", differences.OnlyInBase.Select(row => (row, "")));
        RowSection("Rows only in the tip", differences.OnlyInTip.Select(row => (row, "")));
        Section("Tables only in the base", differences.TablesOnlyInBase);
        Section("Tables only in the tip", differences.TablesOnlyInTip);
        Section("Lines only in the base", differences.NotesOnlyInBase.Select(note => $"{note.Section}: {note.Text}"));
        Section("Lines only in the tip", differences.NotesOnlyInTip.Select(note => $"{note.Section}: {note.Text}"));
    }

    /// <summary>Each mode, act and tier's count per category, base then tip, and every category a group no longer has.</summary>
    public void Spread(DifficultySpread baseSpread, DifficultySpread tipSpread)
    {
        ArgumentNullException.ThrowIfNull(baseSpread);
        ArgumentNullException.ThrowIfNull(tipSpread);
        ImmutableArray<SpreadGroup> groups = [.. baseSpread.Groups.Union(tipSpread.Groups)];
        ImmutableArray<string> labels = [.. baseSpread.Labels.Union(tipSpread.Labels, StringComparer.Ordinal)];
        output.WriteLine("Difficulty spread (fights per category, base -> tip):");
        foreach (SpreadGroup group in groups)
        {
            output.WriteLine($"  {group}: {string.Join(", ", labels.Select(label => $"{label} {baseSpread.CountOf(group, label)} -> {tipSpread.CountOf(group, label)}"))}");
        }

        Section("Vanished categories", baseSpread.VanishedIn(tipSpread).Select(vanished => vanished.ToString()));
    }

    /// <summary>Rows under their table's name, written once, since a table's name holds its whole header.</summary>
    private void RowSection(string title, IEnumerable<(RowKey Row, string Detail)> rows)
    {
        ImmutableArray<(RowKey Row, string Detail)> shown = [.. rows];
        if (shown.IsEmpty)
        {
            return;
        }

        output.WriteLine($"{title} ({shown.Length}):");
        foreach (IGrouping<string, (RowKey Row, string Detail)> table in shown.GroupBy(row => row.Row.Table, StringComparer.Ordinal))
        {
            output.WriteLine($"  {table.Key}:");
            foreach ((RowKey row, string detail) in table)
            {
                output.WriteLine($"    {row.Key}{detail}");
            }
        }
    }

    private void Section(string title, IEnumerable<string> lines)
    {
        ImmutableArray<string> shown = [.. lines];
        if (shown.IsEmpty)
        {
            return;
        }

        output.WriteLine($"{title} ({shown.Length}):");
        foreach (string line in shown)
        {
            output.WriteLine($"  {line}");
        }
    }
}
