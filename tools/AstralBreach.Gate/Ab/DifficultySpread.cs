using System.Collections.Immutable;

namespace AstralBreach.Gate.Ab;

/// <summary>
/// How many fights of each mode, act and tier the encounter matrix rates in each category. The categories are the
/// matrix's own Status labels, read as they print, so the runner's thresholds stay the runner's alone.
/// </summary>
internal sealed record DifficultySpread(ImmutableArray<SpreadGroup> Groups, ImmutableArray<string> Labels, ImmutableDictionary<(SpreadGroup Group, string Label), int> Counts)
{
    private const string ModeColumn = "Mode";
    private const string ActColumn = "Act";
    private const string TierColumn = "Tier";
    private const string EncounterColumn = "Encounter";
    private const string StatusColumn = "Status";

    /// <summary>The fights of a group in a category; one this report never rated so is none.</summary>
    public int CountOf(SpreadGroup group, string label) => Counts.TryGetValue((group, label), out int count) ? count : 0;

    /// <summary>Every category a group had fights in here and has none of in <paramref name="tip"/>.</summary>
    public ImmutableArray<VanishedCategory> VanishedIn(DifficultySpread tip)
    {
        ArgumentNullException.ThrowIfNull(tip);
        return [.. Groups.SelectMany(group => Labels.Where(label => CountOf(group, label) > 0 && tip.CountOf(group, label) == 0).Select(label => new VanishedCategory(group, label, CountOf(group, label))))];
    }

    /// <summary>Counts the one table that rates encounters by mode, act and tier; a report with none or several throws.</summary>
    public static DifficultySpread Of(BalanceReport report)
    {
        ArgumentNullException.ThrowIfNull(report);
        string[] columns = [ModeColumn, ActColumn, TierColumn, EncounterColumn, StatusColumn];
        ReportTable[] matrices = [.. report.Tables.Where(table => columns.All(column => table.ColumnOf(column) >= 0))];
        if (matrices.Length != 1)
        {
            throw new GateException($"The report has {matrices.Length} tables with the columns {string.Join(", ", columns)}, not the one encounter matrix.");
        }

        ReportTable matrix = matrices[0];
        (int mode, int act, int tier, int status) = (matrix.ColumnOf(ModeColumn), matrix.ColumnOf(ActColumn), matrix.ColumnOf(TierColumn), matrix.ColumnOf(StatusColumn));
        var rated = matrix.Rows.Select(row => (Group: new SpreadGroup(row[mode], row[act], row[tier]), Label: row[status])).ToList();
        return new DifficultySpread(
            [.. rated.Select(entry => entry.Group).Distinct()],
            [.. rated.Select(entry => entry.Label).Distinct()],
            rated.GroupBy(entry => entry).ToImmutableDictionary(group => group.Key, group => group.Count()));
    }
}
