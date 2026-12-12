using System.Collections.Frozen;
using System.Collections.Immutable;

namespace AstralBreach.Gate.Ab;

/// <summary>
/// Compares two balance reports table by table, matching rows by their key columns and never by position, so rows
/// that only swap places (ties sorted differently) are no change. A table with no key column, or two rows with one
/// key, cannot be matched and throws instead of being compared line by line.
/// </summary>
internal static class ReportComparer
{
    private const string KeySeparator = " | ";

    public static ReportDifferences Compare(BalanceReport baseReport, BalanceReport tipReport)
    {
        ArgumentNullException.ThrowIfNull(baseReport);
        ArgumentNullException.ThrowIfNull(tipReport);
        FrozenDictionary<string, ReportTable> before = ByIdentity(baseReport);
        FrozenDictionary<string, ReportTable> after = ByIdentity(tipReport);
        var changed = new List<RowChange>();
        var onlyInBase = new List<RowKey>();
        var onlyInTip = new List<RowKey>();
        foreach (ReportTable table in baseReport.Tables.Where(table => after.ContainsKey(table.Identity)))
        {
            FrozenDictionary<string, ImmutableArray<string>> baseRows = RowsByKey(table);
            FrozenDictionary<string, ImmutableArray<string>> tipRows = RowsByKey(after[table.Identity]);
            changed.AddRange(baseRows.Keys.Where(tipRows.ContainsKey).Order(StringComparer.Ordinal)
                .Select(key => new RowChange(new RowKey(table.Identity, key), Cells(table, baseRows[key], tipRows[key])))
                .Where(change => !change.Cells.IsEmpty));
            onlyInBase.AddRange(Missing(table, baseRows, tipRows));
            onlyInTip.AddRange(Missing(table, tipRows, baseRows));
        }

        return new ReportDifferences(
            [.. changed],
            [.. onlyInBase],
            [.. onlyInTip],
            [.. before.Keys.Where(identity => !after.ContainsKey(identity)).Order(StringComparer.Ordinal)],
            [.. after.Keys.Where(identity => !before.ContainsKey(identity)).Order(StringComparer.Ordinal)],
            [.. baseReport.Notes.Except(tipReport.Notes)],
            [.. tipReport.Notes.Except(baseReport.Notes)]);
    }

    private static FrozenDictionary<string, ReportTable> ByIdentity(BalanceReport report)
    {
        string? repeated = report.Tables.GroupBy(table => table.Identity, StringComparer.Ordinal).FirstOrDefault(group => group.Count() > 1)?.Key;
        return repeated is null
            ? report.Tables.ToFrozenDictionary(table => table.Identity, StringComparer.Ordinal)
            : throw new GateException($"The report holds two tables named {repeated}, which cannot be told apart.");
    }

    private static FrozenDictionary<string, ImmutableArray<string>> RowsByKey(ReportTable table)
    {
        ImmutableArray<int> keyColumns = [.. table.Header.Select((name, index) => (name, index)).Where(column => ReportColumns.Keys.Contains(column.name)).Select(column => column.index)];
        if (keyColumns.IsEmpty)
        {
            throw new GateException($"The report's table {table.Identity} has none of the key columns {string.Join(", ", ReportColumns.Keys)}; name its rows by one.");
        }

        var rows = new Dictionary<string, ImmutableArray<string>>(StringComparer.Ordinal);
        foreach (ImmutableArray<string> row in table.Rows)
        {
            string key = string.Join(KeySeparator, keyColumns.Select(column => row[column]));
            if (!rows.TryAdd(key, row))
            {
                throw new GateException($"The report's table {table.Identity} has two rows keyed {key}.");
            }
        }

        return rows.ToFrozenDictionary(StringComparer.Ordinal);
    }

    private static ImmutableArray<CellChange> Cells(ReportTable table, ImmutableArray<string> baseRow, ImmutableArray<string> tipRow) =>
        [.. table.Header.Select((column, index) => new CellChange(column, baseRow[index], tipRow[index])).Where(cell => cell.Base != cell.Tip)];

    private static IEnumerable<RowKey> Missing(ReportTable table, FrozenDictionary<string, ImmutableArray<string>> from, FrozenDictionary<string, ImmutableArray<string>> other) =>
        from.Keys.Where(key => !other.ContainsKey(key)).Order(StringComparer.Ordinal).Select(key => new RowKey(table.Identity, key));
}
