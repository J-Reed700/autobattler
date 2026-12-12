using System.Collections.Immutable;

namespace AstralBreach.Gate.Ab;

/// <summary>Everything that differs between the base's report and the tip's, timings aside.</summary>
internal sealed record ReportDifferences(
    ImmutableArray<RowChange> Changed,
    ImmutableArray<RowKey> OnlyInBase,
    ImmutableArray<RowKey> OnlyInTip,
    ImmutableArray<string> TablesOnlyInBase,
    ImmutableArray<string> TablesOnlyInTip,
    ImmutableArray<ReportNote> NotesOnlyInBase,
    ImmutableArray<ReportNote> NotesOnlyInTip)
{
    public bool None =>
        Changed.IsEmpty && OnlyInBase.IsEmpty && OnlyInTip.IsEmpty && TablesOnlyInBase.IsEmpty && TablesOnlyInTip.IsEmpty
        && NotesOnlyInBase.IsEmpty && NotesOnlyInTip.IsEmpty;

    public ImmutableArray<(RowKey Row, CellChange Cell)> Flips =>
        [.. Changed.SelectMany(change => change.Cells.Where(cell => cell.IsFlip).Select(cell => (change.Row, cell)))];
}
