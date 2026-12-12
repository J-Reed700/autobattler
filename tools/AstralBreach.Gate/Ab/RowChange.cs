using System.Collections.Immutable;

namespace AstralBreach.Gate.Ab;

/// <summary>A row both reports hold, with the cells that differ.</summary>
internal sealed record RowChange(RowKey Row, ImmutableArray<CellChange> Cells);
